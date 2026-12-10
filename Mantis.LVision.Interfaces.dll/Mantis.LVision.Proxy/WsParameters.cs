using System;
using System.Data;
using System.Runtime.CompilerServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class WsParameters
{
	public DataSet OpenProductionParameters(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.OpenProductionParameters(frm);
	}

	public DataSet OpenSystemParameters(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.OpenSystemParameters(frm);
	}

	public DataSet OpenLSParameters(int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.OpenLSParameters(LogisticSiteID, frm);
	}

	public DataSet OpenP2LParameters(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.OpenP2LParameters(frm);
	}

	public DataSet OpenGateParameters(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.OpenGateParameters(frm);
	}

	public void LoadParameters(ILVisionForm frm, int LogisticSiteID = -1)
	{
		DataSet dataSet = OpenSystemParameters(frm);
		DataSet dataSet2 = OpenLSParameters(LogisticSiteID, frm);
		DataSet dataSet3 = default;
		try
		{
			dataSet3 = OpenProductionParameters(frm);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		DataSet dataSet4 = default;
		try
		{
			dataSet4 = OpenP2LParameters(frm);
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			ProjectData.ClearProjectError();
		}
		DataSet dataSet5 = default;
		try
		{
			dataSet5 = OpenGateParameters(frm);
		}
		catch (Exception projectError3)
		{
			ProjectData.SetProjectError(projectError3);
			ProjectData.ClearProjectError();
		}
		checked
		{
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				int num = dataSet.Tables[0].Columns.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					frm.Parameters.Remove(dataSet.Tables[0].Columns[i].ColumnName);
					frm.Parameters.Add(dataSet.Tables[0].Columns[i].ColumnName, RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0][i]));
				}
			}
			if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
			{
				int num2 = dataSet2.Tables[0].Columns.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					frm.Parameters.Remove(dataSet2.Tables[0].Columns[i].ColumnName);
					frm.Parameters.Add(dataSet2.Tables[0].Columns[i].ColumnName, RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0][i]));
				}
			}
			if (dataSet3 != null && dataSet3.Tables.Count > 0 && dataSet3.Tables[0].Rows.Count > 0 && dataSet3.Tables[0].Columns.Contains("pap_LogisticSiteID"))
			{
				DataRow[] array = dataSet3.Tables[0].Select("pap_LogisticSiteID is null");
				int num3 = array.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					DataRow dataRow = array[i];
					frm.Parameters.Remove(Conversions.ToString(dataSet3.Tables[0].Rows[i]["pap_Name"]));
					frm.Parameters.Add(Conversions.ToString(dataSet3.Tables[0].Rows[i]["pap_Name"]), RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[i]["pap_Value"]));
				}
				array = dataSet3.Tables[0].Select("pap_LogisticSiteID = " + Conversions.ToString(frm.LogisticSiteID));
				int num4 = array.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					DataRow dataRow = array[i];
					frm.Parameters.Remove(Conversions.ToString(dataSet3.Tables[0].Rows[i]["pap_Name"]));
					frm.Parameters.Add(Conversions.ToString(dataSet3.Tables[0].Rows[i]["pap_Name"]), RuntimeHelpers.GetObjectValue(dataSet3.Tables[0].Rows[i]["pap_Value"]));
				}
			}
			if (dataSet4 != null && dataSet4.Tables.Count > 0 && dataSet4.Tables[0].Rows.Count > 0)
			{
				int num5 = dataSet4.Tables[0].Rows.Count - 1;
				for (int i = 0; i <= num5; i++)
				{
					frm.Parameters.Remove(Conversions.ToString(dataSet4.Tables[0].Rows[i]["p2a_Code"]));
					frm.Parameters.Add(Conversions.ToString(dataSet4.Tables[0].Rows[i]["p2a_Code"]), RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[i]["p2a_Value"]));
				}
			}
			if (dataSet5 != null && dataSet5.Tables.Count > 0 && dataSet5.Tables[0].Rows.Count > 0)
			{
				int num6 = dataSet5.Tables[0].Columns.Count - 1;
				for (int i = 0; i <= num6; i++)
				{
					frm.Parameters.Remove(dataSet5.Tables[0].Columns[i].ColumnName);
					frm.Parameters.Add(dataSet5.Tables[0].Columns[i].ColumnName, RuntimeHelpers.GetObjectValue(dataSet5.Tables[0].Rows[0][i]));
				}
			}
		}
	}

	public int UpdateSystemParameters(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.UpdateSystemParameters(ref ds, frm);
	}

	public int UpdateProductionParameters(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.UpdateProductionParameters(ref ds, frm);
	}

	public bool LockProductionLogProcess(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.LockProductionLogProcess(frm);
	}

	public bool UnlockProductionLogProcess(ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.UnlockProductionLogProcess(frm);
	}

	public int UpdateP2LParameters(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.UpdateP2LParameters(ref ds, frm);
	}

	public int UpdateGateParameters(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IParameters parameters = (IParameters)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PARAMETERS, ref oArgs);
		return parameters.UpdateGateParameters(ref ds, frm);
	}
}
