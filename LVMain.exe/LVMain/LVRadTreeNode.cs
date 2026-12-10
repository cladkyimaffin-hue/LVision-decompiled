using Telerik.WinControls.UI;

namespace LVMain;

public class LVRadTreeNode : RadTreeNode
{
	private string m_MessageCode;

	public string MessageCode
	{
		get
		{
			return m_MessageCode;
		}
		set
		{
			m_MessageCode = value;
		}
	}

	public new string Text
	{
		get
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				if (string.IsNullOrEmpty(m_MessageCode))
				{
					return "[empty]";
				}
				return m_MessageCode;
			}
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	public LVRadTreeNode()
	{
		m_MessageCode = "";
	}
}
