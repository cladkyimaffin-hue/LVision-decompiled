using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class InsertedTableType
{
	public string Name;

	public string Values;

	[DebuggerStepThrough]
	public InsertedTableType(string tablename, string newvalues)
	{
		Name = tablename;
		Values = newvalues;
	}

	public InsertedTableType()
	{
	}
}
