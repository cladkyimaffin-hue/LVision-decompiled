using System;

namespace Mantis.LVision.Common;

public class ConsigmentFromOrderCreatedEventArgs : EventArgs
{
	public int ConsignID { get; set; }

	public string ConsignCode { get; set; }
}
