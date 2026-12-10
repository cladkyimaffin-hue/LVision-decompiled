namespace Mantis.LVision.Interfaces;

public interface IPrePackPrintParameters
{
	string LabelPrinterName { get; set; }

	string LabelCode { get; set; }

	int LabelCopies { get; set; }

	bool LabelPreview { get; set; }

	int[] Containers { get; set; }
}
