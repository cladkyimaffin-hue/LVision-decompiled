using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class WasteManagementInfo
{
	public List<string> TransactionCodes { get; set; }

	public WastemanagementProcessEventHandler Process { get; set; }

	public int ReservedID { get; set; }

	public int UnsuitabilityID { get; set; }

	public WasteAction Action { get; set; }
}
