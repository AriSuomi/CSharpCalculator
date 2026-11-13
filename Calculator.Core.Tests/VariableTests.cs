using Calculator.Core;

namespace Calculator.Core.Tests;

public class VariableTests
{
	private static readonly Variable[] Variables =
	{
		new Variable("int", "x", "5"),
		new Variable("double", "y", "2,5"),
		new Variable("string", "s", "\"a,b\""),
	};

	[Fact]
	public void Variables_are_declared_before_the_expression()
	{
		ResultDisplay r = TestCulture.Calculate("x * y", true, Variables);

		Assert.Equal("", r.Error);
		Assert.Equal("12,5", r.Value);
		Assert.Equal("System.Double", r.TypeName);
	}

	[Fact]
	public void Use_comma_converts_decimal_commas_in_values_but_not_in_strings()
	{
		string source = ExpressionCalculator.BuildSource("x * y", Variables, useComma: true);

		Assert.Contains("int x = 5;", source);
		Assert.Contains("double y = 2.5;", source);
		Assert.Contains("string s = \"a,b\";", source);

		Assert.Equal("a,b5", TestCulture.Calculate("s + x", true, Variables).Value);
	}

	[Fact]
	public void Decimal_comma_in_a_value_is_an_error_without_use_comma()
	{
		ResultDisplay r = TestCulture.Calculate("x * y", false, Variables);

		Assert.Equal("Identifier expected", r.Error);
		Assert.Equal("??", r.Value);
	}

	[Fact]
	public void Undefined_variable_is_an_error()
	{
		ResultDisplay r = TestCulture.Calculate("x + 1", false);

		Assert.Equal("The name 'x' does not exist in the current context", r.Error);
	}
}
