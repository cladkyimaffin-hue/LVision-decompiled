using Telerik.WinControls.UI;

namespace LVMain;

public class PageViewLocalizationProvider : RadPageViewLocalizationProvider
{
	public override string GetLocalizedString(string id)
	{
		return MantisLocalizationManager.GetLocalizedString(id);
	}
}
