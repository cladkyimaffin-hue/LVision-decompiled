using Telerik.WinControls.UI;

namespace LVMain;

public class CustomRadTreeView : RadTreeView
{
	public override string ThemeClassName
	{
		get
		{
			return typeof(RadTreeView).FullName;
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	protected override RadTreeViewElement CreateTreeViewElement()
	{
		return new CustomRadTreeViewElement();
	}
}
