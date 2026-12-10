using System.Data;

namespace Mantis.LVision.Common;

public class AttributeTagInfo
{
	public int AttributeID;

	public string AttributeType;

	public enmIsAttribute eIsAttribute;

	public string AttributeName;

	public string CustomValues;

	public DataSet dsList;

	public AttributeTagInfo()
	{
	}

	public AttributeTagInfo(int xAttributeID, string xAttributeType, enmIsAttribute xeIsAttribute, string xAttributeName)
	{
		AttributeID = xAttributeID;
		AttributeType = xAttributeType;
		eIsAttribute = xeIsAttribute;
		AttributeName = xAttributeName;
	}

	public new string ToString()
	{
		if (eIsAttribute == enmIsAttribute.Customer)
		{
			return "Customer";
		}
		if (eIsAttribute == enmIsAttribute.CustomerBranch)
		{
			return "CustomerBranch";
		}
		if (eIsAttribute == enmIsAttribute.DispatchList)
		{
			return "DispatchList";
		}
		if (eIsAttribute == enmIsAttribute.Document)
		{
			return "Document";
		}
		if (eIsAttribute == enmIsAttribute.Order)
		{
			return "Order";
		}
		if (eIsAttribute == enmIsAttribute.PurchaseOrder)
		{
			return "PurchaseOrder";
		}
		if (eIsAttribute == enmIsAttribute.Receipt)
		{
			return "Receipt";
		}
		if (eIsAttribute == enmIsAttribute.Returns)
		{
			return "Returns";
		}
		if (eIsAttribute == enmIsAttribute.Shipment)
		{
			return "Shipment";
		}
		if (eIsAttribute == enmIsAttribute.Form)
		{
			return "Form";
		}
		if (eIsAttribute == enmIsAttribute.Stock)
		{
			return "Stock";
		}
		if (eIsAttribute == enmIsAttribute.Supplier)
		{
			return "Supplier";
		}
		if (eIsAttribute == enmIsAttribute.Container)
		{
			return "Container";
		}
		return string.Empty;
	}
}
