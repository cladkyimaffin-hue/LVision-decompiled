using System;
using System.Data;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CSelectStock
{
	public int depositorID;

	public int logistSiteID;

	public DataSet dsTask;

	private ILVisionForm m_frm;

	public CSelectStock(ILVisionForm frm, int xdepositorID)
	{
		m_frm = frm;
		depositorID = xdepositorID;
		logistSiteID = 0;
		if (depositorID > 0)
		{
			InitTask(depositorID, ref dsTask, frm);
		}
	}

	public static void InitTask(int depositorID, ref DataSet dsTask, ILVisionForm frm)
	{
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			dsTask = wsSchemas.Open(frm, "V_TaskSearch");
			dsTask.Tables[0].Columns.Add("spt_ID", typeof(int));
			dsTask.Tables[0].Columns.Add("spt_ItemUnitID", typeof(int));
			dsTask.Tables[0].Columns.Add("SUPackTypeID", typeof(int));
			dsTask.Tables[0].Columns.Add("StockID", typeof(int));
			dsTask.Tables[0].Columns.Add("ContainerID", typeof(int));
			dsTask.Tables[0].Columns.Add("OrderShipItemID", typeof(int));
			dsTask.Tables[0].Columns.Add("OrderItemID", typeof(int));
			dsTask.Tables[0].Columns.Add("QuantitySU", typeof(double));
			dsTask.Tables[0].Columns.Add("UnitRounding", typeof(int));
			dsTask.Tables[0].Columns.Add("LogisticUnit", typeof(string));
			dsTask.Tables[0].Columns.Add("LogisticUnitID", typeof(int));
			AddDepositorStockAttributeColumns(depositorID, frm, dsTask);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsSchemas wsSchemas = null;
		}
	}

	private static void AddDepositorStockAttributeColumns(int depositorID, ILVisionForm frm, DataSet dsTask)
	{
		try
		{
			WsDepositors wsDepositors = new WsDepositors();
			DataSet dataSet = wsDepositors.OpenDepositorStockAttribute(depositorID, frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = Conversions.ToString(row["sat_Name"]);
				dataColumn.Caption = Conversions.ToString(row["sat_Name"]);
				if (Operators.ConditionalCompareObjectEqual(row["TypeCode"], Constants.ATTR_BOOLEAN, TextCompare: false))
				{
					dataColumn.DataType = typeof(int);
				}
				dsTask.Tables[0].Columns.Add(dataColumn);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsDepositors wsDepositors = null;
		}
	}
}
