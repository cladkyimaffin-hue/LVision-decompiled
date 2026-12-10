namespace Mantis.LVision.Interfaces;

public class AllocatedOrderItem
{
	public int orderID;

	public int productID;

	public int Line;

	public AllocatedOrderItem(int id, int orderproduct, int orderline)
	{
		Line = orderline;
		orderID = id;
		productID = orderproduct;
	}
}
