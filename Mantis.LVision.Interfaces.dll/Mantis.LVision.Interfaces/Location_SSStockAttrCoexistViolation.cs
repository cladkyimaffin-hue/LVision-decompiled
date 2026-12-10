namespace Mantis.LVision.Interfaces;

public class Location_SSStockAttrCoexistViolation : FatalExeption
{
	public Location_SSStockAttrCoexistViolation(string WarningText)
		: base(WarningText)
	{
	}
}
