namespace Calculator.Core
{
	/// <summary>
	/// The texts to show for one calculation. Fields that don't apply to the
	/// result keep their "??" default.
	/// </summary>
	public class ResultDisplay
	{
		/// <summary>Label in front of the value: "Decimal:", "Integer:" or "Boolean:".</summary>
		public string ValueLabel = "Decimal:";

		/// <summary>The result value.</summary>
		public string Value = "??";

		/// <summary>Full type name of the result, or "null".</summary>
		public string TypeName = "??";

		/// <summary>The result in hexadecimal, e.g. "0x0000 00FF".</summary>
		public string Hex = "??";

		/// <summary>The result in binary, grouped by byte.</summary>
		public string Binary = "??";

		/// <summary>The result as a character.</summary>
		public string Char = "??";

		/// <summary>Compile or runtime error message, or "" when there is none.</summary>
		public string Error = "";
	}
}
