using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsUom
{
	public DataSet OpenDimension(ILVisionForm frm)
	{
		object oArgs = null;
		IUOM iUOM = (IUOM)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UOM, ref oArgs);
		return iUOM.OpenDimension(frm);
	}

	public DataSet OpenVolume(ILVisionForm frm)
	{
		object oArgs = null;
		IUOM iUOM = (IUOM)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UOM, ref oArgs);
		return iUOM.OpenVolume(frm);
	}

	public DataSet OpenWeight(ILVisionForm frm)
	{
		object oArgs = null;
		IUOM iUOM = (IUOM)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UOM, ref oArgs);
		return iUOM.OpenWeight(frm);
	}
}
