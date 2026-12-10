using System.ComponentModel;

namespace LVMain;

public class LVPoDSettings
{
	[Description("Enter the LVPoD server IP Or computer name")]
	[Category("Connection")]
	public string Host { get; set; }

	[Description("Enter the LVPoD server port")]
	[Category("Connection")]
	public int Port { get; set; }

	[Description("Enter the LVPoD service path")]
	[Category("Connection")]
	public string Service { get; set; }

	[Description("Display language Of mobile application, If empty device's language will be used")]
	[Category("Languages")]
	public string ForcedCulture { get; set; }

	public override string ToString()
	{
		string text = $"{{'Host':'{Host}','Port':{Port.ToString()},'Service':'{Service}'[0]}}";
		if (!string.IsNullOrEmpty(ForcedCulture))
		{
			text = text.Replace("[0]", $",'ForcedCulture':'{ForcedCulture}'[0]");
		}
		return text.Replace("[0]", "");
	}
}
