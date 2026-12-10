using System;

namespace Mantis.LVision.Common;

public class CSelectMultiple
{
	public class EventArgsMultiSelect : EventArgs
	{
		public int[] IDs;
	}

	public delegate void SelectItemsEventHandler(object sender, EventArgsMultiSelect e);

	public int FormType;

	public object FormTag;

	public SelectItemsEventHandler SelectItem;
}
