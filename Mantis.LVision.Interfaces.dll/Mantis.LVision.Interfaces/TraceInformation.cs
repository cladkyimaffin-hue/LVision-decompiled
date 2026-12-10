using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class TraceInformation
{
	public List<string> Commands { get; }

	public bool? Enabled { get; set; }

	public TraceInformation()
	{
		Commands = new List<string>();
	}
}
