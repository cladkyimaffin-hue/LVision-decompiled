using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsReceiptPOLink
{
	public bool ReceiptIsValidForPOLinkage(int ReceiptID, int[] PurchaseOrderIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.ReceiptIsValidForPOLinkage(ReceiptID, PurchaseOrderIDs, frm) ?? flag;
	}

	public bool OpenReceiptPOLinks(int ReceiptID, int[] PurchaseOrderIDs, ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPOItem, ref DataSet dsPurchaseOrderItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.OpenReceiptPOLinks(ReceiptID, PurchaseOrderIDs, ref dsReceiptPurchaseOrder, ref dsReceiptPOItem, ref dsPurchaseOrderItem, frm) ?? flag;
	}

	public bool OpenReceiptPODetails(int ReceiptID, ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPOItemInfo, ref DataSet dsPurchaseOrderItem, ref DataSet dsReceiptItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.OpenReceiptPODetails(ReceiptID, ref dsReceiptPurchaseOrder, ref dsReceiptPOItemInfo, ref dsPurchaseOrderItem, ref dsReceiptItem, frm) ?? flag;
	}

	public int UpdatePurchaseOrderLinkDatasets(ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPOItem, ref DataSet dsPurchaseOrderItem, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.UpdatePurchaseOrderLinkDatasets(ref dsReceiptPurchaseOrder, ref dsReceiptPOItem, ref dsPurchaseOrderItem, frm) ?? num;
	}

	public bool OpenPurchaseOrderLinkInfo(int[] PurchaseOrderIDs, ref DataSet dsReceiptPurchaseOrder, ref DataSet dsReceiptPOItem, ref DataSet dsPurchaseOrderItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.OpenPurchaseOrderLinkInfo(PurchaseOrderIDs, ref dsReceiptPurchaseOrder, ref dsReceiptPOItem, ref dsPurchaseOrderItem, frm) ?? flag;
	}

	public bool OpenReceiptPOLinkDatasets(int ReceiptID, ref DataSet dsReceipt, ref DataSet dsReceiptItemsGroup, ref DataSet dsReceiptItems, ref DataSet dsPurchaseOrder, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptPOLink)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPOLINK, ref oArgs))?.OpenReceiptPOLinkDatasets(ReceiptID, ref dsReceipt, ref dsReceiptItemsGroup, ref dsReceiptItems, ref dsPurchaseOrder, frm) ?? flag;
	}
}
