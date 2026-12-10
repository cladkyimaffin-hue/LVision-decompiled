using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ToolStripGroup
{
	private bool m_IsGroup;

	private Orientation m_Orientation;

	private List<ToolStripCommand> m_Commands;

	[XmlIgnore]
	public bool IsGroup
	{
		get
		{
			return m_IsGroup;
		}
		set
		{
			m_IsGroup = value;
		}
	}

	[XmlIgnore]
	public Orientation Orientation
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

	[XmlAttribute("Orientation")]
	public string OrientationString
	{
		get
		{
			if (!m_IsGroup)
			{
				return "None";
			}
			return Enum.GetName(typeof(Orientation), m_Orientation);
		}
		set
		{
			if (string.Compare(value, "none", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				m_IsGroup = false;
				return;
			}
			m_Orientation = (Orientation)Conversions.ToInteger(Enum.Parse(typeof(Orientation), value));
			m_IsGroup = true;
		}
	}

	public List<ToolStripCommand> Commands
	{
		get
		{
			return m_Commands;
		}
		set
		{
			m_Commands = value;
		}
	}

	public ToolStripGroup(Orientation orientation)
	{
		m_Commands = new List<ToolStripCommand>();
		m_IsGroup = true;
		m_Orientation = orientation;
	}

	public ToolStripGroup()
	{
		m_Commands = new List<ToolStripCommand>();
		m_IsGroup = false;
	}
}
