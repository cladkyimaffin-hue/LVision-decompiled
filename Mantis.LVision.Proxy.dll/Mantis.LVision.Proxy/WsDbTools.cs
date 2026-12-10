using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsDbTools
{
	public object[] FetchRow(DataReader dr, ILVisionForm frm)
	{
		object oArgs = null;
		IDbTools dbTools = (IDbTools)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DBTOOLS, ref oArgs);
		return dbTools.FetchRow(dr, frm);
	}

	public bool FetchRow(DataReader dr, ILVisionForm frm, DataTable dsTable)
	{
		object oArgs = null;
		IDbTools dbTools = (IDbTools)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DBTOOLS, ref oArgs);
		return dbTools.FetchRow(dr, frm, dsTable);
	}

	public void CloseRow(ILVisionForm frm, DataReader dr)
	{
		object oArgs = null;
		IDbTools dbTools = (IDbTools)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DBTOOLS, ref oArgs);
		dbTools.CloseRow(frm, dr);
	}
}
