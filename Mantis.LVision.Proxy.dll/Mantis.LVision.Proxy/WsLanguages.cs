using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLanguages
{
	public DataSet Open(ILVisionForm frm, string url)
	{
		object oArgs = null;
		ILanguage language = (ILanguage)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LANGUAGES, ref oArgs);
		return language.Open(frm);
	}
}
