using System;
using System.Data;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPackTypeCombos
{
	public static CPackTypeHierarchy FillExpectedReceiptPackTypesForImport(ILVisionForm frm, int pptID, double expQty, int productID, ref int idx)
	{
		idx = -1;
		CPackTypeHierarchy cPackTypeHierarchy = _FillExpectedReceiptPackTypes(frm, pptID, expQty, productID);
		idx = GetIndexToLEDs(cPackTypeHierarchy);
		return cPackTypeHierarchy;
	}

	public static void FillExpectedReceiptPackTypes(ILVisionForm frm, ref LVCombobox cbo, int pptID, double expQty, int productID)
	{
		CPackTypeHierarchy item = _FillExpectedReceiptPackTypes(frm, pptID, expQty, productID);
		FillCombo(item, ref cbo);
	}

	public static void FillExpectedReceiptPackTypes(ILVisionForm frm, ref DataRow row, int pptID, double expQty, int productID)
	{
		CPackTypeHierarchy item = _FillExpectedReceiptPackTypes(frm, pptID, expQty, productID);
		FillRow(item, ref row);
	}

	private static CPackTypeHierarchy _FillExpectedReceiptPackTypes(ILVisionForm frm, int pptID, double expQty, int productID)
	{
		checked
		{
			try
			{
				CPackTypeHierarchy[] arrH = default;
				CHierarchy.GetHierarchy(pptID, ref arrH, frm);
				int num = arrH.Length - 1;
				CPackTypeHierarchy item = default;
				for (int i = 0; i <= num; i++)
				{
					int indexToLEDs = GetIndexToLEDs(arrH[i]);
					double num2 = expQty;
					int num3 = arrH[i].ID.Length - 1;
					for (int j = 0; j <= num3; j++)
					{
						num2 *= arrH[i].Quantity[j];
						if (j != indexToLEDs)
						{
							continue;
						}
						bool flag = false;
						if (item != null && item.ID != null)
						{
							int num4 = item.ID.Length - 1;
							for (int k = 0; k <= num4; k++)
							{
								if (Operators.CompareString(item.Description[k], arrH[i].Description[j], TextCompare: false) == 0 && item.Quantity[k] == num2)
								{
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							FillItem(ref item, arrH[i].ID[j], arrH[i].Description[j], arrH[i].ConsumerLED[j], arrH[i].ContainerLED[j], num2, arrH[i].VariableDeadWeightLED[j]);
						}
					}
				}
				try
				{
					if (arrH != null && arrH.Length == 1 && arrH[0].AlternateStockUnitLED != null && arrH[0].AlternateStockUnitLED.Length == 1 && arrH[0].AlternateStockUnitLED[0])
					{
						WsProduct wsProduct = new WsProduct();
						DataSet ds = wsProduct.OpenItemUnitInfoByProductID(productID, frm);
						DataRow dataRow = Tools.FindRow(ds, "ppt_ConsumerLED", 1);
						if (dataRow != null)
						{
							double quantity = ConvertItemUnit.Calc(frm, productID, arrH[0].ID[0], Conversions.ToInteger(dataRow["ppt_ID"]), expQty);
							FillItem(bVariableDeadWeight: (dataRow.Table.Columns.Contains("itu_VariableDeadWeightLED") && !dataRow.IsNull("itu_VariableDeadWeightLED") && Conversions.ToInteger(dataRow["itu_VariableDeadWeightLED"]) == 1) ? true : false, item: ref item, id: Conversions.ToInteger(dataRow["ppt_ID"]), description: Conversions.ToString(dataRow["pkt_Description"]), bConsumerLED: true, bContainerLED: false, quantity: quantity);
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				return item;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw;
			}
		}
	}

	private static void FillItem(ref CPackTypeHierarchy item, int id, string description, bool bConsumerLED, bool bContainerLED, double quantity, bool bVariableDeadWeight)
	{
		int num;
		if (item == null)
		{
			item = new CPackTypeHierarchy();
			num = 0;
		}
		else
		{
			num = checked(Microsoft.VisualBasic.Information.UBound(item.ID) + 1);
		}
		CHierarchy.NewPackType(ref item, num);
		item.ID[num] = id;
		item.Description[num] = description;
		item.ConsumerLED[num] = bConsumerLED;
		item.ContainerLED[num] = bContainerLED;
		item.VariableDeadWeightLED[num] = bVariableDeadWeight;
		item.Quantity[num] = quantity;
	}

	private static void FillCombo(CPackTypeHierarchy item, ref LVCombobox cbo)
	{
		if (item == null || item.ID == null)
		{
			return;
		}
		ControlRoutines controlRoutines = new ControlRoutines();
		checked
		{
			int num = item.ID.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				int num2 = (item.ConsumerLED[i] ? 1 : 0);
				int num3 = (item.ContainerLED[i] ? 1 : 0);
				if (!item.VariableDeadWeightLED[i])
				{
					int num4 = 0;
				}
				else
				{
					int num4 = 1;
				}
				controlRoutines.AppendToCombo(cbo, Conversions.ToString(item.Quantity[i]) + " " + item.Description[i], new object[5]
				{
					item.ID[i],
					num2,
					num3,
					item.Description[i],
					item.Quantity[i]
				});
			}
		}
	}

	private static void FillRow(CPackTypeHierarchy item, ref DataRow row)
	{
		if (item != null && item.ID != null && item.ID.Length > 0)
		{
			int indexToLEDs = GetIndexToLEDs(item);
			row["poi_ReceiptItemUnitID"] = item.ID[indexToLEDs];
			if (!item.ConsumerLED[indexToLEDs])
			{
				row["ReceiptConsumerLED"] = 0;
			}
			else
			{
				row["ReceiptConsumerLED"] = 1;
			}
			if (!item.ContainerLED[indexToLEDs])
			{
				row["ReceiptContainerLED"] = 0;
			}
			else
			{
				row["ReceiptContainerLED"] = 1;
			}
			row["ReceiptPackType"] = item.Description[indexToLEDs];
			row["poi_ExpectedQtyReceipt"] = item.Quantity[indexToLEDs];
			row["ReceiptExpected"] = Conversions.ToString(item.Quantity[indexToLEDs]) + " " + item.Description[indexToLEDs];
		}
	}

	private static int GetIndexToLEDs(CPackTypeHierarchy item)
	{
		int num = -1;
		checked
		{
			int num2 = item.ID.Length - 1;
			for (int i = 0; i <= num2; i++)
			{
				if (item.MinReceivingLED[i])
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				int num3 = item.ID.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					if (item.ConsumerLED[i])
					{
						num = i;
						break;
					}
				}
			}
			if (num == -1)
			{
				num = 0;
			}
			return num;
		}
	}
}
