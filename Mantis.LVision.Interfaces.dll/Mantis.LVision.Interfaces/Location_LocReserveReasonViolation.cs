namespace Mantis.LVision.Interfaces;

public class Location_LocReserveReasonViolation : FatalExeption
{
	public Location_LocReserveReasonViolation(string WarningText)
		: base(WarningText)
	{
	}
}
