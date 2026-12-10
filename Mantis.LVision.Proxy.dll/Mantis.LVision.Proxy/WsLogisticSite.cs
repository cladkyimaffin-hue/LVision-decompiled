using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLogisticSite
{
	public DataSet OpenLogisticSite(int id, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticSite(id, frm);
	}

	public DataSet OpenLogisticSite(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticSite(frm);
	}

	public int UpdateLogisticSite(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticSite(ds, frm);
	}

	public bool OpenLogisticSiteDatasets(int LogisticSiteID, ref DataSet dsLogisticSite, ref DataSet dsLSParameters, ref DataSet dsSequencesLS, ref DataSet dsLoadUnits, ILVisionForm frm)
	{
		DataSet dsPackSingleAttribute = null;
		return OpenLogisticSiteDatasets(LogisticSiteID, ref dsLogisticSite, ref dsLSParameters, ref dsSequencesLS, ref dsLoadUnits, ref dsPackSingleAttribute, frm);
	}

	public bool OpenLogisticSiteDatasets(int LogisticSiteID, ref DataSet dsLogisticSite, ref DataSet dsLSParameters, ref DataSet dsSequencesLS, ref DataSet dsLoadUnits, ref DataSet dsPackSingleAttribute, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticSiteDatasets(LogisticSiteID, ref dsLogisticSite, ref dsLSParameters, ref dsSequencesLS, ref dsLoadUnits, ref dsPackSingleAttribute, frm);
	}

	public bool OpenLogisticSiteDatasets(int LogisticSiteID, ref DataSet dsLogisticSite, ref DataSet dsLSParameters, ref DataSet dsSequencesLS, ref DataSet dsLoadUnits, ref DataSet dsPackSingleAttribute, ref DataSet dsAgency, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticSiteDatasets(LogisticSiteID, ref dsLogisticSite, ref dsLSParameters, ref dsSequencesLS, ref dsLoadUnits, ref dsPackSingleAttribute, ref dsAgency, frm);
	}

	public bool OpenLogisticSiteDatasets(int LogisticSiteID, ref DataSet dsLogisticSite, ref DataSet dsLSParameters, ref DataSet dsSequencesLS, ref DataSet dsLoadUnits, ref DataSet dsPackSingleAttribute, ref DataSet dsAgency, ref DataSet dsOrderWave, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticSiteDatasets(LogisticSiteID, ref dsLogisticSite, ref dsLSParameters, ref dsSequencesLS, ref dsLoadUnits, ref dsPackSingleAttribute, ref dsAgency, ref dsOrderWave, frm);
	}

	public int UpdateLogisticSiteDatasets(DataSet dsLogisticSite, DataSet dsLSParameters, DataSet dsSequencesLS, DataSet dsLoadUnits, ILVisionForm frm)
	{
		return UpdateLogisticSiteDatasets(dsLogisticSite, dsLSParameters, dsSequencesLS, dsLoadUnits, null, frm);
	}

	public int UpdateLogisticSiteDatasets(DataSet dsLogisticSite, DataSet dsLSParameters, DataSet dsSequencesLS, DataSet dsLoadUnits, DataSet dsPackSingleAttribute, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticSiteDatasets(dsLogisticSite, dsLSParameters, dsSequencesLS, dsLoadUnits, dsPackSingleAttribute, frm);
	}

	public int UpdateLogisticSiteDatasets(DataSet dsLogisticSite, DataSet dsLSParameters, DataSet dsSequencesLS, DataSet dsLoadUnits, DataSet dsPackSingleAttribute, DataSet dsAgency, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticSiteDatasets(dsLogisticSite, dsLSParameters, dsSequencesLS, dsLoadUnits, dsPackSingleAttribute, dsAgency, frm);
	}

	public int UpdateLogisticSiteDatasets(DataSet dsLogisticSite, DataSet dsLSParameters, DataSet dsSequencesLS, DataSet dsLoadUnits, DataSet dsPackSingleAttribute, DataSet dsAgency, DataSet dsOrderWave, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticSiteDatasets(dsLogisticSite, dsLSParameters, dsSequencesLS, dsLoadUnits, dsPackSingleAttribute, dsAgency, dsOrderWave, frm);
	}

	public DataSet OpenSequencesLSByLSID(int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenSequencesLSByLSID(LogisticSiteID, frm);
	}

	public DataSet OpenLSLoadUnits(int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLSLoadUnits(LogisticSiteID, frm);
	}
}
