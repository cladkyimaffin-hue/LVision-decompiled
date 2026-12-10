using System.ComponentModel;
using System.Globalization;

namespace LVMain;

public class RFClientSettings
{
	[Description("Enter the Mantis RF server IP or computer name")]
	[Category("Connection")]
	public string Host { get; set; }

	[Description("Enter the Mantis RF server port number for (TcpExtendedPort)")]
	[Category("Connection")]
	public int Port { get; set; }

	[Description("True for autoconnect using specified AutoLogin values")]
	[Category("Connection")]
	public bool? AutoConnect { get; set; }

	[Description("Automatic login username")]
	[Category("AutoLogin")]
	public string UserName { get; set; }

	[Description("Automatic login user password")]
	[Category("AutoLogin")]
	public string Password { get; set; }

	[Description("Automatic login clark code")]
	[Category("AutoLogin")]
	public string Clark { get; set; }

	[Description("Automatic login depositor code")]
	[Category("AutoLogin")]
	public string Depositor { get; set; }

	[Description("Automatic login logistic site code")]
	[Category("AutoLogin")]
	public string LogisticSite { get; set; }

	[Description("Size of font used in mobile application")]
	[Category("FontSize")]
	public decimal? FontSize { get; set; }

	[Description("Display language of mobile application")]
	[Category("Language")]
	public string DisplayLanguage { get; set; }

	[Description("Enable text to speach engine (experimental)")]
	[Category("Text to speach")]
	public bool? EnableTTS { get; set; }

	[Description("Text to speach language (experimental)")]
	[Category("Text to speach")]
	public string TSSLanguage { get; set; }

	public override string ToString()
	{
		string text = $"{{'Host':'{Host}','Port':{Port.ToString()}[0]}}";
		if (AutoConnect.HasValue)
		{
			text = text.Replace("[0]", $",'AutoConnect':{AutoConnect.Value.ToString().ToLowerInvariant()}[0]");
		}
		if (EnableTTS.HasValue)
		{
			text = text.Replace("[0]", $",'EnableTTS':{EnableTTS.Value.ToString().ToLowerInvariant()}[0]");
		}
		if (!string.IsNullOrEmpty(DisplayLanguage))
		{
			text = text.Replace("[0]", $",'DisplayLanguage':{DisplayLanguage}[0]");
		}
		if (!string.IsNullOrEmpty(TSSLanguage))
		{
			text = text.Replace("[0]", $",'TSSLanguage':{TSSLanguage}[0]");
		}
		if (!string.IsNullOrEmpty(UserName))
		{
			text = text.Replace("[0]", $",'UserName':{UserName}[0]");
		}
		if (!string.IsNullOrEmpty(Password))
		{
			text = text.Replace("[0]", $",'Password':{Password}[0]");
		}
		if (!string.IsNullOrEmpty(Clark))
		{
			text = text.Replace("[0]", $",'Clark':{Clark}[0]");
		}
		if (!string.IsNullOrEmpty(Depositor))
		{
			text = text.Replace("[0]", $",'Depositor':{Depositor}[0]");
		}
		if (!string.IsNullOrEmpty(LogisticSite))
		{
			text = text.Replace("[0]", $",'LogisticSite':{LogisticSite}[0]");
		}
		if (FontSize.HasValue)
		{
			text = text.Replace("[0]", string.Format(",'FontSize':{0}[0]", string.Format(CultureInfo.InvariantCulture, "{0}", FontSize)));
		}
		return text.Replace("[0]", "");
	}
}
