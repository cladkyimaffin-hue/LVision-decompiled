using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsCount
{
	public int UpdateSerialNumbers(int planID, ref int CountNumber, ILVisionForm frm, int[] arrProductIDs)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateSerialNumbers(planID, ref CountNumber, frm, arrProductIDs) ?? num;
	}

	public DataSet OpenPlanItemWithSN(ILVisionForm frm, int planid, string code)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenPlanItemWithSN(frm, planid, code);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCountSN(ILVisionForm frm, int countID, int locationID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountSN(frm, countID, locationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet FindCountSN(ILVisionForm frm, int countNumber, int countPlanID, int productID, string sn)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.FindCountSN(frm, countNumber, countPlanID, productID, sn);
		}
		DataSet result = default;
		return result;
	}

	public DataSet FindCountSN(ILVisionForm frm, int countNumber, int countPlanID, int productID, int excludelocationID, string sn)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.FindCountSN(frm, countNumber, countPlanID, productID, excludelocationID, sn);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetCountPlanUsers(int CountPlanID, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.GetCountPlanUsers(CountPlanID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenCountPlan(int planID, ref DataSet dsCountPlan, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountPlan(planID, ref dsCountPlan, frm) ?? flag;
	}

	public bool OpenCountPlanDataset(int planID, ref DataSet dsCountPlan, ref DataSet dsCountPlanItem, ref DataSet dsCountPlanLocation, ref DataSet dsCountPlanUser, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountPlanDataset(planID, ref dsCountPlan, ref dsCountPlanItem, ref dsCountPlanLocation, ref dsCountPlanUser, frm) ?? flag;
	}

	public DataSet OpenCountPlansByUser(int userID, ref DataSet dsCountPlanLocation, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountPlansByUser(userID, ref dsCountPlanLocation, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCountPlanDataset(ref DataSet dsCountPlan, ref DataSet dsCountPlanItem, ref DataSet dsCountPlanLocation, ref DataSet dsCountPlanUser, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountPlanDataset(ref dsCountPlan, ref dsCountPlanItem, ref dsCountPlanLocation, ref dsCountPlanUser, frm) ?? num;
	}

	public DataSet OpenCountStockDifAttrValueInfo(string CountStockDifIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountStockDifAttrValueInfo(CountStockDifIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCountDtlStockDifAttrValueInfo(string CountDtlStockDifIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountDtlStockDifAttrValueInfo(CountDtlStockDifIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCountPlan(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.SearchCountPlan(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountType(ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountLockType(ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountLockType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountAttrSet(ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountAttrSet(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountStatus(ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountSourceType(ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountSourceType(frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenCountPlanDataset(int planID, ref DataSet dsCountPlan, ref DataSet dsCountPlanItem, ref DataSet dsCountPlanLocation, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountPlanDataset(planID, ref dsCountPlan, ref dsCountPlanItem, ref dsCountPlanLocation, frm) ?? flag;
	}

	public int UpdateCountPlanDataset(ref DataSet dsCountPlan, ref DataSet dsCountPlanItem, ref DataSet dsCountPlanLocation, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountPlanDataset(ref dsCountPlan, ref dsCountPlanItem, ref dsCountPlanLocation, frm) ?? num;
	}

	public int UpdateCountPlan(ref DataSet dsCountPlan, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountPlan(ref dsCountPlan, frm) ?? num;
	}

	public int CopyStockToPlan(int planID, int employeeID, ILVisionForm frm, int CountPlanLocationID = 0)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.CopyStockToPlan(planID, employeeID, frm, CountPlanLocationID) ?? num;
	}

	public DataSet CountContainerDifferences(ILVisionForm frm, string IDs)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountContainerDifferences(frm, IDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountStockDifferences(ILVisionForm frm, string IDs)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountStockDifferences(frm, IDs);
		}
		DataSet result = default;
		return result;
	}

	public bool ClearCountOnDiff(int planID, int CountNumber, int LocationID, int[] CountPlanLocID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.ClearCountOnDiff(planID, CountNumber, LocationID, CountPlanLocID, frm) ?? flag;
	}

	public int FindCountDifferences(int planID, int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.FindCountDifferences(planID, LocationID, frm) ?? num;
	}

	public DataSet RF_GetCountPlanDs(string PlanCode, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_GetCountPlanDs(PlanCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RF_FindSector(string sectorCode, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_FindSector(sectorCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RF_FindCountNumber(int PlanID, int CountNumber, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_FindCountNumber(PlanID, CountNumber, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RF_GetCountPlanLocationDs(ILVisionForm frm, int CountPlanID, string StatusCode, int CountNumber, int BuildingID = -1, string SectorCode = "", string LocationCode = "", string ExtraFrom = "", string ExtraWhere = "", string ExtraOrderBy = "")
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_GetCountPlanLocationDs(frm, CountPlanID, StatusCode, CountNumber, BuildingID, SectorCode, LocationCode, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RF_FindCountPlanProduct(int PlanID, int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_FindCountPlanProduct(PlanID, ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int InitializeCountLocationStatus(int CountPlanID, string StatusCode, int PlanCountNumber, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.InitializeCountLocationStatus(CountPlanID, StatusCode, PlanCountNumber, frm) ?? num;
	}

	public int DeleteCountDtlStockContainer(ILVisionForm frm, int CountPlanID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountDtlStockContainer(frm, CountPlanID) ?? num;
	}

	public int DeleteCountPlan(ILVisionForm frm, int CountPlanID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountPlan(frm, CountPlanID) ?? num;
	}

	public int DeleteCountPlanLocation(ILVisionForm frm, int PlanID, int CountPlanLocationID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountPlanLocation(frm, PlanID, CountPlanLocationID) ?? num;
	}

	public DataSet OpenDetailStockContainer(ILVisionForm frm, int PlanID, int CountNumber, int ID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenDetailStockContainer(frm, PlanID, CountNumber, ID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDetalStockContainerSSCC(ILVisionForm frm, int PlanID, int CountNumber, string SSCC)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenDetalStockContainerSSCC(frm, PlanID, CountNumber, SSCC);
		}
		DataSet result = default;
		return result;
	}

	public int DeleteDetailStockContainer(ILVisionForm frm, string[] IDs)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteDetailStockContainer(frm, IDs) ?? num;
	}

	public DataSet SearchCountDetailStockDiff(ILVisionForm frm, int CountPlanID, int[] CountPlanLocationID, string extraFields, string extraFrom, string extraWhere)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.SearchCountDetailStockDiff(frm, CountPlanID, CountPlanLocationID, extraFields, extraFrom, extraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCountDetailStockDiff(ILVisionForm frm, int CountPlanID, int[] CountPlanLocationID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.SearchCountDetailStockDiff(frm, CountPlanID, CountPlanLocationID);
		}
		DataSet result = default;
		return result;
	}

	public int DeleteDetailStock(ILVisionForm frm, string[] IDs)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteDetailStock(frm, IDs) ?? num;
	}

	public DataSet RF_FindDtlStockContainerSSCC(ILVisionForm frm, int PlanID, int CountNumber, string SSCC)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.RF_FindDtlStockContainerSSCC(frm, PlanID, CountNumber, SSCC);
		}
		DataSet result = default;
		return result;
	}

	public int RF_UpdateCountContainer(ILVisionForm frm, int CountID, string sscc, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsStockAttrValues)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountContainer(frm, CountID, sscc, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsStockAttrValues) ?? num;
	}

	public int RF_UpdateCountPlanTables(ILVisionForm frm, int CountID, int ProductID, double Quantity, int ItemUnitID, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsStockAttrValues)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountPlanTables(frm, CountID, ProductID, Quantity, ItemUnitID, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsStockAttrValues) ?? num;
	}

	public int RF_UpdateCountPlanTables(ILVisionForm frm, int CountID, int ProductID, double Quantity, int ItemUnitID, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsStockAttrValues, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountPlanTables(frm, CountID, ProductID, Quantity, ItemUnitID, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsStockAttrValues, dsSerialNumbers) ?? num;
	}

	public int RF_UpdateCountDtlStockTables(ILVisionForm frm, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsCountDtlStock, DataSet dsCountDtlStockPackType, DataSet dsCountDtlStockAttrValues, DataSet dsCountDtlStockContainer)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountDtlStockTables(frm, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsCountDtlStock, dsCountDtlStockPackType, dsCountDtlStockAttrValues, dsCountDtlStockContainer) ?? num;
	}

	public int RF_UpdateCountDtlStockTables(ILVisionForm frm, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsCountDtlStock, DataSet dsCountDtlStockPackType, DataSet dsCountDtlStockAttrValues, DataSet dsCountDtlStockContainer, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountDtlStockTables(frm, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsCountDtlStock, dsCountDtlStockPackType, dsCountDtlStockAttrValues, dsCountDtlStockContainer, dsSerialNumbers) ?? num;
	}

	public int RF_UpdateCountDtlStockTables(ILVisionForm frm, ref int MenuTask, int CountNumber, DataSet dsCountPlan, DataSet dsCountPlanLocation, DataSet dsCountDtlStock, DataSet dsCountDtlStockPackType, DataSet dsCountDtlStockAttrValues, DataSet dsCountDtlStockContainer, DataSet dsSerialNumbers, DataSet dsCountDtlStockAttrValuesEx)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountDtlStockTables(frm, ref MenuTask, CountNumber, dsCountPlan, dsCountPlanLocation, dsCountDtlStock, dsCountDtlStockPackType, dsCountDtlStockAttrValues, dsCountDtlStockContainer, dsSerialNumbers, dsCountDtlStockAttrValuesEx) ?? num;
	}

	public int RF_UpdateCountPlanStatus(ILVisionForm frm, int PlanID, int PlanCountNumber, int LocCountNumber, int LocationID, [Optional][DefaultParameterValue("")] string StatusCode, [Optional][DefaultParameterValue(false)] bool bUpdateCntLocStatus, [Optional][DefaultParameterValue(false)] ref bool bCountCompleted)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.RF_UpdateCountPlanStatus(frm, PlanID, PlanCountNumber, LocCountNumber, LocationID, StatusCode, bUpdateCntLocStatus, ref bCountCompleted) ?? num;
	}

	public int UpdateCountContainer(ILVisionForm frm, int CountContainerID, string sscc)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountContainer(frm, CountContainerID, sscc) ?? num;
	}

	public int DeleteCountContainer(ILVisionForm frm, string CountContainerIDs)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountContainer(frm, CountContainerIDs) ?? num;
	}

	public int OpenCountDetailStockTables(ILVisionForm frm, int CountStockID, ref DataSet dsCountDtlStock, ref DataSet dsCountDtlStockPackType, ref DataSet dsCountDtlStockAttrValues, ref DataSet dsCountDtlStockContainer, int detailStockPackTypeID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountDetailStockTables(frm, CountStockID, ref dsCountDtlStock, ref dsCountDtlStockPackType, ref dsCountDtlStockAttrValues, ref dsCountDtlStockContainer, detailStockPackTypeID) ?? num;
	}

	public int OpenCountDetailStockTables(ILVisionForm frm, int CountStockID, ref DataSet dsCountDtlStock, ref DataSet dsCountDtlStockPackType, ref DataSet dsCountDtlStockAttrValues, ref DataSet dsCountDtlStockContainer, int detailStockPackTypeID, ref DataSet dsCountDtlStockAttrValuesEx)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountDetailStockTables(frm, CountStockID, ref dsCountDtlStock, ref dsCountDtlStockPackType, ref dsCountDtlStockAttrValues, ref dsCountDtlStockContainer, detailStockPackTypeID, ref dsCountDtlStockAttrValuesEx) ?? num;
	}

	public int OpenCountDetailStockTables(ILVisionForm frm, int CountStockID, ref DataSet dsCountDtlStock, ref DataSet dsCountDtlStockPackType, ref DataSet dsCountDtlStockAttrValues, ref DataSet dsCountDtlStockContainer)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountDetailStockTables(frm, CountStockID, ref dsCountDtlStock, ref dsCountDtlStockPackType, ref dsCountDtlStockAttrValues, ref dsCountDtlStockContainer) ?? num;
	}

	public bool FixVariant(ILVisionForm frm, ref DataSet dsCountDtlStockContainer, ref DataSet dsCountDtlStock, ref DataSet dsCountDtlStockPackType, ref DataSet dsCountDtlStockAttrValues, ref DataSet dsStockAttrValuesEx)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		return count.FixVariant(frm, ref dsCountDtlStockContainer, ref dsCountDtlStock, ref dsCountDtlStockPackType, ref dsCountDtlStockAttrValues, ref dsStockAttrValuesEx);
	}

	public int UpdateCountDetailStockTables(ILVisionForm frm, DataSet dsCountDtlStock, DataSet dsCountDtlStockPackType, DataSet dsCountDtlStockAttrValues, DataSet dsCountDtlStockContainer)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStockTables(frm, dsCountDtlStock, dsCountDtlStockPackType, dsCountDtlStockAttrValues, dsCountDtlStockContainer) ?? num;
	}

	public int UpdateCountDetailStockTables(ILVisionForm frm, DataSet dsCountDtlStock, DataSet dsCountDtlStockPackType, DataSet dsCountDtlStockAttrValues, DataSet dsCountDtlStockContainer, DataSet dsCountDtlStockAttrValuesEx)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStockTables(frm, dsCountDtlStock, dsCountDtlStockPackType, dsCountDtlStockAttrValues, dsCountDtlStockContainer, dsCountDtlStockAttrValuesEx) ?? num;
	}

	public int InsertCountDetailContainer(ILVisionForm frm, int PlanID, int LocationID, int CountNumber, int CountPlanLocID, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.InsertCountDetailContainer(frm, PlanID, LocationID, CountNumber, CountPlanLocID, ref ds) ?? num;
	}

	public int InsertCountContainer(ILVisionForm frm, int PlanID, int LocationID, int CountNumber, int CountPlanLocID, string sscc)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.InsertCountContainer(frm, PlanID, LocationID, CountNumber, CountPlanLocID, sscc) ?? num;
	}

	public int LocationsLockingUnLock(ILVisionForm frm, DataSet dsCountPlan, DataSet dsCountPlanLocation, bool bUnLock = false)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.LocationsLockingUnLock(frm, dsCountPlan, dsCountPlanLocation, bUnLock) ?? num;
	}

	public DataSet CheckCountStatus(ILVisionForm frm, int PlanID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CheckCountStatus(frm, PlanID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCountPlanLocDs(int PlanID, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountPlanLocDs(PlanID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int LocLockUnLock(ILVisionForm frm, string LocationIDs = "", int PlanID = -1, int PlanCountNumber = -1, bool bUnLock = false)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.LocLockUnLock(frm, LocationIDs, PlanID, PlanCountNumber, bUnLock) ?? num;
	}

	public DataSet CheckCountNumber(ILVisionForm frm, int PlanID, int LocationID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CheckCountNumber(frm, PlanID, LocationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CheckLocationCommitment(ILVisionForm frm, int PlanID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CheckLocationCommitment(frm, PlanID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnPlanCounts(ILVisionForm frm, int PlanID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnPlanCounts(frm, PlanID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCountStockAttrValueInfo(int PlanID, string CountStockIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountStockAttrValueInfo(PlanID, CountStockIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnPlanLocations(ILVisionForm frm, int PlanID, int CountNumber, int LocationID = -1)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnPlanLocations(frm, PlanID, CountNumber, LocationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnCountContainerEmpty(ILVisionForm frm, int PlanID, int CountNumber, int LocationID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnCountContainerEmpty(frm, PlanID, CountNumber, LocationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnCountContainer(ILVisionForm frm, int PlanID, int CountNumber, int LocationID, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnCountContainer(frm, PlanID, CountNumber, LocationID, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnCountDtlStock(ILVisionForm frm, int PlanID, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnCountDtlStock(frm, PlanID, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ReturnCountStock(ILVisionForm frm, int PlanID, int CountNumber, int LocationID, [Optional][DefaultParameterValue(-1)] ref int DetailCountingLed, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.ReturnCountStock(frm, PlanID, CountNumber, LocationID, ref DetailCountingLed, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCountStock(ILVisionForm frm, int CountStockID, double Quantity)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountStock(frm, CountStockID, Quantity) ?? num;
	}

	public int UpdateCountStock(ILVisionForm frm, int CountStockID, double Quantity, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountStock(frm, CountStockID, Quantity, dsSerialNumbers) ?? num;
	}

	public int AppendCountStock(ILVisionForm frm, int CountStockID, double Quantity)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.AppendCountStock(frm, CountStockID, Quantity) ?? num;
	}

	public int AppendCountStock(ILVisionForm frm, int CountStockID, double Quantity, DataSet dsSerialNumbers)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.AppendCountStock(frm, CountStockID, Quantity, dsSerialNumbers) ?? num;
	}

	public int UpdateCountDetailStock(bool Append, ILVisionForm frm, int CountDetailStockID, double Quantity, double CUQuantity)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStock(Append, frm, CountDetailStockID, Quantity, CUQuantity) ?? num;
	}

	public int UpdateCountDetailStock(bool Append, ILVisionForm frm, int CountDetailStockID, double Quantity, double CUQuantity, int topItemUnitID, AlternateUnits pAlternate)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStock(Append, frm, CountDetailStockID, Quantity, CUQuantity, topItemUnitID, pAlternate) ?? num;
	}

	public int UpdateCountDetailStock(bool Append, ILVisionForm frm, int CountDetailStockID, double Quantity, double CUQuantity, int topItemUnitID, AlternateUnits pAlternate, DataSet dsSerialNumber)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStock(Append, frm, CountDetailStockID, Quantity, CUQuantity, topItemUnitID, pAlternate, dsSerialNumber) ?? num;
	}

	public int UpdateCountDetailStock(bool Append, ILVisionForm frm, int CountDetailStockID, double Quantity, double CUQuantity, int topItemUnitID, AlternateUnits pAlternate, DataSet dsSerialNumber, DataSet dsCountDtlStockAttrValuesEx)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStock(Append, frm, CountDetailStockID, Quantity, CUQuantity, topItemUnitID, pAlternate, dsSerialNumber, dsCountDtlStockAttrValuesEx) ?? num;
	}

	public int UpdateCountDetailStock(ILVisionForm frm, int CountDetailStockID, double Quantity)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountDetailStock(frm, CountDetailStockID, Quantity) ?? num;
	}

	public int DeleteCountStockRow(ILVisionForm frm, string CountStockIDs)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountStockRow(frm, CountStockIDs) ?? num;
	}

	public int DeleteCountDetailStockRow(ILVisionForm frm, int CountDetailStockID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.DeleteCountDetailStockRow(frm, CountDetailStockID) ?? num;
	}

	public int InsertCountRow(ILVisionForm frm, int PlanID, string Location, int CountNumber)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.InsertCountRow(frm, PlanID, Location, CountNumber) ?? num;
	}

	public bool OpenCountStockDatasets(ILVisionForm frm, int CountStockID, ref DataSet dsCountStock, ref DataSet dsCountStockAttrValues)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenCountStockDatasets(frm, CountStockID, ref dsCountStock, ref dsCountStockAttrValues) ?? flag;
	}

	public int UpdateCountStockDatasets(ILVisionForm frm, DataSet dsCountStock, DataSet dsCountStockAttrValues)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCountStockDatasets(frm, dsCountStock, dsCountStockAttrValues) ?? num;
	}

	public DataSet CountPlanInfo(ILVisionForm frm, int PlanID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountPlanInfo(frm, PlanID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CountPlanLocationInfo(ILVisionForm frm, int PlanID)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.CountPlanLocationInfo(frm, PlanID);
		}
		DataSet result = default;
		return result;
	}

	public bool ReturnCountStockDatasets(ILVisionForm frm, int CountID, int CountNumber, int ProductID, int ItemUnitID, DataSet dsPnlCntStkAttrValues, ref int CountStockID, object MyCountStockID = null)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.ReturnCountStockDatasets(frm, CountID, CountNumber, ProductID, ItemUnitID, dsPnlCntStkAttrValues, ref CountStockID, RuntimeHelpers.GetObjectValue(MyCountStockID)) ?? flag;
	}

	public bool ReturnCountDetailStockDatasets(ILVisionForm frm, int PlanID, int LocationID, int CountNumber, int ProductID, int ItemUnitID, string SSCC, string ExcSSCC, DataSet dsPnlCntStkAttrValues, ref int CountStockID, object MyCountStockID)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.ReturnCountDetailStockDatasets(frm, PlanID, LocationID, CountNumber, ProductID, ItemUnitID, SSCC, ExcSSCC, dsPnlCntStkAttrValues, ref CountStockID, RuntimeHelpers.GetObjectValue(MyCountStockID)) ?? flag;
	}

	public bool ReturnCountDetailStockDatasets(ILVisionForm frm, int PlanID, int LocationID, int CountNumber, int ProductID, int ItemUnitID, string SSCC, string ExcSSCC, DataSet dsPnlCntStkAttrValues, ref int CountStockID, object MyCountStockID, object reserveID, object unsuitID)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.ReturnCountDetailStockDatasets(frm, PlanID, LocationID, CountNumber, ProductID, ItemUnitID, SSCC, ExcSSCC, dsPnlCntStkAttrValues, ref CountStockID, RuntimeHelpers.GetObjectValue(MyCountStockID), RuntimeHelpers.GetObjectValue(reserveID), RuntimeHelpers.GetObjectValue(unsuitID)) ?? flag;
	}

	public DataSet InsertAndReturnCount(ILVisionForm frm, int PlanID, int LocationID, int CountNumber, int CountPlanLocID, ref int CountID, ref bool bNewCount)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.InsertAndReturnCount(frm, PlanID, LocationID, CountNumber, CountPlanLocID, ref CountID, ref bNewCount);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCountByLocationIDs(int planID, string[] CountLocIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCountByLocationIDs(planID, CountLocIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCount(string[] clcIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ICount count = (ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs);
		if (count != null)
		{
			return count.OpenCount(clcIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCount(ILVisionForm frm, ref DataSet dsCountPlanLocation, ref DataSet dsCount, bool bUnLock = false)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.UpdateCount(frm, ref dsCountPlanLocation, ref dsCount, bUnLock) ?? num;
	}

	public int OpenPendingLocations(int planID, ref DataSet dsCountPlanLocation, ref DataSet dsCount, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.OpenPendingLocations(planID, ref dsCountPlanLocation, ref dsCount, frm) ?? num;
	}

	public int CreateCountPlan(ILVisionForm frm, DataSet dsCountPlan, ref DataSet dsCntPlanLoc, int LocationID, int CountNumber)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.CreateCountPlan(frm, dsCountPlan, ref dsCntPlanLoc, LocationID, CountNumber) ?? num;
	}

	public int CreateCountPlan(ILVisionForm frm, DataSet dsCountPlan, ref DataSet dsCntPlanLoc, int LocationID, int CountNumber, int ProductID)
	{
		object oArgs = null;
		int num = default;
		return ((ICount)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COUNT, ref oArgs))?.CreateCountPlan(frm, dsCountPlan, ref dsCntPlanLoc, LocationID, CountNumber, ProductID) ?? num;
	}
}
