using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Calculator.Core
{
	/// <summary>
	/// Turns a calculation result into the texts to show: the value and its
	/// hex, binary and char forms.
	/// </summary>
	internal static class ResultFormatter
	{
		public static void Fill(ResultDisplay display, CalcResult calcResult, bool useComma)
		{
			try
			{
				FillFields(display, calcResult, useComma);
			}
			catch (InvalidCastException)
			{
				// Keep whatever was filled in before the failure.
			}
		}

		private static void FillFields(ResultDisplay display, CalcResult calcResult, bool useComma)
		{
			if (calcResult.IsNull)
			{
				display.TypeName = "null";
				display.Value = "null";
				return;
			}

			display.TypeName = calcResult.TypeName;

			display.Value = calcResult.Text;

			// Only primitive numeric types and decimal have a hex/binary/char
			// representation, and only those come back with a Value. Others
			// (string, DateTime, arrays, enums, ...) just show their ToString().
			object result = calcResult.Value;
			if (result == null)
			{
				return;
			}

			if (result is IFormattable number)
			{
				string text = number.ToString(null, CultureInfo.InvariantCulture);
				display.Value = useComma ? text.Replace('.', ',') : text;
			}

			Type retType = result.GetType();
			int resultSize = Marshal.SizeOf(retType);

			if (retType == typeof(char))
			{
				Int64 intValue = (Int64)(char)result;

				display.ValueLabel = "Integer:";
				display.Value = intValue.ToString();
				display.Hex = "0x" + intValue.ToString("X");
				// char is 16 bits (Marshal.SizeOf reports 1, so don't use resultSize)
				display.Binary = GetBinaryString((UInt64)intValue, 16);
				display.Char = result.ToString();
			}
			else if (retType == typeof(bool))
			{
				bool boolValue = (bool)result;
				ulong intValue = (ulong)(boolValue ? 1 : 0);

				display.ValueLabel = "Boolean:";
				display.Hex = "0x" + intValue.ToString("X");
				display.Binary = GetBinaryString(intValue, 1);
			}
			else if (retType == typeof(UInt64))
			{
				UInt64 uintResult = (UInt64)result;
				display.Hex = "0x" + uintResult.ToString("X16");
				display.Binary = GetBinaryString(uintResult, resultSize * 8);
				if (uintResult <= char.MaxValue && uintResult > char.MinValue)
				{
					char smallValue = Convert.ToChar(uintResult);
					display.Char = smallValue.ToString();
				}
			}
			else if (retType == typeof(float))
			{
				float floatValue = (float)result;
				byte[] bytes = BitConverter.GetBytes(floatValue);
				UInt32 intValue = BitConverter.ToUInt32(bytes, 0);
				display.Hex = "0x" + intValue.ToString("X8");
				display.Binary = GetBinaryString(bytes);
			}
			else if (retType == typeof(double))
			{
				double floatValue = (double)result;
				byte[] bytes = BitConverter.GetBytes(floatValue);
				UInt64 intValue = BitConverter.ToUInt64(bytes, 0);
				display.Hex = "0x" + intValue.ToString("X16");
				display.Binary = GetBinaryString(bytes);
			}
			else if (retType == typeof(decimal))
			{
				decimal decimalValue = (decimal)result;
				byte[] bytes = GetDecimalBytes(decimalValue);
				StringBuilder hex = new StringBuilder("0x");
				for (int i = bytes.Length - 1; i >= 0; i--)
				{
					hex.Append(bytes[i].ToString("X2"));
				}
				display.Hex = hex.ToString();
				display.Binary = GetBinaryString(bytes);
			}
			else
			{
				decimal value = 0;

				if (decimal.TryParse(result.ToString(), out value))
				{
					if (value <= Int64.MaxValue && value >= Int64.MinValue)
					{
						Int64 intValue = (Int64)value;
						display.Hex = GetHexString(intValue, resultSize * 8);
						display.Binary = GetBinaryString((UInt64)intValue, resultSize * 8);
					}

					if (value <= char.MaxValue && value > char.MinValue)
					{
						Int64 tempVal = Convert.ToInt64(value);
						char smallValue = Convert.ToChar(tempVal);
						display.Char = smallValue.ToString();
					}
				}
			}
		}

		private static byte[] GetDecimalBytes(decimal value)
		{
			int[] data = decimal.GetBits(value);
			List<byte> bytes = new List<byte>();

			bytes.AddRange(BitConverter.GetBytes(data[0]));
			bytes.AddRange(BitConverter.GetBytes(data[1]));
			bytes.AddRange(BitConverter.GetBytes(data[2]));
			bytes.AddRange(BitConverter.GetBytes(data[3]));

			return bytes.ToArray();
		}

		/// <summary>
		/// Convert UInt64 value to a string containing the value in binary
		/// form.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <param name="bits">The amount of bits the result should have.</param>
		/// <returns>The resulting string.</returns>
		private static string GetBinaryString(UInt64 value, int bits)
		{
			UInt64 bit;
			char[] binaryArray;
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

			// The algorithm gives us the binary number in reverse order (mirrored)
			// We store it in an array so that we can reverse it back to normal
			binaryArray = result.ToString().ToCharArray();
			Array.Reverse(binaryArray);

			return new string(binaryArray);
		}

		/// <summary>
		/// Convert a byte array (least significant byte first) to a string
		/// containing the value in binary form.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <returns>The resulting string.</returns>
		private static string GetBinaryString(byte[] value)
		{
			char[] binaryArray;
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

			// The algorithm gives us the binary number in reverse order (mirrored)
			// We store it in an array so that we can reverse it back to normal
			binaryArray = result.ToString().ToCharArray();
			Array.Reverse(binaryArray);

			return new string(binaryArray);
		}

		private static string GetHexString(Int64 value, int bits)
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
	}
}
