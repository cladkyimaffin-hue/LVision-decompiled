using System;
using System.Windows.Forms;

namespace LVMain;

public class ApplicationIdle : IMessageFilter
{
	public enum ActivityMessages
	{
		WM_NCMOUSEMOVE = 160,
		WM_NCLBUTTONDOWN = 161,
		WM_NCLBUTTONUP = 162,
		WM_NCLBUTTONDBLCLK = 163,
		WM_NCRBUTTONDOWN = 164,
		WM_NCRBUTTONUP = 165,
		WM_NCRBUTTONDBLCLK = 166,
		WM_NCMBUTTONDOWN = 167,
		WM_NCMBUTTONUP = 168,
		WM_NCMBUTTONDBLCLK = 169,
		WM_KEYDOWN = 256,
		WM_KEYUP = 257,
		WM_SYSKEYDOWN = 260,
		WM_SYSKEYUP = 261,
		WM_MOUSEMOVE = 512,
		WM_LBUTTONDOWN = 513,
		WM_LBUTTONUP = 514,
		WM_LBUTTONDBLCLK = 515,
		WM_RBUTTONDOWN = 516,
		WM_RBUTTONUP = 517,
		WM_RBUTTONDBLCLK = 518,
		WM_MBUTTONDOWN = 519,
		WM_MBUTTONUP = 520,
		WM_MBUTTONDBLCLK = 521,
		WM_MOUSEWHEEL = 522
	}

	public class ActivityEventArgs : EventArgs
	{
		private ActivityMessages _Message;

		public ActivityMessages Message => _Message;

		public ActivityEventArgs(ActivityMessages message)
		{
			_Message = message;
		}
	}

	public event EventHandler<ActivityEventArgs> Activity;

	public bool PreFilterMessage(ref Message m)
	{
		if (Enum.IsDefined(typeof(ActivityMessages), m.Msg))
		{
			ActivityEventArgs e = new ActivityEventArgs((ActivityMessages)m.Msg);
			OnActivity(e);
		}
		return false;
	}

	bool IMessageFilter.PreFilterMessage(ref Message m)
	{
		//ILSpy generated this explicit interface implementation from .override directive in PreFilterMessage
		return this.PreFilterMessage(ref m);
	}

	protected void OnActivity(ActivityEventArgs e)
	{
		Activity?.Invoke(this, e);
	}
}
