using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class CheckOSS
{
	private class Items : List<Item>
	{
		public Item GetItem(int id)
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Item current = enumerator.Current;
					if (current.ids.IndexOf(id) >= 0)
					{
						return current;
					}
				}
			}
			return null;
		}

		public Item Append(DataSet ds)
		{
			List<int> list = new List<int>();
			foreach (DataRow row in ds.Tables[0].Rows)
			{
				list.Add(Conversions.ToInteger(row["spt_ID"]));
			}
			Item item = new Item
			{
				ids = list,
				ds = ds.Copy()
			};
			Add(item);
			return item;
		}

		public Item Append(List<int> ids, DataSet ds)
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Item current = enumerator.Current;
					foreach (int id in ids)
					{
						if (current.ids.IndexOf(id) >= 0)
						{
							return current;
						}
					}
				}
			}
			Item item = new Item
			{
				ids = ids,
				ds = ds.Copy()
			};
			Add(item);
			return item;
		}
	}

	private class Item
	{
		public List<int> ids;

		public DataSet ds;

		public Item()
		{
			ids = new List<int>();
		}
	}

	public static void Check(ILVisionForm args, IDbTransaction Transaction)
	{
		if (args.Info == null)
		{
			return;
		}
		WsDepositors wsDepositors = new WsDepositors();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		if (File.Exists(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}IgnoreOSSErrors.txt"))
		{
			return;
		}
		StringBuilder StockIDs = new StringBuilder("");
		if (args.Info.UpdatedTables != null)
		{
			foreach (UpdatedTableType updatedTable in args.Info.UpdatedTables)
			{
				if (updatedTable.Name.Equals("LV_OrderShipItemStock", StringComparison.InvariantCultureIgnoreCase))
				{
					if (list.IndexOf(updatedTable.Where.Trim()) < 0)
					{
						list.Add(updatedTable.Where.Trim());
					}
				}
				else if (updatedTable.Name.Equals("LV_StockPackType", StringComparison.InvariantCultureIgnoreCase) && list3.IndexOf(updatedTable.Where.Trim()) < 0)
				{
					list3.Add(updatedTable.Where.Trim());
				}
			}
		}
		if (args.Info.AffectedTables != null)
		{
			foreach (AffectedTableType affectedTable in args.Info.AffectedTables)
			{
				if (Operators.CompareString(affectedTable.Name, string.Empty, TextCompare: false) == 0 || DatasetExtensions.IsEmpty(affectedTable.Datasource))
				{
					continue;
				}
				if (affectedTable.Name.Equals("LV_OrderShipItemStock", StringComparison.InvariantCultureIgnoreCase))
				{
					if (DatasetExtensions.IsEmpty(affectedTable.Datasource))
					{
						continue;
					}
					foreach (DataRow row in affectedTable.Datasource.Tables[0].Rows)
					{
						if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
						{
							string item = string.Format("{0}{1}{2}", "oss_ID = <PARAM_NUM>", row["oss_ID"].ToString(), "</PARAM>");
							if (list.IndexOf(item) < 0)
							{
								list.Add(item);
							}
							if (row.Table.Columns.Contains("oss_StockID") && !row.IsNull("oss_StockID") && StockIDs.ToString().IndexOf(row["oss_StockID"].ToString() + ", ") < 0)
							{
								if (StockIDs.Length != 0)
								{
									StockIDs.Append(", ");
								}
								StockIDs.Append(row["oss_StockID"].ToString());
							}
						}
						else if (row.RowState == DataRowState.Deleted && row.Table.Columns.Contains("oss_StockID") && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["oss_StockID", DataRowVersion.Original])) && StockIDs.ToString().IndexOf(row["oss_StockID", DataRowVersion.Original].ToString() + ", ") < 0)
						{
							if (StockIDs.Length != 0)
							{
								StockIDs.Append(", ");
							}
							StockIDs.Append(row["oss_StockID", DataRowVersion.Original].ToString());
						}
					}
				}
				else
				{
					if (!affectedTable.Name.Equals("LV_StockPackType", StringComparison.InvariantCultureIgnoreCase) || DatasetExtensions.IsEmpty(affectedTable.Datasource))
					{
						continue;
					}
					foreach (DataRow row2 in affectedTable.Datasource.Tables[0].Rows)
					{
						if (row2.RowState != DataRowState.Deleted && row2.RowState != DataRowState.Detached)
						{
							string item2 = string.Format("{0}{1}{2}", "spt_ID = <PARAM_NUM>", row2["spt_ID"].ToString(), "</PARAM>");
							if (list3.IndexOf(item2) < 0)
							{
								list3.Add(item2);
							}
							if (row2.Table.Columns.Contains("spt_StockID") && !row2.IsNull("spt_StockID") && StockIDs.ToString().IndexOf(row2["spt_StockID"].ToString() + ", ") < 0)
							{
								if (StockIDs.Length != 0)
								{
									StockIDs.Append(", ");
								}
								StockIDs.Append(row2["spt_StockID"].ToString());
							}
						}
						else if (row2.RowState == DataRowState.Deleted && row2.Table.Columns.Contains("spt_StockID") && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["spt_StockID", DataRowVersion.Original])) && StockIDs.ToString().IndexOf(row2["spt_StockID", DataRowVersion.Original].ToString() + ", ") < 0)
						{
							if (StockIDs.Length != 0)
							{
								StockIDs.Append(", ");
							}
							StockIDs.Append(row2["spt_StockID", DataRowVersion.Original].ToString());
						}
					}
				}
			}
		}
		if (list3.Count != 0 || list.Count != 0 || StockIDs.Length != 0)
		{
			Check(args, Transaction, list, list3, ref StockIDs, null);
		}
		if (list2.Count > 0)
		{
			CheckAnalysis(args, Transaction, list2);
		}
	}

	public static void CheckAnalysis(ILVisionForm args, IDbTransaction Transaction, List<string> where)
	{
		WsDepositors wsDepositors = new WsDepositors();
		string text = "select oia_InvAllocQty, oia_StockControlQty, oia_PickListQty, oia_PickedQty, oia_PackedQty, oia_LoadedQty ";
		text += "From LV_OrderShipItemAnalysis ";
		if (args.DataBaseType == 1)
		{
			text += "(NOLOCK) ";
		}
		text += "where ";
		checked
		{
			int num = where.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (i != 0)
				{
					text += " OR ";
				}
				text = text + "(" + where[i] + ") ";
			}
			DataSet dataSet = wsDepositors.ExportSelectConnection(args, Transaction.Connection, Transaction, text);
			if (DatasetExtensions.IsEmpty(dataSet))
			{
				return;
			}
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if (decimal.Compare(IsFieldDecimalNull(RuntimeHelpers.GetObjectValue(row["oia_InvAllocQty"]), 0m), 0m) < 0 || decimal.Compare(IsFieldDecimalNull(RuntimeHelpers.GetObjectValue(row["oia_StockControlQty"]), 0m), 0m) < 0 || decimal.Compare(IsFieldDecimalNull(RuntimeHelpers.GetObjectValue(row["oia_PickListQty"]), 0m), 0m) < 0 || decimal.Compare(IsFieldDecimalNull(RuntimeHelpers.GetObjectValue(row["oia_PickedQty"]), 0m), 0m) < 0 || decimal.Compare(IsFieldDecimalNull(RuntimeHelpers.GetObjectValue(row["oia_PackedQty"]), 0m), 0m) < 0)
				{
					throw new Exception("INTERNAL ERROR: NEGATIVE ANALYSIS");
				}
			}
		}
	}

	public static void Check(ILVisionForm args, IDbTransaction Transaction, List<string> where, List<string> wherestock, ref StringBuilder StockIDs, List<int> InvalidStock)
	{
		Items items = new Items();
		WsDepositors wsDepositors = new WsDepositors();
		checked
		{
			if (wherestock.Count > 0)
			{
				string text = "select DISTINCT spt_StockID ";
				text += "From LV_StockPackType ";
				if (args.DataBaseType == 1)
				{
					text += "(NOLOCK) ";
				}
				text += "where ";
				int num = wherestock.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (i != 0)
					{
						text += " OR ";
					}
					text = text + "(" + wherestock[i] + ") ";
				}
				DataSet dataSet = wsDepositors.ExportSelectConnection(args, Transaction.Connection, Transaction, text);
				if (!DatasetExtensions.IsEmpty(dataSet))
				{
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						if (!row.IsNull("spt_StockID") && StockIDs.ToString().IndexOf(row["spt_StockID"].ToString() + ", ") < 0)
						{
							if (StockIDs.Length != 0)
							{
								StockIDs.Append(", ");
							}
							StockIDs.Append(row["spt_StockID"].ToString());
						}
					}
				}
			}
			if (where.Count > 0)
			{
				string text2 = "select DISTINCT oss_StockID ";
				text2 += "From LV_OrderShipItemStock ";
				if (args.DataBaseType == 1)
				{
					text2 += "(NOLOCK) ";
				}
				text2 += "where ";
				int num2 = where.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					if (j != 0)
					{
						text2 += " OR ";
					}
					text2 = text2 + "(" + where[j] + ") ";
				}
				DataSet dataSet2 = wsDepositors.ExportSelectConnection(args, Transaction.Connection, Transaction, text2);
				if (!DatasetExtensions.IsEmpty(dataSet2))
				{
					foreach (DataRow row2 in dataSet2.Tables[0].Rows)
					{
						if (!row2.IsNull("oss_StockID") && StockIDs.ToString().IndexOf(row2["oss_StockID"].ToString() + ", ") < 0)
						{
							if (StockIDs.Length != 0)
							{
								StockIDs.Append(", ");
							}
							StockIDs.Append(row2["oss_StockID"].ToString());
						}
					}
				}
			}
			if (StockIDs.Length <= 0)
			{
				return;
			}
			string text3 = "select sum(oss_Quantity) Quantity, sum(oss_QuantitySU) QuantitySU, oss_StockPackTypeID ";
			text3 += "From LV_OrderShipItemStock ";
			if (args.DataBaseType == 1)
			{
				text3 += "(NOLOCK) ";
			}
			text3 += "where oss_StockID IN (<PARAM_ARRAYNUM>";
			text3 += StockIDs.ToString();
			text3 += "</PARAM>)";
			text3 += " GROUP BY oss_StockPackTypeID ";
			DataSet dataSet3 = wsDepositors.ExportSelectConnection(args, Transaction.Connection, Transaction, text3);
			if (DatasetExtensions.IsEmpty(dataSet3))
			{
				return;
			}
			WsStock wsStock = new WsStock();
			foreach (DataRow row3 in dataSet3.Tables[0].Rows)
			{
				if (row3.IsNull("oss_StockPackTypeID"))
				{
					continue;
				}
				Item item = items.GetItem(Conversions.ToInteger(row3["oss_StockPackTypeID"]));
				DataSet ds;
				if (item != null)
				{
					ds = item.ds;
				}
				else
				{
					text3 = "select * ";
					text3 += "From LV_StockPackType ";
					if (args.DataBaseType == 1)
					{
						text3 += "(NOLOCK) ";
					}
					text3 += "where ";
					text3 = text3 + "spt_ID = <PARAM_NUM>" + row3["oss_StockPackTypeID"].ToString() + "</PARAM>";
					ds = wsDepositors.ExportSelectConnection(args, Transaction.Connection, Transaction, text3);
					ds.Tables[0].Constraints.Add("_ID_", ds.Tables[0].Columns["spt_ID"], primaryKey: true);
					DataRow[] array = ds.Tables[0].Select();
					foreach (DataRow dataRow4 in array)
					{
						GetStockPackTypeChildIDs(args, Conversions.ToInteger(dataRow4["spt_ID"]), ds);
						if (!dataRow4.IsNull("spt_ParentID"))
						{
							GetStockPackTypeParentIDs(args, Conversions.ToInteger(dataRow4["spt_ParentID"]), ds);
						}
					}
					if (DatasetExtensions.IsEmpty(ds))
					{
						if (InvalidStock != null)
						{
							InvalidStock.Add(Conversions.ToInteger(row3["oss_StockPackTypeID"]));
						}
						else
						{
							ThrowInternalError(args, "Internal Error RF_162", "Before Commit", "SPTID: " + row3["oss_StockPackTypeID"].ToString().ToString(), "Step 1");
						}
					}
					ds = items.Append(ds).ds;
				}
				try
				{
					DataRow[] array2 = ds.Tables[0].Select("spt_ID = " + row3["oss_StockPackTypeID"].ToString());
					if (array2.Length > 0 && decimal.Compare(decimal.Add(Conversions.ToDecimal(array2[0]["spt_QuantityFree"]), Conversions.ToDecimal(row3["Quantity"])), Conversions.ToDecimal(array2[0]["spt_Quantity"])) > 0)
					{
						if (InvalidStock != null)
						{
							InvalidStock.Add(Conversions.ToInteger(row3["oss_StockPackTypeID"]));
						}
						else
						{
							ThrowInternalError(args, "Internal Error RF_162", "Before Commit", "SPTID: " + row3["oss_StockPackTypeID"].ToString().ToString(), "Step 5");
						}
					}
					wsStock.UpdatePackTypeQuantity(args, Conversions.ToInteger(row3["oss_StockPackTypeID"]), 0.0, Convert.ToDouble(Conversions.ToDecimal(row3["Quantity"])), ds);
					array2 = ds.Tables[0].Select("spt_ID = " + row3["oss_StockPackTypeID"].ToString());
					if (array2.Length > 0 && decimal.Compare(Conversions.ToDecimal(array2[0]["spt_QuantityFree"]), Conversions.ToDecimal(array2[0]["spt_Quantity"])) > 0)
					{
						if (InvalidStock != null)
						{
							InvalidStock.Add(Conversions.ToInteger(row3["oss_StockPackTypeID"]));
							continue;
						}
						ThrowInternalError(args, "Internal Error RF_162", "Before Commit", "SPTID: " + row3["oss_StockPackTypeID"].ToString().ToString(), "Step 3");
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (InvalidStock != null)
					{
						InvalidStock.Add(Conversions.ToInteger(row3["oss_StockPackTypeID"]));
					}
					else
					{
						ThrowInternalError(args, "Internal Error RF_162", "Before Commit", ex2.Message, "SPTID: " + row3["oss_StockPackTypeID"].ToString().ToString(), "Step 2");
					}
					ProjectData.ClearProjectError();
				}
			}
			foreach (Item item2 in items)
			{
				foreach (DataRow row4 in item2.ds.Tables[0].Rows)
				{
					if (decimal.Compare(Conversions.ToDecimal(row4["spt_QuantityFree"]), Conversions.ToDecimal(row4["spt_Quantity"])) != 0)
					{
						if (InvalidStock != null)
						{
							InvalidStock.Add(Conversions.ToInteger(row4["spt_ID"]));
							continue;
						}
						ThrowInternalError(args, "Internal Error RF_162", "Before Commit", "SPTID: " + row4["spt_ID"].ToString().ToString(), "Step 4");
					}
				}
			}
		}
	}

	public static void GetStockPackTypeChildIDs(ILVisionForm args, int sptID, DataSet dsStockPacktype, IDbConnection Con = null, IDbTransaction Trans = null, string ViewName = null)
	{
		WsDepositors wsDepositors = new WsDepositors();
		string text = "select * ";
		text += "From LV_StockPackType ";
		if (args.DataBaseType == 1)
		{
			text += "(NOLOCK) ";
		}
		text += "where ";
		text = text + "spt_ParentID = <PARAM_NUM>" + Conversions.ToString(sptID) + "</PARAM>";
		DataSet dataSet = wsDepositors.ExportSelectConnection(args, Con, Trans, text);
		dataSet.Tables[0].Constraints.Add("_ID_", dataSet.Tables[0].Columns["spt_ID"], primaryKey: true);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			GetStockPackTypeChildIDs(args, Conversions.ToInteger(row["spt_ID"]), dsStockPacktype, Con, Trans, ViewName);
		}
		dsStockPacktype.Merge(dataSet);
	}

	public static void GetStockPackTypeParentIDs(ILVisionForm args, int sptID, DataSet dsStockPacktype, IDbConnection Con = null, IDbTransaction Trans = null, string ViewName = null)
	{
		WsDepositors wsDepositors = new WsDepositors();
		string text = "select * ";
		text += "From LV_StockPackType ";
		if (args.DataBaseType == 1)
		{
			text += "(NOLOCK) ";
		}
		text += "where ";
		text = text + "spt_ID = <PARAM_NUM>" + Conversions.ToString(sptID) + "</PARAM>";
		DataSet dataSet = wsDepositors.ExportSelectConnection(args, Con, Trans, text);
		dataSet.Tables[0].Constraints.Add("_ID_", dataSet.Tables[0].Columns["spt_ID"], primaryKey: true);
		if (dataSet.Tables[0].Rows.Count > 0 && !dataSet.Tables[0].Rows[0].IsNull("spt_ParentID"))
		{
			GetStockPackTypeParentIDs(args, Conversions.ToInteger(dataSet.Tables[0].Rows[0]["spt_ParentID"]), dsStockPacktype, Con, Trans, ViewName);
		}
		dataSet.Tables[0].TableName = dsStockPacktype.Tables[0].TableName;
		dsStockPacktype.Merge(dataSet);
	}

	private static void ThrowInternalError(ILVisionForm args, params string[] msg)
	{
		List<string> list = new List<string>();
		try
		{
			list.Add("----------------------");
			list.Add(DateTime.Now.ToString());
			if (args != null)
			{
				list.Add("SessionID: " + Conversions.ToString(args.SessionID));
				list.Add("UserID: " + Conversions.ToString(args.UserID));
				list.Add("UserID: " + args.Info.GetJob);
			}
			list.AddRange(msg);
			list.Add("----------------------");
			list.Add("");
			string[] contents = list.ToArray();
			string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}InternalErrors.txt";
			File.AppendAllLines(path, contents);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(msg[0], string.Empty, TextCompare: false) != 0)
		{
			throw new Exception(msg[0]);
		}
	}

	private static decimal IsFieldDecimalNull(object value, decimal defaultvalue)
	{
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultvalue;
		}
		return Conversions.ToDecimal(value);
	}
}
