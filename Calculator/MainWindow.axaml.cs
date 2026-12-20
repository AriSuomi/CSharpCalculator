using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Calculator.Core;

namespace Calculator
{
	public partial class MainWindow : Window
	{
		private readonly AppSettings settings;
		private readonly ObservableCollection<VariableRow> variables = new ObservableCollection<VariableRow>();

		private readonly WindowCalculation calculation = new WindowCalculation();

		public MainWindow()
		{
			InitializeComponent();

			// Load Roslyn in the background so the first calculation is fast.
			Task.Run(ExpressionCalculator.WarmUp);

			settings = AppSettings.Load();
			useCommaCheck.IsChecked = settings.UseComma;
			onTopCheck.IsChecked = settings.AlwaysOnTop;

			Title += Assembly.GetExecutingAssembly().GetName().Version.ToString();

			AddEmptyVariableRow();
			varTable.ItemsSource = variables;

			// Tunnel, so Enter is seen before the text box handles it.
			codeBox.AddHandler(KeyDownEvent, CodeBox_KeyDown, RoutingStrategies.Tunnel);

			// Tunnel, so typing and keys on a selected cell are seen before the
			// grid handles them.
			varTable.AddHandler(TextInputEvent, VarTable_TextInput, RoutingStrategies.Tunnel);
			varTable.AddHandler(KeyDownEvent, VarTable_PreviewKeyDown, RoutingStrategies.Tunnel);
		}

		/// <summary>
		/// Execute the entered expression and show the results.
		/// </summary>
		private Task CalculateAsync(bool recordHistory = false)
		{
			return calculation.RunAsync(codeBox.Text, GetVariables(), useCommaCheck.IsChecked == true, DisplayResult, recordHistory);
		}

		private void DisplayResult(ResultDisplay result)
		{
			valueLabel.Text = result.ValueLabel;
			valueBox.Text = result.Value;
			typeBox.Text = result.TypeName;
			hexBox.Text = result.Hex;
			binaryBox.Text = result.Binary;
			charBox.Text = result.Char;
			errorText.Text = result.Error;
		}

		/// <summary>
		/// The variables from the variable table. Rows with an empty type,
		/// name or value are skipped.
		/// </summary>
		private List<Variable> GetVariables()
		{
			return variables
				.Where(row => row.IsComplete)
				.Select(row => new Variable(row.Type, row.Name, row.Value))
				.ToList();
		}

		private async void CalculateButton_Click(object sender, RoutedEventArgs e)
		{
			codeBox.Focus();
			await CalculateAsync(recordHistory: true);
		}

		private async void CodeBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				e.Handled = true;
				await CalculateAsync(recordHistory: true);
			}
			else if (e.KeyModifiers == KeyModifiers.None && (e.Key == Key.Up || e.Key == Key.Down))
			{
				e.Handled = true;
				string text = e.Key == Key.Up ? calculation.History.Previous(codeBox.Text) : calculation.History.Next();
				if (text != null)
				{
					codeBox.Text = text;
					codeBox.CaretIndex = text.Length;
				}
			}
		}

		/// <summary>
		/// Show or hide the variable table, and fit the window height to it.
		/// </summary>
		private void ShowVarsCheck_IsCheckedChanged(object sender, RoutedEventArgs e)
		{
			// Allow shrinking when the table is hidden; the new minimum is set
			// once the window has been fitted to its content.
			MinHeight = 0;

			varTable.IsVisible = showVarsCheck.IsChecked == true;

			// Resizing the window by hand turns automatic sizing off; turn it
			// back on so the window grows or shrinks with the table.
			SizeToContent = SizeToContent.Height;
			SetMinHeightToContent();
		}

		private void Window_Opened(object sender, EventArgs e)
		{
			SetMinHeightToContent();
			codeBox.Focus();
		}

		/// <summary>
		/// Make the window's current height, which fits its content, the
		/// minimum height. Runs after layout, once the height is known.
		/// </summary>
		private void SetMinHeightToContent()
		{
			Dispatcher.UIThread.Post(() => MinHeight = ClientSize.Height, DispatcherPriority.Background);
		}

		private async void UseCommaCheck_IsCheckedChanged(object sender, RoutedEventArgs e)
		{
			await CalculateAsync();
		}

		private void OnTopCheck_IsCheckedChanged(object sender, RoutedEventArgs e)
		{
			Topmost = onTopCheck.IsChecked == true;
		}

		/// <summary>
		/// Add an empty row at the end of the variable table, for entering a
		/// new variable.
		/// </summary>
		private void AddEmptyVariableRow()
		{
			VariableRow row = new VariableRow();
			row.PropertyChanged += VariableRow_PropertyChanged;
			variables.Add(row);
		}

		/// <summary>
		/// Recalculate after a variable changes. Filling in the last (empty)
		/// row adds a new empty row below it.
		/// </summary>
		private async void VariableRow_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (sender == variables[variables.Count - 1] && !((VariableRow)sender).IsEmpty)
			{
				AddEmptyVariableRow();
			}

			await CalculateAsync();
		}

		/// <summary>
		/// Delete removes the selected variable. The empty last row stays.
		/// </summary>
		private async void VarTable_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Delete || !(varTable.SelectedItem is VariableRow row))
			{
				return;
			}

			e.Handled = true;
			if (row != variables[variables.Count - 1])
			{
				row.PropertyChanged -= VariableRow_PropertyChanged;
				variables.Remove(row);
				await CalculateAsync();
			}
		}

		/// <summary>
		/// Text typed on a selected Name or Value cell that isn't being edited
		/// yet. It becomes the cell's new text once the editor has opened.
		/// </summary>
		private string typedText;

		/// <summary>
		/// Typing on a selected Name or Value cell starts editing it, like in
		/// a WinForms grid. The typed text replaces the cell's contents.
		/// </summary>
		private void VarTable_TextInput(object sender, TextInputEventArgs e)
		{
			// Already editing, or the type dropdown has the keyboard: they
			// handle the typing themselves.
			if (e.Source is TextBox || e.Source is ComboBox
				|| string.IsNullOrEmpty(e.Text) || char.IsControl(e.Text[0]))
			{
				return;
			}

			if (varTable.CurrentColumn is DataGridTemplateColumn)
			{
				// Type column: select a type by its first letter.
				SelectTypeByLetter(e.Text[0]);
				e.Handled = true;
				return;
			}

			if (!(varTable.CurrentColumn is DataGridTextColumn))
			{
				return;
			}

			typedText = e.Text;
			if (varTable.BeginEdit())
			{
				e.Handled = true;
			}
			typedText = null;
		}

		/// <summary>
		/// Put the typed text into the cell's editor when editing was started
		/// by typing.
		/// </summary>
		private void VarTable_PreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e)
		{
			if (typedText != null && e.EditingElement is TextBox editor)
			{
				editor.Text = typedText;
				editor.CaretIndex = editor.Text.Length;
				editor.SelectionStart = editor.SelectionEnd = editor.CaretIndex;
			}
		}

		/// <summary>
		/// On a selected Type cell, F4, Alt+Down or Space opens the type
		/// dropdown, like in a WinForms grid.
		/// </summary>
		private void VarTable_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			// Keys inside an open dropdown or a cell editor are theirs.
			if (e.Source is ComboBox || e.Source is TextBox || !(varTable.CurrentColumn is DataGridTemplateColumn))
			{
				return;
			}

			bool open = e.Key == Key.F4
				|| (e.Key == Key.Down && e.KeyModifiers == KeyModifiers.Alt)
				|| (e.Key == Key.Space && e.KeyModifiers == KeyModifiers.None);

			if (open && GetCurrentTypeComboBox() is ComboBox comboBox)
			{
				comboBox.Focus();
				comboBox.IsDropDownOpen = true;

				// Give the keyboard back to the grid once a type is picked, so
				// the arrow keys move between cells again.
				EventHandler closed = null;
				closed = (s, args) =>
				{
					comboBox.DropDownClosed -= closed;
					varTable.Focus();
				};
				comboBox.DropDownClosed += closed;

				e.Handled = true;
			}
		}

		/// <summary>
		/// The type dropdown in the selected row, or null.
		/// </summary>
		private ComboBox GetCurrentTypeComboBox()
		{
			if (varTable.SelectedItem is VariableRow row)
			{
				return varTable.CurrentColumn.GetCellContent(row) as ComboBox;
			}

			return null;
		}

		/// <summary>
		/// Select the first type starting with the letter. If the selected
		/// type already starts with it, select the next one that does, so
		/// pressing "d" repeatedly goes decimal, double, decimal, ...
		/// </summary>
		private void SelectTypeByLetter(char letter)
		{
			if (!(varTable.SelectedItem is VariableRow row))
			{
				return;
			}

			List<string> matches = VariableRow.Types
				.Where(type => char.ToUpperInvariant(type[0]) == char.ToUpperInvariant(letter))
				.ToList();

			if (matches.Count == 0)
			{
				return;
			}

			int current = matches.IndexOf(row.Type);
			row.Type = matches[(current + 1) % matches.Count];
		}

		private void Window_Closing(object sender, WindowClosingEventArgs e)
		{
			calculation.Invalidate();
			settings.UseComma = useCommaCheck.IsChecked == true;
			settings.AlwaysOnTop = onTopCheck.IsChecked == true;
			settings.Save();
		}
	}
}
