using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsCustomReports
{
	public DataSet OpenCustomReportSQL(int FormReportId, ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.OpenCustomReportSQL(FormReportId, frm);
	}

	public DataSet OpenCustomReports(ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.OpenCustomReports(frm);
	}

	public DataSet[] OpenCustomReportDatasets(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.OpenCustomReportDatasets(id, frm);
	}

	public int UpdateCustomReports(ref DataSet dsFormReport, ref DataSet dsFormReportAttributes, ref DataSet dsFormReportLang, ref DataSet dsFormReportDepositor, ref DataSet dsFormReportLS, ref DataSet dsFormReportSQL, ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.UpdateCustomReports(ref dsFormReport, ref dsFormReportAttributes, ref dsFormReportLang, ref dsFormReportDepositor, ref dsFormReportLS, ref dsFormReportSQL, frm);
	}

	public int UpdateCustomReports(ref DataSet dsFormReport, ref DataSet dsFormReportAttributes, ref DataSet dsFormReportLang, ref DataSet dsFormReportDepositor, ref DataSet dsFormReportLS, ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.UpdateCustomReports(ref dsFormReport, ref dsFormReportAttributes, ref dsFormReportLang, ref dsFormReportDepositor, ref dsFormReportLS, frm);
	}

	public DataSet OpenWebForms(ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.OpenWebForms(frm);
	}

	public DataSet OpenWebReports(ILVisionForm frm)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.OpenWebReports(frm);
	}

	public int UpdateWebReports(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.UpdateWebReports(frm, ds);
	}

	public void OpenWebReportDatasets(ILVisionForm frm, int id, ref DataSet dsWebReport, ref DataSet dsWebReportLang)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		reports.OpenWebReportDatasets(frm, id, ref dsWebReport, ref dsWebReportLang);
	}

	public int UpdateWebReportDatasets(ILVisionForm frm, ref DataSet dsWebReport, ref DataSet dsWebReportLang)
	{
		object oArgs = null;
		IReports reports = (IReports)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOM_REPORTS, ref oArgs);
		return reports.UpdateWebReportDatasets(frm, ref dsWebReport, ref dsWebReportLang);
	}
}
