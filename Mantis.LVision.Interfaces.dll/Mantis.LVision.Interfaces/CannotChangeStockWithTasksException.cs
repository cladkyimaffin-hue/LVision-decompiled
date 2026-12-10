namespace Mantis.LVision.Interfaces;

public class CannotChangeStockWithTasksException : FatalExeption
{
	public CannotChangeStockWithTasksException(string WarningText)
		: base(WarningText)
	{
	}
}
