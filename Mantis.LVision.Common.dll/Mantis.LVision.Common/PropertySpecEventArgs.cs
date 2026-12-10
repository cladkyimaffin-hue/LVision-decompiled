using System;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Common;

public class PropertySpecEventArgs : EventArgs
{
	private PropertySpec m_property;

	private object m_val;

	public PropertySpec Property => m_property;

	public object Value
	{
		get
		{
			return m_val;
		}
		set
		{
			m_val = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public PropertySpecEventArgs(PropertySpec property, object val)
	{
		m_property = property;
		m_val = RuntimeHelpers.GetObjectValue(val);
	}
}
