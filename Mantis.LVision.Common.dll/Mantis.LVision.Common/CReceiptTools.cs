#define TRACE
using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CReceiptTools
{
	public static DataSet GetFilteredDataset(DataSet dsLogStock, string primaryKey = "lsp_ID", string packTypeField = "lsp_ItemUnitID")
	{
		int[] array = null;
		int[] array2 = null;
		int[] array3 = null;
		checked
		{
			try
			{
				DataSet dataSet = dsLogStock.Clone();
				foreach (DataRow row in dsLogStock.Tables[0].Rows)
				{
					if (array != null)
					{
						bool flag = false;
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (Conversions.ToInteger(row["lsk_ToStockID"]) == array[i])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							array = (int[])Utils.CopyArray(array, new int[Information.UBound(array) + 1 + 1]);
							array[Information.UBound(array)] = Conversions.ToInteger(row["lsk_ToStockID"]);
						}
					}
					else
					{
						array = (int[])Utils.CopyArray(array, new int[1]);
						array[0] = Conversions.ToInteger(row["lsk_ToStockID"]);
					}
					if (array2 != null)
					{
						bool flag = false;
						int num2 = array2.Length - 1;
						for (int i = 0; i <= num2; i++)
						{
							if (Conversions.ToInteger(row[packTypeField]) == array2[i])
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							array2 = (int[])Utils.CopyArray(array2, new int[Information.UBound(array2) + 1 + 1]);
							array2[Information.UBound(array2)] = Conversions.ToInteger(row[packTypeField]);
						}
					}
					else
					{
						array2 = (int[])Utils.CopyArray(array2, new int[1]);
						array2[0] = Conversions.ToInteger(row[packTypeField]);
					}
				}
				string text = string.Empty;
				if (dsLogStock.Tables[0].Columns.Contains("lsp_ReceiptItemID"))
				{
					foreach (DataRow row2 in dsLogStock.Tables[0].Rows)
					{
						int num3;
						if (row2.IsNull("lsp_ReceiptItemID"))
						{
							num3 = -9999999;
						}
						else
						{
							num3 = Conversions.ToInteger(row2["lsp_ReceiptItemID"]);
							text = "lsp_ReceiptItemID";
						}
						if (array3 != null)
						{
							bool flag = false;
							int num4 = array3.Length - 1;
							for (int i = 0; i <= num4; i++)
							{
								if (num3 == array3[i])
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								array3 = (int[])Utils.CopyArray(array3, new int[Information.UBound(array3) + 1 + 1]);
								array3[Information.UBound(array3)] = num3;
							}
						}
						else
						{
							array3 = (int[])Utils.CopyArray(array3, new int[1]);
							array3[0] = num3;
						}
					}
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					array3 = null;
					if (dsLogStock.Tables[0].Columns.Contains("lsp_ReturnItemID"))
					{
						foreach (DataRow row3 in dsLogStock.Tables[0].Rows)
						{
							int num5;
							if (row3.IsNull("lsp_ReturnItemID"))
							{
								num5 = -9999999;
							}
							else
							{
								num5 = Conversions.ToInteger(row3["lsp_ReturnItemID"]);
								text = "lsp_ReturnItemID";
							}
							if (array3 != null)
							{
								bool flag = false;
								int num6 = array3.Length - 1;
								for (int i = 0; i <= num6; i++)
								{
									if (num5 == array3[i])
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									array3 = (int[])Utils.CopyArray(array3, new int[Information.UBound(array3) + 1 + 1]);
									array3[Information.UBound(array3)] = num5;
								}
							}
							else
							{
								array3 = (int[])Utils.CopyArray(array3, new int[1]);
								array3[0] = num5;
							}
						}
					}
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						array3 = null;
					}
				}
				if (array3 == null)
				{
					array3 = new int[1] { 0 };
				}
				if (array != null)
				{
					int num7 = array2.Length - 1;
					for (int j = 0; j <= num7; j++)
					{
						int num8 = array.Length - 1;
						for (int i = 0; i <= num8; i++)
						{
							if (dsLogStock.Tables[0].Select("lsk_ToStockID = " + Conversions.ToString(array[i]) + " And " + packTypeField + " = " + Conversions.ToString(array2[j])).Length <= 0)
							{
								continue;
							}
							int num9 = array3.Length - 1;
							for (int k = 0; k <= num9; k++)
							{
								string text2 = "lsk_ToStockID = " + Conversions.ToString(array[i]) + " And " + packTypeField + " = " + Conversions.ToString(array2[j]);
								if (array3[k] == -9999999 && Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
								{
									text2 = text2 + " AND " + text + " IS NULL ";
								}
								else if (array3[k] != 0 && Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
								{
									text2 = text2 + " AND " + text + " = " + Conversions.ToString(array3[k]);
								}
								DataRow[] array4 = dsLogStock.Tables[0].Select(text2, "lsk_ToStockID, " + primaryKey + " DESC");
								if (array4.Length <= 0)
								{
									continue;
								}
								DataRow dataRow2 = array4[0];
								if (Operators.CompareString(dataRow2["trt_Code"].ToString(), "AAAAAAAAA19", TextCompare: false) == 0)
								{
									if (decimal.Compare(Conversions.ToDecimal(dataRow2["lsp_Quantity"]), 0m) != 0)
									{
										dataSet.Merge(new DataRow[1] { dataRow2 });
									}
									continue;
								}
								int num10 = array4.Length - 1;
								for (int l = 1; l <= num10; l++)
								{
									AppendToRow("lsp_Quantity", array4[l], dataRow2);
									AppendToRow("lsk_CUQuantity", array4[l], dataRow2);
									if (dataRow2.Table.Columns.Contains("lsp_CUQuantity") && array4[l].Table.Columns.Contains("lsp_CUQuantity"))
									{
										AppendToRow("lsp_CUQuantity", array4[l], dataRow2);
									}
									AppendToRow("WeightQtyTotal", array4[l], dataRow2);
									AppendToRow("VolumeQtyTotal", array4[l], dataRow2);
									AppendToRow("AreaQtyTotal", array4[l], dataRow2);
									AppendToRow("LengthQtyTotal", array4[l], dataRow2);
									AppendToRow("WeightQty", array4[l], dataRow2);
									AppendToRow("VolumeQty", array4[l], dataRow2);
									AppendToRow("AreaQty", array4[l], dataRow2);
									AppendToRow("LengthQty", array4[l], dataRow2);
									ChangeRow("WeightQtyCode", "WeightQty", "WeightCode", dataRow2);
									ChangeRow("VolumeQtyCode", "VolumeQty", "VolumeCode", dataRow2);
									ChangeRow("LengthQtyCode", "LengthQty", "LengthCode", dataRow2);
									ChangeRow("AreaQtyCode", "AreaQty", "AreaCode", dataRow2);
									if (Operators.CompareString(array4[l]["trt_Code"].ToString(), "AAAAAAAAA19", TextCompare: false) == 0)
									{
										break;
									}
								}
								if (decimal.Compare(Conversions.ToDecimal(dataRow2["lsp_Quantity"]), 0m) != 0)
								{
									dataSet.Merge(new DataRow[1] { dataRow2 });
								}
							}
						}
					}
				}
				return dataSet;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Trace.WriteLine("GetFilteredDataset: \r\n\t" + ex2.Message + "\r\n\t" + ex2.StackTrace);
				throw;
			}
			finally
			{
			}
		}
	}

	private static void AppendToArray(object value, ref string[] arr)
	{
		if (arr == null)
		{
			arr = new string[1];
			arr[0] = Conversions.ToString(value);
			return;
		}
		checked
		{
			int num = arr.Length - 1;
			int i;
			for (i = 0; i <= num && Operators.CompareString(arr[i], Conversions.ToString(value), TextCompare: false) != 0; i++)
			{
			}
			if (i == arr.Length)
			{
				arr = (string[])Utils.CopyArray(arr, new string[Information.UBound(arr) + 1 + 1]);
				arr[Information.UBound(arr)] = Conversions.ToString(value);
			}
		}
	}

	private static void AppendToRow(string column, DataRow fromRow, DataRow toRow)
	{
		if (toRow.Table.Columns.Contains(column) && !fromRow.IsNull(column))
		{
			if (!toRow.IsNull(column))
			{
				toRow[column] = decimal.Add(Conversions.ToDecimal(toRow[column]), Conversions.ToDecimal(fromRow[column]));
			}
			else
			{
				toRow[column] = RuntimeHelpers.GetObjectValue(fromRow[column]);
			}
		}
	}

	private static void ChangeRow(string column1, string column2, string column3, DataRow Row)
	{
		if (Row.Table.Columns.Contains(column1) && Row.Table.Columns.Contains(column2) && Row.Table.Columns.Contains(column3) && !Row.IsNull(column1) && !Row.IsNull(column2) && !Row.IsNull(column2))
		{
			Row[column1] = Row[column2].ToString() + " " + Row[column3].ToString();
		}
	}
}
