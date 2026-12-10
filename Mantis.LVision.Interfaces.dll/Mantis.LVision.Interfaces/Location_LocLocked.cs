namespace Mantis.LVision.Interfaces;

public class Location_LocLocked : FatalExeption
{
	public Location_LocLocked(string WarningText)
		: base(WarningText)
	{
	}
}
