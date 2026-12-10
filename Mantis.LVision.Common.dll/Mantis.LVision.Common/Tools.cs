using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class Tools
{
	public static bool IsEasy(LVBasicForm frm)
	{
		if (frm == null)
		{
			return false;
		}
		if (frm is ILVMainForm)
		{
			return ((ILVMainForm)frm).IsEasy;
		}
		if (frm.MainForm != null && frm.MainForm is ILVMainForm)
		{
			return ((ILVMainForm)frm.MainForm).IsEasy;
		}
		return false;
	}

	public static object IsFieldNull(object value, object defaultValue)
	{
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultValue;
		}
		return value;
	}

	public static bool IsDatasetEmpty(DataSet ds)
	{
		if (ds == null)
		{
			return true;
		}
		if (ds.Tables.Count == 0)
		{
			return true;
		}
		if (ds.Tables[0].Rows.Count == 0)
		{
			return true;
		}
		return false;
	}

	public static void SynchronizeDates(ref LVDateTimePicker Date1, ref LVDateTimePicker Date2, bool bDate1Changed = false)
	{
		if (!((DateTime.Compare(Date1.Value, DateTime.MinValue) != 0) | (DateTime.Compare(Date2.Value, DateTime.MinValue) != 0)) || !Date1.Enabled || !Date2.Enabled)
		{
			return;
		}
		if (DateTime.Compare(Date1.Value, Date2.Value) > 0)
		{
			if (bDate1Changed)
			{
				Date2.Value = Date1.Value;
			}
			else
			{
				Date1.Value = Date2.Value;
			}
		}
		else if (DateTime.Compare(Date2.Value, Date1.Value) < 0)
		{
			if (bDate1Changed)
			{
				Date2.Value = Date1.Value;
			}
			else
			{
				Date1.Value = Date2.Value;
			}
		}
	}

	public static string GetDelimitedString(DataSet ds, string field, string quote = null, string seperator = ",", bool deletedRows = false)
	{
		try
		{
			string text = string.Empty;
			if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Columns.Contains(field))
			{
				foreach (DataRow row in ds.Tables[0].Rows)
				{
					object obj = null;
					if (row.RowState == DataRowState.Deleted)
					{
						if (deletedRows)
						{
							row.RejectChanges();
							obj = RuntimeHelpers.GetObjectValue(row[field]);
							row.Delete();
						}
					}
					else if (row.RowState != DataRowState.Detached && !row.HasErrors)
					{
						obj = RuntimeHelpers.GetObjectValue(row[field]);
					}
					if (obj != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj)))
					{
						text = ((quote != null) ? Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(quote, obj), quote), seperator))) : Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(obj, seperator))));
					}
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text = Strings.Left(text, checked(text.Length - 1));
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public static string GetDelimitedString(DataRow[] rows, string field, string quote = null, string seperator = ",")
	{
		checked
		{
			try
			{
				string text = string.Empty;
				if (rows != null)
				{
					int num = rows.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (rows[i].Table.Columns.Contains(field) && !rows[i].HasErrors && !rows[i].IsNull(field))
						{
							text = ((quote != null) ? Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(quote, rows[i][field]), quote), seperator))) : Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(rows[i][field], seperator))));
						}
					}
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						text = Strings.Left(text, text.Length - 1);
					}
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public static string GetDelimitedString(object arrayIN, string quote = null, string seperator = ",")
	{
		checked
		{
			try
			{
				string text = string.Empty;
				if (arrayIN != null && arrayIN is Array)
				{
					int num = Conversions.ToInteger(Operators.SubtractObject(NewLateBinding.LateGet(arrayIN, null, "Length", new object[0], null, null, null), 1));
					for (int i = 0; i <= num; i++)
					{
						if (NewLateBinding.LateIndexGet(arrayIN, new object[1] { i }, null) != null)
						{
							text = ((quote != null) ? Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(quote, NewLateBinding.LateIndexGet(arrayIN, new object[1] { i }, null)), quote), seperator))) : Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(NewLateBinding.LateIndexGet(arrayIN, new object[1] { i }, null), seperator))));
						}
					}
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						text = Strings.Left(text, text.Length - 1);
					}
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public static DataRow FindRow(DataSet ds, string fld, object value, int idxTable = 0)
	{
		try
		{
			if (ds != null)
			{
				foreach (DataRow row in ds.Tables[idxTable].Rows)
				{
					if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && !row.IsNull(fld) && Operators.ConditionalCompareObjectEqual(row[fld], value, TextCompare: false))
					{
						return row;
					}
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public static bool CompareDatasets(DataSet DataSet1, DataSet DataSet2, string[] ExcludeFields = null)
	{
		if (DataSet1.Tables.Count != DataSet2.Tables.Count)
		{
			return false;
		}
		checked
		{
			foreach (DataTable table in DataSet1.Tables)
			{
				bool flag = false;
				foreach (DataTable table2 in DataSet2.Tables)
				{
					if (Operators.CompareString(table2.TableName.ToLower(CultureInfo.InvariantCulture), table.TableName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
					{
						continue;
					}
					flag = true;
					if (table.Columns.Count != table2.Columns.Count)
					{
						return false;
					}
					if (table.Rows.Count != table2.Rows.Count)
					{
						return false;
					}
					if (table.Select().Length != table2.Select().Length)
					{
						return false;
					}
					foreach (DataColumn column in table.Columns)
					{
						if (column.ColumnName.ToLower(CultureInfo.InvariantCulture).IndexOf("_timestamp") >= 0 || (ExcludeFields != null && Array.IndexOf(ExcludeFields, column.ColumnName) >= 0))
						{
							continue;
						}
						if (!ColumnExists(column, table2))
						{
							return false;
						}
						int num = table.Rows.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							bool flag2 = false;
							if (table.Rows[i].RowState != DataRowState.Deleted && table.Rows[i].RowState != DataRowState.Detached && table2.Rows[i].RowState != DataRowState.Deleted && table2.Rows[i].RowState != DataRowState.Detached)
							{
								flag2 = (table.Rows[i].RowState == DataRowState.Unchanged && table2.Rows[i].RowState == DataRowState.Unchanged) || CompareRows(table.Rows[i], table2.Rows[i], column.ColumnName);
							}
							if (!flag2)
							{
								return false;
							}
						}
					}
					break;
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}
	}

	private static bool ColumnExists(DataColumn columnIN, DataTable tableIN)
	{
		if (tableIN.Columns.Contains(columnIN.ColumnName))
		{
			return true;
		}
		foreach (DataColumn column in tableIN.Columns)
		{
			if (Operators.CompareString(column.ColumnName.ToLower(CultureInfo.InvariantCulture), columnIN.ColumnName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CompareRows(DataRow row1, DataRow row2, string fieldName)
	{
		bool result = false;
		if (row1[fieldName].Equals(RuntimeHelpers.GetObjectValue(row2[fieldName])))
		{
			return true;
		}
		if (row1.IsNull(fieldName) && row2.IsNull(fieldName))
		{
			result = true;
		}
		else if (row1.IsNull(fieldName) && !row2.IsNull(fieldName) && row2[fieldName] is string && Operators.CompareString(Strings.Trim(row2[fieldName].ToString()), "-", TextCompare: false) == 0)
		{
			result = true;
		}
		else if (row2.IsNull(fieldName) && !row1.IsNull(fieldName) && row1[fieldName] is string && Operators.CompareString(Strings.Trim(row1[fieldName].ToString()), "-", TextCompare: false) == 0)
		{
			result = true;
		}
		else if (row1.IsNull(fieldName) && !row2.IsNull(fieldName) && row2[fieldName] is int && Conversions.ToInteger(row2[fieldName]) == 0)
		{
			result = true;
		}
		else if (row2.IsNull(fieldName) && !row1.IsNull(fieldName) && row1[fieldName] is int && Conversions.ToInteger(row1[fieldName]) == 0)
		{
			result = true;
		}
		else if (!row1.IsNull(fieldName) && !row2.IsNull(fieldName))
		{
			if (row1[fieldName] is Array)
			{
				if (((Array)row1[fieldName]).Length == ((Array)row2[fieldName]).Length)
				{
					if (((Array)row1[fieldName]).Length > 200)
					{
						result = true;
					}
					else
					{
						string left = ArrayToString((Array)row1[fieldName]);
						string right = ArrayToString((Array)row2[fieldName]);
						if (Operators.CompareString(left, right, TextCompare: false) == 0)
						{
							result = true;
						}
					}
				}
			}
			else if (Microsoft.VisualBasic.Information.IsDate(RuntimeHelpers.GetObjectValue(row1[fieldName])) && Microsoft.VisualBasic.Information.IsDate(RuntimeHelpers.GetObjectValue(row2[fieldName])))
			{
				if (Operators.CompareString(Strings.Format(Conversions.ToDate(row1[fieldName]), Application.CurrentCulture.DateTimeFormat.ShortDatePattern), Strings.Format(Conversions.ToDate(row2[fieldName]), Application.CurrentCulture.DateTimeFormat.ShortDatePattern), TextCompare: false) == 0)
				{
					result = true;
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(row1[fieldName], row2[fieldName], TextCompare: false))
			{
				result = true;
			}
		}
		return result;
	}

	public object CreateObject(ILVisionForm args, string assemblyName, string typeName = null, string fileName = null, object[] parameters = null)
	{
		return Mantis.LVision.Interfaces.Tools.CreateObject(args, assemblyName, typeName, fileName, parameters);
	}

	private static string ArrayToString(Array arr)
	{
		checked
		{
			string text = default;
			if (arr != null)
			{
				int num = arr.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(text, NewLateBinding.LateIndexGet(arr, new object[1] { i }, null)));
				}
			}
			return text;
		}
	}
}
