using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsConnectInfo
{
	public DataSet Open(ILVisionForm frm, string url)
	{
		object oArgs = null;
		IConnectInfo connectInfo = (IConnectInfo)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CONNECTINFO, ref oArgs);
		return connectInfo.Open(frm);
	}
}
