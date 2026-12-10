using System.Drawing;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class CommandGroup
{
	private Point m_Location;

	private CommandGroupPositionEnum m_Position;

	private string m_Category;

	private string m_Name;

	private string m_Text;

	private SerializableDictionary<ItemGroup> m_ItemGroups;

	private object m_VisualObject;

	private bool m_Visible;

	private int m_Index;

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

	public SerializableDictionary<ItemGroup> ItemGroups
	{
		get
		{
			if (m_ItemGroups == null)
			{
				m_ItemGroups = new SerializableDictionary<ItemGroup>();
			}
			return m_ItemGroups;
		}
		set
		{
			m_ItemGroups = value;
		}
	}

	[XmlIgnore]
	public Point Location
	{
		get
		{
			return m_Location;
		}
		set
		{
			m_Location = value;
		}
	}

	[XmlAttribute("Location")]
	public string LocationString
	{
		get
		{
			return Conversions.ToString(m_Location.X) + ";" + Conversions.ToString(m_Location.Y);
		}
		set
		{
			m_Location = new Point(int.Parse(value.Split(';')[0]), int.Parse(value.Split(';')[1]));
		}
	}

	[XmlAttribute("Position")]
	public CommandGroupPositionEnum Position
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

	[XmlAttribute("Text")]
	public string Text
	{
		get
		{
			return m_Text;
		}
		set
		{
			m_Text = value;
		}
	}
}
