using Telerik.WinControls.UI;

namespace LVMain;

public class CustomTreeViewDragDropService : TreeViewDragDropService
{
	protected override bool IsCopyingNodes => true;

	public CustomTreeViewDragDropService(RadTreeViewElement treeView)
		: base(treeView)
	{
	}
}
