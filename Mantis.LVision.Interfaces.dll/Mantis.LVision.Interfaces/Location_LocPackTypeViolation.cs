namespace Mantis.LVision.Interfaces;

public class Location_LocPackTypeViolation : FatalExeption
{
	public Location_LocPackTypeViolation(string WarningText)
		: base(WarningText)
	{
	}
}
