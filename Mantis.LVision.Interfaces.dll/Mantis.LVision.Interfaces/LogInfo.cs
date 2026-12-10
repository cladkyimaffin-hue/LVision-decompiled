namespace Mantis.LVision.Interfaces;

public class LogInfo
{
	public class Info
	{
		public string Tag;

		public string Val;

		public Info(string _FieldTag, string _FieldValue)
		{
			Tag = _FieldTag;
			Val = _FieldValue;
		}

		public Info()
		{
		}
	}

	public int LineNumber;

	public enmDetLog ReasonID;

	public string ErrorDescr;

	public string Warning;

	public Info[] InfosStep1;

	public Info[] InfosStep2;

	public LogInfo()
	{
		InfosStep1 = new Info[0];
		InfosStep2 = new Info[0];
	}
}
