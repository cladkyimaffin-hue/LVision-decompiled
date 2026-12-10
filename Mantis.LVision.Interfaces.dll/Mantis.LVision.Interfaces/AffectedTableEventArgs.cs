using System.Data;
using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

public class AffectedTableEventArgs
{
	public IDbConnection Connection;

	public IDbTransaction Transaction;

	[DebuggerStepThrough]
	public AffectedTableEventArgs(IDbConnection con, IDbTransaction trans)
	{
		Connection = con;
		Transaction = trans;
	}

	public AffectedTableEventArgs()
	{
	}
}
