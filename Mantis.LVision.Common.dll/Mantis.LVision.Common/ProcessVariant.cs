using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class ProcessVariant
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D0
	{
		public DataRow _0024VB_0024Local_rr;

		public _Closure_0024__7_002D0(_Closure_0024__7_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_rr = arg0._0024VB_0024Local_rr;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(AttributeList x)
		{
			return Operators.CompareString(x.Code, _0024VB_0024Local_rr[1].ToString(), TextCompare: false) == 0;
		}
	}

	private LVBasicForm m_frm;

	private int m_ProductID;

	private CStockAttributesItem[] m_StockAttributes;

	private Panel m_pnlAttributes;

	public ProcessVariant(LVBasicForm f, int prdid, CStockAttributesItem[] arrStockAttr, Panel pnl)
	{
		m_frm = f;
		m_ProductID = prdid;
		m_StockAttributes = arrStockAttr;
		m_pnlAttributes = pnl;
	}

	public void ValidateVariantText(object sender, EventArgs e)
	{
		try
		{
			LVCombobox lVCombobox = (LVCombobox)sender;
			if (lVCombobox.SelectedIndex == -1 && Operators.CompareString(lVCombobox.Text, string.Empty, TextCompare: false) != 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				int selectedIndex = controlRoutines.AppendToCombo(lVCombobox, lVCombobox.Text, lVCombobox.Text, unique: true);
				lVCombobox.SelectedIndex = selectedIndex;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void CheckValuesFromVariant(object sender, EventArgs e)
	{
		LVCombobox lVCombobox = default;
		try
		{
			if (m_frm.Parameters["sys_VariantAttributeID"] == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(m_frm.Parameters["sys_VariantAttributeID"])))
			{
				return;
			}
			int num = Conversions.ToInteger(m_frm.Parameters["sys_VariantAttributeID"]);
			if (!(sender is LVCombobox))
			{
				return;
			}
			lVCombobox = (LVCombobox)sender;
			lVCombobox.Loading = true;
			if (Operators.CompareString(lVCombobox.Text, string.Empty, TextCompare: false) == 0)
			{
				return;
			}
			int num2 = Conversions.ToInteger(lVCombobox.TableName);
			if (m_StockAttributes == null || num2 < 0 || num2 > Information.UBound(m_StockAttributes) || m_StockAttributes[num2].ID != num)
			{
				return;
			}
			string text = lVCombobox.Text;
			WsVariantLot wsVariantLot = new WsVariantLot();
			DataSet[] array = wsVariantLot.OpenVariantByItemIDAndCode(m_frm, m_ProductID, text);
			if (array != null && array.Length > 1 && array[1] != null && array[1].Tables.Count > 0)
			{
				if (array[0] != null && array[0].Tables.Count > 0 && array[0].Tables[0].Rows.Count > 0 && array[0].Tables[0].Columns.Contains("var_InactiveLED") && !array[0].Tables[0].Rows[0].IsNull("var_InactiveLED") && Operators.ConditionalCompareObjectEqual(array[0].Tables[0].Rows[0]["var_InactiveLED"], 1, TextCompare: false) && Operators.CompareString(m_frm.GetFormMessage("MSG_InactiveItem"), string.Empty, TextCompare: false) != 0)
				{
					MessageBox.Show(m_frm.GetFormMessage("MSG_InactiveItem"), m_frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				{
					foreach (DataRow row in array[1].Tables[0].Rows)
					{
						foreach (Control control2 in m_pnlAttributes.Controls)
						{
							if (!(control2.Tag is string) || Operators.CompareString(Conversions.ToString(control2.Tag), "CUSTOM", TextCompare: false) != 0)
							{
								continue;
							}
							string value;
							if (control2 is LVCombobox)
							{
								value = ((LVCombobox)control2).TableName;
							}
							else if (control2 is LVDateTimePicker)
							{
								value = ((LVDateTimePicker)control2).TableName;
							}
							else if (control2 is LVTextBox)
							{
								value = ((LVTextBox)control2).TableName;
							}
							else
							{
								value = ((!(control2 is LVCheckBox)) ? Conversions.ToString(-1) : ((LVCheckBox)control2).TableName);
							}
							if (m_StockAttributes == null || !(Conversions.ToDouble(value) >= 0.0) || !(Conversions.ToDouble(value) <= (double)Information.UBound(m_StockAttributes)) || !Operators.ConditionalCompareObjectEqual(m_StockAttributes[Conversions.ToInteger(value)].ID, row["vsv_StockAttributeID"], TextCompare: false))
							{
								continue;
							}
							m_StockAttributes[Conversions.ToInteger(value)].CheckVariantAttributesLED = false;
							try
							{
								if (control2 is LVCombobox)
								{
									DataSet dataSet = array[2];
									if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
									{
										DataRow[] array2 = dataSet.Tables[0].Select("vsv_StockAttributeID = " + Conversions.ToString(m_StockAttributes[Conversions.ToInteger(value)].ID));
										if (array2.Length > 0)
										{
											((LVCombobox)control2).SelectedValue = RuntimeHelpers.GetObjectValue(array2[0]["ListValue"]);
										}
									}
								}
								else if (control2 is LVDateTimePicker)
								{
									((LVDateTimePicker)control2).Value = Conversions.ToDate(row["vsv_Value"]);
								}
								else if (control2 is LVTextBox)
								{
									((LVTextBox)control2).Text = Conversions.ToString(row["vsv_Value"]);
								}
								else if (control2 is LVCheckBox)
								{
									if (!row.IsNull("vsv_Value") && Operators.ConditionalCompareObjectEqual(row["vsv_Value"], 1, TextCompare: false))
									{
										((LVCheckBox)control2).Checked = true;
									}
									else
									{
										((LVCheckBox)control2).Checked = false;
									}
								}
							}
							finally
							{
								m_StockAttributes[Conversions.ToInteger(value)].CheckVariantAttributesLED = true;
							}
						}
					}
					return;
				}
			}
			foreach (Control control3 in m_pnlAttributes.Controls)
			{
				if (!(control3.Tag is string) || Operators.CompareString(Conversions.ToString(control3.Tag), "CUSTOM", TextCompare: false) != 0)
				{
					continue;
				}
				string value;
				if (control3 is LVCombobox)
				{
					value = ((LVCombobox)control3).TableName;
				}
				else if (control3 is LVDateTimePicker)
				{
					value = ((LVDateTimePicker)control3).TableName;
				}
				else if (control3 is LVTextBox)
				{
					value = ((LVTextBox)control3).TableName;
				}
				else
				{
					value = ((!(control3 is LVCheckBox)) ? Conversions.ToString(-1) : ((LVCheckBox)control3).TableName);
				}
				if (m_StockAttributes == null || !(Conversions.ToDouble(value) >= 0.0) || !(Conversions.ToDouble(value) <= (double)Information.UBound(m_StockAttributes)) || !m_StockAttributes[Conversions.ToInteger(value)].UseInVariantLED)
				{
					continue;
				}
				m_StockAttributes[Conversions.ToInteger(value)].CheckVariantAttributesLED = false;
				try
				{
					if (control3 is LVCombobox)
					{
						((LVCombobox)control3).SelectedIndex = -1;
					}
					else if (control3 is LVDateTimePicker)
					{
						((LVDateTimePicker)control3).Checked = false;
					}
					else if (control3 is LVTextBox)
					{
						((LVTextBox)control3).Text = string.Empty;
					}
					else if (control3 is LVCheckBox)
					{
						((LVCheckBox)control3).Checked = false;
					}
				}
				finally
				{
					m_StockAttributes[Conversions.ToInteger(value)].CheckVariantAttributesLED = true;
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
			try
			{
				if (lVCombobox != null)
				{
					lVCombobox.Loading = false;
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

	public void DisplayCustomValues(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				LVCombobox lVCombobox = (LVCombobox)sender;
				string text = lVCombobox.Text;
				lVCombobox.Items.Clear();
				ControlRoutines controlRoutines = new ControlRoutines();
				int num = ((!(lVCombobox is LVCustomValuesComboBox)) ? Conversions.ToInteger(lVCombobox.TableName) : ((LVCustomValuesComboBox)lVCombobox).AttributeIndex);
				if (m_StockAttributes == null || num < 0 || num > Information.UBound(m_StockAttributes))
				{
					return;
				}
				if (Operators.CompareString(m_StockAttributes[num].CustomValues, string.Empty, TextCompare: false) != 0)
				{
					string text2 = m_StockAttributes[num].CustomValues;
					if (m_ProductID > 0)
					{
						text2 = text2.ToUpper(CultureInfo.InvariantCulture).Replace("${PRODUCTID}".ToUpper(CultureInfo.InvariantCulture), m_ProductID.ToString());
					}
					text2 = text2.Replace("${PRODUCTID}", "NULL");
					text2 = text2.Replace("${RCTID}", "NULL");
					text2 = text2.Replace("${COUNTPLANID}", "NULL");
					text2 = text2.Replace("${COUNTNUMBER}", "NULL");
					text2 = text2.Replace("${RETID}", "NULL");
					text2 = text2.Replace("${RCTITEMID}", "NULL");
					text2 = text2.Replace("${RETITEMID}", "NULL");
					text2 = text2.Replace("${CONTAINER}", "NULL");
					text2 = text2.Replace("${SUPPLIERID}", "NULL");
					text2 = text2.Replace("${LANGUAGEID}", Conversions.ToString(m_frm.LanguageID));
					text2 = text2.Replace("${USERID}", Conversions.ToString(m_frm.UserID));
					text2 = text2.Replace("${SESSIONID}", Conversions.ToString(m_frm.SessionID));
					text2 = text2.Replace("${LOGISTICSITEID}", Conversions.ToString(m_frm.LogisticSiteID));
					text2 = text2.Replace("${DEPOSITORID}", "NULL");
					if (m_StockAttributes != null)
					{
						int num2 = m_StockAttributes.Length - 1;
						for (int i = 0; i <= num2; i++)
						{
							if (text2.IndexOf("${SA:" + m_StockAttributes[i].Code + "}") < 0 || m_StockAttributes[i].ctrl == null)
							{
								continue;
							}
							if (m_StockAttributes[i].ctrl is LVTextBox)
							{
								if (Operators.CompareString(m_StockAttributes[i].ctrl.Text, string.Empty, TextCompare: false) == 0)
								{
									text2 = text2.Replace("'${SA:" + m_StockAttributes[i].Code + "}'", "NULL");
									text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "NULL");
								}
								else
								{
									text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", m_StockAttributes[i].ctrl.Text);
								}
							}
							else if (m_StockAttributes[i].ctrl is LVDateTimePicker)
							{
								if (((LVDateTimePicker)m_StockAttributes[i].ctrl).Checked)
								{
									text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", Strings.Format(((LVDateTimePicker)m_StockAttributes[i].ctrl).Value, "yyyy-MM-dd"));
									continue;
								}
								text2 = text2.Replace("'${SA:" + m_StockAttributes[i].Code + "}'", "NULL");
								text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "NULL");
							}
							else if (m_StockAttributes[i].ctrl is LVCheckBox)
							{
								if (((LVCheckBox)m_StockAttributes[i].ctrl).CheckState == CheckState.Indeterminate)
								{
									text2 = text2.Replace("'${SA:" + m_StockAttributes[i].Code + "}'", "NULL");
									text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "NULL");
								}
								else
								{
									text2 = ((((LVCheckBox)m_StockAttributes[i].ctrl).CheckState != CheckState.Checked) ? text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "0") : text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "1"));
								}
							}
							else if (m_StockAttributes[i].ctrl is LVCombobox)
							{
								if (((LVCombobox)m_StockAttributes[i].ctrl).SelectedValue == null)
								{
									text2 = text2.Replace("'${SA:" + m_StockAttributes[i].Code + "}'", "NULL");
									text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "NULL");
									continue;
								}
								string newValue = ((LVCombobox)m_StockAttributes[i].ctrl).SelectedValue.ToString();
								if (m_StockAttributes[i].List != null)
								{
									int num3 = m_StockAttributes[i].List.Length - 1;
									for (int j = 0; j <= num3; j++)
									{
										if (Operators.CompareString(m_StockAttributes[i].List[j].Value, ((LVCombobox)m_StockAttributes[i].ctrl).SelectedValue.ToString(), TextCompare: false) == 0)
										{
											newValue = m_StockAttributes[i].List[j].Code;
											break;
										}
									}
								}
								text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", newValue);
							}
							else
							{
								text2 = text2.Replace("'${SA:" + m_StockAttributes[i].Code + "}'", "NULL");
								text2 = text2.Replace("${SA:" + m_StockAttributes[i].Code + "}", "NULL");
							}
						}
					}
					while (true)
					{
						int num4 = text2.IndexOf("${SA:");
						if (num4 < 0)
						{
							break;
						}
						int num5 = text2.IndexOf("}", num4 + 1);
						if (num5 < 0)
						{
							continue;
						}
						text2 = text2.Replace("'${SA:" + text2.Substring(num4 + "${SA:".Length, num5 - num4 - "${SA:".Length) + "}'", "NULL");
						num4 = text2.IndexOf("${SA:");
						if (num4 >= 0)
						{
							num5 = text2.IndexOf("}", num4 + 1);
							if (num5 >= 0)
							{
								text2 = text2.Replace("${SA:" + text2.Substring(num4 + "${SA:".Length, num5 - num4 - "${SA:".Length) + "}", "NULL");
							}
						}
					}
					WsDepositors wsDepositors = new WsDepositors();
					DataSet dataSet = wsDepositors.ExportRunSQL(text2, m_frm);
					if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
					{
						{
							IEnumerator enumerator = dataSet.Tables[0].Rows.GetEnumerator();
							try
							{
								_Closure_0024__7_002D0 obj = default;
								while (enumerator.MoveNext())
								{
									obj = new _Closure_0024__7_002D0(obj);
									obj._0024VB_0024Local_rr = (DataRow)enumerator.Current;
									if (obj._0024VB_0024Local_rr.IsNull(0))
									{
										continue;
									}
									if (dataSet.Tables[0].Columns.Count > 1)
									{
										if (!obj._0024VB_0024Local_rr.IsNull(1) && (Operators.CompareString(m_StockAttributes[num].Type, Constants.ATTR_LIST, TextCompare: false) != 0 || m_StockAttributes[num].List != null) && (from x in m_StockAttributes[num].List.Where(obj._Lambda_0024__0)
											select true).FirstOrDefault())
										{
											controlRoutines.AppendToCombo(lVCombobox, obj._0024VB_0024Local_rr[0].ToString(), obj._0024VB_0024Local_rr[1].ToString());
										}
									}
									else
									{
										controlRoutines.AppendToCombo(lVCombobox, obj._0024VB_0024Local_rr[0].ToString(), obj._0024VB_0024Local_rr[0].ToString());
									}
								}
							}
							finally
							{
								IDisposable disposable = enumerator as IDisposable;
								if (disposable != null)
								{
									disposable.Dispose();
								}
							}
						}
					}
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					controlRoutines.AppendToCombo(lVCombobox, text, text, unique: true);
					if (Operators.CompareString(lVCombobox.Text, string.Empty, TextCompare: false) == 0)
					{
						lVCombobox.Text = text;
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
}
