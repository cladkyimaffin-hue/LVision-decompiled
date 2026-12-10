namespace Mantis.LVision.Common;

public struct CAttributesValues
{
	public string AttributeName;

	public string AttributeCode;

	public string AttributeValue;

	public int AttributeID;

	public CAttributesValues(string Name, string Code, string Value)
	{
		this = default;
		AttributeName = Name;
		AttributeCode = Code;
		AttributeValue = Value;
	}
}
