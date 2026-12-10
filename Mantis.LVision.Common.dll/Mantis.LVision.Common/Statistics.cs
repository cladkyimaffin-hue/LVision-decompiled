using System;
using System.Text;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class Statistics
{
	public static void UpdateStatistics(LVBasicForm frm, int transactiontypeid)
	{
		try
		{
			frm._MoveStatistics.TotalTime = new TimeSpan(checked(DateTime.Now.Ticks - frm._MoveStatistics.StartTimer.Ticks)).TotalSeconds;
			if (frm.Info != null && frm.Info.Stats != null)
			{
				frm._MoveStatistics.DBTime = decimal.Subtract(frm.Info.Stats.GetTotalDBDuration, frm._MoveStatistics.DBTime);
			}
			frm._MoveStatistics.UserTime = Convert.ToDouble(decimal.Subtract(new decimal(frm._MoveStatistics.TotalTime), decimal.Divide(frm._MoveStatistics.DBTime, 1000m)));
			frm._MoveStatistics.SystemTime = 0.0;
			WriteOperationLog(frm, frm.UserID, transactiontypeid, frm._MoveStatistics.DBTime, frm._MoveStatistics.TotalTime, frm._MoveStatistics.UserTime, frm._MoveStatistics.SystemTime, null, 0);
			frm._MoveStatistics.StartTimer = DateTime.Now;
			frm._MoveStatistics.UserTime = 0.0;
			if (frm.Info != null && frm.Info.Stats != null)
			{
				frm._MoveStatistics.DBTime = frm.Info.Stats.GetTotalDBDuration;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private static void WriteOperationLog(ILVisionForm args, int userid, int TransactionTypeID, decimal dbtime, double totaltime, double usertime, double systemtime, string FormName, int retries)
	{
		if (args.Parameters["sys_LogRfStatistics"] == null || Operators.CompareString(args.Parameters["sys_LogRfStatistics"].ToString(), "1", TextCompare: false) != 0)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(decimal.Multiply(new decimal(usertime), 1000m));
			int num2 = Convert.ToInt32(decimal.Multiply(new decimal(totaltime), 1000m));
			int num3 = Convert.ToInt32(decimal.Multiply(new decimal(systemtime), 1000m));
			dbtime = Math.Round(dbtime, 6);
			string value = ((args.Info == null || args.Info.GetLastJob == null || Operators.CompareString(args.Info.GetLastJob.Trim(), string.Empty, TextCompare: false) == 0) ? "NULL" : ("'" + args.Info.GetLastJob + "'"));
			if (num < 0)
			{
				num = 0;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			StringBuilder stringBuilder = new StringBuilder("");
			stringBuilder.Append("Insert into ");
			stringBuilder.Append("LV_OpLog ");
			stringBuilder.Append("(opl_LogGroup, opl_Datetime, opl_UserID, opl_FormName, opl_TransactionTypeID, opl_DBDuration, opl_TotalDuration, opl_UserDuration, opl_SystemDuration, opl_SessionID, opl_DomainID) ");
			stringBuilder.Append(" Values (");
			stringBuilder.Append(value);
			stringBuilder.Append(", ");
			stringBuilder.Append("GETDATE(), ");
			stringBuilder.Append(userid);
			stringBuilder.Append(", ");
			if (TransactionTypeID > 0)
			{
				stringBuilder.Append("NULL");
				stringBuilder.Append(", ");
				stringBuilder.Append(TransactionTypeID);
				stringBuilder.Append(", ");
			}
			else
			{
				if (Operators.CompareString(FormName, string.Empty, TextCompare: false) != 0 && FormName.Length > 64)
				{
					FormName = FormName.Substring(0, 64);
				}
				stringBuilder.Append("'");
				stringBuilder.Append(FormName);
				stringBuilder.Append("'");
				stringBuilder.Append(", ");
				stringBuilder.Append("NULL");
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(dbtime.ToString().Replace(",", "."));
			stringBuilder.Append(", ");
			stringBuilder.Append(num2.ToString().Replace(",", "."));
			stringBuilder.Append(", ");
			stringBuilder.Append(num.ToString().Replace(",", "."));
			stringBuilder.Append(", ");
			stringBuilder.Append(num3.ToString().Replace(",", "."));
			stringBuilder.Append(", ");
			stringBuilder.Append(args.SessionID.ToString().Replace(",", "."));
			stringBuilder.Append(", ");
			stringBuilder.Append(args.DomainID.ToString().Replace(",", "."));
			stringBuilder.Append(")");
			WsDepositors wsDepositors = new WsDepositors();
			wsDepositors.ExportExecuteSQL(stringBuilder.ToString(), args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		if (args.Info != null)
		{
			args.Info.ClearLastJob();
		}
	}
}
