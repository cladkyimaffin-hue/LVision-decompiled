using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class LVSettingsManager : IDisposable
{
	private ILVisionForm m_frm;

	private string m_FilePath;

	private string m_FileName;

	private XmlSerializer m_Serializer;

	private bool m_hasErrors;

	private string m_lastError;

	private Type m_SerializationType;

	private bool disposedValue;

	public bool FileExists => File.Exists(Fullname);

	public bool HasErrors => m_hasErrors;

	public string LastError => m_lastError;

	public string Fullname => m_FilePath + Interaction.IIf(m_FilePath.EndsWith(Conversions.ToString(Path.DirectorySeparatorChar)), "", Path.DirectorySeparatorChar).ToString() + m_FileName;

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

	public LVSettingsManager(string name, ILVisionForm frm, Type settingsType)
		: this(name, frm, settingsType, Environment.SpecialFolder.LocalApplicationData)
	{
	}

	public LVSettingsManager(string name, ILVisionForm frm, Type settingsType, Environment.SpecialFolder path)
		: this(name, frm, settingsType, Environment.GetFolderPath(path) + Conversions.ToString(Path.DirectorySeparatorChar) + "LVision" + Conversions.ToString(Path.DirectorySeparatorChar))
	{
	}

	public LVSettingsManager(string name, ILVisionForm frm, Type settingsType, string path)
	{
		disposedValue = false;
		m_hasErrors = false;
		m_lastError = "";
		m_frm = frm;
		m_SerializationType = settingsType;
		if (Path.IsPathRooted(path))
		{
			m_FilePath = path;
		}
		else
		{
			m_FilePath = ExecutingDirectory() + Conversions.ToString(Path.DirectorySeparatorChar) + path;
		}
		if (frm != null)
		{
			m_FileName = name + ".Settings." + m_frm.UserName + ".config";
		}
		else
		{
			m_FileName = name + ".config";
		}
		m_Serializer = new XmlSerializer(m_SerializationType);
	}

	public void ClearError()
	{
		m_hasErrors = false;
		m_lastError = "";
	}

	private string ExecutingDirectory()
	{
		return Tools.StartupPath();
	}

	public void Save(object settings)
	{
		CancelEventArgs e = new CancelEventArgs(cancel: false);
		if (m_SerializationType.IsInstanceOfType(RuntimeHelpers.GetObjectValue(settings)))
		{
			using (StreamWriter streamWriter = new StreamWriter(Fullname, append: false, Encoding.UTF8))
			{
				m_Serializer.Serialize(streamWriter, RuntimeHelpers.GetObjectValue(settings));
				streamWriter.Close();
				return;
			}
		}
		throw new ArgumentException("Object must be of type " + m_SerializationType.Name, "settings");
	}

	public object Load()
	{
		object objectValue;
		if (File.Exists(Fullname))
		{
			try
			{
				using StreamReader textReader = new StreamReader(Fullname, Encoding.UTF8, detectEncodingFromByteOrderMarks: false);
				objectValue = RuntimeHelpers.GetObjectValue(m_Serializer.Deserialize(textReader));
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
				objectValue = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(m_SerializationType));
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			objectValue = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(m_SerializationType));
		}
		return objectValue;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue && disposing)
		{
			m_Serializer = null;
			m_SerializationType = null;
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
