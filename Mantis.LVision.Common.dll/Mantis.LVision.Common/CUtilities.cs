using System;

namespace Mantis.LVision.Common;

public static class CUtilities
{
	public static bool IsNullOrEmpty(string value)
	{
		return string.IsNullOrEmpty(value);
	}

	public static string Nvl(string value, string defaultValue)
	{
		return string.IsNullOrEmpty(value) ? defaultValue : value;
	}
}
