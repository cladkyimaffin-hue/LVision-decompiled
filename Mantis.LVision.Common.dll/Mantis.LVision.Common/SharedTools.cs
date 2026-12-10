using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class SharedTools
{
	public static bool GetNumeric(object o, ref decimal value)
	{
		if (o == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(o)))
		{
			return false;
		}
		if (o is decimal || o is double || o is int || o is short)
		{
			value = Conversions.ToDecimal(o);
			return true;
		}
		string text = o.ToString();
		if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
		{
			return false;
		}
		text = text.Replace(",", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
		text = text.Replace(".", CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
		return decimal.TryParse(text, NumberStyles.Any, NumberFormatInfo.InvariantInfo, out value);
	}

	public static bool GetNumeric(object o, NumberStyles style, IFormatProvider provider, ref decimal value)
	{
		if (o == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(o)))
		{
			return false;
		}
		if (o is decimal || o is double || o is int || o is short)
		{
			value = Conversions.ToDecimal(o);
			return true;
		}
		string text = o.ToString();
		if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
		{
			return false;
		}
		if (provider == null)
		{
			provider = NumberFormatInfo.InvariantInfo;
		}
		text = text.Replace(",", ((NumberFormatInfo)provider).NumberDecimalSeparator);
		text = text.Replace(".", ((NumberFormatInfo)provider).NumberDecimalSeparator);
		return decimal.TryParse(text, style, provider, out value);
	}
}
