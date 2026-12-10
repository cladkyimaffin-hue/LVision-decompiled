using System.Collections;
using System.Runtime.CompilerServices;
using Mantis.LVision.Win32;

namespace Mantis.LVision.Common;

public class PropertyTable : PropertyBag
{
	private Hashtable m_propValues;

	[IndexerName("item")]
	public object this[string key]
	{
		get
		{
			return m_propValues[key];
		}
		set
		{
			m_propValues[key] = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public PropertyTable(LVBasicForm frm)
	{
		m_propValues = new Hashtable();
	}

	protected override void OnGetValue(PropertySpecEventArgs e)
	{
		e.Value = RuntimeHelpers.GetObjectValue(m_propValues[e.Property.Name]);
		base.OnGetValue(e);
	}

	protected override void OnSetValue(PropertySpecEventArgs e)
	{
		m_propValues[e.Property.Name] = RuntimeHelpers.GetObjectValue(e.Value);
		base.OnSetValue(e);
	}
}
