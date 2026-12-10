using System;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class GenericException : Exception
{
	public object Info
	{
		get;
		[CompilerGenerated]
		set
		{
			field = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public GenericException(string message)
		: base(message)
	{
	}
}
