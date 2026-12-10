using System;

namespace Mantis.LVision.Common;

public static class ConversionTools
{
	public static int ToInt32(object value)
	{
		if (value == null || value == DBNull.Value) return 0;
		return Convert.ToInt32(value);
	}

	public static decimal ToDecimal(object value)
	{
		if (value == null || value == DBNull.Value) return 0m;
		return Convert.ToDecimal(value);
	}

	public static string ToString(object value)
	{
		if (value == null || value == DBNull.Value) return string.Empty;
		return value.ToString();
	}
}
