using System;
using Telerik.WinControls.UI.Localization;

namespace LVMain;

[CLSCompliant(false)]
public class DockingLocalizationProvider : RadDockLocalizationProvider
{
	public override string GetLocalizedString(string id)
	{
		return MantisLocalizationManager.GetLocalizedString(id);
	}
}
