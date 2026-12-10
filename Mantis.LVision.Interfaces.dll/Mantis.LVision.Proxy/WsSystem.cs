using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsSystem
{
	public DataSet OpenLoadUnitCalcType(ILVisionForm frm)
	{
		object oArgs = null;
		ISystem system = (ISystem)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SYSTEM, ref oArgs);
		return system.OpenLoadUnitCalcType(frm);
	}
}
