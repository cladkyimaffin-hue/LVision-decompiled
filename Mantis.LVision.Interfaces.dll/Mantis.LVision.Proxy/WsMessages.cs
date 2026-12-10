using System.Data;
using System.Runtime.CompilerServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class WsMessages
{
	public DataSet GetReportResourceString(object ResourceID, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		DataSet reportResourceString = messages.GetReportResourceString(RuntimeHelpers.GetObjectValue(ResourceID), frm.LanguageID, frm);
		if (reportResourceString != null && reportResourceString.Tables.Count > 0)
		{
			foreach (DataRow row in reportResourceString.Tables[0].Rows)
			{
				if (!row.IsNull("xVALUE"))
				{
					row["xVALUE"] = Strings.Replace(Conversions.ToString(row["xVALUE"]), "\\n", "\r\n");
				}
			}
		}
		return reportResourceString;
	}

	public DataSet GetResourceString(object resourceID, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		DataSet resourceString = messages.GetResourceString(RuntimeHelpers.GetObjectValue(resourceID), frm.LanguageID, frm);
		if (resourceString != null && resourceString.Tables.Count > 0)
		{
			foreach (DataRow row in resourceString.Tables[0].Rows)
			{
				if (!row.IsNull("xVALUE"))
				{
					row["xVALUE"] = Strings.Replace(Conversions.ToString(row["xVALUE"]), "\\n", "\r\n");
				}
			}
		}
		return resourceString;
	}

	public DataSet OpenYesNo(ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		return messages.OpenYesNo(frm.LanguageID, frm);
	}

	public DataSet OpenYesNoByCode(int Code, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		return messages.OpenYesNoByCode(Code, frm.LanguageID, frm);
	}

	public DataSet GetRfResourceString(object resourceID, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		DataSet rfResourceString = messages.GetRfResourceString(RuntimeHelpers.GetObjectValue(resourceID), frm.LanguageID, frm);
		if (rfResourceString != null && rfResourceString.Tables.Count > 0)
		{
			foreach (DataRow row in rfResourceString.Tables[0].Rows)
			{
				if (!row.IsNull("xVALUE"))
				{
					row["xVALUE"] = Strings.Replace(Conversions.ToString(row["xVALUE"]), "\\n", "\r");
				}
			}
		}
		return rfResourceString;
	}

	public bool CheckForNewMessages(string value, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		return messages.CheckForNewMessages(value, frm);
	}

	public DataSet GetVoiceResourceString(object ResourceID, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		DataSet voiceResourceString = messages.GetVoiceResourceString(RuntimeHelpers.GetObjectValue(ResourceID), frm.LanguageID, frm);
		if (voiceResourceString != null && voiceResourceString.Tables.Count > 0)
		{
			foreach (DataRow row in voiceResourceString.Tables[0].Rows)
			{
				if (!row.IsNull("xVALUE"))
				{
					row["xVALUE"] = Strings.Replace(Conversions.ToString(row["xVALUE"]), "\\n", "\r\n");
				}
			}
		}
		return voiceResourceString;
	}

	public DataSet GetMobileResourceString(object ResourceID, ILVisionForm frm)
	{
		object oArgs = null;
		IMessages messages = (IMessages)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.MESSAGE, ref oArgs);
		DataSet mobileResourceString = messages.GetMobileResourceString(RuntimeHelpers.GetObjectValue(ResourceID), frm.LanguageID, frm);
		if (mobileResourceString != null && mobileResourceString.Tables.Count > 0)
		{
			foreach (DataRow row in mobileResourceString.Tables[0].Rows)
			{
				if (!row.IsNull("xVALUE"))
				{
					row["xVALUE"] = Strings.Replace(Conversions.ToString(row["xVALUE"]), "\\n", "\r\n");
				}
			}
		}
		return mobileResourceString;
	}
}
