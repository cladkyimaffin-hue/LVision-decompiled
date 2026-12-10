using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class DatasetTools
{
	public static int[] GetUniqueIDs(DataSet ds, string FieldID)
	{
		checked
		{
			int[] array = default;
			if (ds != null)
			{
				foreach (DataRow row in ds.Tables[0].Rows)
				{
					if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached || row.IsNull(FieldID))
					{
						continue;
					}
					int num = -1;
					if (array != null)
					{
						int num2 = array.Length - 1;
						for (int i = 0; i <= num2; i++)
						{
							if (Operators.ConditionalCompareObjectEqual(array[i], row[FieldID], TextCompare: false))
							{
								num = i;
								break;
							}
						}
					}
					if (num == -1)
					{
						num = array?.Length ?? 0;
						array = (int[])Utils.CopyArray(array, new int[num + 1]);
						array[num] = Conversions.ToInteger(row[FieldID]);
					}
				}
			}
			return array;
		}
	}

	public static int ReadCell_INT(object row, string strFld)
	{
		object[] array = new object[1] { strFld };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(row, null, "Item", array, null, null, array3);
		if (array4[0])
		{
			strFld = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		if (objectValue == null)
		{
			return 0;
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return 0;
		}
		if (objectValue is int)
		{
			return Conversions.ToInteger(objectValue);
		}
		if (objectValue is long)
		{
			return Conversions.ToInteger(objectValue);
		}
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return 0;
		}
		if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return Conversions.ToInteger(objectValue);
		}
		int result = default;
		return result;
	}

	public static double ReadCell_DBL(object row, string strFld)
	{
		object[] array = new object[1] { strFld };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(row, null, "Item", array, null, null, array3);
		if (array4[0])
		{
			strFld = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		if (objectValue == null)
		{
			return 0.0;
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return 0.0;
		}
		if (objectValue is int)
		{
			return Conversions.ToDouble(objectValue);
		}
		if (objectValue is long)
		{
			return Conversions.ToDouble(objectValue);
		}
		if (objectValue is double)
		{
			return Conversions.ToDouble(objectValue);
		}
		if (objectValue is decimal)
		{
			return Conversions.ToDouble(objectValue);
		}
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return 0.0;
		}
		if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return Conversions.ToDouble(objectValue);
		}
		double result = default;
		return result;
	}

	public static string ReadCell_TXT(object row, string strFld)
	{
		object[] array = new object[1] { strFld };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(row, null, "Item", array, null, null, array3);
		if (array4[0])
		{
			strFld = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		if (objectValue == null)
		{
			return "";
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return "";
		}
		return Conversions.ToString(objectValue);
	}

	public static int GetRowIndex(DataSet ds, string fld_ID, string idValue)
	{
		checked
		{
			int result;
			try
			{
				if (ds != null)
				{
					int num = ds.Tables[0].Rows.Count - 1;
					int num2 = 0;
					while (num2 <= num)
					{
						DataRow dataRow = ds.Tables[0].Rows[num2];
						if (dataRow.RowState == DataRowState.Deleted || dataRow.RowState == DataRowState.Detached || !Operators.ConditionalCompareObjectEqual(dataRow[fld_ID], idValue, TextCompare: false))
						{
							num2++;
							continue;
						}
						result = num2;
						goto end_IL_0001;
					}
				}
				result = -1;
				end_IL_0001:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = -1;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static object SetFieldValue(string value, object defaultvalue = null)
	{
		if (Operators.CompareString(value, string.Empty, TextCompare: false) == 0)
		{
			if (defaultvalue == null)
			{
				return DBNull.Value;
			}
			return defaultvalue;
		}
		return value;
	}

	public static int GetNextID(DataTable dt, string fldID)
	{
		int num = 0;
		if (dt != null && dt.Rows.Count > 0)
		{
			IEnumerable<DataRow> source = dt.AsEnumerable();
			num = source.Min([SpecialName] (DataRow x) => (x.RowState == DataRowState.Detached || x.RowState == DataRowState.Deleted) ? 1 : Conversions.ToInteger(x[fldID]));
		}
		if (num > 0)
		{
			num = 0;
		}
		return checked(num - 1);
	}

	public static int GetNextID(DataSet ds, string fldID)
	{
		try
		{
			return GetNextID(ds.Tables[0], fldID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public static void SetForeignID(ref DataSet ds, string fld_ForeignID, int val_ForeignID)
	{
		try
		{
			if (ds != null)
			{
				DataRow[] array = ds.Tables[0].Select(fld_ForeignID + " IS NULL OR " + fld_ForeignID + "<> " + Conversions.ToString(val_ForeignID));
				foreach (DataRow dataRow in array)
				{
					dataRow[fld_ForeignID] = val_ForeignID;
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

	public static void SetForeignID(ref DataSet ds, string fld_ForeignID, int val_ForeignID, DataRowState eRowState)
	{
		try
		{
			if (ds == null || ds.Tables[0].Rows.Count == 0 || eRowState == DataRowState.Deleted || eRowState == DataRowState.Detached || ds.Tables[0].GetChanges(eRowState) == null)
			{
				return;
			}
			foreach (DataRow row in ds.Tables[0].Rows)
			{
				if (row.RowState == eRowState)
				{
					row[fld_ForeignID] = val_ForeignID;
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

	public static DataRow CopyRow(ref DataSet ds, ref DataRow sourceRow)
	{
		checked
		{
			try
			{
				DataColumn[] primaryKey = ds.Tables[0].PrimaryKey;
				int num = primaryKey.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if ((object)primaryKey[i].DataType == Type.GetType("System.Int32") || (object)primaryKey[i].DataType == Type.GetType("System.Decimal"))
					{
						primaryKey[i].AutoIncrement = true;
						primaryKey[i].AutoIncrementSeed = -1L;
						primaryKey[i].AutoIncrementStep = -1L;
					}
				}
				DataRow dataRow = ds.Tables[0].NewRow();
				foreach (DataColumn column in ds.Tables[0].Columns)
				{
					bool flag = true;
					int num2 = primaryKey.Length - 1;
					for (int i = 0; i <= num2; i++)
					{
						if (column == primaryKey[i])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						try
						{
							dataRow[column.ColumnName] = RuntimeHelpers.GetObjectValue(sourceRow[column.ColumnName]);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
				return dataRow;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw;
			}
		}
	}

	public static bool CompareRow(DataSet dsSource, DataRow row1, DataRow row2, params string[] avoidCols)
	{
		checked
		{
			bool result;
			try
			{
				foreach (DataColumn column in dsSource.Tables[0].Columns)
				{
					bool flag = true;
					int num = avoidCols.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.CompareString(column.ColumnName.ToLower(CultureInfo.InvariantCulture), avoidCols[i].ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
					if (row1.IsNull(column.ColumnName))
					{
						if (row2.IsNull(column.ColumnName))
						{
							continue;
						}
						result = false;
					}
					else if (row2.IsNull(column.ColumnName))
					{
						result = false;
					}
					else
					{
						if (Operators.ConditionalCompareObjectEqual(row1[column.ColumnName], row2[column.ColumnName], TextCompare: false))
						{
							continue;
						}
						result = false;
					}
					goto end_IL_0001;
				}
				result = true;
				end_IL_0001:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static DataSet GetDragDataset(ref LVListView oLVW, ref DataSet dsSource)
	{
		DataSet dataSet = dsSource.Clone();
		DataSet result;
		try
		{
			if (oLVW.SelectedItems != null)
			{
				foreach (LVListView.LVListViewItem selectedItem in oLVW.SelectedItems)
				{
					if (selectedItem.Tag == null || !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(selectedItem.Tag)))
					{
						continue;
					}
					int num = Conversions.ToInteger(selectedItem.Tag);
					if (num != 0)
					{
						DataRow dataRow = dsSource.Tables[0].Rows.Find(num);
						if (dataRow != null)
						{
							dataSet.Merge(new DataRow[1] { dataRow });
						}
					}
				}
			}
			result = dataSet;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = dataSet;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void DeleteGridRows(LVDataGrid grd)
	{
		try
		{
			if (grd.DataSource == null)
			{
				return;
			}
			bool flag;
			do
			{
				flag = false;
				foreach (DataRow item in (IEnumerable)NewLateBinding.LateGet(NewLateBinding.LateGet(grd.DataSource, null, "tables", new object[1] { 0 }, null, null, null), null, "rows", new object[0], null, null, null))
				{
					if (item.RowState != DataRowState.Deleted && item.RowState != DataRowState.Detached)
					{
						flag = true;
						item.Delete();
						break;
					}
				}
			}
			while (flag);
			grd.Refresh();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public static void DeleteRows(DataSet ds, bool bAcceptChanges = false)
	{
		int count = ds.Tables[0].Rows.Count;
		for (int i = 0; i <= count; i = checked(i + 1))
		{
			foreach (DataRow row in ds.Tables[0].Rows)
			{
				if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
				{
					row.Delete();
					if (row.RowState == DataRowState.Deleted && bAcceptChanges)
					{
						row.AcceptChanges();
					}
					break;
				}
			}
		}
	}

	public static bool GridHasItems(LVDataGrid grd, string fld_ProductID)
	{
		bool result;
		try
		{
			bool flag = false;
			if (grd.DataSource != null)
			{
				DataSet dataSet = (DataSet)grd.DataSource;
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && !row.IsNull(fld_ProductID))
					{
						flag = true;
						break;
					}
				}
			}
			result = flag;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void SetItemLines(ref DataSet ds, string fldLine)
	{
		int num = 0;
		if (ds == null || !ds.Tables[0].Columns.Contains(fldLine))
		{
			return;
		}
		foreach (DataRow row in ds.Tables[0].Rows)
		{
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && !row.IsNull(fldLine) && Operators.ConditionalCompareObjectGreater(row[fldLine], num, TextCompare: false))
			{
				num = Conversions.ToInteger(row[fldLine]);
			}
		}
		foreach (DataRow row2 in ds.Tables[0].Rows)
		{
			if (row2.RowState != DataRowState.Deleted && row2.RowState != DataRowState.Detached && row2.IsNull(fldLine))
			{
				num = checked(num + 1);
				row2[fldLine] = num;
			}
		}
	}

	public static void InitLEDColumns(ref DataRow row)
	{
		if (row == null)
		{
			return;
		}
		foreach (DataColumn column in row.Table.Columns)
		{
			if (Strings.InStr(column.ColumnName, "LED", CompareMethod.Text) > 0 && row.IsNull(column.ColumnName))
			{
				row[column.ColumnName] = 0;
			}
		}
	}
}
