using System;

namespace Mantis.LVision.Interfaces;

public class WarningExeption : Exception
{
	public WarningExeption(string WarningText)
		: base(WarningText)
	{
	}
}
