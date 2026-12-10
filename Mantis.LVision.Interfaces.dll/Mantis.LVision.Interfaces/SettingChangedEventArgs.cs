using System;

namespace Mantis.LVision.Interfaces;

public class SettingChangedEventArgs<T> : EventArgs
{
	private T m_SettingName;

	public T SettingName => m_SettingName;

	public SettingChangedEventArgs(T name)
	{
		m_SettingName = name;
	}
}
