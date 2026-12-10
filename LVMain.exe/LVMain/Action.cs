using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class Action
{
	private object m_VisualObject;

	private int m_Index;

	private string m_Name;

	private bool m_ShowText;

	private string m_Identity;

	private bool m_IsCustomAction;

	private string m_Command;

	private string m_args;

	private string m_StartUpPath;

	private bool m_BigIcon;

	private bool m_IsExecutable;

	private Image[] m_Images;

	private TextImageRelation m_TextImageRelation;

	private ToolStripItemDisplayStyle m_DisplayStyle;

	[XmlIgnore]
	public object VisualObject
	{
		get
		{
			return m_VisualObject;
		}
		set
		{
			m_VisualObject = RuntimeHelpers.GetObjectValue(value);
		}
	}

	[XmlAttribute("Index")]
	public int Index
	{
		get
		{
			return m_Index;
		}
		set
		{
			m_Index = value;
		}
	}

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

	[XmlAttribute("IsExecutable")]
	public bool IsExecutable
	{
		get
		{
			return m_IsExecutable;
		}
		set
		{
			m_IsExecutable = value;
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

	[XmlAttribute("TextImageRelation")]
	public TextImageRelation TextImageRelation
	{
		get
		{
			return m_TextImageRelation;
		}
		set
		{
			m_TextImageRelation = value;
		}
	}

	[XmlAttribute("DisplayStyle")]
	public ToolStripItemDisplayStyle DisplayStyle
	{
		get
		{
			return m_DisplayStyle;
		}
		set
		{
			m_DisplayStyle = value;
		}
	}

	public Action()
	{
		m_Images = new Image[2];
		m_TextImageRelation = TextImageRelation.ImageBeforeText;
		m_DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
	}

	public Action(string identity, bool isCustom)
	{
		m_Images = new Image[2];
		m_TextImageRelation = TextImageRelation.ImageBeforeText;
		m_DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
		m_Name = identity;
		m_IsCustomAction = isCustom;
		m_Identity = identity;
		m_BigIcon = false;
	}

	public Action(string name, string identity, string command, string args, string startUpPath, Image[] images)
	{
		m_Images = new Image[2];
		m_TextImageRelation = TextImageRelation.ImageBeforeText;
		m_DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
		m_Name = name;
		m_IsCustomAction = true;
		m_Identity = identity;
		m_Command = command;
		m_args = args;
		m_StartUpPath = startUpPath;
		m_Images = images;
		m_BigIcon = false;
		if (images != null && images.Length > 0)
		{
			m_DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
			m_TextImageRelation = TextImageRelation.ImageBeforeText;
		}
		else
		{
			m_DisplayStyle = ToolStripItemDisplayStyle.Text;
			m_TextImageRelation = TextImageRelation.ImageBeforeText;
		}
	}

	public Action Copy()
	{
		Action action = new Action();
		action.Arguments = Arguments;
		action.BigIcon = BigIcon;
		action.Command = Command;
		action.DisplayStyle = DisplayStyle;
		action.Identity = Identity;
		action.Images = Images;
		action.Index = Index;
		action.IsCustomAction = IsCustomAction;
		action.IsExecutable = IsExecutable;
		action.Name = Name;
		action.ShowText = ShowText;
		action.StartUpPath = StartUpPath;
		action.TextImageRelation = TextImageRelation;
		action.VisualObject = null;
		return action;
	}
}
