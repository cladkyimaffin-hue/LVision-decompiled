using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsShipContainerCheck
{
	public void ReadyToLoadShipment(DataSet dsShipment, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadShipment(dsShipment, frm);
	}

	public void ReadyToLoadShipItem(DataSet dsItems, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadShipItem(dsItems, frm);
	}

	public void ReadyToLoadShipment(int[] ShipmentIDs, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadShipment(ShipmentIDs, frm);
	}

	public void ReadyToLoadShipItem(int[] ShipItemIDs, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadShipItem(ShipItemIDs, frm);
	}

	public void ReadyToLoadShipContainer(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadShipContainer(ShipContainerID, frm);
	}

	public void ReadyToLoadStockContainer(int StockContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadStockContainer(StockContainerID, frm);
	}

	public void ReadyToLoadStock(int[] StockPackTypeIDs, ILVisionForm frm)
	{
		object oArgs = null;
		((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.ReadyToLoadStock(StockPackTypeIDs, frm);
	}

	public int Delete(int ShipContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.Delete(ShipContainerID, frm) ?? num;
	}

	public int Update(DataSet dsData, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.Update(dsData, frm) ?? num;
	}

	public bool IsChecked(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs))?.IsChecked(sscc, frm) ?? flag;
	}

	public DataSet Open(string sscc, ILVisionForm frm)
	{
		object oArgs = null;
		IShipContainerCheck shipContainerCheck = (IShipContainerCheck)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKSHIPCONTAINERCHECK, ref oArgs);
		if (shipContainerCheck != null)
		{
			return shipContainerCheck.Open(sscc, frm);
		}
		DataSet result = default;
		return result;
	}
}
