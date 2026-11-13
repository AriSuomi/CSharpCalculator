using System;
using System.CodeDom.Compiler;
using System.Reflection;

namespace Calculator
{
	/// <summary>
	/// Result of one calculation. Plain serializable data, so it can be
	/// passed back from the calculation AppDomain.
	/// </summary>
	[Serializable]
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
		/// The result itself, only for primitive types and decimal (which
		/// can always cross AppDomains). Null for all other types.
		/// </summary>
		public object Value;
	}

	/// <summary>
	/// Compiles and runs the generated code. Created inside a separate
	/// AppDomain so the compiled assembly can be unloaded afterwards.
	/// </summary>
	public class CalcWorker : MarshalByRefObject
	{
		/// <summary>
		/// Compile and run the source in a new AppDomain, then unload the
		/// domain together with the compiled assembly.
		/// </summary>
		public static CalcResult Calculate(string fullSource)
		{
			AppDomain domain = AppDomain.CreateDomain(
				"Calculation", null, AppDomain.CurrentDomain.SetupInformation);

			try
			{
				CalcWorker worker = (CalcWorker)domain.CreateInstanceAndUnwrap(
					typeof(CalcWorker).Assembly.FullName,
					typeof(CalcWorker).FullName);

				return worker.Run(fullSource);
			}
			finally
			{
				AppDomain.Unload(domain);
			}
		}

		/// <summary>
		/// Runs inside the calculation AppDomain.
		/// </summary>
		public CalcResult Run(string fullSource)
		{
			CalcResult calcResult = new CalcResult();

			Assembly a = CompileAssembly(fullSource, calcResult);
			if (a == null)
			{
				return calcResult;
			}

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
				return calcResult;
			}

			if (result == null)
			{
				calcResult.IsNull = true;
				return calcResult;
			}

			Type retType = result.GetType();
			calcResult.TypeName = retType.ToString();
			calcResult.Text = result.ToString();

			if (retType.IsPrimitive || retType == typeof(decimal))
			{
				calcResult.Value = result;
			}

			return calcResult;
		}

		private static Assembly CompileAssembly(string fullSource, CalcResult calcResult)
		{
			CodeDomProvider compiler = CodeDomProvider.CreateProvider("C#");
			CompilerParameters cp = new CompilerParameters();

			// Load the assembly from memory, so no DLL is left in the temp
			// folder.
			cp.GenerateInMemory = true;

			CompilerResults cr = compiler.CompileAssemblyFromSource(cp, fullSource);

			if (cr.Errors.HasErrors)
			{
				foreach (CompilerError error in cr.Errors)
				{
					if (!error.IsWarning)
					{
						calcResult.Error = error.ErrorText;
						return null;
					}
				}
			}

			return cr.CompiledAssembly;
		}
	}
}
