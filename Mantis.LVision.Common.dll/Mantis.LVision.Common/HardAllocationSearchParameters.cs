using System;
using System.Collections.Generic;

namespace Mantis.LVision.Common;

public class HardAllocationSearchParameters
{
	public List<int> OrderShipmentIDs;

	public List<int> OrderIDs;

	public int DepositorID;

	public int LogisticSiteID;

	public Action<object, EventArgs> Completed;
}
