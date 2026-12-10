using System;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[StandardModule]
internal sealed class ExtendAttribute
{
	public static T GetAttribute<T>(this MemberInfo element) where T : Attribute
	{
		T result = null;
		if ((object)element != null)
		{
			try
			{
				return Attribute.GetCustomAttribute(element, typeof(T), inherit: true) as T;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = null;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}
}
