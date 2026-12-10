#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CException
{
	public delegate void LogErrorEventHandler(string message, string trace, ILVisionForm frm);

	public static LogErrorEventHandler LogError = null;

	public static void Message(Exception pex, string pMessage = null, LVBasicForm frm = null)
	{
		StringBuilder stringBuilder;
		string text;
		if (pex != null)
		{
			stringBuilder = (((object)typeof(AggregateException) != pex.GetType()) ? new StringBuilder(pex.Message) : new StringBuilder());
			text = pex.StackTrace;
		}
		else
		{
			stringBuilder = new StringBuilder(pMessage);
			text = "<UNNOWN STACK>";
		}
		StringBuilder stringBuilder2 = new StringBuilder(stringBuilder.ToString());
		if (Operators.CompareString(pMessage, string.Empty, TextCompare: false) != 0)
		{
			stringBuilder2.AppendLine("");
			stringBuilder2.Append(pMessage);
		}
		if (pex != null && (object)typeof(AggregateException) == pex.GetType())
		{
			AggregateException ex = (AggregateException)pex;
			if (ex.InnerExceptions != null)
			{
				foreach (Exception innerException4 in ex.InnerExceptions)
				{
					if ((object)typeof(AggregateException) != innerException4.GetType())
					{
						stringBuilder.AppendLine("");
						stringBuilder.Append(innerException4.Message);
					}
					for (Exception innerException = innerException4.InnerException; innerException != null; innerException = innerException.InnerException)
					{
						stringBuilder2.AppendLine("");
						stringBuilder2.Append(innerException.Message);
						stringBuilder.AppendLine("");
						stringBuilder.Append(innerException.Message);
					}
				}
			}
			else
			{
				for (Exception innerException2 = ex.InnerException; innerException2 != null; innerException2 = innerException2.InnerException)
				{
					stringBuilder2.AppendLine("");
					stringBuilder2.Append(innerException2.Message);
					stringBuilder.AppendLine("");
					stringBuilder.Append(innerException2.Message);
				}
			}
		}
		else if (pex != null && pex.InnerException != null)
		{
			for (Exception innerException3 = pex.InnerException; innerException3 != null; innerException3 = innerException3.InnerException)
			{
				stringBuilder2.AppendLine("");
				stringBuilder2.Append(innerException3.Message);
				stringBuilder.AppendLine("");
				stringBuilder.Append(innerException3.Message);
			}
		}
		if (LogError != null)
		{
			LogError(stringBuilder2.ToString(), text, frm);
		}
		stringBuilder2.Append("\r\n");
		stringBuilder2.Append(text);
		Trace.WriteLine("-------------------------------------------------------------------");
		Trace.WriteLine(DateTime.Now);
		Trace.WriteLine("\r\n" + (stringBuilder.ToString() + "\r\n" + text).Replace("\r\n", "\t\r\n"));
		Trace.WriteLine("-------------------------------------------------------------------");
		Trace.WriteLine("");
		Trace.Flush();
		Interaction.Beep();
		frmError frmError2 = new frmError();
		frmError2.lblMessage.Text = stringBuilder.ToString();
		frmError2.Message = stringBuilder.ToString();
		frmError2.ExtraMessage = stringBuilder2.ToString();
		frmError2.ShowDialog();
		if (frmError2.SendMail)
		{
			SendMail(stringBuilder.ToString(), stringBuilder2.ToString());
		}
		frmError2.Dispose();
		frmError2 = null;
	}

	private static string GetTraceLog()
	{
		string result;
		try
		{
			foreach (TraceListener listener in Trace.Listeners)
			{
				if (listener is TextWriterTraceListener)
				{
					listener.Flush();
					listener.Close();
					Trace.Listeners.Remove(listener);
					break;
				}
			}
			string text = Application.StartupPath + "\\output.txt";
			string text2 = default;
			try
			{
				if (!File.Exists(text))
				{
					File.Copy(text, text + ".txt");
				}
				else
				{
					StreamReader streamReader = new StreamReader(text);
					text2 = streamReader.ReadToEnd();
					streamReader.Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			Trace.Listeners.Add(new TextWriterTraceListener(File.Create(Application.StartupPath + "\\output.txt")));
			result = text2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void SendMail(string sError, string sInfo)
	{
		try
		{
			string traceLog = GetTraceLog();
			string text = sError + "\r\n" + sInfo + "\r\n" + traceLog;
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Outlook.Application"));
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "GetNamespace", new object[1] { "MAPI" }, null, null, null));
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "CreateItem", new object[1] { 0 }, null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Subject", new object[1] { "LVision Error" }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "Body", new object[1] { text }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Display", new object[0], null, null, null, IgnoreReturn: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
