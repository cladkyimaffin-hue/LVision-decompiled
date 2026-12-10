using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsReceiptReceipt
{
	public DataSet SearchReceiptReceipt(string Code, int DepositorID, int LogisticSiteID, int TruckID, int SupplierID, ILVisionForm frm)
	{
		object oArgs = null;
		IReceiptReceipt receiptReceipt = (IReceiptReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTRECEIPT, ref oArgs);
		if (receiptReceipt != null)
		{
			return receiptReceipt.SearchReceiptReceipt(Code, DepositorID, LogisticSiteID, TruckID, SupplierID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int Append(int[] ReceiptIDs, int ToReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTRECEIPT, ref oArgs))?.Append(ReceiptIDs, ToReceiptID, frm) ?? num;
	}

	public int Create(int[] receiptIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptReceipt)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTRECEIPT, ref oArgs))?.Create(receiptIDs, frm) ?? num;
	}
}
