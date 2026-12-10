namespace Mantis.LVision.Interfaces;

public class PrePackPrintParameters
{
	public string LabelPrinterName { get; set; }

	public string LabelCode { get; set; }

	public int LabelCopies { get; set; }

	public bool LabelPreview { get; set; }

	public int[] Containers { get; set; }

	public bool CarrierLabels { get; set; }
}
