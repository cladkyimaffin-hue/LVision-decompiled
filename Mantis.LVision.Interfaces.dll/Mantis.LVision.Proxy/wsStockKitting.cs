using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsStockKitting
{
	public void OpenKitInvAndComponents(int LogisticUnitID, int DepositorID, ref DataSet dsKitInv, ref DataSet dsKitComponents, ref int[] arrNegativeKitIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockKitting stockKitting = (IStockKitting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKKITTING, ref oArgs);
		stockKitting.OpenKitInvAndComponents(LogisticUnitID, DepositorID, ref dsKitInv, ref dsKitComponents, ref arrNegativeKitIDs, frm);
	}

	public int UpdateKitInv(DataSet dsKitInv, ILVisionForm frm)
	{
		object oArgs = null;
		IStockKitting stockKitting = (IStockKitting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKKITTING, ref oArgs);
		return stockKitting.UpdateKitInventory(dsKitInv, frm);
	}

	public int KittingReceiptComplete(int receiptID, DataSet dsReceiptItems, ILVisionForm Args)
	{
		object oArgs = null;
		IStockKitting stockKitting = (IStockKitting)modDebug.ExecuteDebug(Args, modDebug.enmExecDLL.STOCKKITTING, ref oArgs);
		return stockKitting.KittingReceiptComplete(receiptID, dsReceiptItems, Args);
	}

	public DataSet SearchKitInvLog(DataSet dsCretiria, ILVisionForm Args)
	{
		object oArgs = null;
		IStockKitting stockKitting = (IStockKitting)modDebug.ExecuteDebug(Args, modDebug.enmExecDLL.STOCKKITTING, ref oArgs);
		return stockKitting.SearchKitInvLog(dsCretiria, Args);
	}

	public int FindVariant(int ProductID, DataSet dsStockAttributes, ILVisionForm Args)
	{
		object oArgs = null;
		IStockKitting stockKitting = (IStockKitting)modDebug.ExecuteDebug(Args, modDebug.enmExecDLL.STOCKKITTING, ref oArgs);
		return stockKitting.FindVariant(ProductID, dsStockAttributes, Args);
	}
}
