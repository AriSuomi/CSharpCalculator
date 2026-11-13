using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

namespace Calculator.Core
{
	/// <summary>
	/// Result of one calculation. Holds no references into the compiled
	/// code, so the code can be unloaded afterwards.
	/// </summary>
	public class CalcResult
	{
		/// <summary>Compile or runtime error message, or null on success.</summary>
		public string Error;

		/// <summary>True when the expression evaluated to null.</summary>
		public bool IsNull;

		/// <summary>Full type name of the result.</summary>
		public string TypeName;

		/// <summary>The result's ToString().</summary>
		public string Text;

		/// <summary>
		/// The result itself, only for primitive types and decimal. Null for
		/// all other types.
		/// </summary>
		public object Value;
	}

	/// <summary>
	/// Compiles the generated code with Roslyn and runs it in a collectible
	/// AssemblyLoadContext, which is unloaded after each calculation.
	/// </summary>
	public static class CalcWorker
	{
		/// <summary>
		/// Assemblies the calculation code can use. Loaded once and reused,
		/// which keeps compiles fast.
		/// </summary>
		private static readonly Lazy<MetadataReference[]> References =
			new Lazy<MetadataReference[]>(LoadReferences);

		private static readonly string[] ReferenceNames =
		{
			"System.Private.CoreLib",
			"System.Runtime",
			"System.Collections",
			"System.Linq",
			"System.Runtime.Numerics",
		};

		private static MetadataReference[] LoadReferences()
		{
			string[] platformAssemblies =
				((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator);

			return platformAssemblies
				.Where(path => ReferenceNames.Contains(Path.GetFileNameWithoutExtension(path)))
				.Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
				.ToArray();
		}

		/// <summary>
		/// Compile and run the source, then unload the compiled code.
		/// </summary>
		public static CalcResult Calculate(string fullSource)
		{
			CalcResult calcResult = new CalcResult();

			byte[] image = Compile(fullSource, calcResult);
			if (image != null)
			{
				Run(image, calcResult);
			}

			return calcResult;
		}

		private static byte[] Compile(string fullSource, CalcResult calcResult)
		{
			SyntaxTree tree = CSharpSyntaxTree.ParseText(
				fullSource, new CSharpParseOptions(LanguageVersion.Latest));

			CSharpCompilation compilation = CSharpCompilation.Create(
				"Calculation",
				new[] { tree },
				References.Value,
				new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

			using (MemoryStream stream = new MemoryStream())
			{
				EmitResult result = compilation.Emit(stream);

				if (!result.Success)
				{
					Diagnostic firstError = result.Diagnostics
						.Where(d => d.Severity == DiagnosticSeverity.Error)
						.OrderBy(d => d.Location.SourceSpan.Start)
						.First();

					calcResult.Error = firstError.GetMessage();
					return null;
				}

				return stream.ToArray();
			}
		}

		// NoInlining keeps every reference to the compiled code inside this
		// method, so nothing holds the load context alive after Unload().
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void Run(byte[] image, CalcResult calcResult)
		{
			AssemblyLoadContext context = new AssemblyLoadContext("Calculation", isCollectible: true);

			try
			{
				Assembly a = context.LoadFromStream(new MemoryStream(image));

				object result;
				try
				{
					Type calcType = a.GetType("Calculator.clsCalculator");
					MethodInfo method = calcType.GetMethod("Calculate");
					result = method.Invoke(null, null);
				}
				catch (TargetInvocationException e)
				{
					calcResult.Error = e.InnerException.Message;
					return;
				}

				if (result == null)
				{
					calcResult.IsNull = true;
					return;
				}

				Type retType = result.GetType();
				calcResult.TypeName = retType.ToString();
				calcResult.Text = result.ToString();

				if (retType.IsPrimitive || retType == typeof(decimal))
				{
					calcResult.Value = result;
				}
			}
			finally
			{
				context.Unload();
			}
		}
	}
}
