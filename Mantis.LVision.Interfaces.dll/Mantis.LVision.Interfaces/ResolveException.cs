using System;

namespace Mantis.LVision.Interfaces;

public class ResolveException : Exception
{
	public ResolveException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
