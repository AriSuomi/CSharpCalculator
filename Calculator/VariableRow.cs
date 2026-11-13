using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Calculator
{
	/// <summary>
	/// One row in the variable table. Raises PropertyChanged when the user
	/// edits it, so the window can recalculate.
	/// </summary>
	public class VariableRow : INotifyPropertyChanged
	{
		/// <summary>Types offered in the Type column.</summary>
		public static string[] Types { get; } =
		{
			"char", "byte", "UInt16", "UInt32", "sbyte", "Int16", "Int32", "decimal", "double", "float",
		};

		private string name;
		private string type;
		private string value;

		public string Name
		{
			get { return name; }
			set { Set(ref name, value); }
		}

		public string Type
		{
			get { return type; }
			set { Set(ref type, value); }
		}

		public string Value
		{
			get { return value; }
			set { Set(ref this.value, value); }
		}

		/// <summary>True when name, type and value are all filled in.</summary>
		public bool IsComplete
		{
			get { return !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(value); }
		}

		/// <summary>True when nothing has been filled in.</summary>
		public bool IsEmpty
		{
			get { return string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type) && string.IsNullOrEmpty(value); }
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void Set(ref string field, string newValue, [CallerMemberName] string propertyName = null)
		{
			if (field == newValue)
			{
				return;
			}

			field = newValue;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
