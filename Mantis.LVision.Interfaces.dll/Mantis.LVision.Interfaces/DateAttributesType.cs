using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class DateAttributesType
{
	public string Prefix;

	public List<int> IDs { get; set; }

	public DateAttributesType()
	{
		IDs = new List<int>();
	}
}
