using System;

namespace Mantis.LVision.Interfaces;

public class FatalExeption : Exception
{
	public FatalExeption(string WarningText)
		: base(WarningText)
	{
	}
}
