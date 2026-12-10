namespace Mantis.LVision.Interfaces;

public class Location_LocStockAttrCoexistViolation : FatalExeption
{
	public Location_LocStockAttrCoexistViolation(string WarningText)
		: base(WarningText)
	{
	}
}
