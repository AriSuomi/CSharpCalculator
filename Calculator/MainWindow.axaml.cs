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
		}

		/// <summary>
		/// Execute the entered expression and show the results.
		/// </summary>
		private void Calculate()
		{
			if (string.IsNullOrEmpty(codeBox.Text))
			{
				return;
			}

			ResultDisplay result = ExpressionCalculator.Calculate(
				codeBox.Text,
				GetVariables(),
				useCommaCheck.IsChecked == true);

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

		private void CalculateButton_Click(object sender, RoutedEventArgs e)
		{
			Calculate();
		}

		private void CodeBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				Calculate();
				e.Handled = true;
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
		}

		/// <summary>
		/// Make the window's current height, which fits its content, the
		/// minimum height. Runs after layout, once the height is known.
		/// </summary>
		private void SetMinHeightToContent()
		{
			Dispatcher.UIThread.Post(() => MinHeight = ClientSize.Height, DispatcherPriority.Background);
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
		private void VariableRow_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (sender == variables[variables.Count - 1] && !((VariableRow)sender).IsEmpty)
			{
				AddEmptyVariableRow();
			}

			Calculate();
		}

		/// <summary>
		/// Delete removes the selected variable. The empty last row stays.
		/// </summary>
		private void VarTable_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Delete || !(varTable.SelectedItem is VariableRow row))
			{
				return;
			}

			if (row != variables[variables.Count - 1])
			{
				row.PropertyChanged -= VariableRow_PropertyChanged;
				variables.Remove(row);
				Calculate();
			}

			e.Handled = true;
		}

		private void Window_Closing(object sender, WindowClosingEventArgs e)
		{
			settings.UseComma = useCommaCheck.IsChecked == true;
			settings.AlwaysOnTop = onTopCheck.IsChecked == true;
			settings.Save();
		}
	}
}
