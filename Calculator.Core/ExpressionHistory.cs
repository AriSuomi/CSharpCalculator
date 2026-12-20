using System.Collections.Generic;

namespace Calculator.Core
{
	/// <summary>Recall for one expression editor. The position after the last entry holds the draft.</summary>
	public sealed class ExpressionHistory
	{
		private readonly List<string> entries = new List<string>();
		private int position;
		private string draft = "";

		public void Record(string expression)
		{
			if (string.IsNullOrWhiteSpace(expression))
			{
				return;
			}

			if (entries.Count == 0 || entries[entries.Count - 1] != expression)
			{
				entries.Add(expression);
			}
			position = entries.Count;
			draft = "";
		}

		/// <summary>Returns the previous entry, or null at the beginning of history.</summary>
		public string Previous(string currentText)
		{
			if (position == 0)
			{
				return null;
			}
			if (position == entries.Count)
			{
				draft = currentText ?? "";
				// Calculate leaves the submitted expression in the editor.
				if (position > 1 && draft == entries[position - 1])
				{
					position--;
				}
			}
			return entries[--position];
		}

		/// <summary>Returns the next entry or draft, or null if already at the draft.</summary>
		public string Next()
		{
			if (position == entries.Count)
			{
				return null;
			}
			position++;
			return position == entries.Count ? draft : entries[position];
		}
	}
}
