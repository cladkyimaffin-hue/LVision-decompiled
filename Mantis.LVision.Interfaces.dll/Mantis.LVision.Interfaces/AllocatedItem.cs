using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class AllocatedItem
{
	public int LocationID;

	public string SSCC;

	public int OrderTypeID;

	public int DepositorID;

	public List<int> OrderItems;

	public List<int> OrderShipItems;

	public List<int> OrderShipments;

	public Dictionary<int, AllocatedOrderItem> OrderItem;
}
