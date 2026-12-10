using System.Windows.Forms;
using Mantis.LVision.Win32;

namespace Mantis.LVision.Common;

public class LVPropertyGrid : PropertyGrid, IExtraMessages
{
	private string[] m_ExtraMessageCodes;

	public string[] ExtraMessageCodes
	{
		get
		{
			return m_ExtraMessageCodes;
		}
		set
		{
			m_ExtraMessageCodes = value;
		}
	}
}
