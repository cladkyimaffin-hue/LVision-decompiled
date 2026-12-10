using System;

namespace Mantis.LVision.Common;

public class COrderPack
{
	public int DepositorID;

	public int[] OrderIDs;

	public int[] TaskListIDs;

	public Action<object, EventArgs> Completed;
}
