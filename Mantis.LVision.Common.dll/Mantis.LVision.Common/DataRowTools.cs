using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class DataRowTools
{
	public static DataRow FindRow(DataSet ds, string fld, object value, int idxTable = 0)
	{
		if (ds != null)
		{
			foreach (DataRow row in ds.Tables[idxTable].Rows)
			{
				if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && !row.IsNull(fld) && row[fld].Equals(RuntimeHelpers.GetObjectValue(value)))
				{
					return row;
				}
			}
		}
		return null;
	}

	public static DataRow FindRowInt(DataSet ds, string fld, int value, int idxTable = 0)
	{
		if (ds != null)
		{
			foreach (DataRow row in ds.Tables[idxTable].Rows)
			{
				if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && !row.IsNull(fld) && Conversions.ToInteger(row[fld]).Equals(value))
				{
					return row;
				}
			}
		}
		return null;
	}
}
