using System;
using System.Data;
using System.Runtime.CompilerServices;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPlanCargoReceipt
{
	private ILVisionForm m_frm;

	public DataSet dsCargoReceipt;

	public DataSet dsCargoReceiptAttr;

	public DataSet dsCargoReceiptItem;

	public DataSet dsCargoReceiptItemAttr;

	public DataSet dsCargoReceiptItemAttrRct;

	public DataSet dsReceipt;

	public DataSet dsReceiptAttr;

	public DataSet dsReceiptItem;

	public DataSet dsReceiptItemAttr;

	public DataSet dsReceiptItemAttrRct;

	public int Affected;

	public CPlanCargoReceipt(ILVisionForm frm)
	{
		m_frm = frm;
	}

	public bool PlanCargoReceipt(int id)
	{
		try
		{
			if (m_frm == null)
			{
				return false;
			}
			if (id <= 0)
			{
				return false;
			}
			WsContainerYard wsContainerYard = new WsContainerYard();
			wsContainerYard.OpenCargoReceiptDatasets(m_frm, id, ref dsCargoReceipt, ref dsCargoReceiptAttr, ref dsCargoReceiptItem, ref dsCargoReceiptItemAttr, ref dsCargoReceiptItemAttrRct);
			if (dsCargoReceipt.Tables[0].Rows.Count != 1)
			{
				return false;
			}
			if (!dsCargoReceipt.Tables[0].Rows[0].IsNull("cro_PlannedLED") && Operators.ConditionalCompareObjectEqual(dsCargoReceipt.Tables[0].Rows[0]["cro_PlannedLED"], 1, TextCompare: false))
			{
				return false;
			}
			if (dsCargoReceipt.Tables[0].Rows[0].Table.Columns.Contains("cgt_WMSLED") && (dsCargoReceipt.Tables[0].Rows[0].IsNull("cgt_WMSLED") || Operators.ConditionalCompareObjectEqual(dsCargoReceipt.Tables[0].Rows[0]["cgt_WMSLED"], 0, TextCompare: false)))
			{
				return false;
			}
			if (dsCargoReceipt.Tables[0].Rows[0].Table.Columns.Contains("cgt_ContainerLED") && !dsCargoReceipt.Tables[0].Rows[0].IsNull("cgt_ContainerLED") && Operators.ConditionalCompareObjectEqual(dsCargoReceipt.Tables[0].Rows[0]["cgt_ContainerLED"], 1, TextCompare: false))
			{
				return false;
			}
			if (Operators.ConditionalCompareObjectEqual(dsCargoReceipt.Tables[0].Rows[0]["StatusCode"], "90", TextCompare: false) || Operators.ConditionalCompareObjectEqual(dsCargoReceipt.Tables[0].Rows[0]["StatusCode"], "99", TextCompare: false))
			{
				return false;
			}
			WsSchemas wsSchemas = new WsSchemas();
			dsReceipt = wsSchemas.Open(m_frm, "V_Receipt");
			dsReceiptAttr = wsSchemas.Open(m_frm, "V_ReceiptAttributesValues");
			dsReceiptItem = wsSchemas.Open(m_frm, "V_ReceiptItems");
			dsReceiptItemAttr = wsSchemas.Open(m_frm, "V_ReceiptItemAttrValue");
			dsReceiptItemAttrRct = wsSchemas.Open(m_frm, "V_ReceiptItemRctAttrValue");
			dsReceiptItem.Tables[0].Columns.Add("CargoReceiptItemID", typeof(int));
			_Receipt();
			foreach (DataRow row in dsReceipt.Tables[0].Rows)
			{
				_ReceiptAttr(Conversions.ToInteger(row["rct_ID"]), Conversions.ToInteger(row["rct_CargoReceiptID"]));
				_ReceiptItem(Conversions.ToInteger(row["rct_ID"]), Conversions.ToInteger(row["rct_CargoReceiptID"]), Conversions.ToInteger(row["rct_LogisticSiteID"]));
				DataRow[] array = dsReceiptItem.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("rci_ReceiptID = ", row["rct_ID"])));
				foreach (DataRow dataRow2 in array)
				{
					_ReceiptItemAttr(Conversions.ToInteger(dataRow2["rci_ID"]), Conversions.ToInteger(dataRow2["CargoReceiptItemID"]));
					_ReceiptItemAttrRct(Conversions.ToInteger(dataRow2["rci_ID"]), Conversions.ToInteger(dataRow2["CargoReceiptItemID"]));
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsContainerYard wsContainerYard = null;
			WsSchemas wsSchemas = null;
		}
	}

	private void _Receipt()
	{
		foreach (DataRow row in dsCargoReceipt.Tables[0].Rows)
		{
			DataRow dataRow2 = dsReceipt.Tables[0].NewRow();
			dataRow2["rct_ID"] = 0;
			ILVisionForm frm = m_frm;
			string sTATUS_PENDING = Constants.STATUS_PENDING;
			string description = "";
			dataRow2["rct_ProgressID"] = DBInfo.GetProgressStatusID(frm, sTATUS_PENDING, ref description);
			dataRow2["rct_InputDate"] = DateTime.Now;
			dataRow2["rct_DepositorID"] = RuntimeHelpers.GetObjectValue(row["cro_DepositorID"]);
			dataRow2["rct_ExpVolume"] = RuntimeHelpers.GetObjectValue(row["cro_ExpVolume"]);
			dataRow2["rct_VolumeUnitID"] = RuntimeHelpers.GetObjectValue(row["cro_VolumeUnitID"]);
			dataRow2["rct_ExpNetWeight"] = RuntimeHelpers.GetObjectValue(row["cro_ExpNetWeight"]);
			dataRow2["rct_ExpGrossWeight"] = RuntimeHelpers.GetObjectValue(row["cro_ExpGrossWeight"]);
			dataRow2["rct_WeightUnitID"] = RuntimeHelpers.GetObjectValue(row["cro_WeightUnitID"]);
			if (!row.IsNull("cro_TransportMeanID"))
			{
				dataRow2["rct_TruckID"] = RuntimeHelpers.GetObjectValue(row["cro_TransportMeanID"]);
				dataRow2["Truck"] = RuntimeHelpers.GetObjectValue(row["TransportMean"]);
			}
			dataRow2["rct_DocumentNumbers"] = RuntimeHelpers.GetObjectValue(row["cro_RefDocuments"]);
			dataRow2["rct_LogisticSiteID"] = RuntimeHelpers.GetObjectValue(row["cro_LogisticSiteID"]);
			dataRow2["rct_CargoReceiptID"] = RuntimeHelpers.GetObjectValue(row["cro_ID"]);
			dataRow2["rct_DomainID"] = RuntimeHelpers.GetObjectValue(row["cro_DomainID"]);
			dsReceipt.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _ReceiptAttr(int ReceiptID, int CargoReceiptID)
	{
		DataRow[] array = dsCargoReceiptAttr.Tables[0].Select("crv_CargoReceiptID = " + Conversions.ToString(CargoReceiptID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsReceiptAttr.Tables[0].NewRow();
			dataRow2["rav_ID"] = DatasetTools.GetNextID(dsReceiptAttr, "rav_ID");
			dataRow2["rav_ReceiptID"] = ReceiptID;
			dataRow2["rav_AttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["crv_AttributeID"]);
			dataRow2["rav_Code"] = RuntimeHelpers.GetObjectValue(dataRow["crv_Code"]);
			dataRow2["rav_Value"] = RuntimeHelpers.GetObjectValue(dataRow["crv_Code"]);
			dataRow2["rav_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["crv_DomainID"]);
			dataRow2["rat_Code"] = RuntimeHelpers.GetObjectValue(dataRow["rat_Code"]);
			dataRow2["rat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["rat_Name"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["CodeValue"] = RuntimeHelpers.GetObjectValue(dataRow["CodeValue"]);
			dsReceiptAttr.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _ReceiptItem(int ReceiptID, int CargoReceiptID, int LogistSiteID)
	{
		DataRow[] array = dsCargoReceiptItem.Tables[0].Select("cri_CargoReceiptID = " + Conversions.ToString(CargoReceiptID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsReceiptItem.Tables[0].NewRow();
			dataRow2["rci_ID"] = DatasetTools.GetNextID(dsReceiptItem, "rci_ID");
			dataRow2["rci_ReceiptID"] = ReceiptID;
			dataRow2["CargoReceiptItemID"] = RuntimeHelpers.GetObjectValue(dataRow["cri_ID"]);
			dataRow2["rci_ProductID"] = RuntimeHelpers.GetObjectValue(dataRow["crp_ProductID"]);
			dataRow2["Product"] = RuntimeHelpers.GetObjectValue(dataRow["Product"]);
			dataRow2["rci_ActItemUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["crp_ItemUnitID"]);
			dataRow2["ActualPackType"] = RuntimeHelpers.GetObjectValue(dataRow["ItemUnit"]);
			dataRow2["rci_InputItemUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["crp_ItemUnitID"]);
			dataRow2["InputPackType"] = RuntimeHelpers.GetObjectValue(dataRow["ItemUnit"]);
			dataRow2["rci_ExpQuantity"] = RuntimeHelpers.GetObjectValue(dataRow["crp_Quantity"]);
			dataRow2["rci_ExpVolume"] = RuntimeHelpers.GetObjectValue(dataRow["crp_Volume"]);
			dataRow2["rci_VolumeUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["crp_VolumeUnitID"]);
			dataRow2["rci_ExpGrossWeight"] = RuntimeHelpers.GetObjectValue(dataRow["crp_Weight"]);
			dataRow2["rci_WeightUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["crp_WeightUnitID"]);
			dataRow2["rci_LogisticUnitID"] = _GetLogisticUnitID(LogistSiteID);
			dataRow2["rci_SSCC"] = RuntimeHelpers.GetObjectValue(dataRow["crp_SSCC"]);
			dataRow2["rci_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["cri_DomainID"]);
			dsReceiptItem.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _ReceiptItemAttr(int ReceiptItemID, int CargoReceiptItemID)
	{
		DataRow[] array = dsCargoReceiptItemAttr.Tables[0].Select("cpv_CargoReceiptItemID = " + Conversions.ToString(CargoReceiptItemID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsReceiptItemAttr.Tables[0].NewRow();
			dataRow2["riv_ID"] = DatasetTools.GetNextID(dsReceiptItemAttr, "riv_ID");
			dataRow2["riv_ReceiptItemID"] = ReceiptItemID;
			dataRow2["riv_AttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["cpv_AttributeID"]);
			dataRow2["riv_Value"] = RuntimeHelpers.GetObjectValue(dataRow["cpv_Value"]);
			dataRow2["riv_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["cpv_DomainID"]);
			dataRow2["sat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["sat_Name"]);
			dataRow2["sat_TypeID"] = RuntimeHelpers.GetObjectValue(dataRow["sat_TypeID"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["ListValue"] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
			dsReceiptItemAttr.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _ReceiptItemAttrRct(int ReceiptItemID, int CargoReceiptItemID)
	{
		DataRow[] array = dsCargoReceiptItemAttrRct.Tables[0].Select("civ_CargoReceiptItemID = " + Conversions.ToString(CargoReceiptItemID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsReceiptItemAttrRct.Tables[0].NewRow();
			dataRow2["rrv_ID"] = DatasetTools.GetNextID(dsReceiptItemAttrRct, "rrv_ID");
			dataRow2["rrv_ReceiptItemID"] = ReceiptItemID;
			dataRow2["rrv_ReceiptAttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["civ_AttributeID"]);
			dataRow2["rrv_Value"] = RuntimeHelpers.GetObjectValue(dataRow["civ_Value"]);
			dataRow2["rrv_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["civ_DomainID"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["rat_TypeID"] = RuntimeHelpers.GetObjectValue(dataRow["rat_TypeID"]);
			dataRow2["rat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["rat_Name"]);
			dataRow2["ListValue"] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
			dsReceiptItemAttrRct.Tables[0].Rows.Add(dataRow2);
		}
	}

	private int _GetLogisticUnitID(int logistSiteID)
	{
		int num = 0;
		int result;
		try
		{
			if (logistSiteID == 0)
			{
				result = 0;
			}
			else if (m_frm.LogisticSiteID > 0 && m_frm.LogisticSiteID == logistSiteID)
			{
				result = m_frm.LogisticUnitID;
			}
			else
			{
				WsLogisticSite wsLogisticSite = new WsLogisticSite();
				DataSet dataSet = wsLogisticSite.OpenLogisticSite(logistSiteID, m_frm);
				if (!dataSet.Tables[0].Rows[0].IsNull("los_WMSLogisticUnitID"))
				{
					num = Conversions.ToInteger(dataSet.Tables[0].Rows[0]["los_WMSLogisticUnitID"]);
				}
				WsLogisticUnit wsLogisticUnit = new WsLogisticUnit();
				dataSet = wsLogisticUnit.OpenLogisticUnitBySite(logistSiteID, m_frm);
				result = ((dataSet.Tables[0].Rows.Count != 0) ? ((dataSet.Tables[0].Rows.Count == 1) ? Conversions.ToInteger(dataSet.Tables[0].Rows[0]["lou_ID"]) : ((dataSet.Tables[0].Rows.Count > 1) ? ((num != 0) ? Conversions.ToInteger(dataSet.Tables[0].Rows.Find(num)["lou_ID"]) : Conversions.ToInteger(dataSet.Tables[0].Rows[0]["lou_ID"])) : 0)) : 0);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsLogisticSite wsLogisticSite = null;
			WsLogisticUnit wsLogisticUnit = null;
		}
		return result;
	}
}
