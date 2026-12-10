using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LinkManagerNode : ISerializable
{
	private LinkManagerNodeCollection m_Nodes;

	public string Text;

	public string name;

	public string type;

	public string value;

	public string key;

	public string FriendlyName;

	public string RequiredFieldsOnInsert;

	public string TablesExecOrder;

	public int maxFieldLength;

	public string colDataType;

	public string sProperty1;

	public string sProperty2;

	public string sProperty3;

	public string MasterInsertValue;

	public string DefaultInsertValue;

	public string TableName;

	public string CodeTableName;

	public string CodeFieldName;

	public string IDFieldName;

	public string CodehtAlias;

	public string FKTableName;

	public string FKFieldName;

	public string FKFieldCode;

	public string FKsql;

	public bool allowDuplicates;

	public bool bProperty1;

	public bool bProperty2;

	public bool bProperty3;

	public bool bIsLED;

	public bool bUniqueAccrossRows;

	public bool bFKoutOfScope;

	public bool bPrimaryKey;

	public bool bMasterID;

	public bool bMasterCode;

	public bool bMatchingField;

	public bool bRequiredField;

	public bool bIsFK;

	public bool bInvisible;

	public bool CreateNewDBentry;

	public bool bCacheSQL;

	public int indx;

	public LinkManagerNodeCollection Nodes => m_Nodes;

	public LinkManagerNode()
	{
		m_Nodes = new LinkManagerNodeCollection();
		RequiredFieldsOnInsert = "";
		TablesExecOrder = "";
		maxFieldLength = 64;
		colDataType = "";
		sProperty1 = "";
		sProperty2 = "";
		sProperty3 = "";
		MasterInsertValue = "";
		DefaultInsertValue = "";
		TableName = "";
		CodeTableName = "";
		CodeFieldName = "";
		IDFieldName = "";
		CodehtAlias = "";
		FKTableName = "";
		FKFieldName = "";
		FKFieldCode = "";
		FKsql = "";
		allowDuplicates = false;
		bProperty1 = false;
		bProperty2 = false;
		bProperty3 = false;
		bIsLED = false;
		bUniqueAccrossRows = false;
		bFKoutOfScope = false;
		bPrimaryKey = false;
		bMasterID = false;
		bMasterCode = false;
		bMatchingField = false;
		bRequiredField = false;
		bIsFK = false;
		bInvisible = false;
		CreateNewDBentry = false;
		bCacheSQL = true;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "allowDuplicates", allowDuplicates, typeof(bool));
		SerializeTools.ValueAdd(info, "bCacheSQL", bCacheSQL, typeof(bool));
		SerializeTools.ValueAdd(info, "bFKoutOfScope", bFKoutOfScope, typeof(bool));
		SerializeTools.ValueAdd(info, "bInvisible", bInvisible, typeof(bool));
		SerializeTools.ValueAdd(info, "bIsFK", bIsFK, typeof(bool));
		SerializeTools.ValueAdd(info, "bIsLED", bIsLED, typeof(bool));
		SerializeTools.ValueAdd(info, "bMasterCode", bMasterCode, typeof(bool));
		SerializeTools.ValueAdd(info, "bMasterID", bMasterID, typeof(bool));
		SerializeTools.ValueAdd(info, "bMatchingField", bMatchingField, typeof(bool));
		SerializeTools.ValueAdd(info, "bPrimaryKey", bPrimaryKey, typeof(bool));
		SerializeTools.ValueAdd(info, "bProperty1", bProperty1, typeof(bool));
		SerializeTools.ValueAdd(info, "bProperty2", bProperty2, typeof(bool));
		SerializeTools.ValueAdd(info, "bProperty3", bProperty3, typeof(bool));
		SerializeTools.ValueAdd(info, "bRequiredField", bRequiredField, typeof(bool));
		SerializeTools.ValueAdd(info, "bUniqueAccrossRows", bUniqueAccrossRows, typeof(bool));
		SerializeTools.ValueAdd(info, "CodeFieldName", CodeFieldName, typeof(string));
		SerializeTools.ValueAdd(info, "CodehtAlias", CodehtAlias, typeof(string));
		SerializeTools.ValueAdd(info, "CodeTableName", CodeTableName, typeof(string));
		SerializeTools.ValueAdd(info, "colDataType", colDataType, typeof(string));
		SerializeTools.ValueAdd(info, "CreateNewDBentry", CreateNewDBentry, typeof(bool));
		SerializeTools.ValueAdd(info, "DefaultInsertValue", DefaultInsertValue, typeof(string));
		SerializeTools.ValueAdd(info, "FKFieldCode", FKFieldCode, typeof(string));
		SerializeTools.ValueAdd(info, "FKFieldName", FKFieldName, typeof(string));
		SerializeTools.ValueAdd(info, "FKsql", FKsql, typeof(string));
		SerializeTools.ValueAdd(info, "FKTableName", FKTableName, typeof(string));
		SerializeTools.ValueAdd(info, "FriendlyName", FriendlyName, typeof(string));
		SerializeTools.ValueAdd(info, "IDFieldName", IDFieldName, typeof(string));
		SerializeTools.ValueAdd(info, "indx", indx, typeof(int));
		SerializeTools.ValueAdd(info, "key", key, typeof(string));
		SerializeTools.ValueAdd(info, "MasterInsertValue", MasterInsertValue, typeof(string));
		SerializeTools.ValueAdd(info, "maxFieldLength", maxFieldLength, typeof(int));
		SerializeTools.ValueAdd(info, "name", name, typeof(string));
		SerializeTools.ValueAdd(info, "Nodes", Nodes, typeof(LinkManagerNodeCollection));
		SerializeTools.ValueAdd(info, "sProperty1", sProperty1, typeof(string));
		SerializeTools.ValueAdd(info, "sProperty2", sProperty2, typeof(string));
		SerializeTools.ValueAdd(info, "sProperty3", sProperty3, typeof(string));
		SerializeTools.ValueAdd(info, "TableName", TableName, typeof(string));
		SerializeTools.ValueAdd(info, "TablesExecOrder", TablesExecOrder, typeof(string));
		SerializeTools.ValueAdd(info, "Text", Text, typeof(string));
		SerializeTools.ValueAdd(info, "type", type, typeof(string));
		SerializeTools.ValueAdd(info, "value", value, typeof(string));
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetObjectData
		this.GetObjectData(info, context);
	}

	public LinkManagerNode(SerializationInfo info, StreamingContext context)
	{
		m_Nodes = new LinkManagerNodeCollection();
		RequiredFieldsOnInsert = "";
		TablesExecOrder = "";
		maxFieldLength = 64;
		colDataType = "";
		sProperty1 = "";
		sProperty2 = "";
		sProperty3 = "";
		MasterInsertValue = "";
		DefaultInsertValue = "";
		TableName = "";
		CodeTableName = "";
		CodeFieldName = "";
		IDFieldName = "";
		CodehtAlias = "";
		FKTableName = "";
		FKFieldName = "";
		FKFieldCode = "";
		FKsql = "";
		allowDuplicates = false;
		bProperty1 = false;
		bProperty2 = false;
		bProperty3 = false;
		bIsLED = false;
		bUniqueAccrossRows = false;
		bFKoutOfScope = false;
		bPrimaryKey = false;
		bMasterID = false;
		bMasterCode = false;
		bMatchingField = false;
		bRequiredField = false;
		bIsFK = false;
		bInvisible = false;
		CreateNewDBentry = false;
		bCacheSQL = true;
		allowDuplicates = SerializeTools.ValueGet(info, "allowDuplicates", defaultValue: false);
		bCacheSQL = SerializeTools.ValueGet(info, "bCacheSQL", defaultValue: false);
		bFKoutOfScope = SerializeTools.ValueGet(info, "bFKoutOfScope", defaultValue: false);
		bInvisible = SerializeTools.ValueGet(info, "bInvisible", defaultValue: false);
		bIsFK = SerializeTools.ValueGet(info, "bIsFK", defaultValue: false);
		bIsLED = SerializeTools.ValueGet(info, "bIsLED", defaultValue: false);
		bMasterCode = SerializeTools.ValueGet(info, "bMasterCode", defaultValue: false);
		bMasterID = SerializeTools.ValueGet(info, "bMasterID", defaultValue: false);
		bMatchingField = SerializeTools.ValueGet(info, "bMatchingField", defaultValue: false);
		bPrimaryKey = SerializeTools.ValueGet(info, "bPrimaryKey", defaultValue: false);
		bProperty1 = SerializeTools.ValueGet(info, "bProperty1", defaultValue: false);
		bProperty2 = SerializeTools.ValueGet(info, "bProperty2", defaultValue: false);
		bProperty3 = SerializeTools.ValueGet(info, "bProperty3", defaultValue: false);
		bRequiredField = SerializeTools.ValueGet(info, "bRequiredField", defaultValue: false);
		bUniqueAccrossRows = SerializeTools.ValueGet(info, "bUniqueAccrossRows", defaultValue: false);
		CodeFieldName = SerializeTools.ValueGet(info, "CodeFieldName");
		CodehtAlias = SerializeTools.ValueGet(info, "CodehtAlias");
		CodeTableName = SerializeTools.ValueGet(info, "CodeTableName");
		colDataType = SerializeTools.ValueGet(info, "colDataType");
		CreateNewDBentry = SerializeTools.ValueGet(info, "CreateNewDBentry", defaultValue: false);
		DefaultInsertValue = SerializeTools.ValueGet(info, "DefaultInsertValue");
		FKFieldCode = SerializeTools.ValueGet(info, "FKFieldCode");
		FKFieldName = SerializeTools.ValueGet(info, "FKFieldName");
		FKsql = SerializeTools.ValueGet(info, "FKsql");
		FKTableName = SerializeTools.ValueGet(info, "FKTableName");
		FriendlyName = SerializeTools.ValueGet(info, "FriendlyName");
		IDFieldName = SerializeTools.ValueGet(info, "IDFieldName");
		indx = SerializeTools.ValueGet(info, "indx", 0);
		key = SerializeTools.ValueGet(info, "key");
		MasterInsertValue = SerializeTools.ValueGet(info, "MasterInsertValue");
		maxFieldLength = SerializeTools.ValueGet(info, "maxFieldLength", 0);
		name = SerializeTools.ValueGet(info, "name");
		m_Nodes = SerializeTools.ValueGet<LinkManagerNodeCollection>(info, "Nodes", null);
		sProperty1 = SerializeTools.ValueGet(info, "sProperty1");
		sProperty2 = SerializeTools.ValueGet(info, "sProperty2");
		sProperty3 = SerializeTools.ValueGet(info, "sProperty3");
		TableName = SerializeTools.ValueGet(info, "TableName");
		TablesExecOrder = SerializeTools.ValueGet(info, "TablesExecOrder");
		Text = SerializeTools.ValueGet(info, "Text");
		type = SerializeTools.ValueGet(info, "type");
		value = SerializeTools.ValueGet(info, "value");
	}
}
