using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLogisticUnit
{
	public DataSet OpenLogisticUnit(int id, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnit(id, frm);
	}

	public DataSet OpenLogisticUnit(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnit(frm);
	}

	public int UpdateLogisticUnit(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticUnit(ds, frm);
	}

	public DataSet OpenLogisticUnitBySite(int id, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitBySite(id, frm);
	}

	public DataSet OpenLogisticUnitTypeBySite(int LogistSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitTypeBySite(LogistSiteID, frm);
	}

	public DataSet OpenLogisticUnitWMS(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitWMS(frm);
	}

	public DataSet OpenLogisticUnitWMSByHumanResourcesLED(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitWMSByHumanResourcesLED(frm);
	}

	public DataSet OpenLogisticUnitWMSByStorageResourcesLED(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitWMSByStorageResourcesLED(frm);
	}

	public DataSet OpenLogisticUnitWMSByTechnicalResourcesLED(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitWMSByTechnicalResourcesLED(frm);
	}

	public bool OpenLogisticUnitDatasets(int LogisticUnitID, ref DataSet dsLogisticUnit, ref DataSet dsResourceDataByLU, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenLogisticUnitDatasets(LogisticUnitID, ref dsLogisticUnit, ref dsResourceDataByLU, frm);
	}

	public int UpdateLogisticUnitDatasets(ref DataSet dsLogisticUnit, ref DataSet dsResourceDataByLU, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.UpdateLogisticUnitDatasets(ref dsLogisticUnit, ref dsResourceDataByLU, frm);
	}
}
