using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsReceiptPlanExecute
{
	public DataSet OpenReceiptStep(ILVisionForm frm)
	{
		object oArgs = null;
		IReceiptStep receiptStep = (IReceiptStep)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT_STEP, ref oArgs);
		if (receiptStep != null)
		{
			return receiptStep.OpenReceiptStep(frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenReceiptStepDatasets(ref DataSet dsReceiptStep, ref DataSet dsReceiptStepLang, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IReceiptStep)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT_STEP, ref oArgs))?.OpenReceiptStepDatasets(ref dsReceiptStep, ref dsReceiptStepLang, frm) ?? flag;
	}

	public int UpdateReceiptStepDatasets(ref DataSet dsReceiptStep, ref DataSet dsReceiptStepLang, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptStep)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT_STEP, ref oArgs))?.UpdateReceiptStepDatasets(ref dsReceiptStep, ref dsReceiptStepLang, frm) ?? num;
	}

	public int UpdateReceiptStep(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptStep)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPT_STEP, ref oArgs))?.UpdateReceiptStep(ref ds, frm) ?? num;
	}

	public int UpdatePlanDataset(DataSet dsPlan, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.UpdatePlanDataset(dsPlan, frm) ?? num;
	}

	public int DeletePlan(int[] ReceiptIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.DeletePlan(ReceiptIDs, frm) ?? num;
	}

	public DataSet OpenPlan(int[] ReceiptIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IReceiptPlanExecute receiptPlanExecute = (IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs);
		if (receiptPlanExecute != null)
		{
			return receiptPlanExecute.OpenPlan(ReceiptIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CreatePlan(int ReceiptID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.CreatePlan(ReceiptID, null, frm) ?? num;
	}

	public int CreatePlan(int ReceiptID, ReceiptPlanInfo.PlanInProgress InProgress, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.CreatePlan(ReceiptID, InProgress, frm) ?? num;
	}

	public int UnLockPlanItem(int ReceiptID, ReceiptPlanInfo.PlanResult result, ref ReceiptPlanInfo.PlanInProgress InProgress, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.UnLockPlanItem(ReceiptID, result, ref InProgress, frm) ?? num;
	}

	public ReceiptPlanInfo.PlanResult LockPlanItem(int ReceiptID, int ProductID, ref ReceiptPlanInfo.PlanInProgress InProgress, ILVisionForm frm)
	{
		object oArgs = null;
		IReceiptPlanExecute receiptPlanExecute = (IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs);
		if (receiptPlanExecute != null)
		{
			return receiptPlanExecute.LockPlanItem(ReceiptID, ProductID, ref InProgress, frm);
		}
		ReceiptPlanInfo.PlanResult result = default;
		return result;
	}

	public int InsertContainerFromPlan(ReceiptPlanInfo.PlanResult result, ref ReceiptPlanInfo.PlanInProgress InProgress, ref DataSet dsStockParentContainer, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, int receiptID, int[] receiptItemID, int returnID, int[] returnItemID, double[] ItemQuantity, ILVisionForm frm, int Duration, string TransactionCode, int ShipContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IReceiptPlanExecute)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RECEIPTPLANEXECUTE, ref oArgs))?.InsertContainerFromPlan(result, ref InProgress, ref dsStockParentContainer, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, receiptID, receiptItemID, returnID, returnItemID, ItemQuantity, frm, Duration, TransactionCode, ShipContainerID) ?? num;
	}
}
