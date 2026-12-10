namespace Mantis.LVision.Interfaces;

public abstract class SettingsBase<K, V>
{
	public delegate void PropertyChangingEventHandler(object sender, SettingChangingEventArgs<K> e);

	public delegate void PropertyChangedEventHandler(object sender, SettingChangedEventArgs<K> e);

	private SerializableDictionary<K, V> m_Settings;

	public event PropertyChangingEventHandler PropertyChanging;

	public event PropertyChangedEventHandler PropertyChanged;

	public SettingsBase()
	{
		m_Settings = new SerializableDictionary<K, V>();
		CreateProperties();
	}

	protected abstract void CreateProperties();

	protected void AddProperty(K name, V defaultValue)
	{
		m_Settings.Add(name, defaultValue);
	}

	protected virtual V GetValue(K name)
	{
		if (m_Settings.ContainsKey(name))
		{
			return m_Settings[name];
		}
		return default;
	}

	protected virtual void SetValue(K name, V value)
	{
		SettingChangingEventArgs<K> e = new SettingChangingEventArgs<K>(name, GetValue(name), value);
		OnPropertyChanging(e);
		if (!e.Cancel)
		{
			if (!m_Settings.ContainsKey(name))
			{
				m_Settings.Add(name, value);
			}
			else
			{
				m_Settings[name] = value;
			}
			OnPropertyChanged(new SettingChangedEventArgs<K>(name));
		}
	}

	public virtual void OnPropertyChanging(SettingChangingEventArgs<K> e)
	{
		PropertyChanging?.Invoke(this, e);
	}

	public virtual void OnPropertyChanged(SettingChangedEventArgs<K> e)
	{
		PropertyChanged?.Invoke(this, e);
	}
}
