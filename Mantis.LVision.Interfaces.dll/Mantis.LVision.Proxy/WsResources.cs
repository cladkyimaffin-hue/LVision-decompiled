using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsResources
{
	public bool OpenClarkDatasets(int ClarkID, ref DataSet dsClark, ref DataSet dsClarkUser, ref DataSet dsClarkAccessibility, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenClarkDatasets(ClarkID, ref dsClark, ref dsClarkUser, ref dsClarkAccessibility, frm) ?? flag;
	}

	public DataSet OpenClark(int InactiveLed, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClark(InactiveLed, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkAccessibility(int ClarkID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkAccessibility(ClarkID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkbyID(int ClarkID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkByID(ClarkID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkbyCode(string ClarkCode, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkByCode(ClarkCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTrailerByTractorID(int TractorTruckID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTrailerByTractorID(TractorTruckID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateClarkDatasets(ref DataSet dsClark, ref DataSet dsClarkUser, ref DataSet dsClarkAccessibility, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateClarkDatasets(dsClark, dsClarkUser, dsClarkAccessibility, frm) ?? num;
	}

	public int UpdateClark(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateClark(ds, frm) ?? num;
	}

	public bool OpenClarkModelDatasets(int ClarkModelID, ref DataSet dsClarkModel, ref DataSet dsClarkModelPackType, ref DataSet dsClarkModelSSLevel, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenClarkModelDatasets(ClarkModelID, ref dsClarkModel, ref dsClarkModelPackType, ref dsClarkModelSSLevel, frm) ?? flag;
	}

	public int UpdateClarkModel(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateClarkModel(ref ds, frm) ?? num;
	}

	public int UpdateClarkModelDatasets(ref DataSet dsClarkModel, ref DataSet dsClarkModelPackType, ref DataSet dsClarkModelSSLevel, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateClarkModelDatasets(dsClarkModel, dsClarkModelPackType, dsClarkModelSSLevel, frm) ?? num;
	}

	public DataSet OpenClarkModel(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkModel(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkModelPackType(int ModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkModelPackType(ModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkModelUser(int ModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkModelUser(ModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkUser(int ClarkID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkUser(ClarkID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckType(ILVisionForm frm, int TransportMeanTypeID)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckType(frm, TransportMeanTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckType(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckTypeByID(int TruckTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckTypeByID(TruckTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTruckType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckType(ds, frm) ?? num;
	}

	public DataSet OpenTruckModelTrailers(int TruckModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelTrailers(TruckModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModel(ILVisionForm frm, int TransportMeanTypeID)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModel(frm, TransportMeanTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModel(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModel(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModelByTowStatus(string towStatus, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelByTowStatus(towStatus, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModelByID(int ModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelByID(ModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTruckModel(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckModel(ds, frm) ?? num;
	}

	public bool OpenTruckModelDatasets(int TruckModelID, ref DataSet dsTruckModel, ref DataSet dsTruckModelCapacity, ref DataSet dsTruckProdAttrValue, ref DataSet dsTruckModelCombo, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenTruckModelDatasets(TruckModelID, ref dsTruckModel, ref dsTruckModelCapacity, ref dsTruckProdAttrValue, ref dsTruckModelCombo, frm) ?? flag;
	}

	public int UpdateTruckModelDatasets(ref DataSet dsTruckModel, ref DataSet dsTruckModelCapacity, ref DataSet dsTruckProdAttrValue, ref DataSet dsTruckModelCombo, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckModelDatasets(dsTruckModel, dsTruckModelCapacity, dsTruckProdAttrValue, dsTruckModelCombo, frm) ?? num;
	}

	public DataSet OpenTruckModelCapacity(string strCriteria, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelCapacity(strCriteria, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModelCapacityByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelCapacityByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModelCapacityByTruckModelID(int TruckModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelCapacityByTruckModelID(TruckModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckModelCapacityByPackTypeID(int PackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckModelCapacityByPackTypeID(PackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTruckModelCapacity(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckModelCapacity(ds, frm) ?? num;
	}

	public DataSet OpenTruck(ILVisionForm frm, int TransportMeanTypeID, int TransportMeanModelID, string code = "")
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruck(frm, TransportMeanTypeID, TransportMeanModelID, code);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruck(ILVisionForm frm, int TransportMeanTypeID)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruck(frm, TransportMeanTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruck(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruck(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckByModelID(int ModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByModelID(ModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckByID(int TruckID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByID(TruckID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenTruckDatasets(int TruckId, ref DataSet dsTruck, ref DataSet dsTruckDriver, ref DataSet dsTruckSector, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenTruckDatasets(TruckId, ref dsTruck, ref dsTruckDriver, ref dsTruckSector, frm) ?? flag;
	}

	public bool OpenAllTrucksDatasets(ref DataSet dsTruck, ref DataSet dsTruckDriver, ref DataSet dsTruckSector, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenAllTrucksDatasets(ref dsTruck, ref dsTruckDriver, ref dsTruckSector, frm) ?? flag;
	}

	public int UpdateTruck(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruck(ds, frm) ?? num;
	}

	public int UpdateTruckDatasets(ref DataSet dsTruck, ref DataSet dsTruckDriver, ref DataSet dsTruckSector, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckDatasets(dsTruck, dsTruckDriver, dsTruckSector, frm) ?? num;
	}

	public DataSet OpenTruckByTowStatusCode(string TowStatusCode, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByTowStatusCode(TowStatusCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTransportMeanType(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTransportMeanType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTowStatus(ILVisionForm frm, int TransportMeanID)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTowStatus(frm, TransportMeanID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTowStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTowStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenMachineOperators(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachineOperators(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenClarkDrivers(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenClarkDrivers(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDrivers(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenDrivers(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckDriver(int TruckID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckDriver(TruckID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckByDriverID(int DriverID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByDriverID(DriverID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTruckModel(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.SearchTruckModel(frm, dsCriteria, Identity);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTruckALL(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.SearchTruckALL(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchTruck(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.SearchTruck(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckByPlate(string TruckPlate, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByPlate(TruckPlate, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTruckByCode(string TruckCode, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenTruckByCode(TruckCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenRFType(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenRFType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenRFByHost(int hostID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenRFByHost(hostID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateRFType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateRFType(ref ds, frm) ?? num;
	}

	public DataSet OpenRF(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenRF(frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenRFDatasets(int RFID, ref DataSet dsRF, ref DataSet dsRFUser, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenRFDatasets(RFID, ref dsRF, ref dsRFUser, frm) ?? flag;
	}

	public int UpdateRFDatasets(ref DataSet dsRF, ref DataSet dsRFUser, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateRFDatasets(ref dsRF, ref dsRFUser, frm) ?? num;
	}

	public int UpdateRF(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateRF(ref ds, frm) ?? num;
	}

	public DataSet SearchRF(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.SearchRF(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenRFOperators(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenRFOperators(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateMachineDatasets(ref DataSet dsMachine, ref DataSet dsMachineUser, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateMachineDatasets(dsMachine, dsMachineUser, frm) ?? num;
	}

	public DataSet OpenMachineModel(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachineModel(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenMachineModelByID(int MachineModelID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachineModelByID(MachineModelID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateMachineModel(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateMachineModel(ds, frm) ?? num;
	}

	public int UpdateMachine(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateMachine(ref ds, frm) ?? num;
	}

	public int UpdateMachineType(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateMachineType(ds, frm) ?? num;
	}

	public bool OpenMachineDatasets(int MachineID, ref DataSet dsMachine, ref DataSet dsMachineUser, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.OpenMachineDatasets(MachineID, ref dsMachine, ref dsMachineUser, frm) ?? flag;
	}

	public DataSet OpenMachine(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachine(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenMachineType(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachineType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenMachineStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenMachineStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTruckManaged(ILVisionForm frm, string strIDs, int iValue)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckManaged(frm, strIDs, iValue) ?? num;
	}

	public int UpdateTruckReserved(ILVisionForm frm, string strIDs, int iValue)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdateTruckReserved(frm, strIDs, iValue) ?? num;
	}

	public DataSet OpenPrinters(ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.OpenPrinters(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetPrinter(int printerID, ILVisionForm frm)
	{
		object oArgs = null;
		IResources resources = (IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs);
		if (resources != null)
		{
			return resources.GetPrinter(printerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdatePrinters(ref DataSet dsPrinter, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IResources)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.RESOURCES, ref oArgs))?.UpdatePrinters(ref dsPrinter, frm) ?? num;
	}
}
