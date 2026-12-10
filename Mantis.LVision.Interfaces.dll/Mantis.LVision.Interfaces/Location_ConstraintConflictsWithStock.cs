namespace Mantis.LVision.Interfaces;

public class Location_ConstraintConflictsWithStock : FatalExeption
{
	public Location_ConstraintConflictsWithStock(string WarningText)
		: base(WarningText)
	{
	}
}
