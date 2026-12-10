namespace Mantis.LVision.Common;

public class CStockFieldNamesEx
{
	public string Table;

	public string ID;

	public string RelationID;

	public string AttributeID;

	public string Value;

	public string DomainID;

	public CStockFieldNamesEx()
	{
		_New(0);
	}

	public CStockFieldNamesEx(int isCalled)
	{
		_New(isCalled);
	}

	private void _New(int isCalled)
	{
		switch (isCalled)
		{
		case 0:
			Table = "LV_StockAttributesValuesEx";
			ID = "sax_ID";
			RelationID = "sax_StockID";
			AttributeID = "sax_AttributeID";
			Value = "sax_Value";
			DomainID = "sax_DomainID";
			break;
		case 1:
			Table = "LV_TaskAttributesValuesEx";
			ID = "tax_ID";
			RelationID = "tax_TaskID";
			AttributeID = "tax_AttributeID";
			Value = "tax_Value";
			DomainID = "tax_DomainID";
			break;
		case 2:
			break;
		case 3:
			break;
		case 4:
			Table = "LV_CountDtlStockAttrValuesEx";
			ID = "clx_ID";
			RelationID = "clx_CountDetailStockID";
			AttributeID = "clx_StockAttributeID";
			Value = "clx_Value";
			DomainID = "clx_DomainID";
			break;
		}
	}
}
