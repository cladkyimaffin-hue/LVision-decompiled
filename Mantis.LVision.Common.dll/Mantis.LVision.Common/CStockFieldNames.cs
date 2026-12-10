namespace Mantis.LVision.Common;

public class CStockFieldNames
{
	public string Table;

	public string ID;

	public string RelationID;

	public string AttributeID;

	public string Value;

	public string DomainID;

	private int m_Type;

	public int FieldType => m_Type;

	public CStockFieldNames()
	{
		_New(0);
		m_Type = 0;
	}

	public CStockFieldNames(int isCalled)
	{
		_New(isCalled);
		m_Type = isCalled;
	}

	private void _New(int isCalled)
	{
		switch (isCalled)
		{
		case 0:
			Table = "LV_StockAttributesValues";
			ID = "sav_ID";
			RelationID = "sav_StockID";
			AttributeID = "sav_AttributeID";
			Value = "sav_Value";
			DomainID = "sav_DomainID";
			break;
		case 1:
			Table = "LV_TaskAttributesValues";
			ID = "tav_ID";
			RelationID = "tav_TaskID";
			AttributeID = "tav_AttributeID";
			Value = "tav_Value";
			DomainID = "tav_DomainID";
			break;
		case 2:
			Table = "COM_LotStockAttrValues";
			ID = "lsv_ID";
			RelationID = "lsv_LotID";
			AttributeID = "lsv_StockAttributeID";
			Value = "lsv_Value";
			DomainID = "lsv_DomainID";
			break;
		case 3:
			Table = "V_LogStockAttributes";
			ID = "lsa_ID";
			RelationID = "lsk_LogID";
			AttributeID = "lsa_AttributeID";
			Value = "lsa_Value";
			DomainID = "lsa_DomainID";
			break;
		case 4:
			Table = "LV_CountStockAttrValues";
			ID = "cav_ID";
			RelationID = "cav_CountStockID";
			AttributeID = "cav_StockAttributeID";
			Value = "cav_Value";
			DomainID = "cav_DomainID";
			break;
		case 5:
			Table = "lv_customerattributevalues";
			ID = "ctv_ID";
			RelationID = "ctv_CustomerID";
			AttributeID = "ctv_AttributeID";
			Value = "ctv_value";
			DomainID = "ctv_DomainID";
			break;
		case 6:
			Table = "lv_custbranchattrvalues";
			ID = "cbv_ID";
			RelationID = "cbv_CustomerBranchID";
			AttributeID = "cbv_AttributeID";
			Value = "cbv_value";
			DomainID = "cbv_DomainID";
			break;
		case 7:
			Table = "COM_VariantStockAttrValues";
			ID = "vsv_ID";
			RelationID = "vsv_VariantID";
			AttributeID = "vsv_StockAttributeID";
			Value = "vsv_Value";
			DomainID = "vsv_DomainID";
			break;
		case 9:
			Table = "LV_CountDtlStockAttrValues";
			ID = "clv_ID";
			RelationID = "clv_CountDetailStockID";
			AttributeID = "clv_StockAttributeID";
			Value = "clv_Value";
			DomainID = "clv_DomainID";
			break;
		case 10:
			Table = "COM_InvAttributesValues";
			ID = "iav_ID";
			RelationID = "iav_InventoryID";
			AttributeID = "iav_AttributeID";
			Value = "iav_Value";
			DomainID = "iav_DomainID";
			break;
		case 8:
			break;
		}
	}
}
