using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class PrintManifestLabelsEventArgs
{
	public object Form;

	public List<int> Manifestids;

	public string PrinterName;

	public bool Silent;

	public bool Preview;

	public List<int> ShipContainerIds;
}
