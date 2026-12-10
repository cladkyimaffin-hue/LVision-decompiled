using System;
using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class ConvertItemUnit
{
	private enum enmConversion
	{
		UNIT,
		ITEM_UNIT
	}

	public static double Calc(ILVisionForm frm, int productID, int A_ID, int B_ID, double A_Qty, int A_dimCode = 0, int B_dimCode = 0)
	{
		return CalcEx(frm, productID, A_ID, B_ID, A_Qty, A_dimCode, B_dimCode);
	}

	public static double CalcEx(ILVisionForm frm, int productID, int A_ID, int B_ID, double A_Qty, int A_dimCode = 0, int B_dimCode = 0, DataSet dsUnit = null, bool allowNegatives = false)
	{
		DataSet ds = null;
		decimal num = 0m;
		bool bUseInverted = false;
		enmConversion enmConversion2 = ((productID != 0) ? enmConversion.ITEM_UNIT : enmConversion.UNIT);
		if ((A_ID <= 0) | (B_ID <= 0))
		{
			return 0.0;
		}
		if (!allowNegatives && A_Qty <= 0.0)
		{
			return 0.0;
		}
		if (A_ID == B_ID)
		{
			return Math.Round(A_Qty * 1.0, 6);
		}
		num = new decimal(CommonCalc(frm, enmConversion2, productID, A_ID, B_ID, A_dimCode, B_dimCode, ref ds, dsUnit));
		if (enmConversion2 == enmConversion.ITEM_UNIT && decimal.Compare(num, 0m) == 0)
		{
			bUseInverted = true;
			num = new decimal(CalcToItemUnit(frm, productID, ds, A_ID, B_ID, ref bUseInverted));
		}
		if (bUseInverted)
		{
			return Math.Round(A_Qty / Convert.ToDouble(num), 6);
		}
		return Math.Round(A_Qty * Convert.ToDouble(num), 6);
	}

	private static double CommonCalc(ILVisionForm frm, enmConversion eCall, int productID, int A_ID, int B_ID, int A_dimCode, int B_dimCode, ref DataSet ds, DataSet dsUnit = null)
	{
		if (eCall == enmConversion.UNIT)
		{
			if (dsUnit == null)
			{
				wsUnit wsUnit2 = new wsUnit();
				ds = wsUnit2.OpenUnit(Conversions.ToString(A_ID) + "," + Conversions.ToString(B_ID), frm);
			}
			else
			{
				ds = dsUnit.Clone();
				ds.Merge(dsUnit.Tables[0].Select("unt_ID = " + Conversions.ToString(A_ID)));
				ds.Merge(dsUnit.Tables[0].Select("unt_ID = " + Conversions.ToString(B_ID)));
			}
		}
		else
		{
			WsProduct wsProduct = new WsProduct();
			ds = wsProduct.OpenItemUnit(productID, frm);
		}
		if (ds.Tables[0] == null)
		{
			return 0.0;
		}
		if (ds.Tables[0].Rows.Count == 0)
		{
			return 0.0;
		}
		DataRow dataRow = ds.Tables[0].Rows.Find(A_ID);
		DataRow dataRow2 = ds.Tables[0].Rows.Find(B_ID);
		if (dataRow == null)
		{
			return 0.0;
		}
		if (dataRow2 == null)
		{
			return 0.0;
		}
		if (A_dimCode == 0)
		{
			A_dimCode = Conversions.ToInteger(dataRow["dim_Code"]);
		}
		if (B_dimCode == 0)
		{
			B_dimCode = Conversions.ToInteger(dataRow2["dim_Code"]);
		}
		if ((A_dimCode <= 0) | (B_dimCode <= 0))
		{
			return 0.0;
		}
		if (A_dimCode == B_dimCode && A_dimCode != Constants.DIM_DISCRETE)
		{
			return GetConv(eCall, dataRow, dataRow2);
		}
		return 0.0;
	}

	private static double GetConv(enmConversion eCall, DataRow A_row, DataRow B_row)
	{
		string fldConversion = null;
		string fldConvExponent = null;
		switch (eCall)
		{
		case enmConversion.UNIT:
			fldConversion = "unt_Conversion";
			fldConvExponent = "unt_ConvExponent";
			break;
		case enmConversion.ITEM_UNIT:
			fldConversion = "itu_UnitConversion";
			fldConvExponent = "itu_UnitConvExponent";
			break;
		}
		decimal d = new decimal(ConversionTools.GetConversion(A_row, fldConversion, fldConvExponent));
		decimal d2 = new decimal(ConversionTools.GetConversion(B_row, fldConversion, fldConvExponent));
		return Convert.ToDouble(Math.Round(decimal.Divide(d, d2), 6));
	}

	private static double CalcToItemUnit(ILVisionForm frm, int productID, DataSet dsItemUnit, int A_ItemUnitID, int B_ItemUnitID, [Optional][DefaultParameterValue(false)] ref bool bUseInverted)
	{
		decimal num = 0m;
		DataRow dataRow = dsItemUnit.Tables[0].Rows.Find(A_ItemUnitID);
		DataRow dataRow2 = dsItemUnit.Tables[0].Rows.Find(B_ItemUnitID);
		if (dataRow == null)
		{
			return 0.0;
		}
		if (dataRow2 == null)
		{
			return 0.0;
		}
		WsProduct wsProduct = new WsProduct();
		DataSet dsItemUnitConv = wsProduct.OpenItemUnitConversion(productID, frm);
		num = new decimal(GetItemUnitConversion(dsItemUnitConv, Conversions.ToInteger(dataRow["itu_UnitID"]), Conversions.ToInteger(dataRow2["itu_UnitID"]), bOpposite: true, ref bUseInverted));
		if (decimal.Compare(num, 0m) == 0)
		{
			num = new decimal(GetConversionToDimensions(frm, dsItemUnit, dsItemUnitConv, A_ItemUnitID, B_ItemUnitID));
		}
		return Convert.ToDouble(num);
	}

	private static double GetConversionToDimensions(ILVisionForm frm, DataSet dsItemUnit, DataSet dsItemUnitConv, int A_itemUnitID, int B_itemUnitID)
	{
		DataRow rowItemUnit = dsItemUnit.Tables[0].Rows.Find(A_itemUnitID);
		DataRow rowItemUnit2 = dsItemUnit.Tables[0].Rows.Find(B_itemUnitID);
		DataRow dataRow = DataRowTools.FindRowInt(dsItemUnit, "itu_ConsumerUnitLED", 1);
		int num = Conversions.ToInteger(dataRow["itu_ID"]);
		decimal d;
		bool bIsItemCUnit = default;
		if (A_itemUnitID == num)
		{
			d = 1m;
			bIsItemCUnit = true;
		}
		else
		{
			d = new decimal(GetConversionInDimension(dsItemUnitConv, ref rowItemUnit, dataRow, ref bIsItemCUnit));
			if (decimal.Compare(d, 0m) == 0)
			{
				return 0.0;
			}
		}
		decimal num2;
		bool bIsItemCUnit2 = default;
		if (B_itemUnitID == num)
		{
			num2 = 1m;
			bIsItemCUnit2 = true;
		}
		else
		{
			num2 = new decimal(GetConversionInDimension(dsItemUnitConv, ref rowItemUnit2, dataRow, ref bIsItemCUnit2));
			if (decimal.Compare(num2, 0m) == 0)
			{
				return 0.0;
			}
		}
		decimal d2;
		decimal num5;
		if (Operators.CompareString(rowItemUnit["dim_Code"].ToString(), rowItemUnit2["dim_Code"].ToString(), TextCompare: false) == 0)
		{
			int num3;
			if (!bIsItemCUnit)
			{
				num3 = Conversions.ToInteger(rowItemUnit["dim_BaseUnitID"]);
				d2 = 1m;
			}
			else
			{
				num3 = Conversions.ToInteger(rowItemUnit["itu_UnitID"]);
				d2 = new decimal(ConversionTools.GetConversion(rowItemUnit, "itu_UnitConversion", "itu_UnitConvExponent"));
			}
			int num4;
			if (!bIsItemCUnit2)
			{
				num4 = Conversions.ToInteger(rowItemUnit2["dim_BaseUnitID"]);
				num5 = 1m;
			}
			else
			{
				num4 = Conversions.ToInteger(rowItemUnit2["itu_UnitID"]);
				num5 = new decimal(ConversionTools.GetConversion(rowItemUnit2, "itu_UnitConversion", "itu_UnitConvExponent"));
				if (decimal.Compare(num5, 0m) == 0)
				{
					return 0.0;
				}
			}
			if (num3 == num4)
			{
				d2 = 1m;
				num5 = 1m;
			}
		}
		else
		{
			if (bIsItemCUnit)
			{
				d2 = 1m;
			}
			else
			{
				d2 = new decimal(GetConversionToCU(frm, dsItemUnitConv, rowItemUnit, dataRow));
				if (decimal.Compare(d2, 0m) == 0)
				{
					return 0.0;
				}
			}
			if (bIsItemCUnit2)
			{
				num5 = 1m;
			}
			else
			{
				num5 = new decimal(GetConversionToCU(frm, dsItemUnitConv, rowItemUnit2, dataRow));
				if (decimal.Compare(num5, 0m) == 0)
				{
					return 0.0;
				}
			}
		}
		return Convert.ToDouble(decimal.Multiply(decimal.Divide(d, num2), decimal.Divide(d2, num5)));
	}

	private static double GetConversionInDimension(DataSet dsItemUnitConv, ref DataRow rowItemUnit, DataRow rowItemCUnit, ref bool bIsItemCUnit)
	{
		decimal num = 0m;
		if (Conversions.ToInteger(rowItemUnit["dim_Code"]) != Constants.DIM_DISCRETE)
		{
			num = new decimal(ConversionTools.GetConversion(rowItemUnit, "itu_UnitConversion", "itu_UnitConvExponent"));
		}
		else
		{
			int convUnitID = Conversions.ToInteger(rowItemUnit["itu_UnitID"]);
			int refUnitID = Conversions.ToInteger(rowItemCUnit["itu_UnitID"]);
			bool bUseInverted = false;
			num = new decimal(GetItemUnitConversion(dsItemUnitConv, convUnitID, refUnitID, bOpposite: true, ref bUseInverted));
			if (decimal.Compare(num, 0m) > 0)
			{
				rowItemUnit = rowItemCUnit;
				bIsItemCUnit = true;
			}
			else
			{
				num = new decimal(ConversionTools.GetConversion(rowItemUnit, "itu_UnitConversion", "itu_UnitConvExponent"));
			}
		}
		return Convert.ToDouble(num);
	}

	private static double GetConversionToCU(ILVisionForm frm, DataSet dsItemUnitConv, DataRow rowItemUnit, DataRow rowItemCUnit)
	{
		decimal num = 0m;
		int convUnitID = Conversions.ToInteger(rowItemUnit["dim_BaseUnitID"]);
		int refUnitID = Conversions.ToInteger(rowItemCUnit["itu_UnitID"]);
		bool bUseInverted = false;
		num = new decimal(GetItemUnitConversion(dsItemUnitConv, convUnitID, refUnitID, bOpposite: true, ref bUseInverted));
		if (decimal.Compare(num, 0m) == 0)
		{
			num = new decimal(GetUnitConversion(frm, Conversions.ToInteger(rowItemUnit["itu_UnitID"]), Conversions.ToInteger(rowItemCUnit["itu_UnitID"])));
			if (decimal.Compare(num, 0m) == 0)
			{
				num = new decimal(GetUnitConversion(frm, Conversions.ToInteger(rowItemCUnit["itu_UnitID"]), Conversions.ToInteger(rowItemUnit["itu_UnitID"]), bOpposite: true));
			}
		}
		return Convert.ToDouble(num);
	}

	private static double GetItemUnitConversion(DataSet dsItemUnitConv, int convUnitID, int refUnitID, [Optional][DefaultParameterValue(false)] bool bOpposite, [Optional][DefaultParameterValue(false)] ref bool bUseInverted)
	{
		decimal num = 0m;
		decimal num2 = 0m;
		bool flag = bUseInverted;
		bUseInverted = false;
		foreach (DataRow row in dsItemUnitConv.Tables[0].Rows)
		{
			if (Conversions.ToInteger(row["iuc_ConvertedUnitID"]) == convUnitID && Conversions.ToInteger(row["iuc_ReferenceUnitID"]) == refUnitID)
			{
				num = new decimal(ConversionTools.GetConversion(row, "iuc_Conversion", "iuc_ConvExponent", bAvoidZero: false));
				break;
			}
			if (!bOpposite || Conversions.ToInteger(row["iuc_ConvertedUnitID"]) != refUnitID || Conversions.ToInteger(row["iuc_ReferenceUnitID"]) != convUnitID)
			{
				continue;
			}
			num = new decimal(ConversionTools.GetConversion(row, "iuc_Conversion", "iuc_ConvExponent", bAvoidZero: false));
			if (decimal.Compare(num, 0m) > 0)
			{
				num2 = decimal.Divide(1m, num);
				if (flag && decimal.Compare(num, decimal.Divide(1m, num2)) != 0)
				{
					bUseInverted = true;
				}
				else
				{
					num = num2;
				}
			}
			break;
		}
		return Convert.ToDouble(num);
	}

	private static double GetUnitConversion(ILVisionForm frm, int convUnitID, int refUnitID, bool bOpposite = false)
	{
		decimal num = 0m;
		wsUnit wsUnit2 = new wsUnit();
		DataSet ds = wsUnit2.OpenUnitConversion(convUnitID, frm);
		DataRow r = DataRowTools.FindRowInt(ds, "ucv_ReferenceUnitID", refUnitID);
		num = new decimal(ConversionTools.GetConversion(r, "ucv_Conversion", "ucv_ConvExponent", bAvoidZero: false));
		if (bOpposite && decimal.Compare(num, 0m) > 0)
		{
			num = decimal.Divide(1m, num);
		}
		return Convert.ToDouble(num);
	}
}
