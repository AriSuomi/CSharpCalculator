using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Calculator.Core
{
	/// <summary>
	/// Evaluates a C# expression, with optional variables, and returns the
	/// texts to show for the result.
	/// </summary>
	public static class ExpressionCalculator
	{
		/// <summary>
		/// Start of the generated source: the class and the b() helpers that
		/// expressions can use.
		/// </summary>
		private const string BeginCode =
			@"
			using System;
			using System.Linq;

			namespace Calculator
			{
				public class clsCalculator
				{
					public clsCalculator()
					{

					}

					private static UInt64 b(UInt64 binaryValue)
					{
						UInt64 result = 0;
						int bit = 0;

						while (binaryValue != 0)
						{
							UInt64 digit = binaryValue % 10;
							if (digit > 1)
							{
								throw new ArgumentException(""b() accepts only the digits 0 and 1."");
							}
							if (digit == 1)
							{
								result |= ((UInt64) 1) << bit;
							}

							bit++;
							binaryValue /= 10;
						}

						return result;
					}

					private static UInt64 b(string binaryValue)
					{
						if (binaryValue.Length == 0)
						{
							throw new ArgumentException(""b() needs at least one binary digit."");
						}
						if (binaryValue.Length > 64)
						{
							throw new OverflowException(""b() accepts at most 64 binary digits."");
						}

						UInt64 result = 0;
						int bitIndex = 0;

						for (int i = binaryValue.Length - 1; i >= 0; i--)
						{
							char c = binaryValue[i];
							if (c == '1')
							{
								result |= ((UInt64)1) << bitIndex;
							}
							else if (c != '0')
							{
								throw new ArgumentException(""b() accepts only the digits 0 and 1."");
							}
							bitIndex++;
						}

						return result;
					}
			";

		/// <summary>End of the generated source.</summary>
		private const string EndCode =
			@"	}
			}";

		/// <summary>
		/// Compile a dummy calculation, so Roslyn is loaded and ready before
		/// the user's first calculation. Call it on a background thread at
		/// startup.
		/// </summary>
		public static void WarmUp()
		{
			CalcWorker.Calculate(BeginCode
				+ "public static object Calculate() { return b(\"1\") + 1; }"
				+ EndCode);
		}

		/// <summary>
		/// Evaluate the expression and return the texts to show.
		/// </summary>
		/// <param name="expression">C# expression, e.g. "1 + 2".</param>
		/// <param name="variables">Variables declared before the expression.</param>
		/// <param name="useComma">
		/// True when the user writes decimal commas ("1,5"), which are turned
		/// into points before compiling. Also keeps commas in the shown value.
		/// </param>
		public static ResultDisplay Calculate(string expression, IEnumerable<Variable> variables, bool useComma)
		{
			ResultDisplay display = new ResultDisplay();
			CalcResult calcResult;

			try
			{
				// Compiles with Roslyn and runs in a collectible load context
				// that is unloaded afterwards, so compiled code doesn't pile
				// up in memory.
				calcResult = CalcWorker.Calculate(BuildSource(expression, variables, useComma));
			}
			catch (Exception e)
			{
				display.Error = e.Message;
				return display;
			}

			if (calcResult.Error != null)
			{
				display.Error = calcResult.Error;
				return display;
			}

			ResultFormatter.Fill(display, calcResult, useComma);
			return display;
		}

		/// <summary>
		/// Build the full source that is compiled for the expression.
		/// </summary>
		public static string BuildSource(string expression, IEnumerable<Variable> variables, bool useComma)
		{
			StringBuilder code = new StringBuilder();

			if (useComma)
			{
				expression = CommaToDecimalPoint(expression);
			}

			code.Append(BeginCode);
			code.Append("public static object Calculate()\r\n");
			code.Append("{\r\n");

			foreach (Variable variable in variables)
			{
				string value = variable.Value;

				if (useComma)
				{
					value = CommaToDecimalPoint(value);
				}

				code.Append(variable.Type);
				code.Append(" ");
				code.Append(variable.Name);
				code.Append(" = ");
				code.Append(value);
				code.Append(";\r\n");
			}

			code.Append("return ");
			code.Append(expression);
			code.Append(";\r\n");
			code.Append("}\r\n");
			code.Append(EndCode);

			return code.ToString();
		}

		/// <summary>
		/// Replace decimal commas with points, but only commas that sit
		/// directly between two digits ("1,5" -> "1.5"). Argument separators
		/// such as "Max(1, 2)" are left alone. "Max(1,2)" is still ambiguous
		/// and becomes "Max(1.2)".
		/// </summary>
		private static string CommaToDecimalPoint(string text)
		{
			if (!text.Contains(','))
			{
				return text;
			}

			// A decimal comma makes the original C# syntactically invalid, so
			// include tokens the parser moved into skipped-token trivia.
			var expression = SyntaxFactory.ParseExpression(text);
			var converted = new StringBuilder(text);
			foreach (SyntaxToken token in expression.DescendantTokens(descendIntoTrivia: true))
			{
				if (!token.IsKind(SyntaxKind.CommaToken) || token.Parent is InterpolationAlignmentClauseSyntax)
				{
					continue;
				}

				int index = token.SpanStart;
				if (index > 0 && index + 1 < text.Length &&
					char.IsAsciiDigit(text[index - 1]) && char.IsAsciiDigit(text[index + 1]))
				{
					converted[index] = '.';
				}
			}
			return converted.ToString();
		}
	}
}
