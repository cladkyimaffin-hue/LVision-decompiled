using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsInventory
{
	public DataSet SearchInventoryEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, bool IncorrectInventoryItems, bool OrderQuantity, ILVisionForm frm, string[] fields, Paging pageInfo)
	{
		object oArgs = null;
		IInventory inventory = (IInventory)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.INVENTORY, ref oArgs);
		if (inventory != null)
		{
			return inventory.SearchInventoryEX(dsCriteria, Identity, DepositorID, ref AttrColumns, IncorrectInventoryItems, OrderQuantity, frm, fields, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchInventoryEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, bool IncorrectInventoryItems, bool OrderQuantity, ILVisionForm frm, string[] fields)
	{
		object oArgs = null;
		IInventory inventory = (IInventory)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.INVENTORY, ref oArgs);
		if (inventory != null)
		{
			return inventory.SearchInventoryEX(dsCriteria, Identity, DepositorID, ref AttrColumns, IncorrectInventoryItems, OrderQuantity, frm, fields);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchInventoryEX(DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, bool IncorrectInventoryItems, bool OrderQuantity, ILVisionForm frm, string[] fields, Paging pageInfo, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		IInventory inventory = (IInventory)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.INVENTORY, ref oArgs);
		if (inventory != null)
		{
			return inventory.SearchInventoryEX(dsCriteria, Identity, DepositorID, ref AttrColumns, IncorrectInventoryItems, OrderQuantity, frm, fields, pageInfo, ExtraFrom, ExtraFields, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenInventoryInfo(int[] InventoryIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IInventory inventory = (IInventory)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.INVENTORY, ref oArgs);
		if (inventory != null)
		{
			return inventory.OpenInventoryInfo(InventoryIDs, frm);
		}
		DataSet result = default;
		return result;
	}
}
