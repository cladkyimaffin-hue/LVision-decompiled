using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class InsertedTablesType : List<InsertedTableType>
{
	[DebuggerStepThrough]
	public bool ContainsTable(string[] tablename)
	{
		checked
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					InsertedTableType current = enumerator.Current;
					int num = tablename.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.CompareString(current.Name, string.Empty, TextCompare: false) != 0 && current.Name.Equals(tablename[i], StringComparison.InvariantCultureIgnoreCase))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	[DebuggerStepThrough]
	public bool ContainsTable(string tablename)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				InsertedTableType current = enumerator.Current;
				if (Operators.CompareString(current.Name, string.Empty, TextCompare: false) != 0 && current.Name.Equals(tablename, StringComparison.InvariantCultureIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}
}
