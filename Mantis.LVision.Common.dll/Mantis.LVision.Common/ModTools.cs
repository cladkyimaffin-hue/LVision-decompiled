using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

[StandardModule]
public sealed class ModTools
{
	public static object IsFieldNull(object value, object defaultValue)
	{
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultValue;
		}
		return value;
	}
}
