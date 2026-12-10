using System.Data;

namespace Mantis.LVision.Interfaces;

public class Order
{
	public class OrderProductInfo
	{
		public int productID;

		public double Quantity;

		public int ItemUnitID;

		public int ID;
	}

	public class OrderCustomerInfo
	{
		public object FullName;

		public object ShortName;

		public object Activity;

		public object AFM;

		public object DOY;

		public object Contact;

		public object Address;

		public object Area;

		public object City;

		public object Country;

		public object ZipCode;

		public object Phone;

		public object FAX;

		public object Email;
	}

	public string CustomerCode;

	public int LogisticSiteID;

	public int LogisticUnitID;

	public int DepositorID;

	public OrderProductInfo[] Products;

	public int OrderTypeID;

	public OrderCustomerInfo Customer;

	public string OrderCode;

	public string OrderShipmentCode;

	public DataSet dsOrder;

	public DataSet dsOrderAttributesValues;

	public DataSet dsOrderCustomer;

	public DataSet dsOrderDelivery;

	public DataSet dsOrderReceiver;

	public DataSet dsOrderContactDetails;

	public DataSet dsOrderCharge;

	public DataSet dsOrderItems;

	public DataSet dsOrderItemAttrValue;

	public DataSet dsOrderItemNotes;

	public DataSet dsOrderItemOrdAttrValue;

	public DataSet dsOrderShipment;

	public DataSet dsOrderShipItem;

	public DataSet dsOrderShipItemAnalysis;
}
