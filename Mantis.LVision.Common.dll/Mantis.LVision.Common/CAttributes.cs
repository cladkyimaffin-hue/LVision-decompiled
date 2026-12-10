using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CAttributes
{
	public class FixCustomValuesEventArgs
	{
		public string sql;

		public int AttributeID;

		public int ProductID;

		public int id;
	}

	public delegate void FixCustomValuesEventHandler(object sender, FixCustomValuesEventArgs e);

	private LVBasicForm m_frm;

	private DataSet m_ProductStockAttributesChache;

	public DataSet dsDepAttributes;

	public DataSet dsDepAttributesExtra;

	public AttrAliasFields Fields;

	public AttrAliasFields FieldsExtra;

	public DataSet dsItems;

	public DataSet dsItemAttr;

	public DataSet dsItemAttrExtra;

	public enmIsAttribute AttributeCategory;

	public enmIsAttribute AttributeCategoryExtra;

	private string m_VariantFieldName;

	private LVDataGrid m_Grid;

	private DepositorAttributes m_DepAttributes;

	private int m_DepositorID;

	public int DepositorID
	{
		get
		{
			return m_DepositorID;
		}
		set
		{
			m_DepositorID = value;
			if (m_DepositorID > 0)
			{
				Init();
				AddAndSetAttributeColumns();
			}
		}
	}

	public event FixCustomValuesEventHandler FixCustomValues;

	public CAttributes(LVBasicForm frm, DepositorAttributes xDepAttributes, DataSet xdsItems, DataSet xdsItemAttr)
	{
		m_frm = frm;
		m_DepAttributes = xDepAttributes;
		dsItems = xdsItems;
		dsItemAttr = xdsItemAttr;
	}

	public CAttributes(LVBasicForm frm, DepositorAttributes xDepAttributes, DataSet xdsItems, DataSet xdsItemAttr, DataSet xdsItemAttrExtra)
	{
		m_frm = frm;
		m_DepAttributes = xDepAttributes;
		dsItems = xdsItems;
		dsItemAttr = xdsItemAttr;
		dsItemAttrExtra = xdsItemAttrExtra;
	}

	public void AddAttributeColumnsInListview(ref LVListView oLVW)
	{
		try
		{
			if (DepositorID <= 0)
			{
				return;
			}
			foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
			{
				DataRow rowDepAttr = row;
				_AddAttributeColumnsInListview(ref oLVW, ref rowDepAttr, Fields);
			}
			if (dsItemAttrExtra == null || FieldsExtra == null || dsDepAttributesExtra == null)
			{
				return;
			}
			foreach (DataRow row2 in dsDepAttributesExtra.Tables[0].Rows)
			{
				DataRow rowDepAttr = row2;
				_AddAttributeColumnsInListview(ref oLVW, ref rowDepAttr, FieldsExtra);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _AddAttributeColumnsInListview(ref LVListView oLVW, ref DataRow rowDepAttr, AttrAliasFields fld)
	{
		LVColumnHeader lVColumnHeader = new LVColumnHeader();
		lVColumnHeader.FieldName = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_ID"));
		lVColumnHeader.Text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_ID"));
		lVColumnHeader.TextAlign = HorizontalAlignment.Left;
		lVColumnHeader.Width = 0;
		oLVW.Columns.Add(lVColumnHeader);
		lVColumnHeader = new LVColumnHeader();
		lVColumnHeader.FieldName = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Code"));
		lVColumnHeader.Text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Code"));
		lVColumnHeader.TextAlign = HorizontalAlignment.Left;
		lVColumnHeader.Width = 0;
		oLVW.Columns.Add(lVColumnHeader);
		lVColumnHeader = new LVColumnHeader();
		lVColumnHeader.FieldName = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Value"));
		lVColumnHeader.Text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Value"));
		lVColumnHeader.TextAlign = HorizontalAlignment.Left;
		lVColumnHeader.Width = 0;
		oLVW.Columns.Add(lVColumnHeader);
		lVColumnHeader = new LVColumnHeader();
		lVColumnHeader.FieldName = Conversions.ToString(rowDepAttr[fld.Attr_Name]);
		lVColumnHeader.Text = Conversions.ToString(rowDepAttr[fld.Attr_Name]);
		lVColumnHeader.TextAlign = HorizontalAlignment.Left;
		lVColumnHeader.Width = 120;
		oLVW.Columns.Add(lVColumnHeader);
	}

	public void AddAttributeColumnsInGrid(ref LVDataGrid grid, [Optional][DefaultParameterValue(null)] ref LVDataGridColumnInfo colProduct, bool bAddAttrInGridUniqueValues = false)
	{
		try
		{
			m_VariantFieldName = string.Empty;
			if (m_DepositorID > 0)
			{
				_DefineStockAttributeColumns(ref grid, Fields, ref colProduct, bAddAttrInGridUniqueValues);
				if (FieldsExtra != null && dsDepAttributesExtra != null)
				{
					_DefineAttributeColumns(ref grid, FieldsExtra, AttributeCategoryExtra, dsDepAttributesExtra, ref colProduct, bAddAttrInGridUniqueValues);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public void AddAttributeColumnsInGridEx(ref LVDataGrid grid, [Optional][DefaultParameterValue(null)] ref LVDataGridColumnInfo colProduct, bool bAddAttrInGridUniqueValues = false, bool bDefineAttributes = true)
	{
		try
		{
			m_VariantFieldName = string.Empty;
			if (m_DepositorID <= 0)
			{
				return;
			}
			if (AttributeCategory == enmIsAttribute.Container)
			{
				if (bDefineAttributes)
				{
					_DefineAttributeColumns(ref grid, Fields, AttributeCategory, dsDepAttributes, ref colProduct, bAddAttrInGridUniqueValues);
				}
			}
			else
			{
				_DefineStockAttributeColumns(ref grid, Fields, ref colProduct, bAddAttrInGridUniqueValues);
			}
			if (FieldsExtra != null && dsDepAttributesExtra != null)
			{
				_DefineAttributeColumns(ref grid, FieldsExtra, AttributeCategoryExtra, dsDepAttributesExtra, ref colProduct, bAddAttrInGridUniqueValues);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _DefineStockAttributeColumns(ref LVDataGrid grid, AttrAliasFields fld, [Optional][DefaultParameterValue(null)] ref LVDataGridColumnInfo colProduct, bool bAddAttrInGridUniqueValues = false)
	{
		string text = "";
		string text2 = "";
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			if (m_DepAttributes == DepositorAttributes.ORDER)
			{
				text = "doa_RequiredLED";
				text2 = "doa_UseDefaultValueLED";
			}
			else if (m_DepAttributes == DepositorAttributes.RECEIPT)
			{
				text = "dca_RequiredLED";
				text2 = "dca_UseDefaultValueLED";
			}
			else if (m_DepAttributes == DepositorAttributes.RETURNS)
			{
				text = "dta_RequiredLED";
				text2 = "dta_UseDefaultValueLED";
			}
			WsAttributes wsAttributes = new WsAttributes();
			m_Grid = grid;
			m_VariantFieldName = string.Empty;
			grid.RowChanged += Grid_RowChanged;
			DataSet dataSet2 = default;
			foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
			{
				string text3 = string.Empty;
				try
				{
					WsDepositors wsDepositors = new WsDepositors();
					string text4 = "SELECT sat_ValueListSQL FROM LV_StockAttributes ";
					if (m_frm.DataBaseType == 1)
					{
						text4 += "(NOLOCK) ";
					}
					text4 = text4 + "WHERE SAT_ID = <PARAM_NUM>" + row[fld.Attr_ID].ToString() + "</PARAM>";
					DataSet dataSet = wsDepositors.ExportRunSQL(text4, m_frm);
					if (!DatasetExtensions.IsEmpty(dataSet) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0][0])))
					{
						text3 = dataSet.Tables[0].Rows[0][0].ToString();
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				int num = Conversions.ToInteger(row[fld.Attr_ID]);
				string text5 = Conversions.ToString(row[fld.Attr_Type]);
				bool flag4 = false;
				if (row.Table.Columns.Contains("sat_DefaultValue") && !row.IsNull("sat_DefaultValue") && Operators.CompareString(text2, string.Empty, TextCompare: false) != 0 && row.Table.Columns.Contains(text2) && !row.IsNull(text2) && Operators.ConditionalCompareObjectEqual(row[text2], 1, TextCompare: false))
				{
					flag4 = true;
					if (Operators.CompareString(text5, Constants.ATTR_LIST, TextCompare: false) == 0)
					{
						dataSet2 = wsAttributes.OpenStockAttributeList(num, Conversions.ToString(row["sat_DefaultValue"]), m_frm);
					}
				}
				LVDataGridColumnInfo lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(Operators.ConcatenateObject(row[fld.Attr_Name], "_Code")));
				lVDataGridColumnInfo.IsVisible = false;
				if (flag4 && Operators.CompareString(text5, Constants.ATTR_LIST, TextCompare: false) == 0 && dataSet2.Tables[0].Rows.Count == 1)
				{
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(dataSet2.Tables[0].Rows[0]["sal_Code"]);
				}
				if (!flag4)
				{
					AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				}
				lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(Operators.ConcatenateObject(row[fld.Attr_Name], "_Value")));
				lVDataGridColumnInfo.IsVisible = false;
				if (flag4 && Operators.CompareString(text5, Constants.ATTR_LIST, TextCompare: false) == 0 && dataSet2.Tables[0].Rows.Count == 1)
				{
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(dataSet2.Tables[0].Rows[0]["sal_Value"]);
				}
				if (!flag4)
				{
					AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				}
				lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(row[fld.Attr_Name]));
				lVDataGridColumnInfo.Width = 130;
				lVDataGridColumnInfo.Tag = new AttributeTagInfo(num, text5, AttributeCategory, Conversions.ToString(row[fld.Attr_Name]));
				lVDataGridColumnInfo.IsVisible = true;
				if (!flag4)
				{
					AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				}
				if (bAddAttrInGridUniqueValues)
				{
					AddToGridUniqueValues(ref grid, lVDataGridColumnInfo.FieldName);
				}
				if (m_frm.Parameters["sys_VariantAttributeID"] != null && Operators.ConditionalCompareObjectEqual(m_frm.Parameters["sys_VariantAttributeID"], num, TextCompare: false))
				{
					text5 = Constants.ATTR_LIST;
					m_VariantFieldName = Conversions.ToString(row[fld.Attr_Name]);
					grid.ColumnChanged += Grid_ColumnChanged;
					if (!flag)
					{
						flag = true;
						grid.DataGridComboFill += Grid_DataGridComboFill;
					}
				}
				string left = text5;
				if (Operators.CompareString(left, Constants.ATTR_BOOLEAN, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
				}
				else if (Operators.CompareString(left, Constants.ATTR_NUMERIC, TextCompare: false) == 0 || Operators.CompareString(left, Constants.ATTR_TEXT, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
					{
						lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxList;
						((AttributeTagInfo)lVDataGridColumnInfo.Tag).CustomValues = text3;
						if (!flag2)
						{
							flag2 = true;
							grid.DataGridComboFill += Grid_DataGridComboCustomFill;
						}
						if (!flag3)
						{
							flag3 = true;
							grid.DataGridComboKeyPressEx += Grid_DataGridComboKeyPressEx;
						}
					}
					if (Operators.CompareString(text5, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo.TextBoxStyle = TextBoxInputStyleEnum.Numeric;
					}
					else
					{
						lVDataGridColumnInfo.TextBoxStyle = TextBoxInputStyleEnum.Text;
					}
				}
				else if (Operators.CompareString(left, Constants.ATTR_TIME, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Time;
				}
				else if (Operators.CompareString(left, Constants.ATTR_DATE, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Short;
				}
				else if (Operators.CompareString(left, Constants.ATTR_DATETIME, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Custom;
					lVDataGridColumnInfo.CustomFormat = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
				}
				else if (Operators.CompareString(left, Constants.ATTR_LIST, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxList;
					lVDataGridColumnInfo.ValueColumnName = new object[2]
					{
						Operators.ConcatenateObject(row[fld.Attr_Name], "_Code"),
						Operators.ConcatenateObject(row[fld.Attr_Name], "_Value")
					};
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
					{
						((AttributeTagInfo)lVDataGridColumnInfo.Tag).CustomValues = text3;
						if (!flag2)
						{
							flag2 = true;
							grid.DataGridComboFill += Grid_DataGridComboCustomFill;
						}
						if (!flag3)
						{
							flag3 = true;
							grid.DataGridComboKeyPressEx += Grid_DataGridComboKeyPressEx;
						}
					}
					else if (!flag3)
					{
						flag3 = true;
						grid.DataGridComboKeyPressEx += Grid_DataGridComboKeyPressEx;
					}
				}
				if (!flag4)
				{
					continue;
				}
				if (Operators.CompareString(text5, Constants.ATTR_LIST, TextCompare: false) == 0 && dataSet2.Tables[0].Rows.Count == 1)
				{
					if (m_frm.Parameters["sys_VariantAttributeID"] != null && Operators.ConditionalCompareObjectEqual(m_frm.Parameters["sys_VariantAttributeID"], num, TextCompare: false))
					{
						lVDataGridColumnInfo.DefaultValue = Conversions.ToString(dataSet2.Tables[0].Rows[0]["sal_Code"]);
					}
					else
					{
						lVDataGridColumnInfo.DefaultValue = Conversions.ToString(dataSet2.Tables[0].Rows[0]["DisplayValue"]);
					}
				}
				else
				{
					lVDataGridColumnInfo.DefaultValue = Conversions.ToString(row["sat_DefaultValue"]);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw;
		}
		finally
		{
			WsAttributes wsAttributes = null;
		}
	}

	private void _DefineAttributeColumns(ref LVDataGrid grid, AttrAliasFields fld, enmIsAttribute AttributeCategory, DataSet dsDepAttributes, [Optional][DefaultParameterValue(null)] ref LVDataGridColumnInfo colProduct, bool bAddAttrInGridUniqueValues = false)
	{
		try
		{
			foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
			{
				int xAttributeID = Conversions.ToInteger(row[fld.Attr_ID]);
				string text = Conversions.ToString(row[fld.Attr_Type]);
				LVDataGridColumnInfo lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(Operators.ConcatenateObject(row[fld.Attr_Name], "_Code")));
				lVDataGridColumnInfo.Width = 130;
				lVDataGridColumnInfo.IsVisible = false;
				AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(Operators.ConcatenateObject(row[fld.Attr_Name], "_Value")));
				lVDataGridColumnInfo.Width = 140;
				lVDataGridColumnInfo.IsVisible = false;
				AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				lVDataGridColumnInfo = grid.ColumnInfos.Add(Conversions.ToString(row[fld.Attr_Name]));
				lVDataGridColumnInfo.Width = 130;
				lVDataGridColumnInfo.Tag = new AttributeTagInfo(xAttributeID, text, AttributeCategory, Conversions.ToString(row[fld.Attr_Name]));
				lVDataGridColumnInfo.IsVisible = true;
				AddToProductColumn(ref colProduct, lVDataGridColumnInfo.FieldName);
				if (bAddAttrInGridUniqueValues)
				{
					AddToGridUniqueValues(ref grid, lVDataGridColumnInfo.FieldName);
				}
				string left = text;
				if (Operators.CompareString(left, Constants.ATTR_BOOLEAN, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
				}
				else if (Operators.CompareString(left, Constants.ATTR_NUMERIC, TextCompare: false) == 0 || Operators.CompareString(left, Constants.ATTR_TEXT, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
					if (Operators.CompareString(text, Constants.ATTR_NUMERIC, TextCompare: false) == 0)
					{
						lVDataGridColumnInfo.TextBoxStyle = TextBoxInputStyleEnum.Numeric;
					}
					else
					{
						lVDataGridColumnInfo.TextBoxStyle = TextBoxInputStyleEnum.Text;
					}
				}
				else if (Operators.CompareString(left, Constants.ATTR_TIME, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Time;
				}
				else if (Operators.CompareString(left, Constants.ATTR_DATE, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Short;
				}
				else if (Operators.CompareString(left, Constants.ATTR_DATETIME, TextCompare: false) == 0)
				{
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_DatePicker;
					lVDataGridColumnInfo.DateFormat = DateTimePickerFormat.Custom;
					lVDataGridColumnInfo.CustomFormat = LVDateTimePicker.DateTimeFormat.DATETIME_FORMAT;
				}
				else
				{
					if (Operators.CompareString(left, Constants.ATTR_LIST, TextCompare: false) != 0)
					{
						continue;
					}
					lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
					lVDataGridColumnInfo.ValueColumnName = new object[2]
					{
						Operators.ConcatenateObject(row[fld.Attr_Name], "_Code"),
						Operators.ConcatenateObject(row[fld.Attr_Name], "_Value")
					};
					switch (AttributeCategory)
					{
					case enmIsAttribute.Order:
					{
						WsOrder wsOrder = new WsOrder();
						DataSet comboDataSource = wsOrder.OpenOrderAttributeList(Conversions.ToInteger(row[fld.Attr_ID]), m_frm);
						lVDataGridColumnInfo.comboDataSource = comboDataSource;
						lVDataGridColumnInfo.DisplayMember = "oal_Code";
						lVDataGridColumnInfo.DisplayMember2 = "oal_Value";
						lVDataGridColumnInfo.ValueMember = new object[2] { "oal_Code", "oal_Value" };
						break;
					}
					default:
						if (AttributeCategory != enmIsAttribute.Returns)
						{
							if (AttributeCategory == enmIsAttribute.Container)
							{
								WsContainerYard wsContainerYard = new WsContainerYard();
								DataSet comboDataSource = wsContainerYard.OpenContainerAttributeList(Conversions.ToInteger(row[fld.Attr_ID]), m_frm);
								lVDataGridColumnInfo.comboDataSource = comboDataSource;
								lVDataGridColumnInfo.DisplayMember = "cli_Code";
								lVDataGridColumnInfo.DisplayMember2 = "cli_Value";
								lVDataGridColumnInfo.ValueMember = new object[2] { "cli_Code", "cli_Value" };
							}
							break;
						}
						goto case enmIsAttribute.PurchaseOrder;
					case enmIsAttribute.PurchaseOrder:
					case enmIsAttribute.Receipt:
					{
						WsReceipt wsReceipt = new WsReceipt();
						DataSet comboDataSource = wsReceipt.OpenReceiptAttributeList(Conversions.ToInteger(row[fld.Attr_ID]), m_frm);
						lVDataGridColumnInfo.comboDataSource = comboDataSource;
						lVDataGridColumnInfo.DisplayMember = "ral_Code";
						lVDataGridColumnInfo.DisplayMember2 = "ral_Value";
						lVDataGridColumnInfo.ValueMember = new object[2] { "ral_Code", "ral_Value" };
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
			throw;
		}
	}

	private void AddToProductColumn(ref LVDataGridColumnInfo colProduct, string columnName)
	{
		checked
		{
			if (colProduct != null)
			{
				int num = ((colProduct.ResetColumnName != null) ? (Information.UBound((Array)colProduct.ResetColumnName) + 1) : 0);
				LVDataGridColumnInfo lVDataGridColumnInfo;
				(lVDataGridColumnInfo = colProduct).ResetColumnName = Utils.CopyArray((Array)lVDataGridColumnInfo.ResetColumnName, new object[num + 1]);
				NewLateBinding.LateIndexSetComplex(colProduct.ResetColumnName, new object[2] { num, columnName }, null, OptimisticSet: false, RValueBase: true);
			}
		}
	}

	private void AddToGridUniqueValues(ref LVDataGrid grid, string columnName)
	{
		checked
		{
			int num = ((grid.UniqueValues != null) ? (Information.UBound((Array)grid.UniqueValues) + 1) : 0);
			LVDataGrid lVDataGrid;
			(lVDataGrid = grid).UniqueValues = Utils.CopyArray((Array)lVDataGrid.UniqueValues, new object[num + 1]);
			NewLateBinding.LateIndexSetComplex(grid.UniqueValues, new object[2] { num, columnName }, null, OptimisticSet: false, RValueBase: true);
		}
	}

	private void Grid_DataGridComboFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		try
		{
			if (Operators.CompareString(columnName.ToLower(CultureInfo.InvariantCulture), m_VariantFieldName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Grid_DataGridComboCustomFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		try
		{
			if (m_Grid.ColumnInfos.get_Item((object)columnName).Tag != null && m_Grid.ColumnInfos.get_Item((object)columnName).Tag is AttributeTagInfo && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).AttributeType, Constants.ATTR_TEXT, TextCompare: false) == 0 && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).CustomValues, string.Empty, TextCompare: false) != 0)
			{
				combo.Items.Clear();
				if (!row.IsNull(columnName))
				{
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.AppendToCombo(combo, row[columnName].ToString(), row[columnName].ToString(), unique: true);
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

	private void ComboCustomFill(DataGridComboBox combo, DataRow row, string columnName)
	{
		checked
		{
			try
			{
				if (m_Grid.ColumnInfos.get_Item((object)columnName).Tag == null || !(m_Grid.ColumnInfos.get_Item((object)columnName).Tag is AttributeTagInfo) || Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).CustomValues, string.Empty, TextCompare: false) == 0)
				{
					return;
				}
				ControlRoutines controlRoutines = new ControlRoutines();
				int num = -1;
				if (row.Table.Columns.Contains(FieldsExtra.Item_ProductID))
				{
					num = Conversions.ToInteger(row[FieldsExtra.Item_ProductID]);
				}
				string customValues = ((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).CustomValues;
				FixCustomValuesEventArgs e = new FixCustomValuesEventArgs();
				e.sql = customValues;
				if (row.Table.Columns.Contains(FieldsExtra.Item_ID) && !row.IsNull(FieldsExtra.Item_ID))
				{
					e.id = Conversions.ToInteger(row[FieldsExtra.Item_ID]);
				}
				e.AttributeID = ((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).AttributeID;
				e.ProductID = num;
				FixCustomValues?.Invoke(this, e);
				customValues = e.sql;
				if (num > 0)
				{
					customValues = customValues.ToUpper(CultureInfo.InvariantCulture).Replace("${PRODUCTID}".ToUpper(CultureInfo.InvariantCulture), num.ToString());
				}
				customValues = customValues.Replace("${PRODUCTID}", "NULL");
				customValues = customValues.Replace("${RCTID}", "NULL");
				customValues = customValues.Replace("${COUNTPLANID}", "NULL");
				customValues = customValues.Replace("${COUNTNUMBER}", "NULL");
				customValues = customValues.Replace("${RETID}", "NULL");
				customValues = customValues.Replace("${RCTITEMID}", "NULL");
				customValues = customValues.Replace("${RETITEMID}", "NULL");
				customValues = customValues.Replace("${CONTAINER}", "NULL");
				customValues = customValues.Replace("${SUPPLIERID}", "NULL");
				customValues = customValues.Replace("${LANGUAGEID}", Conversions.ToString(m_frm.LanguageID));
				customValues = customValues.Replace("${USERID}", Conversions.ToString(m_frm.UserID));
				customValues = customValues.Replace("${SESSIONID}", Conversions.ToString(m_frm.SessionID));
				customValues = customValues.Replace("${LOGISTICSITEID}", Conversions.ToString(m_frm.LogisticSiteID));
				customValues = customValues.Replace("${DEPOSITORID}", Conversions.ToString(m_DepositorID));
				int num2 = customValues.IndexOf("${SA:");
				if (num2 >= 0)
				{
					int num3 = customValues.IndexOf("}", num2 + 1);
					if (num3 >= 0)
					{
						customValues = customValues.Replace("'${SA:" + customValues.Substring(num2 + "${SA:".Length, num3 - num2 - "${SA:".Length) + "}'", "NULL");
						customValues = customValues.Replace("${SA:" + customValues.Substring(num2 + "${SA:".Length, num3 - num2 - "${SA:".Length) + "}", "NULL");
					}
				}
				WsDepositors wsDepositors = new WsDepositors();
				DataSet dataSet = wsDepositors.ExportRunSQL(customValues, m_frm);
				((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).dsList = dataSet;
				AttributeTagInfo attributeTagInfo = (AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag;
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (DataRow row2 in dataSet.Tables[0].Rows)
					{
						if (row2.IsNull(0))
						{
							continue;
						}
						if (dataSet.Tables[0].Columns.Count > 1)
						{
							if (!row2.IsNull(1))
							{
								controlRoutines.AppendToCombo(combo, row2[0].ToString(), row2[1].ToString(), unique: true);
							}
						}
						else
						{
							controlRoutines.AppendToCombo(combo, row2[0].ToString(), row2[0].ToString(), unique: true);
						}
					}
				}
				if (Operators.CompareString(combo.Text, string.Empty, TextCompare: false) != 0)
				{
					string[] array = Strings.Split(combo.Text, " - ");
					if (array != null && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).AttributeType, Constants.ATTR_LIST, TextCompare: false) == 0)
					{
						if (array.Length > 1)
						{
							controlRoutines.AppendToCombo(combo, array[0], array[1], unique: true);
						}
					}
					else
					{
						controlRoutines.AppendToCombo(combo, combo.Text, combo.Text, unique: true);
					}
				}
				if (row.IsNull(columnName))
				{
					return;
				}
				string[] array2 = Strings.Split(row[columnName].ToString(), " - ");
				if (array2 != null && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)columnName).Tag).AttributeType, Constants.ATTR_LIST, TextCompare: false) == 0)
				{
					if (array2.Length > 1)
					{
						controlRoutines.AppendToCombo(combo, array2[0], array2[1], unique: true);
					}
				}
				else
				{
					controlRoutines.AppendToCombo(combo, row[columnName].ToString(), row[columnName].ToString(), unique: true);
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

	private void Grid_DataGridComboKeyPressEx(object sender, LVDataGrid.DataGridComboKeyPressExEventArgs e)
	{
		KeyPressEventArgs e2 = new KeyPressEventArgs(e.KeyChar);
		if (m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag != null && m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag is AttributeTagInfo && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag).CustomValues, string.Empty, TextCompare: false) != 0 && Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && Operators.CompareString(e.combo.Text, string.Empty, TextCompare: false) == 0)
		{
			ComboCustomFill((DataGridComboBox)e.combo, e.row, e.fieldname);
			e.combo.OpenCombo();
			return;
		}
		if (Operators.CompareString(e.combo.Text, string.Empty, TextCompare: false) != 0)
		{
			foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
			{
				if (Operators.CompareString(row[Fields.Attr_Name].ToString(), e.fieldname, TextCompare: false) == 0)
				{
					CStockAttributesDisplay.StockAttributesComboKeyPress(e.combo, e2);
					break;
				}
			}
		}
		try
		{
			if (m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag != null && m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag is AttributeTagInfo && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag).AttributeType, Constants.ATTR_TEXT, TextCompare: false) == 0 && Operators.CompareString(((AttributeTagInfo)m_Grid.ColumnInfos.get_Item((object)e.fieldname).Tag).CustomValues, string.Empty, TextCompare: false) != 0 && Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && e.combo.SelectedIndex == -1 && Operators.CompareString(e.combo.Text, string.Empty, TextCompare: false) != 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				e.combo.SelectedIndex = controlRoutines.AppendToCombo(e.combo, e.combo.Text, e.combo.Text, unique: true);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Grid_DataGridComboKeyPress(LVCombobox combo, string fieldName, object sender, KeyPressEventArgs e)
	{
		CStockAttributesDisplay.StockAttributesComboKeyPress(combo, e);
	}

	private void Grid_RowChanged(object sender, DataRowChangeEventArgs e)
	{
		CheckRequired(e.Row);
	}

	private void CheckRequired(DataRow rowGrid)
	{
		try
		{
			string text = default;
			string text2;
			if (m_DepAttributes == DepositorAttributes.ORDER)
			{
				text = "doa_RequiredLED";
				text2 = "doo_RequiredLED";
			}
			else if (m_DepAttributes == DepositorAttributes.RECEIPT)
			{
				text = "dca_RequiredLED";
				text2 = "drr_RequiredLED";
			}
			else if (m_DepAttributes == DepositorAttributes.RETURNS)
			{
				text = "dta_RequiredLED";
				text2 = "drc_RequiredLED";
			}
			else
			{
				if (m_DepAttributes != DepositorAttributes.PURCHASEORDER)
				{
					return;
				}
				text2 = "dpa_RequiredLED";
			}
			if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0 && dsDepAttributesExtra.Tables[0].Columns.Contains(text2))
			{
				foreach (DataRow row in dsDepAttributesExtra.Tables[0].Rows)
				{
					try
					{
						if (row.IsNull(text2) || !Operators.ConditionalCompareObjectEqual(row[text2], 1, TextCompare: false) || !rowGrid.Table.Columns.Contains(Conversions.ToString(row[FieldsExtra.Attr_Name])) || !rowGrid.Table.Columns.Contains(FieldsExtra.Item_ProductID) || rowGrid.IsNull(FieldsExtra.Item_ProductID))
						{
							continue;
						}
						DataRow dataRow2;
						string attr_Name;
						object[] array = new object[2]
						{
							(dataRow2 = row)[attr_Name = FieldsExtra.Attr_Name],
							""
						};
						object[] array2 = array;
						bool[] array3 = new bool[2] { true, false };
						bool[] array4 = array3;
						NewLateBinding.LateCall(rowGrid, null, "SetColumnError", array, null, null, array3, IgnoreReturn: true);
						if (array4[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
						}
						object value = NewLateBinding.LateGet(rowGrid, null, "IsNull", array2 = new object[1] { (dataRow2 = row)[attr_Name = FieldsExtra.Attr_Name] }, null, null, array4 = new bool[1] { true });
						if (array4[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
						}
						if (Conversions.ToBoolean(value))
						{
							object[] array5 = new object[2]
							{
								(dataRow2 = row)[attr_Name = FieldsExtra.Attr_Name],
								m_frm.GetFormMessage("ValueRequired")
							};
							array2 = array5;
							bool[] array6 = new bool[2] { true, false };
							array4 = array6;
							NewLateBinding.LateCall(rowGrid, null, "SetColumnError", array5, null, null, array6, IgnoreReturn: true);
							if (array4[0])
							{
								dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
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
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || !dsDepAttributes.Tables[0].Columns.Contains(text))
			{
				return;
			}
			foreach (DataRow row2 in dsDepAttributes.Tables[0].Rows)
			{
				try
				{
					if (row2.IsNull(text) || !Operators.ConditionalCompareObjectEqual(row2[text], 1, TextCompare: false) || !rowGrid.Table.Columns.Contains(Conversions.ToString(row2[Fields.Attr_Name])) || !rowGrid.Table.Columns.Contains(Fields.Item_ProductID) || rowGrid.IsNull(Fields.Item_ProductID))
					{
						continue;
					}
					DataRow dataRow2;
					string attr_Name;
					object[] array7 = new object[2]
					{
						(dataRow2 = row2)[attr_Name = Fields.Attr_Name],
						""
					};
					object[] array2 = array7;
					bool[] array8 = new bool[2] { true, false };
					bool[] array4 = array8;
					NewLateBinding.LateCall(rowGrid, null, "SetColumnError", array7, null, null, array8, IgnoreReturn: true);
					if (array4[0])
					{
						dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
					}
					object value2 = NewLateBinding.LateGet(rowGrid, null, "IsNull", array2 = new object[1] { (dataRow2 = row2)[attr_Name = Fields.Attr_Name] }, null, null, array4 = new bool[1] { true });
					if (array4[0])
					{
						dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
					}
					if (Conversions.ToBoolean(value2) && !_AllowStockAttribute(Conversions.ToInteger(row2[Fields.Attr_ID]), Conversions.ToInteger(rowGrid[Fields.Item_ProductID])))
					{
						object[] array9 = new object[2]
						{
							(dataRow2 = row2)[attr_Name = Fields.Attr_Name],
							m_frm.GetFormMessage("ValueRequired")
						};
						array2 = array9;
						bool[] array10 = new bool[2] { true, false };
						array4 = array10;
						NewLateBinding.LateCall(rowGrid, null, "SetColumnError", array9, null, null, array10, IgnoreReturn: true);
						if (array4[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array2[0]));
						}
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
	}

	private void Grid_ColumnChanged(object sender, DataColumnChangeEventArgs e)
	{
		try
		{
			if (Operators.CompareString(e.Column.ColumnName.ToLower(CultureInfo.InvariantCulture), m_VariantFieldName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0 || e.Row.IsNull(Fields.Item_ProductID) || e.Row.IsNull(e.Column.ColumnName) || e.Row.IsNull(m_VariantFieldName))
			{
				return;
			}
			string code = Conversions.ToString(e.Row[m_VariantFieldName]);
			int productID = Conversions.ToInteger(e.Row[Fields.Item_ProductID]);
			WsVariantLot wsVariantLot = new WsVariantLot();
			DataSet[] array = wsVariantLot.OpenVariantByItemIDAndCode(m_frm, productID, code);
			if (array == null || array.Length <= 1 || array[1] == null || array[1].Tables.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in array[1].Tables[0].Rows)
			{
				foreach (DataRow row2 in dsDepAttributes.Tables[0].Rows)
				{
					if (!Operators.ConditionalCompareObjectEqual(row2[Fields.Attr_ID], row["vsv_StockAttributeID"], TextCompare: false))
					{
						continue;
					}
					if (m_Grid.ColumnInfos.get_Item(RuntimeHelpers.GetObjectValue(row2[Fields.Attr_Name])).style == LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown || m_Grid.ColumnInfos.get_Item(RuntimeHelpers.GetObjectValue(row2[Fields.Attr_Name])).style == LVDataGridColumnStyles.ColumnStyle_ComboBoxList)
					{
						DataSet dataSet = array[2];
						if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
						{
							DataRow[] array2 = dataSet.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("vsv_StockAttributeID = ", row2[Fields.Attr_ID])));
							if (array2.Length > 0)
							{
								NewLateBinding.LateSetComplex(e.Row, null, "Item", new object[2]
								{
									row2[Fields.Attr_Name],
									Operators.ConcatenateObject(Operators.ConcatenateObject(row["vsv_Value"], " - "), array2[0]["ListValue"])
								}, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(e.Row, null, "Item", new object[2]
								{
									Operators.ConcatenateObject(row2[Fields.Attr_Name], "_Code"),
									row["vsv_Value"]
								}, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(e.Row, null, "Item", new object[2]
								{
									Operators.ConcatenateObject(row2[Fields.Attr_Name], "_Value"),
									array2[0]["ListValue"]
								}, null, null, OptimisticSet: false, RValueBase: true);
								m_Grid.Refresh();
							}
						}
					}
					else
					{
						NewLateBinding.LateSetComplex(e.Row, null, "Item", new object[2]
						{
							row2[Fields.Attr_Name],
							row["vsv_Value"]
						}, null, null, OptimisticSet: false, RValueBase: true);
						m_Grid.Refresh();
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
			WsVariantLot wsVariantLot = null;
		}
	}

	public bool AllowAttribute(object attributeID, object productID)
	{
		if (attributeID != null)
		{
			if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(attributeID)) && productID != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(productID)))
			{
				return _AllowStockAttribute(Conversions.ToInteger(attributeID), Conversions.ToInteger(productID));
			}
			if (attributeID is AttributeTagInfo)
			{
				if (((AttributeTagInfo)attributeID).eIsAttribute != enmIsAttribute.Stock)
				{
					if (((AttributeTagInfo)attributeID).eIsAttribute != enmIsAttribute.Stock)
					{
						return _AllowAttribute(((AttributeTagInfo)attributeID).AttributeID);
					}
					return false;
				}
				if (productID != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(productID)))
				{
					return _AllowStockAttribute(((AttributeTagInfo)attributeID).AttributeID, Conversions.ToInteger(productID));
				}
			}
		}
		return false;
	}

	public bool AllowAttribute(int attributeID, int productID)
	{
		return _AllowStockAttribute(attributeID, productID);
	}

	private bool _AllowStockAttribute(int attributeID, int productID)
	{
		try
		{
			if (attributeID <= 0)
			{
				return false;
			}
			if (productID <= 0)
			{
				return false;
			}
			WsProduct wsProduct = new WsProduct();
			DataRowCollection dataRowCollection = default;
			if (m_ProductStockAttributesChache != null)
			{
				if (m_ProductStockAttributesChache.Tables.Contains("P_" + productID))
				{
					dataRowCollection = m_ProductStockAttributesChache.Tables["P_" + productID].Rows;
				}
			}
			else
			{
				dataRowCollection = null;
			}
			if (dataRowCollection == null)
			{
				DataSet dataSet = wsProduct.OpenProductStockAttributes(productID, m_frm);
				dataRowCollection = dataSet.Tables[0].Rows;
				dataSet.Tables[0].TableName = "P_" + productID;
				if (m_ProductStockAttributesChache == null)
				{
					m_ProductStockAttributesChache = dataSet.Copy();
				}
				else
				{
					if (m_ProductStockAttributesChache.Tables.Count >= 50)
					{
						m_ProductStockAttributesChache.Tables.RemoveAt(0);
					}
					m_ProductStockAttributesChache.Merge(dataSet);
				}
			}
			foreach (DataRow item in dataRowCollection)
			{
				if (!item.IsNull("psa_AttributeID") && Operators.ConditionalCompareObjectEqual(item["psa_AttributeID"], attributeID, TextCompare: false))
				{
					return false;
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
			WsProduct wsProduct = null;
			DataSet dataSet = null;
		}
	}

	private bool _AllowAttribute(int attributeID)
	{
		try
		{
			if (dsDepAttributesExtra != null && FieldsExtra != null && Operators.CompareString(FieldsExtra.Attr_ReadOnly, string.Empty, TextCompare: false) != 0)
			{
				DataRow dataRow = Tools.FindRow(dsDepAttributesExtra, FieldsExtra.Attr_ID, attributeID);
				if (dataRow != null && dataRow.Table.Columns.Contains(FieldsExtra.Attr_ReadOnly) && !dataRow.IsNull(FieldsExtra.Attr_ReadOnly) && Operators.ConditionalCompareObjectEqual(dataRow[FieldsExtra.Attr_ReadOnly], 1, TextCompare: false))
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void Init()
	{
		try
		{
			if ((m_frm == null) | (m_DepositorID <= 0))
			{
				dsDepAttributes = null;
				dsDepAttributesExtra = null;
				Fields = null;
				FieldsExtra = null;
				AttributeCategory = enmIsAttribute.UNKNOWN;
				AttributeCategoryExtra = enmIsAttribute.UNKNOWN;
				return;
			}
			WsDepositors wsDepositors = new WsDepositors();
			switch (m_DepAttributes)
			{
			case DepositorAttributes.PURCHASEORDER:
				dsDepAttributes = wsDepositors.OpenDepositorReceiptAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("dca_StockAttributeID", "sat_Name", "TypeCode", "", "poi_ID", "poi_PurchaseOrderID", "poi_ProductID", "pov_ID", "pov_POItemID", "pov_AttributeID", "pov_Value", "pov_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorPurchOrderRctAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.PurchaseOrder;
				FieldsExtra = new AttrAliasFields("dpa_ReceiptAttributeID", "rat_Name", "TypeCode", "rat_ReadOnlyLED", "poi_ID", "poi_PurchaseOrderID", "poi_ProductID", "prv_ID", "prv_POItemID", "prv_ReceiptAttributeID", "prv_Value", "prv_DomainID");
				break;
			case DepositorAttributes.RECEIPT:
				dsDepAttributes = wsDepositors.OpenDepositorReceiptAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("dca_StockAttributeID", "sat_Name", "TypeCode", "", "rci_ID", "rci_ReceiptID", "rci_ProductID", "riv_ID", "riv_ReceiptItemID", "riv_AttributeID", "riv_Value", "riv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorReceiptRctAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Receipt;
				FieldsExtra = new AttrAliasFields("drr_ReceiptAttributeID", "rat_Name", "TypeCode", "rat_ReadOnlyLED", "rci_ID", "rci_ReceiptID", "rci_ProductID", "rrv_ID", "rrv_ReceiptItemID", "rrv_ReceiptAttributeID", "rrv_Value", "rrv_DomainID", "rat_ModifyCompletedLED");
				break;
			case DepositorAttributes.RETURNS:
				dsDepAttributes = wsDepositors.OpenDepositorReturnAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("dta_StockAttributeID", "sat_Name", "TypeCode", "", "rei_ID", "rei_ReturnID", "rei_ProductID", "rev_ID", "rev_ReturnItemID", "rev_AttributeID", "rev_Value", "rev_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorReturnRctAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Returns;
				FieldsExtra = new AttrAliasFields("drc_ReceiptAttributeID", "rat_Name", "TypeCode", "rat_ReadOnlyLED", "rei_ID", "rei_ReturnID", "rei_ProductID", "rcv_ID", "rcv_ReturnItemID", "rcv_ReceiptAttributeID", "rcv_Value", "rcv_DomainID");
				break;
			case DepositorAttributes.ORDER:
				dsDepAttributes = wsDepositors.OpenDepositorOrderAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("doa_StockAttributeID", "sat_Name", "TypeCode", "", "ori_ID", "ori_OrderID", "ori_ProductID", "oiv_ID", "oiv_OrderItemID", "oiv_AttributeID", "oiv_Value", "oiv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorOrderOrdAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Order;
				FieldsExtra = new AttrAliasFields("doo_OrderAttributeID", "oat_Name", "TypeCode", "oat_ReadOnlyLED", "ori_ID", "ori_OrderID", "ori_ProductID", "oov_ID", "oov_OrderItemID", "oov_OrderAttributeID", "oov_Value", "oov_DomainID");
				break;
			case DepositorAttributes.CARGO_RECEIPT:
				dsDepAttributes = wsDepositors.OpenDepositorReceiptAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("dca_StockAttributeID", "sat_Name", "TypeCode", "", "cri_ID", "cri_CargoReceiptID", "crp_ProductID", "cpv_ID", "cpv_CargoReceiptItemID", "cpv_AttributeID", "cpv_Value", "cpv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorReceiptRctAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Receipt;
				FieldsExtra = new AttrAliasFields("drr_ReceiptAttributeID", "rat_Name", "TypeCode", "rat_ReadOnlyLED", "cri_ID", "cri_CargoReceiptID", "crp_ProductID", "civ_ID", "civ_CargoReceiptItemID", "civ_AttributeID", "civ_Value", "civ_DomainID");
				break;
			case DepositorAttributes.CARGO_RECEIPT_CONTAINER:
				dsDepAttributes = wsDepositors.OpenDepositorContainerAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Container;
				Fields = new AttrAliasFields("daa_ContainerAttributeID", "coa_Name", "TypeCode", "", "cri_ID", "cri_CargoReceiptID", "crc_ContainerNumber", "ccv_ID", "ccv_CargoReceiptItemID", "ccv_AttributeID", "ccv_Value", "ccv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorReceiptRctAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Receipt;
				FieldsExtra = new AttrAliasFields("drr_ReceiptAttributeID", "rat_Name", "TypeCode", "rat_ReadOnlyLED", "cri_ID", "cri_CargoReceiptID", "crc_ContainerNumber", "civ_ID", "civ_CargoReceiptItemID", "civ_AttributeID", "civ_Value", "civ_DomainID");
				break;
			case DepositorAttributes.CARGO_ORDER:
				dsDepAttributes = wsDepositors.OpenDepositorOrderAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Stock;
				Fields = new AttrAliasFields("doa_StockAttributeID", "sat_Name", "TypeCode", "", "coi_ID", "coi_CargoOrderID", "cou_ProductID", "gpv_ID", "gpv_CargoOrderItemID", "gpv_AttributeID", "gpv_Value", "gpv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorOrderOrdAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Order;
				FieldsExtra = new AttrAliasFields("doo_OrderAttributeID", "oat_Name", "TypeCode", "oat_ReadOnlyLED", "coi_ID", "coi_CargoOrderID", "cou_ProductID", "giv_ID", "giv_CargoOrderItemID", "giv_AttributeID", "giv_Value", "giv_DomainID");
				break;
			case DepositorAttributes.CARGO_ORDER_CONTAINER:
				dsDepAttributes = wsDepositors.OpenDepositorContainerAttribute(m_DepositorID, m_frm);
				AttributeCategory = enmIsAttribute.Container;
				Fields = new AttrAliasFields("daa_ContainerAttributeID", "coa_Name", "TypeCode", "", "coi_ID", "coi_CargoOrderID", "coo_ContainerNumber", "gcv_ID", "gcv_CargoOrderItemID", "gcv_AttributeID", "gcv_Value", "gcv_DomainID");
				dsDepAttributesExtra = wsDepositors.OpenDepositorOrderOrdAttribute(m_DepositorID, m_frm);
				AttributeCategoryExtra = enmIsAttribute.Order;
				FieldsExtra = new AttrAliasFields("doo_OrderAttributeID", "oat_Name", "TypeCode", "oat_ReadOnlyLED", "coi_ID", "coi_CargoOrderID", "cou_ProductID", "giv_ID", "giv_CargoOrderItemID", "giv_AttributeID", "giv_Value", "giv_DomainID");
				break;
			default:
				dsDepAttributes = null;
				dsDepAttributesExtra = null;
				Fields = null;
				FieldsExtra = null;
				AttributeCategory = enmIsAttribute.UNKNOWN;
				AttributeCategoryExtra = enmIsAttribute.UNKNOWN;
				break;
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
		}
	}

	private void AddAndSetAttributeColumns()
	{
		bool flag = false;
		bool flag2 = false;
		try
		{
			if (m_DepositorID <= 0)
			{
				return;
			}
			if (dsDepAttributes.Tables[0].Rows.Count > 0)
			{
				flag2 = true;
				foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
				{
					DataRow rowDepAttr = row;
					_AddAttributeColumn(ref rowDepAttr, Fields);
				}
			}
			if (FieldsExtra != null && dsDepAttributesExtra.Tables[0].Rows.Count > 0)
			{
				flag = true;
				foreach (DataRow row2 in dsDepAttributesExtra.Tables[0].Rows)
				{
					DataRow rowDepAttr = row2;
					_AddAttributeColumn(ref rowDepAttr, FieldsExtra);
				}
			}
			dsItems.BeginInit();
			dsItems.EnforceConstraints = false;
			dsItems.Tables[0].BeginLoadData();
			foreach (DataRow row3 in dsItems.Tables[0].Rows)
			{
				DataRow rowDepAttr = row3;
				DataRowState rowState = rowDepAttr.RowState;
				if (flag2)
				{
					_SetStockAttributeColumns(ref rowDepAttr, Fields);
				}
				if (flag)
				{
					_SetAttributeColumns(ref rowDepAttr, FieldsExtra);
				}
				if (rowState == DataRowState.Unchanged)
				{
					rowDepAttr.AcceptChanges();
				}
			}
			dsItems.Tables[0].EndLoadData();
			dsItems.EnforceConstraints = true;
			dsItems.EndInit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _AddAttributeColumn(ref DataRow rowDepAttr, AttrAliasFields fld)
	{
		string text = "";
		try
		{
			text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_ID"));
			if (!dsItems.Tables[0].Columns.Contains(text))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = text;
				dataColumn.Caption = text;
				dsItems.Tables[0].Columns.Add(dataColumn);
			}
			text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Code"));
			if (!dsItems.Tables[0].Columns.Contains(text))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = text;
				dataColumn.Caption = text;
				dsItems.Tables[0].Columns.Add(dataColumn);
			}
			text = Conversions.ToString(Operators.ConcatenateObject(rowDepAttr[fld.Attr_Name], "_Value"));
			if (!dsItems.Tables[0].Columns.Contains(text))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = text;
				dataColumn.Caption = text;
				dsItems.Tables[0].Columns.Add(dataColumn);
			}
			text = Conversions.ToString(rowDepAttr[fld.Attr_Name]);
			if (!dsItems.Tables[0].Columns.Contains(text))
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = text;
				dataColumn.Caption = text;
				if (rowDepAttr[fld.Attr_Type] != null && Operators.ConditionalCompareObjectEqual(rowDepAttr[fld.Attr_Type], Constants.ATTR_BOOLEAN, TextCompare: false))
				{
					dataColumn.DataType = typeof(int);
				}
				dsItems.Tables[0].Columns.Add(dataColumn);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _SetStockAttributeColumns(ref DataRow rowItem, AttrAliasFields fld)
	{
		DataRow[] array = dsItemAttr.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(fld.ItemAttr_MasterID + "=", rowItem[fld.Item_ID])));
		foreach (DataRow dataRow in array)
		{
			if (!rowItem.Table.Columns.Contains(Conversions.ToString(Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_ID"))))
			{
				continue;
			}
			NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
			{
				Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_ID"),
				dataRow[fld.ItemAttr_AttrID]
			}, null, null);
			if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_LIST, TextCompare: false))
			{
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					dataRow[fld.Attr_Name],
					dataRow["ListValue"]
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_DATE, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(dataRow[fld.ItemAttr_Value])))
			{
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					dataRow[fld.Attr_Name],
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString()
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString()
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString()
				}, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_DATETIME, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(dataRow[fld.ItemAttr_Value])))
			{
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					dataRow[fld.Attr_Name],
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortTimeString()
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortTimeString()
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
					Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[fld.ItemAttr_Value]).ToShortTimeString()
				}, null, null);
			}
			else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_TIME, TextCompare: false))
			{
				if (DateTime.TryParse(dataRow[fld.ItemAttr_Value].ToString(), out var result))
				{
					string text = Strings.Format(result.Hour, "00") + ":";
					text = text + Strings.Format(result.Minute, "00") + ":";
					text += Strings.Format(result.Second, "00");
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						dataRow[fld.Attr_Name],
						text
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
						text
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
						text
					}, null, null);
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_NUMERIC, TextCompare: false))
			{
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					dataRow[fld.Attr_Name],
					SetNumericValue(RuntimeHelpers.GetObjectValue(dataRow[fld.ItemAttr_Value]))
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
			}
			else
			{
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					dataRow[fld.Attr_Name],
					dataRow[fld.ItemAttr_Value]
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Code"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
				NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
				{
					Operators.ConcatenateObject(dataRow[fld.Attr_Name], "_Value"),
					dataRow[fld.ItemAttr_Value]
				}, null, null);
			}
		}
	}

	private object SetNumericValue(object value)
	{
		if (value == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return value;
		}
		value = value.ToString().Replace(".", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
		return value;
	}

	private object GetNumericValue(object value)
	{
		if (value == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return value;
		}
		value = value.ToString().Replace(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, ".");
		value = value.ToString().Replace(CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator, ".");
		return value;
	}

	public void SetBarcodeStockAttributeColumns(DataSet dsBarcodeAttributeValues, ref DataRow rowItem)
	{
		if (dsDepAttributes.Tables[0].Rows.Count <= 0 || dsBarcodeAttributeValues.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		AttrAliasFields fields = Fields;
		foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
		{
			foreach (DataRow row2 in dsBarcodeAttributeValues.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row2["bav_StockAttributeID"], row[fields.Attr_ID], TextCompare: false))
				{
					continue;
				}
				if (!rowItem.Table.Columns.Contains(Conversions.ToString(Operators.ConcatenateObject(row[fields.Attr_Name], "_ID"))))
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(row2["att_Code"], Constants.ATTR_LIST, TextCompare: false))
				{
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						row[fields.Attr_Name],
						row2["AttributeValue"]
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Code"),
						row2["bav_StockAttributeValue"]
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Value"),
						row2["bav_StockAttributeValue"]
					}, null, null);
				}
				else if (Operators.ConditionalCompareObjectEqual(row2["att_Code"], Constants.ATTR_DATE, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(row[fields.ItemAttr_Value])))
				{
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						row[fields.Attr_Name],
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString()
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Code"),
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString()
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Value"),
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString()
					}, null, null);
				}
				else if (Operators.ConditionalCompareObjectEqual(row2["att_Code"], Constants.ATTR_TIME, TextCompare: false))
				{
					if (DateTime.TryParse(row2["bav_StockAttributeValue"].ToString(), out var result))
					{
						string text = Strings.Format(result.Hour, "00") + ":";
						text = text + Strings.Format(result.Minute, "00") + ":";
						text += Strings.Format(result.Second, "00");
						NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
						{
							row[fields.Attr_Name],
							text
						}, null, null);
						NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(row[fields.Attr_Name], "_Code"),
							text
						}, null, null);
						NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(row[fields.Attr_Name], "_Value"),
							text
						}, null, null);
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(row2["att_Code"], Constants.ATTR_DATETIME, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(row[fields.ItemAttr_Value])))
				{
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						row[fields.Attr_Name],
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString() + " " + Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortTimeString()
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Code"),
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString() + " " + Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortTimeString()
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Value"),
						Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortDateString() + " " + Conversions.ToDate(row2["bav_StockAttributeValue"]).ToShortTimeString()
					}, null, null);
				}
				else
				{
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						row[fields.Attr_Name],
						row2["bav_StockAttributeValue"]
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Code"),
						row2["bav_StockAttributeValue"]
					}, null, null);
					NewLateBinding.LateSet(rowItem, null, "Item", new object[2]
					{
						Operators.ConcatenateObject(row[fields.Attr_Name], "_Value"),
						row2["bav_StockAttributeValue"]
					}, null, null);
				}
				break;
			}
		}
	}

	private void _SetAttributeColumns(ref DataRow rowItem, AttrAliasFields fldExtra)
	{
		if (dsItemAttrExtra == null)
		{
			return;
		}
		DataRow[] array = dsItemAttrExtra.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(fldExtra.ItemAttr_MasterID + "=", rowItem[fldExtra.Item_ID])));
		string attr_Name = fldExtra.Attr_Name;
		string itemAttr_Value = fldExtra.ItemAttr_Value;
		string itemAttr_AttrID = fldExtra.ItemAttr_AttrID;
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			string text = Conversions.ToString(dataRow[attr_Name]);
			try
			{
				rowItem[text + "_ID"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_AttrID]);
				if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_LIST, TextCompare: false))
				{
					rowItem[text] = RuntimeHelpers.GetObjectValue(dataRow["ListValue"]);
					rowItem[text + "_Code"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
					rowItem[text + "_Value"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_DATE, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value])))
				{
					rowItem[text] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString();
					rowItem[text + "_Code"] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString();
					rowItem[text + "_Value"] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString();
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_TIME, TextCompare: false))
				{
					if (DateTime.TryParse(dataRow[itemAttr_Value].ToString(), out var result))
					{
						string text2 = Strings.Format(result.Hour, "00") + ":";
						text2 = text2 + Strings.Format(result.Minute, "00") + ":";
						text2 += Strings.Format(result.Second, "00");
						rowItem[text] = text2;
						rowItem[text + "_Code"] = text2;
						rowItem[text + "_Value"] = text2;
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_DATETIME, TextCompare: false) && Information.IsDate(RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value])))
				{
					rowItem[text] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[itemAttr_Value]).ToShortTimeString();
					rowItem[text + "_Code"] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[itemAttr_Value]).ToShortTimeString();
					rowItem[text + "_Value"] = Conversions.ToDate(dataRow[itemAttr_Value]).ToShortDateString() + " " + Conversions.ToDate(dataRow[itemAttr_Value]).ToShortTimeString();
				}
				else if (Operators.ConditionalCompareObjectEqual(dataRow["att_Code"], Constants.ATTR_NUMERIC, TextCompare: false))
				{
					rowItem[text] = RuntimeHelpers.GetObjectValue(SetNumericValue(RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value])));
					rowItem[text + "_Code"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
					rowItem[text + "_Value"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
				}
				else
				{
					rowItem[text] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
					rowItem[text + "_Code"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
					rowItem[text + "_Value"] = RuntimeHelpers.GetObjectValue(dataRow[itemAttr_Value]);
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

	public void GetAttributeValues(ref DataSet newdsItems)
	{
		try
		{
			if (m_DepositorID <= 0)
			{
				return;
			}
			AttrAliasFields fields = Fields;
			newdsItems.BeginInit();
			newdsItems.EnforceConstraints = false;
			newdsItems.Tables[0].BeginLoadData();
			DataSet dsPrdStockAttr = _GetAllProductStockAttributes(ref newdsItems, fields.Item_ProductID);
			foreach (DataRow row in newdsItems.Tables[0].Rows)
			{
				DataRow rowItem = row;
				if ((rowItem.RowState == DataRowState.Added || rowItem.RowState == DataRowState.Modified) && !rowItem.IsNull(fields.Item_ProductID))
				{
					_GetItemStockAttrValues(ref dsPrdStockAttr, ref rowItem, fields);
					if (dsItemAttrExtra != null && FieldsExtra != null && dsDepAttributesExtra != null)
					{
						_GetItemAttrValues(ref rowItem, FieldsExtra);
					}
				}
			}
			newdsItems.Tables[0].EndLoadData();
			newdsItems.EnforceConstraints = true;
			newdsItems.EndInit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public void GetAttributeValuesEx(ref DataSet newdsItems, bool bGetItemAttrValues = true)
	{
		try
		{
			if (m_DepositorID <= 0)
			{
				return;
			}
			string item_ProductID = Fields.Item_ProductID;
			DataSet dsPrdStockAttr = default;
			if (AttributeCategory != enmIsAttribute.Container)
			{
				dsPrdStockAttr = _GetAllProductStockAttributes(ref newdsItems, item_ProductID);
			}
			foreach (DataRow row in newdsItems.Tables[0].Rows)
			{
				DataRow rowItem = row;
				if ((rowItem.RowState != DataRowState.Added && rowItem.RowState != DataRowState.Modified) || rowItem.IsNull(item_ProductID))
				{
					continue;
				}
				if (AttributeCategory == enmIsAttribute.Container)
				{
					if (bGetItemAttrValues)
					{
						_GetItemAttrValues(ref rowItem, Fields, dsDepAttributes, dsItemAttr);
					}
				}
				else
				{
					_GetItemStockAttrValues(ref dsPrdStockAttr, ref rowItem, Fields);
				}
				if (dsItemAttrExtra != null && FieldsExtra != null && dsDepAttributesExtra != null)
				{
					_GetItemAttrValues(ref rowItem, FieldsExtra);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private DataSet _GetAllProductStockAttributes(ref DataSet newdsItems, string fldProductID)
	{
		string empty = string.Empty;
		empty = Tools.GetDelimitedString(newdsItems, fldProductID);
		if (Operators.CompareString(empty, string.Empty, TextCompare: false) == 0)
		{
			WsSchemas wsSchemas = new WsSchemas();
			return wsSchemas.Open(m_frm, "V_ProductStockAttributes");
		}
		WsProduct wsProduct = new WsProduct();
		return wsProduct.OpenProductStockAttributes(empty, m_frm);
	}

	private void _GetItemStockAttrValues(ref DataSet dsPrdStockAttr, ref DataRow rowItem, AttrAliasFields fld)
	{
		DataSet dataSet = dsPrdStockAttr.Clone();
		dataSet.Merge(dsPrdStockAttr.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("psa_ProductID = ", rowItem[fld.Item_ProductID]))));
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			foreach (DataRow row2 in dsDepAttributes.Tables[0].Rows)
			{
				if (!Operators.ConditionalCompareObjectEqual(row2[fld.Attr_ID], row["psa_AttributeID"], TextCompare: false))
				{
					continue;
				}
				bool flag = false;
				DataRow[] array = dsItemAttr.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(fld.ItemAttr_MasterID + " = ", rowItem[fld.Item_ID]), " AND "), fld.ItemAttr_AttrID), " = "), row2[fld.Attr_ID])));
				DataRow dataRow4;
				if (array.Length == 0)
				{
					DataRow instance = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array2 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array2;
					bool[] array4 = new bool[1] { true };
					bool[] array5 = array4;
					object operand = NewLateBinding.LateGet(instance, null, "IsNull", array2, null, null, array4);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					flag = Conversions.ToBoolean(Operators.NotObject(operand));
				}
				else if (array.Length == 1)
				{
					dataRow4 = dsItemAttr.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][fld.ItemAttr_ID]));
					if (dataRow4 != null)
					{
						DataRow instance2 = rowItem;
						DataRow dataRow3;
						string attr_Name;
						object[] array6 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
						object[] array3 = array6;
						bool[] array7 = new bool[1] { true };
						bool[] array5 = array7;
						object value = NewLateBinding.LateGet(instance2, null, "IsNull", array6, null, null, array7);
						if (array5[0])
						{
							dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						if (Conversions.ToBoolean(value))
						{
							dataRow4.Delete();
						}
						else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
						{
							dataRow4[fld.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row2[fld.Attr_Name], "_Code") }, null, null, null));
						}
						else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
						{
							DataRow dataRow5 = dataRow4;
							string itemAttr_Value = fld.ItemAttr_Value;
							DataRow instance3 = rowItem;
							object[] array8 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
							array3 = array8;
							bool[] array9 = new bool[1] { true };
							array5 = array9;
							object value2 = NewLateBinding.LateGet(instance3, null, "Item", array8, null, null, array9);
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							dataRow5[itemAttr_Value] = Conversions.ToDate(value2).ToShortDateString();
						}
						else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
						{
							DataRow instance4 = rowItem;
							object[] array10 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
							array3 = array10;
							bool[] array11 = new bool[1] { true };
							array5 = array11;
							object obj = NewLateBinding.LateGet(instance4, null, "Item", array10, null, null, array11);
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							if (DateTime.TryParse(obj.ToString(), out var result))
							{
								string text = Strings.Format(result.Hour, "00") + ":";
								text = text + Strings.Format(result.Minute, "00") + ":";
								text += Strings.Format(result.Second, "00");
								dataRow4[fld.ItemAttr_Value] = text;
							}
						}
						else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
						{
							DataRow dataRow6 = dataRow4;
							string itemAttr_Value2 = fld.ItemAttr_Value;
							DataRow instance5 = rowItem;
							object[] array12 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
							array3 = array12;
							bool[] array13 = new bool[1] { true };
							array5 = array13;
							object value3 = NewLateBinding.LateGet(instance5, null, "Item", array12, null, null, array13);
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							string text2 = Conversions.ToDate(value3).ToShortDateString();
							object value4 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] }, null, null, array5 = new bool[1] { true });
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							dataRow6[itemAttr_Value2] = text2 + " " + Conversions.ToDate(value4).ToShortTimeString();
						}
						else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
						{
							DataRow dataRow7 = dataRow4;
							string itemAttr_Value3 = fld.ItemAttr_Value;
							DataRow instance6 = rowItem;
							object[] array14 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
							array3 = array14;
							bool[] array15 = new bool[1] { true };
							array5 = array15;
							object obj2 = NewLateBinding.LateGet(instance6, null, "Item", array14, null, null, array15);
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							dataRow7[itemAttr_Value3] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj2)));
						}
						else
						{
							DataRow dataRow8 = dataRow4;
							string itemAttr_Value4 = fld.ItemAttr_Value;
							DataRow instance7 = rowItem;
							object[] array16 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
							array3 = array16;
							bool[] array17 = new bool[1] { true };
							array5 = array17;
							object obj3 = NewLateBinding.LateGet(instance7, null, "Item", array16, null, null, array17);
							if (array5[0])
							{
								dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
							}
							dataRow8[itemAttr_Value4] = RuntimeHelpers.GetObjectValue(obj3);
						}
					}
				}
				if (!flag)
				{
					break;
				}
				dataRow4 = dsItemAttr.Tables[0].NewRow();
				dataRow4[fld.ItemAttr_ID] = DatasetTools.GetNextID(dsItemAttr, fld.ItemAttr_ID);
				dataRow4[fld.ItemAttr_MasterID] = RuntimeHelpers.GetObjectValue(rowItem[fld.Item_ID]);
				dataRow4[fld.ItemAttr_AttrID] = RuntimeHelpers.GetObjectValue(row2[fld.Attr_ID]);
				dataRow4[fld.ItemAttr_DomainID] = m_frm.DomainID;
				dataRow4["languageID"] = m_frm.LanguageID;
				try
				{
					if (dataRow4.Table.Columns.Contains(fld.Item_MasterID))
					{
						dataRow4[fld.Item_MasterID] = m_frm.CurrentID;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				try
				{
					dataRow4["sat_TypeID"] = RuntimeHelpers.GetObjectValue(row2["sat_TypeID"]);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
				{
					dataRow4[fld.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row2[fld.Attr_Name], "_Code") }, null, null, null));
				}
				else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
				{
					DataRow dataRow9 = dataRow4;
					string itemAttr_Value5 = fld.ItemAttr_Value;
					DataRow instance8 = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array18 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array18;
					bool[] array19 = new bool[1] { true };
					bool[] array5 = array19;
					object value5 = NewLateBinding.LateGet(instance8, null, "Item", array18, null, null, array19);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					dataRow9[itemAttr_Value5] = Conversions.ToDate(value5).ToShortDateString();
				}
				else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
				{
					DataRow dataRow10 = dataRow4;
					string itemAttr_Value6 = fld.ItemAttr_Value;
					DataRow instance9 = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array20 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array20;
					bool[] array21 = new bool[1] { true };
					bool[] array5 = array21;
					object value6 = NewLateBinding.LateGet(instance9, null, "Item", array20, null, null, array21);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					string text3 = Conversions.ToDate(value6).ToShortDateString();
					object value7 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] }, null, null, array5 = new bool[1] { true });
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					dataRow10[itemAttr_Value6] = text3 + " " + Conversions.ToDate(value7).ToShortTimeString();
				}
				else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
				{
					DataRow instance10 = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array22 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array22;
					bool[] array23 = new bool[1] { true };
					bool[] array5 = array23;
					object obj4 = NewLateBinding.LateGet(instance10, null, "Item", array22, null, null, array23);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					if (DateTime.TryParse(obj4.ToString(), out var result2))
					{
						string text4 = Strings.Format(result2.Hour, "00") + ":";
						text4 = text4 + Strings.Format(result2.Minute, "00") + ":";
						text4 += Strings.Format(result2.Second, "00");
						dataRow4[fld.ItemAttr_Value] = text4;
					}
				}
				else if (Operators.ConditionalCompareObjectEqual(row2[fld.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
				{
					DataRow dataRow11 = dataRow4;
					string itemAttr_Value7 = fld.ItemAttr_Value;
					DataRow instance11 = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array24 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array24;
					bool[] array25 = new bool[1] { true };
					bool[] array5 = array25;
					object obj5 = NewLateBinding.LateGet(instance11, null, "Item", array24, null, null, array25);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					dataRow11[itemAttr_Value7] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj5)));
				}
				else
				{
					DataRow dataRow12 = dataRow4;
					string itemAttr_Value8 = fld.ItemAttr_Value;
					DataRow instance12 = rowItem;
					DataRow dataRow3;
					string attr_Name;
					object[] array26 = new object[1] { (dataRow3 = row2)[attr_Name = fld.Attr_Name] };
					object[] array3 = array26;
					bool[] array27 = new bool[1] { true };
					bool[] array5 = array27;
					object obj6 = NewLateBinding.LateGet(instance12, null, "Item", array26, null, null, array27);
					if (array5[0])
					{
						dataRow3[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					dataRow12[itemAttr_Value8] = RuntimeHelpers.GetObjectValue(obj6);
				}
				try
				{
					if (!dsItemAttr.Tables[0].Columns.Contains("att_Code"))
					{
						dsItemAttr.Tables[0].Columns.Add("att_Code", typeof(string));
					}
					dataRow4["att_Code"] = RuntimeHelpers.GetObjectValue(row2[fld.Attr_Type]);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				dsItemAttr.Tables[0].Rows.Add(dataRow4);
				break;
			}
		}
	}

	private void _GetItemAttrValues(ref DataRow rowItem, AttrAliasFields fldExtra)
	{
		foreach (DataRow row in dsDepAttributesExtra.Tables[0].Rows)
		{
			bool flag = false;
			DataRow[] array = dsItemAttrExtra.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(fldExtra.ItemAttr_MasterID + " = ", rowItem[fldExtra.Item_ID]), " AND "), fldExtra.ItemAttr_AttrID), " = "), row[fldExtra.Attr_ID])));
			DataRow dataRow3;
			if (array.Length == 0)
			{
				DataRow instance = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array2 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array2;
				bool[] array4 = new bool[1] { true };
				bool[] array5 = array4;
				object operand = NewLateBinding.LateGet(instance, null, "IsNull", array2, null, null, array4);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				flag = Conversions.ToBoolean(Operators.NotObject(operand));
			}
			else if (array.Length == 1)
			{
				dataRow3 = dsItemAttrExtra.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][fldExtra.ItemAttr_ID]));
				if (dataRow3 != null)
				{
					DataRow instance2 = rowItem;
					DataRow dataRow2;
					string attr_Name;
					object[] array6 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
					object[] array3 = array6;
					bool[] array7 = new bool[1] { true };
					bool[] array5 = array7;
					object value = NewLateBinding.LateGet(instance2, null, "IsNull", array6, null, null, array7);
					if (array5[0])
					{
						dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					if (Conversions.ToBoolean(value))
					{
						dataRow3.Delete();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
					{
						dataRow3[fldExtra.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row[fldExtra.Attr_Name], "_Code") }, null, null, null));
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
					{
						DataRow dataRow4 = dataRow3;
						string itemAttr_Value = fldExtra.ItemAttr_Value;
						DataRow instance3 = rowItem;
						object[] array8 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
						array3 = array8;
						bool[] array9 = new bool[1] { true };
						array5 = array9;
						object value2 = NewLateBinding.LateGet(instance3, null, "Item", array8, null, null, array9);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow4[itemAttr_Value] = Conversions.ToDate(value2).ToShortDateString();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
					{
						DataRow dataRow5 = dataRow3;
						string itemAttr_Value2 = fldExtra.ItemAttr_Value;
						DataRow instance4 = rowItem;
						object[] array10 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
						array3 = array10;
						bool[] array11 = new bool[1] { true };
						array5 = array11;
						object value3 = NewLateBinding.LateGet(instance4, null, "Item", array10, null, null, array11);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						string text = Conversions.ToDate(value3).ToShortDateString();
						object value4 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] }, null, null, array5 = new bool[1] { true });
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow5[itemAttr_Value2] = text + " " + Conversions.ToDate(value4).ToShortTimeString();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
					{
						DataRow instance5 = rowItem;
						object[] array12 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
						array3 = array12;
						bool[] array13 = new bool[1] { true };
						array5 = array13;
						object obj = NewLateBinding.LateGet(instance5, null, "Item", array12, null, null, array13);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						if (DateTime.TryParse(obj.ToString(), out var result))
						{
							string text2 = Strings.Format(result.Hour, "00") + ":";
							text2 = text2 + Strings.Format(result.Minute, "00") + ":";
							text2 += Strings.Format(result.Second, "00");
							dataRow3[fldExtra.ItemAttr_Value] = text2;
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
					{
						DataRow dataRow6 = dataRow3;
						string itemAttr_Value3 = fldExtra.ItemAttr_Value;
						DataRow instance6 = rowItem;
						object[] array14 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
						array3 = array14;
						bool[] array15 = new bool[1] { true };
						array5 = array15;
						object obj2 = NewLateBinding.LateGet(instance6, null, "Item", array14, null, null, array15);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow6[itemAttr_Value3] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj2)));
					}
					else
					{
						DataRow dataRow7 = dataRow3;
						string itemAttr_Value4 = fldExtra.ItemAttr_Value;
						DataRow instance7 = rowItem;
						object[] array16 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
						array3 = array16;
						bool[] array17 = new bool[1] { true };
						array5 = array17;
						object obj3 = NewLateBinding.LateGet(instance7, null, "Item", array16, null, null, array17);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow7[itemAttr_Value4] = RuntimeHelpers.GetObjectValue(obj3);
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			dataRow3 = dsItemAttrExtra.Tables[0].NewRow();
			dataRow3[fldExtra.ItemAttr_ID] = DatasetTools.GetNextID(dsItemAttrExtra, fldExtra.ItemAttr_ID);
			dataRow3[fldExtra.ItemAttr_MasterID] = RuntimeHelpers.GetObjectValue(rowItem[fldExtra.Item_ID]);
			dataRow3[fldExtra.ItemAttr_AttrID] = RuntimeHelpers.GetObjectValue(row[fldExtra.Attr_ID]);
			dataRow3[fldExtra.ItemAttr_DomainID] = m_frm.DomainID;
			dataRow3["languageID"] = m_frm.LanguageID;
			try
			{
				if (dataRow3.Table.Columns.Contains(fldExtra.Item_MasterID))
				{
					dataRow3[fldExtra.Item_MasterID] = m_frm.CurrentID;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (row.Table.Columns.Contains("sat_TypeID") && row.Table.Columns.Contains("sat_TypeID"))
				{
					dataRow3["sat_TypeID"] = RuntimeHelpers.GetObjectValue(row["sat_TypeID"]);
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
			{
				dataRow3[fldExtra.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row[fldExtra.Attr_Name], "_Code") }, null, null, null));
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
			{
				DataRow dataRow8 = dataRow3;
				string itemAttr_Value5 = fldExtra.ItemAttr_Value;
				DataRow instance8 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array18 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array18;
				bool[] array19 = new bool[1] { true };
				bool[] array5 = array19;
				object value5 = NewLateBinding.LateGet(instance8, null, "Item", array18, null, null, array19);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow8[itemAttr_Value5] = Conversions.ToDate(value5).ToShortDateString();
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
			{
				DataRow dataRow9 = dataRow3;
				string itemAttr_Value6 = fldExtra.ItemAttr_Value;
				DataRow instance9 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array20 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array20;
				bool[] array21 = new bool[1] { true };
				bool[] array5 = array21;
				object value6 = NewLateBinding.LateGet(instance9, null, "Item", array20, null, null, array21);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				string text3 = Conversions.ToDate(value6).ToShortDateString();
				object value7 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] }, null, null, array5 = new bool[1] { true });
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow9[itemAttr_Value6] = text3 + " " + Conversions.ToDate(value7).ToShortTimeString();
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
			{
				DataRow instance10 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array22 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array22;
				bool[] array23 = new bool[1] { true };
				bool[] array5 = array23;
				object obj4 = NewLateBinding.LateGet(instance10, null, "Item", array22, null, null, array23);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				if (DateTime.TryParse(obj4.ToString(), out var result2))
				{
					string text4 = Strings.Format(result2.Hour, "00") + ":";
					text4 = text4 + Strings.Format(result2.Minute, "00") + ":";
					text4 += Strings.Format(result2.Second, "00");
					dataRow3[fldExtra.ItemAttr_Value] = text4;
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fldExtra.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
			{
				DataRow dataRow10 = dataRow3;
				string itemAttr_Value7 = fldExtra.ItemAttr_Value;
				DataRow instance11 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array24 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array24;
				bool[] array25 = new bool[1] { true };
				bool[] array5 = array25;
				object obj5 = NewLateBinding.LateGet(instance11, null, "Item", array24, null, null, array25);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow10[itemAttr_Value7] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj5)));
			}
			else
			{
				DataRow dataRow11 = dataRow3;
				string itemAttr_Value8 = fldExtra.ItemAttr_Value;
				DataRow instance12 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array26 = new object[1] { (dataRow2 = row)[attr_Name = fldExtra.Attr_Name] };
				object[] array3 = array26;
				bool[] array27 = new bool[1] { true };
				bool[] array5 = array27;
				object obj6 = NewLateBinding.LateGet(instance12, null, "Item", array26, null, null, array27);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow11[itemAttr_Value8] = RuntimeHelpers.GetObjectValue(obj6);
			}
			try
			{
				if (!dsItemAttr.Tables[0].Columns.Contains("att_Code"))
				{
					dsItemAttr.Tables[0].Columns.Add("att_Code", typeof(string));
				}
				dataRow3["att_Code"] = RuntimeHelpers.GetObjectValue(row[fldExtra.Attr_Type]);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			dsItemAttrExtra.Tables[0].Rows.Add(dataRow3);
		}
	}

	private void _GetItemAttrValues(ref DataRow rowItem, AttrAliasFields fld, DataSet dsDepAttributes, DataSet dsItemAttr)
	{
		foreach (DataRow row in dsDepAttributes.Tables[0].Rows)
		{
			bool flag = false;
			DataRow[] array = dsItemAttr.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(fld.ItemAttr_MasterID + " = ", rowItem[fld.Item_ID]), " AND "), fld.ItemAttr_AttrID), " = "), row[fld.Attr_ID])));
			DataRow dataRow3;
			if (array.Length == 0)
			{
				DataRow instance = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array2 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array2;
				bool[] array4 = new bool[1] { true };
				bool[] array5 = array4;
				object operand = NewLateBinding.LateGet(instance, null, "IsNull", array2, null, null, array4);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				flag = Conversions.ToBoolean(Operators.NotObject(operand));
			}
			else if (array.Length == 1)
			{
				dataRow3 = dsItemAttr.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][fld.ItemAttr_ID]));
				if (dataRow3 != null)
				{
					DataRow instance2 = rowItem;
					DataRow dataRow2;
					string attr_Name;
					object[] array6 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
					object[] array3 = array6;
					bool[] array7 = new bool[1] { true };
					bool[] array5 = array7;
					object value = NewLateBinding.LateGet(instance2, null, "IsNull", array6, null, null, array7);
					if (array5[0])
					{
						dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
					}
					if (Conversions.ToBoolean(value))
					{
						dataRow3.Delete();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
					{
						dataRow3[fld.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row[fld.Attr_Name], "_Code") }, null, null, null));
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
					{
						DataRow dataRow4 = dataRow3;
						string itemAttr_Value = fld.ItemAttr_Value;
						DataRow instance3 = rowItem;
						object[] array8 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
						array3 = array8;
						bool[] array9 = new bool[1] { true };
						array5 = array9;
						object value2 = NewLateBinding.LateGet(instance3, null, "Item", array8, null, null, array9);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow4[itemAttr_Value] = Conversions.ToDate(value2).ToShortDateString();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
					{
						DataRow dataRow5 = dataRow3;
						string itemAttr_Value2 = fld.ItemAttr_Value;
						DataRow instance4 = rowItem;
						object[] array10 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
						array3 = array10;
						bool[] array11 = new bool[1] { true };
						array5 = array11;
						object value3 = NewLateBinding.LateGet(instance4, null, "Item", array10, null, null, array11);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						string text = Conversions.ToDate(value3).ToShortDateString();
						object value4 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] }, null, null, array5 = new bool[1] { true });
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow5[itemAttr_Value2] = text + " " + Conversions.ToDate(value4).ToShortTimeString();
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
					{
						DataRow instance5 = rowItem;
						object[] array12 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
						array3 = array12;
						bool[] array13 = new bool[1] { true };
						array5 = array13;
						object obj = NewLateBinding.LateGet(instance5, null, "Item", array12, null, null, array13);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						if (DateTime.TryParse(obj.ToString(), out var result))
						{
							string text2 = Strings.Format(result.Hour, "00") + ":";
							text2 = text2 + Strings.Format(result.Minute, "00") + ":";
							text2 += Strings.Format(result.Second, "00");
							dataRow3[fld.ItemAttr_Value] = text2;
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
					{
						DataRow dataRow6 = dataRow3;
						string itemAttr_Value3 = fld.ItemAttr_Value;
						DataRow instance6 = rowItem;
						object[] array14 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
						array3 = array14;
						bool[] array15 = new bool[1] { true };
						array5 = array15;
						object obj2 = NewLateBinding.LateGet(instance6, null, "Item", array14, null, null, array15);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow6[itemAttr_Value3] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj2)));
					}
					else
					{
						DataRow dataRow7 = dataRow3;
						string itemAttr_Value4 = fld.ItemAttr_Value;
						DataRow instance7 = rowItem;
						object[] array16 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
						array3 = array16;
						bool[] array17 = new bool[1] { true };
						array5 = array17;
						object obj3 = NewLateBinding.LateGet(instance7, null, "Item", array16, null, null, array17);
						if (array5[0])
						{
							dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
						}
						dataRow7[itemAttr_Value4] = RuntimeHelpers.GetObjectValue(obj3);
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			dataRow3 = dsItemAttr.Tables[0].NewRow();
			dataRow3[fld.ItemAttr_ID] = DatasetTools.GetNextID(dsItemAttrExtra, fld.ItemAttr_ID);
			dataRow3[fld.ItemAttr_MasterID] = RuntimeHelpers.GetObjectValue(rowItem[fld.Item_ID]);
			dataRow3[fld.ItemAttr_AttrID] = RuntimeHelpers.GetObjectValue(row[fld.Attr_ID]);
			dataRow3[fld.ItemAttr_DomainID] = m_frm.DomainID;
			dataRow3["languageID"] = m_frm.LanguageID;
			try
			{
				dataRow3[fld.Item_MasterID] = m_frm.CurrentID;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				dataRow3["sat_TypeID"] = RuntimeHelpers.GetObjectValue(row["sat_TypeID"]);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_LIST, TextCompare: false))
			{
				dataRow3[fld.ItemAttr_Value] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rowItem, null, "Item", new object[1] { Operators.ConcatenateObject(row[fld.Attr_Name], "_Code") }, null, null, null));
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_DATE, TextCompare: false))
			{
				DataRow dataRow8 = dataRow3;
				string itemAttr_Value5 = fld.ItemAttr_Value;
				DataRow instance8 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array18 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array18;
				bool[] array19 = new bool[1] { true };
				bool[] array5 = array19;
				object value5 = NewLateBinding.LateGet(instance8, null, "Item", array18, null, null, array19);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow8[itemAttr_Value5] = Conversions.ToDate(value5).ToShortDateString();
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_DATETIME, TextCompare: false))
			{
				DataRow dataRow9 = dataRow3;
				string itemAttr_Value6 = fld.ItemAttr_Value;
				DataRow instance9 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array20 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array20;
				bool[] array21 = new bool[1] { true };
				bool[] array5 = array21;
				object value6 = NewLateBinding.LateGet(instance9, null, "Item", array20, null, null, array21);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				string text3 = Conversions.ToDate(value6).ToShortDateString();
				object value7 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] }, null, null, array5 = new bool[1] { true });
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow9[itemAttr_Value6] = text3 + " " + Conversions.ToDate(value7).ToShortTimeString();
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_TIME, TextCompare: false))
			{
				DataRow instance10 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array22 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array22;
				bool[] array23 = new bool[1] { true };
				bool[] array5 = array23;
				object obj4 = NewLateBinding.LateGet(instance10, null, "Item", array22, null, null, array23);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				if (DateTime.TryParse(obj4.ToString(), out var result2))
				{
					string text4 = Strings.Format(result2.Hour, "00") + ":";
					text4 = text4 + Strings.Format(result2.Minute, "00") + ":";
					text4 += Strings.Format(result2.Second, "00");
					dataRow3[fld.ItemAttr_Value] = text4;
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(row[fld.Attr_Type], Constants.ATTR_NUMERIC, TextCompare: false))
			{
				DataRow dataRow10 = dataRow3;
				string itemAttr_Value7 = fld.ItemAttr_Value;
				DataRow instance11 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array24 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array24;
				bool[] array25 = new bool[1] { true };
				bool[] array5 = array25;
				object obj5 = NewLateBinding.LateGet(instance11, null, "Item", array24, null, null, array25);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow10[itemAttr_Value7] = RuntimeHelpers.GetObjectValue(GetNumericValue(RuntimeHelpers.GetObjectValue(obj5)));
			}
			else
			{
				DataRow dataRow11 = dataRow3;
				string itemAttr_Value8 = fld.ItemAttr_Value;
				DataRow instance12 = rowItem;
				DataRow dataRow2;
				string attr_Name;
				object[] array26 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Name] };
				object[] array3 = array26;
				bool[] array27 = new bool[1] { true };
				bool[] array5 = array27;
				object obj6 = NewLateBinding.LateGet(instance12, null, "Item", array26, null, null, array27);
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow11[itemAttr_Value8] = RuntimeHelpers.GetObjectValue(obj6);
			}
			try
			{
				if (!this.dsItemAttr.Tables[0].Columns.Contains("att_Code"))
				{
					this.dsItemAttr.Tables[0].Columns.Add("att_Code", typeof(string));
				}
				DataRow dataRow12 = dataRow3;
				object[] array3;
				DataRow dataRow2;
				string attr_Name;
				bool[] array5;
				object obj7 = NewLateBinding.LateGet(rowItem, null, "Item", array3 = new object[1] { (dataRow2 = row)[attr_Name = fld.Attr_Type] }, null, null, array5 = new bool[1] { true });
				if (array5[0])
				{
					dataRow2[attr_Name] = RuntimeHelpers.GetObjectValue(RuntimeHelpers.GetObjectValue(array3[0]));
				}
				dataRow12["att_Code"] = RuntimeHelpers.GetObjectValue(obj7);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			dsItemAttr.Tables[0].Rows.Add(dataRow3);
		}
	}

	public void DeleteItemAttributes(object oItemID, bool bAcceptChanges = false)
	{
		try
		{
			if (m_DepositorID > 0 && oItemID != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(oItemID)))
			{
				_DeleteItemStockAttrValues(Conversions.ToInteger(oItemID), Fields, bAcceptChanges);
				if (dsItemAttrExtra != null && FieldsExtra != null && dsDepAttributesExtra != null)
				{
					_DeleteItemAttrValues(Conversions.ToInteger(oItemID), FieldsExtra, bAcceptChanges);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _DeleteItemStockAttrValues(int itemID, AttrAliasFields fld, bool bAcceptChanges)
	{
		try
		{
			DataRow[] array = dsItemAttr.Tables[0].Select(fld.ItemAttr_MasterID + " = " + Conversions.ToString(itemID));
			foreach (DataRow dataRow in array)
			{
				dataRow.Delete();
				if (dataRow.RowState != DataRowState.Detached && bAcceptChanges)
				{
					dataRow.AcceptChanges();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void _DeleteItemAttrValues(int itemID, AttrAliasFields fldExtra, bool bAcceptChanges)
	{
		try
		{
			int count = dsItemAttrExtra.Tables[0].Rows.Count;
			for (int i = 0; i <= count; i = checked(i + 1))
			{
				foreach (DataRow row in dsItemAttrExtra.Tables[0].Rows)
				{
					if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && Operators.ConditionalCompareObjectEqual(row[fldExtra.ItemAttr_MasterID], itemID, TextCompare: false))
					{
						row.Delete();
						if (row.RowState != DataRowState.Detached && bAcceptChanges)
						{
							row.AcceptChanges();
						}
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	~CAttributes()
	{
		base.Finalize();
		if (m_ProductStockAttributesChache != null)
		{
			m_ProductStockAttributesChache.Dispose();
			m_ProductStockAttributesChache = null;
		}
	}
}
