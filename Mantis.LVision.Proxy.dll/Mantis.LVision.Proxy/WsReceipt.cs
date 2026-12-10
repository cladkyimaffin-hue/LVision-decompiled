using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsReceipt
{
	public DataSet OpenReceipt(int[] ReceiptIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceipt(ReceiptIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptByPOID(int PurchaseOrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByPOID(PurchaseOrderID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptType(ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptType(ds, frm) ?? num;
	}

	public DataSet GetReturnCodes(string codeLike, int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnCodes(codeLike, depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetReturnCodes(ILVisionForm frm, string codeLike)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnCodes(codeLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetReceiptCodes(string codeLike, int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptCodes(codeLike, depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public string GetReceiptStatusCode(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptStatusCode(ReceiptID, frm);
		}
		string result = default;
		return result;
	}

	public string GetReturnStatusCode(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnStatusCode(ReturnID, frm);
		}
		string result = default;
		return result;
	}

	public DataSet OpenReceiptByRCISSCC(int DepositorID, string ReceiptCode, string ReceiptStatusCodes, string SupplierCode, ILVisionForm frm, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByRCISSCC(DepositorID, ReceiptCode, ReceiptStatusCodes, SupplierCode, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemsExtra(int ReturnID, ILVisionForm frm, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemsExtra(ReturnID, frm, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemsExtra(int ReceiptID, ILVisionForm frm, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemsExtra(ReceiptID, frm, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemsBySSCC(string rciSSCC, ILVisionForm frm, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemsBySSCC(rciSSCC, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetReceiptCodes(ILVisionForm frm, string codeLike)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptCodes(codeLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptDataByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptDataByCode(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByCode(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchReceipt(DataSet dsCriteria, string Identity, ILVisionForm frm, int purchaseOrderID, int iRelatedStatements, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReceipt(dsCriteria, Identity, frm, purchaseOrderID, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchReceipt(DataSet dsCriteria, string Identity, ILVisionForm frm, int purchaseOrderID = 0, int iRelatedStatements = 0, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReceipt(dsCriteria, Identity, frm, purchaseOrderID, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenReceiptDatasets(int ReceiptID, ref DataSet dsReceipt, ref DataSet dsReceiptItem, ref DataSet dsReceiptItemAttrValue, ref DataSet dsReceiptExpLocations, ref DataSet dsReceiptLocations, ref DataSet dsReceiptAttributeValues, ref DataSet dsReceiptUsers, ref DataSet dsReceiptClark, ref DataSet dsReceiptCharge, ref DataSet dsReceiptItemRctAttrValue, ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPurchaseOrderItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.OpenReceiptDatasets(ReceiptID, ref dsReceipt, ref dsReceiptItem, ref dsReceiptItemAttrValue, ref dsReceiptExpLocations, ref dsReceiptLocations, ref dsReceiptAttributeValues, ref dsReceiptUsers, ref dsReceiptClark, ref dsReceiptCharge, ref dsReceiptItemRctAttrValue, ref dsReceiptPurchaseOrder, ref dsReceiptPurchaseOrderItem, frm) ?? flag;
	}

	public DataSet OpenReceipt(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceipt(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceipt(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceipt(ds, frm) ?? num;
	}

	public DataSet OpenReceiptItem(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItem(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemSimple(int ReceiptID, ILVisionForm frm, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemSimple(ReceiptID, frm, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemSimple(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemSimple(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemSimple(int ReceiptID, ILVisionForm frm, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemSimple(ReceiptID, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemIDs(int ReceiptID, ILVisionForm frm, int[] ProductIDs, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemIDs(ReceiptID, frm, ProductIDs, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemsByIDs(int[] ReceiptItemIDs, ILVisionForm frm, int[] productIDs)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemsByIDs(ReceiptItemIDs, frm, productIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemsByIDs(int[] ReceiptItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemsByIDs(ReceiptItemIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemsByIDs(int[] ReceiptItemIDs, ILVisionForm frm, int[] productIDs)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemsByIDs(ReceiptItemIDs, frm, productIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemsByProductIDs(int ReceiptID, int[] ProductIDs, ILVisionForm frm, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemsByProductIDs(ReceiptID, ProductIDs, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemsByIDs(int[] ReceiptItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemsByIDs(ReceiptItemIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemAttrValueByProductIDs(int ReceiptID, int[] ProductIDs, ILVisionForm frm, string fields = null, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemAttrValueByProductIDs(ReceiptID, ProductIDs, frm, fields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemsByProductIDs(int ReceiptID, int[] ProductIDs, ILVisionForm frm, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemsByProductIDs(ReceiptID, ProductIDs, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemAttrValue(int ReceiptItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemAttrValue(ReceiptItemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemAttrValueByIDs(string ReceiptItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemAttrValueByIDs(ReceiptItemIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptItemRctAttrValueByIDs(string ReceiptItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptItemRctAttrValueByIDs(ReceiptItemIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetReturnCodeFromExpLocation(ILVisionForm frm, int LocationID, ref string ReturnCode)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.GetReturnCodeFromExpLocation(frm, LocationID, ref ReturnCode) ?? num;
	}

	public int[] GetReturnCodeFromExpLocation(ILVisionForm frm, int LocationID, ref string[] ReturnCodes)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnCodeFromExpLocation(frm, LocationID, ref ReturnCodes);
		}
		int[] result = default;
		return result;
	}

	public int[] GetReceiptCodeFromExpLocation(ILVisionForm frm, int LocationID, ref string[] ReceiptCodes)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptCodeFromExpLocation(frm, LocationID, ref ReceiptCodes);
		}
		int[] result = default;
		return result;
	}

	public int GetReceiptCodeFromExpLocation(ILVisionForm frm, int LocationID, ref string ReceiptCode)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.GetReceiptCodeFromExpLocation(frm, LocationID, ref ReceiptCode) ?? num;
	}

	public DataSet OpenReturnLocations(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnLocations(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int AddReceiptExpLocations(int ReceiptID, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.AddReceiptExpLocations(ReceiptID, LocationID, frm) ?? num;
	}

	public int DeleteReceiptExpLocations(int ReceiptID, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.DeleteReceiptExpLocations(ReceiptID, LocationID, frm) ?? num;
	}

	public DataSet GetReceiptExpLocations(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptExpLocations(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptExpLocations(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptExpLocations(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptLocations(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptLocations(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptItems(DataSet dsReceiptItems, DataSet dsReceiptAttrItems, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptItems(dsReceiptItems, dsReceiptAttrItems, frm) ?? num;
	}

	public int UpdateReceiptItems(DataSet dsReceiptItems, DataSet dsReceiptAttrItems, ILVisionForm frm, DataSet dsPurchaseOrderItems)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptItems(dsReceiptItems, dsReceiptAttrItems, frm, dsPurchaseOrderItems) ?? num;
	}

	public int UpdateReceiptDatasets(ref DataSet dsReceipt, ref DataSet dsReceiptItem, ref DataSet dsReceiptItemAttrValue, ref DataSet dsReceiptLocation, ref DataSet dsReceiptExpectLocation, ref DataSet dsReceiptUser, ref DataSet dsReceiptAttributeValues, ref DataSet dsReceiptClark, ref DataSet dsReceiptCharge, ref DataSet dsReceiptRctItemAttrValue, ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPurchaseOrderItem, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptDatasets(dsReceipt, dsReceiptItem, dsReceiptItemAttrValue, dsReceiptLocation, dsReceiptExpectLocation, dsReceiptUser, dsReceiptAttributeValues, dsReceiptClark, dsReceiptCharge, dsReceiptRctItemAttrValue, dsReceiptPurchaseOrder, dsReceiptPurchaseOrderItem, frm) ?? num;
	}

	public bool IsReceiptAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.IsReceiptAttributeUsed(frm, attributeID, value) ?? flag;
	}

	public bool OpenReceiptAttributesDatasets(int receiptAttrID, ref DataSet dsReceiptAttr, ref DataSet dsReceiptAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.OpenReceiptAttributesDatasets(receiptAttrID, ref dsReceiptAttr, ref dsReceiptAttrList, ref dsAttrListValue, ref dsAttrLabel, frm) ?? flag;
	}

	public int UpdateReceiptAttributesDatasets(ref DataSet dsReceiptAttr, ref DataSet dsReceiptAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptAttributesDatasets(ref dsReceiptAttr, ref dsReceiptAttrList, ref dsAttrListValue, ref dsAttrLabel, frm) ?? 0;
	}

	public DataSet OpenReceiptAttributeList(int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptAttributeList(AttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptAttributesByID(int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptAttributesByID(AttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptAttributes(ILVisionForm frm, ReceiptReturnAttributeType UseCode = ReceiptReturnAttributeType.ALL)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptAttributes(frm, (Mantis.LVision.DBAccess.Interfaces.ReceiptReturnAttributeType)UseCode);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptAttributes(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptAttributes(ds, frm) ?? num;
	}

	public int UpdateReceiptAttributeList(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptAttributeList(ds, frm) ?? num;
	}

	public DataSet OpenReturnAttributeValues(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnAttributeValues(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptAttributeValues(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptAttributeValues(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptClark(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptClark(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptByDepositorAndCode(int DepositorID, string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByDepositorAndCode(DepositorID, Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptByStatus(int depositorID, string receiptCode, string ReceiptStatusCodes, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByStatus(depositorID, receiptCode, ReceiptStatusCodes, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptByStatusAndSupplier(int DepositorID, string ReceiptCode, string ReceiptStatusCodes, string SupplierCode, ILVisionForm frm, string ExtraWhere = null)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptByStatusAndSupplier(DepositorID, ReceiptCode, ReceiptStatusCodes, SupplierCode, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptLocationDuration(double Duration, int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptLocationDuration(Duration, ReceiptID, frm) ?? num;
	}

	public DataSet OpenReceiptStatistics(int ProductID, int InputPackTypeID, int ReceiptPackTypeID, int Clarks, int Hands, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptStatistics(ProductID, InputPackTypeID, ReceiptPackTypeID, Clarks, Hands, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptStatistics(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReceiptStatistics(ref ds, frm) ?? num;
	}

	public DataSet SearchReceiptStatistics(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReceiptStatistics(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptStatisticsByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptStatisticsByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnCustomer(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnCustomer(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturn(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturn(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnReason(ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReturnReason(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturnReason(ref ds, frm) ?? num;
	}

	public DataSet OpenReturnClark(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnClark(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchReturn(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReturn(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchReturn(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements = 0, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReturn(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchReturn(ILVisionForm frm, string Fields = "*", string ExpectedDate = "", string GeoSectorIDs = "")
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchReturn(frm, Fields, ExpectedDate, GeoSectorIDs);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReturn(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturn(ref ds, frm) ?? num;
	}

	public int GetReturnStockReserveReasonID(ILVisionForm frm, int ReturnID, int[] ReturnItemIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.GetReturnStockReserveReasonID(frm, ReturnID, ReturnItemIDs) ?? num;
	}

	public string GetReturnStockReserveReasonCode(ILVisionForm frm, int ReturnID, int[] ReturnItemIDs)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnStockReserveReasonCode(frm, ReturnID, ReturnItemIDs);
		}
		string result = default;
		return result;
	}

	public int GetReturnUnsuitReasonID(ILVisionForm frm, int ReturnID, int[] ReturnItemIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.GetReturnUnsuitReasonID(frm, ReturnID, ReturnItemIDs) ?? num;
	}

	public string GetReturnUnsuitReasonCode(ILVisionForm frm, int ReturnID, int[] ReturnItemIDs)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReturnUnsuitReasonCode(frm, ReturnID, ReturnItemIDs);
		}
		string result = default;
		return result;
	}

	public DataSet OpenReturnByCode(string ReturnCode, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnByCode(ReturnCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnByCode(string ReturnCode, ILVisionForm frm, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnByCode(ReturnCode, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnByStatus(int DepositorID, string ReturnCode, string RetrunStatusCodes, ILVisionForm frm, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnByStatus(DepositorID, ReturnCode, RetrunStatusCodes, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenReturnDatasets(int ReturnID, ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.OpenReturnDatasets(ReturnID, ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm) ?? flag;
	}

	public bool OpenReturnDatasets(int ReturnID, ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ref DataSet dsReturnSender, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.OpenReturnDatasets(ReturnID, ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm, ref dsReturnSender) ?? flag;
	}

	public bool OpenReturnDatasets(int ReturnID, ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ILVisionForm frm, ref DataSet dsReturnSender, ref DataSet dsCharge)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.OpenReturnDatasets(ReturnID, ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm, ref dsReturnSender, ref dsCharge) ?? flag;
	}

	public int UpdateReturnDatasets(ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturnDatasets(ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm) ?? num;
	}

	public int UpdateReturnDatasets(ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ref DataSet dsReturnSender, ILVisionForm frm, bool bDelExisting = false)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturnDatasets(ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm, ref dsReturnSender, bDelExisting) ?? num;
	}

	public int UpdateReturnDatasets(ref DataSet dsReturn, ref DataSet dsReturnItems, ref DataSet dsReturnItemAttrValue, ref DataSet dsReturnCustomer, ref DataSet dsReturnLocations, ref DataSet dsReturnUsers, ref DataSet dsReturnClark, ref DataSet dsReturnItemRctAttrValue, ref DataSet dsReturnAttributesValues, ILVisionForm frm, ref DataSet dsReturnSender, bool bDelExisting, ref DataSet dsCharge)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturnDatasets(ref dsReturn, ref dsReturnItems, ref dsReturnItemAttrValue, ref dsReturnCustomer, ref dsReturnLocations, ref dsReturnUsers, ref dsReturnClark, ref dsReturnItemRctAttrValue, ref dsReturnAttributesValues, frm, ref dsReturnSender, bDelExisting, ref dsCharge) ?? num;
	}

	public DataSet OpenChargeType(ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenChargeType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateChargeType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateChargeType(ref ds, frm) ?? num;
	}

	public DataSet OpenTaskReceiveStock(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenTaskReceiveStock(ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskReceiveStockEx(int ReceiptID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		return receipt.OpenTaskReceiveStockEx(ReceiptID, DepositorID, ref AttrColumns, frm, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet OpenTaskReceiveStockEx(int ReceiptID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenTaskReceiveStockEx(ReceiptID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool isStockReserveReasonInStock(int ReserveReasonID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.isStockReserveReasonInStock(ReserveReasonID, frm) ?? flag;
	}

	public int UpdateReturnItems(DataSet dsReturnItems, DataSet dsReturnAttrItem, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.UpdateReturnItems(dsReturnItems, dsReturnAttrItem, frm) ?? num;
	}

	public DataSet OpenReturnItemAttrValueByIDs(string ReturnItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemAttrValueByIDs(ReturnItemIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItem(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItem(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemSimple(int ReturnID, ILVisionForm frm, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemSimple(ReturnID, frm, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemSimple(int ReturnID, ILVisionForm frm, string ExtraWhere)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemSimple(ReturnID, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReturnItemSimple(int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReturnItemSimple(ReturnID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductSupplier(int SupplierID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchProductSupplier(SupplierID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductSupplier(int SupplierID, int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.SearchProductSupplier(SupplierID, ReceiptID, frm);
		}
		DataSet result = default;
		return result;
	}

	public double CUQuantitySum(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		double num = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.CUQuantitySum(frm, ProductID) ?? num;
	}

	public DataSet ReceiptQuantityInfo(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.ReceiptQuantityInfo(frm, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReceiptPrintLabel(int receiptID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenReceiptPrintLabel(receiptID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public int[] GetReceiptPurchaseOrders(int receiptID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.GetReceiptPurchaseOrders(receiptID, frm);
		}
		int[] result = default;
		return result;
	}

	public DataSet OpenMaterialsByPSReceipt(int bomID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenMaterialsByPSReceipt(bomID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductProductionSpecReceipt(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceipt receipt = (IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs);
		if (receipt != null)
		{
			return receipt.OpenProductProductionSpecReceipt(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool CheckReceiptEmployee(int EmployeeID, int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT, ref oArgs))?.CheckReceiptEmployee(EmployeeID, ReceiptID, frm) ?? flag;
	}
}
