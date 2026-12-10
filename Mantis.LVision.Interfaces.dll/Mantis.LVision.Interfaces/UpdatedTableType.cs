using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class UpdatedTableType
{
	public string Name;

	public string Values;

	public string Where;

	public int AffectedRecords;

	[DebuggerStepThrough]
	public UpdatedTableType(string tablename, string newvalues, string whereclause, int affected)
	{
		Name = tablename;
		Values = newvalues;
		Where = whereclause;
		AffectedRecords = affected;
	}

	public UpdatedTableType()
	{
	}
}
