using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsOrder
{
	public DataSet OpenOrderTypePack(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTypePack(frm);
	}

	public DataSet OpenOrderTypePack(ILVisionForm frm, int ordertypeid)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTypePack(frm, ordertypeid);
	}

	public DataSet OrderTypePack(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OrderTypePack(frm);
	}

	public DataSet OrderTypePack(ILVisionForm frm, int ordertypeid)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OrderTypePack(frm, ordertypeid);
	}

	public int UpdateOrderTypePack(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderTypePack(ds, frm);
	}

	public DataSet OpenOrderShipItems(int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItems(orderShipmentID, frm);
	}

	public DataSet OpenPackingByShipContainerID(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenPackingByShipContainerID(ShipContainerID, frm);
	}

	public DataSet WorkOrder(int DepositorID, int LogisticSiteID, string code, int CustomerID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.WorkOrder(DepositorID, LogisticSiteID, code, CustomerID, frm);
	}

	public DataSet WorkOrder(int DepositorID, int LogisticSiteID, string code, ILVisionForm frm)
	{
		return WorkOrder(DepositorID, LogisticSiteID, code, 0, frm);
	}

	public bool IsOrderAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.IsOrderAttributeUsed(frm, attributeID, value);
	}

	public bool OpenOrderAttributesDatasets(int orderAttrID, ref DataSet dsOrderAttr, ref DataSet dsOrderAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributesDatasets(orderAttrID, ref dsOrderAttr, ref dsOrderAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public DataSet OpenOrderAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributes(frm);
	}

	public DataSet OpenOrderAttributesByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributesByID(ID, frm);
	}

	public DataSet OpenOrderAttributesByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributesByCode(Code, frm);
	}

	public DataSet OpenOrderAttributeList(int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributeList(AttributeID, frm);
	}

	public DataSet OpenOrderCustomer(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderCustomer(OrderID, frm);
	}

	public DataSet OpenOrderCustomerByCodeOrFullName(string CodeOrName, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderCustomerByCodeOrFullName(CodeOrName, frm);
	}

	public DataSet OpenOrderReceiverByCodeOrFullName(string CodeOrName, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderReceiverByCodeOrFullName(CodeOrName, frm);
	}

	public DataSet OpenOrderDelayReason(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDelayReason(frm);
	}

	public DataSet OpenOrderItemCancelReason(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemCancelReason(frm);
	}

	public DataSet OpenOrderNoDeliveryReason(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderNoDeliveryReason(frm);
	}

	public DataSet OpenNonDeliveryAction(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenNonDeliveryAction(frm);
	}

	public DataSet OpenOrderStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderStatus(frm);
	}

	public DataSet OpenOrderType(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderType(frm);
	}

	public DataSet OpenOrderType(ILVisionForm frm, int id)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderType(frm, id);
	}

	public DataSet OpenOrder(int[] ids, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrder(ids, frm);
	}

	public DataSet OpenOrder(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrder(frm);
	}

	public DataSet OpenOrderByID(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderByID(OrderID, frm);
	}

	public int GetOrderID(int DepositorID, string OrderCode, ref int statusID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderID(DepositorID, OrderCode, ref statusID, frm);
	}

	public DataSet OpenOrderByCode(int DepositorID, string OrderCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderByCode(DepositorID, OrderCode, frm);
	}

	public DataSet OpenOrderByDepositorAndCode(int DepositorID, string OrderCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderByDepositorAndCode(DepositorID, OrderCode, frm);
	}

	public bool OpenOrderShipmentDatasets(int orderID, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentDatasets(orderID, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, frm);
	}

	public bool OpenOrderDatasetTables(int OrderID, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNotes, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsOrderItemOrdAttrValue, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDatasetTables(OrderID, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemNotes, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, ref dsOrderItemOrdAttrValue, frm);
	}

	public bool OpenOrderDatasets(int OrderID, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNotes, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDatasets(OrderID, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemNotes, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, frm);
	}

	public bool OpenOrderDatasets(int OrderID, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNotes, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsOrderItemOrdAttrValue, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDatasets(OrderID, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemNotes, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, ref dsOrderItemOrdAttrValue, frm);
	}

	public bool OpenOrderTemplateDatasets(int OrderID, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemOrdAttrValue, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTemplateDatasets(OrderID, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemOrdAttrValue, frm);
	}

	public bool OpenOrderTemplateDatasets(string OrderCode, int OrderDepositorID, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemOrdAttrValue, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTemplateDatasets(OrderCode, OrderDepositorID, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemOrdAttrValue, frm);
	}

	public DataSet OpenOrderPriority(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderPriority(frm);
	}

	public DataSet OpenShipmentStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentStatus(frm);
	}

	public DataSet OpenRouteByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		IOrderRouting orderRouting = (IOrderRouting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER_ROUTING, ref oArgs);
		return orderRouting.OpenRouteByCode(Code, frm);
	}

	public DataSet OpenDispatchMethod(ILVisionForm frm)
	{
		object oArgs = null;
		IOrderRouting orderRouting = (IOrderRouting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER_ROUTING, ref oArgs);
		return orderRouting.OpenDispatchMethod(frm);
	}

	public DataSet OpenDispatchMethodByCode(string DispatchCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrderRouting orderRouting = (IOrderRouting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER_ROUTING, ref oArgs);
		return orderRouting.OpenDispatchMethodByCode(DispatchCode, frm);
	}

	public DataSet OpenServiceLevel(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenServiceLevel(frm);
	}

	public DataSet OpenNoStockAction(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenNoStockAction(frm);
	}

	public int OpenShipmentDateTruckCounter(string ShipDate, int truckID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentDateTruckCounter(ShipDate, truckID, frm);
	}

	public DataSet OpenShipment(int ShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipment(ShipmentID, frm);
	}

	public DataSet OpenOrderShipment(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipment(OrderID, frm);
	}

	public DataSet OpenOrderShipmentByShipmentID(int ShipmentID, bool UnAssignedOnly, string StatusCodesIN, bool ExcludeStatus, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentByShipmentID(ShipmentID, UnAssignedOnly, StatusCodesIN, ExcludeStatus, frm);
	}

	public DataSet OpenOrderShipmentViewByCode(string OrderShipmentCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentViewByCode(OrderShipmentCode, frm);
	}

	public DataSet OpenOrderShipmentByCode(string OrderShipmentCode, ILVisionForm frm, string SelectFields = "ost_ID,ost_Code")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentByCode(OrderShipmentCode, frm, SelectFields);
	}

	public DataSet OpenShipmentByOrderID(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByOrderID(OrderID, frm);
	}

	public DataSet OpenShipmentByOrderAndStatus(int OrderID, string OrderShipmentStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByOrderAndStatus(OrderID, OrderShipmentStatusCode, frm);
	}

	public DataSet OpenShipmentByOrderAndStatus(int OrderID, string[] OrderShipmentStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByOrderAndStatus(OrderID, OrderShipmentStatusCode, frm);
	}

	public DataSet OpenShippedOrder(string OrderCode, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShippedOrder(OrderCode, DepositorID, frm);
	}

	public DataSet OpenShipmentByCodeAndStatus(string code, string[] statuscodes, string extraWhere, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByCodeAndStatus(code, statuscodes, extraWhere, frm);
	}

	public DataSet OpenShipmentByCode(string ShipmentCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByCode(ShipmentCode, frm);
	}

	public DataSet OpenShipmentByDate(string shipDate, string ShipmentCode, bool bAllShipments, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByDate(shipDate, ShipmentCode, bAllShipments, frm);
	}

	public DataSet OpenOrderShipItemByOrderShipmentID(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemByOrderShipmentID(OrderShipmentIDs, frm);
	}

	public DataSet OpenOrderShipmentByID(List<int> OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentByID(OrderShipmentIDs, frm);
	}

	public int UpdateOrderShipmentPriority(int[] OrderShipmentIDs, int priority, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderShipmentPriority(OrderShipmentIDs, priority, frm);
	}

	public DataSet OpenOrderShipItemInfoByOrderShipmentID(string OrderShipmentIDs, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoByOrderShipmentID(OrderShipmentIDs, frm, ExtraFrom, ExtraFields, ExtraWhere);
	}

	public DataSet OpenOrderShipItemInfoByOrderShipmentID(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoByOrderShipmentID(OrderShipmentIDs, frm);
	}

	public DataSet OpenOrderShippedItems(ILVisionForm frm, int orderShipmentID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShippedItems(frm, orderShipmentID);
	}

	public DataSet OpenOrderShipItemInfoByOrderShipment(int OrderID, int OrderShipmentID, int OrderShipmentStatus, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoByOrderShipment(OrderID, OrderShipmentID, OrderShipmentStatus, frm);
	}

	public DataSet OpenOrderShipItemAttrValue(string ShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemAttrValue(ShipItemIDs, frm);
	}

	public DataSet OpenOrderItemNotesByOrderShipmentID(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemNotesByOrderShipmentID(OrderShipmentIDs, frm);
	}

	public DataSet OpenOrderShipItemAttrValueByOrderShipmentID(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemAttrValueByOrderShipmentID(OrderShipmentIDs, frm);
	}

	public DataSet OpenShipItemAnalysis(int ShipItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipItemAnalisys(ShipItemID, frm);
	}

	public DataSet OpenShipGroupItemAnalysis(int ShipGroupItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipGroupItemAnalisys(ShipGroupItemID, frm);
	}

	public DataSet OpenShipmentByShipDate(string ShipDateFrom, string ShipDateTo, ILVisionForm frm, string AdditionalWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentByShipDate(ShipDateFrom, ShipDateTo, frm, AdditionalWhere);
	}

	public DataSet SearchItemOrders(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchItemOrders(dsCriteria, Identity, frm);
	}

	public DataSet SearchOrderPaging(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderPaging(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrder(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements = 0, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrder(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchOrderByTask(string TaskIDs, ILVisionForm frm, bool SearchTaskList = false)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderByTask(TaskIDs, frm, SearchTaskList);
	}

	public DataSet SearchOrderShipmentByTask(string TaskIDs, ILVisionForm frm, bool SearchTaskList = false)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentByTask(TaskIDs, frm, SearchTaskList);
	}

	public DataSet SearchTaskByOrder(string OrderIDs, ILVisionForm frm, bool SearchTaskList = false)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchTaskByOrder(OrderIDs, frm, SearchTaskList);
	}

	public DataSet SelectOrderShipment(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SelectOrderShipment(dsCriteria, Identity, frm);
	}

	public DataSet SelectOrderShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SelectOrderShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SelectOrderShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SelectOrderShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrderShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchOrderShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrderShipment(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipment(OrderShipmentIDs, frm);
	}

	public DataSet SearchOrderShipmentForCancel(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentForCancel(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrderShipmentForCancel(DataSet dsCriteria, string Identity, ILVisionForm frm, int iRelatedStatements = 0, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentForCancel(dsCriteria, Identity, frm, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchOrderShipmentForLoad(DataSet dsCriteria, string Identity, ILVisionForm frm, string shipmentIDs, int iRelatedStatements, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentForLoad(dsCriteria, Identity, frm, shipmentIDs, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrderShipmentForLoad(DataSet dsCriteria, string Identity, ILVisionForm frm, string shipmentIDs = "", int iRelatedStatements = 0, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentForLoad(dsCriteria, Identity, frm, shipmentIDs, iRelatedStatements, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchPackingNew(DataSet dsCriteria, string Identity, ILVisionForm frm, bool bMultiPacking = false, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchPackingNew(dsCriteria, Identity, frm, bMultiPacking, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchPacking(DataSet dsCriteria, string Identity, ILVisionForm frm, bool bMultiPacking, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchPacking(dsCriteria, Identity, frm, bMultiPacking, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchPacking(DataSet dsCriteria, string Identity, ILVisionForm frm, bool bMultiPacking = false, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchPacking(dsCriteria, Identity, frm, bMultiPacking, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchOrderShipmentShipStock(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentShipStock(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchOrderShipmentShipStock(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchOrderShipmentShipStock(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchShipmentsByStatus(string[] statusCodes, string extraWhere, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchShipmentsByStatus(statusCodes, extraWhere, frm);
	}

	public DataSet SearchShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchShipment(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchShipment(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
	}

	public DataSet SearchShipment(string ShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchShipment(ShipmentIDs, frm);
	}

	public int UpdateOrderAttributesDatasets(ref DataSet dsOrderAttr, ref DataSet dsOrderAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderAttributesDatasets(ref dsOrderAttr, ref dsOrderAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public int UpdateOrderAttributes(ref DataSet Ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderAttributes(ref Ds, frm);
	}

	public int UpdateOrderAttributeList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderAttributeList(ref ds, frm);
	}

	public int UpdateOrderDelayReason(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderDelayReason(ref ds, frm);
	}

	public int UpdateOrderNoDeliveryReason(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderNoDeliveryReason(ref ds, frm);
	}

	public int UpdateOrderType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderType(ref ds, frm);
	}

	public int UpdateOrder(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrder(ref ds, frm);
	}

	public int UpdateAllOrderDatasets(ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNote, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ILVisionForm frm, ref DataSet dsOrderItemsOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateAllOrderDatasets(ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItem, ref dsOrderItemAttrValue, ref dsOrderItemNote, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, frm, ref dsOrderItemsOrdAttrValue);
	}

	public int UpdateAllOrderDatasetsClient(ILVisionForm frm, ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItems, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNote, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsTask, string deleteOrderCode, int depositorID, bool autoGenerateShipmentCodes, ref DataSet dsOrderItemOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateAllOrderDatasetsClient(frm, ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItems, ref dsOrderItemAttrValue, ref dsOrderItemNote, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, ref dsTask, deleteOrderCode, depositorID, autoGenerateShipmentCodes, ref dsOrderItemOrdAttrValue);
	}

	public int UpdateAllOrderDatasets(ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItems, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNote, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, string deleteOrderCode, int depositorID, ILVisionForm frm, ref DataSet dsOrderItemsOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateAllOrderDatasets(ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItems, ref dsOrderItemAttrValue, ref dsOrderItemNote, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, deleteOrderCode, depositorID, frm, ref dsOrderItemsOrdAttrValue);
	}

	public int UpdateAllOrderDatasets(ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItems, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNote, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsTask, ILVisionForm frm, ref DataSet dsOrderItemsOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateAllOrderDatasets(ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItems, ref dsOrderItemAttrValue, ref dsOrderItemNote, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, ref dsTask, frm, ref dsOrderItemsOrdAttrValue);
	}

	public int UpdateAllOrderDatasets(ref DataSet dsOrder, ref DataSet dsOrderAttributesValues, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ref DataSet dsOrderReceiver, ref DataSet dsOrderContactDetails, ref DataSet dsOrderItems, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemNote, ref DataSet dsOrderCharge, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, string deleteOrderCode, int depositorID, bool autoGenerateShipmentCodes, ILVisionForm frm, ref DataSet dsOrderItemsOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateAllOrderDatasets(ref dsOrder, ref dsOrderAttributesValues, ref dsOrderCustomer, ref dsOrderDelivery, ref dsOrderReceiver, ref dsOrderContactDetails, ref dsOrderItems, ref dsOrderItemAttrValue, ref dsOrderItemNote, ref dsOrderCharge, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, deleteOrderCode, depositorID, frm, autoGenerateShipmentCodes, ref dsOrderItemsOrdAttrValue);
	}

	public int UpdateOrderShipmentDatasets(ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderShipmentDatasets(ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, frm);
	}

	public int UpdateOrderShipmentDatasets(ref DataSet dsShipment, ref DataSet dsOrderShipment, ref DataSet dsOrderShipItems, ref DataSet dsOrderShipItemAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderShipmentDatasets(ref dsShipment, ref dsOrderShipment, ref dsOrderShipItems, ref dsOrderShipItemAnalysis, frm);
	}

	public int UpdateOrderPriority(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderPriority(ref ds, frm);
	}

	public int UpdateServiceLevel(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateServiceLevel(ref ds, frm);
	}

	public int UpdateNoStockAction(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateNoStockAction(ref ds, frm);
	}

	public int UpdateOrderShipment(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderShipment(ref ds, frm);
	}

	public int UpdateShipment(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateShipment(ref ds, frm);
	}

	public int UpdateShipmentDatasets(ref DataSet dsShipment, ref DataSet dsOrderShipment, ref DataSet dsAttributes, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateShipmentDatasets(ref dsShipment, ref dsOrderShipment, ref dsAttributes, frm);
	}

	public bool OpenOrderTypeDatasets(int OrderTypeID, ref DataSet dsOrderType, ref DataSet dsOrdertypeScRuleManage, ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ref DataSet dsOrderTypePack, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTypeDatasets(OrderTypeID, ref dsOrderType, ref dsOrdertypeScRuleManage, ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, ref dsOrderTypePack, frm);
	}

	public bool OpenOrderTypeDatasets(int OrderTypeID, ref DataSet dsOrderType, ref DataSet dsOrdertypeScRuleManage, ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderTypeDatasets(OrderTypeID, ref dsOrderType, ref dsOrdertypeScRuleManage, ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, frm);
	}

	public int UpdateOrderTypeDatasets(ref DataSet dsOrderType, ref DataSet dsOrdertypeScRuleManage, ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderTypeDatasets(ref dsOrderType, ref dsOrdertypeScRuleManage, ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, frm);
	}

	public int UpdateOrderTypeDatasets(ref DataSet dsOrderType, ref DataSet dsOrdertypeScRuleManage, ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ref DataSet dsOrderTypePack, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderTypeDatasets(ref dsOrderType, ref dsOrdertypeScRuleManage, ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, ref dsOrderTypePack, frm);
	}

	public bool SetShipmentForOrderShipment(int OrderShipmentID, int ShipmentID, ILVisionForm frm, [Optional][DefaultParameterValue("")] ref string ErrorMessage)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SetShipmentForOrderShipment(OrderShipmentID, ShipmentID, frm, ref ErrorMessage);
	}

	public DataSet OpenOrderPrintLabel(int orderID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderPrintLabel(orderID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
	}

	public DataSet OpenOrderDetailPrintLabel(int orderShipmentID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDetailPrintLabel(orderShipmentID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
	}

	public DataSet OpenShipContainerPrintLabel(int ShipContainerID, string extraFields, string extraFrom, string extraWhere, string ExtraOrderBy, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipContainerPrintLabel(ShipContainerID, extraFields, extraFrom, extraWhere, ExtraOrderBy, frm);
	}

	public DataSet OpenShipContainerPrintLabel(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipContainerPrintLabel(ShipContainerID, frm);
	}

	public DataSet FindOrderId(int OrderShipmentID, int OrderShipmentGroupID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.FindOrderId(OrderShipmentID, OrderShipmentGroupID, frm);
	}

	public DataSet OpenOrderAttributesValues(int orderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderAttributesValues(orderID, frm);
	}

	public DataSet OpenOrderItemAttrValue(int orderItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemAttrValue(orderItemID, frm);
	}

	public DataSet OpenOrderItemNotes(int orderItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemNotes(orderItemID, frm);
	}

	public DataSet GetOrderShipmentForSorting(string OrderCode, string CustomerCode, int LocationID, string TaskListCreateDate, string TaskListCode, int TruckID, int DepositorID, bool bSearchUngrouped, string ExtraFrom, string ExtraWhere, string ExtraOrderBy, ILVisionForm frm, string ExtraFields)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentForSorting(OrderCode, CustomerCode, LocationID, TaskListCreateDate, TaskListCode, TruckID, DepositorID, bSearchUngrouped, ExtraFrom, ExtraWhere, ExtraOrderBy, frm, ExtraFields);
	}

	public DataSet GetOrderShipmentForSorting(string OrderCode, string CustomerCode, int LocationID, string TaskListCreateDate, string TaskListCode, int TruckID, int DepositorID, bool bSearchUngrouped, string ExtraFrom, string ExtraWhere, string ExtraOrderBy, ILVisionForm frm, string ExtraFields, int ContainerID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentForSorting(OrderCode, CustomerCode, LocationID, TaskListCreateDate, TaskListCode, TruckID, DepositorID, bSearchUngrouped, ExtraFrom, ExtraWhere, ExtraOrderBy, frm, ExtraFields, ContainerID);
	}

	public DataSet GetOrderShipmentForSorting(string OrderCode, string CustomerCode, int LocationID, string TaskListCreateDate, string TaskListCode, int TruckID, int DepositorID, bool bSearchUngrouped, string ExtraFrom, string ExtraWhere, string ExtraOrderBy, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentForSorting(OrderCode, CustomerCode, LocationID, TaskListCreateDate, TaskListCode, TruckID, DepositorID, bSearchUngrouped, ExtraFrom, ExtraWhere, ExtraOrderBy, frm);
	}

	public DataSet GetOrderShipmentGroupForChecking(string TaskListCode, string OrderShipmentGroup, string OrderCode, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentGroupForChecking(TaskListCode, OrderShipmentGroup, OrderCode, DepositorID, frm);
	}

	public DataSet GetOrdersForSortingFromTaskList(int TaskListID, string TaskListCode, int TaskListType, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrdersForSortingFromTaskList(TaskListID, TaskListCode, TaskListType, frm);
	}

	public DataSet GetTaskListForSorting(string TaskListCreateDate, string TaskListCode, int DepositorID, ILVisionForm frm, string SSCC, bool OrderTypeCheckingOnly)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetTaskListForSorting(TaskListCreateDate, TaskListCode, DepositorID, frm, SSCC, OrderTypeCheckingOnly);
	}

	public DataSet GetOrderShipmentForChecking(string TaskListCreateDate, string TaskListCode, string OrderCode, int DepositorID, ILVisionForm frm, bool OrderTypeCheckingOnly)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentForChecking(TaskListCreateDate, TaskListCode, OrderCode, DepositorID, frm, OrderTypeCheckingOnly);
	}

	public DataSet GetOrderShipmentForChecking(string TaskListCreateDate, string TaskListCode, string OrderCode, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentForChecking(TaskListCreateDate, TaskListCode, OrderCode, DepositorID, frm);
	}

	public bool GetNextOrderShipItemForSorting(int[] OrderShipmentIDs, int[] ExcludeOrderShipItemIDs, ref DataSet dsOrderShipItem, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsOrderShipItemAttValues, ILVisionForm frm, int ProductID, DataSet dsBarcodeAttrValues, int ItemUnitID, int LocationID, int depositorID, string strOrderBy, int ContainerID, string strExtraFrom, string strExtraWhere)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetNextOrderShipItemForSorting(OrderShipmentIDs, ExcludeOrderShipItemIDs, ref dsOrderShipItem, ref dsOrderShipItemAnalysis, ref dsOrderShipItemAttValues, frm, ProductID, dsBarcodeAttrValues, ItemUnitID, LocationID, depositorID, strOrderBy, ContainerID, strExtraFrom, strExtraWhere);
	}

	public bool GetNextOrderShipItemForSorting(int[] OrderShipmentIDs, int[] ExcludeOrderShipItemIDs, ref DataSet dsOrderShipItem, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsOrderShipItemAttrValues, ILVisionForm frm, int ProductID, DataSet dsBarcodeAttrValues, int ItemUnitID, int LocationID, int depositorID, string strOrderby)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetNextOrderShipItemForSorting(OrderShipmentIDs, ExcludeOrderShipItemIDs, ref dsOrderShipItem, ref dsOrderShipItemAnalysis, ref dsOrderShipItemAttrValues, frm, ProductID, dsBarcodeAttrValues, ItemUnitID, LocationID, depositorID, strOrderby);
	}

	public int MoveOrderToHistory(ILVisionForm frm, DateTime fromDate, DateTime toDate, bool deleteOrder, string fileName, string outputpath)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.MoveOrderToHistory(frm, fromDate, toDate, deleteOrder, fileName, outputpath);
	}

	public DataSet OpenOrderShipItemInfoByPlanItemCode(string LoadPlanItemCode, ILVisionForm frm, int PlanID = -1)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoByPlanItemCode(LoadPlanItemCode, frm, PlanID);
	}

	public DataSet OpenOrderShipItemStockByTaskListIDs(string TaskListIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemStockByTaskListIDs(TaskListIDs, frm);
	}

	public DataSet OrderShipItemPickedQtySum(ILVisionForm frm, int ProductID, int Daysbefore)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OrderShipItemPickedQtySum(frm, ProductID, Daysbefore);
	}

	public DataSet OrderShipItemPickedQtySum(ILVisionForm frm, int ProductID, int Daysbefore, DateTime fromDate)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OrderShipItemPickedQtySum(frm, ProductID, Daysbefore, fromDate);
	}

	public DataSet OpenHardAllocAlgorithm(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenHardAllocAlgorithm(frm);
	}

	public DataSet OpenHardAllocAlgorithm(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenHardAllocAlgorithm(id, frm);
	}

	public int UpdateHardAllocAlgorithm(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateHardAllocAlgorithm(ds, frm);
	}

	public int GetOrderIDByOrderCode(string OrderCode, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderIDByOrderCode(OrderCode, frm);
	}

	public bool OpenOrderShipItemWeb(string OrderCode, int OrderID, ref DataSet dsOrderShipItem, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemWeb(OrderCode, OrderID, ref dsOrderShipItem, frm);
	}

	public string GetOrderStatusByCode(string code, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderStatusByCode(code, frm);
	}

	public string CheckOrderStatusByCodeAndDepID(string code, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.CheckOrderStatusByCodeAndDepID(code, DepositorID, frm);
	}

	public string CheckOrderStatusByCodeAndDepIDandLosID(string code, int DepositorID, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.CheckOrderStatusByCodeAndDepIDandLosID(code, DepositorID, LogisticSiteID, frm);
	}

	public string GetOrderStatusByCodeAndDepID(string code, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderStatusByCodeAndDepID(code, DepositorID, frm);
	}

	public DataSet OpenOrderShipItemsForLoadPlan(int PlanID, ILVisionForm frm, string PlanCode = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemsForLoadPlan(PlanID, frm, PlanCode);
	}

	public DataSet OpenLoadPlanbyCode(string LoadPlanCode, ref int TotalItems, ref int ItemsPicked, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenLoadPlanbyCode(LoadPlanCode, ref TotalItems, ref ItemsPicked, frm);
	}

	public DataSet OpenLoadPlanbyCodeForCheck(string LoadPlanCode, ref bool HasUncheckedItems, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenLoadPlanbyCodeForCheck(LoadPlanCode, ref HasUncheckedItems, frm);
	}

	public DataSet OpenOrderShipmentForPack(ILVisionForm frm, PackingSearch search)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentForPack(frm, search);
	}

	public DataSet OpenOrderShipmentForPack(int DepositorID, ILVisionForm frm, string OrderShipmentCode = null, string OrderIDs = null, string SSCC = null)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentForPack(DepositorID, frm, OrderShipmentCode, OrderIDs, SSCC);
	}

	public DataSet OpenOrderShipmentForPack(int DepositorID, ILVisionForm frm, string OrderShipmentCode, string OrderIDs, string SSCC, int PackingLocationID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentForPack(DepositorID, frm, OrderShipmentCode, OrderIDs, SSCC, PackingLocationID);
	}

	public DataSet OpenOrderNoPackedSSCCs(ILVisionForm frm, int OrderShipmentID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderNoPackedSSCCs(frm, OrderShipmentID);
	}

	public DataSet OpenOrdersShipItemInfoAnalysis(int OrderShipItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoAnalysis(OrderShipItemID, frm);
	}

	public DataSet OpenOrdersShipItemInfoAnalysis(int OrderShipItemID, int PackingLocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoAnalysis(OrderShipItemID, PackingLocationID, frm);
	}

	public DataSet OpenOrdersShipItemInfoAnalysis(int OrderShipItemID, int PackingLocationID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderby)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoAnalysis(OrderShipItemID, PackingLocationID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderby);
	}

	public DataSet OpenOrdersShipItemInfoAnalysis(int OrderShipItemID, int PackingLocationID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderby, string SSCC)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemInfoAnalysis(OrderShipItemID, PackingLocationID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderby, SSCC);
	}

	public DataSet OpenOrderShipmentContainer(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentContainer(OrderShipmentID, frm);
	}

	public DataSet OpenRoundings(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenRoundings(frm);
	}

	public DataSet OpenTruckOrderShipmentsForLoad(int TruckID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenTruckOrderShipmentsForLoad(TruckID, frm);
	}

	public DataSet OpenOrderShipmentPacksForLoad(string PackSSCC, ref DataSet ShipmentOtherDocuments, int[] ExcludeOrderShipmentIDs, ref bool bPackFound, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentPacksForLoad(PackSSCC, ref ShipmentOtherDocuments, ExcludeOrderShipmentIDs, ref bPackFound, frm);
	}

	public DataSet OpenOrderShipmentCustomerByIDs(int[] OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentCustomerByIDs(OrderShipmentIDs, frm);
	}

	public DataSet OpenOrderItemGift(ILVisionForm frm, string orderIDs)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemGift(frm, orderIDs);
	}

	public int UpdateOrderItemGift(ILVisionForm frm, ref DataSet dsOrderItems, [Optional][DefaultParameterValue(null)] ref DataSet dsOrderItemsAttrValues)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderItemGift(frm, ref dsOrderItems, ref dsOrderItemsAttrValues);
	}

	public DataSet OpenOrderShipItemStockShipStockByOrderID(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemStockShipStockByOrderID(OrderID, frm);
	}

	public int UpdateOrderDelivery(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOrderDelivery(frm, ds);
	}

	public DataSet OpenOrderDeliveryByOrderID(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderDeliveryByOrderID(OrderID, frm);
	}

	public DataSet OpenOrderReceiverByOrderID(int OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderReceiverByOrderID(OrderID, frm);
	}

	public DataSet OpenOrderShipItemStockByShipmentIDs(int[] ShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipItemStockByShipmentIDs(ShipmentIDs, frm);
	}

	public DataSet OpenOrderByOrderShipItemIDs(int[] OrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderByOrderShipItemIDs(OrderShipItemIDs, frm);
	}

	public DataSet SearchTaskByOrderShipItem(string OrderShipItemIDs, ILVisionForm frm, bool SearchTaskList = false)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.SearchTaskByOrderShipItem(OrderShipItemIDs, frm, SearchTaskList);
	}

	public DataSet OpenOrdersForProduction(string OrderCodes, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrdersForProduction(OrderCodes, frm);
	}

	public DataSet OpenShipmentDocuments(string OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentDocuments(OrderShipmentIDs, frm);
	}

	public bool OpenPickedOrderDatasets(int OrderID, ref DataSet dsOrder, ref DataSet dsOrderItem, ref DataSet dsOrderItemAttrValues, ref DataSet dsOrderShipItem, ref DataSet dsOrderShipItemAnalysis, ref DataSet dsOrderCustomer, ref DataSet dsOrderDelivery, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenPickedOrderDatasets(OrderID, ref dsOrder, ref dsOrderItem, ref dsOrderItemAttrValues, ref dsOrderShipItem, ref dsOrderShipItemAnalysis, ref dsOrderCustomer, ref dsOrderDelivery, frm);
	}

	public DataSet OpenOrderItemByOrderID(object OrderID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemByOrderID(RuntimeHelpers.GetObjectValue(OrderID), frm);
	}

	public DataSet OpenReplenishmentAlgorithm(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenReplenishmentAlgorithm(frm);
	}

	public DataSet OpenReplenishmentAlgorithm(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenReplenishmentAlgorithm(id, frm);
	}

	public int UpdateReplenishmentAlgorithm(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateReplenishmentAlgorithm(ds, frm);
	}

	public DataSet OpenOrderItemAttrValues(int OrderItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemAttrValues(OrderItemID, frm);
	}

	public DataSet OpenOrderItemAttrValuesByProductID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderItemAttrValuesByProductID(ProductID, frm);
	}

	public DataSet OpenOrderShipmentsByOrderCodeAndOrderType(ILVisionForm frm, string orderCode, ref int orderTypeID, ref int orderDepositorID, ref int orderLogisticSiteID, ref DataSet dsOrderShipItems, string ExtraWhere, string ExtraFrom, string ExtraOrderBy, string orderStatusCodes = "'0','10','20','30','35'", DataSet dsOrderItemAttrValues = null)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentsByOrderCodeAndOrderType(frm, orderCode, ref orderTypeID, ref orderDepositorID, ref orderLogisticSiteID, ref dsOrderShipItems, ExtraWhere, ExtraFrom, ExtraOrderBy, orderStatusCodes, dsOrderItemAttrValues);
	}

	public DataSet OpenOrderShipmentsByOrderCodeAndOrderType(ILVisionForm frm, string orderCode, ref int orderTypeID, ref int orderDepositorID, ref int orderLogisticSiteID, ref DataSet dsOrderShipItems, string orderStatusCodes = "'0','10','20','30','35'", DataSet dsOrderItemAttrValues = null)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentsByOrderCodeAndOrderType(frm, orderCode, ref orderTypeID, ref orderDepositorID, ref orderLogisticSiteID, ref dsOrderShipItems, orderStatusCodes, dsOrderItemAttrValues);
	}

	public DataSet GetSSCCOrderShipItemAllocations(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetSSCCOrderShipItemAllocations(sscc, frm);
	}

	public string GetOrderShipmentStatus(int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderShipmentStatus(orderShipmentID, frm);
	}

	public DataSet OpenOrderShipmentRowsByOrderShipItemIDs(int[] osiIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenOrderShipmentRowsByOrderShipItemIDs(osiIDs, frm);
	}

	public DataSet OpenSpecialStockControl(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenSpecialStockControl(frm);
	}

	public bool IsOrderShipItemInAGroupWithStock(int OrderShipItemID, int GroupItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.IsOrderShipItemInAGroupWithStock(OrderShipItemID, GroupItemID, frm);
	}

	public bool HasOrderShipItemProdItems(string strOrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.HasOrderShipItemProdItems(strOrderShipItemIDs, frm);
	}

	public bool HasOrderShipItemProdItems(int OrderShipItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.HasOrderShipItemProdItems(OrderShipItemID, frm);
	}

	public List<int> HasOrderIDOrderShipItemProdItems(int[] OrderIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.HasOrderIDOrderShipItemProdItems(OrderIDs, frm);
	}

	public bool UpdateOUQuantityAnalysis(int orderShipItemID, double qtyOU, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateOUQuantityAnalysis(orderShipItemID, qtyOU, frm);
	}

	public bool EnableShipmentPNLBilling(ILVisionForm frm, int LogistSiteID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.EnableShipmentPNLBilling(frm, LogistSiteID);
	}

	public int GetOrderIDFromOrderShipItemID(int orderShipItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderIDFromOrderShipItemID(orderShipItemID, frm);
	}

	public DataSet OpenShipmentAttributesValues(ILVisionForm frm, int ShipmentID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentAttributesValues(frm, ShipmentID);
	}

	public bool IsShipmentAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.IsShipmentAttributeUsed(frm, attributeID, value);
	}

	public DataSet OpenShipmentAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentAttributes(frm);
	}

	public DataSet OpenShipmentAttributes(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentAttributes(frm, ID);
	}

	public DataSet OpenShipmentAttributeList(ILVisionForm frm, int AttributeID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenShipmentAttributeList(frm, AttributeID);
	}

	public void OpenShipmentAttributesDatasets(int AttributeID, ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		order.OpenShipmentAttributesDatasets(AttributeID, ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public int UpdateShipmentAttributes(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateShipmentAttributes(ref ds, frm);
	}

	public int UpdateShipmentAttributeList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateShipmentAttributeList(ref ds, frm);
	}

	public int UpdateShipmentAttributesDatasets(ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdateShipmentAttributesDatasets(ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public DataSet GetOrderFromStock(int[] stockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderFromStock(stockPackTypeID, frm);
	}

	public DataSet OpenPrePackingAlgorithm(ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenPrePackingAlgorithm(frm);
	}

	public DataSet OpenPrePackingAlgorithm(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.OpenPrePackingAlgorithm(id, frm);
	}

	public int UpdatePrePackingAlgorithm(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.UpdatePrePackingAlgorithm(frm, ref ds);
	}

	public DataSet GetOrderPackedSSCC(ILVisionForm frm, int OrderShipmentID, PackingSearch search)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderPackedSSCC(frm, OrderShipmentID, search);
	}

	public DataSet GetOrderPackedSSCC(ILVisionForm frm, List<int> OrderShipmentIDs, PackingSearch search, bool parentOnly)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderPackedSSCC(frm, OrderShipmentIDs, search, parentOnly);
	}

	public DataSet GetOrderPackedSSCC(ILVisionForm frm, int OrderShipmentID)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		return order.GetOrderPackedSSCC(frm, OrderShipmentID);
	}

	public void OpenOrderItemAttrValues(ILVisionForm frm, string OrderItemIDs, ref DataSet dsOrderItemAttrValue, ref DataSet dsOrderItemOrdAttrValue)
	{
		object oArgs = null;
		IOrder order = (IOrder)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ORDER, ref oArgs);
		order.OpenOrderItemAttrValues(frm, OrderItemIDs, ref dsOrderItemAttrValue, ref dsOrderItemOrdAttrValue);
	}
}
