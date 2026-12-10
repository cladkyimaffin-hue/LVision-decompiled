using System;

namespace Mantis.LVision.Common;

public class CSelect2
{
	public class EventArgsSelect : EventArgs
	{
		public int ID;

		public string Code;
	}

	public delegate void SelectItemEventHandler(object sender, EventArgsSelect e);

	public int FormType;

	public object FormTag;

	public SelectItemEventHandler SelectItem;
}
