using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsStorageSystems
{
	public DataSet OpenStorageSystems(ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStorageSystems(frm);
	}

	public DataSet OpenStorageSystemsByID(int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStorageSystemsByID(StorageSystemID, frm);
	}

	public DataSet OpenStorageSystemByLocationID(int LocationID, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStorageSystemByLocationID(LocationID, frm);
	}

	public DataSet OpenMeasurementTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenMeasurementTypes(frm);
	}

	public int UpdateStorageSystems(ref DataSet dsStoreSystems, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.UpdateStorageSystems(ref dsStoreSystems, frm);
	}

	public DataSet OpenStoreSysAttrCoExist(int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStoreSysAttrCoExist(StorageSystemID, frm);
	}

	public int UpdateStoreSysAttrCoExist(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.UpdateStoreSysAttrCoExist(ref ds, frm);
	}

	public int UpdateStoreSysUniqueProdAttr(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.UpdateStoreSysUniqueProdAttr(ref ds, frm);
	}

	public int UpdateStorageDatasets(ref DataSet StorageSystemsDataset, ref DataSet StoreSysAttrCoexistDataset, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.UpdateStorageDatasets(ref StorageSystemsDataset, ref StoreSysAttrCoexistDataset, frm);
	}

	public DataSet OpenStoreSysUniqueProdAttr(int StorageSystemID, ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStoreSysUniqueProdAttr(StorageSystemID, frm);
	}

	public DataSet OpenStorageResourceTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IStorageSystem storageSystem = (IStorageSystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LOCATION_STORAGESYSTEMS, ref oArgs);
		return storageSystem.OpenStorageResourceTypes(frm);
	}
}
