using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.UI.Docking;

namespace LVMain;

public class LVDockCommandManager : RadDockCommandManager
{
	private RadDock dockManager;

	public LVDockCommandManager(RadDock dManager)
		: base(dManager)
	{
		dockManager = dManager;
	}

	protected override bool CanProcessMessage(Message msg)
	{
		bool result;
		try
		{
			if (!dockManager.Enabled || !dockManager.IsHandleCreated)
			{
				result = false;
			}
			else
			{
				Form form = dockManager.FindForm();
				Form activeForm = Form.ActiveForm;
				result = activeForm != null && (activeForm == form || activeForm is FloatingWindow || activeForm is AutoHidePopup);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
