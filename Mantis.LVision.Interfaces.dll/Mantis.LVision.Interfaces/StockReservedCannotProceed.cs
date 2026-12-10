namespace Mantis.LVision.Interfaces;

public class StockReservedCannotProceed : FatalExeption
{
	public StockReservedCannotProceed(string WarningText)
		: base(WarningText)
	{
	}
}
