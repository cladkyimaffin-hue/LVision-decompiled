using System.Drawing;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace LVMain;

public class GroupCategory
{
	private string m_Name;

	private string m_Text;

	private Color m_Color;

	private object m_VisualObject;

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

	[XmlIgnore]
	public Color Color
	{
		get
		{
			return m_Color;
		}
		set
		{
			m_Color = value;
		}
	}

	[XmlAttribute("Color")]
	public string ColorString
	{
		get
		{
			return ColorTranslator.ToHtml(m_Color);
		}
		set
		{
			ColorTranslator.FromHtml(value);
		}
	}
}
