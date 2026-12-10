using System;

namespace Mantis.LVision.Interfaces;

public class SQLExecutedEventArgs : EventArgs
{
	public string SQL { get; set; }

	public DateTime Time { get; set; }

	public TimeSpan Duration { get; set; }
}
