using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class SettingChangingEventArgs<T> : SettingChangedEventArgs<T>
{
	private bool m_Cancel;

	private object m_OldValue;

	private object m_NewValue;

	public bool Cancel
	{
		get
		{
			return m_Cancel;
		}
		set
		{
			m_Cancel = value;
		}
	}

	public object OldValue => m_OldValue;

	public object NewValue => m_NewValue;

	public SettingChangingEventArgs(T name, object oldValue, object newValue)
		: base(name)
	{
		m_Cancel = false;
		m_OldValue = RuntimeHelpers.GetObjectValue(oldValue);
		m_NewValue = RuntimeHelpers.GetObjectValue(newValue);
	}
}
