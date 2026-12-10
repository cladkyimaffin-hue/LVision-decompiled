using System;
using System.Data;
using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class AffectedTableType
{
	public string Name;

	public DataSet Datasource;

	public DataTable Schema;

	public TimeSpan ExecutionTime;

	public string SqlText;

	public int AffectedRecords;

	[DebuggerStepThrough]
	public AffectedTableType(string tablename, DataSet ds, string sqlstring, int affected, DataTable tableschema, TimeSpan exectime)
	{
		Name = tablename;
		Schema = tableschema;
		ExecutionTime = exectime;
		Datasource = ds;
		SqlText = sqlstring;
		AffectedRecords = affected;
	}

	public AffectedTableType()
	{
	}
}
