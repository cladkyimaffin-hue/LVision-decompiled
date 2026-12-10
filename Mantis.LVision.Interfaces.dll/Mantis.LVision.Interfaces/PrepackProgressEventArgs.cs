using System.Threading;

namespace Mantis.LVision.Interfaces;

public class PrepackProgressEventArgs
{
	public bool Cancel;

	public int Max;

	public int Count;

	public CancellationTokenSource Token;
}
