namespace Calculator.Core
{
	/// <summary>
	/// A user-defined variable that is declared before the expression is
	/// evaluated, e.g. Type "int", Name "x", Value "5" gives "int x = 5;".
	/// </summary>
	public class Variable
	{
		public string Type;
		public string Name;
		public string Value;

		public Variable(string type, string name, string value)
		{
			Type = type;
			Name = name;
			Value = value;
		}
	}
}
