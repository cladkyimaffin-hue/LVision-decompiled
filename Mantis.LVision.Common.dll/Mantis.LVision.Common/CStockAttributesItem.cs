using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CStockAttributesItem : IDisposable
{
	public long ID;

	public string Code;

	public string Description;

	public int MultipleValues;

	public int StockMultipleValues;

	public string Type;

	public int AutoValueOverrideCode;

	public AttributeList[] List;

	public DataSet DatasetList;

	public DataSet DatasetValues;

	public DataSet StockAttributeValuesEx;

	public Control ctrl;

	public string DefaultValue;

	public string DefaultCode;

	public string Formula;

	public long Counter;

	public string LastCounterRefValue;

	public bool UseInVariantLED;

	public bool UseInLotLED;

	public int ProductID;

	public object Parent;

	public ILVisionForm pFrm;

	public bool UniquePerCULED;

	public object OrderPreferenceLED;

	public string CustomContent;

	public string CustomValues;

	public bool CheckVariantAttributesLED;

	public CStockAttributesItem()
	{
		List = null;
		DatasetList = null;
		DatasetValues = null;
		StockAttributeValuesEx = null;
		UseInVariantLED = false;
		UseInLotLED = false;
		ProductID = -1;
		Parent = null;
		pFrm = null;
		CheckVariantAttributesLED = true;
	}

	public virtual void DisplayStockAttribute(LVBasicForm frm, ref string AttributeCode, ref string AttributeValue, string AttrtibutesSeparator, string AttributeExId, string AttributeId, string AttributeStockId, string StockAttributeExID_Field, string StockAttributeExAttrID_Field, string StockAttributeExStockID_Field, string StockAttributeExValue_Field)
	{
		if (StockAttributeExID_Field == null)
		{
			StockAttributeExID_Field = "sax_ID";
		}
		if (StockAttributeExAttrID_Field == null)
		{
			StockAttributeExAttrID_Field = "sax_attributeID";
		}
		if (StockAttributeExStockID_Field == null)
		{
			StockAttributeExStockID_Field = "sax_StockID";
		}
		if (StockAttributeExValue_Field == null)
		{
			StockAttributeExValue_Field = "sax_Value";
		}
		checked
		{
			if (ctrl is LVTextBox)
			{
				ctrl.Text = AttributeValue;
			}
			else if (ctrl is LVDateTimePicker)
			{
				if (Microsoft.VisualBasic.Information.IsDate(AttributeValue))
				{
					((LVDateTimePicker)ctrl).Value = Conversions.ToDate(AttributeValue);
					((LVDateTimePicker)ctrl).Checked = true;
				}
				else
				{
					((LVDateTimePicker)ctrl).Checked = false;
					((LVDateTimePicker)ctrl).Value = DateTime.Now;
				}
			}
			else if (ctrl is LVCombobox)
			{
				if (Operators.CompareString(AttributeValue, string.Empty, TextCompare: false) != 0)
				{
					int num = ((LVCombobox)ctrl).SelectionStart;
					bool flag = false;
					int num2 = ((LVCombobox)ctrl).Items.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						if (Operators.CompareString(Strings.Split(Conversions.ToString(NewLateBinding.LateGet(((LVCombobox)ctrl).Items[i], null, "text", new object[0], null, null, null)), " - ")[0], AttributeValue, TextCompare: false) == 0)
						{
							((LVCombobox)ctrl).SelectedIndex = i;
							if (num < 0 || num > AttributeValue.Length)
							{
								num = AttributeValue.Length;
							}
							((LVCombobox)ctrl).Select(num, 0);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						((LVCombobox)ctrl).SelectedIndex = -1;
					}
					if (((LVCombobox)ctrl).SelectedIndex == -1 && Operators.CompareString(AttributeCode, string.Empty, TextCompare: false) != 0 && Operators.CompareString(AttributeValue, string.Empty, TextCompare: false) != 0)
					{
						ControlRoutines controlRoutines = new ControlRoutines();
						((LVCombobox)ctrl).SelectedIndex = controlRoutines.AppendToCombo((LVCombobox)ctrl, AttributeCode + " - " + AttributeValue, AttributeValue);
						if (num < 0 || num > AttributeValue.Length)
						{
							num = AttributeValue.Length;
						}
						((LVCombobox)ctrl).Select(num, 0);
					}
					if (Operators.CompareString(Type, Constants.ATTR_LIST, TextCompare: false) != 0 && ((LVCombobox)ctrl).SelectedIndex == -1)
					{
						ControlRoutines controlRoutines2 = new ControlRoutines();
						((LVCombobox)ctrl).SelectedIndex = controlRoutines2.AppendToCombo((LVCombobox)ctrl, AttributeValue, AttributeValue);
						if (num < 0 || num > AttributeValue.Length)
						{
							num = AttributeValue.Length;
						}
						((LVCombobox)ctrl).Select(num, 0);
					}
				}
				else if (((LVCombobox)ctrl).DefaultValue != null)
				{
					((LVCombobox)ctrl).SelectedIndex = Conversions.ToInteger(((LVCombobox)ctrl).DefaultValue);
				}
				else
				{
					((LVCombobox)ctrl).SelectedIndex = -1;
				}
			}
			else if (ctrl is LVCheckBox)
			{
				if (AttributeValue == null)
				{
					((LVCheckBox)ctrl).CheckState = CheckState.Unchecked;
				}
				else if (Conversions.ToDouble(AttributeValue) == 1.0)
				{
					((LVCheckBox)ctrl).CheckState = CheckState.Checked;
				}
				else
				{
					((LVCheckBox)ctrl).CheckState = CheckState.Unchecked;
				}
			}
			else
			{
				if (!(ctrl is LVDataGrid))
				{
					return;
				}
				DataSet dataSet = DatasetValues.Copy();
				string[] array3 = default;
				string[] array4 = default;
				string[] array5 = default;
				if (Operators.CompareString(Type, Constants.ATTR_LIST, TextCompare: false) == 0)
				{
					if (AttributeValue != null && AttributeCode != null)
					{
						string[] array = Strings.Split(AttributeValue, AttrtibutesSeparator, -1, CompareMethod.Text);
						string[] array2 = Strings.Split(AttributeCode, AttrtibutesSeparator, -1, CompareMethod.Text);
						if (AttributeExId != null)
						{
							array3 = Strings.Split(AttributeExId, AttrtibutesSeparator, -1, CompareMethod.Text);
						}
						if (AttributeId != null)
						{
							array4 = Strings.Split(AttributeId, AttrtibutesSeparator, -1, CompareMethod.Text);
						}
						if (AttributeStockId != null)
						{
							array5 = Strings.Split(AttributeStockId, AttrtibutesSeparator, -1, CompareMethod.Text);
						}
						int num3 = -1;
						int num4 = array.Length - 1;
						for (int i = 0; i <= num4; i++)
						{
							DataRow dataRow = dataSet.Tables[0].NewRow();
							if (array3 != null)
							{
								dataRow[StockAttributeExID_Field] = array3[i];
							}
							else
							{
								dataRow[StockAttributeExID_Field] = num3;
								num3--;
							}
							if (array4 != null)
							{
								dataRow[StockAttributeExAttrID_Field] = array4[i];
							}
							if (array5 != null)
							{
								dataRow[StockAttributeExStockID_Field] = array5[i];
							}
							dataRow[StockAttributeExValue_Field] = array2[i];
							dataRow["DisplayValue"] = array2[i] + " - " + array[i];
							dataSet.Tables[0].Rows.Add(dataRow);
						}
					}
				}
				else if (AttributeValue != null)
				{
					string[] array = Strings.Split(AttributeValue, AttrtibutesSeparator, -1, CompareMethod.Text);
					if (AttributeExId != null)
					{
						array3 = Strings.Split(AttributeExId, AttrtibutesSeparator, -1, CompareMethod.Text);
					}
					int num3 = -1;
					int num5 = array.Length - 1;
					for (int i = 0; i <= num5; i++)
					{
						DataRow dataRow = dataSet.Tables[0].NewRow();
						if (array3 != null)
						{
							dataRow[StockAttributeExID_Field] = array3[i];
						}
						else
						{
							dataRow[StockAttributeExID_Field] = num3;
							num3--;
						}
						if (AttributeId != null)
						{
							array4 = Strings.Split(AttributeId, AttrtibutesSeparator, -1, CompareMethod.Text);
						}
						if (AttributeStockId != null)
						{
							array5 = Strings.Split(AttributeStockId, AttrtibutesSeparator, -1, CompareMethod.Text);
						}
						if (array4 != null)
						{
							dataRow[StockAttributeExAttrID_Field] = array4[i];
						}
						if (array5 != null)
						{
							dataRow[StockAttributeExStockID_Field] = array5[i];
						}
						dataRow[StockAttributeExValue_Field] = array[i];
						dataSet.Tables[0].Rows.Add(dataRow);
					}
				}
				((LVDataGrid)ctrl).InitializeGrid(frm, dataSet);
			}
		}
	}

	public virtual void OnVariantChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Parent == null || pFrm == null)
				{
					return;
				}
				CStockAttributesItem[] array = (CStockAttributesItem[])Parent;
				if (array == null)
				{
					return;
				}
				int num = 0;
				int num2 = array.Length - 1;
				int[] array2 = default;
				string[] array3 = default;
				for (int i = 0; i <= num2; i++)
				{
					if (!array[i].UseInVariantLED)
					{
						continue;
					}
					array2 = (int[])Utils.CopyArray(array2, new int[num + 1]);
					array3 = (string[])Utils.CopyArray(array3, new string[num + 1]);
					array2[num] = (int)array[i].ID;
					if (array[i].ctrl is LVCombobox)
					{
						if (((LVCombobox)array[i].ctrl).SelectedValue != null)
						{
							array3[num] = Strings.Split(((LVCombobox)array[i].ctrl).Text, " - ")[0];
						}
					}
					else if (array[i].ctrl is LVDateTimePicker)
					{
						array3[num] = Strings.Format(((LVDateTimePicker)array[i].ctrl).Value, "yyyy-MM-dd");
					}
					else if (array[i].ctrl is LVTextBox)
					{
						array3[num] = ((LVTextBox)array[i].ctrl).Text;
					}
					else if (array[i].ctrl is LVCheckBox)
					{
						if (((LVCheckBox)array[i].ctrl).Checked)
						{
							array3[num] = Conversions.ToString(1);
						}
						else
						{
							array3[num] = Conversions.ToString(0);
						}
					}
					num++;
				}
				if (array2 == null)
				{
					return;
				}
				try
				{
					if (CheckVariantAttributesLED && pFrm.Parameters["sys_VariantAttributeID"] != null)
					{
						int num3 = array.Length - 1;
						for (int i = 0; i <= num3; i++)
						{
							if (Operators.ConditionalCompareObjectEqual(array[i].ID, pFrm.Parameters["sys_VariantAttributeID"], TextCompare: false) && array[i].ctrl is LVCombobox && Operators.CompareString(((LVCombobox)array[i].ctrl).Text, string.Empty, TextCompare: false) != 0)
							{
								string text = ((LVCombobox)array[i].ctrl).Text;
								WsVariantLot wsVariantLot = new WsVariantLot();
								if (!wsVariantLot.CheckVariantAttributes(array[i].ProductID, text, array2, array3, pFrm))
								{
									((LVCombobox)array[i].ctrl).SelectedValue = null;
									((LVCombobox)array[i].ctrl).Text = string.Empty;
									break;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				int num4 = array.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					if (!Operators.ConditionalCompareObjectEqual(array[i].ID, pFrm.Parameters["sys_LotAttributeID"], TextCompare: false))
					{
						continue;
					}
					if (!(array[i].ctrl is LVCombobox))
					{
						break;
					}
					LVCombobox lVCombobox = (LVCombobox)array[i].ctrl;
					WsVariantLot wsVariantLot = new WsVariantLot();
					DataSet dataSet = wsVariantLot.LotProductTable(array[i].ProductID, array2, array3, pFrm);
					array[i].List = null;
					lVCombobox.SelectedIndex = -1;
					lVCombobox.Items.Clear();
					array[i].DatasetList = dataSet;
					List<AttributeList> list = new List<AttributeList>();
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						AttributeList item = default;
						if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["sal_Code"])))
						{
							item.Code = row["sal_Code"].ToString();
						}
						item.Value = Conversions.ToString(row["lot_ID"]);
						list.Add(item);
					}
					array[i].List = list.ToArray();
					if (array[i].List != null)
					{
						ControlRoutines controlRoutines = new ControlRoutines();
						int num5 = array[i].List.Length - 1;
						for (num = 0; num <= num5; num++)
						{
							controlRoutines.AppendToCombo(lVCombobox, array[i].List[num].Code, array[i].List[num].Value);
						}
					}
					break;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	public virtual void OnLotLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		checked
		{
			try
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				object obj = new ArrayList();
				if (!(((Control)sender).GetContainerControl() is LVBasicForm))
				{
					return;
				}
				LVBasicForm lVBasicForm = (LVBasicForm)((Control)sender).GetContainerControl();
				if (Parent == null || pFrm == null)
				{
					return;
				}
				CStockAttributesItem[] array = (CStockAttributesItem[])Parent;
				if (array == null)
				{
					return;
				}
				int num = default;
				if (lVBasicForm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(lVBasicForm.Parameters["sys_LotAttributeID"])))
				{
					num = Conversions.ToInteger(lVBasicForm.Parameters["sys_LotAttributeID"]);
				}
				int num2 = array.Length - 1;
				LVCombobox lVCombobox = default;
				for (int i = 0; i <= num2; i++)
				{
					if (array[i].ID == num)
					{
						lVCombobox = (LVCombobox)array[i].ctrl;
						break;
					}
				}
				((ArrayList)obj).Add("SelectLot");
				((ArrayList)obj).Add(ProductID);
				int num3 = default;
				if (lVBasicForm.Parameters["sys_VariantAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(lVBasicForm.Parameters["sys_VariantAttributeID"])))
				{
					num3 = Conversions.ToInteger(lVBasicForm.Parameters["sys_VariantAttributeID"]);
				}
				int num4 = array.Length - 1;
				LVCombobox lVCombobox2 = default;
				for (int i = 0; i <= num4; i++)
				{
					if (array[i].ID == num3)
					{
						lVCombobox2 = (LVCombobox)array[i].ctrl;
						break;
					}
				}
				if (lVCombobox2 != null && lVCombobox2.SelectedIndex >= 0)
				{
					DataRow[] array2 = array[0].DatasetList.Tables[0].Select("sal_Code='" + lVCombobox2.Text + "'");
					if (array2.Length == 1)
					{
						((ArrayList)obj).Add(RuntimeHelpers.GetObjectValue(array2[0]["sal_ID"]));
					}
				}
				if (!controlRoutines.ShowFormFromAssembly(lVBasicForm, "Mantis.LVision.Product", "frmSearchLot", 0, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(obj), enmExecuteAction.Fill, modal: true) || !(obj is ArrayList) || ((ArrayList)obj).Count < 3)
				{
					return;
				}
				string text = Conversions.ToString(((ArrayList)obj)[((ArrayList)obj).Count - 1]);
				string[] array3 = text.Split('/');
				if (array3.Length == 4)
				{
					if (lVCombobox != null)
					{
						lVCombobox.SelectedValue = array3[0];
						if (lVCombobox.SelectedValue == null || Operators.ConditionalCompareObjectNotEqual(lVCombobox.SelectedValue, array3[0], TextCompare: false))
						{
							int i = controlRoutines.AppendToCombo(lVCombobox, array3[1], array3[0], unique: true);
							lVCombobox.SelectedIndex = i;
						}
					}
				}
				else if (lVCombobox != null)
				{
					lVCombobox.SelectedValue = array3[0];
					if (lVCombobox.SelectedValue == null || Operators.ConditionalCompareObjectNotEqual(lVCombobox.SelectedValue, array3[0], TextCompare: false))
					{
						int i = controlRoutines.AppendToCombo(lVCombobox, array3[1], array3[0], unique: true);
						lVCombobox.SelectedIndex = i;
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

	public virtual void OnComboKeyPress(object sender, KeyPressEventArgs e)
	{
		CStockAttributesDisplay.StockAttributesComboKeyPress(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public virtual void OnLotChanged(object sender, EventArgs e)
	{
		bool flag = false;
		if (!(sender is LVCombobox))
		{
			return;
		}
		LVCombobox lVCombobox = (LVCombobox)sender;
		bool loading = lVCombobox.Loading;
		lVCombobox.Loading = true;
		checked
		{
			try
			{
				if (Parent == null || pFrm == null)
				{
					return;
				}
				CStockAttributesItem[] array = (CStockAttributesItem[])Parent;
				if (array == null)
				{
					return;
				}
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (this != array[i] && array[i].UseInLotLED)
					{
						flag = true;
						break;
					}
				}
				DataSet dataSet = default;
				if (lVCombobox.SelectedValue != null)
				{
					WsVariantLot wsVariantLot = new WsVariantLot();
					dataSet = wsVariantLot.LotStockAttrValuesTable(Conversions.ToInteger(lVCombobox.SelectedValue), pFrm);
					if ((dataSet == null || dataSet.Tables.Count == 0 || dataSet.Tables[0].Rows.Count <= 0) && flag)
					{
						dataSet = null;
						lVCombobox.SelectedValue = null;
						lVCombobox.SelectedIndex = -1;
					}
				}
				int num2 = array.Length - 1;
				DataRow dataRow = default;
				for (int i = 0; i <= num2; i++)
				{
					if (this == array[i] || !array[i].UseInLotLED)
					{
						continue;
					}
					bool flag2 = false;
					if (dataSet != null)
					{
						foreach (DataRow row in dataSet.Tables[0].Rows)
						{
							dataRow = row;
							if (Operators.ConditionalCompareObjectEqual(dataRow["lsv_StockAttributeID"], array[i].ID, TextCompare: false))
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						dataRow = null;
					}
					if (array[i].ctrl is LVCombobox)
					{
						if (dataRow != null && !dataRow.IsNull("lsv_Value") && lVCombobox.SelectedValue != null)
						{
							int num3 = ((LVCombobox)array[i].ctrl).Items.Count - 1;
							for (int j = 0; j <= num3; j++)
							{
								if (Operators.ConditionalCompareObjectEqual(Strings.Split(Conversions.ToString(NewLateBinding.LateGet(((LVCombobox)array[i].ctrl).Items[j], null, "text", new object[0], null, null, null)), " - ")[0], dataRow["lsv_Value"], TextCompare: false))
								{
									((LVCombobox)array[i].ctrl).SelectedIndex = j;
									break;
								}
							}
						}
						else
						{
							((LVCombobox)array[i].ctrl).SelectedValue = null;
							((LVCombobox)array[i].ctrl).SelectedIndex = -1;
						}
					}
					else if (array[i].ctrl is LVDateTimePicker)
					{
						if (dataRow != null && !dataRow.IsNull("lsv_Value") && lVCombobox.SelectedValue != null && Microsoft.VisualBasic.Information.IsDate(RuntimeHelpers.GetObjectValue(dataRow["lsv_Value"])))
						{
							((LVDateTimePicker)array[i].ctrl).Value = Conversions.ToDate(dataRow["lsv_Value"]).AddDays(1.0);
							((LVDateTimePicker)array[i].ctrl).Checked = true;
							((LVDateTimePicker)array[i].ctrl).Value = Conversions.ToDate(dataRow["lsv_Value"]);
							((LVDateTimePicker)array[i].ctrl).Value = Conversions.ToDate(dataRow["lsv_Value"]).AddDays(1.0);
							((LVDateTimePicker)array[i].ctrl).Checked = true;
							((LVDateTimePicker)array[i].ctrl).Value = Conversions.ToDate(dataRow["lsv_Value"]);
						}
						else
						{
							((LVDateTimePicker)array[i].ctrl).Checked = false;
						}
					}
					else if (array[i].ctrl is LVTextBox)
					{
						if (dataRow != null && !dataRow.IsNull("lsv_Value") && lVCombobox.SelectedValue != null)
						{
							((LVTextBox)array[i].ctrl).Text = Conversions.ToString(dataRow["lsv_Value"]);
						}
						else
						{
							((LVTextBox)array[i].ctrl).Text = "";
						}
					}
					else
					{
						if (!(array[i].ctrl is LVCheckBox))
						{
							continue;
						}
						if (dataRow != null && !dataRow.IsNull("lsv_Value") && lVCombobox.SelectedValue != null)
						{
							if (Operators.ConditionalCompareObjectEqual(dataRow["lsv_Value"], "1", TextCompare: false))
							{
								((LVCheckBox)array[i].ctrl).Checked = true;
							}
							else
							{
								((LVCheckBox)array[i].ctrl).Checked = false;
							}
						}
						else
						{
							((LVCheckBox)array[i].ctrl).Checked = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				lVCombobox.Loading = loading;
			}
		}
	}

	public void Dispose()
	{
		try
		{
			ctrl = null;
			if (DatasetList != null)
			{
				DatasetList.Dispose();
				DatasetList = null;
			}
			if (DatasetValues != null)
			{
				DatasetValues.Dispose();
				DatasetValues = null;
			}
			List = null;
			pFrm = null;
			Parent = null;
			if (StockAttributeValuesEx != null)
			{
				StockAttributeValuesEx.Dispose();
				StockAttributeValuesEx = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
