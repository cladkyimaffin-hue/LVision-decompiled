namespace Mantis.LVision.Interfaces;

public class PickPolicyBreachException : WarningExeption
{
	public PickPolicyBreachException(string WarningText)
		: base(WarningText)
	{
	}
}
