namespace Mantis.LVision.Interfaces;

public interface ITaskListInfo
{
	int[] TaskListID { get; set; }

	int[] TaskListRangeID { get; set; }

	int[] BuildingID { get; set; }

	bool[] isMyRange { get; set; }

	int[] OrderTypeID { get; set; }

	int[] TaskExecutionOrder { get; set; }

	string[] TaskSSCC { get; set; }
}
