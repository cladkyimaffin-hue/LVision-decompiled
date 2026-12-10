using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class ItemsTableAffectedType
{
	public List<int> Receipts { get; }

	public List<int> Orders { get; }

	public List<int> PurchaseOrders { get; }

	public List<int> Returns { get; }

	public ItemsTableAffectedType()
	{
		Receipts = new List<int>();
		Orders = new List<int>();
		PurchaseOrders = new List<int>();
		Returns = new List<int>();
	}

	public void Clear()
	{
		Orders.Clear();
		Receipts.Clear();
		Returns.Clear();
		PurchaseOrders.Clear();
	}
}
