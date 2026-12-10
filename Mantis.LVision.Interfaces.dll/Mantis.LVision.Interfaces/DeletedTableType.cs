using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class DeletedTableType
{
	public string Name;

	public string Where;

	public int AffectedRecords;

	[DebuggerStepThrough]
	public DeletedTableType(string tablename, string whereclause, int affected)
	{
		Name = tablename;
		Where = whereclause;
		AffectedRecords = affected;
	}

	public DeletedTableType()
	{
	}
}
