namespace Mantis.LVision.Interfaces;

public class Location_LocDepositorViolation : FatalExeption
{
	public Location_LocDepositorViolation(string WarningText)
		: base(WarningText)
	{
	}
}
