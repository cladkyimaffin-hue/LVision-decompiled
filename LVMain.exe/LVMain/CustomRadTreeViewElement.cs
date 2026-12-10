using System;
using Telerik.WinControls.UI;

namespace LVMain;

public class CustomRadTreeViewElement : RadTreeViewElement
{
	protected override Type ThemeEffectiveType => typeof(RadTreeViewElement);

	protected override TreeViewDragDropService CreateDragDropService()
	{
		return new CustomTreeViewDragDropService(this);
	}
}
