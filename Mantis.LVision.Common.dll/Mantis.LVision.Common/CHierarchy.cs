using System;
using System.Data;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CHierarchy
{
	public static void GetEmptyHierarchy(int pptID, ref CPackTypeHierarchy[] arrH, ILVisionForm frm)
	{
		if (arrH == null)
		{
			WsProduct wsProduct = new WsProduct();
			DataSet dataSet = wsProduct.OpenItemUnitInfo(pptID, frm);
			DataRow r = dataSet.Tables[0].Rows[0];
			_GetEmptyHierarchy(ref arrH, r);
		}
	}

	public static void GetHierarchy(int pptID, ref CPackTypeHierarchy[] arrH, ILVisionForm frm)
	{
		WsProduct wsProduct = new WsProduct();
		DataSet dataSet = wsProduct.OpenItemUnitInfo(pptID, frm);
		DataRow dataRow = dataSet.Tables[0].Rows[0];
		DataSet dataSet2 = wsProduct.OpenItemUnitHierarchyInfo(pptID, frm);
		checked
		{
			foreach (DataRow row in dataSet2.Tables[0].Rows)
			{
				int num = ((arrH != null) ? (Microsoft.VisualBasic.Information.UBound(arrH) + 1) : 0);
				arrH = (CPackTypeHierarchy[])Utils.CopyArray(arrH, new CPackTypeHierarchy[num + 1]);
				arrH[num] = new CPackTypeHierarchy();
				NewPackType(ref arrH[num], 0);
				arrH[num].ID[0] = pptID;
				arrH[num].Description[0] = dataRow["pkt_Description"].ToString();
				arrH[num].Code[0] = dataRow["pkt_Code"].ToString();
				arrH[num].PackTypeCode[0] = GetBasePackTypeCode(dataRow);
				arrH[num].Quantity[0] = 1.0;
				arrH[num].OriginalQuantity[0] = 1.0;
				FillPackType(ref arrH[num], 0, dataRow);
				NewPackType(ref arrH[num], 1);
				arrH[num].ID[1] = Conversions.ToInteger(row["pph_PPTChildID"]);
				arrH[num].Description[1] = row["pkt_Description"].ToString();
				arrH[num].Code[1] = row["pkt_Code"].ToString();
				arrH[num].PackTypeCode[1] = GetBasePackTypeCode(row);
				arrH[num].Quantity[1] = Convert.ToDouble(Conversions.ToDecimal(row["pph_Quantity"]));
				arrH[num].OriginalQuantity[1] = Convert.ToDouble(Conversions.ToDecimal(row["pph_Quantity"]));
				FillPackType(ref arrH[num], 1, row);
				_GetHierarchy(Conversions.ToInteger(row["pph_PPTChildID"]), ref arrH, num, frm);
			}
			if (arrH == null)
			{
				_GetEmptyHierarchy(ref arrH, dataRow);
			}
		}
	}

	public static void CheckPackTypes(int pptID1, int pptID2, string Type1, string Type2, ref int pptHierID, ref int pptHierInID, ILVisionForm frm)
	{
		if (Operators.CompareString(Type1, Type2, TextCompare: false) == 0)
		{
			if (Operators.CompareString(Type1, Constants.BASE_TYPE_MA, TextCompare: false) == 0 && Operators.CompareString(Type2, Constants.BASE_TYPE_MA, TextCompare: false) == 0)
			{
				if (pptID1 == pptID2)
				{
					pptHierID = pptID1;
					pptHierInID = pptID1;
				}
				else
				{
					pptHierID = 0;
					pptHierInID = 0;
				}
			}
			else if (Operators.CompareString(Type1, Constants.BASE_TYPE_ES, TextCompare: false) == 0 && Operators.CompareString(Type2, Constants.BASE_TYPE_ES, TextCompare: false) == 0)
			{
				if (pptID1 == pptID2)
				{
					pptHierID = pptID1;
					pptHierInID = pptID1;
				}
				else if (GetHierarchyOrder(pptID1, pptID2, frm))
				{
					pptHierID = pptID1;
					pptHierInID = pptID2;
				}
				else
				{
					pptHierID = pptID2;
					pptHierInID = pptID1;
				}
			}
			else
			{
				pptHierID = pptID1;
				pptHierInID = pptID1;
			}
		}
		else if (Operators.CompareString(Type1, Type2, TextCompare: false) < 0)
		{
			pptHierID = pptID1;
			pptHierInID = pptID2;
		}
		else
		{
			pptHierID = pptID2;
			pptHierInID = pptID1;
		}
	}

	public static CPackTypeHierarchy[] GetAssociatedPaths(int pptID, CPackTypeHierarchy[] arrH)
	{
		CPackTypeHierarchy[] array = null;
		checked
		{
			if (arrH != null)
			{
				int num = arrH.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					bool flag = false;
					int num2 = arrH[i].ID.Length - 1;
					for (int j = 0; j <= num2; j++)
					{
						if (arrH[i].ID[j] == pptID)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						if (array == null)
						{
							array = new CPackTypeHierarchy[1]
							{
								new CPackTypeHierarchy()
							};
						}
						else
						{
							array = (CPackTypeHierarchy[])Utils.CopyArray(array, new CPackTypeHierarchy[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1]);
							array[Microsoft.VisualBasic.Information.UBound(array)] = new CPackTypeHierarchy();
						}
						array[Microsoft.VisualBasic.Information.UBound(array)] = arrH[i];
					}
				}
			}
			return array;
		}
	}

	public static bool GetHierarchyOrder(int pptID1, int pptID2, ILVisionForm frm)
	{
		WsProduct wsProduct = new WsProduct();
		DataSet dataSet = wsProduct.OpenItemUnitHierarchyInfo(pptID1, frm);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			if (!row.IsNull("pph_PPTChildID"))
			{
				if (Conversions.ToInteger(row["pph_PPTChildID"]) == pptID2)
				{
					return true;
				}
				if (GetHierarchyOrder(Conversions.ToInteger(row["pph_PPTChildID"]), pptID2, frm))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void NewPackType(ref CPackTypeHierarchy xItem, int idx2)
	{
		ref int[] iD = ref xItem.ID;
		checked
		{
			iD = (int[])Utils.CopyArray(iD, new int[idx2 + 1]);
			ref string[] description = ref xItem.Description;
			description = (string[])Utils.CopyArray(description, new string[idx2 + 1]);
			ref string[] code = ref xItem.Code;
			code = (string[])Utils.CopyArray(code, new string[idx2 + 1]);
			ref Dimension[] dimensionCode = ref xItem.DimensionCode;
			dimensionCode = (Dimension[])Utils.CopyArray(dimensionCode, new Dimension[idx2 + 1]);
			ref bool[] alternateStockUnitLED = ref xItem.AlternateStockUnitLED;
			alternateStockUnitLED = (bool[])Utils.CopyArray(alternateStockUnitLED, new bool[idx2 + 1]);
			ref UseLevel[] useLevelCode = ref xItem.UseLevelCode;
			useLevelCode = (UseLevel[])Utils.CopyArray(useLevelCode, new UseLevel[idx2 + 1]);
			ref double[] quantity = ref xItem.Quantity;
			quantity = (double[])Utils.CopyArray(quantity, new double[idx2 + 1]);
			ref double[] originalQuantity = ref xItem.OriginalQuantity;
			originalQuantity = (double[])Utils.CopyArray(originalQuantity, new double[idx2 + 1]);
			ref string[] packTypeCode = ref xItem.PackTypeCode;
			packTypeCode = (string[])Utils.CopyArray(packTypeCode, new string[idx2 + 1]);
			ref double[] netWeight = ref xItem.NetWeight;
			netWeight = (double[])Utils.CopyArray(netWeight, new double[idx2 + 1]);
			ref int[] lengthUnitID = ref xItem.LengthUnitID;
			lengthUnitID = (int[])Utils.CopyArray(lengthUnitID, new int[idx2 + 1]);
			ref int[] volumeUnitID = ref xItem.VolumeUnitID;
			volumeUnitID = (int[])Utils.CopyArray(volumeUnitID, new int[idx2 + 1]);
			ref int[] weightUnitID = ref xItem.WeightUnitID;
			weightUnitID = (int[])Utils.CopyArray(weightUnitID, new int[idx2 + 1]);
			ref double[] deadWeight = ref xItem.DeadWeight;
			deadWeight = (double[])Utils.CopyArray(deadWeight, new double[idx2 + 1]);
			ref double[] volume = ref xItem.Volume;
			volume = (double[])Utils.CopyArray(volume, new double[idx2 + 1]);
			ref double[] weightConversion = ref xItem.WeightConversion;
			weightConversion = (double[])Utils.CopyArray(weightConversion, new double[idx2 + 1]);
			ref int[] rounding = ref xItem.Rounding;
			rounding = (int[])Utils.CopyArray(rounding, new int[idx2 + 1]);
			ref double[] volumeConversion = ref xItem.VolumeConversion;
			volumeConversion = (double[])Utils.CopyArray(volumeConversion, new double[idx2 + 1]);
			ref double[] length = ref xItem.Length;
			length = (double[])Utils.CopyArray(length, new double[idx2 + 1]);
			ref double[] width = ref xItem.Width;
			width = (double[])Utils.CopyArray(width, new double[idx2 + 1]);
			ref double[] height = ref xItem.Height;
			height = (double[])Utils.CopyArray(height, new double[idx2 + 1]);
			ref bool[] emptyDimensionsLED = ref xItem.EmptyDimensionsLED;
			emptyDimensionsLED = (bool[])Utils.CopyArray(emptyDimensionsLED, new bool[idx2 + 1]);
			ref bool[] minReceivingLED = ref xItem.MinReceivingLED;
			minReceivingLED = (bool[])Utils.CopyArray(minReceivingLED, new bool[idx2 + 1]);
			ref bool[] consumerLED = ref xItem.ConsumerLED;
			consumerLED = (bool[])Utils.CopyArray(consumerLED, new bool[idx2 + 1]);
			ref bool[] containerLED = ref xItem.ContainerLED;
			containerLED = (bool[])Utils.CopyArray(containerLED, new bool[idx2 + 1]);
			ref bool[] variableDeadWeightLED = ref xItem.VariableDeadWeightLED;
			variableDeadWeightLED = (bool[])Utils.CopyArray(variableDeadWeightLED, new bool[idx2 + 1]);
		}
	}

	private static void _GetEmptyHierarchy(ref CPackTypeHierarchy[] arrH, DataRow r)
	{
		arrH = new CPackTypeHierarchy[1];
		arrH[0] = new CPackTypeHierarchy();
		NewPackType(ref arrH[0], 0);
		arrH[0].ID[0] = Conversions.ToInteger(r["ppt_ID"]);
		arrH[0].Description[0] = r["pkt_Description"].ToString();
		arrH[0].Code[0] = r["pkt_Code"].ToString();
		arrH[0].PackTypeCode[0] = GetBasePackTypeCode(r);
		arrH[0].Quantity[0] = 1.0;
		arrH[0].OriginalQuantity[0] = 1.0;
		FillPackType(ref arrH[0], 0, r);
	}

	private static void _GetHierarchy(int pptID, ref CPackTypeHierarchy[] arrH, int idx, ILVisionForm frm)
	{
		WsProduct wsProduct = new WsProduct();
		DataSet dataSet = wsProduct.OpenItemUnitHierarchyInfo(pptID, frm);
		int num = 0;
		CPackTypeHierarchy cPackTypeHierarchy = arrH[idx].Copy();
		checked
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (num != 0)
				{
					idx = Microsoft.VisualBasic.Information.UBound(arrH) + 1;
					arrH = (CPackTypeHierarchy[])Utils.CopyArray(arrH, new CPackTypeHierarchy[idx + 1]);
					arrH[idx] = new CPackTypeHierarchy();
					arrH[idx] = cPackTypeHierarchy.Copy();
				}
				int num2 = Microsoft.VisualBasic.Information.UBound(arrH[idx].ID) + 1;
				NewPackType(ref arrH[idx], num2);
				arrH[idx].ID[num2] = Conversions.ToInteger(row["pph_PPTChildID"]);
				arrH[idx].Description[num2] = row["pkt_Description"].ToString();
				arrH[idx].Code[num2] = row["pkt_Code"].ToString();
				arrH[idx].PackTypeCode[num2] = GetBasePackTypeCode(row);
				arrH[idx].Quantity[num2] = Convert.ToDouble(Conversions.ToDecimal(row["pph_Quantity"]));
				arrH[idx].OriginalQuantity[num2] = Convert.ToDouble(Conversions.ToDecimal(row["pph_Quantity"]));
				FillPackType(ref arrH[idx], num2, row);
				_GetHierarchy(Conversions.ToInteger(row["pph_PPTChildID"]), ref arrH, idx, frm);
				num++;
			}
		}
	}

	private static void FillPackType(ref CPackTypeHierarchy xItem, int idx2, DataRow r)
	{
		double num = 0.0;
		if (!r.IsNull("ppt_NetWeight"))
		{
			xItem.NetWeight[idx2] = Convert.ToDouble(Conversions.ToDecimal(r["ppt_NetWeight"]));
		}
		else
		{
			xItem.NetWeight[idx2] = 0.0;
		}
		if (r.Table.Columns.Contains("ipt_LengthUnitID") && !r.IsNull("ipt_LengthUnitID"))
		{
			xItem.LengthUnitID[idx2] = Conversions.ToInteger(r["ipt_LengthUnitID"]);
		}
		else
		{
			xItem.LengthUnitID[idx2] = 0;
		}
		if (r.Table.Columns.Contains("ipt_WeightUnitID") && !r.IsNull("ipt_WeightUnitID"))
		{
			xItem.WeightUnitID[idx2] = Conversions.ToInteger(r["ipt_WeightUnitID"]);
		}
		else
		{
			xItem.WeightUnitID[idx2] = 0;
		}
		if (r.Table.Columns.Contains("ipt_VolumeUnitID") && !r.IsNull("ipt_VolumeUnitID"))
		{
			xItem.VolumeUnitID[idx2] = Conversions.ToInteger(r["ipt_VolumeUnitID"]);
		}
		else
		{
			xItem.VolumeUnitID[idx2] = 0;
		}
		if (!r.IsNull("ppt_DeadWeight"))
		{
			xItem.DeadWeight[idx2] = Convert.ToDouble(Conversions.ToDecimal(r["ppt_DeadWeight"]));
		}
		else
		{
			xItem.DeadWeight[idx2] = 0.0;
		}
		if (!r.IsNull("ppt_Volume"))
		{
			xItem.Volume[idx2] = Convert.ToDouble(Conversions.ToDecimal(r["ppt_Volume"]));
		}
		else
		{
			xItem.Volume[idx2] = 0.0;
		}
		num = ConversionTools.GetConversion(r, "umd_Conversion", "umd_ConvExponent");
		xItem.WeightConversion[idx2] = ConversionTools.GetConversion(r, "umw_Conversion", "umw_ConvExponent");
		xItem.VolumeConversion[idx2] = ConversionTools.GetConversion(r, "umv_Conversion", "umv_ConvExponent");
		if (!r.IsNull("pkt_Rounding"))
		{
			xItem.Rounding[idx2] = Conversions.ToInteger(r["pkt_Rounding"]);
		}
		else
		{
			xItem.Rounding[idx2] = 0;
		}
		if (!r.IsNull("ppt_Length"))
		{
			xItem.Length[idx2] = Math.Round(Convert.ToDouble(Conversions.ToDecimal(r["ppt_Length"])) * num, 6);
		}
		else
		{
			xItem.Length[idx2] = 0.0;
		}
		if (!r.IsNull("ppt_Width"))
		{
			xItem.Width[idx2] = Math.Round(Convert.ToDouble(Conversions.ToDecimal(r["ppt_Width"])) * num, 6);
		}
		else
		{
			xItem.Width[idx2] = 0.0;
		}
		if (!r.IsNull("ppt_Height"))
		{
			xItem.Height[idx2] = Math.Round(Convert.ToDouble(Conversions.ToDecimal(r["ppt_Height"])) * num, 6);
		}
		else
		{
			xItem.Height[idx2] = 0.0;
		}
		if (!r.IsNull("ppt_EmptyDimensionsLED"))
		{
			xItem.EmptyDimensionsLED[idx2] = Conversions.ToInteger(r["ppt_EmptyDimensionsLED"]) == 1;
		}
		else
		{
			xItem.EmptyDimensionsLED[idx2] = false;
		}
		if (!r.IsNull("ppt_MinReceivingLED"))
		{
			xItem.MinReceivingLED[idx2] = Conversions.ToInteger(r["ppt_MinReceivingLED"]) == 1;
		}
		else
		{
			xItem.MinReceivingLED[idx2] = false;
		}
		if (!r.IsNull("ppt_ConsumerLED"))
		{
			xItem.ConsumerLED[idx2] = Conversions.ToInteger(r["ppt_ConsumerLED"]) == 1;
		}
		else
		{
			xItem.ConsumerLED[idx2] = false;
		}
		if (!r.IsNull("ppt_ContainerLED"))
		{
			xItem.ContainerLED[idx2] = Conversions.ToInteger(r["ppt_ContainerLED"]) == 1;
		}
		else
		{
			xItem.ContainerLED[idx2] = false;
		}
		if (xItem.ContainerLED[idx2])
		{
			if (r.Table.Columns.Contains("unt_VariableDeadWeightLED") && !r.IsNull("unt_VariableDeadWeightLED") && Conversions.ToInteger(r["unt_VariableDeadWeightLED"]) == 1)
			{
				xItem.VariableDeadWeightLED[idx2] = true;
			}
			else
			{
				xItem.VariableDeadWeightLED[idx2] = false;
			}
		}
		else if (r.Table.Columns.Contains("itu_VariableDeadWeightLED") && !r.IsNull("itu_VariableDeadWeightLED") && Conversions.ToInteger(r["itu_VariableDeadWeightLED"]) == 1)
		{
			xItem.VariableDeadWeightLED[idx2] = true;
		}
		else
		{
			xItem.VariableDeadWeightLED[idx2] = false;
		}
		if (!r.IsNull("DimensionCode"))
		{
			if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_LENGTH)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Length;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_OTHER)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Other;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_TIME)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Time;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_VOLUME)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Volume;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_WEIGHT)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Weight;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_DISCRETE)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Discrete;
			}
			else if (Conversions.ToInteger(r["DimensionCode"]) == Constants.DIM_AREA)
			{
				xItem.DimensionCode[idx2] = Dimension.DIM_Area;
			}
		}
		if (r.IsNull("itu_AlternateStockUnitLED") || Operators.CompareString(r["itu_AlternateStockUnitLED"].ToString(), "0", TextCompare: false) == 0)
		{
			xItem.AlternateStockUnitLED[idx2] = false;
		}
		else
		{
			xItem.AlternateStockUnitLED[idx2] = true;
		}
		if (r.IsNull("UseLevelCode"))
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnStockPackType;
		}
		else if (Operators.CompareString(r["UseLevelCode"].ToString(), "0", TextCompare: false) == 0)
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnStockPackType;
		}
		else if (Operators.CompareString(r["UseLevelCode"].ToString(), "1", TextCompare: false) == 0)
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnStockComputed;
		}
		else if (Operators.CompareString(r["UseLevelCode"].ToString(), "2", TextCompare: false) == 0)
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnStock;
		}
		else if (Operators.CompareString(r["UseLevelCode"].ToString(), "3", TextCompare: false) == 0)
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnCU;
		}
		else
		{
			xItem.UseLevelCode[idx2] = UseLevel.OnStockPackType;
		}
	}

	private static string GetBasePackTypeCode(DataRow r)
	{
		string text = "";
		bool flag = false;
		try
		{
			if (r.Table.Columns["bpt_Code"] != null && !r.IsNull("bpt_Code") && ((Operators.CompareString(r["bpt_Code"].ToString(), Constants.BASE_TYPE_MA, TextCompare: false) == 0) | (Operators.CompareString(r["bpt_Code"].ToString(), Constants.BASE_TYPE_ES, TextCompare: false) == 0) | (Operators.CompareString(r["bpt_Code"].ToString(), Constants.BASE_TYPE_KM, TextCompare: false) == 0)))
			{
				flag = true;
				text = r["bpt_Code"].ToString();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			text = "";
			flag = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (!flag)
			{
				if (!r.IsNull("ppt_ConsumerLED") && Conversions.ToInteger(r["ppt_ConsumerLED"]) == 1)
				{
					text = Constants.BASE_TYPE_KM;
				}
				if (!r.IsNull("ppt_ContainerLED") && Conversions.ToInteger(r["ppt_ContainerLED"]) == 1)
				{
					text = Constants.BASE_TYPE_MA;
				}
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = Constants.BASE_TYPE_ES;
				}
			}
		}
		return text;
	}
}
