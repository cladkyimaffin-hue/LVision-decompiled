using System;

namespace Mantis.LVision.Common;

public static class CRound
{
	public static decimal Round(decimal value, int decimals)
	{
		return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
	}

	public static double Round(double value, int decimals)
	{
		return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
	}
}
