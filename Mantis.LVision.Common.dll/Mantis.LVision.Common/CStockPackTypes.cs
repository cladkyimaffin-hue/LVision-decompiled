using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CStockPackTypes
{
	public class UpdatePackTypeQuantityException : Exception
	{
		public UpdatePackTypeQuantityException(string msg)
			: base(msg)
		{
		}
	}

	public class NegativeQuantityException : Exception
	{
		public NegativeQuantityException(string msg)
			: base(msg)
		{
		}
	}

	public class CStockPackTypesRemainFree
	{
		public double QuantityFree;

		public int ItemUnitID;

		public int StockPackTypeID;
	}

	public class CStockPackTypesNegative
	{
		public double QuantityFree;

		public int ItemUnitID;
	}

	public static bool CheckFreeRemains = false;

	public static int UpdatePackTypeQuantity(int stockpacktypeID, double quantity, double quantityFree, DataSet dsPackTypes, bool bChange = false, string QuantityField = "spt_Quantity", string QuantityFreeField = "spt_QuantityFree", string PackTypeRatioField = "spt_PackTypeRatio", string IDField = "spt_ID", string StockIDField = "spt_StockID", string ParentIDField = "spt_ParentID", string PackTypeIDField = "spt_ItemUnitID", string DomainIDField = "spt_DomainID", CStockPackTypesNegative pNegative = null)
	{
		int[] newStockPackTypeIDs = null;
		bool bChange2 = bChange;
		CStockPackTypesRemainFree pRemain = null;
		return __UpdatePackTypeQuantity(stockpacktypeID, quantity, quantityFree, dsPackTypes, bChange2, bUpdateChilds: true, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref newStockPackTypeIDs, pNegative, ref pRemain);
	}

	private static void _UpdatePackTypeQuantity(ref DataSet dsPackTypes, int sptID, double quantity, double quantityFree, [Optional][DefaultParameterValue(false)] bool bChange, [Optional][DefaultParameterValue(true)] bool bUpdateChilds, [Optional][DefaultParameterValue("spt_Quantity")] string QuantityField, [Optional][DefaultParameterValue("spt_QuantityFree")] string QuantityFreeField, [Optional][DefaultParameterValue("spt_PackTypeRatio")] string PackTypeRatioField, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_StockID")] string StockIDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue("spt_ItemUnitID")] string PackTypeIDField, [Optional][DefaultParameterValue("spt_DomainID")] string DomainIDField, [Optional] ref decimal negativeQuantityFree, [Optional][DefaultParameterValue(-1)] ref int negativeItemUnitID, [Optional][DefaultParameterValue(null)] ref CStockPackTypesRemainFree pRemain)
	{
		DataRow dataRow = dsPackTypes.Tables[0].Rows.Find(sptID);
		if (dataRow == null)
		{
			throw new Stock_NotFoundException("StockPack Type not found (_UpdatePackTypeQuantity)");
		}
		quantity = Math.Round(quantity, 6);
		quantityFree = Math.Round(quantityFree, 6);
		if (!bChange)
		{
			dataRow[QuantityField] = decimal.Add(Conversions.ToDecimal(dataRow[QuantityField]), new decimal(quantity));
			if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
			{
				dataRow[QuantityFreeField] = decimal.Add(Conversions.ToDecimal(dataRow[QuantityFreeField]), new decimal(quantityFree));
				if (decimal.Compare(decimal.Subtract(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[QuantityFreeField])), 0m) < 0)
				{
					negativeQuantityFree = decimal.Subtract(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[QuantityFreeField]));
					negativeItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[PackTypeIDField]));
					dataRow[QuantityFreeField] = RuntimeHelpers.GetObjectValue(dataRow[QuantityField]);
				}
			}
		}
		else
		{
			dataRow[QuantityField] = quantity;
			if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
			{
				dataRow[QuantityFreeField] = quantityFree;
			}
		}
		if (Conversions.ToDouble(dataRow[QuantityField]) != 0.0)
		{
			double num = Convert.ToInt32(Math.Floor(decimal.Divide(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[PackTypeRatioField]))));
			double num2 = Convert.ToDouble(decimal.Remainder(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[PackTypeRatioField])));
			double num3 = default;
			if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
			{
				num3 = Convert.ToDouble(decimal.Remainder(Conversions.ToDecimal(dataRow[QuantityFreeField]), Conversions.ToDecimal(dataRow[PackTypeRatioField])));
			}
			if ((!(num2 > 0.0) || (decimal.Compare(Conversions.ToDecimal(dataRow[PackTypeRatioField]), 1m) == 0 && dataRow.IsNull(ParentIDField))) && CheckFreeRemains && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[ParentIDField])) && num > 0.0 && num3 > 0.0)
			{
				if (pRemain != null && pRemain.QuantityFree != 0.0)
				{
					throw new Exception("E R R O R");
				}
				if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
				{
					dataRow[QuantityFreeField] = decimal.Subtract(Conversions.ToDecimal(dataRow[QuantityFreeField]), new decimal(num3));
				}
				pRemain = new CStockPackTypesRemainFree
				{
					ItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[PackTypeIDField])),
					QuantityFree = num3,
					StockPackTypeID = sptID
				};
				CheckFreeRemains = false;
				if (!bUpdateChilds)
				{
					bUpdateChilds = true;
					bChange = false;
					quantity = 0.0;
					quantityFree = Convert.ToDouble(decimal.Negate(new decimal(num3)));
				}
				else
				{
					quantityFree = Convert.ToDouble(decimal.Subtract(new decimal(quantityFree), new decimal(num3)));
				}
			}
		}
		if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0 && decimal.Compare(Conversions.ToDecimal(dataRow[QuantityFreeField]), 0m) < 0)
		{
			throw new NegativeQuantityException("Negative Quantity _UpdatePackTypeQuantity");
		}
		if (decimal.Compare(Conversions.ToDecimal(dataRow[QuantityField]), 0m) < 0)
		{
			throw new NegativeQuantityException("Negative Quantity _UpdatePackTypeQuantity");
		}
		if (!bUpdateChilds)
		{
			return;
		}
		DataRow[] parentPackTypeRows = GetParentPackTypeRows(sptID, dsPackTypes, IDField, ParentIDField);
		if (parentPackTypeRows.Length != 0)
		{
			dataRow = parentPackTypeRows[0];
			if (!bChange)
			{
			}
			quantity = Convert.ToDouble(decimal.Multiply(new decimal(quantity), Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow[PackTypeRatioField]), 1))));
			quantityFree = Convert.ToDouble(decimal.Multiply(new decimal(quantityFree), Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow[PackTypeRatioField]), 1))));
			quantity = Math.Round(quantity, 6);
			quantityFree = Math.Round(quantityFree, 6);
			_UpdatePackTypeQuantity(ref dsPackTypes, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[IDField])), quantity, quantityFree, bChange, bUpdateChilds: true, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref negativeQuantityFree, ref negativeItemUnitID, ref pRemain);
		}
	}

	private static int __UpdatePackTypeQuantity(int stockpacktypeID, double quantity, double quantityFree, DataSet dsPackTypes, [Optional][DefaultParameterValue(false)] bool bChange, [Optional][DefaultParameterValue(true)] bool bUpdateChilds, [Optional][DefaultParameterValue("spt_Quantity")] string QuantityField, [Optional][DefaultParameterValue("spt_QuantityFree")] string QuantityFreeField, [Optional][DefaultParameterValue("spt_PackTypeRatio")] string PackTypeRatioField, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_StockID")] string StockIDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue("spt_ItemUnitID")] string PackTypeIDField, [Optional][DefaultParameterValue("spt_DomainID")] string DomainIDField, [Optional][DefaultParameterValue(null)] ref int[] newStockPackTypeIDs, [Optional][DefaultParameterValue(null)] CStockPackTypesNegative pNegative, [Optional][DefaultParameterValue(null)] ref CStockPackTypesRemainFree pRemain)
	{
		int negativeItemUnitID = -1;
		decimal negativeQuantityFree = default;
		_UpdatePackTypeQuantity(ref dsPackTypes, stockpacktypeID, Convert.ToDouble(new decimal(quantity)), Convert.ToDouble(new decimal(quantityFree)), bChange, bUpdateChilds, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref negativeQuantityFree, ref negativeItemUnitID, ref pRemain);
		DataRow dataRow = dsPackTypes.Tables[0].Rows.Find(stockpacktypeID);
		if (pNegative != null && decimal.Compare(Conversions.ToDecimal(dataRow[QuantityField]), 0m) == 0 && decimal.Compare(negativeQuantityFree, 0m) < 0 && negativeItemUnitID >= 0)
		{
			pNegative.ItemUnitID = negativeItemUnitID;
			pNegative.QuantityFree = Convert.ToDouble(negativeQuantityFree);
		}
		checked
		{
			double quantity2 = default;
			double quantityFree2 = default;
			if (decimal.Compare(Conversions.ToDecimal(dataRow[QuantityField]), 0m) != 0)
			{
				quantity2 = Convert.ToInt32(Math.Floor(decimal.Divide(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[PackTypeRatioField]))));
				if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
				{
					quantityFree2 = Convert.ToInt32(Math.Floor(decimal.Divide(Conversions.ToDecimal(dataRow[QuantityFreeField]), Conversions.ToDecimal(dataRow[PackTypeRatioField]))));
				}
				double num = Convert.ToDouble(decimal.Remainder(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(dataRow[PackTypeRatioField])));
				double num2 = default;
				if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
				{
					num2 = Convert.ToDouble(decimal.Remainder(Conversions.ToDecimal(dataRow[QuantityFreeField]), Conversions.ToDecimal(dataRow[PackTypeRatioField])));
				}
				if (pNegative != null && num <= 0.0 && decimal.Compare(negativeQuantityFree, 0m) < 0 && negativeItemUnitID >= 0)
				{
					pNegative.ItemUnitID = negativeItemUnitID;
					pNegative.QuantityFree = Convert.ToDouble(negativeQuantityFree);
				}
				if (num > 0.0 && (decimal.Compare(Conversions.ToDecimal(dataRow[PackTypeRatioField]), 1m) != 0 || !dataRow.IsNull(ParentIDField)))
				{
					DataSet dsPackTypes2 = dsPackTypes.Clone();
					if (num > 0.0 && num2 > num)
					{
						double num3 = Convert.ToDouble(decimal.Subtract(new decimal(num2), new decimal(num)));
						num2 = 0.0;
					}
					InsertPackTypeQty(stockpacktypeID, dataRow, 1.0, num, num2, ref dsPackTypes2, dsPackTypes, null, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref newStockPackTypeIDs, ref pRemain);
					int nextID = GetNextID(dsPackTypes, StockIDField);
					int nextID2 = GetNextID(dsPackTypes, IDField);
					if (newStockPackTypeIDs == null)
					{
						newStockPackTypeIDs = new int[1];
					}
					else
					{
						newStockPackTypeIDs = (int[])Utils.CopyArray(newStockPackTypeIDs, new int[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs) + 1 + 1]);
					}
					newStockPackTypeIDs[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs)] = nextID2;
					ChangeSptID(dsPackTypes2, nextID, nextID2, IDField, StockIDField, ParentIDField, ref newStockPackTypeIDs);
					dsPackTypes.Merge(dsPackTypes2);
					MovePackType(dsPackTypes, nextID, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[StockIDField])), IDField, StockIDField, ParentIDField, PackTypeRatioField, PackTypeIDField, QuantityField, QuantityFreeField, ref newStockPackTypeIDs);
					_UpdatePackTypeQuantity(ref dsPackTypes, stockpacktypeID, Convert.ToDouble(decimal.Negate(new decimal(num))), Convert.ToDouble(decimal.Negate(new decimal(num2))), bChange: false, bUpdateChilds: true, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref negativeQuantityFree, ref negativeItemUnitID, ref pRemain);
					if (negativeItemUnitID != -1)
					{
						bool flag = false;
						foreach (DataRow row in dsPackTypes.Tables[0].Rows)
						{
							bool flag2 = false;
							if (newStockPackTypeIDs != null)
							{
								int num4 = newStockPackTypeIDs.Length - 1;
								for (int i = 0; i <= num4; i++)
								{
									if ((row.RowState == DataRowState.Added || (row.RowState == DataRowState.Modified && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[IDField])) == newStockPackTypeIDs[i])) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[PackTypeIDField])) == negativeItemUnitID)
									{
										flag2 = true;
										break;
									}
								}
							}
							if (flag2)
							{
								int sptID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[IDField]));
								double quantityFree3 = Convert.ToDouble(decimal.Negate(negativeQuantityFree));
								decimal negativeQuantityFree2 = 0m;
								int negativeItemUnitID2 = -1;
								_UpdatePackTypeQuantity(ref dsPackTypes, sptID, 0.0, quantityFree3, bChange: false, bUpdateChilds: true, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref negativeQuantityFree2, ref negativeItemUnitID2, ref pRemain);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							throw new Exception("??????????");
						}
					}
				}
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[ParentIDField])))
			{
				__UpdatePackTypeQuantity(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[ParentIDField])), quantity2, quantityFree2, dsPackTypes, bChange: true, bUpdateChilds: false, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref newStockPackTypeIDs, null, ref pRemain);
			}
			if (pRemain != null && pRemain.QuantityFree > 0.0 && pRemain.StockPackTypeID == stockpacktypeID)
			{
				if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
				{
					dataRow[QuantityFreeField] = decimal.Add(Conversions.ToDecimal(dataRow[QuantityFreeField]), new decimal(pRemain.QuantityFree));
				}
				DataRow[] parentPackTypeRows = GetParentPackTypeRows(stockpacktypeID, dsPackTypes, IDField, ParentIDField);
				if (parentPackTypeRows.Length > 0)
				{
					pRemain.ItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(parentPackTypeRows[0][PackTypeIDField]));
					pRemain.QuantityFree = Convert.ToDouble(decimal.Multiply(new decimal(pRemain.QuantityFree), Conversions.ToDecimal(parentPackTypeRows[0][PackTypeRatioField])));
					pRemain.StockPackTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(parentPackTypeRows[0][IDField]));
				}
				else
				{
					pRemain = null;
				}
			}
			return 0;
		}
	}

	private static int InsertPackTypeQty(int StockPackTypeID, DataRow PackTypeRow, double Ratio, double Quantity, double QuantityFree, ref DataSet dsPackTypes, DataSet dsOriginalPackTypes, object ParentID, [Optional][DefaultParameterValue("spt_Quantity")] string QuantityField, [Optional][DefaultParameterValue("spt_QuantityFree")] string QuantityFreeField, [Optional][DefaultParameterValue("spt_PackTypeRatio")] string PackTypeRatioField, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_StockID")] string StockIDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue("spt_ItemUnitID")] string PackTypeIDField, [Optional][DefaultParameterValue("spt_DomainID")] string DomainIDField, [Optional][DefaultParameterValue(null)] ref int[] newStockPackTypeIDs, [Optional][DefaultParameterValue(null)] ref CStockPackTypesRemainFree pRemain)
	{
		if (pRemain != null && pRemain.QuantityFree > 0.0 && pRemain.ItemUnitID == Convert.ToInt32(RuntimeHelpers.GetObjectValue(PackTypeRow[PackTypeIDField])) && decimal.Compare(decimal.Add(new decimal(QuantityFree), new decimal(pRemain.QuantityFree)), new decimal(Quantity)) <= 0)
		{
			QuantityFree = Convert.ToDouble(decimal.Add(new decimal(QuantityFree), new decimal(pRemain.QuantityFree)));
			pRemain.QuantityFree = 0.0;
		}
		DataRow dataRow = dsPackTypes.Tables[0].NewRow();
		int nextID = GetNextID(dsPackTypes, IDField);
		if (newStockPackTypeIDs == null)
		{
			newStockPackTypeIDs = new int[1];
		}
		else
		{
			newStockPackTypeIDs = (int[])Utils.CopyArray(newStockPackTypeIDs, new int[checked(Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs) + 1 + 1)]);
		}
		newStockPackTypeIDs[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs)] = nextID;
		dataRow[IDField] = nextID;
		dataRow[QuantityField] = Quantity;
		if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
		{
			dataRow[QuantityFreeField] = QuantityFree;
		}
		dataRow[PackTypeRatioField] = Ratio;
		dataRow[PackTypeIDField] = RuntimeHelpers.GetObjectValue(PackTypeRow[PackTypeIDField]);
		dataRow[StockIDField] = RuntimeHelpers.GetObjectValue(PackTypeRow[StockIDField]);
		if (ParentID == null)
		{
			dataRow[ParentIDField] = DBNull.Value;
		}
		else
		{
			dataRow[ParentIDField] = RuntimeHelpers.GetObjectValue(ParentID);
		}
		try
		{
			if (dsPackTypes.Tables[0].Columns.Contains("pkt_Code"))
			{
				dataRow["pkt_Code"] = RuntimeHelpers.GetObjectValue(PackTypeRow["pkt_Code"]);
			}
			if (dsPackTypes.Tables[0].Columns.Contains("pkt_Description"))
			{
				dataRow["pkt_Description"] = RuntimeHelpers.GetObjectValue(PackTypeRow["pkt_Description"]);
			}
			if (dsPackTypes.Tables[0].Columns.Contains("pkt_ShortDescription"))
			{
				dataRow["pkt_ShortDescription"] = RuntimeHelpers.GetObjectValue(PackTypeRow["pkt_ShortDescription"]);
			}
			if (dsPackTypes.Tables[0].Columns.Contains("stk_productID"))
			{
				dataRow["stk_productID"] = RuntimeHelpers.GetObjectValue(PackTypeRow["stk_productID"]);
			}
			if (dsPackTypes.Tables[0].Columns.Contains("stk_DepositorID"))
			{
				dataRow["stk_DepositorID"] = RuntimeHelpers.GetObjectValue(PackTypeRow["stk_DepositorID"]);
			}
			if (dsPackTypes.Tables[0].Columns.Contains("prdl_Description"))
			{
				dataRow["prdl_Description"] = RuntimeHelpers.GetObjectValue(PackTypeRow["prdl_Description"]);
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(DomainIDField, string.Empty, TextCompare: false) != 0)
		{
			dataRow[DomainIDField] = RuntimeHelpers.GetObjectValue(PackTypeRow[DomainIDField]);
		}
		dsPackTypes.Tables[0].Rows.Add(dataRow);
		DataRow[] parentPackTypeRows = GetParentPackTypeRows(StockPackTypeID, dsOriginalPackTypes, IDField, ParentIDField);
		if (parentPackTypeRows.Length == 0)
		{
			return 0;
		}
		DataRow dataRow2 = parentPackTypeRows[0];
		Quantity = Convert.ToDouble(decimal.Multiply(new decimal(Quantity), Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow2[PackTypeRatioField]), 1))));
		QuantityFree = Convert.ToDouble(decimal.Multiply(new decimal(QuantityFree), Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow2[PackTypeRatioField]), 1))));
		Quantity = Math.Round(Quantity, 6);
		QuantityFree = Math.Round(QuantityFree, 6);
		InsertPackTypeQty(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow2[IDField])), dataRow2, Convert.ToDouble(Conversions.ToDecimal(dataRow2[PackTypeRatioField])), Quantity, QuantityFree, ref dsPackTypes, dsOriginalPackTypes, RuntimeHelpers.GetObjectValue(dataRow[IDField]), QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, DomainIDField, ref newStockPackTypeIDs, ref pRemain);
		return nextID;
	}

	private static void ChangeSptID(DataSet ds, int stockID, int newid, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_StockID")] string StockIDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue(null)] ref int[] newStockPackTypeIDs)
	{
		int nextID = GetNextID(ds, IDField);
		if (nextID < newid)
		{
			newid = nextID;
		}
		checked
		{
			foreach (DataRow row in ds.Tables[0].Rows)
			{
				DataRow[] parentPackTypeRows = GetParentPackTypeRows(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[IDField])), ds, IDField, ParentIDField);
				if (parentPackTypeRows.Length > 0)
				{
					ds.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(parentPackTypeRows[0][IDField]))[ParentIDField] = newid;
				}
				if (newStockPackTypeIDs == null)
				{
					newStockPackTypeIDs = new int[1];
				}
				else
				{
					newStockPackTypeIDs = (int[])Utils.CopyArray(newStockPackTypeIDs, new int[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs) + 1 + 1]);
				}
				newStockPackTypeIDs[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs)] = newid;
				row[IDField] = newid;
				row[StockIDField] = stockID;
				newid--;
			}
		}
	}

	public static void MovePackType(DataSet dsStockPackType, int fromStockID, int toStockID, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_StockID")] string StockIDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue("spt_PackTypeRatio")] string PackTypeRatioField, [Optional][DefaultParameterValue("spt_ItemUnitID")] string PackTypeIDField, [Optional][DefaultParameterValue("spt_Quantity")] string QuantityField, [Optional][DefaultParameterValue("spt_QuantityFree")] string QuantityFreeField, [Optional][DefaultParameterValue(null)] ref int[] newStockPackTypeIDs)
	{
		DataRow[] array = dsStockPackType.Tables[0].Select(StockIDField + " = " + Conversions.ToString(fromStockID) + " And " + ParentIDField + " IS NULL");
		DataRow[] array2 = dsStockPackType.Tables[0].Select(StockIDField + " = " + Conversions.ToString(toStockID) + " And " + ParentIDField + " IS NULL");
		DataRow[] array3 = array;
		foreach (DataRow dataRow in array3)
		{
			bool flag = false;
			DataRow[] array4 = array2;
			foreach (DataRow dataRow2 in array4)
			{
				if (!CompareHierarchyPackTypeRow(dsStockPackType, dataRow, dataRow2, IDField, ParentIDField, PackTypeRatioField, PackTypeIDField))
				{
					continue;
				}
				MergePackTypeRows(dsStockPackType, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[IDField])), Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow2[IDField])), child: false, QuantityField, QuantityFreeField, IDField, ParentIDField, ref newStockPackTypeIDs);
				DataRow[] parentPackTypeRows = GetParentPackTypeRows(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow2[IDField])), dsStockPackType, IDField, ParentIDField);
				if (parentPackTypeRows.Length > 0)
				{
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow2[IDField]));
					while (true)
					{
						parentPackTypeRows = GetParentPackTypeRows(num, dsStockPackType, IDField, ParentIDField);
						if (parentPackTypeRows.Length == 0)
						{
							break;
						}
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(parentPackTypeRows[0][IDField]));
					}
					decimal value = 0m;
					if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
					{
						value = Conversions.ToDecimal(dsStockPackType.Tables[0].Rows.Find(num)[QuantityFreeField]);
					}
					UpdatePackTypeQuantity(num, Convert.ToDouble(Conversions.ToDecimal(dsStockPackType.Tables[0].Rows.Find(num)[QuantityField])), Convert.ToDouble(value), dsStockPackType, bChange: true, QuantityField, QuantityFreeField, PackTypeRatioField, IDField, StockIDField, ParentIDField, PackTypeIDField, Conversions.ToString(Interaction.IIf(Operators.CompareString(IDField, "spt_ID", TextCompare: false) == 0, "spt_DomainID", "")));
				}
				flag = true;
				break;
			}
			if (!flag)
			{
				MovePackTypeID(dsStockPackType, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[IDField])), toStockID, child: false, IDField, StockIDField, ParentIDField);
			}
		}
	}

	public static void MovePackTypeID(DataSet dsStockPackType, int packTypeID, int stockID, bool child = false, string IDField = "spt_ID", string StockIDField = "spt_StockID", string ParentIDField = "spt_ParentID")
	{
		DataRow[] array = (child ? GetParentPackTypeRows(packTypeID, dsStockPackType, IDField, ParentIDField) : dsStockPackType.Tables[0].Select(IDField + " = " + Conversions.ToString(packTypeID)));
		if (array.Length == 0)
		{
			return;
		}
		MovePackTypeID(dsStockPackType, Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0][IDField])), stockID, child: true, IDField, StockIDField, ParentIDField);
		try
		{
			if (dsStockPackType.Tables[0].Columns.Contains("LogReceiptItemIDs"))
			{
				DataRow[] array2 = dsStockPackType.Tables[0].Select(StockIDField + " = " + array[0][StockIDField].ToString() + " AND LogReceiptItemIDs IS NOT NULL");
				if (array2.Length > 0)
				{
					dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))["LogReceiptItemIDs"] = RuntimeHelpers.GetObjectValue(array2[0]["LogReceiptItemIDs"]);
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		try
		{
			if (dsStockPackType.Tables[0].Columns.Contains("LogReceiptItemID"))
			{
				DataRow[] array3 = dsStockPackType.Tables[0].Select(StockIDField + " = " + array[0][StockIDField].ToString() + " AND LogReceiptItemID IS NOT NULL");
				if (array3.Length > 0)
				{
					dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))["LogReceiptItemID"] = RuntimeHelpers.GetObjectValue(array3[0]["LogReceiptItemID"]);
				}
			}
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			ProjectData.ClearProjectError();
		}
		try
		{
			if (dsStockPackType.Tables[0].Columns.Contains("LogReturnItemIDs"))
			{
				DataRow[] array4 = dsStockPackType.Tables[0].Select(StockIDField + " = " + array[0][StockIDField].ToString() + " AND LogReturnItemIDs IS NOT NULL");
				if (array4.Length > 0)
				{
					dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))["LogReturnItemIDs"] = RuntimeHelpers.GetObjectValue(array4[0]["LogReturnItemIDs"]);
				}
			}
		}
		catch (Exception projectError3)
		{
			ProjectData.SetProjectError(projectError3);
			ProjectData.ClearProjectError();
		}
		try
		{
			if (dsStockPackType.Tables[0].Columns.Contains("LogReturnItemID"))
			{
				DataRow[] array5 = dsStockPackType.Tables[0].Select(StockIDField + " = " + array[0][StockIDField].ToString() + " AND LogReturnItemID IS NOT NULL");
				if (array5.Length > 0)
				{
					dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))["LogReturnItemID"] = RuntimeHelpers.GetObjectValue(array5[0]["LogReturnItemID"]);
				}
			}
		}
		catch (Exception projectError4)
		{
			ProjectData.SetProjectError(projectError4);
			ProjectData.ClearProjectError();
		}
		try
		{
			if (dsStockPackType.Tables[0].Columns.Contains("ProductBondLED"))
			{
				DataRow[] array6 = dsStockPackType.Tables[0].Select(StockIDField + " = " + array[0][StockIDField].ToString() + " AND ProductBondLED IS NOT NULL");
				if (array6.Length > 0)
				{
					dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))["ProductBondLED"] = RuntimeHelpers.GetObjectValue(array6[0]["ProductBondLED"]);
				}
			}
		}
		catch (Exception projectError5)
		{
			ProjectData.SetProjectError(projectError5);
			ProjectData.ClearProjectError();
		}
		dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField]))[StockIDField] = stockID;
	}

	public static bool CompareHierarchyPackTypeRow(DataSet dsStockPackType, DataRow row1, DataRow row2, string IDField = "spt_ID", string ParentIDField = "spt_ParentID", string PackTypeRatioField = "spt_PackTypeRatio", string PackTypeIDField = "spt_ItemUnitID")
	{
		if (!ComparePackTypeRow(row1, row2, PackTypeRatioField, PackTypeIDField))
		{
			return false;
		}
		DataRow[] parentPackTypeRows = GetParentPackTypeRows(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row1[IDField])), dsStockPackType, IDField, ParentIDField);
		DataRow[] parentPackTypeRows2 = GetParentPackTypeRows(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2[IDField])), dsStockPackType, IDField, ParentIDField);
		if ((parentPackTypeRows.Length == 1) & (parentPackTypeRows2.Length == 1))
		{
			return CompareHierarchyPackTypeRow(dsStockPackType, parentPackTypeRows[0], parentPackTypeRows2[0], IDField, ParentIDField, PackTypeRatioField, PackTypeIDField);
		}
		if ((parentPackTypeRows.Length == 0) & (parentPackTypeRows2.Length == 0))
		{
			return true;
		}
		return false;
	}

	public static bool ComparePackTypeRow(DataRow row1, DataRow row2, string PackTypeRatioField = "spt_PackTypeRatio", string PackTypeIDField = "spt_ItemUnitID")
	{
		if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(row1[PackTypeIDField]), 0))) == Convert.ToInt32(RuntimeHelpers.GetObjectValue(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(row2[PackTypeIDField]), 0))) && decimal.Compare(Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(row1[PackTypeRatioField]), 0)), Conversions.ToDecimal(ModTools.IsFieldNull(RuntimeHelpers.GetObjectValue(row2[PackTypeRatioField]), 0))) == 0)
		{
			return true;
		}
		return false;
	}

	public static void MergePackTypeRows(DataSet dsStockPackType, int sptIDFrom, int sptIDTo, [Optional][DefaultParameterValue(false)] bool child, [Optional][DefaultParameterValue("spt_Quantity")] string QuantityField, [Optional][DefaultParameterValue("spt_QuantityFree")] string QuantityFreeField, [Optional][DefaultParameterValue("spt_ID")] string IDField, [Optional][DefaultParameterValue("spt_ParentID")] string ParentIDField, [Optional][DefaultParameterValue(null)] ref int[] newStockPackTypeIDs)
	{
		DataRow[] array;
		DataRow[] array2;
		if (!child)
		{
			array = dsStockPackType.Tables[0].Select(IDField + " = " + Conversions.ToString(sptIDFrom));
			array2 = dsStockPackType.Tables[0].Select(IDField + " = " + Conversions.ToString(sptIDTo));
		}
		else
		{
			array = GetParentPackTypeRows(sptIDFrom, dsStockPackType, IDField, ParentIDField);
			array2 = GetParentPackTypeRows(sptIDTo, dsStockPackType, IDField, ParentIDField);
		}
		if ((array.Length == 0) | (array2.Length == 0))
		{
			return;
		}
		DataRow dataRow = dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array2[0][IDField]));
		dataRow[QuantityField] = decimal.Add(Conversions.ToDecimal(dataRow[QuantityField]), Conversions.ToDecimal(array[0][QuantityField]));
		if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0)
		{
			dataRow[QuantityFreeField] = decimal.Add(Conversions.ToDecimal(dataRow[QuantityFreeField]), Conversions.ToDecimal(array[0][QuantityFreeField]));
		}
		checked
		{
			if (dataRow.Table.Columns.Contains("_PrevIDs") && !array[0].IsNull("_PrevIDs"))
			{
				int[] arr = (dataRow.IsNull("_PrevIDs") ? null : ((int[])dataRow["_PrevIDs"]));
				int num = ((int[])array[0]["_PrevIDs"]).Length - 1;
				for (int i = 0; i <= num; i++)
				{
					_AppendToArray(((int[])array[0]["_PrevIDs"])[i], ref arr);
				}
				dataRow["_PrevIDs"] = arr;
			}
			if (array[0].RowState == DataRowState.Added)
			{
				if (decimal.Compare(Conversions.ToDecimal(array[0][QuantityField]), 0m) >= 0)
				{
					if (!dataRow.Table.Columns.Contains("Original_Pick_Qty"))
					{
						dataRow.Table.Columns.Add("Original_Pick_Qty", typeof(int));
					}
					dataRow["Original_Pick_Qty"] = RuntimeHelpers.GetObjectValue(array[0][QuantityField]);
				}
				if (Operators.CompareString(QuantityFreeField, "NONE", TextCompare: false) != 0 && decimal.Compare(Conversions.ToDecimal(array[0][QuantityFreeField]), 0m) >= 0)
				{
					if (!dataRow.Table.Columns.Contains("Original_Pick_QtyFree"))
					{
						dataRow.Table.Columns.Add("Original_Pick_QtyFree", typeof(int));
					}
					dataRow["Original_Pick_QtyFree"] = RuntimeHelpers.GetObjectValue(array[0][QuantityFreeField]);
				}
			}
			if (array[0].Table.Columns.Contains("LogReceiptItemIDs"))
			{
				if (!dataRow.Table.Columns.Contains("LogReceiptItemIDs"))
				{
					dataRow.Table.Columns.Add("LogReceiptItemIDs", typeof(int));
				}
				dataRow["LogReceiptItemIDs"] = RuntimeHelpers.GetObjectValue(array[0]["LogReceiptItemIDs"]);
			}
			if (array[0].Table.Columns.Contains("LogReturnItemIDs"))
			{
				if (!dataRow.Table.Columns.Contains("LogReturnItemIDs"))
				{
					dataRow.Table.Columns.Add("LogReturnItemIDs", typeof(int));
				}
				dataRow["LogReturnItemIDs"] = RuntimeHelpers.GetObjectValue(array[0]["LogReturnItemIDs"]);
			}
			if (array[0].Table.Columns.Contains("LogReceiptItemID"))
			{
				if (!dataRow.Table.Columns.Contains("LogReceiptItemID"))
				{
					dataRow.Table.Columns.Add("LogReceiptItemID", typeof(int));
				}
				dataRow["LogReceiptItemID"] = RuntimeHelpers.GetObjectValue(array[0]["LogReceiptItemID"]);
			}
			if (array[0].Table.Columns.Contains("LogReturnItemID"))
			{
				if (!dataRow.Table.Columns.Contains("LogReturnItemID"))
				{
					dataRow.Table.Columns.Add("LogReturnItemID", typeof(int));
				}
				dataRow["LogReturnItemID"] = RuntimeHelpers.GetObjectValue(array[0]["LogReturnItemID"]);
			}
			if (array[0].Table.Columns.Contains("ProductBondLED"))
			{
				if (!dataRow.Table.Columns.Contains("ProductBondLED"))
				{
					dataRow.Table.Columns.Add("ProductBondLED", typeof(int));
				}
				dataRow["ProductBondLED"] = RuntimeHelpers.GetObjectValue(array[0]["ProductBondLED"]);
			}
			if (array[0].Table.Columns.Contains("_Original_spt_ID"))
			{
				if (!dataRow.Table.Columns.Contains("_Original_spt_ID"))
				{
					dataRow.Table.Columns.Add("_Original_spt_ID", typeof(int));
				}
				dataRow["_Original_spt_ID"] = RuntimeHelpers.GetObjectValue(array[0]["_Original_spt_ID"]);
			}
			if (array[0].Table.Columns.Contains("_OrderShipItemID_ForLoad"))
			{
				if (!dataRow.Table.Columns.Contains("_OrderShipItemID_ForLoad"))
				{
					dataRow.Table.Columns.Add("_OrderShipItemID_ForLoad", typeof(int[]));
				}
				dataRow["_OrderShipItemID_ForLoad"] = RuntimeHelpers.GetObjectValue(array[0]["_OrderShipItemID_ForLoad"]);
			}
			if (array[0].Table.Columns.Contains("_GroupItemID_ForLoad"))
			{
				if (!dataRow.Table.Columns.Contains("_GroupItemID_ForLoad"))
				{
					dataRow.Table.Columns.Add("_GroupItemID_ForLoad", typeof(int[]));
				}
				dataRow["_GroupItemID_ForLoad"] = RuntimeHelpers.GetObjectValue(array[0]["_GroupItemID_ForLoad"]);
			}
			if (newStockPackTypeIDs == null)
			{
				newStockPackTypeIDs = new int[1];
			}
			else
			{
				newStockPackTypeIDs = (int[])Utils.CopyArray(newStockPackTypeIDs, new int[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs) + 1 + 1]);
			}
			newStockPackTypeIDs[Microsoft.VisualBasic.Information.UBound(newStockPackTypeIDs)] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[IDField]));
			MergePackTypeRows(dsStockPackType, Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0][IDField])), Convert.ToInt32(RuntimeHelpers.GetObjectValue(array2[0][IDField])), child: true, QuantityField, QuantityFreeField, IDField, ParentIDField, ref newStockPackTypeIDs);
			dsStockPackType.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(array[0][IDField])).Delete();
		}
	}

	private static int GetNextID(DataSet ds, string fldID)
	{
		int num = -1;
		if (ds.Tables[0].Rows.Count > 0)
		{
			IEnumerable<DataRow> source = ds.Tables[0].AsEnumerable();
			num = source.Min([SpecialName] (DataRow x) => (x.RowState == DataRowState.Detached || x.RowState == DataRowState.Deleted) ? 1 : Convert.ToInt32(RuntimeHelpers.GetObjectValue(x[fldID])));
		}
		if (num > 0)
		{
			num = -1;
		}
		return checked(num - 1);
	}

	public static bool FixStockPackType(DataSet dsStockPackType)
	{
		foreach (DataRow row in dsStockPackType.Tables[0].Rows)
		{
			if (row.RowState != DataRowState.Added || decimal.Compare(Conversions.ToDecimal(row["spt_QuantityFree"]), Conversions.ToDecimal(row["spt_Quantity"])) == 0)
			{
				continue;
			}
			foreach (DataRow row2 in dsStockPackType.Tables[0].Rows)
			{
				if (row2 == row || row2.RowState != DataRowState.Modified || Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["spt_ItemUnitID"])) != Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["spt_ItemUnitID"])) || Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["spt_StockID"])) != Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["spt_StockID"])) || decimal.Compare(Conversions.ToDecimal(row2["spt_Quantity"]), 0m) != 0 || decimal.Compare(Conversions.ToDecimal(row2["spt_QuantityFree"]), 0m) != 0)
				{
					continue;
				}
				row2["spt_Quantity"] = RuntimeHelpers.GetObjectValue(row["spt_Quantity"]);
				row2["spt_QuantityFree"] = RuntimeHelpers.GetObjectValue(row["spt_QuantityFree"]);
				row2["spt_ParentID"] = RuntimeHelpers.GetObjectValue(row["spt_ParentID"]);
				row["spt_Quantity"] = 0;
				row["spt_QuantityFree"] = 0;
				foreach (DataRow row3 in dsStockPackType.Tables[0].Rows)
				{
					if (row3.RowState != DataRowState.Deleted && row3.RowState != DataRowState.Detached && !row3.IsNull("spt_ParentID") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3["spt_ParentID"])) == Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["spt_ID"])))
					{
						row3["spt_ParentID"] = RuntimeHelpers.GetObjectValue(row2["spt_ID"]);
					}
				}
			}
		}
		bool flag;
		do
		{
			flag = false;
			foreach (DataRow row4 in dsStockPackType.Tables[0].Rows)
			{
				if (row4.RowState == DataRowState.Added && decimal.Compare(Conversions.ToDecimal(row4["spt_Quantity"]), 0m) == 0 && decimal.Compare(Conversions.ToDecimal(row4["spt_QuantityFree"]), 0m) == 0)
				{
					row4.Delete();
					flag = true;
					break;
				}
			}
		}
		while (flag);
		return true;
	}

	private static void _AppendToArray(object value, ref int[] arr)
	{
		if (arr == null)
		{
			arr = new int[1];
			arr[0] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(value));
		}
		else if (Array.IndexOf(arr, Convert.ToInt32(RuntimeHelpers.GetObjectValue(value))) < 0)
		{
			arr = (int[])Utils.CopyArray(arr, new int[checked(Microsoft.VisualBasic.Information.UBound(arr) + 1 + 1)]);
			arr[Microsoft.VisualBasic.Information.UBound(arr)] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(value));
		}
	}

	public static DataSet OrderDataset(DataSet ds, string idField, string parentidField)
	{
		if (!DatasetExtensions.HasChanges(ds.Tables[0], DataRowState.Added | DataRowState.Deleted | DataRowState.Modified))
		{
			return ds;
		}
		DataSet dataSet = ds.Clone();
		DataRow[] array = ds.Tables[0].Select(parentidField + " is null");
		foreach (DataRow dataRow in array)
		{
			dataSet.Tables[0].ImportRow(dataRow);
			string value = dataRow[idField].ToString();
			while (true)
			{
				DataRow[] parentPackTypeRows = GetParentPackTypeRows(Convert.ToInt32(value), ds, idField, parentidField);
				if (parentPackTypeRows.Length > 0)
				{
					dataSet.Tables[0].ImportRow(parentPackTypeRows[0]);
					value = parentPackTypeRows[0][idField].ToString();
					continue;
				}
				break;
			}
		}
		return dataSet;
	}

	public static DataRow[] GetParentPackTypeRows(int StockPackTypeID, DataSet dsStockPackType, string IDField = "spt_ID", string ParentIDField = "spt_ParentID")
	{
		if (dsStockPackType.Tables[0].Rows.Count > 50 && dsStockPackType.Tables[0].PrimaryKey != null && dsStockPackType.Tables[0].PrimaryKey.Length > 0 && Operators.CompareString(dsStockPackType.Tables[0].PrimaryKey[0].ColumnName.ToLower(CultureInfo.InvariantCulture), IDField.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			DataRow dataRow = dsStockPackType.Tables[0].Rows.Find(checked(StockPackTypeID + 1));
			if (dataRow != null && dataRow.RowState != DataRowState.Detached && dataRow.RowState != DataRowState.Deleted && !dataRow.IsNull(ParentIDField) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[ParentIDField])) == StockPackTypeID)
			{
				return new DataRow[1] { dataRow };
			}
			return dsStockPackType.Tables[0].Select(ParentIDField + " = " + Conversions.ToString(StockPackTypeID));
		}
		return dsStockPackType.Tables[0].Select(ParentIDField + " = " + Conversions.ToString(StockPackTypeID));
	}
}
