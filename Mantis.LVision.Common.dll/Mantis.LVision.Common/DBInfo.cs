using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class DBInfo
{
	public static int GetDefaultDepositorID(ILVisionForm pFrm)
	{
		int result = default;
		try
		{
			WsDepositors wsDepositors = new WsDepositors();
			DataSet dataSet = wsDepositors.OpenDepositors(pFrm);
			if (dataSet == null || dataSet.Tables.Count == 0)
			{
				result = 0;
				return result;
			}
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				result = 0;
				return result;
			}
			if (dataSet.Tables[0].Rows.Count == 1)
			{
				result = Conversions.ToInteger(dataSet.Tables[0].Rows[0]["dep_ID"]);
				return result;
			}
			if (dataSet.Tables[0].Rows.Count > 1)
			{
				result = 0;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsDepositors wsDepositors = null;
			DataSet dataSet = null;
		}
		return result;
	}

	public static void GetDepositorInfo(ILVisionForm pFrm, int depID, [Optional][DefaultParameterValue(false)] ref bool bGenerateSSCC, [Optional][DefaultParameterValue(false)] ref bool bRetention, [Optional][DefaultParameterValue(false)] ref bool bPrintPaletLabelLED, [Optional][DefaultParameterValue(false)] ref bool bCheckSNQuantityLED)
	{
		try
		{
			WsDepositors wsDepositors = new WsDepositors();
			DataSet dataSet = wsDepositors.OpenDepositorByID(depID, pFrm);
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (dataRow.IsNull("dep_GenerateSSCCLED"))
			{
				bGenerateSSCC = false;
			}
			else
			{
				bGenerateSSCC = Operators.ConditionalCompareObjectEqual(dataRow["dep_GenerateSSCCLED"], 1, TextCompare: false);
			}
			if (dataRow.IsNull("dep_ReceiptRetentionLED"))
			{
				bRetention = false;
			}
			else
			{
				bRetention = Operators.ConditionalCompareObjectEqual(dataRow["dep_ReceiptRetentionLED"], 1, TextCompare: false);
			}
			if (!dataRow.IsNull("dep_PrintPaletLabelLED") && Operators.ConditionalCompareObjectEqual(dataRow["dep_PrintPaletLabelLED"], "1", TextCompare: false))
			{
				bPrintPaletLabelLED = true;
			}
			else
			{
				bPrintPaletLabelLED = false;
			}
			if (dataSet.Tables[0].Columns.Contains("dep_CheckSNQuantityLED") && !dataRow.IsNull("dep_CheckSNQuantityLED") && Operators.ConditionalCompareObjectEqual(dataRow["dep_CheckSNQuantityLED"], "1", TextCompare: false))
			{
				bCheckSNQuantityLED = true;
			}
			else
			{
				bCheckSNQuantityLED = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsDepositors wsDepositors = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
	}

	public static int GetProductRetention(ILVisionForm pFrm, int prdID, [Optional][DefaultParameterValue(false)] ref bool SNLED, [Optional][DefaultParameterValue(null)] ref string code, [Optional][DefaultParameterValue(null)] ref string description, [Optional][DefaultParameterValue(null)] ref string validation, [Optional][DefaultParameterValue(0)] ref int ReceiptReserveReasonID, [Optional][DefaultParameterValue(false)] ref bool bSNTopQtyLED, [Optional][DefaultParameterValue(false)] ref bool SNPerSSCCLED)
	{
		try
		{
			WsProduct wsProduct = new WsProduct();
			DataSet dataSet = wsProduct.OpenProductByID(prdID, pFrm);
			if (dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count == 0)
			{
				return 0;
			}
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			int result = ((!dataRow.IsNull("prd_RetentionPercentage")) ? ((Operators.ConditionalCompareObjectGreater(dataRow["prd_RetentionPercentage"], 0, TextCompare: false) && Operators.ConditionalCompareObjectLessEqual(dataRow["prd_RetentionPercentage"], 100, TextCompare: false)) ? Conversions.ToInteger(dataRow["prd_RetentionPercentage"]) : 0) : 0);
			if (!dataRow.IsNull("prd_PrimaryCode"))
			{
				code = Conversions.ToString(dataRow["prd_PrimaryCode"]);
			}
			if (!dataRow.IsNull("prd_Description"))
			{
				description = Conversions.ToString(dataRow["prd_Description"]);
			}
			if (dataRow.Table.Columns.Contains("prd_Validation") && dataRow.Table.Columns.Contains("prd_UseLocalValidationLED") && !dataRow.IsNull("prd_UseLocalValidationLED") && Operators.ConditionalCompareObjectEqual(dataRow["prd_UseLocalValidationLED"], 1, TextCompare: false) && !dataRow.IsNull("prd_Validation"))
			{
				validation = Conversions.ToString(dataRow["prd_Validation"]);
			}
			if (dataRow.Table.Columns.Contains("prd_ReceiptReserveReasonID") && !dataRow.IsNull("prd_ReceiptReserveReasonID"))
			{
				ReceiptReserveReasonID = Conversions.ToInteger(dataRow["prd_ReceiptReserveReasonID"]);
			}
			if (dataRow.Table.Columns.Contains("pls_SNPerSSCCLED") && !dataRow.IsNull("pls_SNPerSSCCLED") && Conversions.ToInteger(dataRow["pls_SNPerSSCCLED"]) == 1)
			{
				SNPerSSCCLED = true;
			}
			else
			{
				SNPerSSCCLED = false;
			}
			if (dataRow.IsNull("prd_SNLED") || Operators.ConditionalCompareObjectEqual(dataRow["prd_SNLED"], 0, TextCompare: false))
			{
				SNLED = false;
			}
			else
			{
				SNLED = true;
			}
			if (dataRow.Table.Columns.Contains("pls_TopQtySNLED"))
			{
				if (dataRow.IsNull("pls_TopQtySNLED") || Operators.ConditionalCompareObjectEqual(dataRow["pls_TopQtySNLED"], 0, TextCompare: false))
				{
					bSNTopQtyLED = false;
				}
				else
				{
					bSNTopQtyLED = true;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsProduct wsProduct = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
	}

	public static int GetShipmentStatusID(ILVisionForm frm, string code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsOrder wsOrder = new WsOrder();
			DataSet dataSet = wsOrder.OpenShipmentStatus(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["sst_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(row["sst_Code"], " - "), row["MessageName"]));
				result = Conversions.ToInteger(row["sst_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetShipmentStatusID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsOrder wsOrder = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetProgressStatusID(ILVisionForm frm, string code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsPurchaseOrder wsPurchaseOrder = new WsPurchaseOrder();
			DataSet dataSet = wsPurchaseOrder.OpenProgressStatus(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["pst_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(row["pst_Code"], " - "), row["MessageName"]));
				result = Conversions.ToInteger(row["pst_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetProgressStatusID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsPurchaseOrder wsPurchaseOrder = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetOrderStatusID(ILVisionForm frm, string code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsOrder wsOrder = new WsOrder();
			DataSet dataSet = wsOrder.OpenOrderStatus(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["ors_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(row["ors_Code"], " - "), row["Status"]));
				result = Conversions.ToInteger(row["ors_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetOrderStatusID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsOrder wsOrder = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetUnitUseLevelID(ILVisionForm frm, int code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsProduct wsProduct = new WsProduct();
			DataSet dataSet = wsProduct.OpenItemUnitUseLevel(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["iuu_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(row["iuu_Description"]);
				result = Conversions.ToInteger(row["iuu_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetUnitUseLevelID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsProduct wsProduct = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetCountStatusID(ILVisionForm frm, string code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsCount wsCount = new WsCount();
			DataSet dataSet = wsCount.CountStatus(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["cns_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(row["CountStatusDescription"]);
				result = Conversions.ToInteger(row["cns_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetCountStatusID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsCount wsCount = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetComplaintActivityStatusID(ILVisionForm frm, string code, [Optional][DefaultParameterValue("")] ref string description)
	{
		int result;
		try
		{
			WsComplaint wsComplaint = new WsComplaint();
			DataSet dataSet = wsComplaint.OpenComplaintActivityStatus(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row["cas_Code"], code, TextCompare: false))
				{
					continue;
				}
				description = Conversions.ToString(row["cas_Description"]);
				result = Conversions.ToInteger(row["cas_ID"]);
				goto end_IL_0001;
			}
			result = 0;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetOrderStatusID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsComplaint wsComplaint = null;
			DataSet dataSet = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetDefaultLengthID(ILVisionForm frm, ref double conversion, [Optional][DefaultParameterValue(0)] ref int rounding, [Optional][DefaultParameterValue("")] ref string description, [Optional][DefaultParameterValue("")] ref string code, [Optional][DefaultParameterValue("")] ref string code_description)
	{
		int result;
		try
		{
			WsUom wsUom = new WsUom();
			DataRow dataRow = Tools.FindRow(wsUom.OpenDimension(frm), "umd_DefaultLED", 1);
			if (dataRow == null)
			{
				conversion = 1.0;
				result = 0;
			}
			else
			{
				rounding = Conversions.ToInteger(dataRow["umd_Rounding"]);
				conversion = ConversionTools.GetConversion(dataRow, "umd_Conversion", "umd_ConvExponent");
				code = Conversions.ToString(dataRow["umd_Code"]);
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umd_Description"], " - "), dataRow["umd_Code"]));
				code_description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umd_Code"], " - "), dataRow["umd_Description"]));
				result = Conversions.ToInteger(dataRow["umd_ID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetDefaultLengthID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUom wsUom = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetDefaultWeightID(ILVisionForm frm, ref double conversion, [Optional][DefaultParameterValue(0)] ref int rounding, [Optional][DefaultParameterValue("")] ref string description, [Optional][DefaultParameterValue("")] ref string code, [Optional][DefaultParameterValue("")] ref string code_description)
	{
		int result;
		try
		{
			WsUom wsUom = new WsUom();
			DataRow dataRow = Tools.FindRow(wsUom.OpenWeight(frm), "umw_DefaultLED", 1);
			if (dataRow == null)
			{
				conversion = 1.0;
				result = 0;
			}
			else
			{
				rounding = Conversions.ToInteger(dataRow["umw_Rounding"]);
				conversion = ConversionTools.GetConversion(dataRow, "umw_Conversion", "umw_ConvExponent");
				code = Conversions.ToString(dataRow["umw_Code"]);
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umw_Description"], " - "), dataRow["umw_Code"]));
				code_description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umw_Code"], " - "), dataRow["umw_Description"]));
				result = Conversions.ToInteger(dataRow["umw_ID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetDefaultWeightID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUom wsUom = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public static int GetDefaultVolumeID(ILVisionForm frm, ref double conversion, [Optional][DefaultParameterValue(0)] ref int rounding, [Optional][DefaultParameterValue("")] ref string description, [Optional][DefaultParameterValue("")] ref string code, [Optional][DefaultParameterValue("")] ref string code_description)
	{
		int result;
		try
		{
			WsUom wsUom = new WsUom();
			DataRow dataRow = Tools.FindRow(wsUom.OpenVolume(frm), "umv_DefaultLED", 1);
			if (dataRow == null)
			{
				conversion = 1.0;
				result = 0;
			}
			else
			{
				rounding = Conversions.ToInteger(dataRow["umv_Rounding"]);
				conversion = ConversionTools.GetConversion(dataRow, "umv_Conversion", "umv_ConvExponent");
				code = Conversions.ToString(dataRow["umv_Code"]);
				description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umv_Description"], " - "), dataRow["umv_Code"]));
				code_description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umv_Code"], " - "), dataRow["umv_Description"]));
				result = Conversions.ToInteger(dataRow["umv_ID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetDefaultVolumeID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUom wsUom = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public double GetDefaultConversion(ILVisionForm frm, int dimensionCode, [Optional][DefaultParameterValue(0)] ref int rounding)
	{
		try
		{
			wsUnit wsUnit2 = new wsUnit();
			DataSet ds = wsUnit2.OpenUnitByTypeAndDimension(Constants.UNIT_TYPE_BASIC, dimensionCode, frm);
			DataRow dataRow = Tools.FindRow(ds, "unt_DefaultLED", 1);
			if (dataRow == null)
			{
				return 1.0;
			}
			rounding = Conversions.ToInteger(dataRow["unt_Rounding"]);
			return ConversionTools.GetConversion(dataRow, "unt_Conversion", "unt_ConvExponent");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			wsUnit wsUnit2 = null;
			DataSet ds = null;
		}
	}

	public static int GetRefBaseWeightID(ILVisionForm frm, [Optional][DefaultParameterValue("")] ref string description)
	{
		DataRow dataRow = null;
		int result;
		try
		{
			WsUom wsUom = new WsUom();
			DataSet dataSet = wsUom.OpenWeight(frm);
			if (dataSet.Tables[0].Rows[0].IsNull("umw_BaseUnitID"))
			{
				goto IL_00c7;
			}
			dataRow = dataSet.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["umw_BaseUnitID"]));
			if (dataRow == null)
			{
				goto IL_00c7;
			}
			description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umw_Description"], " - "), dataRow["umw_Code"]));
			result = Conversions.ToInteger(dataRow["umw_ID"]);
			goto end_IL_0003;
			IL_00c7:
			result = 0;
			end_IL_0003:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetRefBaseWeightID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUom wsUom = null;
			DataSet dataSet = null;
			dataRow = null;
		}
		return result;
	}

	public static int GetRefBaseVolumeID(ILVisionForm frm, [Optional][DefaultParameterValue("")] ref string description)
	{
		DataRow dataRow = null;
		int result;
		try
		{
			WsUom wsUom = new WsUom();
			DataSet dataSet = wsUom.OpenVolume(frm);
			if (dataSet.Tables[0].Rows[0].IsNull("umv_BaseUnitID"))
			{
				goto IL_00c7;
			}
			dataRow = dataSet.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["umv_BaseUnitID"]));
			if (dataRow == null)
			{
				goto IL_00c7;
			}
			description = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(dataRow["umv_Description"], " - "), dataRow["umv_Code"]));
			result = Conversions.ToInteger(dataRow["umv_ID"]);
			goto end_IL_0003;
			IL_00c7:
			result = 0;
			end_IL_0003:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "GetRefBaseVolumeID");
			result = 0;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUom wsUom = null;
			DataSet dataSet = null;
			dataRow = null;
		}
		return result;
	}

	public static DataSet GetLanguages(LVBasicForm frm, [Optional][DefaultParameterValue(0)] ref int defaultLangID, [Optional][DefaultParameterValue("")] ref string defaultLang)
	{
		try
		{
			WsLanguages wsLanguages = new WsLanguages();
			DataSet dataSet = wsLanguages.Open(frm, "");
			defaultLangID = 0;
			defaultLang = "";
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (!row.IsNull("lan_DefaultLed") && Operators.ConditionalCompareObjectEqual(row["lan_DefaultLed"], 1, TextCompare: false))
				{
					defaultLangID = Conversions.ToInteger(row["lan_ID"]);
					defaultLang = Conversions.ToString(row["lan_Description"]);
					break;
				}
			}
			return dataSet;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsLanguages wsLanguages = null;
		}
	}

	public static void FillGeoSectors(ILVisionForm frm, ref LVCombobox combo, string searchCode, [Optional][DefaultParameterValue(null)] ref DataSet dsAllGeoSectors, [Optional][DefaultParameterValue(null)] ref DataSet dsAllGeoSectorCodes)
	{
		try
		{
			int num = ProposeGeoSector(frm, searchCode, ref dsAllGeoSectors, ref dsAllGeoSectorCodes);
			if (combo.Items.Count == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillCombo(combo, dsAllGeoSectors, "ges_Code", "ges_ID", "ges_Description");
				combo.Fill_Result = dsAllGeoSectors;
			}
			if (combo.Items.Count <= 0)
			{
				return;
			}
			if (combo.Items.Count == 1)
			{
				combo.SelectedIndex = 0;
			}
			else if (num > 0)
			{
				if (combo.SelectedIndex == -1)
				{
					combo.SelectedValue = num;
				}
				else if (num != Conversions.ToInteger(combo.SelectedValue))
				{
					combo.SelectedValue = num;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "FillGeoSectors", (LVBasicForm)frm);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
		}
	}

	public static void FillGeoSectorsMultiple(ILVisionForm frm, ref LVMultipleCombobox combo, string searchCode, [Optional][DefaultParameterValue(null)] ref DataSet dsAllGeoSectors, [Optional][DefaultParameterValue(null)] ref DataSet dsAllGeoSectorCodes)
	{
		try
		{
			int num = ProposeGeoSector(frm, searchCode, ref dsAllGeoSectors, ref dsAllGeoSectorCodes);
			if (combo.Items.Count == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillCombo(combo, dsAllGeoSectors, "ges_Code", "ges_ID", "ges_Description");
				combo.Fill_Result = dsAllGeoSectors;
			}
			if (combo.Items.Count <= 0)
			{
				return;
			}
			if (combo.Items.Count == 1)
			{
				combo.SelectedIndex = 0;
			}
			else if (num > 0)
			{
				if (combo.SelectedIndex == -1)
				{
					combo.SelectedValue = num;
				}
				else if (num != Conversions.ToInteger(combo.SelectedValue))
				{
					combo.SelectedValue = num;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "FillGeoSectors", (LVBasicForm)frm);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
		}
	}

	private static int ProposeGeoSector(ILVisionForm frm, string searchCode, [Optional][DefaultParameterValue(null)] ref DataSet dsALLGeoSectors, [Optional][DefaultParameterValue(null)] ref DataSet dsALLGeoSectorCodes)
	{
		try
		{
			WsDepositors wsDepositors = new WsDepositors();
			if (dsALLGeoSectors == null)
			{
				dsALLGeoSectors = wsDepositors.OpenGeoSector(frm);
			}
			if (Operators.CompareString(searchCode, string.Empty, TextCompare: false) == 0)
			{
				return 0;
			}
			if (dsALLGeoSectorCodes == null)
			{
				dsALLGeoSectorCodes = wsDepositors.OpenGeoSectorCode(frm);
			}
			foreach (DataRow row in dsALLGeoSectorCodes.Tables[0].Rows)
			{
				if (row.IsNull("gsc_FromCode") || row.IsNull("gsc_ToCode"))
				{
					continue;
				}
				if (Conversions.ToString(row["gsc_FromCode"]).Length == searchCode.Length)
				{
					if (Operators.CompareString(searchCode, Conversions.ToString(row["gsc_FromCode"]), TextCompare: false) >= 0 && Operators.CompareString(searchCode, Conversions.ToString(row["gsc_ToCode"]), TextCompare: false) <= 0)
					{
						return Conversions.ToInteger(row["gsc_GeoSectorID"]);
					}
				}
				else if (Conversions.ToString(row["gsc_FromCode"]).Length > searchCode.Length && Operators.CompareString(searchCode.PadLeft(Conversions.ToString(row["gsc_FromCode"]).Length, ' '), Conversions.ToString(row["gsc_FromCode"]), TextCompare: false) >= 0 && Operators.CompareString(searchCode.PadLeft(Conversions.ToString(row["gsc_FromCode"]).Length, ' '), Conversions.ToString(row["gsc_ToCode"]), TextCompare: false) <= 0)
				{
					return Conversions.ToInteger(row["gsc_GeoSectorID"]);
				}
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsDepositors wsDepositors = null;
		}
	}
}
