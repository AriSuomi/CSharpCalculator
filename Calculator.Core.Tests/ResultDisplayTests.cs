using Calculator.Core;

namespace Calculator.Core.Tests;

/// <summary>
/// Expressions and the texts the calculator shows for them, with "Use comma"
/// off and on. The expected values were recorded from the WinForms app
/// before the logic moved into Calculator.Core.
/// </summary>
/// <remarks>
/// Binary strings end with a space; that's how the formatting has always
/// worked. Char "??" means no char is shown.
/// </remarks>
public class ResultDisplayTests
{
	public static IEnumerable<object[]> Cases => new List<object[]>
	{
		// expression, useComma, value label, value, type, hex, binary, char, error
		new object[] { "1 + 2", false, "Decimal:", "3", "System.Int32", "0x0000 0003", "00000000 00000000 00000000 00000011 ", "\u0003", "" },
		new object[] { "-5", false, "Decimal:", "-5", "System.Int32", "0xFFFF FFFB", "11111111 11111111 11111111 11111011 ", "??", "" },
		new object[] { "0", false, "Decimal:", "0", "System.Int32", "0x0000 0000", "00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "long.MaxValue", false, "Decimal:", "9223372036854775807", "System.Int64", "0x7FFF FFFF FFFF FFFF", "01111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "long.MinValue", false, "Decimal:", "-9223372036854775808", "System.Int64", "0x8000 0000 0000 0000", "10000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "ulong.MaxValue", false, "Decimal:", "18446744073709551615", "System.UInt64", "0xFFFFFFFFFFFFFFFF", "11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "(ulong)65", false, "Decimal:", "65", "System.UInt64", "0x0000000000000041", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 01000001 ", "A", "" },
		new object[] { "3000000000u", false, "Decimal:", "3000000000", "System.UInt32", "0xB2D0 5E00", "10110010 11010000 01011110 00000000 ", "??", "" },
		new object[] { "(byte)200", false, "Decimal:", "200", "System.Byte", "0xC8", "11001000 ", "\u00C8", "" },
		new object[] { "(sbyte)-1", false, "Decimal:", "-1", "System.SByte", "0xFF", "11111111 ", "??", "" },
		new object[] { "(short)-2", false, "Decimal:", "-2", "System.Int16", "0xFFFE", "11111111 11111110 ", "??", "" },
		new object[] { "(ushort)65535", false, "Decimal:", "65535", "System.UInt16", "0xFFFF", "11111111 11111111 ", "\uFFFF", "" },
		new object[] { "'A'", false, "Integer:", "65", "System.Char", "0x41", "00000000 01000001 ", "A", "" },
		new object[] { "'\\u20AC'", false, "Integer:", "8364", "System.Char", "0x20AC", "00100000 10101100 ", "\u20AC", "" },
		new object[] { "true", false, "Boolean:", "True", "System.Boolean", "0x1", "1 ", "??", "" },
		new object[] { "false", false, "Boolean:", "False", "System.Boolean", "0x0", "0 ", "??", "" },
		new object[] { "1.5f", false, "Decimal:", "1.5", "System.Single", "0x3FC00000", "00111111 11000000 00000000 00000000 ", "??", "" },
		new object[] { "-2.5", false, "Decimal:", "-2.5", "System.Double", "0xC004000000000000", "11000000 00000100 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "Math.PI", false, "Decimal:", "3.141592653589793", "System.Double", "0x400921FB54442D18", "01000000 00001001 00100001 11111011 01010100 01000100 00101101 00011000 ", "??", "" },
		new object[] { "1.5m", false, "Decimal:", "1.5", "System.Decimal", "0x0001000000000000000000000000000F", "00000000 00000001 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00001111 ", "??", "" },
		new object[] { "-0.1m", false, "Decimal:", "-0.1", "System.Decimal", "0x80010000000000000000000000000001", "10000000 00000001 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000001 ", "??", "" },
		new object[] { "decimal.MaxValue", false, "Decimal:", "79228162514264337593543950335", "System.Decimal", "0x00000000FFFFFFFFFFFFFFFFFFFFFFFF", "00000000 00000000 00000000 00000000 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "\"abc\"", false, "Decimal:", "abc", "System.String", "??", "??", "??", "" },
		new object[] { "null", false, "Decimal:", "null", "null", "??", "??", "??", "" },
		new object[] { "new DateTime(2026,1,2)", false, "Decimal:", "2.1.2026 0.00.00", "System.DateTime", "??", "??", "??", "" },
		new object[] { "new int[2]", false, "Decimal:", "System.Int32[]", "System.Int32[]", "??", "??", "??", "" },
		new object[] { "DayOfWeek.Monday", false, "Decimal:", "Monday", "System.DayOfWeek", "??", "??", "??", "" },
		new object[] { "(IntPtr)42", false, "Decimal:", "42", "System.IntPtr", "0x0000 0000 0000 002A", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 00101010 ", "*", "" },
		new object[] { "b(101)", false, "Decimal:", "5", "System.UInt64", "0x0000000000000005", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000101 ", "\u0005", "" },
		new object[] { "b(\"11111111\")", false, "Decimal:", "255", "System.UInt64", "0x00000000000000FF", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 11111111 ", "\u00FF", "" },
		new object[] { "1,5", false, "Decimal:", "??", "??", "??", "??", "??", "; expected" },
		new object[] { "Math.Max(1, 2,5)", false, "Decimal:", "??", "??", "??", "??", "??", "No overload for method 'Max' takes 3 arguments" },
		new object[] { "1 +", false, "Decimal:", "??", "??", "??", "??", "??", "Invalid expression term ';'" },
		new object[] { "1 / int.Parse(\"0\")", false, "Decimal:", "??", "??", "??", "??", "??", "Attempted to divide by zero." },
		new object[] { "b(\"\")", false, "Decimal:", "??", "??", "??", "??", "??", "b() needs at least one binary digit." },
		new object[] { "1 + 2", true, "Decimal:", "3", "System.Int32", "0x0000 0003", "00000000 00000000 00000000 00000011 ", "\u0003", "" },
		new object[] { "-5", true, "Decimal:", "-5", "System.Int32", "0xFFFF FFFB", "11111111 11111111 11111111 11111011 ", "??", "" },
		new object[] { "0", true, "Decimal:", "0", "System.Int32", "0x0000 0000", "00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "long.MaxValue", true, "Decimal:", "9223372036854775807", "System.Int64", "0x7FFF FFFF FFFF FFFF", "01111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "long.MinValue", true, "Decimal:", "-9223372036854775808", "System.Int64", "0x8000 0000 0000 0000", "10000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "ulong.MaxValue", true, "Decimal:", "18446744073709551615", "System.UInt64", "0xFFFFFFFFFFFFFFFF", "11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "(ulong)65", true, "Decimal:", "65", "System.UInt64", "0x0000000000000041", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 01000001 ", "A", "" },
		new object[] { "3000000000u", true, "Decimal:", "3000000000", "System.UInt32", "0xB2D0 5E00", "10110010 11010000 01011110 00000000 ", "??", "" },
		new object[] { "(byte)200", true, "Decimal:", "200", "System.Byte", "0xC8", "11001000 ", "\u00C8", "" },
		new object[] { "(sbyte)-1", true, "Decimal:", "-1", "System.SByte", "0xFF", "11111111 ", "??", "" },
		new object[] { "(short)-2", true, "Decimal:", "-2", "System.Int16", "0xFFFE", "11111111 11111110 ", "??", "" },
		new object[] { "(ushort)65535", true, "Decimal:", "65535", "System.UInt16", "0xFFFF", "11111111 11111111 ", "\uFFFF", "" },
		new object[] { "'A'", true, "Integer:", "65", "System.Char", "0x41", "00000000 01000001 ", "A", "" },
		new object[] { "'\\u20AC'", true, "Integer:", "8364", "System.Char", "0x20AC", "00100000 10101100 ", "\u20AC", "" },
		new object[] { "true", true, "Boolean:", "True", "System.Boolean", "0x1", "1 ", "??", "" },
		new object[] { "false", true, "Boolean:", "False", "System.Boolean", "0x0", "0 ", "??", "" },
		new object[] { "1.5f", true, "Decimal:", "1,5", "System.Single", "0x3FC00000", "00111111 11000000 00000000 00000000 ", "??", "" },
		new object[] { "-2.5", true, "Decimal:", "-2,5", "System.Double", "0xC004000000000000", "11000000 00000100 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "Math.PI", true, "Decimal:", "3,141592653589793", "System.Double", "0x400921FB54442D18", "01000000 00001001 00100001 11111011 01010100 01000100 00101101 00011000 ", "??", "" },
		new object[] { "1.5m", true, "Decimal:", "1,5", "System.Decimal", "0x0001000000000000000000000000000F", "00000000 00000001 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00001111 ", "??", "" },
		new object[] { "-0.1m", true, "Decimal:", "-0,1", "System.Decimal", "0x80010000000000000000000000000001", "10000000 00000001 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000001 ", "??", "" },
		new object[] { "decimal.MaxValue", true, "Decimal:", "79228162514264337593543950335", "System.Decimal", "0x00000000FFFFFFFFFFFFFFFFFFFFFFFF", "00000000 00000000 00000000 00000000 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 11111111 ", "??", "" },
		new object[] { "\"abc\"", true, "Decimal:", "abc", "System.String", "??", "??", "??", "" },
		new object[] { "null", true, "Decimal:", "null", "null", "??", "??", "??", "" },
		new object[] { "new DateTime(2026,1,2)", true, "Decimal:", "??", "??", "??", "??", "??", "Argument 1: cannot convert from 'double' to 'long'" },
		new object[] { "new int[2]", true, "Decimal:", "System.Int32[]", "System.Int32[]", "??", "??", "??", "" },
		new object[] { "DayOfWeek.Monday", true, "Decimal:", "Monday", "System.DayOfWeek", "??", "??", "??", "" },
		new object[] { "(IntPtr)42", true, "Decimal:", "42", "System.IntPtr", "0x0000 0000 0000 002A", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 00101010 ", "*", "" },
		new object[] { "b(101)", true, "Decimal:", "5", "System.UInt64", "0x0000000000000005", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 00000101 ", "\u0005", "" },
		new object[] { "b(\"11111111\")", true, "Decimal:", "255", "System.UInt64", "0x00000000000000FF", "00000000 00000000 00000000 00000000 00000000 00000000 00000000 11111111 ", "\u00FF", "" },
		new object[] { "1,5", true, "Decimal:", "1,5", "System.Double", "0x3FF8000000000000", "00111111 11111000 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "Math.Max(1, 2,5)", true, "Decimal:", "2,5", "System.Double", "0x4004000000000000", "01000000 00000100 00000000 00000000 00000000 00000000 00000000 00000000 ", "??", "" },
		new object[] { "1 +", true, "Decimal:", "??", "??", "??", "??", "??", "Invalid expression term ';'" },
		new object[] { "1 / int.Parse(\"0\")", true, "Decimal:", "??", "??", "??", "??", "??", "Attempted to divide by zero." },
		new object[] { "b(\"\")", true, "Decimal:", "??", "??", "??", "??", "??", "b() needs at least one binary digit." },
	};

	[Theory]
	[InlineData("\"hello, world\"", false, "hello, world")]
	[InlineData("\"1,5\".Contains(\",\")", true, "True")]
	[InlineData("@\"1,5\"", true, "1,5")]
	[InlineData("\"\"\"1,5\"\"\"", true, "1,5")]
	[InlineData("$\"1,5 {2 * (1,5)}\"", true, "1,5 3")]
	[InlineData("$\"{1,5}\"", true, "    1")]
	public void Preserves_text_and_interpolation(string expression, bool useComma, string expected)
	{
		ResultDisplay result = TestCulture.Calculate(expression, useComma);
		Assert.Equal("", result.Error);
		Assert.Equal(expected, result.Value);
	}

	[Theory]
	[InlineData(false, "-2.5")]
	[InlineData(true, "-2,5")]
	public void Negative_result_can_be_used_as_input(bool useComma, string expected)
	{
		ResultDisplay first = TestCulture.Calculate("-2.5", useComma);
		Assert.Equal(expected, first.Value);
		ResultDisplay second = TestCulture.Calculate(first.Value, useComma);
		Assert.Equal("", second.Error);
		Assert.Equal(expected, second.Value);
	}

	[Theory]
	[MemberData(nameof(Cases))]
	public void Shows_expected_result(string expression, bool useComma,
		string valueLabel, string value, string typeName, string hex, string binary, string ch, string error)
	{
		ResultDisplay r = TestCulture.Calculate(expression, useComma);

		Assert.Equal(
			(valueLabel, value, typeName, hex, binary, ch, error),
			(r.ValueLabel, r.Value, r.TypeName, r.Hex, r.Binary, r.Char, r.Error));
	}
}
