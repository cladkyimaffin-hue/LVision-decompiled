using System.Data;
using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class AfterCommitEventArgs
{
	public IDbConnection Connection;

	[DebuggerStepThrough]
	public AfterCommitEventArgs(IDbConnection con)
	{
		Connection = con;
	}

	public AfterCommitEventArgs()
	{
	}
}
