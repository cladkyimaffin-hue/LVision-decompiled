using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

public class CCrypto
{
	private byte[] m_Key;

	private byte[] m_IV;

	private string Base64Chars;

	private char[] Base64Alpha;

	public CCrypto()
	{
		m_Key = new byte[32]
		{
			141, 149, 37, 251, 92, 146, 52, 14, 21, 212,
			48, 56, 137, 43, 250, 227, 242, 109, 1, 60,
			88, 73, 254, 184, 219, 69, 56, 158, 150, 232,
			113, 239
		};
		m_IV = new byte[16]
		{
			176, 0, 174, 43, 39, 3, 18, 20, 149, 136,
			225, 78, 193, 183, 204, 223
		};
		Base64Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";
		Base64Alpha = Base64Chars.ToCharArray();
	}

	public void Generate()
	{
		SymmetricAlgorithm symmetricAlgorithm = SymmetricAlgorithm.Create();
		symmetricAlgorithm.GenerateIV();
		symmetricAlgorithm.GenerateKey();
		checked
		{
			int num = symmetricAlgorithm.Key.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (i != symmetricAlgorithm.Key.Length - 1)
				{
				}
			}
			int num2 = symmetricAlgorithm.IV.Length - 1;
			for (int i = 0; i <= num2; i++)
			{
				if (i != symmetricAlgorithm.IV.Length - 1)
				{
				}
			}
		}
	}

	public string EncryptString(string sStringToCrypt, bool utf8)
	{
		string result;
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = SymmetricAlgorithm.Create();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(m_Key, m_IV), CryptoStreamMode.Write);
			cryptoStream.Write(ConvertStringToByte(sStringToCrypt, utf8), 0, sStringToCrypt.Length);
			cryptoStream.FlushFinalBlock();
			memoryStream.Position = 0L;
			byte[] array = new byte[checked(Convert.ToInt32(memoryStream.Length) - 1 + 1)];
			memoryStream.Read(array, 0, Convert.ToInt32(memoryStream.Length));
			cryptoStream.Close();
			result = ((!utf8) ? ConvertByteToString(array, utf8) : ConvertToBase64String(array));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = string.Empty;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private byte[] ConvertStringToByte(string sText, bool utf8)
	{
		if (utf8)
		{
			return Encoding.UTF8.GetBytes(sText);
		}
		checked
		{
			byte[] array = new byte[sText.Length - 1 + 1];
			int num = sText.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = Convert.ToByte(Strings.Asc(sText[i]));
			}
			return array;
		}
	}

	private string ConvertByteToString(byte[] sByte, bool utf8)
	{
		string text = string.Empty;
		if (utf8)
		{
			return Encoding.UTF8.GetString(sByte);
		}
		checked
		{
			int num = sByte.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				text += Conversions.ToString(Strings.Chr(sByte[i]));
			}
			return text;
		}
	}

	private string ConvertToBase64String(byte[] input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			int i;
			for (i = 0; i + 2 < input.Length; i += 3)
			{
				int num = input[i];
				int num2 = input[i + 1];
				int num3 = input[i + 2];
				byte b = (byte)ShiftRight(num & 0xFC, 2);
				byte b2 = (byte)(ShiftLeft(num & 3, 4) | ShiftRight(num2 & 0xF0, 4));
				byte b3 = (byte)(ShiftLeft(num2 & 0xF, 2) | ShiftRight(num3 & 0xC0, 6));
				byte b4 = (byte)(num3 & 0x3F);
				stringBuilder.Append(Base64Alpha[b]);
				stringBuilder.Append(Base64Alpha[b2]);
				stringBuilder.Append(Base64Alpha[b3]);
				stringBuilder.Append(Base64Alpha[b4]);
			}
			if (i < input.Length)
			{
				int num4 = input.Length - i;
				int num = input[i];
				int num2;
				byte b3;
				if (num4 == 2)
				{
					num2 = input[i + 1];
					b3 = (byte)ShiftLeft(num2 & 0xF, 2);
				}
				else
				{
					num2 = 0;
					b3 = 64;
				}
				byte b = (byte)ShiftRight(num & 0xFC, 2);
				unchecked
				{
					byte b2 = (byte)checked((byte)ShiftRight(num & 3, 4) | (byte)ShiftRight(num2 & 0xF0, 4));
					byte b4 = 64;
					stringBuilder.Append(Base64Alpha[b]);
					stringBuilder.Append(Base64Alpha[b2]);
					stringBuilder.Append(Base64Alpha[b3]);
					stringBuilder.Append(Base64Alpha[b4]);
				}
			}
			return stringBuilder.ToString();
		}
	}

	private byte[] ConvertFromBase64String(string input)
	{
		char[] array = input.ToCharArray();
		int num = input.IndexOf("=");
		checked
		{
			byte[] array2;
			if (num == -1)
			{
				num = input.Length;
				array2 = new byte[Convert.ToInt32((double)num / 4.0 * 3.0) - 1 + 1];
			}
			else if (Operators.CompareString(Conversions.ToString(array[input.Length - 2]), "=", TextCompare: false) == 0)
			{
				array2 = new byte[Convert.ToInt32((double)input.Length / 4.0 * 3.0 - 2.0) - 1 + 1];
				num = input.Length - 2;
			}
			else
			{
				array2 = new byte[Convert.ToInt32((double)input.Length / 4.0 * 3.0 - 1.0) - 1 + 1];
				num = input.Length - 1;
			}
			int num2 = 0;
			int num3 = 0;
			while (num2 + 3 < num)
			{
				byte i = GetByte(array[num2]);
				byte b = GetByte(array[num2 + 1]);
				byte b2 = GetByte(array[num2 + 2]);
				byte b3 = GetByte(array[num2 + 3]);
				int num4 = ShiftLeft(i, 2) | ShiftRight(b, 4);
				int num5 = ShiftLeft(b & 0xF, 4) | ShiftRight(b2, 2);
				int num6 = ShiftLeft(b2 & 3, 6) | b3;
				array2[num3] = (byte)num4;
				array2[num3 + 1] = (byte)num5;
				array2[num3 + 2] = (byte)num6;
				num2 += 4;
				num3 += 3;
			}
			if (num2 < num)
			{
				int num7 = num - num2;
				byte i = GetByte(array[num2]);
				byte b = GetByte(array[num2 + 1]);
				int num4 = ShiftLeft(i, 2) | ShiftRight(b, 4);
				array2[num3] = (byte)num4;
				if (num7 == 3)
				{
					byte b2 = GetByte(array[num2 + 2]);
					int num5 = ShiftLeft(b & 0xF, 4) | ShiftRight(b2, 2);
					array2[num3 + 1] = (byte)num5;
				}
			}
			return array2;
		}
	}

	public static int ShiftLeft(int i, int places)
	{
		return Convert.ToInt32((double)i * Math.Pow(2.0, places)) & 0xFF;
	}

	public static int ShiftRight(int i, int places)
	{
		return Convert.ToInt32(i / Convert.ToInt64(Math.Pow(2.0, places))) & 0xFF;
	}

	private byte GetByte(char aChar)
	{
		int num = Base64Chars.IndexOf(aChar);
		if (num == -1)
		{
			throw new Exception("Base64 Error");
		}
		return checked((byte)num);
	}
}
