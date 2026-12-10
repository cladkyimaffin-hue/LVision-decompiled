namespace Mantis.LVision.Common;

public class Reports
{
	public class PreviewReportDocumentEventArgs
	{
		public bool PrintToPrinter;

		public int PrinterTypeID;

		public string PrintType;

		public bool ExportToPDF;

		public bool ExportToPDFLocked;

		public string ExportFileName;

		public int PrinterID;

		public int CodePage;
	}

	public delegate void PreviewReportDocumentEventHanlder(object sender, PreviewReportDocumentEventArgs e);

	public class InitReportDocumentEventArgs
	{
		public object ReportDocument;
	}

	public delegate void InitReportDocumentEventHanler(object sender, InitReportDocumentEventArgs e);

	public class ErrorReportDocumentEventArgs
	{
		public string Message;

		public object ReportDocument;
	}

	public delegate void ErrorReportDocumentEventHandler(object sender, ErrorReportDocumentEventArgs e);

	public class PdfReportDocumentEventArgs
	{
		public string FileName;

		public object ReportDocument;
	}

	public delegate void PdfReportDocumentEventHandler(object sender, PdfReportDocumentEventArgs e);

	public class PrintButtonReportDocumentEventArgs
	{
		public object ReportDocument;

		public bool Cancel;
	}

	public delegate void PrintButtonReportDocumentEventHandler(object sender, PrintButtonReportDocumentEventArgs e);

	public class PrintCompletedReportDocumentEventArgs
	{
		public object ReportDocument;

		public bool Cancel;
	}

	public delegate void PrintCompletedReportDocumentEventHandler(object sender, PrintCompletedReportDocumentEventArgs e);

	public class MailButtonReportDocumentEventArgs
	{
		public object ReportDocument;

		public bool Cancel;
	}

	public delegate void MailButtonReportDocumentEventHandler(object sender, MailButtonReportDocumentEventArgs e);

	public class MailReportDocumentEventArgs
	{
		public string Attachment;

		public bool Cancel;
	}

	public delegate void MailReportDocumentEventHandler(object sender, MailReportDocumentEventArgs e);
}
