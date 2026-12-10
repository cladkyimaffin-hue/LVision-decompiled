namespace Mantis.LVision.Interfaces;

public class TransactionForbiddenByReserveReason : FatalExeption
{
	public TransactionForbiddenByReserveReason(string WarningText)
		: base(WarningText)
	{
	}
}
