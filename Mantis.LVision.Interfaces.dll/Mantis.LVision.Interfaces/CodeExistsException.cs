using System;

namespace Mantis.LVision.Interfaces;

public class CodeExistsException : Exception
{
	public CodeExistsException(string WarningText)
		: base(WarningText)
	{
	}
}
