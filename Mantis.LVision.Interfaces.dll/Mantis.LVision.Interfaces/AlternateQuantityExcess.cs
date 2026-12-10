using System;

namespace Mantis.LVision.Interfaces;

public class AlternateQuantityExcess : Exception
{
	public AlternateQuantityExcess(string WarningText)
		: base(WarningText)
	{
	}
}
