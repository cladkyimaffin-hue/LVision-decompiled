namespace Mantis.LVision.Interfaces;

public class Location_LocUnsuitabilityViolation : FatalExeption
{
	public Location_LocUnsuitabilityViolation(string WarningText)
		: base(WarningText)
	{
	}
}
