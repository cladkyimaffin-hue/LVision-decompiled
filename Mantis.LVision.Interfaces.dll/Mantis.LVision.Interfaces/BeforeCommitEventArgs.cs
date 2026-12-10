using System.Data;
using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class BeforeCommitEventArgs
{
	public IDbTransaction Transaction;

	[DebuggerStepThrough]
	public BeforeCommitEventArgs(IDbTransaction trans)
	{
		Transaction = trans;
	}

	public BeforeCommitEventArgs()
	{
	}
}
