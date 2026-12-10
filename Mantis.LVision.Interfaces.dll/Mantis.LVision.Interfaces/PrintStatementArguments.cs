using System;

namespace Mantis.LVision.Interfaces;

public class PrintStatementArguments
{
	public Func<bool> ConfirmPrint;

	public bool OfflineMyData { get; set; }

	public ILVisionForm Frm { get; set; }

	public int Id { get; set; }

	public int PrinterTypeID { get; set; }

	public int CopyNumber { get; set; }

	public int SeriesID { get; set; }

	public string PrintDate { get; set; }

	public string ShipmentTime { get; set; }

	public string DeliveryTime { get; set; }

	public Func<string, bool> ConfirmFinancialControl { get; set; }

	public int PrinterID { get; set; }

	public string PrinterIDSQL { get; set; }

	public string PrinterTypeIDSQL { get; set; }

	public string PrintType { get; set; }

	public string PrintTypeSQL { get; set; }

	public int ReportType { get; set; }

	public bool ExportToPDF { get; set; }

	public string ExportFileName { get; set; }

	public PrintStatementArguments(ILVisionForm args)
	{
		CopyNumber = 0;
		PrintDate = DateTime.Now.ToShortDateString();
		ShipmentTime = "";
		DeliveryTime = "";
		ReportType = 1;
		Frm = args;
	}
}
