#define TRACE
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CException
{
	public static void Show(Exception ex, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		string text = $"Exception in {memberName} ({Path.GetFileName(sourceFilePath)}:{sourceLineNumber})\n{ex}";
		Trace.WriteLine(text);
		MessageBox.Show(text, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	public static void Show(string message)
	{
		Trace.WriteLine(message);
		MessageBox.Show(message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}
}
