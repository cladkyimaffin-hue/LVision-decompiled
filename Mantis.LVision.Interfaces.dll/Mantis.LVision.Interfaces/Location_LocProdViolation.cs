namespace Mantis.LVision.Interfaces;

public class Location_LocProdViolation : FatalExeption
{
	public Location_LocProdViolation(string WarningText)
		: base(WarningText)
	{
	}
}
