namespace Mantis.LVision.Interfaces;

public class Stock_NotFoundException : FatalExeption
{
	public Stock_NotFoundException(string WarningText)
		: base(WarningText)
	{
	}
}
