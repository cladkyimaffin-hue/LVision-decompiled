using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsContainerYard
{
	public DataSet OpenContainerType(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainerType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomsStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCustomsStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReserveReason(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenReserveReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUnsuitabilityReason(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenUnsuitabilityReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateContainerType(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainerType(frm, ref ds) ?? num;
	}

	public int UpdateCustomsStatus(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCustomsStatus(frm, ref ds) ?? num;
	}

	public int UpdateReserveReason(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateReserveReason(frm, ref ds) ?? num;
	}

	public int UpdateUnsuitabilityReason(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateUnsuitabilityReason(frm, ref ds) ?? num;
	}

	public DataSet OpenCargo(ILVisionForm frm, int id = 0)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargo(frm, id);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargo(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargo(frm, ref ds) ?? num;
	}

	public void OpenCargoDatasets(ILVisionForm frm, int id, ref DataSet dsCargo, ref DataSet dsCargoLang)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenCargoDatasets(frm, id, ref dsCargo, ref dsCargoLang);
	}

	public int UpdateCargoDatasets(ILVisionForm frm, ref DataSet dsCargo, ref DataSet dsCargoLang)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoDatasets(frm, ref dsCargo, ref dsCargoLang) ?? num;
	}

	public DataSet OpenContainerAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainerAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateContainerAttributes(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainerAttributes(frm, ref ds) ?? num;
	}

	public void OpenContainerAttributeDatasets(ILVisionForm frm, int id, ref DataSet dsAttribute, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenContainerAttributeDatasets(frm, id, ref dsAttribute, ref dsLabel, ref dsList, ref dsListValue);
	}

	public int UpdateContainerAttributeDatasets(ILVisionForm frm, ref DataSet dsAttribute, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainerAttributeDatasets(frm, ref dsAttribute, ref dsLabel, ref dsList, ref dsListValue) ?? num;
	}

	public bool IsContainerAttributeUsed(ILVisionForm frm, int id, string xValue = "")
	{
		object oArgs = null;
		bool flag = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.IsContainerAttributeUsed(frm, id, xValue) ?? flag;
	}

	public DataSet OpenPorts(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenPorts(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdatePorts(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdatePorts(frm, ref ds) ?? num;
	}

	public DataSet OpenReceiptRejectReasons(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenReceiptRejectReasons(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateReceiptRejectReasons(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateReceiptRejectReasons(frm, ref ds) ?? num;
	}

	public DataSet OpenSuspendedContainers(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenSuspendedContainers(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateSuspendedContainers(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateSuspendedContainers(frm, ref ds) ?? num;
	}

	public void OpenContainerYardParameters(ILVisionForm frm, ref DataSet dsLSParam, ref DataSet dsLSTransportMeanTypeParam)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenContainerYardParameters(frm, ref dsLSParam, ref dsLSTransportMeanTypeParam);
	}

	public int UpdateContainerYardParameters(ILVisionForm frm, ref DataSet dsLSParam, ref DataSet dsLSTransportMeanTypeParam)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainerYardParameters(frm, ref dsLSParam, ref dsLSTransportMeanTypeParam) ?? num;
	}

	public DataSet OpenContainerTransitReason(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainerTransitReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenOutOfStorageReason(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenOutOfStorageReason(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchContainer(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchContainer(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainer(ILVisionForm frm, string code = "")
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainer(frm, code);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateContainer(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainer(frm, ref ds) ?? num;
	}

	public void OpenContainerDatasets(ILVisionForm frm, int id, ref DataSet dsContainer, ref DataSet dsContainerAttrValues)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenContainerDatasets(frm, id, ref dsContainer, ref dsContainerAttrValues);
	}

	public int UpdateContainerDatasets(ILVisionForm frm, ref DataSet dsContainer, ref DataSet dsContainerAttrValues, string TransactionTypeCode = "", int PassageNoteID = 0, string PassageNoteCode = "", int CargoReceiptID = 0, int CargoReceiptItemID = 0, int CargoOrderID = 0, int CargoOrderItemID = 0, string ReasonCode = "", int TaskID = 0, string TaskCode = "", string TaskListCode = "")
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateContainerDatasets(frm, ref dsContainer, ref dsContainerAttrValues, TransactionTypeCode, PassageNoteID, PassageNoteCode, CargoReceiptID, CargoReceiptItemID, CargoOrderID, CargoOrderItemID, ReasonCode, TaskID, TaskCode, TaskListCode) ?? num;
	}

	public DataSet OpenContainerAttributeList(int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainerAttributeList(AttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTransactionType(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenTransactionType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchContainerLog(ILVisionForm frm, DataSet dsCriteria, string Identity, int DepositorID, ref string[] AttrColumns, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchContainerLog(frm, dsCriteria, Identity, DepositorID, ref AttrColumns, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCargoOrderStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoOrderStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCargoOrderContStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoOrderContStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCargoReceiptStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoReceiptStatus(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCargoTransportType(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoTransportType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCargoOrderType(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoOrderType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargoOrderType(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoOrderType(frm, ref ds) ?? num;
	}

	public DataSet OpenCargoReceiptType(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoReceiptType(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargoReceiptType(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoReceiptType(frm, ref ds) ?? num;
	}

	public DataSet SearchCargoReceipt(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchCargoReceipt(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCargoReceipt(ILVisionForm frm, int PassageNoteID)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchCargoReceipt(frm, PassageNoteID);
		}
		DataSet result = default;
		return result;
	}

	public void OpenCargoReceiptDatasets(ILVisionForm frm, int id, ref DataSet dsCargoReceipt, ref DataSet dsCargoReceiptAttrValues, ref DataSet dsCargoReceiptItem, ref DataSet dsCargoReceiptItemAttr, ref DataSet dsCargoReceiptItemAttrRct, bool bItemContainerDatasets = false)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenCargoReceiptDatasets(frm, id, ref dsCargoReceipt, ref dsCargoReceiptAttrValues, ref dsCargoReceiptItem, ref dsCargoReceiptItemAttr, ref dsCargoReceiptItemAttrRct, bItemContainerDatasets);
	}

	public DataSet OpenCargoReceipt(ILVisionForm frm, string code)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenCargoReceipt(frm, code);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargoReceiptDatasets(ILVisionForm frm, ref DataSet dsCargoReceipt, ref DataSet dsCargoReceiptAttrValues, ref DataSet dsCargoReceiptItem, ref DataSet dsCargoReceiptItemAttr, ref DataSet dsCargoReceiptItemAttrRct)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoReceiptDatasets(frm, ref dsCargoReceipt, ref dsCargoReceiptAttrValues, ref dsCargoReceiptItem, ref dsCargoReceiptItemAttr, ref dsCargoReceiptItemAttrRct) ?? num;
	}

	public DataSet OpenUnits(ILVisionForm frm)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenUnits(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLocations(ILVisionForm frm, string code = "", int iTransitLED = -1)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenLocations(frm, code, iTransitLED);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerYardParameters(ILVisionForm frm, int LogistSiteID = 0, int TransportMeanTypeID = 0)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.OpenContainerYardParameters(frm, LogistSiteID, TransportMeanTypeID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargoReceipt(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoReceipt(frm, ref ds) ?? num;
	}

	public void OpenCargoOrderDatasetsByPassageNoteID(ILVisionForm frm, int PassageNoteID, ref DataSet dsCargoOrder, ref DataSet dsCargoOrderItem, ref DataSet dsCargoOrderItem_Container, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoOrderAttrValues, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoOrderItemAttr, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoOrderItemAttrCont, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoOrderItemAttrOrd)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenCargoOrderDatasetsByPassageNoteID(frm, PassageNoteID, ref dsCargoOrder, ref dsCargoOrderItem, ref dsCargoOrderItem_Container, ref dsCargoOrderAttrValues, ref dsCargoOrderItemAttr, ref dsCargoOrderItemAttrCont, ref dsCargoOrderItemAttrOrd);
	}

	public void OpenCargoReceiptDatasetsByPassageNoteID(ILVisionForm frm, int PassageNoteID, ref DataSet dsCargoReceipt, ref DataSet dsCargoReceiptItem, ref DataSet dsCargoReceiptItem_Container, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoRctContAttrValues, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoReceiptAttrValues, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoReceiptItemAttr, [Optional][DefaultParameterValue(null)] ref DataSet dsCargoReceiptItemAttrRct)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenCargoReceiptDatasetsByPassageNoteID(frm, PassageNoteID, ref dsCargoReceipt, ref dsCargoReceiptItem, ref dsCargoReceiptItem_Container, ref dsCargoRctContAttrValues, ref dsCargoReceiptAttrValues, ref dsCargoReceiptItemAttr, ref dsCargoReceiptItemAttrRct);
	}

	public DataSet SearchCargoOrder(ILVisionForm frm, int PassageNoteID)
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchCargoOrder(frm, PassageNoteID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCargoOrder(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IContainerYard containerYard = (IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs);
		if (containerYard != null)
		{
			return containerYard.SearchCargoOrder(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCargoOrder(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoOrder(frm, ref ds) ?? num;
	}

	public void OpenCargoOrderDatasets(ILVisionForm frm, int id, ref DataSet dsCargoOrder, ref DataSet dsCargoOrderAttrValues, ref DataSet dsCargoOrderCustomer, ref DataSet dsCargoOrderReceiver, ref DataSet dsCargoOrderDelivery, ref DataSet dsCargoOrderItem, ref DataSet dsCargoOrderItemAttr, ref DataSet dsCargoOrderItemAttrOrd, bool bItemContainerDatasets = false)
	{
		object oArgs = null;
		((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.OpenCargoOrderDatasets(frm, id, ref dsCargoOrder, ref dsCargoOrderAttrValues, ref dsCargoOrderCustomer, ref dsCargoOrderReceiver, ref dsCargoOrderDelivery, ref dsCargoOrderItem, ref dsCargoOrderItemAttr, ref dsCargoOrderItemAttrOrd, bItemContainerDatasets);
	}

	public int UpdateCargoOrderDatasets(ILVisionForm frm, ref DataSet dsCargoOrder, ref DataSet dsCargoOrderAttrValues, ref DataSet dsCargoOrderCustomer, ref DataSet dsCargoOrderReceiver, ref DataSet dsCargoOrderDelivery, ref DataSet dsCargoOrderItem, ref DataSet dsCargoOrderItemAttr, ref DataSet dsCargoOrderItemAttrOrd, ref DataSet dsCargoOrderWMSOrder)
	{
		object oArgs = null;
		int num = default;
		return ((IContainerYard)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONTAINERYARD, ref oArgs))?.UpdateCargoOrderDatasets(frm, ref dsCargoOrder, ref dsCargoOrderAttrValues, ref dsCargoOrderCustomer, ref dsCargoOrderReceiver, ref dsCargoOrderDelivery, ref dsCargoOrderItem, ref dsCargoOrderItemAttr, ref dsCargoOrderItemAttrOrd, ref dsCargoOrderWMSOrder) ?? num;
	}
}
