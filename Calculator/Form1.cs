using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calculator.Core;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
			if (global::Calculator.Properties.Settings.Default.NeedUpdate)
			{
				global::Calculator.Properties.Settings.Default.Upgrade();
				global::Calculator.Properties.Settings.Default.NeedUpdate = false;
				global::Calculator.Properties.Settings.Default.Save();
			}

			InitializeComponent();

			// Load Roslyn in the background so the first calculation is fast.
			Task.Run(ExpressionCalculator.WarmUp);

			// The designer sets checkOnTop.Checked from the saved setting before
			// the CheckedChanged handler is attached, so apply it here.
			TopMost = checkOnTop.Checked;

			this.Height = 235;
			this.Text += System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

		private void button1_Click(object sender, EventArgs e)
		{
			calculate();
		}

		/// <summary>
		/// Execute the entered expression and show the results.
		/// </summary>
		private void calculate()
		{
			if (codeBox.Text.Length == 0)
			{
				return;
			}

			ResultDisplay result = ExpressionCalculator.Calculate(
				codeBox.Text,
				GetVariables(),
				global::Calculator.Properties.Settings.Default.UseComma);

			txtCurrType.Text = result.ValueLabel;
			txtCurrTypRes.Text = result.Value;
			txtType.Text = result.TypeName;
			txtHexRes.Text = result.Hex;
			txtBinRes.Text = result.Binary;
			txtCharRes.Text = result.Char;
			txtError.Text = result.Error;
		}

		/// <summary>
		/// The variables from the variable table. Rows with an empty type,
		/// name or value are skipped.
		/// </summary>
		private List<Variable> GetVariables()
		{
			List<Variable> variables = new List<Variable>();

			foreach (DataGridViewRow row in varTable.Rows)
			{
				object type = row.Cells["varType"].Value;
				object name = row.Cells["varName"].Value;
				object value = row.Cells["varValue"].Value;

				if (type != null && name != null && value != null)
				{
					variables.Add(new Variable(type.ToString(), name.ToString(), value.ToString()));
				}
			}

			return variables;
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

        /// <summary>
        /// Handle enter key press in the edit box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void codeBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				calculate();
				e.Handled = true;
			}
		}

        /// <summary>
        /// Show or hide the variables.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			if (checkShowVars.Checked == true)
			{
				varTable.Visible = true;
				if (this.Height < 378)
				{
					this.Height = 378;
				}
				this.MinimumSize = new System.Drawing.Size(329, 378);
			}
			else
			{
				varTable.Visible = false;
				this.MinimumSize = new System.Drawing.Size(329, 235);
				this.Height = 235;
			}
		}

        /// <summary>
        /// Exit the application.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

        /// <summary>
        /// Recalculate after variable value change.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void varTable_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			calculate();
		}

		private void checkUseComma_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			global::Calculator.Properties.Settings.Default.Save();
		}

		private void varTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void checkOnTop_CheckedChanged(object sender, EventArgs e)
		{
			TopMost = checkOnTop.Checked;
		}
	}
}
