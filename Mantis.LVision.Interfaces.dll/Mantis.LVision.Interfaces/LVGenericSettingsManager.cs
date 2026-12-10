using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class LVGenericSettingsManager<T, K, V> : IDisposable where T : SettingsBase<K, V>, new()
{
	public delegate void SettingChangingEventHandler(object sender, SettingChangingEventArgs<K> e);

	public delegate void SettingChangedEventHandler(object sender, SettingChangedEventArgs<K> e);

	public delegate void SettingsLoadedEventHandler(object sender, EventArgs e);

	public delegate void SettingsSavingEventHandler(object sender, CancelEventArgs e);

	private ILVisionForm m_frm;

	private string m_FilePath;

	private string m_FileName;

	private T m_Settings;

	private XmlSerializer m_Serializer;

	private bool m_hasErrors;

	private string m_lastError;

	private bool disposedValue;

	public bool HasErrors => m_hasErrors;

	public string LastError => m_lastError;

	public string Fullname => m_FilePath + Conversions.ToString(Path.DirectorySeparatorChar) + m_FileName;

	public string FilePath
	{
		get
		{
			return m_FilePath;
		}
		set
		{
			m_FilePath = value;
		}
	}

	public string FileName
	{
		get
		{
			return m_FileName;
		}
		set
		{
			m_FileName = value;
		}
	}

	public T Settings => m_Settings;

	public event SettingChangingEventHandler SettingChanging;

	public event SettingChangedEventHandler SettingChanged;

	public event SettingsLoadedEventHandler SettingsLoaded;

	public event SettingsSavingEventHandler SettingsSaving;

	public LVGenericSettingsManager(string name, ILVisionForm frm)
		: this(name, frm, Environment.SpecialFolder.LocalApplicationData)
	{
	}

	public LVGenericSettingsManager(string name, ILVisionForm frm, Environment.SpecialFolder path)
		: this(name, frm, Environment.GetFolderPath(path) + Conversions.ToString(Path.DirectorySeparatorChar) + "LVision" + Conversions.ToString(Path.DirectorySeparatorChar))
	{
	}

	public LVGenericSettingsManager(string name, ILVisionForm frm, string path)
	{
		disposedValue = false;
		m_hasErrors = false;
		m_lastError = "";
		m_frm = frm;
		if (Path.IsPathRooted(path))
		{
			m_FilePath = path;
		}
		else
		{
			m_FilePath = ExecutingDirectory() + Conversions.ToString(Path.DirectorySeparatorChar) + path;
		}
		m_FileName = name + ".Settings." + m_frm.UserName + ".config";
		m_Serializer = new XmlSerializer(typeof(T));
		Load();
	}

	private string ExecutingDirectory()
	{
		return Assembly.GetExecutingAssembly().Location;
	}

	public void ClearError()
	{
		m_hasErrors = false;
		m_lastError = "";
	}

	public virtual void OnSettingsSaving(CancelEventArgs e)
	{
		SettingsSaving?.Invoke(m_Settings, e);
	}

	public virtual void OnSettingsLoaded(EventArgs e)
	{
		SettingsLoaded?.Invoke(m_Settings, e);
	}

	public virtual void OnSettingChanged(SettingChangedEventArgs<K> e)
	{
		SettingChanged?.Invoke(m_Settings, e);
	}

	public virtual void OnSettingChanging(SettingChangingEventArgs<K> e)
	{
		SettingChanging?.Invoke(m_Settings, e);
	}

	public void Save()
	{
		CancelEventArgs e = new CancelEventArgs(cancel: false);
		OnSettingsSaving(e);
		if (!e.Cancel)
		{
			using (StreamWriter streamWriter = new StreamWriter(Fullname, append: false, Encoding.UTF8))
			{
				m_Serializer.Serialize(streamWriter, m_Settings);
				streamWriter.Close();
			}
		}
	}

	public void Load()
	{
		if (File.Exists(Fullname))
		{
			try
			{
				using StreamReader textReader = new StreamReader(Fullname, Encoding.UTF8, detectEncodingFromByteOrderMarks: false);
				m_Settings = Conversions.ToGenericParameter<T>(m_Serializer.Deserialize(textReader));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				m_hasErrors = true;
				m_lastError = ex2.Message;
				if (ex2.InnerException != null)
				{
					ref string lastError = ref m_lastError;
					lastError = lastError + "\r\nInner Exception: " + ex2.InnerException.Message;
				}
				m_Settings = new T();
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			m_Settings = new T();
		}
		m_Settings.PropertyChanging += Settings_OnSettingChanging;
		m_Settings.PropertyChanged += Settings_OnSettingChanged;
		OnSettingsLoaded(EventArgs.Empty);
	}

	private void Settings_OnSettingChanging(object sender, SettingChangingEventArgs<K> e)
	{
		OnSettingChanging(e);
	}

	private void Settings_OnSettingChanged(object sender, SettingChangedEventArgs<K> e)
	{
		OnSettingChanged(e);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue && disposing)
		{
			m_Settings = null;
			m_Serializer = null;
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
