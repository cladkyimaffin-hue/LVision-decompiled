using System;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class ConversionTools
{
	public static double GetConversion(int unitID, DataSet ds, string fldConversion, string fldConvExponent)
	{
		if (ds == null)
		{
			return 1.0;
		}
		return _GetConversion(ds.Tables[0].Rows.Find(unitID), fldConversion, fldConvExponent, bAvoidZero: true);
	}

	public static double GetConversion(DataRow r, string fldConversion, string fldConvExponent)
	{
		return _GetConversion(r, fldConversion, fldConvExponent, bAvoidZero: true);
	}

	public static double GetConversion(DataRow r, string fldConversion, string fldConvExponent, bool bAvoidZero)
	{
		return _GetConversion(r, fldConversion, fldConvExponent, bAvoidZero);
	}

	private static double _GetConversion(DataRow r, string fldConversion, string fldConvExponent, bool bAvoidZero)
	{
		double num = 0.0;
		if (r != null && !r.IsNull(fldConversion) && !r.IsNull(fldConvExponent))
		{
			num = Math.Round(Convert.ToDouble(Conversions.ToDecimal(r[fldConversion])) * Math.Pow(10.0, Convert.ToDouble(Conversions.ToDecimal(r[fldConvExponent]))), 6);
		}
		if (num <= 0.0)
		{
			if (bAvoidZero)
			{
				return 1.0;
			}
			return 0.0;
		}
		return num;
	}
}
