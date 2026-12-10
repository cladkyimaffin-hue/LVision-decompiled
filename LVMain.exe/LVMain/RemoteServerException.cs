using System;

namespace LVMain;

public class RemoteServerException : Exception
{
	public RemoteServerException(string msg, Exception inner)
		: base(msg, inner)
	{
	}
}
