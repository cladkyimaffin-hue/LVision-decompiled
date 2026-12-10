using System.Reflection;
using Telerik.WinControls.UI.Docking;

namespace LVMain;

public class LVDockManager : RadDock
{
	public override string ThemeClassName
	{
		get
		{
			return typeof(RadDock).FullName;
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	public LVDockManager()
	{
		typeof(RadDock).GetField("commandManager", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(this, new LVDockCommandManager(this));
	}
}
