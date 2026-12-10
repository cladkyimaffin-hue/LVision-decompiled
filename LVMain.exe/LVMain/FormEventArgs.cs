using System;
using System.Windows.Forms;

namespace LVMain;

internal class FormEventArgs : EventArgs
{
	private Form m_Form;

	public Form Form => m_Form;

	public FormEventArgs(Form frm)
	{
		m_Form = frm;
	}
}
