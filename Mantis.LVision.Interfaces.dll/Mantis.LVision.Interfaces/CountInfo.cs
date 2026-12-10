using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class CountInfo
{
	public List<AllocatedItem> AllocatedItems;

	public int LocationID;

	public string SSCC;

	public Dictionary<int, decimal> OrderItemQuantities;

	public void AddAllocatedItem(int orderItemID, int orderTypeID, int depositorID, int orderShipItemID, int orderShipmentID, decimal qty, int orderID, int productID, int orderline)
	{
		AllocatedItem allocatedItem = new AllocatedItem();
		if (OrderItemQuantities == null)
		{
			OrderItemQuantities = new Dictionary<int, decimal>();
		}
		OrderItemQuantities.Add(orderItemID, qty);
		if (AllocatedItems != null)
		{
			foreach (AllocatedItem allocatedItem2 in AllocatedItems)
			{
				allocatedItem = allocatedItem2;
				if (allocatedItem.OrderTypeID == orderTypeID && allocatedItem.DepositorID == depositorID && Operators.CompareString(allocatedItem.SSCC, SSCC, TextCompare: false) == 0 && allocatedItem.LocationID == LocationID)
				{
					if (allocatedItem.OrderShipItems == null)
					{
						allocatedItem.OrderShipItems = new List<int>();
					}
					if (allocatedItem.OrderShipments == null)
					{
						allocatedItem.OrderShipments = new List<int>();
					}
					if (allocatedItem.OrderItems == null)
					{
						allocatedItem.OrderItems = new List<int>();
					}
					allocatedItem.OrderShipItems.Add(orderShipItemID);
					allocatedItem.OrderShipments.Add(orderShipmentID);
					allocatedItem.OrderItems.Add(orderItemID);
					if (allocatedItem.OrderItem == null)
					{
						allocatedItem.OrderItem = new Dictionary<int, AllocatedOrderItem>();
					}
					allocatedItem.OrderItem.Add(orderItemID, new AllocatedOrderItem(orderID, productID, orderline));
					return;
				}
			}
		}
		else
		{
			AllocatedItems = new List<AllocatedItem>();
		}
		allocatedItem.OrderShipItems = new List<int>();
		allocatedItem.OrderShipments = new List<int>();
		allocatedItem.OrderItems = new List<int>();
		allocatedItem.OrderShipItems.Add(orderShipItemID);
		allocatedItem.OrderShipments.Add(orderShipmentID);
		allocatedItem.OrderItems.Add(orderItemID);
		allocatedItem.DepositorID = depositorID;
		allocatedItem.OrderTypeID = orderTypeID;
		allocatedItem.LocationID = LocationID;
		allocatedItem.SSCC = SSCC;
		allocatedItem.OrderItem = new Dictionary<int, AllocatedOrderItem> { 
		{
			orderItemID,
			new AllocatedOrderItem(orderID, productID, orderline)
		} };
		AllocatedItems.Add(allocatedItem);
	}
}
