namespace Mantis.LVision.Interfaces;

public class Location_LocProdStockAttrViolation : FatalExeption
{
	public Location_LocProdStockAttrViolation(string WarningText)
		: base(WarningText)
	{
	}
}
