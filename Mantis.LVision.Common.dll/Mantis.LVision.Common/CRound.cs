using System;

namespace Mantis.LVision.Common;

public class CRound
{
	public enum enmRound
	{
		ToClosest,
		Up,
		Down,
		ToClosestNonZero
	}

	public static decimal RoundQty(decimal qty, enmRound eRound = enmRound.ToClosest, int digits = 0)
	{
		decimal result;
		switch (eRound)
		{
		case enmRound.Up:
		{
			decimal num = new decimal(Math.Round(Convert.ToDouble(qty) * Math.Pow(10.0, digits), 6));
			result = new decimal(Math.Round(Convert.ToDouble(Math.Ceiling(num)) / Math.Pow(10.0, digits), 6));
			break;
		}
		case enmRound.Down:
		{
			decimal num = new decimal(Math.Round(Convert.ToDouble(qty) * Math.Pow(10.0, digits), 6));
			result = new decimal(Math.Round(Convert.ToDouble(Math.Floor(num)) / Math.Pow(10.0, digits), 6));
			break;
		}
		case enmRound.ToClosestNonZero:
		{
			decimal num = Math.Round(qty, digits);
			if (decimal.Compare(num, 0m) == 0)
			{
				return 1m;
			}
			return num;
		}
		default:
			return Math.Round(qty, digits);
		}
		return result;
	}
}
