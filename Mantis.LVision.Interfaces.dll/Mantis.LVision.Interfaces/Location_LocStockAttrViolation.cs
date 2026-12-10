namespace Mantis.LVision.Interfaces;

public class Location_LocStockAttrViolation : FatalExeption
{
	public Location_LocStockAttrViolation(string WarningText)
		: base(WarningText)
	{
	}
}
