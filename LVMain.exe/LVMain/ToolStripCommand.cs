using System;
using System.Drawing;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ToolStripCommand
{
	private string m_Name;

	private bool m_ShowText;

	private string m_Identity;

	private bool m_IsCustomAction;

	private string m_Command;

	private string m_args;

	private string m_StartUpPath;

	private bool m_BigIcon;

	private Image[] m_Images;

	[XmlAttribute("Name")]
	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	[XmlAttribute("ShowText")]
	public bool ShowText
	{
		get
		{
			return m_ShowText;
		}
		set
		{
			m_ShowText = value;
		}
	}

	[XmlAttribute("Identity")]
	public string Identity
	{
		get
		{
			return m_Identity;
		}
		set
		{
			m_Identity = value;
		}
	}

	[XmlAttribute("IsCustomAction")]
	public bool IsCustomAction
	{
		get
		{
			return m_IsCustomAction;
		}
		set
		{
			m_IsCustomAction = value;
		}
	}

	public string Command
	{
		get
		{
			return m_Command;
		}
		set
		{
			m_Command = value;
		}
	}

	public string Arguments
	{
		get
		{
			return m_args;
		}
		set
		{
			m_args = value;
		}
	}

	public string StartUpPath
	{
		get
		{
			return m_StartUpPath;
		}
		set
		{
			m_StartUpPath = value;
		}
	}

	public bool BigIcon
	{
		get
		{
			return m_BigIcon;
		}
		set
		{
			m_BigIcon = value;
		}
	}

	[XmlElement("SmallImage", IsNullable = true)]
	public string SmallImageString
	{
		get
		{
			string result;
			if (m_Images == null || m_Images.Length == 0 || m_Images[0] == null)
			{
				result = "";
			}
			else
			{
				try
				{
					result = MainToolbars.ImageToBase64(m_Images[0]);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					result = "";
					ProjectData.ClearProjectError();
				}
			}
			return result;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				m_Images[0] = null;
				return;
			}
			try
			{
				m_Images[0] = MainToolbars.ImageFromBase64(value);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				m_Images[0] = null;
				ProjectData.ClearProjectError();
			}
		}
	}

	[XmlElement("LargeImage", IsNullable = true)]
	public string LargeImageString
	{
		get
		{
			string result;
			if (m_Images == null || m_Images.Length <= 1 || m_Images[1] == null)
			{
				result = "";
			}
			else
			{
				try
				{
					result = MainToolbars.ImageToBase64(m_Images[1]);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					result = "";
					ProjectData.ClearProjectError();
				}
			}
			return result;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				m_Images[1] = null;
				return;
			}
			try
			{
				m_Images[1] = MainToolbars.ImageFromBase64(value);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				m_Images[1] = null;
				ProjectData.ClearProjectError();
			}
		}
	}

	[XmlIgnore]
	public Image[] Images
	{
		get
		{
			return m_Images;
		}
		set
		{
			m_Images = value;
		}
	}

	public ToolStripCommand()
	{
		m_Images = new Image[2];
	}

	public ToolStripCommand(string identity, bool isCustom, bool showText)
	{
		m_Images = new Image[2];
		m_Name = identity;
		m_IsCustomAction = isCustom;
		m_Identity = identity;
		m_ShowText = showText;
		m_BigIcon = false;
	}

	public ToolStripCommand(string name, string identity, string command, string args, string startUpPath, Image[] images)
	{
		m_Images = new Image[2];
		m_Name = name;
		m_IsCustomAction = true;
		m_Identity = identity;
		m_Command = command;
		m_args = args;
		m_StartUpPath = startUpPath;
		m_Images = images;
		m_BigIcon = false;
	}
}
