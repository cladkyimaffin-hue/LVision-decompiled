using System;
using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsOrderTruckRouter
{
	public bool CheckSplitDestination(ILVisionForm frm, string ShipCode, DateTime ShipDate, int CustomerID, string CustomerCode, string Address, string ZipCode, string Country, string Area)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.CheckSplitDestination(frm, ShipCode, ShipDate, CustomerID, CustomerCode, Address, ZipCode, Country, Area);
	}

	public DataSet SearchPreroutingOrders(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.SearchPreroutingOrders(dsCriteria, Identity, frm);
	}

	public DataSet OpenPreRoutingOrders(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, bool AllowDate, int[] OrderAttributesIDs, int[] LoadUnitIDs, int LogistSiteID, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenPreRoutingOrders(frm, ShipDateFrom, ShipDateTo, AllowDate, OrderAttributesIDs, LoadUnitIDs, LogistSiteID, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet OpenPreRoutingOrders(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, bool AllowDate)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenPreRoutingOrders(frm, ShipDateFrom, ShipDateTo, AllowDate);
	}

	public DataSet OpenPreRoutingOrdersRPT(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, bool AllowDate)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenPreRoutingOrdersRPT(frm, ShipDateFrom, ShipDateTo, AllowDate);
	}

	public DataSet OpenShipmentDates(ILVisionForm frm, int LogistSiteID = 0)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenShipmentDates(frm, LogistSiteID);
	}

	public int UpdatePreroutingOrders(ILVisionForm frm, DataSet ds)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdatePreroutingOrders(frm, ds);
	}

	public int UpdateMainRoutingOrders(ILVisionForm frm, DataSet dsOrderShipments, DataSet dsShipments)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdateMainRoutingOrders(frm, dsOrderShipments, dsShipments);
	}

	public DataSet AutoRouting(ILVisionForm frm, DataTable V_OrderMainRoutingMaster, DataTable V_OrderMainRoutingTrucks, DataTable V_Shipment, DataSet dsLSLoadUnits)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.AutoRouting(frm, V_OrderMainRoutingMaster, V_OrderMainRoutingTrucks, V_Shipment, dsLSLoadUnits);
	}

	public DataSet OpenMainRoutingMaster(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, string AdditionalWhere = "", int GeoSectorID = -1)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingMaster(frm, ShipDateFrom, ShipDateTo, AdditionalWhere, GeoSectorID);
	}

	public DataSet OpenMainRoutingMasterEx(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, string AdditionalWhere, int GeoSectorID, bool RecalUOM)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingMasterEx(frm, ShipDateFrom, ShipDateTo, AdditionalWhere, GeoSectorID, RecalUOM);
	}

	public DataSet OpenMainRoutingMasterMultiGS(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, int[] OrderAttributesIDs, int[] LoadUnitIDs, int LogistSiteID, string GeoSectorIDs = "", string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingMasterMultiGS(frm, ShipDateFrom, ShipDateTo, OrderAttributesIDs, LoadUnitIDs, LogistSiteID, GeoSectorIDs, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet OpenMainRoutingMasterMultiGSEx(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, int[] OrderAttributesIDs, int[] LoadUnitIDs, int LogistSiteID, string GeoSectorIDs, string ExtraFields, string ExtraFrom, string ExtraWhere, bool ReCalcUOM)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingMasterMultiGSEx(frm, ShipDateFrom, ShipDateTo, OrderAttributesIDs, LoadUnitIDs, LogistSiteID, GeoSectorIDs, ExtraFields, ExtraFrom, ExtraWhere, ReCalcUOM);
	}

	public DataSet OpenOrderMainRoutingDetail(ILVisionForm frm, int[] OrderShipmentIDs)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingDetail(frm, OrderShipmentIDs);
	}

	public DataSet OpenMainRoutingDetail(ILVisionForm frm, string ShipDateFrom, string ShipDateTo, string AdditionalWhere = "", int GeoSectorID = -1)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingDetail(frm, ShipDateFrom, ShipDateTo, AdditionalWhere, GeoSectorID);
	}

	public DataSet OpenMainRoutingTrucks(ILVisionForm frm, int LogistSiteID, string ShipDateFrom)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingTrucks(frm, LogistSiteID, ShipDateFrom);
	}

	public DataSet OpenMainRoutingTrucks(ILVisionForm frm, int TruckID)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderMainRoutingTrucks(frm, TruckID);
	}

	public DataSet OpenTruckSectors(ILVisionForm frm, string Fields = "*", string Where = "", string Sort = "")
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenTruckSectors(frm, Fields, Where, Sort);
	}

	public int UpdateOrderShipDate(ILVisionForm frm, string newShipDate = "")
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdateOrderShipDate(frm, newShipDate);
	}

	public DataSet OpenTruckTypes(ILVisionForm frm, string Fields = "*", string Where = "", string Sort = "")
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenTruckTypes(frm, Fields, Where, Sort);
	}

	public DataSet OpenGeoSectorLock(ILVisionForm frm, int GeoSectorID, string ShipmentDate)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenGeoSectorLock(frm, GeoSectorID, ShipmentDate);
	}

	public DataSet OpenRoutingTruckLock(ILVisionForm frm, string ShipmentDate)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenRoutingTruckLock(frm, ShipmentDate);
	}

	public int UpdateGeoSectorLock(ILVisionForm frm, DataSet dsGeoSectorLock)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdateGeoSectorLock(frm, dsGeoSectorLock);
	}

	public int UpdateRoutingTruckLock(ILVisionForm frm, DataSet dsTruckLock)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdateRoutingTruckLock(frm, dsTruckLock);
	}

	public DataSet OpenTruckInfoByDate(ILVisionForm frm, int TruckID, string ShipmentDate)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenTruckInfoByDate(frm, TruckID, ShipmentDate);
	}

	public DataSet OpenMainRoutingShipment(string ShipDateFrom, string ShipDateTo, ILVisionForm frm, int GeoSectorID = -1)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenMainRoutingShipment(ShipDateFrom, ShipDateTo, frm, GeoSectorID);
	}

	public DataSet OpenOrderShipmentLoadUnits(int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderShipmentLoadUnits(orderShipmentID, frm);
	}

	public DataSet OpenOrderShipmentLoadUnits(string orderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenOrderShipmentLoadUnits(orderShipmentIDs, frm);
	}

	public int UpdateOrderShipmentLoadUnits(ILVisionForm frm, DataSet ds)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.UpdateOrderShipmentLoadUnits(frm, ref ds);
	}

	public bool AllCoPackedOrdersInShipment(ILVisionForm frm, ref DataSet dsOrderShipments)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.AllCoPackedOrdersInShipment(frm, ref dsOrderShipments);
	}

	public DataSet OpenCoPackedOrderContainers(ILVisionForm frm, int[] orderShipmentIDs)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.OpenCoPackedOrderContainers(frm, orderShipmentIDs);
	}

	public bool CheckTruckProdAttrValue(ILVisionForm frm, int TruckID, int OrderShipmentID, [Optional][DefaultParameterValue("")] ref string strError)
	{
		object oArgs = null;
		IOrderTruckRouter orderTruckRouter = (IOrderTruckRouter)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDERTRUCKROUTER, ref oArgs);
		return orderTruckRouter.CheckTruckProdAttrValue(frm, TruckID, OrderShipmentID, ref strError);
	}
}
