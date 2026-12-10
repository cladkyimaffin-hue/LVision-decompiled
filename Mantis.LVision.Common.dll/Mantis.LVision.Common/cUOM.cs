using System;
using System.Data;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class cUOM
{
	public static void Calculate(CPackTypeHierarchy HierItem, int pptID, ref double DeadWeight, ref double NetWeight, CPackTypeHierarchy NotHierItem = null)
	{
		double volume = default;
		double width = default;
		double length = default;
		double height = default;
		_Calculate(HierItem, pptID, ref DeadWeight, ref NetWeight, ref volume, ref width, ref length, ref height, NotHierItem);
	}

	public static void Calculate(CPackTypeHierarchy HierItem, int pptID, ref double DeadWeight, ref double NetWeight, ref double volume, CPackTypeHierarchy NotHierItem = null)
	{
		double width = default;
		double length = default;
		double height = default;
		_Calculate(HierItem, pptID, ref DeadWeight, ref NetWeight, ref volume, ref width, ref length, ref height, NotHierItem);
	}

	public static void Calculate(CPackTypeHierarchy HierItem, int pptID, ref double DeadWeight, ref double NetWeight, ref double volume, ref double width, ref double length, ref double height, CPackTypeHierarchy NotHierItem = null)
	{
		_Calculate(HierItem, pptID, ref DeadWeight, ref NetWeight, ref volume, ref width, ref length, ref height, NotHierItem);
	}

	private static void _Calculate(CPackTypeHierarchy HierItem, int pptID, ref double DeadWeight, ref double NetWeight, ref double volume, ref double width, ref double length, ref double height, CPackTypeHierarchy NotHierItem)
	{
		double num = 1.0;
		bool flag = false;
		DeadWeight = 0.0;
		NetWeight = 0.0;
		volume = 0.0;
		width = 0.0;
		length = 0.0;
		height = 0.0;
		if (HierItem == null)
		{
			return;
		}
		checked
		{
			if (NotHierItem != null && NotHierItem.ID != null)
			{
				int num2 = NotHierItem.ID.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (NotHierItem.ID[i] == pptID)
					{
						if (NotHierItem.DeadWeight != null && NotHierItem.WeightConversion != null)
						{
							DeadWeight = Math.Round(NotHierItem.DeadWeight[i] * NotHierItem.WeightConversion[i], 6);
						}
						if (NotHierItem.NetWeight != null && NotHierItem.WeightConversion != null)
						{
							NetWeight = Math.Round(NotHierItem.NetWeight[i] * NotHierItem.WeightConversion[i], 6);
						}
						if (NotHierItem.Volume != null && NotHierItem.VolumeConversion != null)
						{
							volume = Math.Round(NotHierItem.Volume[i] * NotHierItem.VolumeConversion[i], 6);
						}
						flag = NotHierItem.EmptyDimensionsLED[i];
						if (!NotHierItem.EmptyDimensionsLED[i])
						{
							height = NotHierItem.Height[i];
						}
						length = NotHierItem.Length[i];
						width = NotHierItem.Width[i];
						break;
					}
				}
			}
			int num3 = 0;
			int num4 = HierItem.ID.Length - 1;
			for (int i = 0; i <= num4; i++)
			{
				if (HierItem.ID[i] == pptID)
				{
					num3 = i;
					break;
				}
			}
			if ((volume == 0.0) | (volume != 0.0 && flag))
			{
				num = 1.0;
				int num5 = num3;
				int num6 = HierItem.ID.Length - 1;
				for (int i = num5; i <= num6; i++)
				{
					num *= HierItem.Quantity[i];
					volume += Math.Round(num * HierItem.Volume[i] * HierItem.VolumeConversion[i], 6);
					if (!HierItem.EmptyDimensionsLED[i] && HierItem.Volume[i] > 0.0)
					{
						break;
					}
				}
			}
			num = 1.0;
			int num7 = num3;
			int num8 = HierItem.ID.Length - 1;
			for (int i = num7; i <= num8; i++)
			{
				if (HierItem.ID[i] == pptID)
				{
					DeadWeight += Math.Round(HierItem.DeadWeight[i] * HierItem.WeightConversion[i], 6);
					continue;
				}
				num *= HierItem.Quantity[i];
				DeadWeight += Math.Round(num * HierItem.DeadWeight[i] * HierItem.WeightConversion[i], 6);
			}
			if (!((NetWeight == 0.0) | flag))
			{
				return;
			}
			NetWeight = 0.0;
			num = 1.0;
			int num9 = num3;
			int num10 = HierItem.ID.Length - 1;
			for (int i = num9; i <= num10; i++)
			{
				num *= HierItem.Quantity[i];
				if (!HierItem.EmptyDimensionsLED[i] && HierItem.NetWeight[i] > 0.0)
				{
					NetWeight += Math.Round(num * HierItem.NetWeight[i] * HierItem.WeightConversion[i], 6);
					break;
				}
			}
		}
	}

	public static void GetItemUnitUOM(ILVisionForm frm, int productID, int itemUnitID, ref double deadWeight, ref double netWeight, ref double volume)
	{
		CPackTypeHierarchy[] arrH = null;
		deadWeight = 0.0;
		netWeight = 0.0;
		volume = 0.0;
		if (productID == 0 || itemUnitID == 0)
		{
			return;
		}
		CHierarchy.GetHierarchy(itemUnitID, ref arrH, frm);
		int num = default;
		if (arrH == null)
		{
			num = -1;
		}
		else if (arrH.Length == 0)
		{
			num = -1;
		}
		else if (arrH.Length == 1)
		{
			num = 0;
		}
		else if (arrH.Length > 1)
		{
			num = -1;
			WsProduct wsProduct = new WsProduct();
			DataSet ds = wsProduct.OpenItemUnit(productID, frm);
			double num2 = 0.0;
			DataRow dataRow = DataRowTools.FindRowInt(ds, "itu_ConsumerUnitLED", 1);
			if (dataRow != null)
			{
				num2 = ConvertItemUnit.Calc(frm, productID, itemUnitID, Conversions.ToInteger(dataRow["itu_ID"]), 1.0);
			}
			if (num2 > 0.0)
			{
				num = GetIndexToCUQty(arrH, num2);
			}
		}
		if (num == -1)
		{
			deadWeight = 0.0;
			netWeight = 0.0;
			volume = 0.0;
		}
		else
		{
			Calculate(arrH[num], itemUnitID, ref deadWeight, ref netWeight, ref volume);
		}
	}

	private static int GetIndexToCUQty(CPackTypeHierarchy[] arrH, double QtyCU)
	{
		checked
		{
			if (arrH != null)
			{
				int num = arrH.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					double num2 = 1.0;
					int num3 = arrH[i].ID.Length - 1;
					for (int j = 0; j <= num3; j++)
					{
						num2 *= arrH[i].Quantity[j];
					}
					if (num2 == QtyCU)
					{
						return i;
					}
				}
			}
			return -1;
		}
	}
}
