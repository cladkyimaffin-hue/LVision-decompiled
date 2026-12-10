using System.ComponentModel;

namespace Mantis.LVision.Interfaces;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class Paging
{
	public int Skip;

	[Description("Page size")]
	public int Size { get; set; }

	[Description("Default order by clause for paging")]
	public string OrderBy { get; set; }

	[Description("Command timeout in seconds")]
	public int Timeout { get; set; }

	[Description("Enable or disable paging")]
	public bool Enabled { get; set; }

	[Browsable(false)]
	public bool EnabledByUser { get; set; }
}
