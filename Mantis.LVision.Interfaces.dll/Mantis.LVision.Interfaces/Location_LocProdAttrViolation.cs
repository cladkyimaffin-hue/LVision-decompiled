namespace Mantis.LVision.Interfaces;

public class Location_LocProdAttrViolation : FatalExeption
{
	public Location_LocProdAttrViolation(string WarningText)
		: base(WarningText)
	{
	}
}
