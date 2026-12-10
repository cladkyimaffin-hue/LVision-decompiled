using Microsoft.VisualBasic.CompilerServices;

namespace System.Data;

[StandardModule]
public sealed class DatasetExtensions
{
	public static bool IsEmpty(this DataSet ds)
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

	public static bool IsEmpty(this DataTable dt)
	{
		if (dt == null)
		{
			return true;
		}
		if (dt.Rows.Count == 0)
		{
			return true;
		}
		return false;
	}

	public static bool HasChanges(this DataTable dt, DataRowState rowStates)
	{
		foreach (DataRow row in dt.Rows)
		{
			if ((row.RowState & rowStates) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static DataRow[] GetChangesPointer(this DataTable dt, DataRowState rowStates)
	{
		DataRow[] array = null;
		checked
		{
			foreach (DataRow row in dt.Rows)
			{
				if ((row.RowState & rowStates) != 0)
				{
					if (array == null)
					{
						array = new DataRow[1];
					}
					else
					{
						Array.Resize(ref array, array.Length + 1);
					}
					array[array.Length - 1] = row;
				}
			}
			return array;
		}
	}

	public static DataRow[] GetChangesPointer(this DataSet ds, DataRowState rowStates)
	{
		DataRow[] array = null;
		checked
		{
			foreach (DataRow row in ds.Tables[0].Rows)
			{
				if ((row.RowState & rowStates) != 0)
				{
					if (array == null)
					{
						array = new DataRow[1];
					}
					else
					{
						Array.Resize(ref array, array.Length + 1);
					}
					array[array.Length - 1] = row;
				}
			}
			return array;
		}
	}
}
