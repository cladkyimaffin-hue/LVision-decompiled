namespace Mantis.LVision.Interfaces;

public class Location_ProductAttributeValueRequired : FatalExeption
{
	public Location_ProductAttributeValueRequired(string WarningText)
		: base(WarningText)
	{
	}
}
