using System;

namespace Mantis.LVision.Interfaces;

public class PackedUnpackedStockInContainer : Exception
{
	public PackedUnpackedStockInContainer(string WarningText)
		: base(WarningText)
	{
	}
}
