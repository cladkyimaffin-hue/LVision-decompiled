using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class ManifestInfoRequest
{
	public ILVisionForm Args;

	public List<int> OrderShipmentIDs;

	public List<int> ShipContainers;
}
