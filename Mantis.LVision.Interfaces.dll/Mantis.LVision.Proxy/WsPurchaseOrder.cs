using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsPurchaseOrder
{
	public DataSet OpenProgressStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenProgressStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrderType(ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrderType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdatePurchaseOrderType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.UpdatePurchaseOrderType(ref ds, frm) ?? num;
	}

	public DataSet SearchPurchaseOrder(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.SearchPurchaseOrder(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchPurchaseOrder(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.SearchPurchaseOrder(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrder(int PurchaseOrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrder(PurchaseOrderID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrder(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrder(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrder(int DepositorID, string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrder(DepositorID, Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrder(int DepositorID, string Code, string statusCodes, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrder(DepositorID, Code, statusCodes, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrder(int DepositorID, string Code, string statusCodes, int supplierID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrder(DepositorID, Code, statusCodes, supplierID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPurchaseOrderItem(int PurchaseOrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrderItem(PurchaseOrderID, frm);
		}
		DataSet result = default;
		return result;
	}

	public void OpenPOItemAttrValues(int[] POIDs, ref DataSet dsAttr, ref DataSet dsReceiptAttr, ILVisionForm frm)
	{
		object oArgs = null;
		((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPOItemAttrValues(POIDs, ref dsAttr, ref dsReceiptAttr, frm);
	}

	public void OpenPOItemDetails(int[] purchaseOrderIDs, ref DataSet dsPurchaseOrder, ref DataSet dsPurchaseOrderItems, ref string[] attrColumns, ILVisionForm frm, string extraItemFields, string extraItemFrom, string extraItemWhere)
	{
		object oArgs = null;
		((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPOItemDetails(purchaseOrderIDs, ref dsPurchaseOrder, ref dsPurchaseOrderItems, ref attrColumns, frm, extraItemFields, extraItemFrom, extraItemWhere);
	}

	public void OpenPOItemDetails(int[] purchaseOrderIDs, ref DataSet dsPurchaseOrder, ref DataSet dsPurchaseOrderItems, ref string[] attrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPOItemDetails(purchaseOrderIDs, ref dsPurchaseOrder, ref dsPurchaseOrderItems, ref attrColumns, frm);
	}

	public DataSet OpenPOItemAttrValueByPO(int POID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPOItemAttrValueByPO(POID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int[] GetPurchaseOrderItemIDs(int PurchaseOrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.GetPurchaseOrderItemIDs(PurchaseOrderID, frm);
		}
		int[] result = default;
		return result;
	}

	public DataSet OpenPOItemAttrValue(int POItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPOItemAttrValue(POItemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdatePurchaseOrderDatasets(ref DataSet dsPurchaseOrder, ref DataSet dsPurchaseOrderItem, ref DataSet dsPOItemAttrValue, ILVisionForm frm, string POdeleteCode = "", DataSet dsPOItemRctAttrValue = null, DataSet dsPurchaseOrderAttrValue = null)
	{
		object oArgs = null;
		int num = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.UpdatePurchaseOrderDatasets(dsPurchaseOrder, dsPurchaseOrderItem, dsPOItemAttrValue, frm, POdeleteCode, dsPOItemRctAttrValue, dsPurchaseOrderAttrValue) ?? num;
	}

	public int UpdatePurchaseOrder(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.UpdatePurchaseOrder(ds, frm) ?? num;
	}

	public bool OpenPurchaseOrderDatasets(int purchaseOrderID, ref DataSet dsPurchaseOrder, ref DataSet dsPurchaseOrderItems, ref DataSet dsPurchaseOrderItemAttrValues, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsPurchOrderItemRctAttrValues, [Optional][DefaultParameterValue(null)] ref DataSet dsPurchOrderAttributes)
	{
		object oArgs = null;
		bool flag = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPurchaseOrderDatasets(purchaseOrderID, ref dsPurchaseOrder, ref dsPurchaseOrderItems, ref dsPurchaseOrderItemAttrValues, frm, ref dsPurchOrderItemRctAttrValues, ref dsPurchOrderAttributes) ?? flag;
	}

	public bool OpenPurchaseOrderDatasets(int[] purchaseOrderIDs, ref DataSet dsPurchaseOrder, ref DataSet dsPurchaseOrderItems, ref DataSet dsPurchaseOrderItemAttrValues, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsPurchOrderItemRctAttrValues, [Optional][DefaultParameterValue(null)] ref DataSet dsPurchOrderAttributes)
	{
		object oArgs = null;
		bool flag = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPurchaseOrderDatasets(purchaseOrderIDs, ref dsPurchaseOrder, ref dsPurchaseOrderItems, ref dsPurchaseOrderItemAttrValues, frm, ref dsPurchOrderItemRctAttrValues, ref dsPurchOrderAttributes) ?? flag;
	}

	public DataSet OpenPurchaseOrderAttributesValues(ILVisionForm frm, int PurchaseOrderID)
	{
		object oArgs = null;
		IPurchaseOrder purchaseOrder = (IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs);
		if (purchaseOrder != null)
		{
			return purchaseOrder.OpenPurchaseOrderAttributesValues(frm, PurchaseOrderID);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenPOItemDatasets(int POrderID, ref DataSet dsPOItem, ref DataSet dsReceiptPOItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IPurchaseOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PURCHASEORDER, ref oArgs))?.OpenPOItemDatasets(POrderID, ref dsPOItem, ref dsReceiptPOItem, frm) ?? flag;
	}
}
