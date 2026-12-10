using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class MultipleMoveRecords : List<MultipleMoveRecord>
{
	public string PackingSSCC;

	public int PackingUnitID;

	public int PackingLocationID;

	public decimal PackingDeadWeight;
}
