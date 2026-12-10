using System;
using System.Data;
using System.Runtime.CompilerServices;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPlanCargoOrder
{
	private ILVisionForm m_frm;

	public DataSet dsCargoOrder;

	public DataSet dsCargoOrderAttr;

	public DataSet dsCargoOrderCustomer;

	public DataSet dsCargoOrderReceiver;

	public DataSet dsCargoOrderDelivery;

	public DataSet dsCargoOrderItem;

	public DataSet dsCargoOrderItemAttr;

	public DataSet dsCargoOrderItemAttrOrd;

	public DataSet dsOrder;

	public DataSet dsOrderAttr;

	public DataSet dsOrderCustomer;

	public DataSet dsOrderReceiver;

	public DataSet dsOrderDelivery;

	public DataSet dsOrderItem;

	public DataSet dsOrderItemAttr;

	public DataSet dsOrderItemAttrOrd;

	public int Affected;

	public int OrderID;

	public CPlanCargoOrder(ILVisionForm frm)
	{
		m_frm = frm;
	}

	public bool PlanCargoOrder(int id)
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
			wsContainerYard.OpenCargoOrderDatasets(m_frm, id, ref dsCargoOrder, ref dsCargoOrderAttr, ref dsCargoOrderCustomer, ref dsCargoOrderReceiver, ref dsCargoOrderDelivery, ref dsCargoOrderItem, ref dsCargoOrderItemAttr, ref dsCargoOrderItemAttrOrd);
			if (dsCargoOrder.Tables[0].Rows.Count != 1)
			{
				return false;
			}
			if (!dsCargoOrder.Tables[0].Rows[0].IsNull("cor_PlannedLED") && Operators.ConditionalCompareObjectEqual(dsCargoOrder.Tables[0].Rows[0]["cor_PlannedLED"], 1, TextCompare: false))
			{
				return false;
			}
			if (dsCargoOrder.Tables[0].Rows[0].Table.Columns.Contains("cgt_WMSLED") && (dsCargoOrder.Tables[0].Rows[0].IsNull("cgt_WMSLED") || Operators.ConditionalCompareObjectEqual(dsCargoOrder.Tables[0].Rows[0]["cgt_WMSLED"], 0, TextCompare: false)))
			{
				return false;
			}
			if (dsCargoOrder.Tables[0].Rows[0].Table.Columns.Contains("cgt_ContainerLED") && !dsCargoOrder.Tables[0].Rows[0].IsNull("cgt_ContainerLED") && Operators.ConditionalCompareObjectEqual(dsCargoOrder.Tables[0].Rows[0]["cgt_ContainerLED"], 1, TextCompare: false))
			{
				return false;
			}
			if (Operators.ConditionalCompareObjectEqual(dsCargoOrder.Tables[0].Rows[0]["StatusCode"], "90", TextCompare: false) || Operators.ConditionalCompareObjectEqual(dsCargoOrder.Tables[0].Rows[0]["StatusCode"], "99", TextCompare: false))
			{
				return false;
			}
			WsSchemas wsSchemas = new WsSchemas();
			dsOrder = wsSchemas.Open(m_frm, "V_OrderInfo");
			dsOrderAttr = wsSchemas.Open(m_frm, "V_OrderAttributesValues");
			dsOrderCustomer = wsSchemas.Open(m_frm, "V_OrderCustomer");
			dsOrderReceiver = wsSchemas.Open(m_frm, "V_OrderReceiver");
			dsOrderDelivery = wsSchemas.Open(m_frm, "V_OrderDelivery");
			dsOrderItem = wsSchemas.Open(m_frm, "V_OrderItemInfo");
			dsOrderItemAttr = wsSchemas.Open(m_frm, "V_OrderItemAttrValue");
			dsOrderItemAttrOrd = wsSchemas.Open(m_frm, "V_OrderItemOrdAttrValue");
			dsOrder.Tables[0].Columns.Add("ord_CargoOrderID", typeof(int));
			dsOrderItem.Tables[0].Columns.Add("CargoOrderItemID", typeof(int));
			_Order();
			foreach (DataRow row in dsOrder.Tables[0].Rows)
			{
				_OrderAttr(Conversions.ToInteger(row["ord_ID"]), Conversions.ToInteger(row["ord_CargoOrderID"]));
				_OrderCustomer(Conversions.ToInteger(row["ord_ID"]), Conversions.ToInteger(row["ord_CargoOrderID"]));
				_OrderReceiver(Conversions.ToInteger(row["ord_ID"]), Conversions.ToInteger(row["ord_CargoOrderID"]));
				_OrderDelivery(Conversions.ToInteger(row["ord_ID"]), Conversions.ToInteger(row["ord_CargoOrderID"]));
				_OrderItem(Conversions.ToInteger(row["ord_ID"]), Conversions.ToInteger(row["ord_CargoOrderID"]), Conversions.ToInteger(row["ord_LogisticSiteID"]));
				DataRow[] array = dsOrderItem.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ori_OrderID = ", row["ord_ID"])));
				foreach (DataRow dataRow2 in array)
				{
					_OrderItemAttr(Conversions.ToInteger(dataRow2["ori_ID"]), Conversions.ToInteger(dataRow2["CargoOrderItemID"]));
					_OrderItemAttrOrd(Conversions.ToInteger(dataRow2["ori_ID"]), Conversions.ToInteger(dataRow2["CargoOrderItemID"]));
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

	private void _Order()
	{
		foreach (DataRow row in dsCargoOrder.Tables[0].Rows)
		{
			DataRow dataRow2 = dsOrder.Tables[0].NewRow();
			dataRow2["ord_ID"] = 0;
			ILVisionForm frm = m_frm;
			string sTATUS_PENDING = Constants.STATUS_PENDING;
			string description = "";
			dataRow2["ord_StatusID"] = DBInfo.GetProgressStatusID(frm, sTATUS_PENDING, ref description);
			dataRow2["ord_InputDate"] = DateTime.Now;
			dataRow2["ord_DepositorID"] = RuntimeHelpers.GetObjectValue(row["cor_DepositorID"]);
			if (!row.IsNull("cor_CargoOrderTypeID") && row.Table.Columns.Contains("coy_OrderTypeID") && !row.IsNull("coy_OrderTypeID"))
			{
				dataRow2["ord_TypeID"] = RuntimeHelpers.GetObjectValue(row["coy_OrderTypeID"]);
			}
			dataRow2["ord_LogisticSiteID"] = RuntimeHelpers.GetObjectValue(row["cor_LogisticSiteID"]);
			dataRow2["ord_CargoOrderID"] = RuntimeHelpers.GetObjectValue(row["cor_ID"]);
			dataRow2["ord_DomainID"] = RuntimeHelpers.GetObjectValue(row["cor_DomainID"]);
			dsOrder.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderAttr(int OrderID, int CargoOrderID)
	{
		DataRow[] array = dsCargoOrderAttr.Tables[0].Select("cov_CargoOrderID = " + Conversions.ToString(CargoOrderID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderAttr.Tables[0].NewRow();
			dataRow2["oav_ID"] = DatasetTools.GetNextID(dsOrderAttr, "oav_ID");
			dataRow2["oav_OrderID"] = OrderID;
			dataRow2["oav_AttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["cov_AttributeID"]);
			dataRow2["oav_Code"] = RuntimeHelpers.GetObjectValue(dataRow["cov_Code"]);
			dataRow2["oav_Value"] = RuntimeHelpers.GetObjectValue(dataRow["cov_Code"]);
			dataRow2["oav_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["cov_DomainID"]);
			dataRow2["oat_Code"] = RuntimeHelpers.GetObjectValue(dataRow["oat_Code"]);
			dataRow2["oat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["oat_Name"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["CodeValue"] = RuntimeHelpers.GetObjectValue(dataRow["CodeValue"]);
			dataRow2["ListValue"] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
			dsOrderAttr.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderCustomer(int OrderID, int CargoOrderID)
	{
		DataRow[] array = dsCargoOrderCustomer.Tables[0].Select("coc_CargoOrderID = " + Conversions.ToString(CargoOrderID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderCustomer.Tables[0].NewRow();
			dataRow2["orc_ID"] = DatasetTools.GetNextID(dsOrderCustomer, "orc_ID");
			dataRow2["orc_OrderID"] = OrderID;
			dataRow2["orc_Code"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Code"]);
			dataRow2["orc_FullName"] = RuntimeHelpers.GetObjectValue(dataRow["coc_FullName"]);
			dataRow2["orc_ShortName"] = RuntimeHelpers.GetObjectValue(dataRow["coc_ShortName"]);
			dataRow2["orc_Contact"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Contact"]);
			dataRow2["orc_Activity"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Activity"]);
			dataRow2["orc_AFM"] = RuntimeHelpers.GetObjectValue(dataRow["coc_AFM"]);
			dataRow2["orc_DOY"] = RuntimeHelpers.GetObjectValue(dataRow["coc_DOY"]);
			dataRow2["orc_Address"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Address"]);
			dataRow2["orc_Area"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Area"]);
			dataRow2["orc_City"] = RuntimeHelpers.GetObjectValue(dataRow["coc_City"]);
			dataRow2["orc_Country"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Country"]);
			dataRow2["orc_ZipCode"] = RuntimeHelpers.GetObjectValue(dataRow["coc_ZipCode"]);
			dataRow2["orc_Phone"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Phone"]);
			dataRow2["orc_FAX"] = RuntimeHelpers.GetObjectValue(dataRow["coc_FAX"]);
			dataRow2["orc_Email"] = RuntimeHelpers.GetObjectValue(dataRow["coc_Email"]);
			dataRow2["orc_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["coc_DomainID"]);
			dsOrderCustomer.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderReceiver(int OrderID, int CargoOrderID)
	{
		DataRow[] array = dsCargoOrderReceiver.Tables[0].Select("cof_CargoOrderID = " + Conversions.ToString(CargoOrderID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderReceiver.Tables[0].NewRow();
			dataRow2["orr_ID"] = DatasetTools.GetNextID(dsOrderReceiver, "orr_ID");
			dataRow2["orr_OrderID"] = OrderID;
			dataRow2["orr_Code"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Code"]);
			dataRow2["orr_FullName"] = RuntimeHelpers.GetObjectValue(dataRow["cof_FullName"]);
			dataRow2["orr_ShortName"] = RuntimeHelpers.GetObjectValue(dataRow["cof_ShortName"]);
			dataRow2["orr_Contact"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Contact"]);
			dataRow2["orr_Activity"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Activity"]);
			dataRow2["orr_AFM"] = RuntimeHelpers.GetObjectValue(dataRow["cof_AFM"]);
			dataRow2["orr_DOY"] = RuntimeHelpers.GetObjectValue(dataRow["cof_DOY"]);
			dataRow2["orr_Address"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Address"]);
			dataRow2["orr_Area"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Area"]);
			dataRow2["orr_City"] = RuntimeHelpers.GetObjectValue(dataRow["cof_City"]);
			dataRow2["orr_Country"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Country"]);
			dataRow2["orr_ZipCode"] = RuntimeHelpers.GetObjectValue(dataRow["cof_ZipCode"]);
			dataRow2["orr_Phone"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Phone"]);
			dataRow2["orr_FAX"] = RuntimeHelpers.GetObjectValue(dataRow["cof_FAX"]);
			dataRow2["orr_Email"] = RuntimeHelpers.GetObjectValue(dataRow["cof_Email"]);
			dataRow2["orr_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["cof_DomainID"]);
			dsOrderReceiver.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderDelivery(int OrderID, int CargoOrderID)
	{
		DataRow[] array = dsCargoOrderDelivery.Tables[0].Select("cod_CargoOrderID = " + Conversions.ToString(CargoOrderID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderDelivery.Tables[0].NewRow();
			dataRow2["odv_ID"] = DatasetTools.GetNextID(dsOrderDelivery, "odv_ID");
			dataRow2["odv_OrderID"] = OrderID;
			dataRow2["odv_Contact"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Contact"]);
			dataRow2["odv_Address"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Address"]);
			dataRow2["odv_Area"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Area"]);
			dataRow2["odv_City"] = RuntimeHelpers.GetObjectValue(dataRow["cod_City"]);
			dataRow2["odv_Country"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Country"]);
			dataRow2["odv_ZipCode"] = RuntimeHelpers.GetObjectValue(dataRow["cod_ZipCode"]);
			dataRow2["odv_Phone"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Phone"]);
			dataRow2["odv_FAX"] = RuntimeHelpers.GetObjectValue(dataRow["cod_FAX"]);
			dataRow2["odv_Email"] = RuntimeHelpers.GetObjectValue(dataRow["cod_Email"]);
			dataRow2["odv_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["cod_DomainID"]);
			dsOrderDelivery.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderItem(int OrderID, int CargoOrderID, int LogistSiteID)
	{
		DataRow[] array = dsCargoOrderItem.Tables[0].Select("coi_CargoOrderID = " + Conversions.ToString(CargoOrderID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderItem.Tables[0].NewRow();
			dataRow2["ori_ID"] = DatasetTools.GetNextID(dsOrderItem, "ori_ID");
			dataRow2["ori_OrderID"] = OrderID;
			dataRow2["CargoOrderItemID"] = RuntimeHelpers.GetObjectValue(dataRow["coi_ID"]);
			dataRow2["ori_ProductID"] = RuntimeHelpers.GetObjectValue(dataRow["cou_ProductID"]);
			dataRow2["Product"] = RuntimeHelpers.GetObjectValue(dataRow["Product"]);
			dataRow2["ori_ItemUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["cou_ItemUnitID"]);
			dataRow2["ori_ItemUnit"] = RuntimeHelpers.GetObjectValue(dataRow["ItemUnit"]);
			dataRow2["ori_Rounding"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Rounding"]);
			dataRow2["ori_Quantity"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Quantity"]);
			dataRow2["ori_SUItemUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["cou_ItemUnitID"]);
			dataRow2["ori_SUItemUnit"] = RuntimeHelpers.GetObjectValue(dataRow["ItemUnit"]);
			dataRow2["ori_SURounding"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Rounding"]);
			dataRow2["ori_QuantitySU"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Quantity"]);
			dataRow2["ori_Volume"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Volume"]);
			dataRow2["ori_VolumeUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["cou_VolumeUnitID"]);
			dataRow2["ori_VolumeConversion"] = RuntimeHelpers.GetObjectValue(dataRow["VolumeConversion"]);
			dataRow2["ori_VolumeRounding"] = RuntimeHelpers.GetObjectValue(dataRow["VolumeRounding"]);
			dataRow2["ori_Weight"] = RuntimeHelpers.GetObjectValue(dataRow["cou_Weight"]);
			dataRow2["ori_WeightUnitID"] = RuntimeHelpers.GetObjectValue(dataRow["cou_WeightUnitID"]);
			dataRow2["ori_WeightConversion"] = RuntimeHelpers.GetObjectValue(dataRow["WeightConversion"]);
			dataRow2["ori_WeightRounding"] = RuntimeHelpers.GetObjectValue(dataRow["WeightRounding"]);
			dataRow2["ori_SSCC"] = RuntimeHelpers.GetObjectValue(dataRow["cou_SSCC"]);
			dataRow2["ori_LogisticUnitID"] = _GetLogisticUnitID(LogistSiteID);
			dataRow2["ori_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["coi_DomainID"]);
			dsOrderItem.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderItemAttr(int OrderItemID, int CargoOrderItemID)
	{
		DataRow[] array = dsCargoOrderItemAttr.Tables[0].Select("gpv_CargoOrderItemID = " + Conversions.ToString(CargoOrderItemID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderItemAttr.Tables[0].NewRow();
			dataRow2["oiv_ID"] = DatasetTools.GetNextID(dsOrderItemAttr, "oiv_ID");
			dataRow2["oiv_OrderItemID"] = OrderItemID;
			dataRow2["oiv_AttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["gpv_AttributeID"]);
			dataRow2["oiv_Value"] = RuntimeHelpers.GetObjectValue(dataRow["gpv_Value"]);
			dataRow2["oiv_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["gpv_DomainID"]);
			dataRow2["sat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["sat_Name"]);
			dataRow2["sat_TypeID"] = RuntimeHelpers.GetObjectValue(dataRow["sat_TypeID"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["ListValue"] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
			dsOrderItemAttr.Tables[0].Rows.Add(dataRow2);
		}
	}

	private void _OrderItemAttrOrd(int OrderItemID, int CargoOrderItemID)
	{
		DataRow[] array = dsCargoOrderItemAttrOrd.Tables[0].Select("giv_CargoOrderItemID = " + Conversions.ToString(CargoOrderItemID));
		foreach (DataRow dataRow in array)
		{
			DataRow dataRow2 = dsOrderItemAttrOrd.Tables[0].NewRow();
			dataRow2["oov_ID"] = DatasetTools.GetNextID(dsOrderItemAttrOrd, "oov_ID");
			dataRow2["oov_OrderItemID"] = OrderItemID;
			dataRow2["oov_OrderAttributeID"] = RuntimeHelpers.GetObjectValue(dataRow["giv_AttributeID"]);
			dataRow2["oov_Value"] = RuntimeHelpers.GetObjectValue(dataRow["giv_Value"]);
			dataRow2["oov_DomainID"] = RuntimeHelpers.GetObjectValue(dataRow["giv_DomainID"]);
			dataRow2["att_Code"] = RuntimeHelpers.GetObjectValue(dataRow["att_Code"]);
			dataRow2["oat_TypeID"] = RuntimeHelpers.GetObjectValue(dataRow["oat_TypeID"]);
			dataRow2["oat_Name"] = RuntimeHelpers.GetObjectValue(dataRow["oat_Name"]);
			dataRow2["ListValue"] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
			dsOrderItemAttrOrd.Tables[0].Rows.Add(dataRow2);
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
