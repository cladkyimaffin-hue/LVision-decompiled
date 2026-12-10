using System.Data;

namespace Mantis.LVision.Common;

public static class DataRowTools
{
	public static object GetValue(DataRow row, string column)
	{
		if (row == null || !row.Table.Columns.Contains(column)) return null;
		return row[column];
	}
}
