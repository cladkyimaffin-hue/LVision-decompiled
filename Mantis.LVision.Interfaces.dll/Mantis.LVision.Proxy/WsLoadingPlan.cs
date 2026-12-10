using System.Collections;
using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLoadingPlan
{
	public DataSet SearchLoadingPlanForOrderShipmentLoad(ILVisionForm frm, string planCode = "")
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.SearchLoadingPlanForOrderShipmentLoad(frm, planCode);
	}

	public DataSet OpenLoadPlan(ILVisionForm frm, int ShipmentID)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.OpenLoadPlan(frm, ShipmentID);
	}

	public void OpenLoadPlanDatasets(ILVisionForm frm, int LoadPlanID, ref DataSet dsLoadPlan, ref DataSet dsLoadPlanItems)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		loadingPlan.OpenLoadPlanDatasets(frm, LoadPlanID, ref dsLoadPlan, ref dsLoadPlanItems);
	}

	public DataSet OpenSYS_PageSizeTable(ILVisionForm frm, string Fields = "*", string Where = "", string Sort = "")
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.OpenSYS_PageSizeTable(frm, Fields, Where, Sort);
	}

	public DataSet OpenRouteCharge(ILVisionForm frm, string Fields = "*", string Where = "", string Sort = "")
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.OpenRouteCharges(frm, Fields, Where, Sort);
	}

	public int UpdateRoutedCharges(ILVisionForm frm, DataSet dsRoutedCharges)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.UpdateRoutedCharges(frm, dsRoutedCharges);
	}

	public DataSet OpenLoadPlansByShipmentIDs(ILVisionForm frm, string ShipmentIDs)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.OpenLoadPlansByShipmentIDs(frm, ShipmentIDs);
	}

	public bool IsPlanPackLoaded(int loadingPlanID, ArrayList alPlanNotLoadedSSCCs, ILVisionForm frm)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		return loadingPlan.IsPlanPackLoaded(loadingPlanID, alPlanNotLoadedSSCCs, frm);
	}

	public void LoadingPlanSSCCLoaded(int loadingPlanID, ref int totalSSCCCount, ref int remainSSCCCount, ILVisionForm frm)
	{
		object oArgs = null;
		ILoadingPlan loadingPlan = (ILoadingPlan)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOADINGPLAN, ref oArgs);
		loadingPlan.LoadingPlanSSCCLoaded(loadingPlanID, ref totalSSCCCount, ref remainSSCCCount, frm);
	}
}
