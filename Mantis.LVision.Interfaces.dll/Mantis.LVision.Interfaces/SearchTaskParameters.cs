using System.Collections.Generic;

namespace Mantis.LVision.Interfaces;

public class SearchTaskParameters
{
	public bool bMergePickingLocationTasks { get; set; }

	public bool bMergePickingLocationTasks2 { get; set; }

	public string ConfirmAttributes { get; set; }

	public bool GroupFromMultiList { get; set; }

	public List<string> TransactionTypeCodes { get; set; }

	public bool ReadTasksOnly { get; set; }

	public SearchTaskParameters()
	{
		bMergePickingLocationTasks = false;
		bMergePickingLocationTasks2 = false;
		ConfirmAttributes = null;
		GroupFromMultiList = false;
		ReadTasksOnly = false;
	}
}
