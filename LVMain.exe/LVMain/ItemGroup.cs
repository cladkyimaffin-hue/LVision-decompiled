using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace LVMain;

public class ItemGroup
{
	private Orientation m_Orientation;

	private string m_Name;

	private string m_Text;

	private SerializableDictionary<ItemGroup> m_ItemGroups;

	private SerializableDictionary<Action> m_Actions;

	private object m_VisualObject;

	private int m_Index;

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

	public SerializableDictionary<Action> Actions
	{
		get
		{
			if (m_Actions == null)
			{
				m_Actions = new SerializableDictionary<Action>();
			}
			return m_Actions;
		}
		set
		{
			m_Actions = value;
		}
	}

	[XmlAttribute("Orientation")]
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
