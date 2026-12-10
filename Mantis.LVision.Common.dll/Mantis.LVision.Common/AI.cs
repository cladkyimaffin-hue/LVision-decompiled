using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class AI
{
	public class CInputInfo
	{
		public double Quantity;

		public string SerialNumber;

		public double QuantityLength;

		public int LengthItemUnitID;

		public int LengthUnitID;

		public double QuantityArea;

		public int AreaItemUnitID;

		public int AreaUnitID;

		public double QuantityWeight;

		public int WeightItemUnitID;

		public int WeightUnitID;

		public double QuantityVolume;

		public int VolumeItemUnitID;

		public int VolumeUnitID;

		public CInputInfo Copy()
		{
			CInputInfo cInputInfo = new CInputInfo();
			cInputInfo.SerialNumber = SerialNumber;
			cInputInfo.AreaItemUnitID = AreaItemUnitID;
			cInputInfo.AreaUnitID = AreaUnitID;
			cInputInfo.LengthItemUnitID = LengthItemUnitID;
			cInputInfo.LengthUnitID = LengthUnitID;
			cInputInfo.VolumeItemUnitID = VolumeItemUnitID;
			cInputInfo.VolumeUnitID = VolumeUnitID;
			cInputInfo.WeightItemUnitID = WeightItemUnitID;
			cInputInfo.WeightUnitID = WeightUnitID;
			cInputInfo.Quantity = Quantity;
			cInputInfo.QuantityArea = QuantityArea;
			cInputInfo.QuantityLength = QuantityLength;
			cInputInfo.QuantityVolume = QuantityVolume;
			cInputInfo.QuantityWeight = QuantityWeight;
			return cInputInfo;
		}

		public void Clear()
		{
			AreaItemUnitID = 0;
			AreaUnitID = 0;
			LengthItemUnitID = 0;
			LengthUnitID = 0;
			VolumeItemUnitID = 0;
			VolumeUnitID = 0;
			WeightItemUnitID = 0;
			WeightUnitID = 0;
			Quantity = 0.0;
			QuantityArea = 0.0;
			QuantityLength = 0.0;
			SerialNumber = string.Empty;
			QuantityVolume = 0.0;
			QuantityWeight = 0.0;
		}
	}

	private enum BarcodeField
	{
		SSCC = 1,
		ProductCode = 2,
		SecondaryCode = 3,
		Height = 4,
		Length = 5,
		Width = 6,
		GrossWeight = 7,
		Quantity = 8,
		StockAttribute = 10,
		ProductBarcode = 11,
		ContainerPackType = 12,
		QtyLength = 13,
		QtySurface = 14,
		QtyWeight = 15,
		QtyVolume = 16,
		SerialNumber = 17
	}

	public class BarCodeData
	{
		private CInputInfo m_InputInfo;

		private int m_productID;

		private int m_PackTypeID;

		private DataSet m_dsBarcodeAttributeValues;

		public string SSCC;

		public string ProductCode;

		public double Height;

		public double Length;

		public double Width;

		public double GrossWeight;

		public double Quantity;

		public CAttributesValues[] StockAttribute;

		public string ContainerPackTypeCode;

		public double QtyLength;

		public int LengthUnitID;

		public double QtyArea;

		public int AreaUnitID;

		public double QtyWeight;

		public int WeightUnitID;

		public double QtyVolume;

		public int VolumeUnitID;

		public string SerialNumber;

		public CInputInfo InputInfo => m_InputInfo;

		public int ProductID
		{
			get
			{
				return m_productID;
			}
			set
			{
				m_productID = value;
			}
		}

		public int PackTypeID
		{
			get
			{
				return m_PackTypeID;
			}
			set
			{
				m_PackTypeID = value;
			}
		}

		public DataSet AttributeValues
		{
			get
			{
				return m_dsBarcodeAttributeValues;
			}
			set
			{
				m_dsBarcodeAttributeValues = value;
			}
		}

		public BarCodeData()
		{
			m_InputInfo = new CInputInfo();
		}
	}

	private struct BarcodeLayoutInfo
	{
		public int UsePatternMatchingLED;

		public DataSet Items;
	}

	public static BarCodeData ProcessBarcode(ILVisionForm frmParent, string sBarcode, int depositorID, ref bool bCancel, ref string[] BarcodeStrings, string code = null, string description = null)
	{
		BarCodeData pData = null;
		BarcodeLayoutInfo[] array = null;
		string pattern = "";
		string text = "";
		checked
		{
			try
			{
				WsProduct wsProduct = new WsProduct();
				WsDepositors wsDepositors = new WsDepositors();
				bool flag = false;
				if (depositorID > 0)
				{
					DataSet dataSet = wsDepositors.OpenDepositorBarcodeLayoutInfo(depositorID, frmParent);
					if (!DatasetExtensions.IsEmpty(dataSet))
					{
						DataRow[] array2 = dataSet.Tables[0].Select("dbl_BarcodeLayoutID IS NOT NULL");
						foreach (DataRow dataRow in array2)
						{
							DataSet dataSet2 = wsProduct.OpenBarcodeLayoutItem(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow["dbl_BarcodeLayoutID"])), frmParent);
							if (!DatasetExtensions.IsEmpty(dataSet2))
							{
								array = ((array != null) ? ((BarcodeLayoutInfo[])Utils.CopyArray(array, new BarcodeLayoutInfo[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1])) : new BarcodeLayoutInfo[1]);
								array[Microsoft.VisualBasic.Information.UBound(array)].Items = dataSet2.Copy();
								if (!dataRow.IsNull("dep_UsePatternMatchingLED"))
								{
									array[Microsoft.VisualBasic.Information.UBound(array)].UsePatternMatchingLED = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow["dep_UsePatternMatchingLED"]));
								}
							}
						}
					}
				}
				else if (frmParent.Parameters["sys_AlwaysScanBarcodesLED"] != null && Convert.ToInt32(RuntimeHelpers.GetObjectValue(frmParent.Parameters["sys_AlwaysScanBarcodesLED"])) == 1)
				{
					DataSet dataSet2 = wsProduct.OpenBarcodeLayoutItem(-1, frmParent);
					if (!DatasetExtensions.IsEmpty(dataSet2))
					{
						array = new BarcodeLayoutInfo[1];
						array[Microsoft.VisualBasic.Information.UBound(array)].Items = dataSet2.Copy();
						if (frmParent.Parameters["sys_UsePatternMatchingLED"] != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(frmParent.Parameters["sys_UsePatternMatchingLED"])))
						{
							array[Microsoft.VisualBasic.Information.UBound(array)].UsePatternMatchingLED = Convert.ToInt32(RuntimeHelpers.GetObjectValue(frmParent.Parameters["sys_UsePatternMatchingLED"]));
						}
						else
						{
							array[Microsoft.VisualBasic.Information.UBound(array)].UsePatternMatchingLED = 0;
						}
						if (array[Microsoft.VisualBasic.Information.UBound(array)].UsePatternMatchingLED == 0 && array[Microsoft.VisualBasic.Information.UBound(array)].Items.Tables[0].Rows.Count > 1)
						{
							flag = true;
						}
					}
				}
				if (array != null)
				{
					if (sBarcode.StartsWith("]C1"))
					{
						sBarcode = sBarcode.Remove(0, 3);
					}
					if (BarcodeStrings == null)
					{
						BarcodeStrings = new string[1];
					}
					else
					{
						BarcodeStrings = (string[])Utils.CopyArray(BarcodeStrings, new string[Microsoft.VisualBasic.Information.UBound(BarcodeStrings) + 1 + 1]);
					}
					BarcodeStrings[Microsoft.VisualBasic.Information.UBound(BarcodeStrings)] = sBarcode;
					wsProduct = new WsProduct();
					int num = array.Length - 1;
					for (int j = 0; j <= num; j++)
					{
						bool flag2 = array[j].UsePatternMatchingLED == 1;
						DataSet dataSet2 = array[j].Items.Copy();
						DataSet dataSet3;
						if (flag2)
						{
							dataSet3 = dataSet2.Clone();
							foreach (DataRow row in dataSet2.Tables[0].Rows)
							{
								if (row.IsNull("bal_Pattern") || Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["bal_Pattern"])), string.Empty, TextCompare: false) == 0 || !Regex.IsMatch(sBarcode, Conversions.ToString(row["bal_Pattern"]).TrimEnd()))
								{
									continue;
								}
								if (!row.IsNull("bal_ReplaceFormat"))
								{
									pattern = Conversions.ToString(row["bal_Pattern"]).TrimEnd();
									text = Conversions.ToString(row["bal_ReplaceFormat"]).TrimEnd();
									if (!string.Empty.Equals(text))
									{
										text = Regex.Unescape(text);
									}
								}
								dataSet3.Merge(new DataRow[1] { row });
							}
							if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
							{
								sBarcode = Regex.Replace(sBarcode, pattern, text);
							}
						}
						else
						{
							dataSet3 = dataSet2;
						}
						if (!flag)
						{
							DataRow[] array3 = dataSet3.Tables[0].Select("bal_UseAILED = 0 OR bal_UseAILED IS NULL");
							foreach (DataRow dataRow in array3)
							{
								if (dataRow.IsNull("bfd_Code") || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow["bli_Size"]), 0))) <= 0 || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow["bli_FromPosition"]), 0))) <= 0)
								{
									continue;
								}
								try
								{
									int startIndex = Conversions.ToInteger(dataRow["bli_FromPosition"]) - 1;
									int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow["bli_Size"]));
									string text2 = sBarcode.Substring(startIndex);
									if (text2.Length >= num2)
									{
										text2 = text2.Substring(0, num2);
									}
									text2 = text2.Trim();
									if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
									{
										ProcessIdentifier(frmParent, text2, dataRow, ref pData, "bli_ID", "bli_StockAttributeID", "bli_Format", "bli_YesValue", "bli_WeightUnitID", "bli_LengthUnitID", "bli_AreaUnitID", "bli_VolumeUnitID");
									}
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ProjectData.ClearProjectError();
								}
							}
						}
						while (Operators.CompareString(sBarcode, string.Empty, TextCompare: false) != 0)
						{
							string left = sBarcode;
							DataRow[] array4 = dataSet3.Tables[0].Select("bal_UseAILED = 1");
							foreach (DataRow dataRow in array4)
							{
								if (dataRow.IsNull("api_Code") || dataRow.IsNull("bfd_Code") || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataRow["bli_Size"]), 0))) <= 0)
								{
									continue;
								}
								string text3 = Convert.ToString(RuntimeHelpers.GetObjectValue(dataRow["api_Code"]));
								if (!sBarcode.StartsWith(text3))
								{
									continue;
								}
								try
								{
									int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow["bli_Size"]));
									int num3 = sBarcode.IndexOf('\u001d');
									int num4;
									if (num3 >= 0 && num3 - text3.Length <= num2)
									{
										num2 = num3 - text3.Length;
										num4 = 1;
									}
									else
									{
										num4 = 0;
									}
									string text2 = sBarcode.Substring(text3.Length);
									if (text2.Length >= num2)
									{
										text2 = text2.Substring(0, num2);
										sBarcode = sBarcode.Substring(text3.Length + num2 + num4);
									}
									else
									{
										sBarcode = string.Empty;
									}
									text2 = text2.Trim();
									if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
									{
										ProcessIdentifier(frmParent, text2, dataRow, ref pData, "bli_ID", "bli_StockAttributeID", "bli_Format", "bli_YesValue", "bli_WeightUnitID", "bli_LengthUnitID", "bli_AreaUnitID", "bli_VolumeUnitID");
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									ProjectData.ClearProjectError();
								}
							}
							if (Operators.CompareString(left, sBarcode, TextCompare: false) == 0)
							{
								break;
							}
						}
						if (flag2 && !DatasetExtensions.IsEmpty(dataSet3))
						{
							break;
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw;
			}
			finally
			{
			}
			FixInputInfo(pData, frmParent);
			return pData;
		}
	}

	public static BarCodeData ProcessSSCC(ILVisionForm frmParent, string sBarcode, int supplierID, ref string[] BarcodeStrings)
	{
		BarCodeData pData = null;
		bool flag = false;
		checked
		{
			try
			{
				WsSupplier wsSupplier = new WsSupplier();
				DataSet dataSet = wsSupplier.OpenSupplierLayoutItemBySupplierID(supplierID, frmParent);
				if (DatasetExtensions.IsEmpty(dataSet))
				{
					DataSet dataSet2 = wsSupplier.OpenSupplierByID(supplierID, frmParent);
					if (DatasetExtensions.IsEmpty(dataSet2))
					{
						return null;
					}
					if (!dataSet2.Tables[0].Columns.Contains("spl_UseCommonLayoutLED"))
					{
						dataSet2.Dispose();
						return null;
					}
					flag = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["spl_UseCommonLayoutLED"]), 0))) == 1;
					dataSet2.Dispose();
				}
				if (supplierID > 0 && flag)
				{
					dataSet = wsSupplier.OpenSupplierLayoutItemBySupplierID(-1, frmParent);
				}
				if (DatasetExtensions.IsEmpty(dataSet))
				{
					dataSet.Dispose();
					return null;
				}
				int num = ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["spl_LayoutWithAILED"]), 0))) == 0) ? 1 : Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["spl_LayoutLines"]), 1))));
				if (num > 4)
				{
					num = 4;
				}
				bool flag2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["spl_LayoutWithAILED"]), 0))) == 1;
				if (sBarcode.StartsWith("]C1"))
				{
					sBarcode = sBarcode.Remove(0, 3);
				}
				if (BarcodeStrings == null)
				{
					BarcodeStrings = new string[1];
				}
				else
				{
					BarcodeStrings = (string[])Utils.CopyArray(BarcodeStrings, new string[Microsoft.VisualBasic.Information.UBound(BarcodeStrings) + 1 + 1]);
				}
				BarcodeStrings[Microsoft.VisualBasic.Information.UBound(BarcodeStrings)] = sBarcode;
				WsProduct wsProduct = new WsProduct();
				if (!flag2)
				{
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						if (row.IsNull("bfd_Code") || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row["sli_Size"]), 0))) <= 0 || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row["sli_FromPosition"]), 0))) <= 0)
						{
							continue;
						}
						try
						{
							int startIndex = Conversions.ToInteger(row["sli_FromPosition"]) - 1;
							int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["sli_Size"]));
							string text = sBarcode.Substring(startIndex);
							if (text.Length >= num2)
							{
								text = text.Substring(0, num2);
							}
							text = text.Trim();
							if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
							{
								ProcessIdentifier(frmParent, text, row, ref pData, "sli_ID", "sli_StockAttributeID", "sli_Format", "sli_YesValue", "sli_WeightUnitID", "sli_LengthUnitID", "sli_AreaUnitID", "sli_VolumeUnitID");
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
				else
				{
					while (Operators.CompareString(sBarcode, string.Empty, TextCompare: false) != 0)
					{
						string left = sBarcode;
						foreach (DataRow row2 in dataSet.Tables[0].Rows)
						{
							if (row2.IsNull("api_Code") || row2.IsNull("bfd_Code") || Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row2["sli_Size"]), 0))) <= 0)
							{
								continue;
							}
							string text2 = Convert.ToString(RuntimeHelpers.GetObjectValue(row2["api_Code"]));
							if (!sBarcode.StartsWith(text2))
							{
								continue;
							}
							try
							{
								int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["sli_Size"]));
								int num3 = sBarcode.IndexOf('\u001d');
								int num4;
								if (num3 >= 0 && num3 - text2.Length <= num2)
								{
									num2 = num3 - text2.Length;
									num4 = 1;
								}
								else
								{
									num4 = 0;
								}
								string text = sBarcode.Substring(text2.Length);
								if (text.Length >= num2)
								{
									text = text.Substring(0, num2);
									sBarcode = sBarcode.Substring(text2.Length + num2 + num4);
								}
								else
								{
									sBarcode = string.Empty;
								}
								text = text.Trim();
								if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
								{
									ProcessIdentifier(frmParent, text, row2, ref pData);
								}
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
						}
						if (Operators.CompareString(left, sBarcode, TextCompare: false) == 0)
						{
							break;
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw;
			}
			return pData;
		}
	}

	private static void AddDecimalSeparator(ref string sResult, DataRow row)
	{
		bool flag = false;
		if (row.Table.Columns.Contains("Api_FollowedByDecimalLED") && !row.IsNull("Api_FollowedByDecimalLED") && Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["Api_FollowedByDecimalLED"])), "1", TextCompare: false) == 0)
		{
			flag = true;
		}
		if (flag)
		{
			int num = Convert.ToInt32(sResult.Substring(0, 1));
			sResult = sResult.Substring(1);
			if (sResult.Length >= num)
			{
				sResult = sResult.Insert(checked(sResult.Length - num), Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
			}
		}
	}

	private static void ProcessIdentifier(ILVisionForm frmParent, string sResult, DataRow row, ref BarCodeData pData, string Field_ID = "sli_ID", string Field_StockAttributeID = "sli_StockAttributeID", string Field_Format = "sli_Format", string Field_YesValue = "sli_YesValue", string Field_WeightUnitID = "", string Field_LengthUnitID = "", string Field_AreaUnitID = "", string Field_VolumeUnitID = "", bool bIgnoreBarcodeAltQty = false)
	{
		string text = null;
		if (row.Table.Columns.Contains("sli_TransformSQL") && !row.IsNull("sli_TransformSQL") && Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["sli_TransformSQL"])), string.Empty, TextCompare: false) != 0)
		{
			text = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sli_TransformSQL"]));
		}
		else if (row.Table.Columns.Contains("bli_TransformSQL") && !row.IsNull("bli_TransformSQL") && Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["bli_TransformSQL"])), string.Empty, TextCompare: false) != 0)
		{
			text = Convert.ToString(RuntimeHelpers.GetObjectValue(row["bli_TransformSQL"]));
		}
		if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(TransformField(frmParent, text, sResult));
			if (objectValue != null)
			{
				sResult = Conversions.ToString(objectValue);
			}
		}
		bool flag = (bIgnoreBarcodeAltQty ? true : false);
		if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 7)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.GrossWeight = double.Parse(sResult, NumberStyles.Any);
			}
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 4)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.Height = double.Parse(sResult, NumberStyles.Any);
			}
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 5)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.Length = double.Parse(sResult, NumberStyles.Any);
			}
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 11)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.ProductCode = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 12)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.ContainerPackTypeCode = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 2)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.ProductCode = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 8)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.Quantity = double.Parse(sResult, NumberStyles.Any);
			}
		}
		else if (!flag && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 13)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.QtyLength = double.Parse(sResult, NumberStyles.Any);
				if (Operators.CompareString(Field_LengthUnitID, string.Empty, TextCompare: false) != 0 && row.Table.Columns.Contains(Field_LengthUnitID))
				{
					pData.LengthUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row[Field_LengthUnitID]), 0)));
				}
			}
		}
		else if (!flag && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 14)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.QtyArea = double.Parse(sResult, NumberStyles.Any);
				if (Operators.CompareString(Field_AreaUnitID, string.Empty, TextCompare: false) != 0 && row.Table.Columns.Contains(Field_AreaUnitID))
				{
					pData.AreaUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row[Field_AreaUnitID]), 0)));
				}
			}
		}
		else if (!flag && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 15)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.QtyWeight = double.Parse(sResult, NumberStyles.Any);
				if (Operators.CompareString(Field_WeightUnitID, string.Empty, TextCompare: false) != 0 && row.Table.Columns.Contains(Field_WeightUnitID))
				{
					pData.WeightUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row[Field_WeightUnitID]), 0)));
				}
			}
		}
		else if (!flag && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 16)
		{
			if (Versioned.IsNumeric(sResult))
			{
				if (pData == null)
				{
					pData = new BarCodeData();
				}
				AddDecimalSeparator(ref sResult, row);
				pData.QtyVolume = double.Parse(sResult, NumberStyles.Any);
				if (Operators.CompareString(Field_VolumeUnitID, string.Empty, TextCompare: false) != 0 && row.Table.Columns.Contains(Field_VolumeUnitID))
				{
					pData.VolumeUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(IsFieldNull(RuntimeHelpers.GetObjectValue(row[Field_VolumeUnitID]), 0)));
				}
			}
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 3)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.ProductCode = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 17)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.SerialNumber = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 1)
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			pData.SSCC = sResult;
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 10 && !row.IsNull(Field_StockAttributeID))
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			if (pData.StockAttribute == null)
			{
				pData.StockAttribute = new CAttributesValues[1];
			}
			else
			{
				ref CAttributesValues[] stockAttribute = ref pData.StockAttribute;
				stockAttribute = (CAttributesValues[])Utils.CopyArray(stockAttribute, new CAttributesValues[checked(Microsoft.VisualBasic.Information.UBound(pData.StockAttribute) + 1 + 1)]);
			}
			pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[Field_StockAttributeID]));
			if (!row.IsNull(Field_Format))
			{
				if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_DATE, TextCompare: false) == 0)
				{
					try
					{
						ReplaceZeroDate(ref sResult, Conversions.ToString(row[Field_Format]));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(DateTime.ParseExact(sResult, Conversions.ToString(row[Field_Format]), Thread.CurrentThread.CurrentCulture));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Strings.Format(Conversions.ToDate(pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue), "yyyy-MM-dd");
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = "";
						ProjectData.ClearProjectError();
						return;
					}
				}
				if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_DATETIME, TextCompare: false) == 0)
				{
					try
					{
						ReplaceZeroDate(ref sResult, Conversions.ToString(row[Field_Format]));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(DateTime.ParseExact(sResult, Conversions.ToString(row[Field_Format]), Thread.CurrentThread.CurrentCulture));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Strings.Format(Conversions.ToDate(pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue), "yyyy-MM-dd HH:mm:ss");
						return;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = "";
						ProjectData.ClearProjectError();
						return;
					}
				}
				if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_TIME, TextCompare: false) == 0)
				{
					ReplaceZeroDate(ref sResult, Conversions.ToString(row[Field_Format]));
					if (DateTime.TryParse(sResult, out var result))
					{
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Strings.Format(result.Hour, "00") + ":" + Strings.Format(result.Minute, "00") + ":" + Strings.Format(result.Second, "00");
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
					}
					else
					{
						pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = "";
					}
				}
				else if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_NUMERIC, TextCompare: false) == 0)
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(double.Parse(sResult, NumberStyles.Any));
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				}
				else
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = sResult;
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				}
				return;
			}
			if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_BOOLEAN, TextCompare: false) == 0)
			{
				if (Operators.CompareString(sResult, Convert.ToString(RuntimeHelpers.GetObjectValue(row[Field_YesValue])), TextCompare: false) == 0)
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = "1";
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				}
				else
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(0);
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				}
				return;
			}
			if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_TIME, TextCompare: false) == 0)
			{
				if (DateTime.TryParse(sResult, out var result2))
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Strings.Format(result2.Hour, "00") + ":" + Strings.Format(result2.Minute, "00") + ":" + Strings.Format(result2.Second, "00");
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				}
				else
				{
					pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = "";
				}
				return;
			}
			if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_LIST, TextCompare: false) == 0)
			{
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeCode = sResult;
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = sResult;
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
				WsProduct wsProduct = new WsProduct();
				DataSet dataSet = ((!row.Table.Columns.Contains("sli_ID")) ? wsProduct.OpenBarcodeFieldListBarcode(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bli_ID"])), frmParent) : wsProduct.OpenBarcodeFieldList(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[Field_ID])), frmParent));
				{
					foreach (DataRow row2 in dataSet.Tables[0].Rows)
					{
						if (Operators.CompareString(Conversions.ToString(row2["bfl_Value"]).ToLower(), sResult.ToLower(), TextCompare: false) == 0)
						{
							pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeCode = Convert.ToString(RuntimeHelpers.GetObjectValue(row2["sal_Code"]));
							pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(RuntimeHelpers.GetObjectValue(row2["sal_Value"]));
							break;
						}
					}
					return;
				}
			}
			if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(row["att_Code"])), Constants.ATTR_NUMERIC, TextCompare: false) == 0)
			{
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = Convert.ToString(double.Parse(sResult, NumberStyles.Any));
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
			}
			else
			{
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeValue = sResult;
				pData.StockAttribute[Microsoft.VisualBasic.Information.UBound(pData.StockAttribute)].AttributeName = Convert.ToString(RuntimeHelpers.GetObjectValue(row["sat_Name"]));
			}
		}
		else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["bfd_Code"])) == 6 && Versioned.IsNumeric(sResult))
		{
			if (pData == null)
			{
				pData = new BarCodeData();
			}
			AddDecimalSeparator(ref sResult, row);
			pData.Length = double.Parse(sResult, NumberStyles.Any);
		}
	}

	private static object TransformField(ILVisionForm frm, string Content, string InputText)
	{
		if (Operators.CompareString(Content, string.Empty, TextCompare: false) == 0 || frm == null)
		{
			return null;
		}
		string text = Content;
		text = text.Replace("${INPUT}", InputText);
		if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
		{
			text = text.Trim();
		}
		if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
		{
			WsDepositors wsDepositors = new WsDepositors();
			DataSet dataSet = wsDepositors.ExportRunSQL(text, frm);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0].IsNull(0))
				{
					return null;
				}
				return dataSet.Tables[0].Rows[0][0];
			}
		}
		return null;
	}

	private static void ReplaceZeroDate(ref string sresult, string sformat)
	{
		if (Operators.CompareString(sresult, string.Empty, TextCompare: false) == 0 || Operators.CompareString(sformat, string.Empty, TextCompare: false) == 0)
		{
			return;
		}
		int num = sformat.IndexOf("dd");
		if (num < 0 || sresult.Length < checked(num + 2) || Operators.CompareString(sresult.Substring(num, 2), "00", TextCompare: false) != 0 || Operators.CompareString(sresult, "000000", TextCompare: false) == 0)
		{
			return;
		}
		string value = "31";
		string text = sresult.Remove(num, 2);
		text = text.Insert(num, value);
		try
		{
			string text2 = Convert.ToString(DateTime.ParseExact(text, sformat, Thread.CurrentThread.CurrentCulture));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			value = "30";
			text = sresult.Remove(num, 2);
			text = text.Insert(num, value);
			try
			{
				string text2 = Convert.ToString(DateTime.ParseExact(text, sformat, Thread.CurrentThread.CurrentCulture));
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				value = "29";
				text = sresult.Remove(num, 2);
				text = text.Insert(num, value);
				try
				{
					string text2 = Convert.ToString(DateTime.ParseExact(text, sformat, Thread.CurrentThread.CurrentCulture));
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					value = "28";
					text = sresult.Remove(num, 2);
					text = text.Insert(num, value);
					try
					{
						string text2 = Convert.ToString(DateTime.ParseExact(text, sformat, Thread.CurrentThread.CurrentCulture));
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						text = sresult;
						ProjectData.ClearProjectError();
					}
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
		sresult = text;
	}

	public static void FixInputInfo(BarCodeData pBarCodeData, ILVisionForm frm)
	{
		if (pBarCodeData == null || pBarCodeData.ProductID <= 0)
		{
			return;
		}
		WsProduct wsProduct = new WsProduct();
		wsUnit wsUnit2 = new wsUnit();
		DataSet dataSet;
		if (Operators.CompareString(pBarCodeData.ContainerPackTypeCode, string.Empty, TextCompare: false) != 0)
		{
			dataSet = wsProduct.OpenItemUnitByCode(pBarCodeData.ProductID, pBarCodeData.ContainerPackTypeCode, frm);
			if (!DatasetExtensions.IsEmpty(dataSet))
			{
				pBarCodeData.PackTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["itu_ID"]));
			}
		}
		pBarCodeData.InputInfo.Quantity = pBarCodeData.Quantity;
		dataSet = null;
		if (pBarCodeData.WeightUnitID > 0)
		{
			pBarCodeData.InputInfo.WeightUnitID = pBarCodeData.WeightUnitID;
			if (dataSet == null)
			{
				dataSet = wsProduct.OpenItemUnit(pBarCodeData.ProductID, frm);
			}
			DataRow[] array = dataSet.Tables[0].Select("itu_UnitID = " + Conversions.ToString(pBarCodeData.WeightUnitID));
			if (array.Length > 0)
			{
				pBarCodeData.InputInfo.WeightItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
			}
			else
			{
				array = dataSet.Tables[0].Select("dim_Code = '" + Conversions.ToString(Constants.DIM_WEIGHT) + "'");
				if (array.Length > 0)
				{
					DataSet dataSet2 = wsUnit2.OpenUnit(pBarCodeData.WeightUnitID, frm);
					DataSet dataSet3 = wsUnit2.OpenUnit(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_UnitID"])), frm);
					int digits = ((!dataSet3.Tables[0].Rows[0].IsNull("unt_Rounding")) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Rounding"])) : 0);
					pBarCodeData.InputInfo.WeightItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
					pBarCodeData.QtyWeight = Math.Round(pBarCodeData.QtyWeight * (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_ConvExponent"])))) / (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_ConvExponent"])))), digits);
				}
			}
		}
		if (pBarCodeData.AreaUnitID > 0)
		{
			pBarCodeData.InputInfo.AreaItemUnitID = pBarCodeData.AreaUnitID;
			if (dataSet == null)
			{
				dataSet = wsProduct.OpenItemUnit(pBarCodeData.ProductID, frm);
			}
			DataRow[] array = dataSet.Tables[0].Select("itu_UnitID = " + Conversions.ToString(pBarCodeData.AreaUnitID));
			if (array.Length > 0)
			{
				pBarCodeData.InputInfo.AreaItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
			}
			else
			{
				array = dataSet.Tables[0].Select("dim_Code = '" + Conversions.ToString(Constants.DIM_AREA) + "'");
				if (array.Length > 0)
				{
					DataSet dataSet2 = wsUnit2.OpenUnit(pBarCodeData.AreaUnitID, frm);
					DataSet dataSet3 = wsUnit2.OpenUnit(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_UnitID"])), frm);
					int digits = ((!dataSet3.Tables[0].Rows[0].IsNull("unt_Rounding")) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Rounding"])) : 0);
					pBarCodeData.InputInfo.AreaItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
					pBarCodeData.QtyArea = Math.Round(pBarCodeData.QtyArea * (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_ConvExponent"])))) / (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_ConvExponent"])))), digits);
				}
			}
		}
		if (pBarCodeData.LengthUnitID > 0)
		{
			pBarCodeData.InputInfo.LengthUnitID = pBarCodeData.LengthUnitID;
			if (dataSet == null)
			{
				dataSet = wsProduct.OpenItemUnit(pBarCodeData.ProductID, frm);
			}
			DataRow[] array = dataSet.Tables[0].Select("itu_UnitID = " + Conversions.ToString(pBarCodeData.LengthUnitID));
			if (array.Length > 0)
			{
				pBarCodeData.InputInfo.LengthItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
			}
			else
			{
				array = dataSet.Tables[0].Select("dim_Code = '" + Conversions.ToString(Constants.DIM_LENGTH) + "'");
				if (array.Length > 0)
				{
					DataSet dataSet2 = wsUnit2.OpenUnit(pBarCodeData.LengthUnitID, frm);
					DataSet dataSet3 = wsUnit2.OpenUnit(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_UnitID"])), frm);
					int digits = ((!dataSet3.Tables[0].Rows[0].IsNull("unt_Rounding")) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Rounding"])) : 0);
					pBarCodeData.InputInfo.LengthItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
					pBarCodeData.QtyLength = Math.Round(pBarCodeData.QtyLength * (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_ConvExponent"])))) / (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_ConvExponent"])))), digits);
				}
			}
		}
		if (pBarCodeData.VolumeUnitID > 0)
		{
			pBarCodeData.InputInfo.VolumeUnitID = pBarCodeData.VolumeUnitID;
			if (dataSet == null)
			{
				dataSet = wsProduct.OpenItemUnit(pBarCodeData.ProductID, frm);
			}
			DataRow[] array = dataSet.Tables[0].Select("itu_UnitID = " + Conversions.ToString(pBarCodeData.VolumeUnitID));
			if (array.Length > 0)
			{
				pBarCodeData.InputInfo.VolumeItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
			}
			else
			{
				array = dataSet.Tables[0].Select("dim_Code = '" + Conversions.ToString(Constants.DIM_VOLUME) + "'");
				if (array.Length > 0)
				{
					DataSet dataSet2 = wsUnit2.OpenUnit(pBarCodeData.VolumeUnitID, frm);
					DataSet dataSet3 = wsUnit2.OpenUnit(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_UnitID"])), frm);
					int digits = ((!dataSet3.Tables[0].Rows[0].IsNull("unt_Rounding")) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Rounding"])) : 0);
					pBarCodeData.InputInfo.VolumeItemUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["itu_ID"]));
					pBarCodeData.QtyVolume = Math.Round(pBarCodeData.QtyVolume * (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["unt_ConvExponent"])))) / (Convert.ToDouble(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_Conversion"]))) * Math.Pow(10.0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[0]["unt_ConvExponent"])))), digits);
				}
			}
		}
		pBarCodeData.InputInfo.QuantityArea = pBarCodeData.QtyArea;
		pBarCodeData.InputInfo.QuantityLength = pBarCodeData.QtyLength;
		pBarCodeData.InputInfo.SerialNumber = pBarCodeData.SerialNumber;
		pBarCodeData.InputInfo.QuantityVolume = pBarCodeData.QtyVolume;
		pBarCodeData.InputInfo.QuantityWeight = pBarCodeData.QtyWeight;
		if (!DatasetExtensions.IsEmpty(pBarCodeData.AttributeValues) || pBarCodeData.StockAttribute == null || pBarCodeData.StockAttribute.Length <= 0)
		{
			return;
		}
		WsAttributes wsAttributes = new WsAttributes();
		WsSchemas wsSchemas = new WsSchemas();
		pBarCodeData.AttributeValues = wsSchemas.Open(frm, "V_BarcodeAttributeValues");
		checked
		{
			int num = pBarCodeData.StockAttribute.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (pBarCodeData.StockAttribute[i].AttributeID > 0)
				{
					DataSet dataSet4 = wsAttributes.OpenStockAttributesByID(pBarCodeData.StockAttribute[i].AttributeID, frm);
					if (!DatasetExtensions.IsEmpty(dataSet4))
					{
						DataRow dataRow = pBarCodeData.AttributeValues.Tables[0].NewRow();
						dataRow["bav_ID"] = -(i + 1);
						dataRow["ProductID"] = pBarCodeData.ProductID;
						dataRow["bav_ProductBarcodeID"] = -1;
						dataRow["bav_StockAttributeID"] = pBarCodeData.StockAttribute[i].AttributeID;
						dataRow["bav_StockAttributeCode"] = pBarCodeData.StockAttribute[i].AttributeCode;
						dataRow["bav_StockAttributeValue"] = pBarCodeData.StockAttribute[i].AttributeValue;
						dataRow["bav_DomainID"] = frm.DomainID;
						dataRow["sat_Code"] = RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["sat_Code"]);
						dataRow["sat_name"] = RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["sat_Name"]);
						dataRow["att_Code"] = RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["Code"]);
						pBarCodeData.AttributeValues.Tables[0].Rows.Add(dataRow);
					}
				}
			}
		}
	}

	private static object IsFieldNull(object value, object defaultValue)
	{
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultValue;
		}
		return value;
	}
}
