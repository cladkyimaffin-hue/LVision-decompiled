using System;
using System.Threading;

namespace Mantis.LVision.Interfaces;

public class LVisionStatistics
{
	private long _DBDuration;

	private long _DBTotalDuration;

	private int[] _logIds;

	public int Deadlocks { get; set; }

	public decimal GetDBDuration => Convert.ToDecimal(_DBDuration);

	public decimal GetTotalDBDuration => new decimal(_DBTotalDuration);

	public int[] LogIDs
	{
		get
		{
			return _logIds;
		}
		set
		{
			_logIds = value;
		}
	}

	public void ClearDBDuration()
	{
		_DBDuration = 0L;
	}

	public void IncementDBDuration(double d)
	{
		_DBDuration = Interlocked.Add(ref _DBDuration, Convert.ToInt64(d));
		_DBTotalDuration = Interlocked.Add(ref _DBTotalDuration, Convert.ToInt64(d));
	}
}
