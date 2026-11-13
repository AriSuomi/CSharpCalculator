using System.Globalization;
using Calculator.Core;

namespace Calculator.Core.Tests;

/// <summary>
/// Runs calculations with a fixed culture, so the expected texts don't depend
/// on the machine's regional settings. Numbers are formatted as in Finland
/// (decimal comma, which is what the "Use comma" option is for); compiler
/// messages are in English.
/// </summary>
internal static class TestCulture
{
	public static ResultDisplay Calculate(string expression, bool useComma, params Variable[] variables)
	{
		CultureInfo culture = CultureInfo.CurrentCulture;
		CultureInfo uiCulture = CultureInfo.CurrentUICulture;

		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("fi-FI");
			CultureInfo.CurrentUICulture = new CultureInfo("en-US");
			return ExpressionCalculator.Calculate(expression, variables, useComma);
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
			CultureInfo.CurrentUICulture = uiCulture;
		}
	}
}
