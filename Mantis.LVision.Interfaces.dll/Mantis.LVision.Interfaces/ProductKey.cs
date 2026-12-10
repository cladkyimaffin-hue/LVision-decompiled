using System;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class ProductKey
{
	public static string Decryt(string sText, string Keyword = null)
	{
		CryptoX cryptoX = new CryptoX();
		string text = "";
		if (Operators.CompareString(Keyword, string.Empty, TextCompare: false) == 0)
		{
			cryptoX.Keyword = "MANTIS";
		}
		else
		{
			cryptoX.Keyword = Keyword;
		}
		if (sText != null && sText.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			text = cryptoX.DecryptNew(sText);
		}
		else
		{
			if (Operators.CompareString(Keyword, "lvclient", TextCompare: false) == 0)
			{
				return sText.Substring(1);
			}
			text = cryptoX.Decrypt(sText).Substring(1);
		}
		return text;
	}

	public static string Encrypt(string sText, string Keyword = null)
	{
		CryptoX cryptoX = new CryptoX();
		string empty = string.Empty;
		if (Operators.CompareString(Keyword, string.Empty, TextCompare: false) == 0)
		{
			cryptoX.Keyword = "MANTIS";
		}
		else
		{
			cryptoX.Keyword = Keyword;
		}
		Random random = new Random();
		int num = random.Next(0, 9);
		string text = $"{Environment.NewLine}EN:{Environment.NewLine}Data:[{Convert.ToBase64String(Encoding.UTF8.GetBytes(Conversions.ToString(num) + sText))}]{Environment.NewLine}KK:[{Convert.ToBase64String(Encoding.UTF8.GetBytes(cryptoX.Keyword))}]{Environment.NewLine}";
		if (sText != null && sText.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			return cryptoX.EncryptNew(sText);
		}
		if (Operators.CompareString(Keyword, "lvclient", TextCompare: false) == 0)
		{
			return Conversions.ToString(num) + sText;
		}
		return cryptoX.Encrypt(Conversions.ToString(num) + sText);
	}

	public static string DecrytNew(string sText, string Keyword = null)
	{
		CryptoX cryptoX = new CryptoX();
		if (Operators.CompareString(Keyword, string.Empty, TextCompare: false) == 0)
		{
			cryptoX.Keyword = "MANTIS";
		}
		else
		{
			cryptoX.Keyword = Keyword;
		}
		return cryptoX.DecryptNew(sText);
	}

	public static string EncryptNew(string sText, string Keyword = null)
	{
		CryptoX cryptoX = new CryptoX();
		string empty = string.Empty;
		if (Operators.CompareString(Keyword, string.Empty, TextCompare: false) == 0)
		{
			cryptoX.Keyword = "MANTIS";
		}
		else
		{
			cryptoX.Keyword = Keyword;
		}
		return cryptoX.EncryptNew(sText);
	}
}
