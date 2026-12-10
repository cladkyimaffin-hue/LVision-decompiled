using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsSchemas
{
	public DataSet Open(ILVisionForm frm, string datasetName)
	{
		object oArgs = null;
		ISchema schema = (ISchema)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SCHEMA, ref oArgs);
		return schema.Open(datasetName, frm);
	}
}
