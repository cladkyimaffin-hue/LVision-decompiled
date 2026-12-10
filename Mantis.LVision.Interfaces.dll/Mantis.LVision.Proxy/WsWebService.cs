using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsWebService
{
	public DataSet Open(ILVisionForm frm, string url)
	{
		object oArgs = null;
		IWebServices webServices = (IWebServices)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.WEBSERVICES, ref oArgs);
		return webServices.Open(frm);
	}
}
