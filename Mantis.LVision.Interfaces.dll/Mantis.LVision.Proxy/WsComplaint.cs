using System;
using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsComplaint
{
	public string GetComplaintCode(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		if (complaint != null)
		{
			return complaint.GetComplaintCode(frm);
		}
		string result = default;
		return result;
	}

	public bool OpenComplaintDatasets(ref int ComplaintID, ref DataSet dsComplaint, ref DataSet dsComplaintActivity, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintDatasets(ComplaintID, ref dsComplaint, ref dsComplaintActivity, frm);
	}

	public int UpdateComplaintDatasets(ref DataSet dsComplaint, ref DataSet dsComplaintActivity, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaintDatasets(ref dsComplaint, ref dsComplaintActivity, frm);
	}

	public DataSet OpenComplaint(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		if (complaint != null)
		{
			return complaint.OpenComplaint(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenComplaint(DataSet dsCriteria, int DepositorID, string Identity, ref string[] arrAttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaint(dsCriteria, DepositorID, Identity, ref arrAttrColumns, frm);
	}

	public DataSet OpenComplaint(DataSet dsCriteria, int DepositorID, DateTime fromDate, DateTime toDate, string Identity, ref string[] arrAttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaint(dsCriteria, DepositorID, fromDate, toDate, Identity, ref arrAttrColumns, frm);
	}

	public int UpdateComplaint(DataSet dsComplaint, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaint(dsComplaint, frm);
	}

	public DataSet OpenActivity(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenActivity(frm);
	}

	public int UpdateActivity(DataSet dsActivity, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateActivity(dsActivity, frm);
	}

	public DataSet OpenActivityResult(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenActivityResult(frm);
	}

	public int UpdateActivityResult(DataSet dsActivityResult, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateActivityResult(dsActivityResult, frm);
	}

	public DataSet OpenComplaintActivity(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintActivity(frm);
	}

	public DataSet OpenComplaintActivity(string ids, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintActivity(ids, frm);
	}

	public int UpdateComplaintActivity(DataSet dsComplaintActivity, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaintActivity(dsComplaintActivity, frm);
	}

	public DataSet OpenComplaintSource(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintSource(frm);
	}

	public DataSet OpenComplaintSourceByCode(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintSourceByCode(frm);
	}

	public int UpdateComplaintSource(DataSet dsComplaintSource, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaintSource(dsComplaintSource, frm);
	}

	public DataSet OpenComplaintCategory(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintCategory(frm);
	}

	public DataSet ShowLowestLlevelComplaintCategory(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.ShowLowestLlevelComplaintCategory(frm);
	}

	public DataSet OpenComplaintCategoryByCode(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintCategoryByCode(frm);
	}

	public int UpdateComplaintCategory(DataSet dsComplaintCategory, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaintCategory(dsComplaintCategory, frm);
	}

	public DataSet OpenComplaintReason(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintReason(frm);
	}

	public DataSet OpenComplaintReasonByCode(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintReasonByCode(frm);
	}

	public int UpdateComplaintReason(DataSet dsComplaintReason, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.UpdateComplaintReason(dsComplaintReason, frm);
	}

	public DataSet OpenValidation(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenValidation(frm);
	}

	public DataSet OpenComplaintStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintStatus(frm);
	}

	public DataSet OpenComplaintActivityStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.OpenComplaintActivityStatus(frm);
	}

	public DataSet AddComplaintCategoryLevelToDs(DataSet DS, int iLevel, ILVisionForm frm)
	{
		object oArgs = null;
		IComplaint complaint = (IComplaint)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPLAINT, ref oArgs);
		return complaint.AddComplaintCategoryLevelToDs(DS, iLevel, frm);
	}
}
