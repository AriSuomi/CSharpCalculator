using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calculator.Core;

namespace Calculator
{
	public partial class Form1 : Form
	{
		private readonly AppSettings settings;
		private readonly WindowCalculation calculation = new WindowCalculation();

		public Form1()
		{
			InitializeComponent();
			ActiveControl = codeBox;
			Task.Run(ExpressionCalculator.WarmUp);

			Icon = new Icon(typeof(Form1), "AppIcon.ico");
			settings = AppSettings.Load();
			checkUseComma.Checked = settings.UseComma;
			checkOnTop.Checked = settings.AlwaysOnTop;
			Height = MinimumSize.Height;
			Text += Assembly.GetExecutingAssembly().GetName().Version.ToString();
		}

		private Task CalculateAsync(bool recordHistory = false)
		{
			List<Variable> variables = new List<Variable>();
			foreach (DataGridViewRow row in varTable.Rows)
			{
				string type = row.Cells[varType.Index].Value as string;
				string name = row.Cells[varName.Index].Value as string;
				string value = row.Cells[varValue.Index].Value as string;
				if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(value))
				{
					variables.Add(new Variable(type, name, value));
				}
			}

			return calculation.RunAsync(codeBox.Text, variables, checkUseComma.Checked, DisplayResult, recordHistory);
		}

		private void DisplayResult(ResultDisplay result)
		{
			txtCurrType.Text = result.ValueLabel;
			txtCurrTypRes.Text = result.Value;
			txtType.Text = result.TypeName;
			txtHexRes.Text = result.Hex;
			txtBinRes.Text = result.Binary;
			txtCharRes.Text = result.Char;
			txtError.Text = result.Error;
		}

		private async void button1_Click(object sender, EventArgs e)
		{
			codeBox.Focus();
			await CalculateAsync(recordHistory: true);
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (codeBox.Focused && (keyData == Keys.Up || keyData == Keys.Down))
			{
				string text = keyData == Keys.Up ? calculation.History.Previous(codeBox.Text) : calculation.History.Next();
				if (text != null)
				{
					codeBox.Text = text;
					codeBox.Select(text.Length, 0);
				}
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private async void codeBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				e.Handled = true;
				await CalculateAsync(recordHistory: true);
			}
		}

		private void VarTable_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (varTable.IsCurrentCellDirty && varTable.CurrentCell?.OwningColumn == varType)
			{
				varTable.CommitEdit(DataGridViewDataErrorContexts.Commit);
			}
		}

		private async void CalculationInputChanged(object sender, EventArgs e)
		{
			await CalculateAsync();
		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			varTable.Visible = checkShowVars.Checked;
			MinimumSize = LogicalToDeviceUnits(new Size(329, checkShowVars.Checked ? 378 : 235));
			if (!checkShowVars.Checked)
			{
				Height = MinimumSize.Height;
			}
		}

		private void checkOnTop_CheckedChanged(object sender, EventArgs e)
		{
			TopMost = checkOnTop.Checked;
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			calculation.Invalidate();
			settings.UseComma = checkUseComma.Checked;
			settings.AlwaysOnTop = checkOnTop.Checked;
			settings.Save();
		}
	}
}
