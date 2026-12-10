using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class SerializeTools
{
	public static T ValueGet<T>(SerializationInfo info, string contextname, T defaultValue)
	{
		try
		{
			foreach (SerializationEntry item in info)
			{
				if (item.Name.Equals(contextname, StringComparison.InvariantCultureIgnoreCase))
				{
					return Conversions.ToGenericParameter<T>(info.GetValue(contextname, typeof(T)));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return defaultValue;
	}

	public static string ValueGet(SerializationInfo info, string contextname)
	{
		return ValueGet<string>(info, contextname, null);
	}

	public static void ValueAdd(SerializationInfo info, string contextname, object value, Type contexttype)
	{
		try
		{
			if (value == null)
			{
				info.AddValue(contextname, RuntimeHelpers.GetObjectValue(value), contexttype);
			}
			else
			{
				info.AddValue(contextname, RuntimeHelpers.GetObjectValue(value), value.GetType());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
