using System;
using System.Windows.Forms;

namespace LVMain;

public class ChangeToolStripEventArgs : EventArgs
{
	private bool m_IsNew;

	private ToolStrip m_ToolStrip;

	public bool IsNew => m_IsNew;

	public ToolStrip ToolStrip => m_ToolStrip;

	public ChangeToolStripEventArgs(ToolStrip ts, bool isNew)
	{
		m_IsNew = false;
		m_ToolStrip = ts;
		m_IsNew = isNew;
	}
}
