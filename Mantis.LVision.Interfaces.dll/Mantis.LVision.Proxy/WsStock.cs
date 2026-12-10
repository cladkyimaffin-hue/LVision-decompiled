using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsStock
{
	public List<int> SplitOrderShipmentByUOM(ILVisionForm frm, List<int> orderShipments, decimal maxWeight, decimal maxVolume, int maxWeightUnitId, int maxVolumeUnitId, bool bCreateBackOrder, bool singleOrderShipment)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SplitOrderShipmentByUOM(frm, orderShipments, maxWeight, maxVolume, maxWeightUnitId, maxVolumeUnitId, bCreateBackOrder, singleOrderShipment);
		}
		List<int> result = default;
		return result;
	}

	public DataSet SearchPurchaseOrderSuggestion(DataSet dsCriteria, ILVisionForm frm, int depositorID, string ExtraProductsFields, string ExtraProductsFrom, string ExtraProductsWhere, string ExtraProductsOrderby, POSuggestionParameters parameters)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchPurchaseOrderSuggestion(dsCriteria, frm, depositorID, ExtraProductsFields, ExtraProductsFrom, ExtraProductsWhere, ExtraProductsOrderby, parameters);
		}
		DataSet result = default;
		return result;
	}

	public void LoadStock(int StockID, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.LoadStock(StockID, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, frm);
	}

	public void LoadStockPackType(int StockPackTypeID, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.LoadStockPackType(StockPackTypeID, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, frm);
	}

	public void LoadContainer(int ContainerID, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.LoadContainer(ContainerID, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, frm);
	}

	public int CreateCountAfterPicking(ILVisionForm frm, int ProductID, int LocationID, int LogisticSiteID, string CountPlanTemplate, string AutoCountPlanCodeFormat, string AutoCountPlanDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CreateCountAfterPicking(frm, ProductID, LocationID, LogisticSiteID, CountPlanTemplate, AutoCountPlanCodeFormat, AutoCountPlanDescription) ?? num;
	}

	public DataSet OpenOrderShipItemStockAttributes(ILVisionForm frm, int[] OrderShipItemIDs, bool pickedOnly, int[] StockAttributeIDs, bool UseStockUnits, int fromLocationID, string fromSSCC)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockAttributes(frm, OrderShipItemIDs, pickedOnly, StockAttributeIDs, UseStockUnits, fromLocationID, fromSSCC);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemStockAttributes(ILVisionForm frm, int[] OrderShipItemIDs, bool pickedOnly, int[] StockAttributeIDs, bool UseStockUnits)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockAttributes(frm, OrderShipItemIDs, pickedOnly, StockAttributeIDs, UseStockUnits);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemStockAttributes(ILVisionForm frm, int[] OrderShipItemIDs, bool pickedOnly, int[] StockAttributeIDs)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockAttributes(frm, OrderShipItemIDs, pickedOnly, StockAttributeIDs);
		}
		DataSet result = default;
		return result;
	}

	public int NewOrder(ILVisionForm frm, Order order)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.NewOrder(frm, order) ?? num;
	}

	public DataSet GetOrdersFromShipContainer_Existing(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrdersFromShipContainer_Existing(ShipContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int SoftDeAllocationOrderShipItems(int[] OrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SoftDeAllocationOrderShipItems(OrderShipItemIDs, frm) ?? num;
	}

	public bool SpecialStockControlCheckGroup(ILVisionForm frm, SpecialStockControlCheckGroupInfoArgs param)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlCheckGroup(frm, param);
		bool result = default;
		return result;
	}

	public bool SpecialStockControlGetInfo(ILVisionForm frm, SpecialStockControlGetInfoArgs param)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlGetInfo(frm, param);
		bool result = default;
		return result;
	}

	public bool SpecialStockControlInitializeGroup(ILVisionForm frm, SpecialStockControlInitializeGroupArgs param)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlInitializeGroup(frm, param);
		bool result = default;
		return result;
	}

	public void SpecialStockControlCheckContainer(ILVisionForm frm, int ContainerID, string SSCC, decimal Quantity)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlCheckContainer(frm, ContainerID, SSCC, Quantity);
	}

	public void SpecialStockControlClear(ILVisionForm frm, int ordertypeid, int[] OrderShipItemIDs)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlClear(frm, ordertypeid, OrderShipItemIDs);
	}

	public void SpecialStockControlClear(ILVisionForm frm, int ordertypeid, int[] OrderShipItemIDs, string AssemblyName, string TypeName, string DataValue)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SpecialStockControlClear(frm, ordertypeid, OrderShipItemIDs, AssemblyName, TypeName, DataValue);
	}

	public DataSet GetOrdersFromShipContainer(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrdersFromShipContainer(ShipContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenStockReserveReasonDatasets(int ReserveReasonID, ref DataSet dsStockReason, ref DataSet dsRsrvRsnForbidTransType, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.OpenStockReserveReasonDatasets(ReserveReasonID, ref dsStockReason, ref dsRsrvRsnForbidTransType, frm) ?? flag;
	}

	public int UpdateStockReserveReasonDatasets(ref DataSet dsStockReason, ref DataSet dsRsrvRsnForbidTransType, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.UpdateStockReserveReasonDatasets(ref dsStockReason, ref dsRsrvRsnForbidTransType, frm) ?? num;
	}

	public Hashtable LoadTransactionTypeScripts(ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.LoadTransactionTypeScripts(frm);
		}
		Hashtable result = default;
		return result;
	}

	public DataSet OpenOrderLogStock(string OrderIDs, ILVisionForm frm, bool DisplayAlternate = false, int DepositorID = -1)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.OpenOrderLogStock(OrderIDs, frm, DisplayAlternate, DepositorID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet TaskManage(int taskID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.TaskManage(taskID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTask(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTask(ref ds, frm) ?? num;
	}

	public int UpdateTask(ref DataSet ds, ILVisionForm frm, int CancelOrderLED)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTask(ref ds, frm, CancelOrderLED) ?? num;
	}

	public bool CheckRemovePickedStockLED(ILVisionForm frm, int[] TaskIDs)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CheckRemovePickedStockLED(frm, TaskIDs) ?? flag;
	}

	public int ChangeContainerTaskToItemUnit(DataRow TaskRow, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeContainerTaskToItemUnit(TaskRow, frm) ?? num;
	}

	public int SplitTask(ILVisionForm frm, int TaskID, decimal Quantity, ref int NewTaskID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.SplitTask(frm, TaskID, Quantity, ref NewTaskID) ?? num;
	}

	public void CheckAlternateShipItemQuantity(int OrderShipItemID, ILVisionForm frm, decimal TaskAlternate)
	{
		object oArgs = null;
		((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CheckAlternateShipItemQuantity(OrderShipItemID, frm, TaskAlternate);
	}

	public void CheckAlternateTaskQuantity(DataRow taskRow, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CheckAlternateTaskQuantity(taskRow, frm);
	}

	public bool GetRemovePickedStockLED(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.GetRemovePickedStockLED(TaskID, frm) ?? flag;
	}

	public bool ExistsTaskByStockPackTypeOrContainer(string StockPackTypeIDs, string ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ExistsTaskByStockPackTypeOrContainer(StockPackTypeIDs, ContainerIDs, frm) ?? flag;
	}

	public int ChangeTaskToContainerWithNewSSCC(string OldSSCC, string newSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskToContainerWithNewSSCC(OldSSCC, newSSCC, frm) ?? num;
	}

	public DataSet OpenTaskByStockPackTypeOrContainer(string StockPackTypeIDs, string ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskByStockPackTypeOrContainer(StockPackTypeIDs, ContainerIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTasksByToContainer(string ToContainerSSCC, int ToContainerID, ILVisionForm frm, int FromLocationID = -1, string ExtraWhere = "")
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTasksByToContainer(ToContainerSSCC, ToContainerID, frm, FromLocationID, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogStockDetailsEx(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate, string ExtraFrom, string ExtraFields, string ExtraWhere, Paging paging)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogStockDetailsEx(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, DisplayAlternate, ExtraFrom, ExtraFields, ExtraWhere, paging);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogStockDetails(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false, string ExtraFrom = null, string ExtraFields = null, string ExtraWhere = null)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogStockDetails(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, DisplayAlternate, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int CancelReceiptItem(DataSet dsLogStock, int ReceiptID, int ReceiptItemID, ref double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs))?.CancelReceivedItem(dsLogStock, ReceiptID, ReceiptItemID, Quantity, frm) ?? num;
	}

	public int UpdateOverridenLocationLog(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs))?.UpdateOverridenLocationLog(ds, frm) ?? num;
	}

	public DataSet SearchOverridenLocationLog(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchOverridenLocationLog(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogStock(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogStock(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, ExtraFrom, ExtraFields, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogStock(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFrom = null, string ExtraFields = null, string ExtraWhere = null)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogStock(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetLogById(int LogID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.GetLogById(LogID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetLastLogID(ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs))?.GetLastLogID(frm) ?? num;
	}

	public DataSet SearchLog(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLog(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogProductivity(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogProductivity(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchMissingStockLog(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchMissingStockLog(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateMissingStockLog(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs))?.UpdateMissingStockLog(ds, frm) ?? num;
	}

	public DataSet TraceLogStock(int[] logStockIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate, Paging pageInfo)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.TraceLogStock(logStockIDs, DepositorID, ref AttrColumns, frm, DisplayAlternate, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet TraceLogStock(int[] logStockIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.TraceLogStock(logStockIDs, DepositorID, ref AttrColumns, frm, DisplayAlternate);
		}
		DataSet result = default;
		return result;
	}

	public DataSet TraceLogStock(int[] logStockIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate, Paging pageInfo, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.TraceLogStock(logStockIDs, DepositorID, ref AttrColumns, frm, DisplayAlternate, pageInfo, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLogStockByReturnID(int depositorID, int ReturnID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.OpenLogStockByReturnID(depositorID, ReturnID, ref AttrColumns, frm, DisplayAlternate);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLogStockByReceiptID(int depositorID, int receiptID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false, int[] receiptItemIDs = null)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.OpenLogStockByReceiptID(depositorID, receiptID, ref AttrColumns, frm, DisplayAlternate, receiptItemIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLogStockByReceiptItemID(int depositorID, int receiptItemID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.OpenLogStockByReceiptItemID(depositorID, receiptItemID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLogStockGroupedByReceiptID(int ReceiptID, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.OpenLogStockGroupedByReceiptID(ReceiptID, DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CountUnsuitabilityReason(ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.CountUnsuitabilityReason(frm) ?? num;
	}

	public DataSet GetReserveReasonByID(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.GetReserveReasonByID(frm, ID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetReserveReason(ILVisionForm frm, string Code)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.GetReserveReason(frm, Code);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUnsuitabilityReasonByID(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.GetUnsuitabilityReasonByID(frm, ID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUnsuitabilityReason(ILVisionForm frm, string Code)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.GetUnsuitabilityReason(frm, Code);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUnsuitabilityReason(ILVisionForm frm, string searchValue)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.OpenUnsuitabilityReason(frm, searchValue);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUnsuitabilityReason(ILVisionForm frm)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.OpenUnsuitabilityReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUnsuitabilityReason(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.UpdateUnsuitabilityReason(ref ds, frm) ?? num;
	}

	public DataSet OpenStockReserveReason(ILVisionForm frm)
	{
		object oArgs = null;
		IStockReason stockReason = (IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs);
		if (stockReason != null)
		{
			return stockReason.OpenStockReserveReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateStockReserveReason(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockReason)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKREASON, ref oArgs))?.UpdateStockReserveReason(ref ds, frm) ?? num;
	}

	public int InsertContainerFromReceipt(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, int receiptID, int receiptItemID, int returnID, int returnItemID, int PileID, double ItemQuantity, ILVisionForm frm, int Duration = -1, string TransactionCode = "", int ShipContainerID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainerFromReceipt(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, receiptID, receiptItemID, returnID, returnItemID, PileID, ItemQuantity, frm, Duration, TransactionCode, ShipContainerID) ?? num;
	}

	public int InsertContainerFromReceipt(ref DataSet dsParentStockContainer, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, int receiptID, int[] receiptItemID, int returnID, int[] returnItemID, int PileID, double[] ItemQuantity, ILVisionForm frm, int Duration, string TransactionCode, int ShipContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainerFromReceipt(ref dsParentStockContainer, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, receiptID, receiptItemID, returnID, returnItemID, PileID, ItemQuantity, frm, Duration, TransactionCode, ShipContainerID) ?? num;
	}

	public int InsertContainerFromReceipt(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, int receiptID, int[] receiptItemID, int returnID, int[] returnItemID, int PileID, double[] ItemQuantity, ILVisionForm frm, int Duration = -1, string TransactionCode = "", int ShipContainerID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainerFromReceipt(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, receiptID, receiptItemID, returnID, returnItemID, PileID, ItemQuantity, frm, Duration, TransactionCode, ShipContainerID) ?? num;
	}

	public int InsertContainerFromReceiptEx(ref DataSet dsParentStockContainer, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, ILVisionForm frm, InsertContainerArgs arguments)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainerFromReceiptEx(ref dsParentStockContainer, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, frm, arguments) ?? num;
	}

	public DataSet OpenStockContainerBySSCC(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerBySSCC(sscc, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockContainerByContainerID(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerByContainerID(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockContainerByStockID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerByStockID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockContainerByStockID(int StockID, ILVisionForm frm, ref DataSet dsSNSSCC)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerByStockID(StockID, frm, ref dsSNSSCC);
		}
		DataSet result = default;
		return result;
	}

	public int InsertContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, frm) ?? num;
	}

	public int InsertExpContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, ref DataSet dsTask, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IExpStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.EXPSTOCK, ref oArgs))?.InsertExpContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, ref dsTask, frm) ?? num;
	}

	public int InsertExpContainerFromReceipt(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, ref DataSet dsTask, int receiptID, int[] receiptItemID, int returnID, int[] returnItemID, double[] ItemQuantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IExpStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.EXPSTOCK, ref oArgs))?.InsertExpContainerFromReceipt(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, ref dsTask, receiptID, receiptItemID, returnID, returnItemID, ItemQuantity, frm) ?? num;
	}

	public string GenerateSSCC_Ship(string ProductPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GenerateSSCC_Ship(ProductPackTypeID, frm);
		}
		string result = default;
		return result;
	}

	public string[] GenerateSSCC(int iCount, string ProductPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GenerateSSCC(iCount, ProductPackTypeID, frm);
		}
		string[] result = default;
		return result;
	}

	public void UpdatePackTypeQuantity(ILVisionForm frm, int stockpacktypeID, double quantity, double quantityFree, DataSet dsStockPackTypes, bool bChange = false)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdatePackTypeQuantity(stockpacktypeID, quantity, quantityFree, dsStockPackTypes, bChange);
	}

	public DataSet OpenStockInfoByContainerID(int ContainerID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockInfoByContainerID(ContainerID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockInfoByStockID(int StockID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockInfoByStockID(StockID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockInfoByStockPackTypeID(int StockPackTypeID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockInfoByStockPackTypeID(StockPackTypeID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockByContainerID(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockByContainerID(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataReader FetchStockEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, int TransactionTypeID, ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.FetchStockEX(dsCriteria, Identity, DepositorID, ref AttrColumns, TransactionTypeID, ref ds, frm);
		}
		DataReader result = default;
		return result;
	}

	public DynamicAttributesInfo GetDynamicAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetDynamicAttributes(frm);
		}
		DynamicAttributesInfo result = default;
		return result;
	}

	public DataSet SearchStockPaging(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, int TransactionTypeID, ILVisionForm frm, string[] fields, bool DisplayAlternate, DynamicAttributesInfo DynAttributes, string Table, bool SupplierInfo, string ExtraFrom, string ExtraFields, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchStockPaging(dsCriteria, Identity, DepositorID, ref AttrColumns, TransactionTypeID, frm, fields, DisplayAlternate, DynAttributes, Table, SupplierInfo, ExtraFrom, ExtraFields, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockDetails(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, int TransactionTypeID, ILVisionForm frm, string[] fields, bool DisplayAlternate, DynamicAttributesInfo DynAttributes, string Table, bool SupplierInfo, string ExtraFrom, string ExtraFields, string ExtraWhere, bool UseSchema, int skip, int pageSize, string orderby, bool bAddExtraFields)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchStockDetails(dsCriteria, Identity, DepositorID, ref AttrColumns, TransactionTypeID, frm, fields, DisplayAlternate, DynAttributes, Table, SupplierInfo, ExtraFrom, ExtraFields, ExtraWhere, UseSchema, skip, pageSize, orderby, bAddExtraFields);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, int TransactionTypeID, ILVisionForm frm, string[] fields = null, bool DisplayAlternate = false, DynamicAttributesInfo DynAttributes = null, string Table = "V_StockSearch", bool SupplierInfo = false, string ExtraFrom = null, string ExtraFields = null, string ExtraWhere = null)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchStockEX(dsCriteria, Identity, DepositorID, ref AttrColumns, TransactionTypeID, frm, fields, DisplayAlternate, DynAttributes, Table, SupplierInfo, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockBySSCC(string SSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchStockBySSCC(SSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockBySSCCAndLocationID(string SSCC, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchStockBySSCCAndLocationID(SSCC, LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockInfoByID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockInfoByID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockbyID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockbyID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockbyLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockbyLocationID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTopLevelStockByLocationIDs(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenTopLevelStockByLocationIDs(LocationIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockContainerByLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerByLocationID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockBySSCC(string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockBySSCC(strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerChildByID(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerChildByID(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerChildBySSCC(string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerChildBySSCC(strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerChildSearchInfo(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerChildSearchInfo(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerSearchInfoBySSCC(string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerSearchInfoBySSCC(strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockSearchInfoBySSCC(string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockSearchInfoBySSCC(strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeInfoByStockID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeInfoByStockID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeByStockID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeByStockID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeStockByContainerID(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeStockByContainerID(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeStockByContainerID(int ContainerID, bool childs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeStockByContainerID(ContainerID, childs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CountPackTypeOfContainer(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.CountPackTypeOfContainer(ContainerID, frm) ?? num;
	}

	public DataSet OpenStockPackTypeInfoByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeInfoByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeLocation(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeLocation(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeRelated(int StockPacktypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeRelated(StockPacktypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeRelatedInfo(int StockPacktypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeRelatedInfo(StockPacktypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeByStockIDs(string StockIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypeByStockIDs(StockIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesValuesByStockID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockAttributesValuesByStockID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesValues(ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockAttributesValues(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesValuesEXByStockID(int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockAttributesValuesEXByStockID(StockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesValuesByStockIDs(string StockIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockAttributesValuesByStockIDs(StockIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesValuesEXByStockIDs(string StockIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockAttributesValuesEXByStockIDs(StockIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateContainerComments(int[] containerID, string comments, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		return stock.UpdateContainerComments(containerID, comments, transactionCode, frm);
	}

	public int UpdateContainerUOM(int ContainerID, decimal ContainerDeadWeight, decimal StockDeadWeight, decimal StockWeight, decimal StockQuantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerUOM(ContainerID, ContainerDeadWeight, StockDeadWeight, StockWeight, StockQuantity, frm) ?? num;
	}

	public int UpdateContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, transactionCode, frm, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public int UpdateContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription, ref DataSet dsSNSSCC)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, transactionCode, frm, AdjustmentReasonCode, AdjustmentReasonDescription, ref dsSNSSCC) ?? num;
	}

	public int UpdateContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, transactionCode, frm) ?? num;
	}

	public int MovePackTypesToContainer(DataSet dsStockContainer, long[] arrStockPackTypeIDs, decimal[] arrQuantities, long[] arrStockIDs, ILVisionForm frm, AlternateUnits[] arrAlternateUnit = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.MovePackTypesToContainer(dsStockContainer, arrStockPackTypeIDs, arrQuantities, arrStockIDs, frm, arrAlternateUnit) ?? num;
	}

	public int RepackSamePackTypes(int RepackPackTypeID, long[] arrStockPackTypeIDs, decimal[] arrQuantities, long[] arrStockIDs, ILVisionForm frm, DataSet dsNewRepackToUpper = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RepackSamePackTypes(RepackPackTypeID, arrStockPackTypeIDs, arrQuantities, arrStockIDs, frm, dsNewRepackToUpper) ?? num;
	}

	public int BreakPallet(long ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.BreakPallet(ContainerID, frm) ?? num;
	}

	public int RepackSamePackTypesToUpper(int RepackPackTypeID, long[] arrStockPackTypeIDs, decimal[] arrQuantities, long[] arrStockIDs, ILVisionForm frm, DataSet dsNewRepackToUpper = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RepackSamePackTypesToUpper(RepackPackTypeID, arrStockPackTypeIDs, arrQuantities, arrStockIDs, frm, dsNewRepackToUpper) ?? num;
	}

	public int CreateABCAnalysisTasks(ILVisionForm frm, List<int> Classif, object datasource, bool suggest, int FinalLocationID, int action, int buildingID, int storageSystemID, string sectorCode, string transactionCode, bool bCreateTaskList, int TaskPutawayScenarioID, string SQLLocation, ref List<int> taskcreated)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CreateABCAnalysisTasks(frm, Classif, RuntimeHelpers.GetObjectValue(datasource), suggest, FinalLocationID, action, buildingID, storageSystemID, sectorCode, transactionCode, bCreateTaskList, TaskPutawayScenarioID, SQLLocation, ref taskcreated) ?? num;
	}

	public int SplitPallet(int containerUnitID, int containerQuantity, decimal stockQuantity, int stockID, int stockPackTypeID, decimal deadWeight, int duration, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitPallet(containerUnitID, containerQuantity, stockQuantity, stockID, stockPackTypeID, deadWeight, duration, frm) ?? num;
	}

	public int AssignTasks(ILVisionForm frm, int[] TaskListIDs, List<int> users, int mode)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.AssignTasks(frm, TaskListIDs, users, mode) ?? num;
	}

	public bool PrepackTaskList(ILVisionForm frm, int[] TaskListIDs, int OrderTypeID, ref IPrePackPrintParameters printparam)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.PrepackTaskList(frm, TaskListIDs, OrderTypeID, ref printparam) ?? flag;
	}

	public bool PrepackTaskList(ILVisionForm frm, int[] TaskListIDs, int OrderTypeID, ref PrePackPrintParameters printparam)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.PrepackTaskList(frm, TaskListIDs, OrderTypeID, ref printparam) ?? flag;
	}

	public bool PrepackTaskList(ILVisionForm frm, int[] TaskListIDs, int OrderTypeID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.PrepackTaskList(frm, TaskListIDs, OrderTypeID) ?? flag;
	}

	public int UpdateStockUnsuitReasonByMultipleIDs(int StockID, int UnsuitabilityReasonID, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockUnsuitReasonByMultipleIDs(StockID, UnsuitabilityReasonID, transactionCode, frm) ?? num;
	}

	public int UpdateStockUnsuitReasonByMultipleIDs(int StockID, int UnsuitabilityReasonID, string transactionCode, ILVisionForm frm, int StockPackTypeID)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockUnsuitReasonByMultipleIDs(StockID, UnsuitabilityReasonID, transactionCode, frm, StockPackTypeID) ?? num;
	}

	public int UpdateStockReserveReasonByMultipleIDs(int StockID, int StockReserveReasonID, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockReserveReasonByMultipleIDs(StockID, StockReserveReasonID, transactionCode, frm) ?? num;
	}

	public int UpdateStockReserveReasonByMultipleIDs(int StockID, int StockReserveReasonID, string transactionCode, ILVisionForm frm, int StockPackTypeID)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockReserveReasonByMultipleIDs(StockID, StockReserveReasonID, transactionCode, frm, StockPackTypeID) ?? num;
	}

	public int UpdateStockLocationByMultipleIDs(int StockID, int LocationID, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockLocationByMultipleIDs(StockID, LocationID, transactionCode, frm) ?? num;
	}

	public int UpdateStockLocation(int ContainerID, int StockPackTypeID, int LocationID, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockLocation(ContainerID, StockPackTypeID, LocationID, transactionCode, frm) ?? num;
	}

	public int RemoveContainer(int ContainerID, int receiptID, int receiptItemID, int returnID, int returnItemID, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveContainer(ContainerID, receiptID, receiptItemID, returnID, returnItemID, transactionCode, frm) ?? num;
	}

	public int RemoveContainer(int ContainerID, int receiptID, int receiptItemID, int returnID, int returnItemID, string transactionCode, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveContainer(ContainerID, receiptID, receiptItemID, returnID, returnItemID, transactionCode, frm, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public int CancelReceiptQuantity(int stockpacktypeID, double quantity, double quantityFree, int receiptID, int receiptItemID, int returnID, int returnItemID, ILVisionForm frm, string receiptItemIDs, string returnItemIDs, DataSet SerialNumbers = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CancelReceiptQuantity(stockpacktypeID, quantity, quantityFree, receiptID, receiptItemID, returnID, returnItemID, frm, receiptItemIDs, returnItemIDs, SerialNumbers) ?? num;
	}

	public int CancelReceiptQuantity(int stockpacktypeID, double quantity, double quantityFree, int receiptID, int receiptItemID, int returnID, int returnItemID, ILVisionForm frm, string receiptItemIDs, string returnItemIDs, DataSet SerialNumbers, AlternateUnits pAlternate)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CancelReceiptQuantity(stockpacktypeID, quantity, quantityFree, receiptID, receiptItemID, returnID, returnItemID, frm, receiptItemIDs, returnItemIDs, SerialNumbers, pAlternate) ?? num;
	}

	public int RemovePackTypeQuantity(int stockpacktypeID, double quantity, double quantityfree, int receiptID, int receiptItemID, int returnID, int returnItemID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemovePackTypeQuantity(stockpacktypeID, quantity, quantityfree, receiptID, receiptItemID, returnID, returnItemID, frm) ?? num;
	}

	public int RemovePackTypeQuantity(int stockpacktypeID, ILVisionForm frm, string transactioncode = null, string AdjustmentReasonCode = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemovePackTypeQuantity(stockpacktypeID, frm, transactioncode, AdjustmentReasonCode) ?? num;
	}

	public int RemoveContainer(int containerID, ILVisionForm frm, string transactioncode = null, string AdjustmentReasonCode = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveContainer(containerID, frm, transactioncode, AdjustmentReasonCode) ?? num;
	}

	public bool PilePut(int PileID, ref string PileCode, ref int LocationID, ref string LocationCode, long ClarkID, DataSet dsCretiria, ref int[] LocPutSuggestIDs, ref int[] ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPutting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPUTTING, ref oArgs))?.PilePut(PileID, ref PileCode, ref LocationID, ref LocationCode, ClarkID, dsCretiria, ref LocPutSuggestIDs, ref ContainerIDs, frm) ?? flag;
	}

	public bool ContainerPut(long ContainerID, ref long LocationID, ref string LocationCode, long ClarkID, DataSet dsCretiria, ref int[] LocPutSuggestIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPutting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPUTTING, ref oArgs))?.ContainerPut(ContainerID, ref LocationID, ref LocationCode, ClarkID, dsCretiria, ref LocPutSuggestIDs, frm) ?? flag;
	}

	public bool PackTypePut(long PackTypeID, double Quantity, ref long LocationID, ref string LocationCode, ref DataSet dsPackTypePut, long ClarkID, DataSet dsCretiria, ref int[] LocPutSuggestIDs, bool isRF, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPutting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPUTTING, ref oArgs))?.PackTypePut(PackTypeID, Quantity, ref LocationID, ref LocationCode, ref dsPackTypePut, ClarkID, dsCretiria, ref LocPutSuggestIDs, isRF, frm) ?? flag;
	}

	public bool StockPut(long StockID, ref long LocationID, ref string LocationCode, long ClarkID, DataSet dsCretiria, ref int[] LocPutSuggestIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPutting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPUTTING, ref oArgs))?.StockPut(StockID, ref LocationID, ref LocationCode, ClarkID, dsCretiria, ref LocPutSuggestIDs, frm) ?? flag;
	}

	public bool MixedPalletePut(int MixedPalleteID, ref DataSet dsPackTypePut, long ClarkID, DataSet dsCretiria, ref int[] LocPutSuggestIDs, bool SuggestProductPickLocation, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPutting)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPUTTING, ref oArgs))?.MixPalletePut(MixedPalleteID, ref dsPackTypePut, ClarkID, dsCretiria, ref LocPutSuggestIDs, SuggestProductPickLocation, frm) ?? flag;
	}

	public int InnerMoveReservedStockStockPack(int StockPackTypeID, decimal Quantity, ref int DestinationContainerID, ref string DestinationSSCC, int DestinationContainerUnitID, int DestinationLocationID, string ExtraFrom, string ExtraOrderBy, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveReservedStockStockPack(StockPackTypeID, Quantity, ref DestinationContainerID, ref DestinationSSCC, DestinationContainerUnitID, DestinationLocationID, ExtraFrom, ExtraOrderBy, frm) ?? num;
	}

	public int InnerMoveReservedStockStockPack(int StockPackTypeID, decimal Quantity, ref int DestinationContainerID, ref string DestinationSSCC, int DestinationContainerUnitID, int DestinationLocationID, string ExtraFrom, string ExtraOrderBy, ILVisionForm frm, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveReservedStockStockPack(StockPackTypeID, Quantity, ref DestinationContainerID, ref DestinationSSCC, DestinationContainerUnitID, DestinationLocationID, ExtraFrom, ExtraOrderBy, frm, PackingDeadWeight) ?? num;
	}

	public int PackLocationToContainer(int fromLocationID, int toContainerID, int toLocationID, string SSCC, int UnitID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.PackLocationToContainer(fromLocationID, toContainerID, toLocationID, SSCC, UnitID, frm) ?? num;
	}

	public int PackLocationToContainer(int fromLocationID, int toContainerID, int toLocationID, string SSCC, int UnitID, ILVisionForm frm, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.PackLocationToContainer(fromLocationID, toContainerID, toLocationID, SSCC, UnitID, frm, PackingDeadWeight) ?? num;
	}

	public int InnerMoveLocationToContainer(int fromLocationID, int toContainerID, int toLocationID, string SSCC, int UnitID, ILVisionForm frm, bool MoveContainers, ref DataSet dsErrors)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveLocationToContainer(fromLocationID, toContainerID, toLocationID, SSCC, UnitID, frm, MoveContainers, ref dsErrors) ?? num;
	}

	public int InnerMoveLocationToContainer(int fromLocationID, int toContainerID, int toLocationID, string SSCC, int UnitID, ILVisionForm frm, bool MoveContainers, ref DataSet dsErrors, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveLocationToContainer(fromLocationID, toContainerID, toLocationID, SSCC, UnitID, frm, MoveContainers, ref dsErrors, PackingDeadWeight) ?? num;
	}

	public int InnerMoveLocations(int fromLocationID, int toLocationID, ILVisionForm frm, ref DataSet dsErrors)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveLocations(fromLocationID, toLocationID, frm, ref dsErrors) ?? num;
	}

	public int InnerMoveContainerEx(DataSet dsStockContainer, int TargetLocationID, ref int TargetContainerID, ILVisionForm frm, bool bRepack, string transactionCode, ref int iLogID, DataSet dsBondStock, DataSet dsBonStockPackType, DataSet dsSerialNumbers, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bBreakPallet, int Duration, string PackingSSCC, int PackingLocationID, int PackintUnitID)
	{
		object oArgs = null;
		IStockInnerMove stockInnerMove = (IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs);
		if (stockInnerMove != null)
		{
			return stockInnerMove.InnerMoveContainerEx(dsStockContainer, TargetLocationID, ref TargetContainerID, frm, bRepack, transactionCode, ref iLogID, dsBondStock, dsBonStockPackType, dsSerialNumbers, AdjustmentReasonCode, AdjustmentReasonDescription, bBreakPallet, Duration, PackingSSCC, PackingLocationID, PackintUnitID);
		}
		stockInnerMove = null;
		int result = default;
		return result;
	}

	public int InnerMoveContainerEx(DataSet dsStockContainer, int TargetLocationID, ref int TargetContainerID, ILVisionForm frm, bool bRepack, string transactionCode, ref int iLogID, DataSet dsBondStock, DataSet dsBonStockPackType, DataSet dsSerialNumbers, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bBreakPallet, int Duration, string PackingSSCC, int PackingLocationID, int PackintUnitID, decimal PackingDeadWeight)
	{
		object oArgs = null;
		IStockInnerMove stockInnerMove = (IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs);
		if (stockInnerMove != null)
		{
			return stockInnerMove.InnerMoveContainerEx(dsStockContainer, TargetLocationID, ref TargetContainerID, frm, bRepack, transactionCode, ref iLogID, dsBondStock, dsBonStockPackType, dsSerialNumbers, AdjustmentReasonCode, AdjustmentReasonDescription, bBreakPallet, Duration, PackingSSCC, PackingLocationID, PackintUnitID, PackingDeadWeight);
		}
		stockInnerMove = null;
		int result = default;
		return result;
	}

	public int InnerMoveContainer(DataSet dsStockContainer, int TargetLocationID, int TargetContainerID, ILVisionForm frm, [Optional][DefaultParameterValue(false)] bool bRepack, [Optional][DefaultParameterValue("")] string transactionCode, [Optional][DefaultParameterValue(-1)] ref int iLogID, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null, string AdjustmentReasonCode = null, string AdjustmentReasonDescription = null, bool bBreakPallet = false, int Duration = -1)
	{
		object oArgs = null;
		IStockInnerMove stockInnerMove = (IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs);
		if (stockInnerMove != null)
		{
			return stockInnerMove.InnerMoveContainer(dsStockContainer, TargetLocationID, TargetContainerID, frm, bRepack, transactionCode, ref iLogID, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, AdjustmentReasonCode, AdjustmentReasonDescription, bBreakPallet, Duration);
		}
		stockInnerMove = null;
		int result = default;
		return result;
	}

	public int InnerMoveContainerIDs(long StockContainerID, int TargetLocationID, ILVisionForm frm, string transactionCode = "", AlternateUnits AlternateUnit = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveContainerIDs(StockContainerID, TargetLocationID, frm, transactionCode, AlternateUnit) ?? num;
	}

	public int InnerMovePileIDs(int PileID, int TargetLocationID, ILVisionForm frm, string transactionCode, AlternateUnits AlternateUnit, ref DataSet dsStockContainer, bool bBreakPallet)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePileIDs(PileID, TargetLocationID, frm, transactionCode, AlternateUnit, ref dsStockContainer, bBreakPallet) ?? num;
	}

	public int InnerMovePileIDs(int PileID, int TargetLocationID, ILVisionForm frm, [Optional][DefaultParameterValue("")] string transactionCode, [Optional][DefaultParameterValue(null)] AlternateUnits AlternateUnit, [Optional][DefaultParameterValue(null)] ref DataSet dsStockContainer)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePileIDs(PileID, TargetLocationID, frm, transactionCode, AlternateUnit, ref dsStockContainer) ?? num;
	}

	public int InnerMoveMultiplePackTypeID(ILVisionForm frm, int TargetLocationID, int TargerContainerID, int Duration, string transactionCode, MultipleMoveRecords pGrouped)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMoveMultiplePackTypeID(frm, TargetLocationID, TargerContainerID, Duration, transactionCode, pGrouped) ?? num;
	}

	public int InnerMovePackType(long PackTypeID, double Quantity, double QuantityFree, long TargetLocationID, ILVisionForm frm, [Optional][DefaultParameterValue(false)] bool bRepack, [Optional][DefaultParameterValue("")] string transactionCode, [Optional][DefaultParameterValue(-1)] ref int TargetPackTypeID, [Optional][DefaultParameterValue(null)] AlternateUnits AlternateUnit, [Optional][DefaultParameterValue(-1)] ref int iLogID, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null, int Duration = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeID(PackTypeID, Quantity, QuantityFree, TargetLocationID, frm, bRepack, transactionCode, ref TargetPackTypeID, AlternateUnit, ref iLogID, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, Duration) ?? num;
	}

	public int InnerMovePackType(long PackTypeID, double Quantity, double QuantityFree, long TargetLocationID, ILVisionForm frm, bool bRepack, string transactionCode, ref int TargetPackTypeID, AlternateUnits AlternateUnit, ref int iLogID, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int Duration, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeID(PackTypeID, Quantity, QuantityFree, TargetLocationID, frm, bRepack, transactionCode, ref TargetPackTypeID, AlternateUnit, ref iLogID, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, Duration, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public int GetStockContainerIDByShipContainerID(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.GetStockContainerIDByShipContainerID(ShipContainerID, frm) ?? num;
	}

	public int InnerMovePackTypeIDToNewConainerID(int ContainerLocationID, int ContainerUnitID, long PackTypeID, double Quantity, double QuantityFree, ref int ContainerID, ref string SSCCCode, ILVisionForm frm, string TransactionCode = "", AlternateUnits AlternateUnit = null, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeIDToNewConainerID(ContainerLocationID, ContainerUnitID, PackTypeID, Quantity, QuantityFree, ref ContainerID, ref SSCCCode, frm, TransactionCode, AlternateUnit, dsStockBond, dsStockPackTypeBond, dsSerialNumbers) ?? num;
	}

	public int InnerMovePackTypeToContainer(long PackTypeID, double Quantity, double QuantityFree, long TargetContainerID, ILVisionForm frm, string transactionCode = "", AlternateUnits AlternateUnit = null, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null, int Duration = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeIDToContainer(PackTypeID, Quantity, QuantityFree, TargetContainerID, frm, transactionCode, AlternateUnit, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, Duration) ?? num;
	}

	public int InnerMovePackTypeIDToContainerEx(long PackTypeID, double Quantity, double QuantityFree, ref long TargetContainerID, ILVisionForm frm, string TransactionCode, AlternateUnits AlternateUnit, DataSet dsBondStock, DataSet dsBonStockPackType, DataSet dsSerialNumbers, int Duration, string PackingSSCC, int PackingLocationID, int PackintUnitID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeIDToContainerEx(PackTypeID, Quantity, QuantityFree, ref TargetContainerID, frm, TransactionCode, AlternateUnit, dsBondStock, dsBonStockPackType, dsSerialNumbers, Duration, PackingSSCC, PackingLocationID, PackintUnitID) ?? num;
	}

	public int InnerMovePackTypeIDToContainerEx(InnerMovePackTypeIDToContainerArgs e)
	{
		ILVisionForm arguments = e.Arguments;
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(arguments, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeIDToContainerEx(e) ?? num;
	}

	public int InnerMovePackTypeIDToContainerEx(long PackTypeID, double Quantity, double QuantityFree, ref long TargetContainerID, ILVisionForm frm, string TransactionCode, AlternateUnits AlternateUnit, DataSet dsBondStock, DataSet dsBonStockPackType, DataSet dsSerialNumbers, int Duration, string PackingSSCC, int PackingLocationID, int PackintUnitID, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockInnerMove)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKINNERMOVE, ref oArgs))?.InnerMovePackTypeIDToContainerEx(PackTypeID, Quantity, QuantityFree, ref TargetContainerID, frm, TransactionCode, AlternateUnit, dsBondStock, dsBonStockPackType, dsSerialNumbers, Duration, PackingSSCC, PackingLocationID, PackintUnitID, PackingDeadWeight) ?? num;
	}

	public bool CheckRepackInContainerInMove(DataSet dsStockContainer, DataSet dsStockPackType, int TargetLocationID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CheckRepackInContainerInMove(dsStockContainer, dsStockPackType, TargetLocationID, frm) ?? flag;
	}

	public bool CheckRepackInPackTypeMove(long StockID, long StockPackTypeID, int TargetLocationID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CheckRepackInPackTypeInMove(StockID, StockPackTypeID, TargetLocationID, frm) ?? flag;
	}

	public int UpdateContainerItemsUnsuitabilityReasons(long StockContainerID, int UnsuitabilityReasonID, ILVisionForm frm, string transactionCode = "")
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerItemsUnsuitabilityReasons(StockContainerID, UnsuitabilityReasonID, frm, transactionCode) ?? num;
	}

	public int UpdateContainerItemsReserveReasons(long StockContainerID, int ReserveReasonID, ILVisionForm frm, string transactionCode = "")
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerItemsReserveReasons(StockContainerID, ReserveReasonID, frm, transactionCode) ?? num;
	}

	public int UpdateContainerItemsUnsuitReserveReasons(int StockContainerID, int UnsuitabilityReasonID, int ReserveReasonID, ILVisionForm frm, string transactionCode = "")
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerItemsUnsuitReserveReasons(StockContainerID, UnsuitabilityReasonID, ReserveReasonID, frm, transactionCode) ?? num;
	}

	public int UpdateLocation(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.UpdateLocation(ref ds, frm) ?? num;
	}

	public bool CheckUpdatedLocation(DataSet dsLocation, DataSet dsLocAttrConstraint, DataSet dsLockPackType, DataSet dsLocStockAttrValues, DataSet dsLocProdConstraint, DataSet dsLocProdAttrValue, DataSet dsLocAttrCoexist, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckUpdatedLocation(dsLocation, dsLocAttrConstraint, dsLockPackType, dsLocStockAttrValues, dsLocProdConstraint, dsLocProdAttrValue, dsLocAttrCoexist, frm) ?? flag;
	}

	public int CheckUpdatedLocationStockControl(DataSet dsLocation, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckUpdatedLocationStockControl(dsLocation, frm) ?? num;
	}

	public bool CheckUpdatedLocation(int LocationID, DataSet dsLocAttrConstraint, DataSet dsLockPackType, DataSet dsLocStockAttrValues, DataSet dsLocProdConstraint, DataSet dsLocProdAttrValue, DataSet dsLocAttrCoexist, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckUpdatedLocation(LocationID, dsLocAttrConstraint, dsLockPackType, dsLocStockAttrValues, dsLocProdConstraint, dsLocProdAttrValue, dsLocAttrCoexist, frm) ?? flag;
	}

	public DataSet OpenStockByStockPackTypeID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockByStockPackTypeID(StockPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetStockByStockPackTypeID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetStockByStockPackTypeID(StockPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int executeViaTaskReceive(int exptID, int exStockID, int exContainerID, int exLocationID, int taskID, int receiptID, int receiptItemID, int actionType, ILVisionForm frm, DataSet dsExpStockAttrValues = null, DataSet dsExpStockAttrValuesEX = null, DataSet dsTaskReceiveStock = null, DataSet dsExpStockAlternateUnits = null)
	{
		object oArgs = null;
		int num = default;
		return ((ITaskReceive)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.TASKRECEIVE, ref oArgs))?.ExecuteViaTaskReceive(exptID, exStockID, exContainerID, exLocationID, taskID, receiptID, receiptItemID, actionType, frm, dsExpStockAttrValues, dsExpStockAttrValuesEX, dsTaskReceiveStock, dsExpStockAlternateUnits) ?? num;
	}

	public int UpdateContainerLocationAttributes(int ContainerID, int ToLocationID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerLocationAttributes(ContainerID, ToLocationID, dsStockAttributesValues, dsStockAttributesValuesEX, transactionCode, frm) ?? num;
	}

	public int UpdateStockAttributesByMultipleIDs(int StockID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockAttributesByMultipleIDs(StockID, dsStockAttributesValues, dsStockAttributesValuesEX, transactionCode, frm) ?? num;
	}

	public int UpdateStockAttributesByMultipleIDs(int StockID, string StockPackTypeIDs, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEX, string transactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockAttributesByMultipleIDs(StockID, StockPackTypeIDs, dsStockAttributesValues, dsStockAttributesValuesEX, transactionCode, frm) ?? num;
	}

	public int UpdateContainerItemsStockAttributes(long StockContainerID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEX, ILVisionForm frm, string transactionCode = "")
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateContainerItemsStockAttributes(StockContainerID, dsStockAttributesValues, dsStockAttributesValuesEX, frm, transactionCode) ?? num;
	}

	public DataSet OpenTransactionTypesByCreateManuallyLED(int CreateManuallyLED, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenTransactionTypesByCreateManuallyLED(CreateManuallyLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTransactionType(int TaskTypeLED, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenTransactionTypes(TaskTypeLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLVStockByContainerID(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenLVStockByContainerID(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public List<int> SearchTaskLocationsIDs(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskLocationsIDs(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		List<int> result = default;
		return result;
	}

	public DataSet SearchTaskLocations(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskLocations(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, ExtraFrom, ExtraFields, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEXByID(int TaskID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEXByID(TaskID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskExOnSameStockByTaskID(int TaskID, DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskExOnSameStockByTaskID(TaskID, dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskByID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskByID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPendingTasksByEmployee(int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenPendingTaskByEmployee(EmployeeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTask(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTask(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskPieces(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskPieces(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public int RFExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, bool bSkipShipContainerCreation, ref Thread ExecThread)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.RFExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, bSkipShipContainerCreation, ref ExecThread) ?? num;
	}

	public int ExecuteTask(int taskID, double Quantity, int PreviousStatusID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ExecuteTask(taskID, Quantity, PreviousStatusID, frm) ?? num;
	}

	public int ExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null, bool bSkipShipContainerCreation = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, bSkipShipContainerCreation) ?? num;
	}

	public int FakeExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null, DataSet dsSerialNumbers = null, bool bSkipShipContainerCreation = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.FakeExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, bSkipShipContainerCreation) ?? num;
	}

	public int SwapPalletes(DataRow TaskRow, string OldContainerSSCC, string NewContainerSSCC, ref int NewContainerID, ref int ItemUnitID, string TransactionCode, ref double newContainerQty, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.SwapPalletes(TaskRow, OldContainerSSCC, NewContainerSSCC, ref NewContainerID, ref ItemUnitID, TransactionCode, ref newContainerQty, frm) ?? num;
	}

	public int ClientExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int CancelOrder, ExecuteTaskEventHandler callback)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ClientExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, CancelOrder, callback) ?? num;
	}

	public int ClientExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int CancelOrder, ExecuteTaskEventHandler callback, bool bSkipShipContainerCreation)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ClientExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, CancelOrder, callback, bSkipShipContainerCreation) ?? num;
	}

	public int ExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, bool bSkipShipContainerCreation, ExecuteTaskEventHandler callback)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, bSkipShipContainerCreation, callback) ?? num;
	}

	public int ClientExecuteTask(DataSet dsTask, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int CancelOrderLED)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ClientExecuteTask(dsTask, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, CancelOrderLED) ?? num;
	}

	public int ClientExecuteTask(DataSet dsTask, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ClientExecuteTask(dsTask, frm) ?? num;
	}

	public bool CheckForTaskChanges(DataSet dsTask, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CheckForTaskChanges(dsTask, frm) ?? flag;
	}

	public int TaskSuggestLocation(DataSet dsTask, DataSet dsCretiria, string strExcludeLocIDs, bool InsertLocPutSuggestion, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.TaskSuggestLocation(dsTask, dsCretiria, strExcludeLocIDs, InsertLocPutSuggestion, frm) ?? num;
	}

	public int TaskSuggestLocation(DataSet dsTask, int ClarkID, DataSet dsCretiria, ref string ToLocationCode, ref int ToLocationID, ref int NewTaskID, bool InsertLocPutSuggestion, ILVisionForm frm, ref DataSet dsStockPackTypePut)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.TaskSuggestLocation(dsTask, ClarkID, dsCretiria, ref ToLocationCode, ref ToLocationID, ref NewTaskID, InsertLocPutSuggestion, frm, ref dsStockPackTypePut) ?? num;
	}

	public int TaskSuggestLocation(DataSet dsTask, int ClarkID, DataSet dsCretiria, ref string ToLocationCode, ref int ToLocationID, ref int NewTaskID, bool InsertLocPutSuggestion, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.TaskSuggestLocation(dsTask, ClarkID, dsCretiria, ref ToLocationCode, ref ToLocationID, ref NewTaskID, InsertLocPutSuggestion, frm) ?? num;
	}

	public int ChangeTaskFinalLocation(DataSet dsTask, object NewFinalLocID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskFinalLoc(dsTask, RuntimeHelpers.GetObjectValue(NewFinalLocID), frm) ?? num;
	}

	public int ChangeTaskFinalLocation(DataSet dsTask, object NewFinalLocID, ILVisionForm frm, bool KeepFinalLocation, bool logOverride)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskFinalLoc(dsTask, RuntimeHelpers.GetObjectValue(NewFinalLocID), frm, KeepFinalLocation, logOverride) ?? num;
	}

	public int ChangeTaskFinalLocation(DataSet dsTask, object NewFinalLocID, ILVisionForm frm, bool KeepFinalLocation)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskFinalLoc(dsTask, RuntimeHelpers.GetObjectValue(NewFinalLocID), frm, KeepFinalLocation) ?? num;
	}

	public int ChangeTaskQuantity(DataSet dsTask, double NewTaskQuantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskQuantity(dsTask, NewTaskQuantity, frm) ?? num;
	}

	public DataSet OpenTaskStockByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskStockByTaskID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int OpenStockPackTypeIDByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.OpenStockPackTypeIDByTaskID(TaskID, frm) ?? num;
	}

	public DataSet OpenTaskAttributesValues(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskAttributesValues(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskAttributesValuesEX(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskAttributesValuesEX(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskDependencyByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskDependencyByTaskID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskDependencyByPrereqTaskID(int PrereqTaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskDependencyByPrereqTaskID(PrereqTaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskRules(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskRules(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskSequence(ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskSequence(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskSequence(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskSequence(ref ds, frm) ?? num;
	}

	public DataSet OpenTaskListSequence(ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskListSequence(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskListSequence(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskListSequence(ref ds, frm) ?? num;
	}

	public DataSet OpenTaskListByID(int TaskListID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskListByID(TaskListID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskList(ref ds, frm) ?? num;
	}

	public DataSet OpenTaskRuleByID(int TaskRuleID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskRuleByID(TaskRuleID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskRule(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskRule(ref ds, frm) ?? num;
	}

	public bool FindDependentTaskOnStock(int StockID, int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.FindDependentTaskOnStock(StockID, StockPackTypeID, frm) ?? flag;
	}

	public bool FindDependentTaskOnStock(DataSet dsStockSearch, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.FindDependentTaskOnStock(dsStockSearch, frm) ?? flag;
	}

	public int CreateTasks(DataSet dsTaskDataset, bool CreateTaskList, ILVisionForm frm, [Optional][DefaultParameterValue(false)] ref bool ExedLocCapacity)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CreateTasks(dsTaskDataset, CreateTaskList, frm, ref ExedLocCapacity) ?? num;
	}

	public int CreateTasksByStock(int ContainerID, int StockPackTypeID, double Quantity, int ToLocationID, int CreateUserID, string TransactionCode, bool CreateTaskList, ref int NewTaskID, ILVisionForm frm, int ReceiptItemID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CreateTaskByStock(ContainerID, StockPackTypeID, Quantity, ToLocationID, CreateTaskList, CreateUserID, TransactionCode, ref NewTaskID, frm, ReceiptItemID) ?? num;
	}

	public int ReplaceStockInTask(DataSet OldTaskDataset, DataSet NewTaskDataset, ref int NewTaskID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ReplaceStockInTask(OldTaskDataset, NewTaskDataset, ref NewTaskID, frm) ?? num;
	}

	public int CreateDependency(DataSet dsPrereqTask, int PrereqTaskID, int[] arrDepentTaskIDs, int ForcedLed, int KeepPrereqLed, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CreateDependency(dsPrereqTask, PrereqTaskID, arrDepentTaskIDs, ForcedLed, KeepPrereqLed, frm) ?? num;
	}

	public int UpdateTaskDependency(ref DataSet dsDependency, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskDependency(ref dsDependency, frm) ?? num;
	}

	public DataSet StockPackTypeContent(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.StockPackTypeContent(id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet StockPackTypeContent(int[] ids, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.StockPackTypeContent(ids, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SSCCOnlyContent(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.SSCCOnlyContent(sscc, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SSCCOnlyContent(string sscc, ILVisionForm frm, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.SSCCOnlyContent(sscc, frm, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet LocationOnlyContent(string locationCode, ILVisionForm frm, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.LocationOnlyContent(locationCode, frm, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet LocationOnlyContent(string locationCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.LocationOnlyContent(locationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet LocationContent(string locationCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.LocationContent(locationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet LocationContent(string locationCode, string ExtraFrom, string ExtraWhere, string ExtraOrderBy, ILVisionForm frm)
	{
		object oArgs = null;
		IStockLocation stockLocation = (IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs);
		if (stockLocation != null)
		{
			return stockLocation.LocationContent(locationCode, ExtraFrom, ExtraWhere, ExtraOrderBy, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool GetProductBarcodeInfo(string barcode, ref int[] ProductBarcodeID, ref int[] productID, ref int[] ProductPackTypeID, ref double[] multiplier, ILVisionForm frm, int depositorID = -1)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.GetProductBarcodeInfo(barcode, frm, ref ProductBarcodeID, ref productID, ref ProductPackTypeID, ref multiplier, depositorID) ?? flag;
	}

	public int CreatePickListFromOrder(int FinalLocationID, int OrderID, int OrderShipmentID, bool bCreateTaskList, DataSet dsTask, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CreatePickListFromOrder(FinalLocationID, OrderID, OrderShipmentID, bCreateTaskList, dsTask, frm) ?? num;
	}

	public int CreateSelectivePL(DataSet dsGroupShipItems, DataSet dsSelectedStockItems, int FinalLocationID, string strOrderShipmentIDs, string GroupCode, string GroupDescription, ILVisionForm frm, bool CreateTaskList = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CreateSelectivePL(dsGroupShipItems, dsSelectedStockItems, FinalLocationID, strOrderShipmentIDs, GroupCode, GroupDescription, frm, CreateTaskList) ?? num;
	}

	public DataSet GetGroupUnGroupItemPickedStock(int GroupItemID, int OrderShipItemID, double OrderShipItemSUQty, DataSet dsBarcodeAttrValues, int ItemUnitID, int AreaItemUnitID, int LengthItemUnitID, int WeightItemUnitID, int VolumeItemUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetGroupUnGroupItemPickedStock(GroupItemID, OrderShipItemID, OrderShipItemSUQty, dsBarcodeAttrValues, ItemUnitID, AreaItemUnitID, LengthItemUnitID, WeightItemUnitID, VolumeItemUnitID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int SortOrderShipItem(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantitySU, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID = -1, int FirstMoveToLocation = -1, bool bPreserveWholePallet = false, int Duration = 0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItem(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantitySU, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration) ?? num;
	}

	public int SortOrderShipItemNew(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantitySU, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID, int FirstMoveToLocation, bool bPreserveWholePallet, int Duration, ref string destinationContainerSSCC, int destinationContainerUnitID, int destinationContainerLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItemNew(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantitySU, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration, ref destinationContainerSSCC, destinationContainerUnitID, destinationContainerLocationID) ?? num;
	}

	public int SortOrderShipItemNew(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantitySU, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID, int FirstMoveToLocation, bool bPreserveWholePallet, int Duration, ref string destinationContainerSSCC, int destinationContainerUnitID, int destinationContainerLocationID, bool bPreservePallet)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItemNew(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantitySU, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration, ref destinationContainerSSCC, destinationContainerUnitID, destinationContainerLocationID, bPreservePallet) ?? num;
	}

	public int SortOrderShipItemNew(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantitySU, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID, int FirstMoveToLocation, bool bPreserveWholePallet, int Duration, ref string destinationContainerSSCC, int destinationContainerUnitID, int destinationContainerLocationID, bool bPreservePallet, decimal packTypeDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItemNew(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantitySU, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration, ref destinationContainerSSCC, destinationContainerUnitID, destinationContainerLocationID, bPreservePallet, packTypeDeadWeight) ?? num;
	}

	public int SortOrderShipItemNew(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantity, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID, int FirstMoveToLocation, bool bPreserveWholePallet, int Duration, ref string destinationContainerSSCC, int destinationContainerUnitID, int destinationContainerLocationID, bool bPreservePallet, decimal packTypeDeadWeight, bool noPacking)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItemNew(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantity, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration, ref destinationContainerSSCC, destinationContainerUnitID, destinationContainerLocationID, bPreservePallet, packTypeDeadWeight, noPacking) ?? num;
	}

	public int SortOrderShipItemNew(int OrderShipItemStockID, int OrderShipItemID, int GroupItemID, double SortedQuantity, ILVisionForm frm, AlternateUnits[] arrAlternateUnit, int SortStockPackTypeID, int FirstMoveToLocation, bool bPreserveWholePallet, int Duration, ref string destinationContainerSSCC, int destinationContainerUnitID, int destinationContainerLocationID, bool bPreservePallet, decimal packTypeDeadWeight, bool noPacking, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SortOrderShipItemNew(OrderShipItemStockID, OrderShipItemID, GroupItemID, SortedQuantity, frm, arrAlternateUnit, SortStockPackTypeID, FirstMoveToLocation, bPreserveWholePallet, Duration, ref destinationContainerSSCC, destinationContainerUnitID, destinationContainerLocationID, bPreservePallet, packTypeDeadWeight, noPacking, dsSerialNumbers) ?? num;
	}

	public int ExtractPackTypeQuantity(int CUStockpacktypeID, double TopQuantityToDecrease, double TopQuantityFreeToDecrease, ref int NewStockPackTypeID, double quantity, double quantityFree, string TransactionCode, ILVisionForm frm, string AdjustmentReasonCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ExtractPackTypeQuantity(CUStockpacktypeID, TopQuantityToDecrease, TopQuantityFreeToDecrease, ref NewStockPackTypeID, quantity, quantityFree, TransactionCode, frm, AdjustmentReasonCode) ?? num;
	}

	public int ChangePackTypeRatio(int parentStockPacktypeID, decimal quantity, int childStockPacktypeID, double ratio, string TransactionCode, ILVisionForm frm, string AdjustmentReasonCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ChangePackTypeRatio(parentStockPacktypeID, quantity, childStockPacktypeID, ratio, TransactionCode, frm, AdjustmentReasonCode) ?? num;
	}

	public int ChangePackTypeQuantity(int stockpacktypeID, double quantity, double quantityFree, string TransactionCode, ILVisionForm frm, string AdjustmentReasonCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ChangePackTypeQuantity(stockpacktypeID, quantity, quantityFree, TransactionCode, frm, AdjustmentReasonCode) ?? num;
	}

	public int ChangePackTypeQuantity(int stockpacktypeID, double quantity, double quantityFree, string TransactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ChangePackTypeQuantity(stockpacktypeID, quantity, quantityFree, TransactionCode, frm) ?? num;
	}

	public int ChangePackTypeQuantityEx(int stockpacktypeID, double quantity, string TransactionCode, ILVisionForm frm, string AdjustmentReasonCode, DataSet dsAlteredAttributesValues, DataSet dsAlteredAttributesValuesEx, AlternateUnits AlternateUnit)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ChangePackTypeQuantityEx(stockpacktypeID, quantity, TransactionCode, frm, AdjustmentReasonCode, dsAlteredAttributesValues, dsAlteredAttributesValuesEx, AlternateUnit) ?? num;
	}

	public int[] FindStockPackTypeID(int ProductID, int ContainerID, int PackTypeID, int LocationID, int DepositorID, int CUPackTypeID, int UnsuitReasonID, int ReserveReasonID, DataSet dsAttributesValues, DataSet dsHierarchyPackType, ILVisionForm frm, bool FirstLevel, int FormStockID, bool StockForLoad)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.FindStockPackTypeID(ProductID, ContainerID, PackTypeID, LocationID, DepositorID, CUPackTypeID, UnsuitReasonID, ReserveReasonID, dsAttributesValues, dsHierarchyPackType, frm, FirstLevel, FormStockID, StockForLoad);
		}
		int[] result = default;
		return result;
	}

	public int[] FindStockPackTypeID(int ProductID, int ContainerID, int PackTypeID, int LocationID, int DepositorID, int CUPackTypeID, int UnsuitReasonID, int ReserveReasonID, DataSet dsAttributesValues, DataSet dsHierarchyPackType, ILVisionForm frm, bool FirstLevel = true, int FormStockID = -1)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.FindStockPackTypeID(ProductID, ContainerID, PackTypeID, LocationID, DepositorID, CUPackTypeID, UnsuitReasonID, ReserveReasonID, dsAttributesValues, dsHierarchyPackType, frm, FirstLevel, FormStockID);
		}
		int[] result = default;
		return result;
	}

	public int[] FindStockPackTypeIDForLoad(int ProductID, int ContainerID, int PackTypeID, int LocationID, int DepositorID, int CUPackTypeID, int UnsuitReasonID, int ReserveReasonID, DataSet dsAttributesValues, DataSet dsHierarchyPackType, ILVisionForm frm, bool FirstLevel, int FormStockID, int[] OrderShipmentID)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.FindStockPackTypeIDForLoad(ProductID, ContainerID, PackTypeID, LocationID, DepositorID, CUPackTypeID, UnsuitReasonID, ReserveReasonID, dsAttributesValues, dsHierarchyPackType, frm, FirstLevel, FormStockID, OrderShipmentID);
		}
		int[] result = default;
		return result;
	}

	public DataSet GetContainerBySSCCForPicking(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerBySSCCForPicking(sscc, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetContainerBySSCC(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerBySSCC(sscc, frm);
		}
		DataSet result = default;
		return result;
	}

	public int InsertContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, string TransactionType, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, TransactionType, frm) ?? num;
	}

	public int InsertContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, string TransactionCode, ILVisionForm args, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool checkLocations)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, TransactionCode, args, AdjustmentReasonCode, AdjustmentReasonCode, checkLocations) ?? num;
	}

	public int InsertContainer(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEX, ref DataSet dsSerialNumber, string TransactionType, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertContainer(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEX, ref dsSerialNumber, TransactionType, frm, AdjustmentReasonCode, AdjustmentReasonCode) ?? num;
	}

	public int DeleteStockFromLocation(int locationID, string TransactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.DeleteStockFromLocation(locationID, TransactionCode, frm) ?? num;
	}

	public int DeleteStockFromLocation(int locationID, string TransactionCode, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.DeleteStockFromLocation(locationID, TransactionCode, frm, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public DataSet OpenShipContainerChilds(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenShipContainerChilds(ShipContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetPackingContainersFromSSCC(string sscc, int LocationID, string ExtraWhere, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetPackingContainersFromSSCC(sscc, LocationID, ExtraWhere, frm);
		}
		DataSet result = default;
		return result;
	}

	public void OpenPackingContainer(int ContainerID, ref DataSet dsPackingContainer, ref DataSet dsChildContainers, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.OpenPackingContainer(ContainerID, ref dsPackingContainer, ref dsChildContainers, frm);
	}

	public DataSet SearchPackedOrderShipment(int[] OrderShipmentIDs, string OrderShipmentCode, int[] OrderIDs, string OrderCode, int LocationID, bool bWithoutParent, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchPackedOrderShipment(OrderShipmentIDs, OrderShipmentCode, OrderIDs, OrderCode, LocationID, bWithoutParent, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchContainerFromOrderShipment(string SSCC, int[] OrderShipmentIDs, string OrderShipmentCode, int[] OrderIDs, string OrderCode, int LocationID, bool bWithoutParent, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchContainerFromOrderShipment(SSCC, OrderShipmentIDs, OrderShipmentCode, OrderIDs, OrderCode, LocationID, bWithoutParent, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipmentFromContainer(int[] ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenOrderShipmentFromContainer(ContainerIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdatePackingContainer(ref DataSet dsPackingContainer, ref DataSet dsChildContainers, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdatePackingContainer(ref dsPackingContainer, ref dsChildContainers, frm) ?? num;
	}

	public DataSet OpenShipContainer(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenShipContainer(ShipContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetContainerInfoBySSCC(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerInfoBySSCC(sscc, frm);
		}
		DataSet result = default;
		return result;
	}

	public static DataSet GetContainerInfo(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerInfo(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public static DataSet GetContainerByIDForPicking(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerByIDForPicking(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public static DataSet GetContainerByID(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetContainerByID(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int InsertLogTransactionType(int locationID, string TransactionCode, ref int ID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.InsertLocTransactionType(locationID, TransactionCode, ref ID, frm) ?? num;
	}

	public int DeleteLocTransactionType(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.DeleteFromLocTransactionType(ID, frm) ?? num;
	}

	public bool CheckLocationPutSuggestion(int stockPacktypeID, int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckLocationPutSuggestion(stockPacktypeID, ContainerID, frm) ?? flag;
	}

	public bool CheckLocationOnMove(int LocationID, int ContainerID, int StockPackTypeID, string TransactionCode, ref string ErrorMessage, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckLocationOnMove(LocationID, ContainerID, StockPackTypeID, TransactionCode, ref ErrorMessage, frm) ?? flag;
	}

	public bool CheckLocationPackType(ILVisionForm frm, int[] arrLocations, int ProductID, int containerUnitID, int packTypesUnitID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckLocationPackType(frm, arrLocations, ProductID, containerUnitID, packTypesUnitID) ?? flag;
	}

	public int MoveContainerFromDAFA(string sscc, int LocationID, string transactioncode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.MoveContainerFromDAFA(sscc, LocationID, transactioncode, frm) ?? num;
	}

	public int MoveContainerFromDAFA(string sscc, int LocationID, string transactioncode, ILVisionForm frm, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.MoveContainerFromDAFA(sscc, LocationID, transactioncode, frm, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public DataSet GetPendingTasksByHostID(int hostID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetPendingTasksByHostID(hostID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool ReleaseTask(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ReleaseTask(TaskID, frm) ?? flag;
	}

	public int RFGetTasksCount(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ILVisionForm frm, string ExtraWhere = null, string ExtraOrdery = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.RFGetTasksCount(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, frm, ExtraWhere, ExtraOrdery) ?? num;
	}

	public int RFGetTasksCountEX(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ILVisionForm frm, int LocationID = -1, string LocationSector = "", string LocationZone = "", int OrderTypeID = -1, int BuildingID = -1, ITaskListInfo TaskInfo = null, bool SearchTaskList = false, int LocationTypeID = -1, int ToLocationType = -1, string SSCC = null, int TaskListID = -1, int ToBuildingID = -1, string ToSectorCode = "", string ToLocationZone = "", int ToLocationID = -1, int TaskProductID = -1, string ExtraWhere = null, string TaskListReasonCode = null, string TaskListOriginalReasonCode = null, string ExtraOrderBy = null, int ToSSCC_Id = -1, bool bMergePickingTasks = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.RFGetTasksCountEX(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, frm, LocationID, LocationSector, LocationZone, OrderTypeID, BuildingID, TaskInfo, SearchTaskList, LocationTypeID, ToLocationType, SSCC, TaskListID, ToBuildingID, ToSectorCode, ToLocationZone, ToLocationID, TaskProductID, ExtraWhere, TaskListReasonCode, TaskListOriginalReasonCode, ExtraOrderBy, ToSSCC_Id, bMergePickingTasks) ?? num;
	}

	public int RFGetTasksCountAndSum(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ref decimal SumQuantities, ILVisionForm frm, string ExtraWhere = null, string ExtraOrdery = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.RFGetTasksCountAndSum(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, ref SumQuantities, frm, ExtraWhere, ExtraOrdery) ?? num;
	}

	public int RFGetTasksCountAndSumEX(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ref decimal SumQuantities, ILVisionForm frm, int LocationID = -1, string LocationSector = "", string LocationZone = "", int OrderTypeID = -1, int BuildingID = -1, ITaskListInfo TaskInfo = null, bool SearchTaskList = false, int LocationTypeID = -1, int ToLocationType = -1, string SSCC = null, int TaskListID = -1, int ToBuildingID = -1, string ToSectorCode = "", string ToLocationZone = "", int ToLocationID = -1, int TaskProductID = -1, string ExtraWhere = null, string TaskListReasonCode = null, string TaskListOriginalReasonCode = null, string ExtraOrderBy = null, int ToSSCC_Id = -1, bool bMergePickingTasks = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.RFGetTasksCountAndSumEX(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, ref SumQuantities, frm, LocationID, LocationSector, LocationZone, OrderTypeID, BuildingID, TaskInfo, SearchTaskList, LocationTypeID, ToLocationType, SSCC, TaskListID, ToBuildingID, ToSectorCode, ToLocationZone, ToLocationID, TaskProductID, ExtraWhere, TaskListReasonCode, TaskListOriginalReasonCode, ExtraOrderBy, ToSSCC_Id, bMergePickingTasks) ?? num;
	}

	public DataSet RFSearchTasksEx(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ILVisionForm frm, int LocationID = -1, string LocationSector = "", string LocationZone = "", int OrderTypeID = -1, int BuildingID = -1, ITaskListInfo TaskInfo = null, bool SearchTaskList = false, int LocationTypeID = -1, int ToLocationType = -1, string SSCC = null, int TaskListID = -1, int ToBuildingID = -1, string ToSectorCode = "", string ToLocationZone = "", int ToLocationID = -1, int TaskProductID = -1, string ExtraWhere = null, string TaskListReasonCode = null, string TaskListOriginalReasonCode = null, string ExtraOrderBy = null, int ToSSCC_Id = -1, bool bMergePickingTasks = false, SearchTaskParameters @params = null)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.RFSearchTasksEx(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, frm, LocationID, LocationSector, LocationZone, OrderTypeID, BuildingID, TaskInfo, SearchTaskList, LocationTypeID, ToLocationType, SSCC, TaskListID, ToBuildingID, ToSectorCode, ToLocationZone, ToLocationID, TaskProductID, ExtraWhere, TaskListReasonCode, TaskListOriginalReasonCode, ExtraOrderBy, ToSSCC_Id, bMergePickingTasks, @params);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RFSearchTasks(int UserID, string TransactionCode, string TaskListCreateDate, string TaskListCode, string TaskCreateDate, string TaskCode, string strExcludeTaskIDs, int DepositorID, int ClarkID, ref string[] AttrColumns, ILVisionForm frm, int LocationID = -1, string LocationSector = "", string LocationZone = "", int OrderTypeID = -1, int BuildingID = -1, ITaskListInfo TaskInfo = null, bool SearchTaskList = false, int LocationTypeID = -1, int ToLocationTypeID = -1, string SSCC = null, int TaskListID = -1, int ToBuildingID = -1, string ToSectorCode = "", string ToLocationZone = "", int ToLocationID = -1, int TaskProductID = -1, string ExtraWhere = null, string TaskListReasonCode = null, string TaskListOriginalReasonCode = null, string ExtraOrderBy = null, int ToSSCC_Id = -1, bool bMergePickingTasks = false)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.RFSearchTasks(UserID, TransactionCode, TaskListCreateDate, TaskListCode, TaskCreateDate, TaskCode, strExcludeTaskIDs, DepositorID, ClarkID, ref AttrColumns, frm, LocationID, LocationSector, LocationZone, OrderTypeID, BuildingID, TaskInfo, SearchTaskList, LocationTypeID, ToLocationTypeID, SSCC, TaskListID, ToBuildingID, ToSectorCode, ToLocationZone, ToLocationID, TaskProductID, ExtraWhere, TaskListReasonCode, TaskListOriginalReasonCode, ExtraOrderBy, ToSSCC_Id, bMergePickingTasks);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskStatus(int TaskID, int StatusID, int ActualUserID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskStatus(TaskID, StatusID, ActualUserID, frm) ?? num;
	}

	public int ReorderReplTask(int PickingTaskID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ReorderReplTask(PickingTaskID, frm) ?? num;
	}

	public bool UpdateTaskListStatus(DataSet dsTaskList, string RequestedStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskListStatus(dsTaskList, RequestedStatusCode, frm) ?? flag;
	}

	public void OpenTaskPriorityDatasets(ref DataSet dsTaskPriority, ref DataSet dsTaskPriorityLang, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.OpenTaskPriorityDatasets(ref dsTaskPriority, ref dsTaskPriorityLang, frm);
	}

	public int UpdateTaskPriorityDatasets(ref DataSet dsTaskPriority, ref DataSet dsTaskPriorityLang, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskPriorityDatasets(ref dsTaskPriority, ref dsTaskPriorityLang, frm) ?? num;
	}

	public DataSet OpenTaskTransactionType(ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskTransactionType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskTransactionType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskTransactionType(ref ds, frm) ?? num;
	}

	public int UpdateTransactionTypeScript(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTransactionTypeScript(ref ds, frm) ?? num;
	}

	public string OpenTransactionTypeScriptByID(ref int TransactionTypeID, ref DataSet dsTransactionTypeScript, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTransactionTypeScriptByID(ref TransactionTypeID, ref dsTransactionTypeScript, frm);
		}
		string result = default;
		return result;
	}

	public DataSet OpenTaskPriorityLang(ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPriorityLang(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskList(DataSet dsCretiria, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskList(dsCretiria, frm, ExtraFrom, ExtraFields, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskList(DataSet dsCretiria, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskList(dsCretiria, frm, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskList(DataSet dsCretiria, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskList(dsCretiria, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskListbyIDs(int[] TaskListIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskListByIDs(TaskListIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskByTaskListIDAndStatus(int TaskListID, string[] statusCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskByTaskListIDAndStatus(TaskListID, statusCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerOrder(int stockContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerOrder(stockContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerSSCC(int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenContainerSSCC(orderShipmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaskPrePack(ILVisionForm frm, ref DataSet dsContainers, ref DataSet dsTaskPrePack)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.UpdateTaskPrePack(frm, ref dsContainers, ref dsTaskPrePack) ?? num;
	}

	public DataSet OpenTaskPrePackEx(int TaskListID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPrePackEx(TaskListID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskPrePackEx(int[] TaskListIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPrePackEx(TaskListIDs, DepositorID, ref AttrColumns, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskPrePackEx(int[] TaskListIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, bool PrepackEntrireContainer)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPrePackEx(TaskListIDs, DepositorID, ref AttrColumns, frm, ExtraFields, ExtraFrom, ExtraWhere, PrepackEntrireContainer);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskPrePackEx(int[] TaskListIDs, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPrePackEx(TaskListIDs, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskPrePack(int TaskListID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPrePack(TaskListID, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public int MergeTaskLists(ILVisionForm frm, int[] IDs, [Optional][DefaultParameterValue(null)] ref string newTaskListCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.MergeTaskLists(frm, IDs, ref newTaskListCode) ?? num;
	}

	public DataSet OpenLogTaskList(string TaskList, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenLogTaskList(TaskList, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEXByTaskListID(int TaskListID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEXByTaskListID(TaskListID, DepositorID, ref AttrColumns, frm, ExtraFrom, ExtraFields, ExtraWhere);
		}
		stockTask = null;
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskEXByTaskListID(int TaskListID, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskEXByTaskListID(TaskListID, DepositorID, ref AttrColumns, frm);
		}
		stockTask = null;
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskByTaskListID(int TaskListID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskByTaskListID(TaskListID, frm);
		}
		stockTask = null;
		DataSet result = default;
		return result;
	}

	public string GetTaskPackTypesRatio(int TaskID, int ContainerID, double quantity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskPackTypesRatio(TaskID, ContainerID, quantity, frm);
		}
		string result = default;
		return result;
	}

	public string GetTaskTopPackTypeQty(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskTopPackTypeQty(TaskID, frm);
		}
		string result = default;
		return result;
	}

	public int CancelOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelOrderShipment(dsOrderShipments, dsOrderShipItems, frm) ?? num;
	}

	public int HardDeallocateOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.HardDeallocateOrderShipment(dsOrderShipments, dsOrderShipItems, frm) ?? num;
	}

	public int HardDeallocateOrderShipItem(DataSet dsOrderShipItems, ILVisionForm frm, double Quantity, DataSet dsSelectedOrderShipItemStock)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.HardDeallocateOrderShipItem(dsOrderShipItems, frm, Quantity, dsSelectedOrderShipItemStock) ?? num;
	}

	public int CancelOrderItems(int[] OrderItemsID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelOrderItems(OrderItemsID, frm) ?? num;
	}

	public int CancelUnPackedOrderShipItemStock(ILVisionForm frm, int[] OrderShipItemIDs, int UnsuitReasonID, int ReserveReasonID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelUnPackedOrderShipItemStock(frm, OrderShipItemIDs, UnsuitReasonID, ReserveReasonID) ?? num;
	}

	public int CancelUnPackedOrderShipItemStock(ILVisionForm frm, int[] OrderShipItemIDs, int UnsuitReasonID, int ReserveReasonID, List<int> OrderShipItemStockIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelUnPackedOrderShipItemStock(frm, OrderShipItemIDs, UnsuitReasonID, ReserveReasonID, OrderShipItemStockIDs) ?? num;
	}

	public int CancelOrderShipItem(DataSet dsOrderShipItems, ILVisionForm frm, double Quantity = -1.0, DataSet dsSelectedOrderShipItemStock = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelOrderShipItem(dsOrderShipItems, frm, Quantity, dsSelectedOrderShipItemStock) ?? num;
	}

	public int CancelOrderShipItem(int OrderShipItemID, ILVisionForm frm, double Quantity = -1.0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelOrderShipItem(OrderShipItemID, frm, Quantity) ?? num;
	}

	public bool GetWarehouseReplInfo(ILVisionForm frm, int[] StockPackTypeIDs, int StockContainerID, int[] OrderShipmentIDs, int[] OrderShipItemIDs, ref int LocationID, ref int LogisticUnitID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.GetWarehouseReplInfo(frm, StockPackTypeIDs, StockContainerID, OrderShipmentIDs, OrderShipItemIDs, ref LocationID, ref LogisticUnitID) ?? flag;
	}

	public int LoadOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(dsOrderShipments, dsOrderShipItems, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers) ?? num;
	}

	public int LoadOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(dsOrderShipments, dsOrderShipItems, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int WarehouseReplLocationID, bool CancelPendig)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(dsOrderShipments, dsOrderShipItems, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, WarehouseReplLocationID, CancelPendig) ?? num;
	}

	public int LoadOrderShipment(DataSet dsOrderShipments, DataSet dsOrderShipItems, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(dsOrderShipments, dsOrderShipItems, frm) ?? num;
	}

	public int LoadOrderShipment(int[] OrderShipmentIDs, int TruckID, bool CreateShipment, ref int ShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(OrderShipmentIDs, TruckID, CreateShipment, ref ShipmentID, frm) ?? num;
	}

	public int LoadOrderShipment(int[] OrderShipmentIDs, int TruckID, bool CreateShipment, ref int ShipmentID, ILVisionForm frm, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipment(OrderShipmentIDs, TruckID, CreateShipment, ref ShipmentID, frm, WarehouseReplLocationID) ?? num;
	}

	public int CloseShipment(ILVisionForm frm, int ShipmentID, int[] OrderShipmentIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CloseShipment(frm, ShipmentID, OrderShipmentIDs) ?? num;
	}

	public int LoadOrderShipmentPartial(int OrderShipmentID, int[] ContainerIDs, int TruckID, bool CreateShipment, ref int ShipmentID, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipmentPartial(OrderShipmentID, ContainerIDs, TruckID, CreateShipment, ref ShipmentID, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipmentPartial(int OrderShipmentID, int[] ContainerIDs, int TruckID, bool CreateShipment, ref int ShipmentID, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipmentPartial(OrderShipmentID, ContainerIDs, TruckID, CreateShipment, ref ShipmentID, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers) ?? num;
	}

	public int LoadOrderShipmentPartial(int OrderShipmentID, int[] ContainerIDs, int TruckID, bool CreateShipment, ref int ShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipmentPartial(OrderShipmentID, ContainerIDs, TruckID, CreateShipment, ref ShipmentID, frm) ?? num;
	}

	public DataSet GetStockTablesFromContainerID(int containerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetStockTablesFromContainerID(containerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetSSCCDataForLoading(int orderShipmentID, string SSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetSSCCDataForLoading(orderShipmentID, SSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet LoadSSCCsForOrderShipment(int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.LoadSSCCsForOrderShipment(orderShipmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int LoadOrderShipItemsWithContainer(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, DataSet dsSerialNumber, AlternateUnits pAlternate, int EntireContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithContainer(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, dsSerialNumber, pAlternate, EntireContainerID) ?? num;
	}

	public int LoadOrderShipItemsWithContainer(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, DataSet dsSerialNumber, AlternateUnits pAlternate, int EntireContainerID, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithContainer(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, dsSerialNumber, pAlternate, EntireContainerID, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipItemsWithStockPackType(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, DataSet dsSerialNumber, AlternateUnits pAlternate)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStockPackType(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, dsSerialNumber, pAlternate) ?? num;
	}

	public int LoadOrderShipItemsWithStockPackType(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, DataSet dsSerialNumber, AlternateUnits pAlternate, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStockPackType(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, dsSerialNumber, pAlternate, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipItemsWithStockPackTypeV2(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, DataSet dsSerialNumber, AlternateUnits pAlternate, int WarehouseReplLocationID, bool skipShipContainerCreation)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStockPackTypeV2(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, dsSerialNumber, pAlternate, WarehouseReplLocationID, skipShipContainerCreation) ?? num;
	}

	public int LoadOrderShipItemsWithStock(DataSet dsOrderShipStock, ILVisionForm frm, DataSet dsBondStockContainer = null, DataSet dsBondStock = null, DataSet dsBonStockPackType = null, int shipmentID = -1, int Duration = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStock(dsOrderShipStock, frm, dsBondStockContainer, dsBondStock, dsBonStockPackType, shipmentID, Duration) ?? num;
	}

	public int LoadOrderShipItemsWithStockEx(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, int WarehouseReplLocationID, bool SkipNotRemovedSNSCCCLog)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStockEx(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, WarehouseReplLocationID, SkipNotRemovedSNSCCCLog) ?? num;
	}

	public int LoadOrderShipItemsWithStockEx(DataSet dsOrderShipItemWithStock, ILVisionForm frm, DataSet dsBondStockContainer, DataSet dsStockBond, DataSet dsStockPackTypeBond, int shipmentID, int Duration, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItemsWithStockEx(dsOrderShipItemWithStock, frm, dsBondStockContainer, dsStockBond, dsStockPackTypeBond, shipmentID, Duration, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipItem(int OrderShipItemID, double Quantity, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItem(OrderShipItemID, Quantity, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers) ?? num;
	}

	public int LoadOrderShipItem(int OrderShipItemID, double Quantity, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPackTypeBond, DataSet dsSerialNumbers, int WarehouseReplLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItem(OrderShipItemID, Quantity, frm, dsStockBond, dsStockPackTypeBond, dsSerialNumbers, WarehouseReplLocationID) ?? num;
	}

	public int LoadOrderShipItem(int OrderShipItemID, double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.LoadOrderShipItem(OrderShipItemID, Quantity, frm) ?? num;
	}

	public DataSet OpenOperations(ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenOperations(frm);
		}
		DataSet result = default;
		return result;
	}

	public string GetClarkCretitia(int ClarkID, string[] arrUnitIDs, string[] arrForbitUnitIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetClarkCretiria(ClarkID, ref arrUnitIDs, ref arrForbitUnitIDs, frm);
		}
		string result = default;
		return result;
	}

	public int DeleteLocPutSuggestWithoutTask(int LocationID, int StockPackTypeID, double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteLocPutSuggestWithoutTask(LocationID, StockPackTypeID, Quantity, frm) ?? num;
	}

	public int DeleteLocPutSuggestWithoutTask(int LocationID, int StockID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteLocPutSuggestWithoutTask(LocationID, StockID, frm) ?? num;
	}

	public int DeleteLocPutSuggestByID(int ID, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteLocPutSuggestByID(ID, LocationID, frm) ?? num;
	}

	public int DeleteLocPutSuggestByIDs(int[] IDs, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteLocPutSuggestByIDs(IDs, LocationID, frm) ?? num;
	}

	public int DeleteLocPutSuggestByContainerIDs(int[] ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteLocPutSuggestByContainerIDs(ContainerIDs, frm) ?? num;
	}

	public DataSet OpenExpStockAttrValuesByStockID(int expStockID, ILVisionForm frm)
	{
		object oArgs = null;
		IExpStock expStock = (IExpStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.EXPSTOCK, ref oArgs);
		if (expStock != null)
		{
			return expStock.OpenExpStockAttrValuesByStockID(expStockID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenExpStockAttrValuesExByStockID(int expStockID, ILVisionForm frm)
	{
		object oArgs = null;
		IExpStock expStock = (IExpStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.EXPSTOCK, ref oArgs);
		if (expStock != null)
		{
			return expStock.OpenExpStockAttrValuesExByStockID(expStockID, frm);
		}
		expStock = null;
		DataSet result = default;
		return result;
	}

	public int RemoveStock(DataSet dsStock, DataSet dsStockContainer, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPacktypeBond)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveStock(dsStock, dsStockContainer, frm, dsStockBond, dsStockPacktypeBond) ?? num;
	}

	public int RemoveStock(DataSet dsStock, DataSet dsStockContainer, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveStock(dsStock, dsStockContainer, frm) ?? num;
	}

	public int RemoveStock(int StockPackTypeID, double RemoveQty, ILVisionForm frm, DataSet dsStockBond, DataSet dsStockPacktypeBond)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RemoveStock(StockPackTypeID, RemoveQty, frm, dsStockBond, dsStockPacktypeBond) ?? num;
	}

	public int PrintExpPaletLabelLED(int[] ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.PrintExpPaletLabelLED(ContainerID, frm) ?? num;
	}

	public int PrintPaletLabelLED(int[] ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.PrintPaletLabelLED(ContainerID, frm) ?? num;
	}

	public DataSet OpenStockContainerPrintLabel(int containerID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockContainerPrintLabel(containerID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenExpStockContainerPrintLabel(int containerID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenExpStockContainerPrintLabel(containerID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypePrintLabel(int StockPackTypeID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackTypePrintLabel(StockPackTypeID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenExpStockPackTypePrintLabel(int StockPackTypeID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenExpStockPackTypePrintLabel(StockPackTypeID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeStockByID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenStockPackTypeStockByID(StockPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockPackTypeStockByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenStockPackTypeStockByTaskID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskOrderSN(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskOrderSN(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskListOrderCustomer(int TaskListID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskListOrderCustomer(TaskListID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskOrder(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskOrder(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskOrderReceiver(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskOrderReceiver(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskOrderCustomer(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskOrderCustomer(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskOrderItemNotes(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskOrderItemNotes(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CreateReplenishmentLocationTasks(int[] PickingTaskIDs, int OrderTypeID, ref ILVisionForm frm)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		int num = default;
		return ((IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs))?.CreateReplenishmentLocationTasks(PickingTaskIDs, OrderTypeID, ref frm) ?? num;
	}

	public DataSet SuggestReplenishmentLocations(int locationID, ref string[] AttributeColumns, ref string[] AttributeShortColumns, ref ILVisionForm frm, int ProductID, bool bCheckThreshold)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.SuggestReplenishmentLocations(locationID, ref AttributeColumns, ref AttributeShortColumns, ref frm, ProductID, bCheckThreshold);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SuggestReplenishmentLocationsEx(int locationID, ref string[] AttributeColumns, ref string[] AttributeShortColumns, ref ILVisionForm frm, int ProductID, bool bCheckThreshold, bool bBreakContainer)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.SuggestReplenishmentLocationsEx(locationID, ref AttributeColumns, ref AttributeShortColumns, ref frm, ProductID, bCheckThreshold, bBreakContainer);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SuggestReplenishmentLocations(DataSet dsCriteriaLocation, string Identity, int depositorID, ILVisionForm frm, int OrderTypeID = -1, int ProductID = -1)
	{
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.SuggestReplenishmentLocations(dsCriteriaLocation, Identity, depositorID, frm, OrderTypeID, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SuggestReplenishmentLocations(int locationID, ref string[] AttributeColumns, ref string[] AttributeShortColumns, ILVisionForm frm)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.SuggestReplenishmentLocations(locationID, ref AttributeColumns, ref AttributeShortColumns, ref frm);
		}
		DataSet result = default;
		return result;
	}

	public int[] GetSuggestReplenishmentLocations(string SectorCode, string Zone, string Building, ref ILVisionForm frm, int productID)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.GetSuggestReplenishmentLocations(SectorCode, Zone, Building, ref frm, productID);
		}
		int[] result = default;
		return result;
	}

	public int[] GetSuggestReplenishmentLocations(string SectorCode, string Zone, string Building, ILVisionForm frm)
	{
		ILVisionForm frm2 = frm;
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm2, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.GetSuggestReplenishmentLocations(SectorCode, Zone, Building, ref frm);
		}
		int[] result = default;
		return result;
	}

	public DataSet SearchLocationThresHoldReport(DataSet dsCriteriaLocation, string Identity, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.SearchLocationThresHoldReport(dsCriteriaLocation, Identity, DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetSuggestReplPTLLocations(string[] arrAddresses, ILVisionForm frm)
	{
		object oArgs = null;
		IReplenishment replenishment = (IReplenishment)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (replenishment != null)
		{
			return replenishment.GetSuggestReplPTLLocations(arrAddresses, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetProductStockSumQuantity(int productID, int itemUnitID, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref string[] attrColumns, int depositorID = -1)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetProductStockSumQuantity(productID, itemUnitID, frm, ref attrColumns, depositorID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetProductStockQuantity(int productID, int DepositorID, int BuildingID, string SectorCode, int ItemUnitID, ILVisionForm frm, DataSet dsCriteria, ref string[] AttrColumns)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetProductStockQuantity(productID, DepositorID, BuildingID, SectorCode, ItemUnitID, frm, dsCriteria, ref AttrColumns);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetProductStockQuantity(int productID, int DepositorID, int BuildingID, string SectorCode, int ItemUnitID, ILVisionForm frm, DataSet dsCriteria)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetProductStockQuantity(productID, DepositorID, BuildingID, SectorCode, ItemUnitID, frm, dsCriteria);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CalculateStockAlternateUnits(int stockID, int StockPackTypeID, double quantity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.CalculateStockAlternateUnits(stockID, StockPackTypeID, quantity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockProductAttributesValuesQuantity(DataSet dsCriteria, DataSet dsCriteriaHaving, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchStockProductAttributesValuesQuantity(dsCriteria, dsCriteriaHaving, frm);
		}
		DataSet result = default;
		return result;
	}

	public double GetTotalStockQuantity(int productID, int itemUnitID, DataSet dsCriteria, ILVisionForm frm)
	{
		object oArgs = null;
		double num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.GetTotalStockQuantity(productID, itemUnitID, dsCriteria, frm) ?? num;
	}

	public DataSet OpenStockPackType(int ProductID, int ItemUnitID, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockPackType(ProductID, ItemUnitID, LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAllStockPackTypeByLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenAllStockPackTypeByLocationID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int InsertStock(ILVisionForm args, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, string transactionCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCK, ref oArgs))?.InsertStock(args, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, transactionCode) ?? num;
	}

	public int UpdateCheckedContainerDatasets(ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttributesValues, ref DataSet dsStockAttributesValuesEx, string transactionCode, ILVisionForm frm, bool CheckOrderShipItemStock = true, bool UpdateInventory = true)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateCheckedContainerDatasets(ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttributesValues, ref dsStockAttributesValuesEx, transactionCode, frm, CheckOrderShipItemStock, UpdateInventory) ?? num;
	}

	public DataSet OpenShipmentTaskQuantityByTaskListID(int TaskListID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenShipmentTaskQuantityByTaskListID(TaskListID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskOrderShipItem(bool ShowOutOfStock, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskOrderShipItem(ShowOutOfStock, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskOrderShipItem(DataSet dsCriteria, string Identity, bool ShowOutOfStock, ILVisionForm frm, string OrderIDs = "")
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskOrderShipItem(dsCriteria, Identity, ShowOutOfStock, frm, OrderIDs);
		}
		DataSet result = default;
		return result;
	}

	public int DeleteTaskBytaskListID(int TaskListID, ILVisionForm frm, int CancelOrderLED = 0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.DeleteTaskBytaskListID(TaskListID, frm, CancelOrderLED) ?? num;
	}

	public DataSet SearchInventoryEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string[] fields, Paging pageInfo)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchInventoryEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, fields, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchInventoryEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string[] fields)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchInventoryEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, fields);
		}
		DataSet result = default;
		return result;
	}

	public int RebuildInventory(int DepositorID, int[] ProductIDs, bool RebuiltDiff, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RebuildInventory(DepositorID, ProductIDs, RebuiltDiff, frm) ?? num;
	}

	public int[] GetInvStockDiffProductIDs(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetInvStockDiffProductIDs(DepositorID, frm);
		}
		int[] result = default;
		return result;
	}

	public int UpdateStockFailedFromCount(int planID, ref int CountID, ILVisionForm frm, int[] arrProductIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockFailedFromCount(planID, ref CountID, frm, arrProductIDs) ?? num;
	}

	public int UpdateStockFromCount(int PlanID, ref int CountID, ILVisionForm frm, int[] arrProductIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockFromCount(PlanID, ref CountID, frm, arrProductIDs) ?? num;
	}

	public int UpdateStockFailedFromCount(int planID, ref int CountID, ILVisionForm frm, int[] arrProductIDs, bool StopOnError)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockFailedFromCount(planID, ref CountID, frm, arrProductIDs, StopOnError) ?? num;
	}

	public int UpdateStockFromCount(int PlanID, ref int CountID, ILVisionForm frm, int[] arrProductIDs, bool StopOnError)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateStockFromCount(PlanID, ref CountID, frm, arrProductIDs, StopOnError) ?? num;
	}

	public DataSet OpenTaskPackType(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPackType(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaskPackTypeDescr(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskPackTypeDescr(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int ReserveReleaseContainer(int[] StockPackTypeIDs, bool Reserve, bool Release, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.ReserveReleaseContainer(StockPackTypeIDs, Reserve, Release, frm) ?? num;
	}

	public DataSet OpenTaskListMonitorByTaskListIDs(string TaskListIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskListMonitorByTaskListIDs(TaskListIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskListMonitor(DataSet dsCretiria, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskListMonitor(dsCretiria, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskMonitor(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, string ExtraFields, string ExtraFrom, string ExtraWhere, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskMonitor(dsCriteria, Identity, DepositorID, ref AttrColumns, ExtraFields, ExtraFrom, ExtraWhere, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTaskMonitor(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.SearchTaskMonitor(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CountBuildingPendingTasks(int BuildingID, string TransactionCode, ILVisionForm frm, bool CountDestinationBuilding = false)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CountBuildingPendingTasks(BuildingID, TransactionCode, frm, CountDestinationBuilding) ?? num;
	}

	public bool IsStockReservedForOrder(int DepositorID, int ContainerID, int StockPackTypeID, string TransactionCode, double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsStockReservedForOrder(DepositorID, ContainerID, StockPackTypeID, TransactionCode, Quantity, frm) ?? flag;
	}

	public bool IsStockReserved(int ContainerID, int StockID, int StockPackTypeID, string TransactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsStockReserved(ContainerID, StockID, StockPackTypeID, TransactionCode, frm) ?? flag;
	}

	public DataSet GetStockAttributesValues(ILVisionForm frm, int stockID, int productid = -1)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetStockAttributesValues(frm, stockID, productid);
		}
		DataSet result = default;
		return result;
	}

	public int PickLoadPlanContainer(int OrderShipItemID, DataSet dsSSCCInfo, string ToLocationCode, int ToLocationID, ref DataSet dsAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PickLoadPlanContainer(OrderShipItemID, dsSSCCInfo, ToLocationCode, ToLocationID, ref dsAnalysis, frm) ?? num;
	}

	public bool PTLSearchTasks(ref string TaskListCode, ref string TaskListCreateDate, ref int TaskListID, ref IPTLInfo[] PTLInfo, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.PTLSearchTasks(ref TaskListCode, ref TaskListCreateDate, ref TaskListID, ref PTLInfo, frm) ?? flag;
	}

	public DataSet PTLSearchStock(ref string[] arrAddresses, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.PTLSearchStock(arrAddresses, frm);
		}
		DataSet result = default;
		return result;
	}

	public int ExecuteTask(int TaskID, double TaskQuantity, ref DataRow TaskRow, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ExecuteTask(TaskID, TaskQuantity, ref TaskRow, frm) ?? num;
	}

	public DataSet OpenTaskDendencyInfoByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.OpenTaskDependencyInfoByTaskID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetTaskListCodesForExecute(string TransactionTypeCode, ILVisionForm frm, bool OnlyPending = false, string ExtraWhere = null)
	{
		object oArgs = null;
		IStockTask stockTask = (IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs);
		if (stockTask != null)
		{
			return stockTask.GetTaskListCodesForExecute(TransactionTypeCode, frm, OnlyPending, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public string GetStockReserveReasonByID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetStockReserveReasonByID(StockPackTypeID, frm);
		}
		string result = default;
		return result;
	}

	public string GetStockUnsuitabilityByID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetStockUnsuitabilityByID(StockPackTypeID, frm);
		}
		string result = default;
		return result;
	}

	public bool FreePartialPickRest(int TaskID, ILVisionForm Args)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(Args, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.FreePartialPickRest(TaskID, Args) ?? flag;
	}

	public int CancelTaskListOrder(int TaskListID, ILVisionForm frm, string TransactionTypeCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CancelTaskListOrder(TaskListID, frm, TransactionTypeCode) ?? num;
	}

	public int CancelTaskOrder(int TaskID, ILVisionForm frm, string TransactionTypeCode)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CancelTaskOrder(TaskID, frm, TransactionTypeCode) ?? num;
	}

	public DataSet LoadContainerByPLanID(int LoadPlanID, string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.LoadContainerByPLanID(LoadPlanID, strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public void OpenStockDatasetsByStockPackTypeID(int StockPackTypeID, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttrValues, ref DataSet dsStockAttrValuesEx, ILVisionForm frm)
	{
		object oArgs = null;
		((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.OpenStockDatasetsByStockPackTypeID(StockPackTypeID, ref dsStock, ref dsStockPackType, ref dsStockAttrValues, ref dsStockAttrValuesEx, frm);
	}

	public void OpenStockDatasetsByContainerID(int ContainerID, ref DataSet dsStockContainer, ref DataSet dsStock, ref DataSet dsStockPackType, ref DataSet dsStockAttrValues, ref DataSet dsStockAttrValuesEx, ILVisionForm frm)
	{
		object oArgs = null;
		((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.OpenStockDatasetsByContainerID(ContainerID, ref dsStockContainer, ref dsStock, ref dsStockPackType, ref dsStockAttrValues, ref dsStockAttrValuesEx, frm);
	}

	public int PackMultipleOrderShipItems(ILVisionForm frm, DataSet dsSelectedOrderShipItems, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration = -1, DataSet dsSerialNumber = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItems(frm, dsSelectedOrderShipItems, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, dsSerialNumber) ?? num;
	}

	public int PackMultipleOrderShipItems(ILVisionForm Args, DataSet dsSelectedOrderShipItems, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration, DataSet dsSerialNumber, decimal PackingDeadWeight, string ParentSSCC, int ParentUnitID, int ParentContainerID, decimal ParentDeadWeight)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(Args, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		return stockPicking.PackMultipleOrderShipItems(Args, dsSelectedOrderShipItems, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, dsSerialNumber, PackingDeadWeight, ParentSSCC, ParentUnitID, ParentContainerID, ParentDeadWeight);
	}

	public int PackMultipleOrderShipItems(ILVisionForm frm, DataSet dsSelectedOrderShipItems, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration, DataSet dsSerialNumber, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItems(frm, dsSelectedOrderShipItems, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, dsSerialNumber, PackingDeadWeight) ?? num;
	}

	public int PackOrderShipItemsEx(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight, double GrossWeight, double Volume, int WeightUnitID, int VolumeUnitID, string SSCC, int SelectPackUnit, int LengthUnitID, double Width, double Height, double Length, int[] FromStockPackTypeIDs, int[] FromContainerIDs)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItemsEx(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, SSCC, SelectPackUnit, LengthUnitID, Width, Height, Length, FromStockPackTypeIDs, FromContainerIDs) ?? num;
	}

	public int PackMultipleOrderShipItemsEx(ILVisionForm frm, DataSet dsSelectedOrderShipItems, int[] arrOrderShipItemsIDs, double dPackQuantitySU, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration, int[] OrderShipItemIDs, int[] FromStockPackTypeIDs, int[] FromContainerIDs, DataSet dsSerialNumber)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItemsEx(frm, dsSelectedOrderShipItems, arrOrderShipItemsIDs, dPackQuantitySU, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, OrderShipItemIDs, FromStockPackTypeIDs, FromContainerIDs, dsSerialNumber) ?? num;
	}

	public int PackMultipleOrderShipItemsEx(ILVisionForm frm, DataSet dsSelectedOrderShipItems, int[] arrOrderShipItemsIDs, double dPackQuantitySU, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration, int[] OrderShipItemIDs, int[] FromStockPackTypeIDs, int[] FromContainerIDs, DataSet dsSerialNumber, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItemsEx(frm, dsSelectedOrderShipItems, arrOrderShipItemsIDs, dPackQuantitySU, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, OrderShipItemIDs, FromStockPackTypeIDs, FromContainerIDs, dsSerialNumber, PackingDeadWeight) ?? num;
	}

	public int PackMultipleOrderShipItemsEx(ILVisionForm frm, DataSet dsSelectedOrderShipItems, int[] arrOrderShipItemsIDs, double dPackQuantitySU, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration, int[] OrderShipItemIDs, int[] FromStockPackTypeIDs, int[] FromContainerIDs, DataSet dsSerialNumber, decimal PackingDeadWeight, string ParentSSCC, int ParentUnitID, int ParentContainerID, decimal ParentDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItemsEx(frm, dsSelectedOrderShipItems, arrOrderShipItemsIDs, dPackQuantitySU, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, OrderShipItemIDs, FromStockPackTypeIDs, FromContainerIDs, dsSerialNumber, PackingDeadWeight, ParentSSCC, ParentUnitID, ParentContainerID, ParentDeadWeight) ?? num;
	}

	public int PackMultipleOrderShipItems(ILVisionForm frm, int[] arrOrderShipItemsIDs, double dPackQuantitySU, ref string SSCC, int UnitID, int PackingLocation, ref int TargetContainerID, int Duration = -1, int[] OrderShipItemIDs = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackMultipleOrderShipItems(frm, arrOrderShipItemsIDs, dPackQuantitySU, ref SSCC, UnitID, PackingLocation, ref TargetContainerID, Duration, OrderShipItemIDs) ?? num;
	}

	public int PackOrderShipItemsNew(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight, double GrossWeight, double Volume, int WeightUnitID, int VolumeUnitID, int LengthUnitID, double Width, double Height, double Length, string SSCC, int SelectPackUnit)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItemsNew(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, LengthUnitID, Width, Height, Length, SSCC, SelectPackUnit) ?? num;
	}

	public int PackOrderShipItemsNew(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight, double GrossWeight, double Volume, int WeightUnitID, int VolumeUnitID, int LengthUnitID, double Width, double Height, double Length, string SSCC, int SelectPackUnit, ref string ExternalContainerSSCC, int ExternalContainerUnitID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItemsNew(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, LengthUnitID, Width, Height, Length, SSCC, SelectPackUnit, ref ExternalContainerSSCC, ExternalContainerUnitID) ?? num;
	}

	public int PackOrderShipItemsNew(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight, double GrossWeight, double Volume, int WeightUnitID, int VolumeUnitID, int LengthUnitID, double Width, double Height, double Length, string SSCC, int SelectPackUnit, ref string ExternalContainerSSCC, int ExternalContainerUnitID, decimal PackingDeadWeight)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItemsNew(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, LengthUnitID, Width, Height, Length, SSCC, SelectPackUnit, ref ExternalContainerSSCC, ExternalContainerUnitID, PackingDeadWeight) ?? num;
	}

	public int PackOrderShipItemsNew(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight, double GrossWeight, double Volume, int WeightUnitID, int VolumeUnitID, int LengthUnitID, double Width, double Height, double Length, string SSCC, int SelectPackUnit, ref string ExternalContainerSSCC, int ExternalContainerUnitID, decimal PackingDeadWeight, int duration)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItemsNew(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, LengthUnitID, Width, Height, Length, SSCC, SelectPackUnit, ref ExternalContainerSSCC, ExternalContainerUnitID, PackingDeadWeight, duration) ?? num;
	}

	public int PackOrderShipItems(DataSet dsOrderShipItems, int PackUnitID, bool isMultipleBillingPack, int PackTotal, int PackLocationID, ref int ShipContainerID, ILVisionForm frm, double NetWeight = 0.0, double GrossWeight = 0.0, double Volume = 0.0, int WeightUnitID = 0, int VolumeUnitID = 0, string SSCC = null, int SelectPackUnit = 0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipItems(dsOrderShipItems, PackUnitID, isMultipleBillingPack, PackTotal, PackLocationID, ref ShipContainerID, frm, NetWeight, GrossWeight, Volume, WeightUnitID, VolumeUnitID, SSCC, SelectPackUnit) ?? num;
	}

	public int PackOrderShipment(int OrderShipItemStockID, int OrderShipmentID, double Quantity, ref int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.PackOrderShipment(OrderShipItemStockID, OrderShipmentID, Quantity, ref ShipContainerID, frm) ?? num;
	}

	public int TestPackOrderShipItems(int PackUnitID, ref string strInfo, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.TestPackOrderShipItems(PackUnitID, ref strInfo, frm) ?? num;
	}

	public DataSet OpenShipContainerInfo(string SSCC, int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenShipContainerInfo(SSCC, OrderShipmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int DeleteShipContainer(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.DeleteShipContainer(ShipContainerID, frm) ?? num;
	}

	public int DeleteShipContainer(int ShipContainerID, ILVisionForm frm, bool childOnly)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.DeleteShipContainer(ShipContainerID, frm, childOnly) ?? num;
	}

	public int UnPackStock(int StockPackTypeID, decimal Quantity, bool bCancelOrder, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		return stockPicking.UnPackStock(StockPackTypeID, Quantity, bCancelOrder, frm);
	}

	public int UnPackStock(int StockPackTypeID, decimal Quantity, bool bCancelOrder, ILVisionForm frm, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		return stockPicking.UnPackStock(StockPackTypeID, Quantity, bCancelOrder, frm, dsSerialNumbers);
	}

	public int UnPackOrderShipItemStock(int ShipContainerID, DataSet dsQuantities, bool bCancelOrder, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		return stockPicking.UnPackOrderShipItemStock(ShipContainerID, dsQuantities, bCancelOrder, frm);
	}

	public int CompletePicking(int OrderShipItemID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CompletePicking(OrderShipItemID, frm) ?? num;
	}

	public int CompletePicking(int[] OrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CompletePicking(OrderShipItemIDs, frm) ?? num;
	}

	public DataSet SearchShipStockEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchShipStockEX(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchShipStockFull(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchShipStockFull(dsCriteria, Identity, DepositorID, ref AttrColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchShipStockFull(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, string extrafields, string extrafrom, string extrawhere)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchShipStockFull(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, extrafields, extrafrom, extrawhere);
		}
		DataSet result = default;
		return result;
	}

	public void GetShipStock(int OrderShipmentID, int ShipContainerID, int ShipStockID, ref DataSet dsShipStockContainer, ref DataSet dsShipStock, ref DataSet dsShipStockPackType, ref DataSet dsShipStockAttr, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.GetShipStock(OrderShipmentID, ShipContainerID, ShipStockID, ref dsShipStockContainer, ref dsShipStock, ref dsShipStockPackType, ref dsShipStockAttr, frm);
	}

	public int UnLoadPacks(int[] ShipContainerIDs, int ShipStockID, int LocationID, ILVisionForm frm, DataSet[] dsStockBond, DataSet[] dsStockPackTypeBond)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.UnLoadPacks(ShipContainerIDs, ShipStockID, LocationID, frm, dsStockBond, dsStockPackTypeBond) ?? num;
	}

	public int UnLoadPack(int ShipContainerID, int ShipStockID, int LocationID, ILVisionForm frm, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.UnLoadPack(ShipContainerID, ShipStockID, LocationID, frm, dsStockBond, dsStockPackTypeBond) ?? num;
	}

	public int UnLoadOrderShipment(Dictionary<int, Tuple<DataSet, DataSet>> info, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.UnLoadOrderShipment(info, LocationID, frm) ?? num;
	}

	public int UnLoadOrderShipment(int OrderShipmentID, int LocationID, ILVisionForm frm, DataSet dsStockBond = null, DataSet dsStockPackTypeBond = null)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.UnLoadOrderShipment(OrderShipmentID, LocationID, frm, dsStockBond, dsStockPackTypeBond) ?? num;
	}

	public int DeleteShipStock(int ShipContainerID, int ShipStockID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.DeleteShipStock(ShipContainerID, ShipStockID, frm) ?? num;
	}

	public void OpenShipStockDatasetsByShipContainerCode(string ShipContainerCode, ref DataSet dsShipContainer, ref DataSet dsShipStock, ref DataSet dsShipStockPackType, ref DataSet dsShiStockAttrValues, ref DataSet dsShipStockAttrValuesEx, ref int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.OpenShipStockDatasetsByShipContainerCode(ShipContainerCode, ref dsShipContainer, ref dsShipStock, ref dsShipStockPackType, ref dsShiStockAttrValues, ref dsShipStockAttrValuesEx, ref ReturnID, frm);
	}

	public void GetOrderShipItemStockInfo(int OrderShipItemID, ref string CUItemUnitShort, ref double CUQuantity, ref double CUQuantityFree, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.GetOrderShipItemStockInfo(OrderShipItemID, ref CUItemUnitShort, ref CUQuantity, ref CUQuantityFree, frm);
	}

	public DataSet OpenOrderShipItemStockbyStockID(int StockID, ILVisionForm frm, int StockPackTypeID = -1)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockbyStockID(StockID, frm, StockPackTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemStockByContainerID(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockbyContainerID(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemStockByTaskID(int TaskID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.OpenOrderShipItemStockbyTaskID(TaskID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int DeleteStockAllocation(int ContainerID, int StockPackTypeID, int CancelOrderLED, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.DeleteStockAllocation(ContainerID, StockPackTypeID, CancelOrderLED, frm) ?? num;
	}

	public int UpdateShipContainer(DataSet dsShipContainer, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.UpdateShipContainer(dsShipContainer, frm) ?? num;
	}

	public DataSet OpenShipContainerByStockConatinerID(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenShipContainerByStockConatinerID(ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenShipContainerbyOrderShipmentID(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenShipContainerbyOrderShipmentID(OrderShipmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool GetContainerTaskItemUnitAndQuantity(int ContainerID, ref int ItemUnitID, ref double Quantity, ILVisionForm frm, ref int StockPacktypeID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.GetContainerTaskItemUnitAndQuantity(ContainerID, ref ItemUnitID, ref Quantity, frm, ref StockPacktypeID) ?? flag;
	}

	public bool GetContainerTaskItemUnitAndQuantity(int ContainerID, ref int ItemUnitID, ref double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.GetContainerTaskItemUnitAndQuantity(ContainerID, ref ItemUnitID, ref Quantity, frm) ?? flag;
	}

	public DataSet GetStockPackTypeQtys(int StockPackTypeID, int StockID, double Quantity, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetStockPackTypeQtys(StockPackTypeID, StockID, Quantity, frm);
		}
		DataSet result = default;
		return result;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking, int Duration)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking, Duration) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking, int Duration, int MoveToLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking, Duration, MoveToLocationID) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking, int Duration, int MoveToLocationID, bool breakContainer)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking, Duration, MoveToLocationID, breakContainer) ?? num;
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking, int Duration, int MoveToLocationID, bool breakContainer, bool UseContainerAsNewTaskDestination)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		return stock.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking, Duration, MoveToLocationID, breakContainer, UseContainerAsNewTaskDestination);
	}

	public int SplitStock(int StockPackTypeID, double Quantity, int UnsuitReasonID, int ReserveReasonID, DataSet dsStockAttributesValues, DataSet dsStockAttributesValuesEx, ILVisionForm frm, AlternateUnits AlternateUnit, string AdjustmentReasonCode, string AdjustmentReasonDescription, bool bUncommitOrder, bool bCreateNewPicking, int Duration, int MoveToLocationID, bool breakContainer, bool UseContainerAsNewTaskDestination, Action<IDbConnection, IDbTransaction> beforeCommit)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		return stock.SplitStock(StockPackTypeID, Quantity, UnsuitReasonID, ReserveReasonID, dsStockAttributesValues, dsStockAttributesValuesEx, frm, AlternateUnit, AdjustmentReasonCode, AdjustmentReasonDescription, bUncommitOrder, bCreateNewPicking, Duration, MoveToLocationID, breakContainer, UseContainerAsNewTaskDestination, beforeCommit);
	}

	public DataSet OpenStockSearchInfoAllByStockPackTypeID(int StockPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenStockSearchInfoAllByStockPackTypeID(StockPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int ChangePickTaskStockPackTypeID(DataRow TaskRow, int StockPackTypeID, double sptQuantityFree, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangePickTaskStockPackTypeID(TaskRow, StockPackTypeID, sptQuantityFree, frm) ?? num;
	}

	public int ChangeTaskItemUnit(int TaskID, int TaskItemUnitID, decimal TaskQuantity, bool CheckOrderUnit, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.ChangeTaskItemUnit(TaskID, TaskItemUnitID, TaskQuantity, CheckOrderUnit, frm) ?? num;
	}

	public int CheckChangePickTaskStockPackTypeID(DataRow TaskRow, int StockPackTypeID, double sptQuantityFree, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockTask)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKTASK, ref oArgs))?.CheckChangePickTaskStockPackTypeID(TaskRow, StockPackTypeID, sptQuantityFree, frm) ?? num;
	}

	public int SuggestReplenishmentTaskLocations(int ProductID, double Quantity, int StockPackTypeID, int ContainerID, int ItemUnitID, ref string LocationCode, ref DataSet dsAllTasks, ILVisionForm frm, int ReplAlgorithmID)
	{
		object oArgs = null;
		int num = default;
		return ((IReplenishment)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SuggestReplenishmentTaskLocations(ProductID, Quantity, StockPackTypeID, ContainerID, ItemUnitID, ref LocationCode, ref dsAllTasks, frm, ReplAlgorithmID) ?? num;
	}

	public int SuggestReplenishmentTaskLocations(int ProductID, double Quantity, int StockPackTypeID, int ContainerID, int ItemUnitID, ref string LocationCode, ref DataSet dsAllTasks, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IReplenishment)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.SuggestReplenishmentTaskLocations(ProductID, Quantity, StockPackTypeID, ContainerID, ItemUnitID, ref LocationCode, ref dsAllTasks, frm) ?? num;
	}

	public DataSet SearchLogStockCU(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false)
	{
		object oArgs = null;
		ILogStock logStock = (ILogStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK_LOG, ref oArgs);
		if (logStock != null)
		{
			return logStock.SearchLogStockCU(dsCriteria, Identity, DepositorID, ref AttrColumns, frm, DisplayAlternate);
		}
		DataSet result = default;
		return result;
	}

	public string GetStockPackTypesRatio(int StockPackTypeID, int ContainerID, double quantity, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetStockPackTypesRatio(StockPackTypeID, ContainerID, quantity, frm);
		}
		string result = default;
		return result;
	}

	public DataSet GetProductStockCUQuantity(int productID, DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetProductStockCUQuantity(productID, dsAttr, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockCUQuantityByProductIDs(string productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenStockCUQuantityByProductIDs(productIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CheckOrderShipGroupItem(int OrderGroupID, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref string UpdatedStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipGroupItem(OrderGroupID, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, frm) ?? num;
	}

	public int CalculateOrderShipmentStatus(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CalculateOrderShipmentStatus(OrderShipmentID, frm) ?? num;
	}

	public int CheckOrderShipItem(int OrderShipmentID, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref string UpdatedStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipItem(OrderShipmentID, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, frm) ?? num;
	}

	public int CheckOrderShipItemEx(int OrderShipmentID, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref string UpdatedStatusCode, AlternateUnits AlternateUnit, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipItemEx(OrderShipmentID, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, AlternateUnit, frm) ?? num;
	}

	public int CheckOrderShipItemNew(List<int> OrderShipmentIDs, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref Dictionary<int, string> UpdatedStatusCode, AlternateUnits AlternateUnit, int FromContainerID, ILVisionForm frm, Action<IDbConnection, IDbTransaction, int> beforeCommit)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipItemNew(OrderShipmentIDs, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, AlternateUnit, FromContainerID, frm, beforeCommit) ?? num;
	}

	public int CheckOrderShipItemEx(int OrderShipmentID, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref string UpdatedStatusCode, AlternateUnits AlternateUnit, ILVisionForm frm, Action<IDbConnection, IDbTransaction, int> beforeCommit)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipItemEx(OrderShipmentID, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, AlternateUnit, frm, beforeCommit) ?? num;
	}

	public int CheckOrderShipItemEx(List<int> OrderShipmentIDs, int ProductID, int ItemUnitID, DataSet ProductStockAttributes, double Quantity, ref Dictionary<int, string> UpdatedStatusCode, AlternateUnits AlternateUnit, int FromContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CheckOrderShipItemEx(OrderShipmentIDs, ProductID, ItemUnitID, ProductStockAttributes, Quantity, ref UpdatedStatusCode, AlternateUnit, FromContainerID, frm) ?? num;
	}

	public int CancelUnCheckedOrderShipItems(ILVisionForm frm, int OrderShipmentID, bool cancel, int UnsuitReasonID, int ReserveReasonID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelUnCheckedOrderShipItems(frm, OrderShipmentID, cancel, UnsuitReasonID, ReserveReasonID) ?? num;
	}

	public int CancelUnCheckedOrderShipItems(ILVisionForm frm, List<int> OrderShipmentIDs, bool cancel, int UnsuitReasonID, int ReserveReasonID, bool UnPackDeallocatedStock)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelUnCheckedOrderShipItems(frm, OrderShipmentIDs, cancel, UnsuitReasonID, ReserveReasonID, UnPackDeallocatedStock) ?? num;
	}

	public int CancelPendingOrderShipment(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.CancelPendingOrderShipment(OrderShipmentID, frm) ?? num;
	}

	public DataSet InitProductBondFromOrderShipItems(int OrderShipmentID, int[] ContainerIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.InitProductBondFromOrderShipItems(OrderShipmentID, ContainerIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InitProductBondFromOrderShipItems(DataSet dsOrderShipItems, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.InitProductBondFromOrderShipItems(dsOrderShipItems, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetSSCCsFromLocationAndOrder(string[] LocationIDs, ILVisionForm frm, [Optional][DateTimeConstant(0L)] DateTime orderShipmentDate, string OrderTypeCode = "")
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetSSCCsFromLocationAndOrder(LocationIDs, frm, orderShipmentDate, OrderTypeCode);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemStock(int DepositorID, int productid, DataSet dsOrderShipItem, ref string[] AttrColumns, ILVisionForm frm, bool DisplayAlternate = false)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenOrderShipItemStock(DepositorID, productid, dsOrderShipItem, ref AttrColumns, frm, DisplayAlternate);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchAUEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, int TransactionTypeID, ILVisionForm frm, string[] fields = null, bool DisplayAlternate = false, DynamicAttributesInfo DynAttributes = null, string Table = "V_StockAU", bool SupplierInfo = false)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.SearchAUEX(dsCriteria, Identity, DepositorID, ref AttrColumns, TransactionTypeID, frm, fields, DisplayAlternate, DynAttributes, Table, SupplierInfo);
		}
		DataSet result = default;
		return result;
	}

	public bool IsContainerInMixedOrderPacks5(int TaskListID, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks5(TaskListID, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks4(int GroupShipItemID, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks4(GroupShipItemID, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks4(List<int> GroupShipItemID, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks4(GroupShipItemID, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks(int OrderShipItemID, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks(OrderShipItemID, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks(List<int> OrderShipItemID, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks(OrderShipItemID, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks2(int[] OrderShipmentIDs, string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks2(OrderShipmentIDs, sscc, frm) ?? flag;
	}

	public bool IsContainerInMixedOrderPacks3(int[] OrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.IsContainerInMixedOrderPacks3(OrderShipItemIDs, frm) ?? flag;
	}

	public DataSet OpenShipContainerByLocationID(int LocationID, string OrderShipmentsIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenShipContainerByLocationID(LocationID, OrderShipmentsIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchOrderShipment_Packing(string fields, int LocationID, string[] otherwhere, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchOrderShipment_Packing(fields, LocationID, otherwhere, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCustomerOrderShipment(string customer, string shipment, string shipdate, int LocationID, string[] otherwhere, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchCustomerOrderShipment(customer, shipment, shipdate, LocationID, otherwhere, frm);
		}
		DataSet result = default;
		return result;
	}

	public int[] SearchOrderShipmentIDs(string customer, string shipment, string shipdate, int LocationID, string[] otherwhere, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.SearchOrderShipmentIDs(customer, shipment, shipdate, LocationID, otherwhere, frm);
		}
		int[] result = default;
		return result;
	}

	public DataSet GetOrderShipmentProducts(int[] orderShipmentIDs, int LocationID, ILVisionForm frm, string fields, string From, string Where, string OrderBy)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrderShipmentProducts(orderShipmentIDs, LocationID, frm, fields, From, Where, OrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderShipmentProducts(int[] orderShipmentIDs, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrderShipmentProducts(orderShipmentIDs, LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderShipment(int productID, int ContainerID, int LocationID, int[] orderShipmentIDs, bool WithoutContainer, DataSet attributes, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrderShipment(productID, ContainerID, LocationID, orderShipmentIDs, WithoutContainer, attributes, ref AttrColumns, frm, bUseProductStockAttr: false);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderShipment(int productID, int ContainerID, int LocationID, int[] orderShipmentIDs, bool WithoutContainer, DataSet attributes, ref string[] AttrColumns, ILVisionForm frm, bool bUseProductStockAttr)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrderShipment(productID, ContainerID, LocationID, orderShipmentIDs, WithoutContainer, attributes, ref AttrColumns, frm, bUseProductStockAttr);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderShipmentByStockPackType(int DepositorID, int[] StockPackTypeIDs, ref string[] AttrColumns, bool DisplayAlternate, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPicking stockPicking = (IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs);
		if (stockPicking != null)
		{
			return stockPicking.GetOrderShipmentByStockPackType(DepositorID, StockPackTypeIDs, ref AttrColumns, DisplayAlternate, frm);
		}
		DataSet result = default;
		return result;
	}

	public double GetOrderShipItemStockPackedQuantity(int[] orderShipItemsStockIDs, ref double PickedQty, ILVisionForm frm)
	{
		object oArgs = null;
		double num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.GetOrderShipItemStockPackedQuantity(orderShipItemsStockIDs, ref PickedQty, frm) ?? num;
	}

	public double GetOrderShipItemsPackedQuantity(int[] orderShipItemsIDs, ref double PickedQty, ILVisionForm frm)
	{
		object oArgs = null;
		double num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.GetOrderShipItemsPackedQuantity(orderShipItemsIDs, ref PickedQty, frm) ?? num;
	}

	public DataSet OpenPutawayScenarios(ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenPutawayScenarios(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPutawayScenarios(ILVisionForm frm, int id)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenPutawayScenarios(frm, id);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAdjustmentReasons(ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenAdjustmentReasons(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateSerialNumbers(DataSet dsSN, int receiptID, int orderID, int returnID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateSerialNumbers(dsSN, receiptID, orderID, returnID, frm) ?? num;
	}

	public int UpdateSerialNumbers(DataSet dsSN, int receiptID, int orderID, int returnID, ILVisionForm frm, int FromContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateSerialNumbers(dsSN, receiptID, orderID, returnID, frm, FromContainerID) ?? num;
	}

	public int UpdateSerialNumbers(DataSet dsSN, int receiptID, int orderID, int returnID, ILVisionForm frm, int FromContainerID, Func<int, IDbConnection, IDbTransaction, int> otherAction)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateSerialNumbers(dsSN, receiptID, orderID, returnID, frm, FromContainerID, otherAction) ?? num;
	}

	public int UpdateSerialNumbers(DataSet dsSN, int receiptID, int orderID, int returnID, ILVisionForm frm, int FromContainerID, Func<int, IDbConnection, IDbTransaction, int> otherAction, int SkipSNReserveReason)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateSerialNumbers(dsSN, receiptID, orderID, returnID, frm, FromContainerID, otherAction, SkipSNReserveReason) ?? num;
	}

	public int UpdateAdjustmentReasons(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateAdjustmentReasons(ref ds, frm) ?? num;
	}

	public int UpdatePutawayScenarios(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdatePutawayScenarios(ref ds, frm) ?? num;
	}

	public int UpdateLoadingPlan(ILVisionForm frm, DataSet dsLoadPlanMaster, DataSet dsLoadPlanDetail)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateLoadingPlan(frm, dsLoadPlanMaster, dsLoadPlanDetail) ?? num;
	}

	public int UpdateLoadingPlan(ILVisionForm frm, DataSet dsLoadPlanMaster, DataSet dsLoadPlanDetail, HybridDictionary hdnCancelled)
	{
		object oArgs = null;
		int num = default;
		return ((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.UpdateLoadingPlan(frm, dsLoadPlanMaster, dsLoadPlanDetail, hdnCancelled) ?? num;
	}

	public DataSet OpenOrderShipItemInfoByOrderShipmentID(int DepositorID, string OrderShipmentIDs, ref string[] attributeColumns, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenOrderShipItemInfoByOrderShipmentID(DepositorID, OrderShipmentIDs, ref attributeColumns, frm, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderShipItemInfoByOrderShipmentID(int DepositorID, string OrderShipmentIDs, ref string[] attributeColumns, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.OpenOrderShipItemInfoByOrderShipmentID(DepositorID, OrderShipmentIDs, ref attributeColumns, frm);
		}
		DataSet result = default;
		return result;
	}

	public void CheckForWholePaletTask(int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		((IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs))?.CheckForWholePaletTask(ContainerID, frm);
	}

	public DataSet GetSSCCInfo(string strSSCC, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.GetSSCCInfo(strSSCC, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributeByCode(string attributeCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.OpenStockAttributeByCode(attributeCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderPackedSSCCGrouped(int groupItemID, ILVisionForm frm, bool noPacking)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetOrderPackedSSCCGrouped(groupItemID, frm, noPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderPackedSSCCGrouped(List<int> groupItemID, ILVisionForm frm, bool noPacking)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetOrderPackedSSCCGrouped(groupItemID, frm, noPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderPackedSSCC(List<int> orderShipItemID, ILVisionForm frm, bool noPacking)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetOrderPackedSSCC(orderShipItemID, frm, noPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderPackedSSCC(int orderShipItemID, ILVisionForm frm, bool noPacking)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetOrderPackedSSCC(orderShipItemID, frm, noPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetOrderPackedSSCCByOrder(int orderID, ILVisionForm frm, bool noPacking)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetOrderPackedSSCCByOrder(orderID, frm, noPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CreateEmptyContainer(string sscc, int LocationID, int UnitID, string TransactionCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStockOpen stockOpen = (IStockOpen)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKOPEN, ref oArgs);
		if (stockOpen != null)
		{
			return stockOpen.CreateEmptyContainer(sscc, LocationID, UnitID, TransactionCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public void CountShipContainersByShipmentID(int shipmentID, int orderShipmentID, ILVisionForm frm, ref int total, ref int loaded)
	{
		object oArgs = null;
		((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.CountShipContainersByShipmentID(shipmentID, orderShipmentID, frm, ref total, ref loaded);
	}

	public DataSet LoadShipContainersByShipmentID(int shipmentID, int orderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.LoadShipContainersByShipmentID(shipmentID, orderShipmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public string GetChildStockPackTypeRatio(int StockPackTypeID, double quantity, ILVisionForm frm)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.GetChildStockPackTypeRatio(StockPackTypeID, quantity, frm);
		}
		string result = default;
		return result;
	}

	public int RepackSamePackTypeToUpperAndMove(int PackTypeToRepackID, long StockID, long StockPackTypeID, decimal Quantity, DataSet dsNewRepackToUpper, DataSet dsNewContainer, long MoveToLocationID, string TransactionType, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs))?.RepackSamePackTypeToUpperAndMove(PackTypeToRepackID, StockID, StockPackTypeID, Quantity, dsNewRepackToUpper, dsNewContainer, MoveToLocationID, TransactionType, frm) ?? num;
	}

	public bool CheckChangeLocationStockForSorting(int LocationID, int[] OrderShipItemIDs, double[] SortingQuantities, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockLocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKLOCATION, ref oArgs))?.CheckChangeLocationStockForSorting(LocationID, OrderShipItemIDs, SortingQuantities, frm) ?? flag;
	}
}
