using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CStockAttributesDisplay
{
	public class CustomButton : LVButton
	{
		public LVDateTimePicker Datepicker;

		public string Content;

		public LVTextBox TextBox;

		public ILVisionForm frm;

		public CStockAttributesItem[] arrStockAttr;

		public int ProductID;

		public CustomButton()
		{
			Click += CustomButton_Click;
		}

		private void CustomButton_Click(object sender, EventArgs e)
		{
			if (Operators.CompareString(Content, string.Empty, TextCompare: false) == 0 || frm == null || TextBox == null)
			{
				return;
			}
			checked
			{
				try
				{
					string content = Content;
					content = content.Replace("${INPUT}", TextBox.Text);
					if (arrStockAttr != null && arrStockAttr.Length > 0)
					{
						content = content.Replace("${PRODUCTID}", Conversions.ToString(ProductID));
					}
					if (content.IndexOf("${SA") >= 0 && arrStockAttr != null && arrStockAttr.Length > 0)
					{
						WsSchemas wsSchemas = new WsSchemas();
						DataSet dataSet = wsSchemas.Open(frm, "LV_StockAttributesValues");
						DataSet dsValuesEx = wsSchemas.Open(frm, "LV_StockAttributesValuesEx");
						SetAttributesToDataset(frm, 1, arrStockAttr, dataSet, dsValuesEx);
						int num = arrStockAttr.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							foreach (DataRow row in dataSet.Tables[0].Rows)
							{
								if (Operators.ConditionalCompareObjectEqual(row["sav_AttributeID"], arrStockAttr[i].ID, TextCompare: false))
								{
									content = content.Replace("${SA:" + arrStockAttr[i].Code + "}", Conversions.ToString(Operators.ConcatenateObject(row["sav_value"], "")));
									break;
								}
							}
						}
					}
					if (Operators.CompareString(content, string.Empty, TextCompare: false) != 0)
					{
						content = content.Trim();
					}
					if (Operators.CompareString(content, string.Empty, TextCompare: false) == 0 || !content.StartsWith("${SQL:"))
					{
						return;
					}
					content = content.Remove(content.Length - 1, 1);
					WsDepositors wsDepositors = new WsDepositors();
					DataSet dataSet2 = wsDepositors.ExportRunSQL(content.Substring("${SQL:".Length), frm);
					if (dataSet2 == null || dataSet2.Tables.Count <= 0 || dataSet2.Tables[0].Rows.Count <= 0)
					{
						return;
					}
					if (dataSet2.Tables[0].Rows[0].IsNull(0))
					{
						if (Datepicker != null)
						{
							Datepicker.Checked = false;
						}
					}
					else if (Datepicker != null && Microsoft.VisualBasic.Information.IsDate(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0][0])))
					{
						Datepicker.Checked = true;
						Datepicker.Value = Conversions.ToDate(dataSet2.Tables[0].Rows[0][0]);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception pex = ex;
					CException.Message(pex);
					TextBox.Text = string.Empty;
					ProjectData.ClearProjectError();
				}
			}
		}
	}

	public enum AttributesDisplayType
	{
		TYPE_ALL,
		TYPE_VARIANT,
		TYPE_LOT
	}

	private class LotAttributeCombo : LVCombobox
	{
		protected override void OnValidating(CancelEventArgs e)
		{
			if (Operators.CompareString(Text, string.Empty, TextCompare: false) != 0 && SelectedValue == null)
			{
				e.Cancel = true;
				Text = string.Empty;
			}
			base.OnValidating(e);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__31_002D0
	{
		public DataRow _0024VB_0024Local_rfix;

		public _Closure_0024__31_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		public _Closure_0024__31_002D0(_Closure_0024__31_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_rfix = arg0._0024VB_0024Local_rfix;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(CStockAttributesItem x)
		{
			return x.ID == Conversions.ToInteger(_0024VB_0024Local_rfix[_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.AttributeID]);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__31_002D1
	{
		public CStockFieldNamesEx _0024VB_0024Local_FieldsEx;

		public _Closure_0024__31_002D1(_Closure_0024__31_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_FieldsEx = arg0._0024VB_0024Local_FieldsEx;
			}
		}
	}

	public static void StockAttributesComboKeyPress(object sender, KeyPressEventArgs e)
	{
		checked
		{
			try
			{
				LVCombobox lVCombobox = (LVCombobox)sender;
				if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) != 0 || lVCombobox.SelectedIndex != -1)
				{
					return;
				}
				int num = lVCombobox.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (lVCombobox.Items[i] is ControlRoutines.comboItems && ((ControlRoutines.comboItems)lVCombobox.Items[i]).Text.ToLower(CultureInfo.InvariantCulture).StartsWith(lVCombobox.Text.ToLower(CultureInfo.InvariantCulture)))
					{
						lVCombobox.SelectedIndex = i;
						return;
					}
				}
				int num2 = lVCombobox.Items.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (lVCombobox.Items[i] is ControlRoutines.comboItems && ((ControlRoutines.comboItems)lVCombobox.Items[i]).Text.ToLower(CultureInfo.InvariantCulture).IndexOf(lVCombobox.Text.ToLower(CultureInfo.InvariantCulture)) >= 0)
					{
						lVCombobox.SelectedIndex = i;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public static CStockAttributesItem[] FillAttributesEx(ILVisionForm frm, DataSet StockAttributesDataset)
	{
		return _FillProductAttributes(frm, -1L, bReceipt: false, AttributesDisplayType.TYPE_ALL, null, StockAttributesDataset);
	}

	public static CStockAttributesItem[] FillAttributes(ILVisionForm frm, long prdID)
	{
		return _FillProductAttributes(frm, prdID, bReceipt: false);
	}

	public static CStockAttributesItem[] FillAttributesVariant(ILVisionForm frm, long prdID)
	{
		return _FillProductAttributes(frm, prdID, bReceipt: false, AttributesDisplayType.TYPE_VARIANT);
	}

	public static CStockAttributesItem[] FillAttributesLot(ILVisionForm frm, long prdID)
	{
		return _FillProductAttributes(frm, prdID, bReceipt: false, AttributesDisplayType.TYPE_LOT);
	}

	public static CStockAttributesItem[] FillAttributes(ILVisionForm frm, long prdID, bool bReceipt)
	{
		return _FillProductAttributes(frm, prdID, bReceipt);
	}

	public static CStockAttributesItem[] FillAttributesProductAndDepositor(ILVisionForm frm, long prdID, bool bReceipt, int depositorID)
	{
		return _FillProductAttributes(frm, prdID, bReceipt, AttributesDisplayType.TYPE_ALL, null, null, depositorID);
	}

	public static CStockAttributesItem[] FillAttributes(ILVisionForm frm, int[] productIDS, bool bReceipt = true)
	{
		return _FillProductAttributes(frm, -1L, bReceipt: false, AttributesDisplayType.TYPE_ALL, productIDS);
	}

	public static CStockAttributesItem[] FillAttributesProductsAndDepositor(ILVisionForm frm, int[] productIDS, bool bReceipt, int depositorID)
	{
		return _FillProductAttributes(frm, -1L, bReceipt: false, AttributesDisplayType.TYPE_ALL, productIDS, null, depositorID);
	}

	private static CStockAttributesItem[] _FillProductAttributes(ILVisionForm frm, long prdID, bool bReceipt, AttributesDisplayType AttributeType = AttributesDisplayType.TYPE_ALL, int[] productIDS = null, DataSet StockAttributesDataset = null, int DepositorID = -1)
	{
		checked
		{
			try
			{
				int num = default;
				if (frm.Parameters["sys_VariantAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_VariantAttributeID"])))
				{
					num = Conversions.ToInteger(frm.Parameters["sys_VariantAttributeID"]);
				}
				int num2 = default;
				if (frm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_LotAttributeID"])))
				{
					num2 = Conversions.ToInteger(frm.Parameters["sys_LotAttributeID"]);
				}
				WsProduct wsProduct = new WsProduct();
				DataSet dataSet = default;
				if (productIDS == null)
				{
					dataSet = ((StockAttributesDataset == null) ? wsProduct.OpenProductStockAttributes(prdID, frm) : StockAttributesDataset);
				}
				else
				{
					DataSet dataSet2 = wsProduct.OpenUnionProductStockAttributes(productIDS, frm);
					foreach (DataRow row in dataSet2.Tables[0].Rows)
					{
						if (dataSet == null)
						{
							dataSet = dataSet2.Clone();
							dataSet.Tables[0].ImportRow(row);
						}
						else if (dataSet.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("psa_AttributeID = ", row["psa_AttributeID"]))).Length == 0)
						{
							dataSet.Tables[0].ImportRow(row);
						}
					}
				}
				CStockAttributesItem[] array = default;
				if (dataSet != null)
				{
					foreach (DataRow row2 in dataSet.Tables[0].Rows)
					{
						if (AttributeType != AttributesDisplayType.TYPE_ALL && (AttributeType != AttributesDisplayType.TYPE_VARIANT || !Operators.ConditionalCompareObjectEqual(CUtilities.IsFieldNull(RuntimeHelpers.GetObjectValue(row2["psa_UseInVariantLED"]), 0), 1, TextCompare: false)) && (AttributeType != AttributesDisplayType.TYPE_LOT || !Operators.ConditionalCompareObjectEqual(CUtilities.IsFieldNull(RuntimeHelpers.GetObjectValue(row2["psa_UseInLotLED"]), 0), 1, TextCompare: false) || 1 == 0))
						{
							continue;
						}
						array = ((array != null) ? ((CStockAttributesItem[])Utils.CopyArray(array, new CStockAttributesItem[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1])) : new CStockAttributesItem[1]);
						int num3 = Microsoft.VisualBasic.Information.UBound(array);
						array[num3] = new CStockAttributesItem();
						array[num3].ID = Conversions.ToLong(row2["psa_AttributeID"]);
						array[num3].Description = Conversions.ToString(row2["sat_Name"]);
						array[num3].Code = Conversions.ToString(row2["sat_Code"]);
						array[num3].Type = Conversions.ToString(row2["att_Code"]);
						if (row2.IsNull("psa_UniquePerCULED") || Operators.ConditionalCompareObjectEqual(row2["psa_UniquePerCULED"], 0, TextCompare: false))
						{
							array[num3].UniquePerCULED = false;
						}
						else
						{
							array[num3].UniquePerCULED = true;
						}
						if (row2.Table.Columns.Contains("sat_Transformation") && !row2.IsNull("sat_Transformation"))
						{
							array[num3].CustomContent = Conversions.ToString(row2["sat_Transformation"]);
						}
						if (row2.Table.Columns.Contains("sat_ValueListSQL") && !row2.IsNull("sat_ValueListSQL"))
						{
							array[num3].CustomValues = Conversions.ToString(row2["sat_ValueListSQL"]);
							if (!string.IsNullOrEmpty(array[num3].CustomValues) && DepositorID > 0)
							{
								array[num3].CustomValues = array[num3].CustomValues.Replace("${DEPOSITORID}", DepositorID.ToString());
							}
						}
						if (row2.Table.Columns.Contains("psa_OrderPreferenceLED"))
						{
							if (row2.IsNull("psa_OrderPreferenceLED") || Operators.ConditionalCompareObjectEqual(row2["psa_OrderPreferenceLED"], 0, TextCompare: false))
							{
								array[num3].OrderPreferenceLED = 0;
							}
							else
							{
								array[num3].OrderPreferenceLED = 1;
							}
						}
						if (bReceipt)
						{
							if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["avo_Code"])))
							{
								array[num3].AutoValueOverrideCode = Conversions.ToInteger(row2["avo_Code"]);
							}
							else
							{
								array[num3].AutoValueOverrideCode = 0;
							}
						}
						else
						{
							array[num3].AutoValueOverrideCode = 0;
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sat_LastCounterRefValue"])))
						{
							array[num3].LastCounterRefValue = Conversions.ToString(row2["sat_LastCounterRefValue"]);
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sat_Counter"])))
						{
							array[num3].Counter = Conversions.ToLong(row2["sat_Counter"]);
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sat_Formula"])))
						{
							array[num3].Formula = Conversions.ToString(row2["sat_Formula"]);
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sat_DefaultValue"])))
						{
							array[num3].DefaultValue = Conversions.ToString(row2["sat_DefaultValue"]);
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sat_DefaultCode"])))
						{
							array[num3].DefaultCode = Conversions.ToString(row2["sat_DefaultCode"]);
						}
						else
						{
							array[num3].DefaultCode = string.Empty;
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["psa_MultipleValuesLED"])))
						{
							array[num3].MultipleValues = Conversions.ToInteger(row2["psa_MultipleValuesLED"]);
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["psa_UseInVariantLED"])))
						{
							if (Operators.ConditionalCompareObjectEqual(row2["psa_UseInVariantLED"], 1, TextCompare: false))
							{
								array[num3].UseInVariantLED = true;
							}
							else
							{
								array[num3].UseInVariantLED = false;
							}
						}
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["psa_UseInLotLED"])))
						{
							if (Operators.ConditionalCompareObjectEqual(row2["psa_UseInLotLED"], 1, TextCompare: false))
							{
								array[num3].UseInLotLED = true;
							}
							else
							{
								array[num3].UseInLotLED = false;
							}
						}
						array[num3].ProductID = (int)prdID;
						if (array[num3].ID == num)
						{
							array[num3].Type = Constants.ATTR_LIST;
						}
						if (Operators.CompareString(array[num3].Type, Constants.ATTR_LIST, TextCompare: false) != 0)
						{
							continue;
						}
						WsAttributes wsAttributes = new WsAttributes();
						DataSet dataSet3 = wsAttributes.OpenStockAttributeListByProduct(Conversions.ToInteger(row2["psa_attributeID"]), (int)prdID, frm.LogisticSiteID, frm);
						array[num3].DatasetList = dataSet3;
						List<AttributeList> list = new List<AttributeList>();
						DataRow[] array2 = dataSet3.Tables[0].Select("", "sal_Code");
						foreach (DataRow dataRow2 in array2)
						{
							AttributeList item = default;
							if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["sal_Code"])))
							{
								item.Code = Conversions.ToString(dataRow2["sal_Code"]);
							}
							if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["sal_Value"])))
							{
								item.Value = Conversions.ToString(dataRow2["sal_Value"]);
							}
							list.Add(item);
						}
						array[num3].List = list.ToArray();
					}
				}
				if (array == null)
				{
					return array;
				}
				int num4 = 0;
				int num5 = array.Length - 1;
				CStockAttributesItem[] array3 = default;
				for (int j = 0; j <= num5; j++)
				{
					if (array[j].ID == num)
					{
						array3 = (CStockAttributesItem[])Utils.CopyArray(array3, new CStockAttributesItem[num4 + 1]);
						Array.Copy(array, j, array3, num4, 1);
						num4++;
						break;
					}
				}
				int num6 = array.Length - 1;
				for (int j = 0; j <= num6; j++)
				{
					if (array[j].UseInVariantLED && !array[j].UseInLotLED)
					{
						array3 = (CStockAttributesItem[])Utils.CopyArray(array3, new CStockAttributesItem[num4 + 1]);
						Array.Copy(array, j, array3, num4, 1);
						num4++;
					}
				}
				int num7 = array.Length - 1;
				for (int j = 0; j <= num7; j++)
				{
					if (array[j].ID == num2)
					{
						array3 = (CStockAttributesItem[])Utils.CopyArray(array3, new CStockAttributesItem[num4 + 1]);
						Array.Copy(array, j, array3, num4, 1);
						num4++;
						break;
					}
				}
				int num8 = array.Length - 1;
				for (int j = 0; j <= num8; j++)
				{
					if (array[j].UseInLotLED)
					{
						array3 = (CStockAttributesItem[])Utils.CopyArray(array3, new CStockAttributesItem[num4 + 1]);
						Array.Copy(array, j, array3, num4, 1);
						num4++;
					}
				}
				int num9 = array.Length - 1;
				for (int j = 0; j <= num9; j++)
				{
					if (array[j].ID != num2 && !array[j].UseInLotLED && array[j].ID != num && !array[j].UseInVariantLED)
					{
						array3 = (CStockAttributesItem[])Utils.CopyArray(array3, new CStockAttributesItem[num4 + 1]);
						Array.Copy(array, j, array3, num4, 1);
						num4++;
					}
				}
				int num10 = array3.Length - 1;
				for (int j = 0; j <= num10; j++)
				{
					Array.Copy(array3, j, array, j, 1);
				}
				return array;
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
				WsAttributes wsAttributes = null;
			}
		}
	}

	public static CStockAttributesItem[] FillAttributes(ILVisionForm frm)
	{
		return _FillAttributes(frm, -1);
	}

	public static CStockAttributesItem[] FillDepositorAttributes(ILVisionForm frm, int depositorID)
	{
		return _FillAttributes(frm, depositorID);
	}

	private static CStockAttributesItem[] _FillAttributes(ILVisionForm frm, int depositorID)
	{
		try
		{
			WsAttributes wsAttributes = new WsAttributes();
			DataSet dataSet = ((depositorID != -1) ? wsAttributes.OpenStockAttributesByDepositor(depositorID, frm) : wsAttributes.OpenStockAttributes(frm));
			CStockAttributesItem[] array = default;
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				array = ((array != null) ? ((CStockAttributesItem[])Utils.CopyArray(array, new CStockAttributesItem[checked(Microsoft.VisualBasic.Information.UBound(array) + 1 + 1)])) : new CStockAttributesItem[1]);
				int num = Microsoft.VisualBasic.Information.UBound(array);
				array[num] = new CStockAttributesItem();
				array[num].ID = Conversions.ToLong(row["sat_ID"]);
				array[num].Description = Conversions.ToString(row["sat_Name"]);
				array[num].Code = Conversions.ToString(row["sat_Code"]);
				array[num].Type = Conversions.ToString(row["Code"]);
				array[num].AutoValueOverrideCode = 0;
				if (row.IsNull("sat_UniquePerCULED") || Operators.ConditionalCompareObjectEqual(row["sat_UniquePerCULED"], 0, TextCompare: false))
				{
					array[num].UniquePerCULED = false;
				}
				else
				{
					array[num].UniquePerCULED = true;
				}
				if (row.Table.Columns.Contains("sat_Transformation") && !row.IsNull("sat_Transformation"))
				{
					array[num].CustomContent = Conversions.ToString(row["sat_Transformation"]);
				}
				if (row.Table.Columns.Contains("sat_ValueListSQL") && !row.IsNull("sat_ValueListSQL"))
				{
					array[num].CustomValues = Conversions.ToString(row["sat_ValueListSQL"]);
					if (!string.IsNullOrEmpty(array[num].CustomValues) && depositorID > 0)
					{
						array[num].CustomValues = array[num].CustomValues.Replace("${DEPOSITORID}", depositorID.ToString());
					}
				}
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sat_DefaultValue"])))
				{
					array[num].DefaultValue = Conversions.ToString(row["sat_DefaultValue"]);
				}
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sat_DefaultCode"])))
				{
					array[num].DefaultCode = Conversions.ToString(row["sat_DefaultCode"]);
				}
				else
				{
					array[num].DefaultCode = string.Empty;
				}
				array[num].MultipleValues = 0;
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sat_MultipleValuesLED"])))
				{
					array[num].StockMultipleValues = Conversions.ToInteger(row["sat_MultipleValuesLED"]);
				}
				if (!Operators.ConditionalCompareObjectEqual(row["Code"], Constants.ATTR_LIST, TextCompare: false))
				{
					continue;
				}
				wsAttributes = new WsAttributes();
				DataSet dataSet2 = wsAttributes.OpenStockAttributeList(Conversions.ToInteger(row["sat_ID"]), frm);
				array[num].DatasetList = dataSet2;
				List<AttributeList> list = new List<AttributeList>();
				foreach (DataRow row2 in dataSet2.Tables[0].Rows)
				{
					AttributeList item = default;
					if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sal_Code"])))
					{
						item.Code = Conversions.ToString(row2["sal_Code"]);
					}
					if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["sal_Value"])))
					{
						item.Value = Conversions.ToString(row2["sal_Value"]);
					}
					list.Add(item);
				}
				array[num].List = list.ToArray();
			}
			return array;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsAttributes wsAttributes = null;
		}
	}

	private static void MenuRefreshComboCustomValues(object sender, EventArgs e)
	{
	}

	private static void MenuRefreshCombo(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = -1;
				CStockAttributesItem cStockAttributesItem = (CStockAttributesItem)((LVMenuStripItem)sender).Tag;
				if (cStockAttributesItem.pFrm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(cStockAttributesItem.pFrm.Parameters["sys_LotAttributeID"])))
				{
					num = Conversions.ToInteger(cStockAttributesItem.pFrm.Parameters["sys_LotAttributeID"]);
				}
				object objectValue = RuntimeHelpers.GetObjectValue(((LVCombobox)cStockAttributesItem.ctrl).SelectedValue);
				RefreshAttributesList(cStockAttributesItem.pFrm, cStockAttributesItem);
				((LVCombobox)cStockAttributesItem.ctrl).Clear();
				if (cStockAttributesItem.List != null)
				{
					ControlRoutines controlRoutines = new ControlRoutines();
					int num2 = cStockAttributesItem.List.Length - 1;
					for (int i = 0; i <= num2; i++)
					{
						if (cStockAttributesItem.ID == num)
						{
							controlRoutines.AppendToCombo((LVCombobox)cStockAttributesItem.ctrl, cStockAttributesItem.List[i].Code, cStockAttributesItem.List[i].Value);
						}
						else
						{
							controlRoutines.AppendToCombo((LVCombobox)cStockAttributesItem.ctrl, cStockAttributesItem.List[i].Code + " - " + cStockAttributesItem.List[i].Value, cStockAttributesItem.List[i].Value);
						}
					}
				}
				((LVCombobox)cStockAttributesItem.ctrl).SelectedValue = RuntimeHelpers.GetObjectValue(objectValue);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private static void RefreshAttributesList(ILVisionForm frm, CStockAttributesItem item)
	{
		if (Operators.CompareString(item.Type, Constants.ATTR_LIST, TextCompare: false) != 0)
		{
			return;
		}
		WsAttributes wsAttributes = new WsAttributes();
		DataSet dataSet = (item.DatasetList = wsAttributes.OpenStockAttributeList(checked((int)item.ID), frm));
		List<AttributeList> list = new List<AttributeList>();
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			AttributeList item2 = default;
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sal_Code"])))
			{
				item2.Code = row["sal_Code"].ToString();
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sal_Value"])))
			{
				item2.Value = row["sal_Value"].ToString();
			}
			list.Add(item2);
		}
		item.List = list.ToArray();
	}

	public static void ClearChildControls(Control panel)
	{
		bool flag;
		Control control;
		do
		{
			flag = false;
			foreach (Control control2 in panel.Controls)
			{
				control = control2;
				if (control.Tag == null || !Operators.ConditionalCompareObjectEqual(control.Tag, "CUSTOM", TextCompare: false))
				{
					continue;
				}
				if (panel.InvokeRequired)
				{
					panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
					{
						panel.Controls.Remove(control);
					}));
				}
				else
				{
					panel.Controls.Remove(control);
				}
				flag = true;
				control.Dispose();
				control = null;
				break;
			}
		}
		while (flag);
	}

	public static void ResetChildControls(Control ctrlParent)
	{
		int try0001_dispatch = -1;
		int num3 = default;
		int num = default;
		int num2 = default;
		Control control = default;
		IEnumerator enumerator = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					goto IL_000b;
				case 452:
					{
						num = num2;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_000b;
						case 3:
							goto IL_002c;
						case 4:
							goto IL_003d;
						case 5:
							goto IL_0053;
						case 7:
							goto IL_0075;
						case 10:
							goto IL_008b;
						case 11:
							goto IL_009d;
						case 12:
							goto IL_00b6;
						case 14:
							goto IL_00c9;
						case 15:
							goto IL_00db;
						case 17:
							goto IL_00f2;
						case 18:
							goto IL_0104;
						case 20:
							goto IL_0118;
						case 6:
						case 8:
						case 9:
						case 13:
						case 16:
						case 19:
						case 21:
						case 22:
							goto IL_0123;
						case 23:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 24:
							goto end_IL_0001_3;
						}
						goto default;
					}
					IL_00f2:
					num2 = 17;
					if (control is LVCheckBox)
					{
						goto IL_0104;
					}
					goto IL_0118;
					IL_0104:
					num2 = 18;
					((LVCheckBox)control).CheckState = CheckState.Indeterminate;
					goto IL_0123;
					IL_00db:
					num2 = 15;
					((LVTextBox)control).Text = "";
					goto IL_0123;
					IL_0118:
					num2 = 20;
					ResetChildControls(control);
					goto IL_0123;
					IL_000b:
					num2 = 2;
					enumerator = ctrlParent.Controls.GetEnumerator();
					goto IL_0126;
					IL_0126:
					if (!enumerator.MoveNext())
					{
						break;
					}
					control = (Control)enumerator.Current;
					goto IL_002c;
					IL_0123:
					num2 = 22;
					goto IL_0126;
					IL_002c:
					num2 = 3;
					if (control is LVCombobox)
					{
						goto IL_003d;
					}
					goto IL_008b;
					IL_003d:
					num2 = 4;
					if (((LVCombobox)control).DefaultValue != null)
					{
						goto IL_0053;
					}
					goto IL_0075;
					IL_0053:
					num2 = 5;
					((LVCombobox)control).SelectedIndex = Conversions.ToInteger(((LVCombobox)control).DefaultValue);
					goto IL_0123;
					IL_0075:
					num2 = 7;
					((LVCombobox)control).SelectedIndex = -1;
					goto IL_0123;
					IL_008b:
					num2 = 10;
					if (control is LVDateTimePicker)
					{
						goto IL_009d;
					}
					goto IL_00c9;
					IL_009d:
					num2 = 11;
					((LVDateTimePicker)control).Text = Conversions.ToString(DateTime.Now);
					goto IL_00b6;
					IL_00b6:
					num2 = 12;
					((LVDateTimePicker)control).Checked = false;
					goto IL_0123;
					IL_00c9:
					num2 = 14;
					if (control is LVTextBox)
					{
						goto IL_00db;
					}
					goto IL_00f2;
					end_IL_0001_2:
					break;
				}
				num2 = 23;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				break;
				end_IL_0001:;
			}
			catch (Exception ex) when ((num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError(ex);
				try0001_dispatch = 452;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	public static void ResetStockAttributesControls(CStockAttributesItem[] arrStockAttr, Panel panel)
	{
		foreach (Control control in panel.Controls)
		{
			if (control.Tag == null || !Operators.ConditionalCompareObjectEqual(control.Tag, "CUSTOM", TextCompare: false))
			{
				continue;
			}
			if (control is LVCombobox)
			{
				if (((LVCombobox)control).DefaultValue != null)
				{
					((LVCombobox)control).SelectedIndex = Conversions.ToInteger(((LVCombobox)control).DefaultValue);
				}
				else
				{
					((LVCombobox)control).SelectedIndex = -1;
				}
			}
			else if (control is LVDateTimePicker)
			{
				((LVDateTimePicker)control).Text = Conversions.ToString(DateTime.Now);
				((LVDateTimePicker)control).Checked = false;
			}
			else if (control is LVTextBox)
			{
				((LVTextBox)control).Text = "";
			}
			else if (control is LVCheckBox)
			{
				((LVCheckBox)control).CheckState = CheckState.Indeterminate;
			}
		}
	}

	private static void ClearCustomControls(Control ctrlParent)
	{
		bool flag;
		do
		{
			flag = false;
			foreach (Control control in ctrlParent.Controls)
			{
				ClearCustomControls(control);
				if (control.Tag != null && Operators.ConditionalCompareObjectEqual(control.Tag, "CUSTOM", TextCompare: false))
				{
					ctrlParent.Controls.Remove(control);
					flag = true;
					break;
				}
			}
		}
		while (flag);
	}

	public static void CreateStockAttributesControls(LVBasicForm frm, CStockAttributesItem[] arrStockAttr, Panel panel, int stockID, CStockFieldNames Fields = null, CStockFieldNamesEx FieldsEx = null)
	{
		_CreateStockAttributesControls(frm, arrStockAttr, panel, null, null, null, null, null, stockID, bSearch: false, Fields, FieldsEx);
	}

	public static void CreateStockAttributesControls(LVBasicForm frm, CStockAttributesItem[] arrStockAttr, Panel panel, int stockID, CStockFieldNames Fields, CStockFieldNamesEx FieldsEx, EventHandler AttributesTextChanged)
	{
		_CreateStockAttributesControls(frm, arrStockAttr, panel, AttributesTextChanged, null, null, null, null, stockID, bSearch: false, Fields, FieldsEx);
	}

	public static void CreateStockAttributesControls(LVBasicForm frm, CStockAttributesItem[] arrStockAttr, Panel panel, EventHandler AttributesTextChanged, LVDataGrid.RowChangedEventHandler CustomAttributesGrid_RowChanged, LVDataGrid.CellChangedEventHandler CustomAttributesGrid_CellChanged, LVDataGrid.RowDeletedEventHandler CustomAttributesGrid_RowDeleted, LVCombobox.SelectedIndexChangedEventHandler SelectedIndexChanged, CStockFieldNames Fields = null, CStockFieldNamesEx FieldsEx = null, int ProductID = -1)
	{
		_CreateStockAttributesControls(frm, arrStockAttr, panel, AttributesTextChanged, CustomAttributesGrid_RowChanged, CustomAttributesGrid_CellChanged, CustomAttributesGrid_RowDeleted, SelectedIndexChanged, -1, bSearch: false, Fields, FieldsEx, ProductID);
	}

	public static void CreateStockAttributesControls(LVBasicForm frm, CStockAttributesItem[] arrStockAttr, Panel panel, EventHandler AttributesTextChanged, LVDataGrid.RowChangedEventHandler CustomAttributesGrid_RowChanged, LVDataGrid.CellChangedEventHandler CustomAttributesGrid_CellChanged, LVDataGrid.RowDeletedEventHandler CustomAttributesGrid_RowDeleted, LVCombobox.SelectedIndexChangedEventHandler SelectedIndexChanged, bool bSearch, CStockFieldNames Fields = null, CStockFieldNamesEx FieldsEx = null, int ProductID = -1)
	{
		_CreateStockAttributesControls(frm, arrStockAttr, panel, AttributesTextChanged, CustomAttributesGrid_RowChanged, CustomAttributesGrid_CellChanged, CustomAttributesGrid_RowDeleted, SelectedIndexChanged, -1, bSearch, Fields, FieldsEx, ProductID);
	}

	private static void _CreateStockAttributesControls(LVBasicForm frm, CStockAttributesItem[] arrStockAttr, Panel panel, EventHandler AttributesTextChanged, LVDataGrid.RowChangedEventHandler CustomAttributesGrid_RowChanged, LVDataGrid.CellChangedEventHandler CustomAttributesGrid_CellChanged, LVDataGrid.RowDeletedEventHandler CustomAttributesGrid_RowDeleted, LVCombobox.SelectedIndexChangedEventHandler SelectedIndexChanged, int stockID = -1, bool bSearch = false, CStockFieldNames pFields = null, CStockFieldNamesEx pFieldsEx = null, int ProductID = -1)
	{
		int num = 9000;
		bool flag = false;
		bool flag2 = false;
		if (panel.InvokeRequired)
		{
			panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
			{
				ClearCustomControls(panel);
			}));
		}
		else
		{
			ClearCustomControls(panel);
		}
		bool flag3;
		Control control;
		do
		{
			flag3 = false;
			foreach (Control control2 in panel.Controls)
			{
				control = control2;
				if (control.Tag == null || !Operators.ConditionalCompareObjectEqual(control.Tag, "CUSTOM", TextCompare: false))
				{
					continue;
				}
				if (panel.InvokeRequired)
				{
					panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
					{
						panel.Controls.Remove(control);
					}));
				}
				else
				{
					panel.Controls.Remove(control);
				}
				flag3 = true;
				break;
			}
		}
		while (flag3);
		int num2 = default;
		if (frm.Parameters["sys_VariantAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_VariantAttributeID"])))
		{
			num2 = Conversions.ToInteger(frm.Parameters["sys_VariantAttributeID"]);
		}
		int num3 = default;
		if (frm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_LotAttributeID"])))
		{
			num3 = Conversions.ToInteger(frm.Parameters["sys_LotAttributeID"]);
		}
		if (arrStockAttr == null)
		{
			return;
		}
		checked
		{
			int num4 = arrStockAttr.Length - 1;
			for (int num5 = 0; num5 <= num4; num5++)
			{
				if (arrStockAttr[num5].ID == num2)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				bool flag4 = false;
				int num6 = arrStockAttr.Length - 1;
				for (int num5 = 0; num5 <= num6; num5++)
				{
					if (arrStockAttr[num5].UseInVariantLED)
					{
						flag4 = true;
						break;
					}
				}
				if (!flag4)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				int num7 = arrStockAttr.Length - 1;
				for (int num5 = 0; num5 <= num7; num5++)
				{
					arrStockAttr[num5].UseInVariantLED = false;
				}
			}
			bool flag5 = false;
			int num8 = arrStockAttr.Length - 1;
			for (int num5 = 0; num5 <= num8; num5++)
			{
				if (arrStockAttr[num5].ID != num3)
				{
					continue;
				}
				if (bSearch && arrStockAttr[num5].ProductID <= 0)
				{
					arrStockAttr[num5].List = null;
					arrStockAttr[num5].Type = Constants.ATTR_TEXT;
					continue;
				}
				flag5 = true;
				arrStockAttr[num5].List = null;
				arrStockAttr[num5].Type = Constants.ATTR_LIST;
				if (flag)
				{
					continue;
				}
				WsVariantLot wsVariantLot = new WsVariantLot();
				DataSet dataSet = wsVariantLot.LotProductTable(arrStockAttr[num5].ProductID, frm);
				arrStockAttr[num5].DatasetList = dataSet;
				List<AttributeList> list = new List<AttributeList>();
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					AttributeList item = default;
					if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sal_Code"])))
					{
						item.Code = row["sal_Code"].ToString();
					}
					item.Value = row["lot_ID"].ToString();
					list.Add(item);
				}
				arrStockAttr[num5].List = list.ToArray();
				break;
			}
			if (!flag5)
			{
				int num9 = arrStockAttr.Length - 1;
				for (int num5 = 0; num5 <= num9; num5++)
				{
					arrStockAttr[num5].UseInLotLED = false;
				}
			}
			CStockFieldNames cStockFieldNames = ((pFields != null) ? pFields : new CStockFieldNames());
			CStockFieldNamesEx cStockFieldNamesEx = ((pFieldsEx != null) ? pFieldsEx : new CStockFieldNamesEx());
			if (arrStockAttr == null)
			{
				return;
			}
			int num10 = 8;
			int num11 = 8;
			int num12 = num10;
			int num13 = num11;
			int num14 = num13;
			int num15 = 330;
			int num16 = arrStockAttr.Length - 1;
			LVDataGrid lVDataGrid;
			LVLinklabel lVLinklabel = default;
			LVLabel lVLabel2;
			LVGroupBox lVGroupBox;
			LVTextBox lVTextBox;
			LVCheckBox lVCheckBox;
			LVCombobox lVCombobox;
			LVDateTimePicker lVDateTimePicker;
			CustomButton customButton;
			for (int num5 = 0; num5 <= num16; num5++)
			{
				control = null;
				if (num2 == arrStockAttr[num5].ID && !bSearch)
				{
					arrStockAttr[num5].Type = Constants.ATTR_LIST;
				}
				if (bSearch)
				{
					if (num5 != 0 && unchecked(checked(num5 + 1) % 2) == 0)
					{
						num12 = num15 + 10;
						int num17 = num13;
						num13 = num14;
						num14 = num17;
					}
					else
					{
						num12 = num10;
						int num17 = num13;
						num13 = num14;
						num14 = num17;
					}
				}
				if (!bSearch)
				{
					if (arrStockAttr[num5].ID == num2 && num5 != 0)
					{
						num13 += 16;
					}
					if (arrStockAttr[num5].ID == num3 && num5 != 0)
					{
						num13 += 16;
					}
					if (!flag2 && (flag5 || flag) && !arrStockAttr[num5].UseInVariantLED && arrStockAttr[num5].ID != num2 && !arrStockAttr[num5].UseInLotLED && arrStockAttr[num5].ID != num3)
					{
						flag2 = true;
						if (num5 != 0)
						{
							num13 += 16;
						}
					}
				}
				LVLabel lVLabel = null;
				if (!bSearch && ((arrStockAttr[num5].MultipleValues == 1) | (arrStockAttr[num5].StockMultipleValues == 1)))
				{
					if (arrStockAttr[num5].StockAttributeValuesEx == null)
					{
						arrStockAttr[num5].DatasetValues = new DataSet();
						arrStockAttr[num5].DatasetValues.Tables.Add(arrStockAttr[num5].Description);
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add(cStockFieldNamesEx.Value, typeof(string));
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add(cStockFieldNamesEx.RelationID, typeof(int));
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add(cStockFieldNamesEx.ID, typeof(int));
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add(cStockFieldNamesEx.AttributeID, typeof(int));
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add(cStockFieldNamesEx.DomainID, typeof(int));
						arrStockAttr[num5].DatasetValues.Tables[0].PrimaryKey = new DataColumn[1] { arrStockAttr[num5].DatasetValues.Tables[0].Columns[cStockFieldNamesEx.ID] };
					}
					else
					{
						arrStockAttr[num5].DatasetValues = arrStockAttr[num5].StockAttributeValuesEx.Clone();
						DataRow[] rows = arrStockAttr[num5].StockAttributeValuesEx.Tables[0].Select(cStockFieldNamesEx.AttributeID + " = " + Conversions.ToString(arrStockAttr[num5].ID));
						arrStockAttr[num5].DatasetValues.Merge(rows);
					}
					lVDataGrid = new LVDataGrid();
					lVDataGrid.MasterSeachFieldName = cStockFieldNamesEx.RelationID;
					LVDataGridColumnInfo lVDataGridColumnInfo = lVDataGrid.ColumnInfos.Add(cStockFieldNamesEx.ID);
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
					lVDataGridColumnInfo.Increment = -2;
					lVDataGridColumnInfo.IncrementStep = -1;
					lVDataGridColumnInfo.IncrementSeed = -2;
					lVDataGridColumnInfo.IsVisible = false;
					lVDataGridColumnInfo.Width = 0;
					lVDataGridColumnInfo = lVDataGrid.ColumnInfos.Add(cStockFieldNamesEx.DomainID);
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(frm.DomainID);
					lVDataGridColumnInfo.IsVisible = false;
					lVDataGridColumnInfo.Width = 0;
					lVDataGridColumnInfo = lVDataGrid.ColumnInfos.Add(cStockFieldNamesEx.RelationID);
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(stockID);
					lVDataGridColumnInfo.IsVisible = false;
					lVDataGridColumnInfo.Width = 0;
					lVDataGridColumnInfo = lVDataGrid.ColumnInfos.Add(cStockFieldNamesEx.AttributeID);
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(arrStockAttr[num5].ID);
					lVDataGridColumnInfo.IsVisible = false;
					lVDataGridColumnInfo.SearchField = true;
					lVDataGridColumnInfo.Width = 0;
					lVDataGrid.Tag = "CUSTOM";
					lVDataGrid.Location = new Point(num12, num13);
					lVDataGrid.Size = new Size(num15, 100);
					lVDataGrid.Visible = true;
					lVDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
					lVDataGrid.CaptionVisible = false;
					lVDataGrid.Text = Conversions.ToString(num5);
					num13 += 100;
					LVDataGridColumnInfo lVDataGridColumnInfo2 = lVDataGrid.ColumnInfos.Add(cStockFieldNamesEx.Value);
					lVDataGridColumnInfo2.Caption = arrStockAttr[num5].Description;
					lVDataGridColumnInfo2.IsVisible = true;
					lVDataGridColumnInfo2.Width = 200;
					lVDataGridColumnInfo.SearchField = true;
					if (!bSearch && cStockFieldNames != null && Operators.CompareString(cStockFieldNames.ID, "clv_ID", TextCompare: false) != 0)
					{
						if (arrStockAttr[num5].AutoValueOverrideCode == 2)
						{
							lVDataGridColumnInfo2.IsReadOnly = true;
						}
						else
						{
							lVDataGridColumnInfo2.IsReadOnly = false;
						}
					}
					string type = arrStockAttr[num5].Type;
					if (Operators.CompareString(type, Constants.ATTR_BOOLEAN, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
						lVDataGridColumnInfo2.DefaultValue = Conversions.ToString(0);
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_TEXT, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
						lVDataGridColumnInfo2.TextBoxStyle = TextBoxInputStyleEnum.Numeric;
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_DATE, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
						lVDataGridColumnInfo2.DateFormat = DateTimePickerFormat.Short;
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_DATETIME, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
						lVDataGridColumnInfo2.DateFormat = DateTimePickerFormat.Custom;
						lVDataGridColumnInfo2.CustomFormat = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_TIME, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
						lVDataGridColumnInfo2.DateFormat = DateTimePickerFormat.Custom;
						lVDataGridColumnInfo2.CustomFormat = LVDateTimePicker.DateTimeFormat.TIME_FORMAT;
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = cStockFieldNamesEx.Value;
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					else if (Operators.CompareString(type, Constants.ATTR_LIST, TextCompare: false) == 0)
					{
						arrStockAttr[num5].DatasetValues.Tables[0].Columns.Add("DisplayValue");
						lVDataGridColumnInfo2.IsVisible = false;
						lVDataGridColumnInfo2 = lVDataGrid.ColumnInfos.Add("DisplayValue");
						lVDataGridColumnInfo2.Caption = arrStockAttr[num5].Description;
						lVDataGridColumnInfo2.IsVisible = true;
						lVDataGridColumnInfo2.Width = 200;
						lVDataGridColumnInfo2.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxList;
						lVDataGridColumnInfo2.comboDataSource = arrStockAttr[num5].DatasetList;
						lVDataGridColumnInfo2.ValueMember = new object[1] { "sal_Code" };
						lVDataGridColumnInfo2.DisplayMember = "DisplayValue";
						lVDataGridColumnInfo2.ValueColumnName = new object[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueValues = new string[1] { cStockFieldNamesEx.Value };
						lVDataGrid.UniqueViolationField = "DisplayValue";
						lVDataGrid.UniqueViolationMessage = frm.GetFormMessage("ValueAlreadyExists");
					}
					lVDataGrid.InitializeGrid(frm, arrStockAttr[num5].DatasetValues);
					lVDataGrid.RowChanged += CustomAttributesGrid_RowChanged;
					lVDataGrid.CellChanged += CustomAttributesGrid_CellChanged;
					lVDataGrid.RowDeleted += CustomAttributesGrid_RowDeleted;
					if (panel.InvokeRequired)
					{
						panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
						{
							panel.Controls.Add(lVDataGrid);
						}));
					}
					else
					{
						panel.Controls.Add(lVDataGrid);
					}
					arrStockAttr[num5].ctrl = lVDataGrid;
					num13 += 10;
				}
				else
				{
					if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_BOOLEAN, TextCompare: false) != 0 && !bSearch)
					{
						if (num2 == arrStockAttr[num5].ID)
						{
							lVLinklabel = new LVLinklabel();
							lVLinklabel.Tag = "CUSTOM";
							lVLinklabel.Text = arrStockAttr[num5].Description;
							lVLinklabel.Location = new Point(num12, num13);
							lVLinklabel.Size = new Size(num15, 16);
							lVLinklabel.Visible = true;
							lVLinklabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVLinklabel.Info_AssemblyName = "Mantis.LVision.Product";
							lVLinklabel.Info_FormName = "frmVariant";
							lVLinklabel.Info_FormNameSearch = "frmVariant";
							lVLinklabel.Info_ConstructParam = Conversions.ToString(arrStockAttr[num5].ProductID);
							if (panel.GetContainerControl() is LVBasicForm)
							{
								lVLinklabel.Info_MainForm = (LVBasicForm)panel.GetContainerControl();
							}
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVLinklabel);
								}));
							}
							else
							{
								panel.Controls.Add(lVLinklabel);
							}
						}
						else if (num3 == arrStockAttr[num5].ID)
						{
							lVLinklabel = new LVLinklabel();
							lVLinklabel.Tag = "CUSTOM";
							lVLinklabel.Text = arrStockAttr[num5].Description;
							lVLinklabel.Location = new Point(num12, num13);
							lVLinklabel.Size = new Size(num15, 16);
							lVLinklabel.Visible = true;
							lVLinklabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							if (panel.GetContainerControl() is LVBasicForm)
							{
								lVLinklabel.Info_MainForm = (LVBasicForm)panel.GetContainerControl();
							}
							lVLinklabel.LinkClicked += arrStockAttr[num5].OnLotLinkClicked;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVLinklabel);
								}));
							}
							else
							{
								panel.Controls.Add(lVLinklabel);
							}
						}
						else
						{
							lVLabel2 = new LVLabel();
							lVLabel2.Tag = "CUSTOM";
							lVLabel2.Text = arrStockAttr[num5].Description;
							lVLabel2.Location = new Point(num12, num13);
							lVLabel2.Size = new Size(num15, 16);
							lVLabel2.Visible = true;
							lVLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVLabel2);
								}));
							}
							else
							{
								panel.Controls.Add(lVLabel2);
							}
							lVLinklabel = null;
							lVLabel = lVLabel2;
						}
						num13 += 16;
					}
					string relationID;
					string attributeID;
					string value;
					string table;
					if (arrStockAttr[num5].StockMultipleValues == 1)
					{
						relationID = cStockFieldNamesEx.RelationID;
						attributeID = cStockFieldNamesEx.AttributeID;
						value = cStockFieldNamesEx.Value;
						table = cStockFieldNamesEx.Table;
					}
					else
					{
						relationID = cStockFieldNames.RelationID;
						attributeID = cStockFieldNames.AttributeID;
						value = cStockFieldNames.Value;
						table = cStockFieldNames.Table;
					}
					string type2 = arrStockAttr[num5].Type;
					if (Operators.CompareString(type2, Constants.ATTR_BOOLEAN, TextCompare: false) == 0)
					{
						if (bSearch)
						{
							lVGroupBox = new LVGroupBox();
							lVGroupBox.DifferentSubSelect = true;
							lVGroupBox.Selectfield = relationID;
							lVGroupBox.TableName = table;
							lVGroupBox.FieldName = "";
							lVGroupBox.Condition = "BETWEEN";
							lVGroupBox.Operant = "AND";
							lVGroupBox.Tag = "CUSTOM";
							lVGroupBox.Text = arrStockAttr[num5].Description;
							lVGroupBox.Location = new Point(num12, num13);
							lVGroupBox.Size = new Size(num15, 40);
							lVGroupBox.Visible = true;
							lVGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVGroupBox.TabIndex = num;
							num++;
							lVTextBox = new LVTextBox();
							lVTextBox.Tag = "CUSTOM";
							lVTextBox.Text = Conversions.ToString(arrStockAttr[num5].ID);
							lVTextBox.DefaultText = arrStockAttr[num5].ID;
							lVTextBox.Condition = "=";
							lVTextBox.SelectField = relationID;
							lVTextBox.TableName = table;
							lVTextBox.FieldName = attributeID;
							lVTextBox.Location = new Point(1, 1);
							lVTextBox.Size = new Size(1, 1);
							lVTextBox.Visible = false;
							lVTextBox.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVTextBox);
							lVCheckBox = new LVCheckBox();
							lVCheckBox.Tag = "CUSTOM";
							lVCheckBox.Text = arrStockAttr[num5].Description;
							lVCheckBox.Location = new Point(7, 15);
							lVCheckBox.Condition = "=";
							lVCheckBox.Size = new Size(num15 - 14, 16);
							lVCheckBox.Visible = true;
							lVCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVCheckBox.ThreeState = true;
							lVCheckBox.SelectField = relationID;
							lVCheckBox.TableName = table;
							lVCheckBox.FieldName = value;
							lVCheckBox.CheckState = CheckState.Indeterminate;
							lVCheckBox.IdentifierName = "SA_" + Conversions.ToString(arrStockAttr[num5].ID);
							if (frm.ControlsArrayOther == null)
							{
								frm.ControlsArrayOther = new Control[1];
							}
							else
							{
								LVBasicForm lVBasicForm;
								(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
							}
							frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVCheckBox;
							lVCheckBox.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVCheckBox);
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVGroupBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVGroupBox);
							}
							num13 += 15;
						}
						else
						{
							lVCheckBox = new LVCheckBox();
							lVCheckBox.Tag = "CUSTOM";
							if (num2 == arrStockAttr[num5].ID)
							{
								lVCheckBox.Enabled = false;
							}
							else if (arrStockAttr[num5].UseInLotLED)
							{
								lVCheckBox.Enabled = false;
							}
							lVCheckBox.Text = arrStockAttr[num5].Description;
							lVCheckBox.Location = new Point(num12, num13);
							lVCheckBox.Size = new Size(num15, 16);
							lVCheckBox.Visible = true;
							lVCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVCheckBox.ThreeState = false;
							lVCheckBox.TableName = Conversions.ToString(num5);
							lVCheckBox.CheckState = CheckState.Unchecked;
							lVCheckBox.TabIndex = num;
							num++;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVCheckBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVCheckBox);
							}
						}
						control = lVCheckBox;
						lVCheckBox.CheckedChanged += AttributesTextChanged;
						if (!bSearch && arrStockAttr[num5].UseInVariantLED)
						{
							lVCheckBox.CheckedChanged += arrStockAttr[num5].OnVariantChanged;
							arrStockAttr[num5].Parent = arrStockAttr;
							arrStockAttr[num5].pFrm = frm;
						}
						if (!bSearch && arrStockAttr[num5].AutoValueOverrideCode == 2 && cStockFieldNames != null && Operators.CompareString(cStockFieldNames.ID, "clv_ID", TextCompare: false) != 0)
						{
							lVCheckBox.Enabled = false;
						}
					}
					else if (Operators.CompareString(type2, Constants.ATTR_TEXT, TextCompare: false) == 0 || Operators.CompareString(type2, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						lVTextBox = null;
						if (bSearch)
						{
							lVGroupBox = new LVGroupBox();
							lVGroupBox.DifferentSubSelect = true;
							lVGroupBox.Selectfield = relationID;
							lVGroupBox.TableName = table;
							lVGroupBox.FieldName = "";
							lVGroupBox.Condition = "=";
							lVGroupBox.Operant = "AND";
							lVGroupBox.Tag = "CUSTOM";
							lVGroupBox.Text = arrStockAttr[num5].Description;
							lVGroupBox.Location = new Point(num12, num13);
							lVGroupBox.Size = new Size(num15, 40);
							lVGroupBox.Visible = true;
							lVGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVGroupBox.TabIndex = num;
							num++;
							lVTextBox = new LVTextBox();
							lVTextBox.Tag = "CUSTOM";
							lVTextBox.Text = Conversions.ToString(arrStockAttr[num5].ID);
							lVTextBox.DefaultText = arrStockAttr[num5].ID;
							lVTextBox.Condition = "=";
							lVTextBox.SelectField = relationID;
							lVTextBox.TableName = table;
							lVTextBox.FieldName = attributeID;
							lVTextBox.Location = new Point(1, 1);
							lVTextBox.Size = new Size(1, 1);
							lVTextBox.Visible = false;
							lVTextBox.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVTextBox);
							if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_TEXT, TextCompare: false) == 0 && !arrStockAttr[num5].UseInLotLED && arrStockAttr[num5].CustomValues != null && !arrStockAttr[num5].UseInVariantLED && Operators.CompareString(arrStockAttr[num5].CustomValues, string.Empty, TextCompare: false) != 0)
							{
								lVCombobox = new LVCustomValuesComboBox();
								((LVCustomValuesComboBox)lVCombobox).AttributeIndex = num5;
								lVCombobox.SelectField = relationID;
								lVCombobox.TableName = table;
								lVCombobox.FieldName = value;
								lVCombobox.Condition = "=";
								lVCombobox.Tag = "CUSTOM";
								lVCombobox.DropDownStyle = ComboBoxStyle.DropDown;
								lVCombobox.Location = new Point(7, 15);
								lVCombobox.Size = new Size(num15 - 14, 16);
								lVCombobox.Visible = true;
								lVCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
								lVCombobox.IdentifierName = "SA_" + Conversions.ToString(arrStockAttr[num5].ID);
								lVCombobox.TabIndex = num;
								num++;
								ProcessVariant processVariant = new ProcessVariant(frm, ProductID, arrStockAttr, panel);
								lVCombobox.DropDown += processVariant.DisplayCustomValues;
								if (frm.ControlsArrayOther == null)
								{
									frm.ControlsArrayOther = new Control[1];
								}
								else
								{
									LVBasicForm lVBasicForm;
									(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
								}
								frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVCombobox;
								lVGroupBox.Controls.Add(lVCombobox);
								control = lVCombobox;
							}
							else
							{
								lVTextBox = new LVTextBox();
								lVTextBox.Tag = "CUSTOM";
								lVTextBox.Text = "";
								lVTextBox.Condition = "=";
								lVTextBox.SelectField = relationID;
								lVTextBox.TableName = table;
								lVTextBox.FieldName = value;
								lVTextBox.Location = new Point(7, 15);
								lVTextBox.Size = new Size(num15 - 14, 16);
								lVTextBox.Visible = true;
								lVTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
								lVTextBox.IdentifierName = "SA_" + Conversions.ToString(arrStockAttr[num5].ID);
								lVTextBox.TabIndex = num;
								num++;
								if (frm.ControlsArrayOther == null)
								{
									frm.ControlsArrayOther = new Control[1];
								}
								else
								{
									LVBasicForm lVBasicForm;
									(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
								}
								frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVTextBox;
								lVGroupBox.Controls.Add(lVTextBox);
								control = lVTextBox;
							}
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVGroupBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVGroupBox);
							}
							num13 += 15;
						}
						else if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_TEXT, TextCompare: false) == 0 && !arrStockAttr[num5].UseInLotLED && arrStockAttr[num5].CustomValues != null && !arrStockAttr[num5].UseInVariantLED && Operators.CompareString(arrStockAttr[num5].CustomValues, string.Empty, TextCompare: false) != 0)
						{
							lVCombobox = new LVCombobox();
							lVCombobox.TableName = Conversions.ToString(num5);
							lVCombobox.Tag = "CUSTOM";
							if (arrStockAttr[num5].UseInLotLED)
							{
								lVCombobox.Enabled = false;
							}
							if (lVLinklabel != null)
							{
								lVLinklabel.Info_DataCombo = lVCombobox;
							}
							lVCombobox.DropDownStyle = ComboBoxStyle.DropDown;
							lVCombobox.Location = new Point(num12, num13);
							lVCombobox.Size = new Size(num15, 16);
							lVCombobox.Visible = true;
							lVCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVCombobox.TabIndex = num;
							num++;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVCombobox);
								}));
							}
							else
							{
								panel.Controls.Add(lVCombobox);
							}
							LVMenuStripItem lVMenuStripItem = new LVMenuStripItem();
							lVMenuStripItem.Text = "Refresh";
							arrStockAttr[num5].pFrm = frm;
							lVMenuStripItem.Tag = arrStockAttr[num5];
							lVMenuStripItem.Click += MenuRefreshComboCustomValues;
							lVCombobox.ContextMenuStrip = new ContextMenuStrip();
							lVCombobox.ContextMenuStrip.Items.Add(lVMenuStripItem);
							lVTextBox = null;
							control = lVCombobox;
							lVCombobox.SelectedIndexChanged += SelectedIndexChanged;
							lVCombobox.TextChanged += AttributesTextChanged;
							ProcessVariant processVariant2 = new ProcessVariant(frm, ProductID, arrStockAttr, panel);
							lVCombobox.DropDown += processVariant2.DisplayCustomValues;
						}
						else
						{
							lVTextBox = new LVTextBox();
							if (num2 == arrStockAttr[num5].ID)
							{
								lVTextBox.Enabled = false;
							}
							else if (arrStockAttr[num5].UseInLotLED)
							{
								lVTextBox.Enabled = false;
							}
							lVTextBox.Tag = "CUSTOM";
							lVTextBox.Text = "";
							lVTextBox.TableName = Conversions.ToString(num5);
							lVTextBox.Location = new Point(num12, num13);
							lVTextBox.Size = new Size(num15, 16);
							lVTextBox.Visible = true;
							lVTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVTextBox.TabIndex = num;
							num++;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVTextBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVTextBox);
							}
							control = lVTextBox;
						}
						if (lVTextBox != null)
						{
							lVTextBox.TextChanged += AttributesTextChanged;
							if (!bSearch && arrStockAttr[num5].UseInVariantLED)
							{
								lVTextBox.TextChanged += arrStockAttr[num5].OnVariantChanged;
								arrStockAttr[num5].Parent = arrStockAttr;
								arrStockAttr[num5].pFrm = frm;
							}
							if (!bSearch && arrStockAttr[num5].AutoValueOverrideCode == 2 && cStockFieldNames != null && Operators.CompareString(cStockFieldNames.ID, "clv_ID", TextCompare: false) != 0)
							{
								lVTextBox.ReadOnly = true;
							}
						}
					}
					else if (Operators.CompareString(type2, Constants.ATTR_DATE, TextCompare: false) == 0 || Operators.CompareString(type2, Constants.ATTR_DATETIME, TextCompare: false) == 0 || Operators.CompareString(type2, Constants.ATTR_TIME, TextCompare: false) == 0)
					{
						if (bSearch)
						{
							lVGroupBox = new LVGroupBox();
							lVGroupBox.DifferentSubSelect = true;
							lVGroupBox.Selectfield = relationID;
							lVGroupBox.TableName = table;
							lVGroupBox.FieldName = "";
							lVGroupBox.Condition = "BETWEEN";
							lVGroupBox.Operant = "AND";
							lVGroupBox.Tag = "CUSTOM";
							lVGroupBox.Text = arrStockAttr[num5].Description;
							lVGroupBox.Location = new Point(num12, num13);
							lVGroupBox.Size = new Size(num15, 56);
							lVGroupBox.Visible = true;
							lVGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVGroupBox.TabIndex = num;
							num++;
							num13 += 16;
							lVLabel2 = new LVLabel();
							lVLabel2.Tag = "CUSTOM";
							lVLabel2.Text = frm.GetFormMessage("from");
							lVLabel2.Location = new Point(7, 15);
							lVLabel2.Size = new Size(150, 16);
							lVLabel2.Visible = true;
							lVLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVLabel2.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVLabel2);
							lVLabel2 = new LVLabel();
							lVLabel2.Tag = "CUSTOM";
							lVLabel2.Text = frm.GetFormMessage("to");
							lVLabel2.Location = new Point(167, 15);
							lVLabel2.Size = new Size(150, 16);
							lVLabel2.Visible = true;
							lVLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVLabel2.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVLabel2);
							lVTextBox = new LVTextBox();
							lVTextBox.Tag = "CUSTOM";
							lVTextBox.Text = Conversions.ToString(arrStockAttr[num5].ID);
							lVTextBox.DefaultText = arrStockAttr[num5].ID;
							lVTextBox.Condition = "=";
							lVTextBox.SelectField = relationID;
							lVTextBox.TableName = table;
							lVTextBox.FieldName = attributeID;
							lVTextBox.Location = new Point(1, 1);
							lVTextBox.Size = new Size(1, 1);
							lVTextBox.Visible = false;
							lVTextBox.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVTextBox);
							lVDateTimePicker = new LVDateTimePicker();
							lVDateTimePicker.SelectField = relationID;
							lVDateTimePicker.TableName = table;
							lVDateTimePicker.FieldName = value;
							lVDateTimePicker.Tag = "CUSTOM";
							lVDateTimePicker.Condition = ">=";
							if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_DATETIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
							}
							else if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_TIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.TIME_FORMAT;
							}
							else
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Short;
							}
							lVDateTimePicker.Value = DateTime.Now;
							lVDateTimePicker.ShowCheckBox = true;
							lVDateTimePicker.Checked = false;
							lVDateTimePicker.Location = new Point(7, 31);
							lVDateTimePicker.Size = new Size(150, 16);
							lVDateTimePicker.Visible = true;
							lVDateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVDateTimePicker.IdentifierName = "SA_FROM_" + Conversions.ToString(arrStockAttr[num5].ID);
							lVDateTimePicker.TabIndex = num;
							num++;
							if (frm.ControlsArrayOther == null)
							{
								frm.ControlsArrayOther = new Control[1];
							}
							else
							{
								LVBasicForm lVBasicForm;
								(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
							}
							frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVDateTimePicker;
							lVGroupBox.Controls.Add(lVDateTimePicker);
							lVDateTimePicker = new LVDateTimePicker();
							lVDateTimePicker.SelectField = relationID;
							lVDateTimePicker.TableName = table;
							lVDateTimePicker.FieldName = value;
							lVDateTimePicker.Tag = "CUSTOM";
							lVDateTimePicker.Condition = "<=";
							if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_DATETIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
							}
							else if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_TIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.TIME_FORMAT;
							}
							else
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Short;
							}
							lVDateTimePicker.Value = DateTime.Now;
							lVDateTimePicker.ShowCheckBox = true;
							lVDateTimePicker.Checked = false;
							lVDateTimePicker.Location = new Point(167, 31);
							lVDateTimePicker.Size = new Size(150, 16);
							lVDateTimePicker.Visible = true;
							lVDateTimePicker.IdentifierName = "SA_TO_" + Conversions.ToString(arrStockAttr[num5].ID);
							lVDateTimePicker.TabIndex = num;
							num++;
							lVDateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							if (frm.ControlsArrayOther == null)
							{
								frm.ControlsArrayOther = new Control[1];
							}
							else
							{
								LVBasicForm lVBasicForm;
								(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
							}
							frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVDateTimePicker;
							lVGroupBox.Controls.Add(lVDateTimePicker);
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVGroupBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVGroupBox);
							}
							num13 += 15;
						}
						else
						{
							lVDateTimePicker = new LVDateTimePicker();
							lVDateTimePicker.TableName = Conversions.ToString(num5);
							lVDateTimePicker.Tag = "CUSTOM";
							if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_DATETIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
							}
							else if (Operators.CompareString(arrStockAttr[num5].Type, Constants.ATTR_TIME, TextCompare: false) == 0)
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Custom;
								lVDateTimePicker.CustomFormatEx = LVDateTimePicker.DateTimeFormat.TIME_FORMAT;
							}
							else
							{
								lVDateTimePicker.Format = DateTimePickerFormat.Short;
							}
							lVDateTimePicker.Value = DateTime.Now;
							if (num2 == arrStockAttr[num5].ID)
							{
								lVDateTimePicker.Enabled = false;
							}
							else if (arrStockAttr[num5].UseInLotLED)
							{
								lVDateTimePicker.Enabled = false;
							}
							lVDateTimePicker.ShowCheckBox = true;
							lVDateTimePicker.Checked = false;
							lVDateTimePicker.Location = new Point(num12, num13);
							lVDateTimePicker.Size = new Size(num15, 16);
							lVDateTimePicker.Visible = true;
							lVDateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVDateTimePicker.TabIndex = num;
							num++;
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVDateTimePicker);
								}));
							}
							else
							{
								panel.Controls.Add(lVDateTimePicker);
							}
							if (Operators.CompareString(arrStockAttr[num5].CustomContent, string.Empty, TextCompare: false) != 0)
							{
								lVDateTimePicker.Size = new Size((int)Math.Round((double)num15 / 2.0), 16);
								if (lVLabel != null)
								{
									lVLabel.Size = new Size((int)Math.Round((double)num15 / 2.0), 16);
								}
								lVLabel2 = new LVLabel();
								lVLabel2.Tag = "CUSTOM";
								lVLabel2.Text = frm.GetFormMessage("Transform");
								lVLabel2.Location = new Point((int)Math.Round((double)num12 + (double)num15 / 2.0 + 5.0), num13 - 16);
								lVLabel2.Size = new Size((int)Math.Round((double)num15 / 2.0), 16);
								lVLabel2.Visible = true;
								lVLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
								if (panel.InvokeRequired)
								{
									panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
									{
										panel.Controls.Add(lVLabel2);
									}));
								}
								else
								{
									panel.Controls.Add(lVLabel2);
								}
								lVTextBox = new LVTextBox();
								lVTextBox.Tag = "CUSTOM";
								lVTextBox.Text = "";
								lVTextBox.TableName = Conversions.ToString(num5);
								lVTextBox.Location = new Point((int)Math.Round((double)num12 + (double)num15 / 2.0 + 5.0), num13);
								lVTextBox.Size = new Size((int)Math.Round((double)num15 / 2.0 - 40.0), 16);
								lVTextBox.Visible = true;
								lVTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
								lVTextBox.TabIndex = num;
								num++;
								if (frm.ControlsArrayOther == null)
								{
									frm.ControlsArrayOther = new Control[1];
								}
								else
								{
									LVBasicForm lVBasicForm;
									(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
								}
								frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVTextBox;
								if (panel.InvokeRequired)
								{
									panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
									{
										panel.Controls.Add(lVTextBox);
									}));
								}
								else
								{
									panel.Controls.Add(lVTextBox);
								}
								customButton = new CustomButton();
								customButton.Datepicker = lVDateTimePicker;
								customButton.TextBox = lVTextBox;
								customButton.Content = arrStockAttr[num5].CustomContent;
								customButton.ProductID = arrStockAttr[num5].ProductID;
								customButton.frm = frm;
								customButton.arrStockAttr = arrStockAttr;
								customButton.Tag = "CUSTOM";
								customButton.Text = "...";
								customButton.Location = new Point((int)Math.Round((double)num12 + 2.0 * ((double)num15 / 2.0) + 5.0 - 40.0), num13);
								customButton.Size = new Size(34, 20);
								customButton.Visible = true;
								customButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
								customButton.TabIndex = num;
								num++;
								if (frm.ControlsArrayOther == null)
								{
									frm.ControlsArrayOther = new Control[1];
								}
								else
								{
									LVBasicForm lVBasicForm;
									(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
								}
								frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = customButton;
								if (panel.InvokeRequired)
								{
									panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
									{
										panel.Controls.Add(customButton);
									}));
								}
								else
								{
									panel.Controls.Add(customButton);
								}
								lVDateTimePicker.ValueChanged += AttributesTextChanged;
							}
						}
						control = lVDateTimePicker;
						lVDateTimePicker.TextChanged += AttributesTextChanged;
						if (!bSearch && arrStockAttr[num5].UseInVariantLED)
						{
							lVDateTimePicker.TextChanged += arrStockAttr[num5].OnVariantChanged;
							arrStockAttr[num5].Parent = arrStockAttr;
							arrStockAttr[num5].pFrm = frm;
						}
						if (!bSearch && arrStockAttr[num5].AutoValueOverrideCode == 2 && cStockFieldNames != null && Operators.CompareString(cStockFieldNames.ID, "clv_ID", TextCompare: false) != 0)
						{
							lVDateTimePicker.Enabled = false;
						}
					}
					else if (Operators.CompareString(type2, Constants.ATTR_LIST, TextCompare: false) == 0)
					{
						if (bSearch)
						{
							lVGroupBox = new LVGroupBox();
							lVGroupBox.DifferentSubSelect = true;
							lVGroupBox.Selectfield = relationID;
							lVGroupBox.TableName = table;
							lVGroupBox.FieldName = "";
							lVGroupBox.Condition = "BETWEEN";
							lVGroupBox.Operant = "AND";
							lVGroupBox.Tag = "CUSTOM";
							lVGroupBox.Text = arrStockAttr[num5].Description;
							lVGroupBox.Location = new Point(num12, num13);
							lVGroupBox.Size = new Size(num15, 40);
							lVGroupBox.Visible = true;
							lVGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVGroupBox.TabIndex = num;
							num++;
							lVTextBox = new LVTextBox();
							lVTextBox.Tag = "CUSTOM";
							lVTextBox.Text = Conversions.ToString(arrStockAttr[num5].ID);
							lVTextBox.DefaultText = arrStockAttr[num5].ID;
							lVTextBox.Condition = "=";
							lVTextBox.SelectField = relationID;
							lVTextBox.TableName = table;
							lVTextBox.FieldName = attributeID;
							lVTextBox.Location = new Point(1, 1);
							lVTextBox.Size = new Size(1, 1);
							lVTextBox.Visible = false;
							lVTextBox.TabIndex = num;
							num++;
							lVGroupBox.Controls.Add(lVTextBox);
							if (!string.IsNullOrEmpty(arrStockAttr[num5].CustomValues))
							{
								lVCombobox = new LVCustomValuesComboBox();
								((LVCustomValuesComboBox)lVCombobox).AttributeIndex = num5;
							}
							else
							{
								lVCombobox = new LVCombobox();
							}
							lVCombobox.SelectField = relationID;
							lVCombobox.TableName = table;
							lVCombobox.FieldName = value;
							lVCombobox.Condition = "=";
							lVCombobox.Tag = "CUSTOM";
							lVCombobox.DropDownStyle = ComboBoxStyle.DropDown;
							lVCombobox.Location = new Point(7, 15);
							lVCombobox.Size = new Size(num15 - 14, 16);
							lVCombobox.Visible = true;
							lVCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVCombobox.IdentifierName = "SA_" + Conversions.ToString(arrStockAttr[num5].ID);
							lVCombobox.TabIndex = num;
							num++;
							if (!string.IsNullOrEmpty(arrStockAttr[num5].CustomValues))
							{
								ProcessVariant processVariant3 = new ProcessVariant(frm, ProductID, arrStockAttr, panel);
								processVariant3.DisplayCustomValues(lVCombobox, EventArgs.Empty);
							}
							else if (arrStockAttr[num5].List != null)
							{
								ControlRoutines controlRoutines = new ControlRoutines();
								int num18 = arrStockAttr[num5].List.Length - 1;
								for (int num19 = 0; num19 <= num18; num19++)
								{
									controlRoutines.AppendToCombo(lVCombobox, arrStockAttr[num5].List[num19].Code + " - " + arrStockAttr[num5].List[num19].Value, arrStockAttr[num5].List[num19].Code);
								}
							}
							if (frm.ControlsArrayOther == null)
							{
								frm.ControlsArrayOther = new Control[1];
							}
							else
							{
								LVBasicForm lVBasicForm;
								(lVBasicForm = frm).ControlsArrayOther = (Control[])Utils.CopyArray(lVBasicForm.ControlsArrayOther, new Control[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther) + 1 + 1]);
							}
							frm.ControlsArrayOther[Microsoft.VisualBasic.Information.UBound(frm.ControlsArrayOther)] = lVCombobox;
							lVGroupBox.Controls.Add(lVCombobox);
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVGroupBox);
								}));
							}
							else
							{
								panel.Controls.Add(lVGroupBox);
							}
							num13 += 15;
						}
						else
						{
							if (arrStockAttr[num5].ID == num3)
							{
								lVCombobox = new LotAttributeCombo();
							}
							else
							{
								lVCombobox = new LVCombobox();
							}
							lVCombobox.TableName = Conversions.ToString(num5);
							lVCombobox.Tag = "CUSTOM";
							if (arrStockAttr[num5].UseInLotLED)
							{
								lVCombobox.Enabled = false;
							}
							if (lVLinklabel != null)
							{
								lVLinklabel.Info_DataCombo = lVCombobox;
							}
							lVCombobox.DropDownStyle = ComboBoxStyle.DropDown;
							lVCombobox.Location = new Point(num12, num13);
							lVCombobox.Size = new Size(num15, 16);
							lVCombobox.Visible = true;
							lVCombobox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
							lVCombobox.TabIndex = num;
							num++;
							if (!string.IsNullOrEmpty(arrStockAttr[num5].CustomValues))
							{
								ProcessVariant processVariant4 = new ProcessVariant(frm, ProductID, arrStockAttr, panel);
								processVariant4.DisplayCustomValues(lVCombobox, EventArgs.Empty);
							}
							else if (arrStockAttr[num5].List != null)
							{
								ControlRoutines controlRoutines = new ControlRoutines();
								int num20 = arrStockAttr[num5].List.Length - 1;
								for (int num19 = 0; num19 <= num20; num19++)
								{
									if (arrStockAttr[num5].ID == num3 || arrStockAttr[num5].ID == num2)
									{
										controlRoutines.AppendToCombo(lVCombobox, arrStockAttr[num5].List[num19].Code, arrStockAttr[num5].List[num19].Value);
									}
									else
									{
										controlRoutines.AppendToCombo(lVCombobox, arrStockAttr[num5].List[num19].Code + " - " + arrStockAttr[num5].List[num19].Value, arrStockAttr[num5].List[num19].Value);
									}
								}
							}
							if (panel.InvokeRequired)
							{
								panel.Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
								{
									panel.Controls.Add(lVCombobox);
								}));
							}
							else
							{
								panel.Controls.Add(lVCombobox);
							}
							LVMenuStripItem lVMenuStripItem2 = new LVMenuStripItem();
							lVMenuStripItem2.Text = "Refresh";
							arrStockAttr[num5].pFrm = frm;
							lVMenuStripItem2.Tag = arrStockAttr[num5];
							lVMenuStripItem2.Click += MenuRefreshCombo;
							lVCombobox.ContextMenuStrip = new ContextMenuStrip();
							lVCombobox.ContextMenuStrip.Items.Add(lVMenuStripItem2);
							lVCombobox.Validating += [SpecialName] (object ss, CancelEventArgs ee) =>
							{
								try
								{
									if (lVCombobox.SelectedIndex == -1 && Operators.CompareString(lVCombobox.Text, string.Empty, TextCompare: false) != 0)
									{
										lVCombobox.Text = string.Empty;
										SelectedIndexChanged(lVCombobox, EventArgs.Empty);
									}
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ProjectData.ClearProjectError();
								}
							};
						}
						lVCombobox.SelectedIndexChanged += SelectedIndexChanged;
						lVCombobox.KeyPress += arrStockAttr[num5].OnComboKeyPress;
						if (!bSearch && arrStockAttr[num5].ID == num2)
						{
							ProcessVariant processVariant5 = new ProcessVariant(frm, ProductID, arrStockAttr, panel);
							lVCombobox.SelectedIndexChanged += processVariant5.CheckValuesFromVariant;
							lVCombobox.Leave += processVariant5.ValidateVariantText;
							lVCombobox.DropDownStyle = ComboBoxStyle.DropDown;
						}
						if (!bSearch)
						{
							if (arrStockAttr[num5].UseInVariantLED)
							{
								lVCombobox.SelectedIndexChanged += arrStockAttr[num5].OnVariantChanged;
								arrStockAttr[num5].Parent = arrStockAttr;
								arrStockAttr[num5].pFrm = frm;
							}
							else if (num3 == arrStockAttr[num5].ID)
							{
								lVCombobox.SelectedIndexChanged += arrStockAttr[num5].OnLotChanged;
								arrStockAttr[num5].Parent = arrStockAttr;
								arrStockAttr[num5].pFrm = frm;
							}
						}
						if (!bSearch && arrStockAttr[num5].AutoValueOverrideCode == 2 && cStockFieldNames != null && Operators.CompareString(cStockFieldNames.ID, "clv_ID", TextCompare: false) != 0)
						{
							lVCombobox.Enabled = false;
						}
						control = lVCombobox;
					}
					if (control != null)
					{
						num13 += 26;
					}
				}
				if (control != null)
				{
					arrStockAttr[num5].ctrl = control;
				}
			}
		}
	}

	public static bool SetExpAttributesToDataset(ILVisionForm frm, int stockID, CStockAttributesItem[] arrStockAttr, DataSet dsValues, DataSet dsValuesEx, CStockFieldNames pFields = null, CStockFieldNamesEx pFieldsEx = null)
	{
		if (pFields == null)
		{
			pFields = new CStockFieldNames();
			pFields.AttributeID = "Eav_AttributeID";
			pFields.DomainID = "Eav_DomainID";
			pFields.ID = "Eav_ID";
			pFields.RelationID = "Eav_StockID";
			pFields.Table = "LV_ExpStockAttrValue";
			pFields.Value = "Eav_Value";
		}
		if (pFieldsEx == null)
		{
			pFieldsEx = new CStockFieldNamesEx();
			pFieldsEx.AttributeID = "Eax_AttributeID";
			pFieldsEx.DomainID = "Eax_DomainID";
			pFieldsEx.ID = "Eax_ID";
			pFieldsEx.RelationID = "Eax_StockID";
			pFieldsEx.Table = "LV_ExpStockAttrValueEx";
			pFieldsEx.Value = "Eax_Value";
		}
		return SetAttributesToDataset(frm, stockID, arrStockAttr, dsValues, dsValuesEx, pFields, pFieldsEx);
	}

	public static bool SetAttributesToDataset(ILVisionForm frm, int stockID, CStockAttributesItem[] arrStockAttr, DataSet dsValues, DataSet dsValuesEx, CStockFieldNames pFields = null, CStockFieldNamesEx pFieldsEx = null, bool Required = true)
	{
		SetAttributesToDatasetEx(frm, stockID, arrStockAttr, dsValues, dsValuesEx, pFields, pFieldsEx, Required, -1, checkUnique: false);
		bool result = default;
		return result;
	}

	public static bool SetAttributesToDatasetEx(ILVisionForm frm, int stockID, CStockAttributesItem[] arrStockAttr, DataSet dsValues, DataSet dsValuesEx, CStockFieldNames pFields, CStockFieldNamesEx pFieldsEx, bool Required, int ProductID, bool checkUnique)
	{
		_Closure_0024__31_002D1 obj = new _Closure_0024__31_002D1(obj);
		string text = "<#$%^&*>";
		CStockFieldNames cStockFieldNames = ((pFields != null) ? pFields : new CStockFieldNames());
		if (pFieldsEx == null)
		{
			obj._0024VB_0024Local_FieldsEx = new CStockFieldNamesEx();
		}
		else
		{
			obj._0024VB_0024Local_FieldsEx = pFieldsEx;
		}
		if (frm.Parameters["sys_VariantAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_VariantAttributeID"])))
		{
			int num = Conversions.ToInteger(frm.Parameters["sys_VariantAttributeID"]);
		}
		int num2 = default;
		if (frm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_LotAttributeID"])))
		{
			num2 = Conversions.ToInteger(frm.Parameters["sys_LotAttributeID"]);
		}
		checked
		{
			int num3 = arrStockAttr.Length - 1;
			_Closure_0024__31_002D0 obj2 = default;
			decimal value = default;
			for (int i = 0; i <= num3; i++)
			{
				Control ctrl = arrStockAttr[i].ctrl;
				if (!(ctrl is LVDataGrid))
				{
					continue;
				}
				DataSet dataSet = (DataSet)((LVDataGrid)ctrl).DataSource;
				DataRow[] array = dataSet.Tables[0].Select();
				for (int j = 0; j < array.Length; j++)
				{
					obj2 = new _Closure_0024__31_002D0(obj2);
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2 = obj;
					obj2._0024VB_0024Local_rfix = array[j];
					if (obj2._0024VB_0024Local_rfix.RowState != DataRowState.Modified && 1 == 0)
					{
						continue;
					}
					if (obj2._0024VB_0024Local_rfix.Table.Columns.Contains("att_Code") && !obj2._0024VB_0024Local_rfix.IsNull("att_Code") && Operators.CompareString(obj2._0024VB_0024Local_rfix["att_Code"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						string text2 = obj2._0024VB_0024Local_rfix["att_Code"].ToString();
					}
					else
					{
						string text2 = (from x in arrStockAttr.Where(obj2._Lambda_0024__0)
							select x.Type).FirstOrDefault();
					}
					string text3 = (obj2._0024VB_0024Local_rfix.IsNull(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value) ? null : obj2._0024VB_0024Local_rfix[obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value].ToString());
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
					{
						continue;
					}
					if (Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						if (!SharedTools.GetNumeric(text3, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value))
						{
							ctrl.Focus();
							throw new ArgumentOutOfRangeException(arrStockAttr[i].Description);
						}
						text3 = value.ToString().Replace(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".");
						text3 = value.ToString().Replace(",", ".");
						obj2._0024VB_0024Local_rfix[obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value] = text3;
					}
					else if (Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_DATE, TextCompare: false) == 0)
					{
						obj2._0024VB_0024Local_rfix[obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value] = Conversions.ToDate(text3).ToString("yyyy-MM-dd");
					}
					else if (Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_DATETIME, TextCompare: false) == 0)
					{
						obj2._0024VB_0024Local_rfix[obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value] = Conversions.ToDate(text3).ToString("yyyy-MM-dd HH:mm:ss");
					}
					else if (Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_TIME, TextCompare: false) == 0)
					{
						obj2._0024VB_0024Local_rfix[obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_FieldsEx.Value] = Conversions.ToDate(text3).ToString("HH:mm:ss");
					}
				}
			}
			int num4 = arrStockAttr.Length - 1;
			decimal value2 = default;
			int num7 = default;
			for (int i = 0; i <= num4; i++)
			{
				string text4 = null;
				string text3 = null;
				int num5 = -1;
				Control ctrl = arrStockAttr[i].ctrl;
				if (ctrl is LVCombobox)
				{
					string text5 = ((LVCombobox)ctrl).Text;
					if ((Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_LIST, TextCompare: false) == 0 || Operators.CompareString(arrStockAttr[i].CustomValues, string.Empty, TextCompare: false) == 0) && Strings.InStr(text5, " - ") != 0)
					{
						text4 = Strings.Mid(text5, 1, Strings.InStr(text5, " - ") - 1);
						text3 = text4;
					}
					else
					{
						text3 = text5;
					}
					if (arrStockAttr[i].ID == num2 && Operators.CompareString(text3, string.Empty, TextCompare: false) != 0 && ((LVCombobox)ctrl).SelectedValue == null)
					{
						((LVCombobox)ctrl).Text = string.Empty;
						text3 = null;
						text4 = null;
					}
					num5 = i;
				}
				else if (ctrl is LVDateTimePicker)
				{
					if (((LVDateTimePicker)ctrl).Checked)
					{
						text3 = ((LVDateTimePicker)ctrl).Text;
					}
					num5 = i;
				}
				else if (ctrl is LVTextBox)
				{
					if (Strings.Len(((LVTextBox)ctrl).Text) != 0)
					{
						text3 = ((LVTextBox)ctrl).Text;
					}
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0 && Operators.CompareString(arrStockAttr[i].Type, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						if (!SharedTools.GetNumeric(text3, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value2))
						{
							ctrl.Focus();
							throw new ArgumentOutOfRangeException(arrStockAttr[i].Description);
						}
						text3 = value2.ToString().Replace(",", ".");
					}
					num5 = i;
				}
				else if (ctrl is LVCheckBox)
				{
					if (((LVCheckBox)ctrl).CheckState == CheckState.Checked)
					{
						text3 = Conversions.ToString(1);
					}
					else if (((LVCheckBox)ctrl).CheckState == CheckState.Unchecked)
					{
						text3 = Conversions.ToString(0);
					}
					num5 = i;
				}
				else if (ctrl is LVDataGrid)
				{
					if (dsValuesEx != null)
					{
						DataSet dataSet = (DataSet)((LVDataGrid)ctrl).DataSource;
						dataSet.Tables[0].TableName = dsValuesEx.Tables[0].TableName;
						foreach (DataRow row in dataSet.Tables[0].Rows)
						{
							if (row.RowState == DataRowState.Added)
							{
								DataRow dataRow2 = dsValuesEx.Tables[0].NewRow();
								foreach (DataColumn column in dsValuesEx.Tables[0].Columns)
								{
									if (!column.ColumnName.Equals(obj._0024VB_0024Local_FieldsEx.ID))
									{
										if (row.Table.Columns.Contains(column.ColumnName))
										{
											dataRow2[column.ColumnName] = RuntimeHelpers.GetObjectValue(row[column.ColumnName]);
										}
									}
									else
									{
										dataRow2[obj._0024VB_0024Local_FieldsEx.ID] = DatasetTools.GetNextID(dsValuesEx, obj._0024VB_0024Local_FieldsEx.ID);
									}
								}
								dsValuesEx.Tables[0].Rows.Add(dataRow2);
							}
							else
							{
								dsValuesEx.Merge(new DataRow[1] { row });
							}
						}
					}
					num5 = -1;
				}
				if (num5 != i || dsValues == null)
				{
					continue;
				}
				if (arrStockAttr[i].MultipleValues == 0)
				{
					if (text3 == null)
					{
						if (Operators.ConditionalCompareObjectNotEqual(arrStockAttr[i].ID, frm.Parameters["sys_VariantAttributeID"], TextCompare: false))
						{
							if (Required)
							{
								throw new ArgumentOutOfRangeException(arrStockAttr[i].Description);
							}
						}
						else
						{
							text3 = " ";
						}
					}
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
					{
						if (Operators.ConditionalCompareObjectNotEqual(arrStockAttr[i].ID, frm.Parameters["sys_VariantAttributeID"], TextCompare: false))
						{
							if (Required)
							{
								throw new ArgumentOutOfRangeException(arrStockAttr[i].Description);
							}
						}
						else
						{
							text3 = " ";
						}
					}
				}
				DataRow[] array2 = dsValues.Tables[0].Select(cStockFieldNames.AttributeID + " = " + Conversions.ToString(arrStockAttr[i].ID));
				if (checkUnique && ProductID > 0 && arrStockAttr[i].UniquePerCULED)
				{
					WsAttributes wsAttributes = new WsAttributes();
					if (dsValues.Tables[0].Columns.Contains("sav_StockID") && wsAttributes.IsStockAttributeValueUsed(frm, stockID, (int)arrStockAttr[i].ID, text3, ProductID))
					{
						throw new ArgumentOutOfRangeException(arrStockAttr[i].Description);
					}
				}
				DataRow dataRow3;
				if (array2.Length == 1)
				{
					dataRow3 = dsValues.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array2[0][cStockFieldNames.ID]));
					if (dataRow3 == null)
					{
						continue;
					}
					if (text3 == null)
					{
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[cStockFieldNames.Value])))
						{
							dataRow3[cStockFieldNames.Value] = DBNull.Value;
						}
					}
					else if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[cStockFieldNames.Value])))
					{
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0 && !Required)
						{
							dataRow3[cStockFieldNames.Value] = DBNull.Value;
						}
						else
						{
							dataRow3[cStockFieldNames.Value] = text3;
						}
					}
					else if (Operators.ConditionalCompareObjectNotEqual(dataRow3[cStockFieldNames.Value], text3, TextCompare: false))
					{
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0 && !Required)
						{
							dataRow3[cStockFieldNames.Value] = DBNull.Value;
						}
						else
						{
							dataRow3[cStockFieldNames.Value] = text3;
						}
					}
					continue;
				}
				int num6 = -1;
				foreach (DataRow row2 in dsValues.Tables[0].Rows)
				{
					if (Operators.ConditionalCompareObjectGreaterEqual(num7, row2[cStockFieldNames.ID], TextCompare: false))
					{
						num7--;
					}
				}
				dataRow3 = dsValues.Tables[0].NewRow();
				dataRow3[cStockFieldNames.ID] = num7;
				if (dataRow3.Table.Columns.Contains("att_Code"))
				{
					dataRow3["att_Code"] = arrStockAttr[i].Type;
				}
				if (text3 == null)
				{
					if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[cStockFieldNames.Value])))
					{
						dataRow3[cStockFieldNames.Value] = DBNull.Value;
					}
				}
				else if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[cStockFieldNames.Value])))
				{
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0 && !Required)
					{
						dataRow3[cStockFieldNames.Value] = DBNull.Value;
					}
					else
					{
						dataRow3[cStockFieldNames.Value] = text3;
					}
				}
				else if (Operators.ConditionalCompareObjectNotEqual(dataRow3[cStockFieldNames.Value], text3, TextCompare: false))
				{
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0 && !Required)
					{
						dataRow3[cStockFieldNames.Value] = DBNull.Value;
					}
					else
					{
						dataRow3[cStockFieldNames.Value] = text3;
					}
				}
				dataRow3[cStockFieldNames.AttributeID] = arrStockAttr[i].ID;
				dataRow3[cStockFieldNames.RelationID] = stockID;
				dataRow3[cStockFieldNames.DomainID] = frm.DomainID;
				dsValues.Tables[0].Rows.Add(dataRow3);
			}
			bool result = default;
			return result;
		}
	}
}
