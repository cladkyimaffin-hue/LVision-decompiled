using System;

namespace LVMain;

public class EventArgsRemoteError : EventArgs
{
	public Exception InnerException;

	public EventArgsRemoteError(Exception ex)
	{
		InnerException = ex;
	}
}
