using Microsoft.VisualBasic.CompilerServices;

namespace System;

[StandardModule]
public sealed class StringTools
{
	public static bool Contains(this string str, string stringToFind, StringComparison comparison)
	{
		return str != null && str.IndexOf(stringToFind, comparison) >= 0;
	}
}
