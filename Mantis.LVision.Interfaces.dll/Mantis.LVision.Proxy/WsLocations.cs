using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLocations
{
	public DataSet OpenZoneByLocationIDs(string LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenZoneByLocationIDs(LocationIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationBuilding(ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationBuilding(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ManageLocationBuilding(ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.ManageLocationBuilding(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationBuildingbyID(int LocationBuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationBuildingByID(LocationBuildingID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocBuilding(ref DataSet dsBld, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocBuilding(ref dsBld, frm) ?? num;
	}

	public bool CheckForBuildingLocations(int BuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.CheckForBuildingLocations(BuildingID, frm) ?? flag;
	}

	public DataSet OpenLocationBuffer(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationBuffer(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocAttrCapacity(int[] locationids, ref int ProductAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		object[] array = new object[3] { locationids, ProductAttributeID, frm };
		DataSet result = (DataSet)location.GetType().GetMethod("OpenLocAttrCapacityMultiple").Invoke(location, array);
		ProductAttributeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[1]));
		return result;
	}

	public DataSet OpenLocationZones(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		return (DataSet)location.GetType().GetMethod("OpenLocationZonesMultiple").Invoke(location, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocStockAttrValue(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		return (DataSet)locationInfo.GetType().GetMethod("OpenLocStockAttrValueMultiple").Invoke(locationInfo, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocProdConstraint(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		return (DataSet)locationInfo.GetType().GetMethod("OpenLocProdConstraintMultiple").Invoke(locationInfo, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocProdAttrValue(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		return (DataSet)locationInfo.GetType().GetMethod("OpenLocProdAttrValueMultiple").Invoke(locationInfo, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocAttrConstraintByLocationID(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		return (DataSet)locationInfo.GetType().GetMethod("OpenLocAttrConstraintByLocationIDMultiple").Invoke(locationInfo, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocAttrCoexistByLocationID(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		return (DataSet)locationInfo.GetType().GetMethod("OpenLocAttrCoexistByLocationIDMultiple").Invoke(locationInfo, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocPackType(List<int> locationid, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		return (DataSet)location.GetType().GetMethod("OpenLocPackTypeMultiple").Invoke(location, new object[2] { locationid, frm });
	}

	public DataSet OpenLocationTable(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		return (DataSet)location.GetType().GetMethod("OpenLocationTableMultiple").Invoke(location, new object[2] { LocationID, frm });
	}

	public DataSet OpenLocationBuffer(int[] LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		return (DataSet)location.GetType().GetMethod("OpenLocationBufferMultiple").Invoke(location, new object[2] { LocationID, frm });
	}

	public int UpdateLocationBuffer(DataSet dsLocationBuffer, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocationBuffer(dsLocationBuffer, frm) ?? num;
	}

	public int UpdateLocationCombinationMeasureID(string locationIDs, int combinationMeasureID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocationCombinationMeasureID(locationIDs, combinationMeasureID, frm) ?? num;
	}

	public bool OpenLocDimComboDatasets(int LocationID, ref DataSet dsLocDimCombo, ref DataSet dsLocDimComboItem, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.OpenLocDimComboDatasets(LocationID, ref dsLocDimCombo, ref dsLocDimComboItem, frm) ?? flag;
	}

	public int UpdateLocDimComboDatasets(DataSet dsLocDimCombo, DataSet dsLocDimComboItem, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocDimComboDatasets(dsLocDimCombo, dsLocDimComboItem, frm) ?? num;
	}

	public DataSet OpenLocationByCode(string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByCode(LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool IsLocationCodeExists(string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.IsLocationCodeExists(LocationCode, frm) ?? flag;
	}

	public DataSet OpenLocationByLS(ILVisionForm frm, string code, int logistSiteID)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByLS(frm, code, logistSiteID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationCodes(string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationCodes(LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationCodes(string LocationCode, int LogistUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationCodes(LocationCode, LogistUnitID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationCodes(string LocationCode, int buildingID, string sector, int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationCodes(LocationCode, buildingID, sector, StorageSystemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLocationID(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.SearchLocationID(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLocation(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.SearchLocation(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLocation(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.SearchLocation(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLocationPTL(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.SearchLocationPTL(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByIDs(string LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByIDs(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationTable(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationTable(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocation(ref DataSet dsLoc, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocation(ref dsLoc, frm) ?? num;
	}

	public int UpdateLocationDatasets(ref DataSet dsLocation, ref DataSet dsLocAttrCoexist, ref DataSet dsLocAttrConstraint, ref DataSet dsLocProdConstraint, ref DataSet dsLocPackTypes, ref DataSet dsLocTransactionType, ref DataSet dsLocProdAttrValue, ref DataSet dsLocStockAttrValue, ref DataSet dsLocZone, ref DataSet dsLocDimCombo, ref DataSet dsLocDimComboItem, ref DataSet dsLocReplLoc, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsLocationBuffer)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocationDatasets(dsLocation, dsLocAttrCoexist, dsLocAttrConstraint, dsLocProdConstraint, dsLocPackTypes, dsLocTransactionType, dsLocProdAttrValue, dsLocStockAttrValue, dsLocZone, dsLocDimCombo, dsLocDimComboItem, dsLocReplLoc, frm, dsLocationBuffer) ?? num;
	}

	public int UpdateLocationDatasets(DataSet dsLocation, DataSet dsLocAttrCoexist, DataSet dsLocAttrConstraint, DataSet dsLocProdConstraint, DataSet dsLocPackTypes, DataSet dsLocTransactionType, DataSet dsLocProdAttrValue, DataSet dsLocStockAttrValue, DataSet dsLocZone, DataSet dsLocDimCombo, DataSet dsLocDimComboItem, DataSet dsLocReplLoc, ILVisionForm frm, DataSet dsLocationBuffer, DataSet dsLocAttrCapacity)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocationDatasets(dsLocation, dsLocAttrCoexist, dsLocAttrConstraint, dsLocProdConstraint, dsLocPackTypes, dsLocTransactionType, dsLocProdAttrValue, dsLocStockAttrValue, dsLocZone, dsLocDimCombo, dsLocDimComboItem, dsLocReplLoc, frm, dsLocationBuffer, dsLocAttrCapacity) ?? num;
	}

	public DataSet OpenLocAttrCapacity(int locationid, ref int ProductAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocAttrCapacity(locationid, ref ProductAttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocAttrCapacities(int[] locationids, ref int ProductAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocAttrCapacities(locationids, ref ProductAttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocAttrCapacity(ref DataSet ChangedDatasetIN, int ProductAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocAttrCapacity(ref ChangedDatasetIN, ProductAttributeID, frm) ?? num;
	}

	public DataSet OpenLocPackType(int locationid, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocPackType(locationid, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocPackTypeByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocPackTypeByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocPackType(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocPackType(ref ChangedDatasetIN, frm) ?? num;
	}

	public int UpdateERPStore(ref DataSet ChangedDataset, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateERPStore(ref ChangedDataset, args) ?? num;
	}

	public DataSet OpenERPStore(ILVisionForm args)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenERPStore(args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocAttrCoexist(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocAttrCoexist(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocAttrCoexistByLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocAttrCoexistByLocationID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocAttrCoExist(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocAttrCoExist(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenLocAttrConstraint(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocAttrConstraint(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocAttrConstraintByLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocAttrConstraintByLocationID(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocAttrConstraint(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocAttrConstraint(ref ChangedDatasetIN, frm) ?? num;
	}

	public bool ProductHasOtherLocProdContraints(string checkForLocPickingType, int checkForProductID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.ProductHasOtherLocProdContraints(checkForLocPickingType, checkForProductID, frm) ?? flag;
	}

	public DataSet OpenLocLockReason(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocLockReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocLockReasonByID(int LockReasonID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocLockReasonByID(LockReasonID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocLockReason(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocLockReason(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenLocPickingType(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocPickingType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocPickingTypeByID(int PickingTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocPickingTypeByID(PickingTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocPickingType(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocPickingType(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenLocProdAttrValue(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocProdAttrValue(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocProdAttrValue(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocProdAttrValue(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenLocProdConstraint(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocProdConstraint(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocProdConstraint(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocProdConstraint(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenLocStockAttrValue(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocStockAttrValue(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocStockAttrValue(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocStockAttrValue(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenCapacityStatus(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenCapacityStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCapacityStatusByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenCapacityStatusByCode(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByCapacityStatus(string CapacityStatusCode, string BuildingCode, string ZoneCode, string SectorCode, ILVisionForm frm, string ExtraWhere, string ExtraFrom, string ExtraOrderBy)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationByCapacityStatus(CapacityStatusCode, BuildingCode, ZoneCode, SectorCode, frm, ExtraWhere, ExtraFrom, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByCapacityStatus(string CapacityStatusCode, string BuildingCode, string ZoneCode, string SectorCode, ILVisionForm frm, string ExtraWhere)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationByCapacityStatus(CapacityStatusCode, BuildingCode, ZoneCode, SectorCode, frm, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public bool allowLocDepositorChange(int[] LocationIDs, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.AllowLocDepositorChange(LocationIDs, DepositorID, frm) ?? flag;
	}

	public DataSet OpenTransactionType(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenTransactionType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTransactionTypeByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenTransactionTypeByCode(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocTransactionTypeInfo(ILVisionForm frm, int[] locationIDs)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocTransactionTypeInfo(frm, locationIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocTransactionTypeInfo(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocTransactionTypeInfo(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocTransactionType(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocTransactionType(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocTransactionType(ref DataSet ChangedDataset, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocTransactionType(ref ChangedDataset, frm) ?? num;
	}

	public DataSet OpenLocationByReceivingLed(int ReceivingLED, string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationByReceivingLed(ReceivingLED, LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationBySendingLED(int SendingLED, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationBySendingLED(SendingLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByDamageLED(int DamageLED, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationByDamageLED(DamageLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByReturnsLED(int ReturnsLED, string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationByReturnsLED(ReturnsLED, LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackingLocations(string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenPackingLocations(LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationBySpecialLeds(int ReceivingLED, int ReturnsLED, int SendingLED, int PickingLED, int PackingLED, int SortingLED, int RepackingLED, string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.OpenLocationBySpecialLeds(ReceivingLED, ReturnsLED, SendingLED, PickingLED, PackingLED, SortingLED, RepackingLED, LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocCodeComponent(ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocCodeComponent(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSectorsEx(ILVisionForm frm, SectorSearch param)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenSectorsEx(frm, param);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSectors(int BuildingID, int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenSectors(BuildingID, StorageSystemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSectorsByCode(string SectorCode, int BuildingID, int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenSectorsByCode(SectorCode, BuildingID, StorageSystemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStorageSystemsByBuildingID(int BuildingID, ILVisionForm frm, int ZoneID)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenStorageSystemsByBuildingID(BuildingID, frm, ZoneID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenZonesByBuildingID(int BuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenZonesByBuildingID(BuildingID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStorageSystemsByBuildingID(int BuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenStorageSystemsByBuildingID(BuildingID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenLocationDatasets(List<int> LocationID, ref DataSet dsLocation, ref DataSet dsLocAttrCoexist, ref DataSet dsLocAttrConstraint, ref DataSet dsLocProdAttrValue, ref DataSet dsLocProdConstraint, ref DataSet dsLocStockAttrValue, ref DataSet dsLocPackType, ref DataSet dsLocTransactionType, ref DataSet dsLocZone, ref DataSet dsLocDimCombo, ref DataSet dsLocDimComboItem, ref DataSet dsLocReplLoc, ILVisionForm frm, ref DataSet dsLocationBuffer, ref DataSet dsLocAttrCapacity)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.OpenLocationDatasets(LocationID, ref dsLocation, ref dsLocAttrCoexist, ref dsLocAttrConstraint, ref dsLocProdAttrValue, ref dsLocProdConstraint, ref dsLocStockAttrValue, ref dsLocPackType, ref dsLocTransactionType, ref dsLocZone, ref dsLocDimCombo, ref dsLocDimComboItem, ref dsLocReplLoc, frm, ref dsLocationBuffer, ref dsLocAttrCapacity) ?? flag;
	}

	public bool OpenLocationDatasets(int LocationID, ref DataSet dsLocation, ref DataSet dsLocAttrCoexist, ref DataSet dsLocAttrConstraint, ref DataSet dsLocProdAttrValue, ref DataSet dsLocProdConstraint, ref DataSet dsLocStockAttrValue, ref DataSet dsLocPackType, ref DataSet dsLocTransactionType, ref DataSet dsLocZone, ref DataSet dsLocDimCombo, ref DataSet dsLocDimComboItem, ref DataSet dsLocReplLoc, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsLocationBuffer)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.OpenLocationDatasets(LocationID, ref dsLocation, ref dsLocAttrCoexist, ref dsLocAttrConstraint, ref dsLocProdAttrValue, ref dsLocProdConstraint, ref dsLocStockAttrValue, ref dsLocPackType, ref dsLocTransactionType, ref dsLocZone, ref dsLocDimCombo, ref dsLocDimComboItem, ref dsLocReplLoc, frm, ref dsLocationBuffer) ?? flag;
	}

	public bool OpenLocationDatasets(int LocationID, ref DataSet dsLocation, ref DataSet dsLocAttrCoexist, ref DataSet dsLocAttrConstraint, ref DataSet dsLocProdAttrValue, ref DataSet dsLocProdConstraint, ref DataSet dsLocStockAttrValue, ref DataSet dsLocPackType, ref DataSet dsLocTransactionType, ref DataSet dsLocZone, ref DataSet dsLocDimCombo, ref DataSet dsLocDimComboItem, ref DataSet dsLocReplLoc, ILVisionForm frm, ref DataSet dsLocationBuffer, ref DataSet dsLocAttrCapacity)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.OpenLocationDatasets(LocationID, ref dsLocation, ref dsLocAttrCoexist, ref dsLocAttrConstraint, ref dsLocProdAttrValue, ref dsLocProdConstraint, ref dsLocStockAttrValue, ref dsLocPackType, ref dsLocTransactionType, ref dsLocZone, ref dsLocDimCombo, ref dsLocDimComboItem, ref dsLocReplLoc, frm, ref dsLocationBuffer, ref dsLocAttrCapacity) ?? flag;
	}

	public DataSet OpenZone(ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenZone(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateZone(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateZone(ref ds, frm) ?? num;
	}

	public int SuggestSectorCode(int StorageSystemID, int BuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.SuggestSectorCode(StorageSystemID, BuildingID, frm) ?? num;
	}

	public DataSet OpenLocationSector(int StorageSystemID, int BuildingID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationSector(StorageSystemID, BuildingID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocPutSuggestion(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocPutSuggestion(ref ds, frm) ?? num;
	}

	public DataSet OpenLocPutSuggestion(string LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocPutSuggestion(LocationIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLocPutSuggestion(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.SearchLocPutSuggestion(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public void ValidateLocPutSuggestion(ref DataSet dsLocPutSuggestion, ILVisionForm frm)
	{
		object oArgs = null;
		((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.ValidateLocPutSuggestion(ref dsLocPutSuggestion, frm);
	}

	public DataSet OpenFinalPickLocation(string LocationCode, ILVisionForm frm, string extrafrom, string extrawhere, string extraorderby)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenFinalPickLocation(LocationCode, frm, extrafrom, extrawhere, extraorderby);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFinalPickLocation(string LocationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenFinalPickLocation(LocationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet VSL_FindLocation(int buildingID, int sectorID, string sectorCode, int StorageSystemID, int side, string columnCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.VSL_FindLocation(buildingID, sectorID, sectorCode, StorageSystemID, side, columnCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByBuildingID(int buildingID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByBuildingID(buildingID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByBuildingID(int buildingID, string locationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByBuildingID(buildingID, locationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocationByBuildingID(int buildingID, string sector, int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationByBuildingID(buildingID, sector, StorageSystemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetLocationByBuildingID(int buildingID, string sector, int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.GetLocationByBuildingID(buildingID, sector, StorageSystemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetLocationByBuildingID(int buildingID, string sector, int StorageSystemID, ILVisionForm frm, int Side)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.GetLocationByBuildingID(buildingID, sector, StorageSystemID, frm, Side);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetLocationByBuildingID(int buildingID, string sector, int StorageSystemID, ILVisionForm frm, int Side, int SectorID)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.GetLocationByBuildingID(buildingID, sector, StorageSystemID, frm, Side, SectorID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocationsReplenishmentType(string ids, int ReplenishmentType, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsReplenishmentType(ids, ReplenishmentType, frm) ?? num;
	}

	public int UpdateLocationsColumn(string ids, int Column, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsColumn(ids, Column, frm) ?? num;
	}

	public int UpdateLocationsTypicalLevel(string ids, int level, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsTypicalLevel(ids, level, frm) ?? num;
	}

	public int UpdateLocationsLevel(string ids, int level, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsLevel(ids, level, frm) ?? num;
	}

	public int UpdateLocationsPickingType(string ids, string pickingTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsPickingType(ids, pickingTypeID, frm) ?? num;
	}

	public int UpdateLocationsCapacityStatus(string ids, string CapacityStatusID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsCapacityStatus(ids, CapacityStatusID, frm) ?? num;
	}

	public int UpdateLocationsLockReason(string ids, string LockReasonID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationsLockReason(ids, LockReasonID, frm) ?? num;
	}

	public bool ValidateClarkAccess(int LocationID, string strClarkCretiria, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.ValidateClarkAccess(LocationID, strClarkCretiria, frm) ?? flag;
	}

	public DataSet OpenLocationPrintLabel(int locationID, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationPrintLabel(locationID, frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public int GetBuildingID(string buildingCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.GetBuildingID(buildingCode, frm) ?? num;
	}

	public int UpdateLocationOutBoundPolicy(string LocationIDs, int InitialNumber, bool AutoIncrement, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationOutBoundPolicy(LocationIDs, InitialNumber, AutoIncrement, frm) ?? num;
	}

	public int UpdateLocationInBoundPolicy(string LocationIDs, int InitialNumber, bool AutoIncrement, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs))?.UpdateLocationInBoundPolicy(LocationIDs, InitialNumber, AutoIncrement, frm) ?? num;
	}

	public int[] GetLocOutboundPriorities(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.GetLocOutboundPriorities(LocationIDs, frm);
		}
		int[] result = default;
		return result;
	}

	public int[] GetLocInboundPriorities(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.GetLocInboundPriorities(LocationIDs, frm);
		}
		int[] result = default;
		return result;
	}

	public DataSet OpenReplenishmentLocations(string locationCode, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenReplenishmentLocations(locationCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductPickLocation(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenProductPickLocation(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet VSL_GetLocationsInfo(ILVisionForm frm, int[] locations)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_GetLocationsInfo(frm, locations);
		}
		DataSet result = default;
		return result;
	}

	public int[] VSL_GetSectorSides(ILVisionForm frm, int BuildingID, int StorageSystemID, string SectorCode)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_GetSectorSides(frm, BuildingID, StorageSystemID, SectorCode);
		}
		int[] result = default;
		return result;
	}

	public DataSet VSL_GetLocationByProductID(ILVisionForm frm, int[] ProductID)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_GetLocationByProductID(frm, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet VSL_GetLocationFromLog(ILVisionForm frm, string fromDate, string todate, int[] TransactionTypeID, int[] UserID)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_GetLocationFromLog(frm, fromDate, todate, TransactionTypeID, UserID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet VSL_GetLocationFromLog(ILVisionForm frm, string fromDate, string todate, int[] TransactionTypeID, int[] UserID, List<int> buildings)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_GetLocationFromLog(frm, fromDate, todate, TransactionTypeID, UserID, buildings);
		}
		DataSet result = default;
		return result;
	}

	public string GetLocationCode(ILVisionForm frm, int locationID)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.GetLocationCode(frm, locationID);
		}
		string result = default;
		return result;
	}

	public DataSet GetLocationProductConstraint(ILVisionForm frm, int ProductID, int DepositorID)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.GetLocationProductConstraint(frm, ProductID, DepositorID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetLocationProductConstraint(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.GetLocationProductConstraint(frm, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet VSL_LocationTransactionTypes(ILVisionForm frm)
	{
		object oArgs = null;
		ILocationInfo locationInfo = (ILocationInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_INFO, ref oArgs);
		if (locationInfo != null)
		{
			return locationInfo.VSL_LocationTransactionTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocPTLAddress(int[] LocationIDs, string StartPTLAddress, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocPTLAddress(LocationIDs, StartPTLAddress, frm) ?? num;
	}

	public int UpdateBatchPTLAddress(int[] LocationIDs, string BatchPTLAddress, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateBatchPTLAddress(LocationIDs, BatchPTLAddress, frm) ?? num;
	}

	public int UpdateBRCPTLAddress(int[] LocationIDs, string BatchPTLAddress, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateBRCPTLAddress(LocationIDs, BatchPTLAddress, frm) ?? num;
	}

	public int DeleteLocPTLAddress(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.DeleteLocPTLAddress(LocationIDs, frm) ?? num;
	}

	public int DeleteBatchPTLAddress(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.DeleteBatchPTLAddress(LocationIDs, frm) ?? num;
	}

	public int DeleteBRCPTLAddress(int[] LocationIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.DeleteBRCPTLAddress(LocationIDs, frm) ?? num;
	}

	public DataSet OpenLocationZones(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		ILocation location = (ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs);
		if (location != null)
		{
			return location.OpenLocationZones(LocationID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateLocationZones(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILocation)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION, ref oArgs))?.UpdateLocationZones(ds, frm) ?? num;
	}
}
