using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class TraceInfoListType : List<TraceInfoType>
{
	public bool IsInitialized { get; set; }

	// C# has no syntax for parameterized property 'ExistsTable'.
	public bool get_ExistsTable(string table)
	{
		return this.Where([SpecialName] (TraceInfoType w) => w.Key.Equals(table, StringComparison.InvariantCultureIgnoreCase))?.Select([SpecialName] (TraceInfoType w) => w.Commands).Any() ?? false;
	}

	// C# has no syntax for parameterized property 'Items'.
	public IEnumerable<TraceDataTable> get_Items(string table)
	{
		return this.Where([SpecialName] (TraceInfoType w) => w.Key.Equals(table, StringComparison.InvariantCultureIgnoreCase))?.Select([SpecialName] (TraceInfoType w) => w.Commands);
	}

	public IEnumerable<TraceDataTable> Items => this.Select([SpecialName] (TraceInfoType w) => w.Commands);
}
