using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsStockControl
{
	public int SplitOrderShipmentForLoadingWithNewShipment(int oldOrderShipmentID, int shipmentID, ref DataSet dsOrderShipment, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SplitOrderShipmentForLoadingWithNewShipment(oldOrderShipmentID, shipmentID, ref dsOrderShipment, frm) ?? num;
	}

	public int SplitOrderShipmentForLoadingWithNewShipment(int oldOrderShipmentID, int shipmentID, ref DataSet dsOrderShipment, ILVisionForm frm, bool splitUnlocated)
	{
		object oArgs = null;
		int num = default;
		return ((IStockPicking)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPICKING, ref oArgs))?.SplitOrderShipmentForLoadingWithNewShipment(oldOrderShipmentID, shipmentID, ref dsOrderShipment, frm, splitUnlocated) ?? num;
	}

	public int DeleteEmptyTaskList(int TaskListID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.DeleteEmptyTaskList(TaskListID, frm) ?? num;
	}

	public DataSet SearchStockControl(int DepositorID, DataSet dsCriteria, string Identity, string[] arrGroupFields, ref int[] arrDepositorID, ILVisionForm frm, ref DataSet dsOrders)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchStockControl(DepositorID, dsCriteria, Identity, arrGroupFields, ref arrDepositorID, frm, ref dsOrders);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockControl(int DepositorID, DataSet dsCriteria, string Identity, string[] arrGroupFields, ref int[] arrDepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchStockControl(DepositorID, dsCriteria, Identity, arrGroupFields, ref arrDepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockControl(int DepositorID, DataSet dsCriteria, string Identity, string[] GroupbyFields, ref int[] DepositorIDs, ILVisionForm frm, ref DataSet dsOrders, string ExtraFrom, string ExtraFields, string ExtraWhere, bool SearchInPacking)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchStockControl(DepositorID, dsCriteria, Identity, GroupbyFields, ref DepositorIDs, frm, ref dsOrders, ExtraFrom, ExtraFields, ExtraWhere, SearchInPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockControl(int DepositorID, DataSet dsCriteria, string Identity, string[] GroupbyFields, ref int[] DepositorIDs, ILVisionForm frm, ref DataSet dsOrders, string ExtraFrom, string ExtraFields, string ExtraWhere, bool SearchInPacking, bool SearchInPicking, object SearchInLoading)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchStockControl(DepositorID, dsCriteria, Identity, GroupbyFields, ref DepositorIDs, frm, ref dsOrders, ExtraFrom, ExtraFields, ExtraWhere, SearchInPacking, SearchInPicking, RuntimeHelpers.GetObjectValue(SearchInLoading));
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchStockControl(int DepositorID, DataSet dsCriteria, string Identity, string[] arrGroupFields, ref int[] arrDepositorID, ILVisionForm frm, ref DataSet dsOrders, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchStockControl(DepositorID, dsCriteria, Identity, arrGroupFields, ref arrDepositorID, frm, ref dsOrders, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RefreshUnGroupedStockControlItems(ILVisionForm frm, ref DataSet dsOrderShipItems, object SearchInLoading, bool SearchInPacking, bool SearchPacked = false, bool SearchPicked = false)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.RefreshUnGroupedStockControlItems(frm, ref dsOrderShipItems, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchPacked, SearchPicked);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchGroupedStockControlItemsEx(int[] arrOrderShipmentIDs, int DepositorID, int OrderTypeID, DataSet dsGrouped, ref int[] DepositorIDs, ref string[] attrColumns, int HostID, ILVisionForm frm, bool SearchSoftAllocated, bool SearchInPicking, bool SearchInPacking, object SearchInLoading, int[] ExcludeOrderShipItemIDs)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchGroupedStockControlItemsEx(arrOrderShipmentIDs, DepositorID, OrderTypeID, dsGrouped, ref DepositorIDs, ref attrColumns, HostID, frm, SearchSoftAllocated, SearchInPicking, SearchInPacking, RuntimeHelpers.GetObjectValue(SearchInLoading), ExcludeOrderShipItemIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchGroupedStockControlItems(int[] OrderShipmentIDs, int DepositorID, int OrderTypeID, DataSet dsGrouped, ref int[] DepositorIDs, ref string[] attrColumns, int HostID, ILVisionForm frm, bool SearchSoftAllocated = false)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchGroupedStockControlItems(OrderShipmentIDs, DepositorID, OrderTypeID, dsGrouped, ref DepositorIDs, ref attrColumns, HostID, frm, SearchSoftAllocated);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUnGroupedStockControlItemsWithOrderShipItemIDs(int DepositorID, int[] OrderShipItemIDs, ref int[] DepositorIDs, ref string[] attrColumns, int HostID, ILVisionForm frm, [Optional][DefaultParameterValue(false)] bool bRealTimePick, [Optional][DefaultParameterValue(null)] int[] ExcludeOrderShipItemIDs, [Optional][DefaultParameterValue(false)] ref bool SearchSoftAllocated, object SearchInLoading = null, bool SearchInPacking = false, bool SearchPacked = false, bool SearchPicked = false, DataSet dsOrderItemAttrValues = null)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchUnGroupedStockControlItemsWithOrderShipItemIDs(DepositorID, OrderShipItemIDs, ref DepositorIDs, ref attrColumns, frm, bRealTimePick, ExcludeOrderShipItemIDs, HostID, SearchSoftAllocated, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchPacked, SearchPicked, dsOrderItemAttrValues);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUnGroupedStockControlItems(int DepositorID, int[] OrderShipentIDs, ref int[] DepositorIDs, ref string[] attrColumns, int HostID, ILVisionForm frm, bool bRealTimePick, int[] ExcludeOrderShipItemIDs, bool SearchSoftAllocatedOnly, object SearchInLoading, bool SearchInPacking, bool SearchPacked, bool SearchPicked, DataSet dsOrderItemAttrValues, bool SearchSoftAllocated)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchUnGroupedStockControlItems(DepositorID, OrderShipentIDs, ref DepositorIDs, ref attrColumns, frm, bRealTimePick, ExcludeOrderShipItemIDs, HostID, SearchSoftAllocatedOnly, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchPacked, SearchPicked, dsOrderItemAttrValues, SearchSoftAllocated);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUnGroupedStockControl(int DepositorID, int[] OrderShipentIDs, ref int[] DepositorIDs, ref string[] attrColumns, int HostID, ILVisionForm frm, bool bRealTimePick, int[] ExcludeOrderShipItemIDs, bool SearchSoftAllocatedOnly, object SearchInLoading, bool SearchInPacking, bool SearchPacked, bool SearchPicked, DataSet dsOrderItemAttrValues, bool SearchSoftAllocated)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchUnGroupedStockControl(DepositorID, OrderShipentIDs, ref DepositorIDs, ref attrColumns, frm, bRealTimePick, ExcludeOrderShipItemIDs, HostID, SearchSoftAllocatedOnly, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchPacked, SearchPicked, dsOrderItemAttrValues, SearchSoftAllocated);
		}
		DataSet result = default;
		return result;
	}

	public int StockControl(int OrderTypeID, DataSet dsItems, ref DataSet dsSustituteItems, ref DataSet dsKitComponents, DataSet dsAttrValues, ILVisionForm frm, bool IsFromForSoftAllocate)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.StockControl(OrderTypeID, dsItems, ref dsSustituteItems, ref dsKitComponents, dsAttrValues, frm, IsFromForSoftAllocate) ?? num;
	}

	public int StockControl(int OrderTypeID, DataSet dsItems, ref DataSet dsSustituteItems, ref DataSet dsKitComponents, DataSet dsAttrValues, ILVisionForm frm, bool IsFromForSoftAllocate, ref DataSet dsMissingKittingComponents)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.StockControl(OrderTypeID, dsItems, ref dsSustituteItems, ref dsKitComponents, dsAttrValues, frm, IsFromForSoftAllocate, ref dsMissingKittingComponents, null) ?? num;
	}

	public int StockControlEx(int OrderTypeID, DataSet dsItems, ref DataSet dsSubstituteItems, ref DataSet dsKitComponents, DataSet dsAttrValues, ILVisionForm frm, bool IsFromForSoftAllocate, ref DataSet dsMissingKittingComponents, DataSet dsKittinComponentsSubstitute, ref DataSet dsAllocatedSoftProducts, ref DataSet dsAllocatedxtraProducts, ref DataSet dsAllocatedHardProducts)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.StockControlEx(OrderTypeID, dsItems, ref dsSubstituteItems, ref dsKitComponents, dsAttrValues, frm, IsFromForSoftAllocate, ref dsMissingKittingComponents, null, ref dsAllocatedSoftProducts, ref dsAllocatedxtraProducts, ref dsAllocatedHardProducts) ?? num;
	}

	public int StockControl(int OrderTypeID, DataSet dsItems, ref DataSet dsSustituteItems, ref DataSet dsKitComponents, DataSet dsAttrValues, ILVisionForm frm, bool IsFromForSoftAllocate, ref DataSet dsMissingKittingComponents, DataSet dsKittinComponentsSubstitute)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.StockControl(OrderTypeID, dsItems, ref dsSustituteItems, ref dsKitComponents, dsAttrValues, frm, IsFromForSoftAllocate, ref dsMissingKittingComponents, dsKittinComponentsSubstitute) ?? num;
	}

	public int CreateReplenishmentTasksFromOrderShipments(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipItems, DataSet dsAttrValues, bool bAllocateInv, int FinalLocationID, bool bCreateTaskList, ref int CreatedPickListID, ref string CreatedPickListCode, bool CreatePickingTasks, ref string WarningMessage, int DepositorID, ref int[] MissingOrderShipItemIDs, DataSet dsSubstituteProducts, DataSet dsSubstOrderShipments, ILVisionForm frm, DataSet PreviousStockIDs, DataSet PreviousSelectedStockItems)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.CreateReplenishmentTasksFromOrderShipments(OrderTypeID, dsProducts, dsOrderShipItems, dsAttrValues, bAllocateInv, FinalLocationID, bCreateTaskList, ref CreatedPickListID, ref CreatedPickListCode, CreatePickingTasks, ref WarningMessage, DepositorID, ref MissingOrderShipItemIDs, dsSubstituteProducts, dsSubstOrderShipments, frm, PreviousStockIDs, PreviousSelectedStockItems) ?? num;
	}

	public int PrepareHardAllocation(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipments, DataSet dsAttrValues, bool bAllocateInv, ref string WarningMessage, int DepositorID, DataSet dsSubstiteProducts, DataSet dsSubStOrderShipments, bool CreateBackOrder, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.PrepareHardAllocation(OrderTypeID, dsProducts, dsOrderShipments, dsAttrValues, bAllocateInv, ref WarningMessage, DepositorID, dsSubstiteProducts, dsSubStOrderShipments, CreateBackOrder, frm) ?? num;
	}

	public int CreateReplenishmentTasksSromOrderShipments(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipItems, DataSet dsAttrValues, bool bAllocateInv, int FinalLocationID, bool bCreateTaskList, ref int CreatedPickListID, ref string CreatedPickListCode, bool CreatePickingTasks, ref string WarningMessage, int DepositorID, ref int[] MissingOrderShipItemIDs, DataSet dsSubstituteProducts, DataSet dsSubstOrderShipments, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.CreateReplenishmentTasksFromOrderShipments(OrderTypeID, dsProducts, dsOrderShipItems, dsAttrValues, bAllocateInv, FinalLocationID, bCreateTaskList, ref CreatedPickListID, ref CreatedPickListCode, CreatePickingTasks, ref WarningMessage, DepositorID, ref MissingOrderShipItemIDs, dsSubstituteProducts, dsSubstOrderShipments, frm) ?? num;
	}

	public CreateTaskInfo HardAllocOrderTypeParameters(ILVisionForm frm, int OrderTypeID, ref string TransactionType, int FinalLocationID)
	{
		object oArgs = null;
		IStock stock = (IStock)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCK, ref oArgs);
		if (stock != null)
		{
			return stock.HardAllocOrderTypeParameters(frm, OrderTypeID, ref TransactionType, FinalLocationID);
		}
		CreateTaskInfo result = default;
		return result;
	}

	public int HardAllocation(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipItems, DataSet dsAttrValues, bool bAllocateInv, int FinalLocationID, bool bCreateTaskList, ref int CreatedPickListID, ref string CreatedPickListCode, bool CreatePickingTasks, ref string WarningMessage, int DepositorID, ref int[] MissingOrderShipItemIDs, DataSet dsSubstituteProducts, DataSet dsSubstOrderShipments, ILVisionForm frm, [Optional][DefaultParameterValue(true)] bool CreateBackOrder, [Optional][DefaultParameterValue(false)] bool isSoftAllocated, [Optional][DefaultParameterValue(null)] DataSet dsSelectivePLStock, [Optional][DefaultParameterValue(null)] ref DataSet dsKitComponents, [Optional][DefaultParameterValue(null)] DataSet dsMultiLULocations, [Optional][DefaultParameterValue(null)] string TransactionType, [Optional][DefaultParameterValue(null)] string TaskListOriginalReasonCode, [Optional][DefaultParameterValue(false)] bool bCreateReplTaskList, [Optional][DefaultParameterValue(-1)] ref int CreatedReplTaskListID, [Optional][DefaultParameterValue(-1)] int ExpectedUserID, [Optional][DefaultParameterValue(null)] ref int[] arrNewTaskIDs, [Optional][DefaultParameterValue(null)] ref int[] arrNewRepltaskIDs)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			stockControl.HardAlloc_arrNewRepltaskIDs = arrNewRepltaskIDs;
			stockControl.HardAlloc_arrNewTaskIDs = arrNewTaskIDs;
			int result = stockControl.HardAllocation(OrderTypeID, dsProducts, dsOrderShipItems, dsAttrValues, bAllocateInv, FinalLocationID, bCreateTaskList, ref CreatedPickListID, ref CreatedPickListCode, CreatePickingTasks, ref WarningMessage, DepositorID, ref MissingOrderShipItemIDs, dsSubstituteProducts, dsSubstOrderShipments, frm, CreateBackOrder, isSoftAllocated, dsSelectivePLStock, dsKitComponents, dsMultiLULocations, TransactionType, TaskListOriginalReasonCode, bCreateReplTaskList, ref CreatedReplTaskListID, ExpectedUserID, null);
			arrNewRepltaskIDs = stockControl.HardAlloc_arrNewRepltaskIDs;
			arrNewTaskIDs = stockControl.HardAlloc_arrNewTaskIDs;
			return result;
		}
		int result2 = default;
		return result2;
	}

	public int HardAllocation(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipItems, DataSet dsAttrValues, bool bAllocateInv, int FinalLocationID, bool bCreateTaskList, ref int CreatedPickListID, ref string CreatedPickListCode, bool CreatePickingTasks, ref string WarningMessage, int DepositorID, ref int[] MissingOrderShipItemIDs, DataSet dsSubstituteProducts, DataSet dsSubstOrderShipments, ILVisionForm frm, bool CreateBackOrder, bool isSoftAllocated, DataSet dsSelectivePLStock, ref DataSet dsKitComponents, DataSet dsMultiLULocations, string TransactionType, string TaskListOriginalReasonCode, bool bCreateReplTaskList, ref int CreatedReplTaskListID, int ExpectedUserID, ref int[] arrNewTaskIDs, ref int[] arrNewRepltaskIDs, CreateTaskInfo pTaskInfo)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			stockControl.HardAlloc_arrNewRepltaskIDs = arrNewRepltaskIDs;
			stockControl.HardAlloc_arrNewTaskIDs = arrNewTaskIDs;
			int result = stockControl.HardAllocation(OrderTypeID, dsProducts, dsOrderShipItems, dsAttrValues, bAllocateInv, FinalLocationID, bCreateTaskList, ref CreatedPickListID, ref CreatedPickListCode, CreatePickingTasks, ref WarningMessage, DepositorID, ref MissingOrderShipItemIDs, dsSubstituteProducts, dsSubstOrderShipments, frm, CreateBackOrder, isSoftAllocated, dsSelectivePLStock, dsKitComponents, dsMultiLULocations, TransactionType, TaskListOriginalReasonCode, bCreateReplTaskList, ref CreatedReplTaskListID, ExpectedUserID, pTaskInfo);
			arrNewRepltaskIDs = stockControl.HardAlloc_arrNewRepltaskIDs;
			arrNewTaskIDs = stockControl.HardAlloc_arrNewTaskIDs;
			return result;
		}
		int result2 = default;
		return result2;
	}

	public int SoftAllocation(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.SoftAllocation(OrderShipmentID, frm) ?? num;
	}

	public int RedistributionStockControl(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipments, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.RedistributionStockControl(OrderTypeID, dsProducts, dsOrderShipments, frm) ?? num;
	}

	public int SoftAllocate(int OrderTypeID, DataSet dsProducts, DataSet dsOrderShipments, ref int[] DoneOrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.SoftAllocate(OrderTypeID, dsProducts, dsOrderShipments, ref DoneOrderShipmentIDs, frm) ?? num;
	}

	public int SoftDeAllocation(int OrderShipmentID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.SoftDeAllocation(OrderShipmentID, frm) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID, ref int[] newPickingTasks, bool onlyTaskQuantity, ref List<int> DeletedTasks, bool createNewTasks)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID, ref newPickingTasks, onlyTaskQuantity, ref DeletedTasks, createNewTasks) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID, ref int[] newPickingTasks, bool onlyTaskQuantity, ref List<int> DeletedTasks, bool createNewTasks, bool checkCurrentLocation)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID, ref newPickingTasks, onlyTaskQuantity, ref DeletedTasks, createNewTasks, checkCurrentLocation) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID, ref int[] newPickingTasks, bool onlyTaskQuantity, ref List<int> DeletedTasks, bool createNewTasks, bool checkCurrentLocation, bool cancelItem)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID, ref newPickingTasks, onlyTaskQuantity, ref DeletedTasks, createNewTasks, checkCurrentLocation, cancelItem) ?? num;
	}

	public int ReplaceReplenishmentTasks(List<int> TaskIDs, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, ref int[] newPickingTasks, bool onlyTaskQuantity, ref List<int> DeletedTasks, bool createNewTasks, bool checkCurrentLocation, bool cancelItem)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceReplenishmentTasks(TaskIDs, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, ref newPickingTasks, onlyTaskQuantity, ref DeletedTasks, createNewTasks, checkCurrentLocation, cancelItem) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID, ref int[] newPickingTasks, bool onlyTaskQuantity)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID, ref newPickingTasks, onlyTaskQuantity) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm args, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID, ref int[] newPickingTasks)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, args, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID, ref newPickingTasks) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm frm, bool bRetainTaskUser, bool RetainDestContainer, int StockReserveReasonID, double Quantity, int StockPackTypeID, int StockContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, frm, bRetainTaskUser, RetainDestContainer, StockReserveReasonID, Quantity, StockPackTypeID, StockContainerID) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm frm, bool bRetainTaskUser, bool bRetainDestContainer, int StockReserveReasonID)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, frm, bRetainTaskUser, bRetainDestContainer, StockReserveReasonID) ?? num;
	}

	public int ReplaceHardAllocInTask(int TaskID, ILVisionForm frm, bool bRetainTaskUser, bool bRetainDestContainer)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceHardAllocInTask(TaskID, frm, bRetainTaskUser, bRetainDestContainer) ?? num;
	}

	public int CreateHardAllocationTasks(DataSet dsOrderShipItems, string TaskTypeCode, ref int[] TaskIDs, ILVisionForm frm, int iTaskListID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.CreateHardAllocationTasks(dsOrderShipItems, TaskTypeCode, ref TaskIDs, frm, iTaskListID) ?? num;
	}

	public DataSet FindAvailablePLByCode(string PLCode, ILVisionForm frm)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.FindAvailablePLByCode(PLCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int CancelMissingOrderShipItemIDs(int[] MissingOrderShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.CancelMissingOrderShipItemIDs(MissingOrderShipItemIDs, frm) ?? num;
	}

	public bool OpenOrderTypeSCRuleCustDatasets(ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.OpenOrderTypeSCRuleCustDatasets(ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, frm) ?? flag;
	}

	public int UpdateOrderTypeSCRuleCustDatasets(ref DataSet dsOrderTypeSCRuleCust, ref DataSet dsOrderTypeSCRuleCustCat, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.UpdateOrderTypeSCRuleCustDatasets(ref dsOrderTypeSCRuleCust, ref dsOrderTypeSCRuleCustCat, frm) ?? num;
	}

	public int UpdateSCRulesDatasets(ref DataSet dsSCRules, ref DataSet dsSCRulesProdAttrValues, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.UpdateSCRulesDatasets(ref dsSCRules, ref dsSCRulesProdAttrValues, frm) ?? num;
	}

	public int UpdateOrderTypeSCRule(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.UpdateOrderTypeSCRule(ref ds, frm) ?? num;
	}

	public DataSet OpenOrderTypeSCRuleInfo(ILVisionForm frm, int ordertypeID)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.OpenOrderTypeSCRuleInfo(frm, ordertypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOrderTypeSCRuleInfo(ILVisionForm frm)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.OpenOrderTypeSCRuleInfo(frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenSCRulesDatasets(ref DataSet dsSCRules, ref DataSet dsSCRulesProdAttrValues, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.OpenSCRulesDatasets(ref dsSCRules, ref dsSCRulesProdAttrValues, frm) ?? flag;
	}

	public DataSet OpenSCRules(ILVisionForm frm)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.OpenSCRules(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateSCRules(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.UpdateSCRules(ref ds, frm) ?? num;
	}

	public DataSet SearchHardAllocForLoadPlanItem(int OrderShipItemID, int[] ExcludeContainerIDs, ref DataSet dsAttrInfo, ref DataSet dsAnalysis, ILVisionForm frm)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchHardAllocForLoadPlanItem(OrderShipItemID, ExcludeContainerIDs, ref dsAttrInfo, ref dsAnalysis, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchForRealTimePick(string iOrderShipmentID, ILVisionForm frm, string orderTypeCode = "", object SearchInLoading = null, bool SearchInPacking = false)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchForRealTimePick(iOrderShipmentID, frm, orderTypeCode, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchForRealTimePickEx(int DepositorID, string strOrderShipmentCode, string strOrderExpDeliveryDate, ILVisionForm frm, string orderTypeCode, int productID, bool insertItemsInPicking, object SearchInLoading, bool SearchInPacking, bool SearchCompleted, string SearchExtraWhere, int[] ProductIDs, int[] OrderShipItemIDs, int[] OrderItemIDs)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchForRealTimePickEx(DepositorID, strOrderShipmentCode, strOrderExpDeliveryDate, frm, orderTypeCode, productID, insertItemsInPicking, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchCompleted, SearchExtraWhere, ProductIDs, OrderShipItemIDs, OrderItemIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchForRealTimePick(int DepositorID, string strOrderShipmentCode, string strOrderExpDeliveryDate, ILVisionForm frm, string orderTypeCode = "", int productID = 0, bool insertItemsInPicking = false, object SearchInLoading = null, bool SearchInPacking = false, bool SearchCompleted = true, string SearchExtraWhere = "")
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchForRealTimePick(DepositorID, strOrderShipmentCode, strOrderExpDeliveryDate, frm, orderTypeCode, productID, insertItemsInPicking, RuntimeHelpers.GetObjectValue(SearchInLoading), SearchInPacking, SearchCompleted, SearchExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchHardAllocByShipItem(DataSet dsOrderShipItem, int[] ExcludeSptIDs, ref DataSet dsStockAttrValues, int P2LGroupID, ILVisionForm frm, int NewProductID = -1, string strSSCC = null, object SearchInLoading = null, string OrderBy = null, bool SearchInPacking = false, bool SearchPicked = false)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchHardAllocByShipItem(dsOrderShipItem, ExcludeSptIDs, ref dsStockAttrValues, P2LGroupID, frm, NewProductID, strSSCC, RuntimeHelpers.GetObjectValue(SearchInLoading), OrderBy, SearchInPacking, SearchPicked);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchHardAllocByShipItem(DataSet dsOrderShipItem, int[] ExcludeSptIDs, ref DataSet dsStockAttrValues, ILVisionForm frm, int NewProductID, int LocationID, string strSSCC, object SearchInLoading, string OrderBy, bool SearchInPacking, bool SearchPicked, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchHardAllocByShipItem(dsOrderShipItem, ExcludeSptIDs, ref dsStockAttrValues, frm, NewProductID, LocationID, strSSCC, RuntimeHelpers.GetObjectValue(SearchInLoading), OrderBy, SearchInPacking, SearchPicked, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchHardAllocByShipItem(DataSet dsOrderShipItem, int[] ExcludeSptIDs, ref DataSet dsStockAttrValues, int[] LocationIDs, ILVisionForm frm, int NewProductID = -1, string strSSCC = null, object SearchInLoading = null, string OrderBy = null, bool SearchInPacking = false, bool SearchPicked = false)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.SearchHardAllocByShipItem(dsOrderShipItem, ExcludeSptIDs, ref dsStockAttrValues, LocationIDs, frm, NewProductID, strSSCC, RuntimeHelpers.GetObjectValue(SearchInLoading), OrderBy, SearchInPacking, SearchPicked);
		}
		DataSet result = default;
		return result;
	}

	public int ExecuteRealTimePicks(DataRow[] rowsOrderShipItem, int StockpackTypeID, ref double StockQuantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow[] orderShipItemRowUpdated, bool bPickWholePallet = false, object previousPickedQty = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, double RealTimePickingDuration = 0.0, decimal AlternateRatio = 0m, int StockItemUnitRounding = -1, decimal AllowRatio = -1m)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePicks(rowsOrderShipItem, StockpackTypeID, ref StockQuantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(previousPickedQty), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, RealTimePickingDuration, AlternateRatio, StockItemUnitRounding, AllowRatio) ?? num;
	}

	public int ExecuteRealTimePicks(DataRow[] rowsOrderShipItem, int StockpackTypeID, ref double StockQuantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow[] orderShipItemRowUpdated, bool bPickWholePallet = false, object previousPickedQty = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, double RealTimePickingDuration = 0.0, decimal AlternateRatio = 0m, int StockItemUnitRounding = -1, decimal AllowRatio = -1m, decimal packTypeDeadWeight = 0m)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePicks(rowsOrderShipItem, StockpackTypeID, ref StockQuantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(previousPickedQty), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, RealTimePickingDuration, AlternateRatio, StockItemUnitRounding, AllowRatio, packTypeDeadWeight) ?? num;
	}

	public int ExecuteRealTimePicksEx(DataRow[] rowsOrderShipItem, int StockpackTypeID, ref double StockQuantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow[] orderShipItemRowUpdated, bool bPickWholePallet = false, object previousPickedQty = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, double RealTimePickingDuration = 0.0, decimal AlternateRatio = 0m, int StockItemUnitRounding = -1, decimal AllowRatio = -1m, decimal packTypeDeadWeight = 0m)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePicks(rowsOrderShipItem, StockpackTypeID, ref StockQuantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(previousPickedQty), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, RealTimePickingDuration, AlternateRatio, StockItemUnitRounding, AllowRatio, packTypeDeadWeight) ?? num;
	}

	public int ExecuteRealTimePick(int OrderShipItemID, int SptID, double Quantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow orderShipItemRowUpdated, bool bPickWholePallet = false, object prevPickedQuantity = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, double RealTimePickingDuration = 0.0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePick(OrderShipItemID, SptID, Quantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(prevPickedQuantity), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, RealTimePickingDuration) ?? num;
	}

	public int ExecuteRealTimePickEx(int OrderShipItemID, int SptID, double Quantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow orderShipItemRowUpdated, bool bPickWholePallet = false, object prevPickedQuantity = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, double RealTimePickingDuration = 0.0, decimal packTypeDeadWeight = 0m)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePickEx(OrderShipItemID, SptID, Quantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(prevPickedQuantity), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, RealTimePickingDuration, packTypeDeadWeight) ?? num;
	}

	public int ExecuteRealTimePickWithOrderUpdate(DataSet[] OrderDatasets, int OrderShipItemID, int SptID, double Quantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow orderShipItemRowUpdated, bool bPickWholePallet = false, object prevPickedQuantity = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double RealTimePickingDuration = 0.0, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePickWithOrderUpdate(OrderDatasets, OrderShipItemID, SptID, Quantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(prevPickedQuantity), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, RealTimePickingDuration, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty) ?? num;
	}

	public int ExecuteRealTimePickWithOrderUpdateEx(DataSet[] OrderDatasets, int OrderShipItemID, int SptID, double Quantity, int FinalLocationID, string FinalLocationCode, ILVisionForm frm, [Optional][DefaultParameterValue(-1)] int SubstProductID, [Optional][DefaultParameterValue(0.0)] double ReplacedQuantity, [Optional][DefaultParameterValue("")] ref string SSCC, [Optional][DefaultParameterValue(-1)] int sptIDForSSCC, [Optional][DefaultParameterValue(false)] bool useAlternateUnit, [Optional][DefaultParameterValue(null)] ref DataRow orderShipItemRowUpdated, bool bPickWholePallet = false, object prevPickedQuantity = null, object previousPickedOUQty = null, bool bSkipShipContainerCreation = false, int iPackContainerID = -1, double RealTimePickingDuration = 0.0, double weightAltQty = -1.0, double areaAltQty = -1.0, double volumeAltQty = -1.0, double lengthAltQty = -1.0, decimal packTypeDeadWeight = 0m)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ExecuteRealTimePickWithOrderUpdateEx(OrderDatasets, OrderShipItemID, SptID, Quantity, FinalLocationID, FinalLocationCode, frm, SubstProductID, ReplacedQuantity, ref SSCC, sptIDForSSCC, useAlternateUnit, ref orderShipItemRowUpdated, bPickWholePallet, RuntimeHelpers.GetObjectValue(prevPickedQuantity), RuntimeHelpers.GetObjectValue(previousPickedOUQty), bSkipShipContainerCreation, iPackContainerID, RealTimePickingDuration, weightAltQty, areaAltQty, volumeAltQty, lengthAltQty, packTypeDeadWeight) ?? num;
	}

	public int LockOrderShipments(int[] OrderShipmentIDs, int hostID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.LockOrderShipments(OrderShipmentIDs, hostID, frm) ?? num;
	}

	public int UnlockOrderShipments(int[] OrderShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.UnlockOrderShipments(OrderShipmentIDs, frm) ?? num;
	}

	public int ReplaceTaskProduct(DataRow TaskRow, int SptID, double Quantity, int SubstProductID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.ReplaceTaskProduct(TaskRow, SptID, Quantity, SubstProductID, frm) ?? num;
	}

	public DataSet DynamicHardAllocationAllLocations(int TaskID, int LocationID, ILVisionForm frm, int[] arrExtraAttributeIDs, bool CheckFreeQty)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.DynamicHardAllocationAllLocations(TaskID, LocationID, frm, arrExtraAttributeIDs, CheckFreeQty);
		}
		DataSet result = default;
		return result;
	}

	public DataSet DynamicHardAllocation(int TaskID, int LocationID, ILVisionForm frm, int[] arrExtraAttributeIDs, bool CheckFreeQty)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.DynamicHardAllocation(TaskID, LocationID, frm, arrExtraAttributeIDs, CheckFreeQty);
		}
		DataSet result = default;
		return result;
	}

	public DataSet DynamicHardAllocation(int TaskID, int LocationID, ILVisionForm frm, int[] arrAttributeIDs, bool CheckFreeQty, bool pickingLocationsOnly)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.DynamicHardAllocation(TaskID, LocationID, frm, arrAttributeIDs, CheckFreeQty, pickingLocationsOnly);
		}
		DataSet result = default;
		return result;
	}

	public DataSet DynamicHardAllocationAllLocations(int TaskID, int LocationID, ILVisionForm frm, int[] arrAttributeIDs, bool CheckFreeQty, bool pickingLocationsOnly)
	{
		object oArgs = null;
		IStockControl stockControl = (IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs);
		if (stockControl != null)
		{
			return stockControl.DynamicHardAllocationAllLocations(TaskID, LocationID, frm, arrAttributeIDs, CheckFreeQty, pickingLocationsOnly);
		}
		DataSet result = default;
		return result;
	}

	public int MatchContainersWithShipItems(DataSet dsOrderShipItems, DataSet dsSSCCs, DataSet dsStockFound, ILVisionForm frm, bool SearchInPacking, bool SearchInLoading, bool SearchPicked)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.MatchContainersWithShipItems(dsOrderShipItems, dsSSCCs, dsStockFound, frm, SearchInPacking, SearchInLoading, SearchPicked) ?? num;
	}

	public int MatchContainersWithShipItems(DataSet dsOrderShipItems, DataSet dsSSCCs, ref DataSet dsStockFound, ILVisionForm frm, bool SearchInPacking)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.MatchContainersWithShipItems(dsOrderShipItems, dsSSCCs, ref dsStockFound, frm, SearchInPacking) ?? num;
	}

	public int MatchContainersWithShipItems(DataSet dsOrderShipItems, DataSet dsSSCCs, ref DataSet dsStockFound, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IStockControl)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKCONTROL, ref oArgs))?.MatchContainersWithShipItems(dsOrderShipItems, dsSSCCs, ref dsStockFound, frm) ?? num;
	}
}
