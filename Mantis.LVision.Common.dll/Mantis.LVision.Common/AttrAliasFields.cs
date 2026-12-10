namespace Mantis.LVision.Common;

public class AttrAliasFields
{
	public string Attr_ID;

	public string Attr_Name;

	public string Attr_Type;

	public string Attr_ReadOnly;

	public string Item_ID;

	public string Item_MasterID;

	public string Item_ProductID;

	public string ItemAttr_ID;

	public string ItemAttr_MasterID;

	public string ItemAttr_AttrID;

	public string ItemAttr_Value;

	public string ItemAttr_DomainID;

	public string Attr_ModifyCompletedLED;

	public AttrAliasFields(string xAttr_ID, string xAttr_Name, string xAttr_Type, string xAttr_ReadOnly, string xItem_ID, string xItem_MasterID, string xItem_ProductID, string xItemAttr_ID, string xItemAttr_MasterID, string xItemAttr_AttrID, string xItemAttr_Value, string xItemAttr_DomainID)
	{
		Attr_ID = xAttr_ID;
		Attr_Name = xAttr_Name;
		Attr_Type = xAttr_Type;
		Attr_ReadOnly = xAttr_ReadOnly;
		Attr_ModifyCompletedLED = string.Empty;
		Item_ID = xItem_ID;
		Item_MasterID = xItem_MasterID;
		Item_ProductID = xItem_ProductID;
		ItemAttr_ID = xItemAttr_ID;
		ItemAttr_MasterID = xItemAttr_MasterID;
		ItemAttr_AttrID = xItemAttr_AttrID;
		ItemAttr_Value = xItemAttr_Value;
		ItemAttr_DomainID = xItemAttr_DomainID;
	}

	public AttrAliasFields(string xAttr_ID, string xAttr_Name, string xAttr_Type, string xAttr_ReadOnly, string xItem_ID, string xItem_MasterID, string xItem_ProductID, string xItemAttr_ID, string xItemAttr_MasterID, string xItemAttr_AttrID, string xItemAttr_Value, string xItemAttr_DomainID, string xAttr_ModifyCompletedLED)
	{
		Attr_ID = xAttr_ID;
		Attr_Name = xAttr_Name;
		Attr_Type = xAttr_Type;
		Attr_ReadOnly = xAttr_ReadOnly;
		Attr_ModifyCompletedLED = xAttr_ModifyCompletedLED;
		Item_ID = xItem_ID;
		Item_MasterID = xItem_MasterID;
		Item_ProductID = xItem_ProductID;
		ItemAttr_ID = xItemAttr_ID;
		ItemAttr_MasterID = xItemAttr_MasterID;
		ItemAttr_AttrID = xItemAttr_AttrID;
		ItemAttr_Value = xItemAttr_Value;
		ItemAttr_DomainID = xItemAttr_DomainID;
	}
}
