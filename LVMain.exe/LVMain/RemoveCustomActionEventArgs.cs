using System.ComponentModel;

namespace LVMain;

public class RemoveCustomActionEventArgs : CancelEventArgs
{
	private Action m_CustomAction;

	public Action CustomAction => m_CustomAction;

	public RemoveCustomActionEventArgs(bool cancel, Action customAction)
		: base(cancel)
	{
		m_CustomAction = customAction;
	}
}
