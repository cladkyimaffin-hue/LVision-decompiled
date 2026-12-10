using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ToolActionGroup
{
	private ToolStripPanelPositionEnum m_Position;

	private ActionGroupOrientation m_Orientation;

	private string m_Category;

	private string m_Group;

	private string m_ActionGroup;

	private bool m_ShowBigIcons;

	private string m_name;

	private string m_text;

	private Point m_location;

	private List<ToolStripGroup> m_Groups;

	private Size m_Size;

	private bool m_Visible;

	[XmlAttribute("Position")]
	public ToolStripPanelPositionEnum Position
	{
		get
		{
			return m_Position;
		}
		set
		{
			m_Position = value;
		}
	}

	[XmlAttribute("Orientation")]
	public ActionGroupOrientation Orientation
	{
		get
		{
			return m_Orientation;
		}
		set
		{
			m_Orientation = value;
		}
	}

	[XmlAttribute("Category")]
	public string Category
	{
		get
		{
			return m_Category;
		}
		set
		{
			m_Category = value;
		}
	}

	[XmlAttribute("Group")]
	public string Group
	{
		get
		{
			return m_Group;
		}
		set
		{
			m_Group = value;
		}
	}

	[XmlAttribute("ActionGroup")]
	public string ActionGroup
	{
		get
		{
			return m_ActionGroup;
		}
		set
		{
			m_ActionGroup = value;
		}
	}

	[XmlAttribute("ShowBigIcons")]
	public bool ShowBigIcons
	{
		get
		{
			return m_ShowBigIcons;
		}
		set
		{
			m_ShowBigIcons = value;
		}
	}

	[XmlAttribute("Name")]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[XmlAttribute("Text")]
	public string Text
	{
		get
		{
			return m_text;
		}
		set
		{
			m_text = value;
		}
	}

	[XmlAttribute("Location")]
	public string LocationString
	{
		get
		{
			return Conversions.ToString(m_location.X) + ";" + Conversions.ToString(m_location.Y);
		}
		set
		{
			m_location = new Point(int.Parse(value.Split(';')[0]), int.Parse(value.Split(';')[1]));
		}
	}

	[XmlIgnore]
	public Point Location
	{
		get
		{
			return m_location;
		}
		set
		{
			m_location = value;
		}
	}

	public List<ToolStripGroup> Groups
	{
		get
		{
			return m_Groups;
		}
		set
		{
			m_Groups = value;
		}
	}

	[XmlAttribute("Size")]
	public string SizeString
	{
		get
		{
			return Conversions.ToString(m_Size.Width) + ";" + Conversions.ToString(Size.Height);
		}
		set
		{
			m_Size = new Size(int.Parse(value.Split(';')[0]), int.Parse(value.Split(';')[1]));
		}
	}

	[XmlIgnore]
	public Size Size
	{
		get
		{
			return m_Size;
		}
		set
		{
			m_Size = value;
		}
	}

	[XmlAttribute("Visible")]
	public bool Visible
	{
		get
		{
			return m_Visible;
		}
		set
		{
			m_Visible = value;
		}
	}

	public ToolActionGroup(string name, ToolStripPanelPositionEnum position)
	{
		m_Groups = new List<ToolStripGroup>();
		m_name = name;
		m_Position = position;
	}

	public ToolActionGroup(string name)
		: this(name, ToolStripPanelPositionEnum.Top)
	{
	}

	public ToolActionGroup()
		: this("", ToolStripPanelPositionEnum.Top)
	{
	}
}
