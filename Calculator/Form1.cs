using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
		private static UInt64 b(UInt64 binaryValue)
		{
			UInt64 result = 0;
			int bit = 0;

			while (binaryValue != 0)
			{
				if ((binaryValue & 0x01) == 0x01)
				{
					result += ((UInt64) 1) << bit;
				}

				bit++;
				binaryValue /= 10;
			}

            return result;
		}

        private static UInt64 b(string binaryValue)
        {
            UInt64 result = 0;
            int bit = binaryValue.Length;
            int bitIndex = 0;

            do
            {
                bit--;
                if ((binaryValue[bit]) == '1')
                {
                    result |= ((UInt64)1) << bitIndex;
                }
                bitIndex++;
            } while (bit != 0);

            return result;
        }

        #region Source code

        private string _begCode =
            @"
            using System;

            namespace Calculator
            {
				public class clsCalculator
				{
					public clsCalculator()
					{

					}

		            private static UInt64 b(UInt64 binaryValue)
		            {
			            UInt64 result = 0;
			            int bit = 0;

			            while (binaryValue != 0)
			            {
				            UInt64 digit = binaryValue % 10;
				            if (digit > 1)
				            {
					            throw new ArgumentException(""b() accepts only the digits 0 and 1."");
				            }
				            if (digit == 1)
				            {
					            result |= ((UInt64) 1) << bit;
				            }

				            bit++;
				            binaryValue /= 10;
			            }

                        return result;
		            }

                    private static UInt64 b(string binaryValue)
                    {
                        if (binaryValue.Length == 0)
                        {
                            throw new ArgumentException(""b() needs at least one binary digit."");
                        }
                        if (binaryValue.Length > 64)
                        {
                            throw new OverflowException(""b() accepts at most 64 binary digits."");
                        }

                        UInt64 result = 0;
                        int bitIndex = 0;

                        for (int i = binaryValue.Length - 1; i >= 0; i--)
                        {
                            char c = binaryValue[i];
                            if (c == '1')
                            {
                                result |= ((UInt64)1) << bitIndex;
                            }
                            else if (c != '0')
                            {
                                throw new ArgumentException(""b() accepts only the digits 0 and 1."");
                            }
                            bitIndex++;
                        }

                        return result;
                    }
				";


		private string _endCode =
			@"	}
            }";


        #endregion


        public Form1()
        {
			if (global::Calculator.Properties.Settings.Default.NeedUpdate)
			{
				global::Calculator.Properties.Settings.Default.Upgrade();
				global::Calculator.Properties.Settings.Default.NeedUpdate = false;
				global::Calculator.Properties.Settings.Default.Save();
			}

			InitializeComponent();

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
			StringBuilder code = new StringBuilder();
			
			if (codeBox.Text.Length == 0)
			{
				return;
			}

			txtCurrType.Text = "Decimal:";
			txtCurrTypRes.Text = "??";
			txtBinRes.Text = "??";
			txtHexRes.Text = "??";
			txtCharRes.Text = "??";
			txtType.Text = "??";
			txtError.Text = "";

			code.Append(_begCode);
			//AppendGetTypeFn(code);
			AppendCalcFn(code);
			//AppendDefCalcFn(code);
			code.Append(_endCode);

			CalcResult calcResult;

			try
			{
				// Compiles and runs in a separate AppDomain that is unloaded
				// afterwards, so compiled assemblies don't pile up in memory.
				calcResult = CalcWorker.Calculate(code.ToString());
			}
			catch (Exception e)
			{
				txtError.Text = e.Message;
				return;
			}

			if (calcResult.Error != null)
			{
				txtError.Text = calcResult.Error;
				return;
			}

			try
			{
				ShowResult(calcResult);
			}
			catch (InvalidCastException)
			{

			}
		}

		private void ShowResult(CalcResult calcResult)
		{
			if (calcResult.IsNull)
			{
				txtType.Text = "null";
				txtCurrTypRes.Text = "null";
				return;
			}

			txtType.Text = calcResult.TypeName;

			string stringResult = calcResult.Text;
			if (global::Calculator.Properties.Settings.Default.UseComma)
			{
				txtCurrTypRes.Text = stringResult;
			}
			else
			{
				txtCurrTypRes.Text = stringResult.Replace(',', '.');
			}

			// Only primitive numeric types and decimal have a hex/binary/char
			// representation, and only those come back with a Value. Others
			// (string, DateTime, arrays, enums, ...) just show their ToString().
			object result = calcResult.Value;
			if (result == null)
			{
				return;
			}

			Type retType = result.GetType();
			int resultSize = Marshal.SizeOf(retType);

			if (retType == typeof(char))
			{
				Int64 intValue = (Int64)(char)result;

				txtCurrType.Text = "Integer:";
				txtCurrTypRes.Text = intValue.ToString();
				txtHexRes.Text = "0x" + intValue.ToString("X");
				// char is 16 bits (Marshal.SizeOf reports 1, so don't use resultSize)
				txtBinRes.Text = GetBinaryString((UInt64)intValue, 16);
				txtCharRes.Text = result.ToString();
			}
			else if (retType == typeof(bool))
			{
				bool boolValue = (bool)result;
				ulong intValue = (ulong)(boolValue ? 1 : 0);

				txtCurrType.Text = "Boolean:";
				txtHexRes.Text = "0x" + intValue.ToString("X");
				txtBinRes.Text = GetBinaryString(intValue, 1);
			}
			else if (retType == typeof(UInt64))
			{
				UInt64 uintResult = (UInt64)result;
				txtHexRes.Text = "0x" + uintResult.ToString("X16");
				txtBinRes.Text = GetBinaryString(uintResult, resultSize * 8);
				if (uintResult <= char.MaxValue && uintResult > char.MinValue)
				{
					char smallValue = Convert.ToChar(uintResult);
					txtCharRes.Text = smallValue.ToString();
				}
			}
			else if (retType == typeof(float))
			{
				float floatValue = (float)result;
				byte[] bytes = BitConverter.GetBytes(floatValue);
				UInt32 intValue = BitConverter.ToUInt32(bytes, 0);
				txtHexRes.Text = "0x" + intValue.ToString("X8");
				txtBinRes.Text = GetBinaryString(bytes);
			}
			else if (retType == typeof(double))
			{
				double floatValue = (double)result;
				byte[] bytes = BitConverter.GetBytes(floatValue);
				UInt64 intValue = BitConverter.ToUInt64(bytes, 0);
				txtHexRes.Text = "0x" + intValue.ToString("X16");
				txtBinRes.Text = GetBinaryString(bytes);
			}
			else if (retType == typeof(decimal))
			{
				decimal decimalValue = (decimal)result;
				byte[] bytes = GetDecimalBytes(decimalValue);
				txtHexRes.Text = "0x"
					+ bytes[15].ToString("X2")
					+ bytes[14].ToString("X2")
					+ bytes[13].ToString("X2")
					+ bytes[12].ToString("X2")
					+ bytes[11].ToString("X2")
					+ bytes[10].ToString("X2")
					+ bytes[9].ToString("X2")
					+ bytes[8].ToString("X2")
					+ bytes[7].ToString("X2")
					+ bytes[6].ToString("X2")
					+ bytes[5].ToString("X2")
					+ bytes[4].ToString("X2")
					+ bytes[3].ToString("X2")
					+ bytes[2].ToString("X2")
					+ bytes[1].ToString("X2")
					+ bytes[0].ToString("X2");
				txtBinRes.Text = GetBinaryString(bytes);
			}
			else
			{
				decimal value = 0;

				if (decimal.TryParse(result.ToString(), out value))
				{
					if (value <= Int64.MaxValue && value >= Int64.MinValue)
					{
						Int64 intValue;
						intValue = (Int64)value;
						txtHexRes.Text = GetHexString(intValue, resultSize * 8);
						txtBinRes.Text = GetBinaryString((UInt64)intValue, resultSize * 8);
					}

					if (value <= char.MaxValue && value > char.MinValue)
					{
						Int64 tempVal;
						char smallValue;
						tempVal = Convert.ToInt64(value);
						smallValue = Convert.ToChar(tempVal);
						txtCharRes.Text = smallValue.ToString();
					}
				}
			}
		}

		private static byte[] GetDecimalBytes(decimal value)
		{
			int[] data = decimal.GetBits(value);
			//bool sign = (data[3] & 0x80000000) != 0;
			//byte scale = (byte)(((data[3] >> 16) & 0x7F) + (byte)(!sign ? 0x20 : 0x00));
			List<byte> bytes = new List<byte>();

			bytes.AddRange(BitConverter.GetBytes(data[0]));
			bytes.AddRange(BitConverter.GetBytes(data[1]));
			bytes.AddRange(BitConverter.GetBytes(data[2]));
			bytes.AddRange(BitConverter.GetBytes(data[3]));

			return bytes.ToArray();
		}

		private void AppendVars(StringBuilder code)
		{
			if (varTable.Rows.Count > 1)
			{
				foreach (DataGridViewRow row in varTable.Rows)
				{
					if (row.Cells["varType"].Value != null &&
						row.Cells["varName"].Value != null &&
						row.Cells["varValue"].Value != null)
					{
						string varValue = row.Cells["varValue"].Value.ToString();

						if (global::Calculator.Properties.Settings.Default.UseComma)
						{
							varValue = CommaToDecimalPoint(varValue);
						}

						code.Append(row.Cells["varType"].Value.ToString());
						code.Append(" ");
						code.Append(row.Cells["varName"].Value.ToString());
						code.Append(" = ");
						code.Append(varValue);
						code.Append(";\r\n");
					}
				}
			}
		}

		/// <summary>
		/// Replace decimal commas with points, but only commas that sit
		/// directly between two digits ("1,5" -> "1.5"). Argument separators
		/// such as "Max(1, 2)" are left alone. "Max(1,2)" is still ambiguous
		/// and becomes "Max(1.2)".
		/// </summary>
		private static string CommaToDecimalPoint(string text)
		{
			return Regex.Replace(text, @"(?<=\d),(?=\d)", ".");
		}

		private void AppendGetTypeFn(StringBuilder code)
		{
			code.Append("public static Type getType()\r\n");
			code.Append("{\r\n");
			AppendVars(code);
			code.Append("return (");
			code.Append(codeBox.Text);
			code.Append(").GetType();");
			code.Append("}\r\n");		
		}

		/// <summary>
		/// Build source of the actual calculation method.
		/// </summary>
		/// <param name="code"></param>
		private void AppendCalcFn(StringBuilder code)
		{
			string codeBoxText = codeBox.Text;

			if (global::Calculator.Properties.Settings.Default.UseComma)
			{
				codeBoxText = CommaToDecimalPoint(codeBoxText);
			}

			code.Append("public static object Calculate()\r\n");
			code.Append("{\r\n");
			AppendVars(code);
			code.Append("return ");
			code.Append(codeBoxText);
			code.Append(";\r\n");
			code.Append("}\r\n");	
		}

		/// <summary>
		/// Build source of the actual calculation method.
		/// </summary>
		/// <param name="code"></param>
		private void AppendDefCalcFn(StringBuilder code)
		{
			code.Append("public static object CalculateDef()\r\n");
			code.Append("{\r\n");
			AppendVars(code);
			code.Append("return ");
			code.Append(codeBox.Text);
			code.Append(";\r\n");
			code.Append("}\r\n");
		}


		/// <summary>
		/// Convert UInt64 value to a string containging the
		/// value in binary form.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
        /// <param name="bits">The amount of bits the result should have.</param>
		/// <returns>The resulting string.</returns>
		private string GetBinaryString(UInt64 value, int bits)
		{
			// Declare a few variables we're going to need
			UInt64 bit;
			char[] BinaryArray;
			StringBuilder result = new StringBuilder(32);
			int bitNum = 0;

			while (bitNum < bits)
			{
				bit = value & 0x01;
				if ((bitNum % 8) == 0)
				{
					result.Append(' ');
				}
				result.Append(bit);
				value = value >> 1;
				bitNum++;

				if (bitNum == 64)
				{
					break;
				}
			}

			// The algoritm gives us the binary number in reverse order (mirrored)
			// We store it in an array so that we can reverse it back to normal
			BinaryArray = result.ToString().ToCharArray();
			Array.Reverse(BinaryArray);

			return new string(BinaryArray);
		}

		/// <summary>
		/// Convert UInt64 value to a string containging the
		/// value in binary form.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <returns>The resulting string.</returns>
		private string GetBinaryString(byte[] value)
		{
			// Declare a few variables we're going to need
			char[] BinaryArray;
			StringBuilder result = new StringBuilder(32);
			int bitIdx = 0;
			int byteIdx = 0;

			while (byteIdx < value.Length)
			{
				bitIdx = 0;
				ulong byteValue = (ulong)value[byteIdx];

				while (bitIdx < 8)
				{
					ulong bit = byteValue & 1;
					if ((bitIdx % 8) == 0)
					{
						result.Append(' ');
					}

					result.Append(bit);
					byteValue = byteValue >> 1;
					bitIdx++;
				}

				byteIdx++;
			}

			// The algoritm gives us the binary number in reverse order (mirrored)
			// We store it in an array so that we can reverse it back to normal
			BinaryArray = result.ToString().ToCharArray();
			Array.Reverse(BinaryArray);

			return new string(BinaryArray);
		}

		private string GetHexString(Int64 value, int bits)
		{
			StringBuilder result = new StringBuilder();
			string hex;
			int currIdx = 0;
			int characters = bits / 4;
			int fillZeros;

			hex = value.ToString("X");
			fillZeros = characters - hex.Length;

			result.Append("0x");

			while (fillZeros > 0)
			{
				if ((currIdx % 4) == 0 && currIdx != 0)
				{
					result.Append(" ");
				}
				result.Append("0");

				currIdx++;
				fillZeros--;
			}

			foreach (char character in hex)
			{
				if (fillZeros < 0)
				{
					fillZeros++;
				}
				else
				{
					if ((currIdx % 4) == 0 && currIdx != 0)
					{
						result.Append(" ");
					}
					result.Append(character);
					currIdx++;
				}
			}

			return result.ToString();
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
