using System.Data;

namespace Mantis.LVision.Interfaces;

public interface IPrePackAlgorithm_3
{
	object Parameters { get; set; }

	event PrepackProgressEventHandler PrepackProgress;

	bool AutomaticPrePack(string sAlgorithmCode, int[] TaskListIDs, int[] TaskIDs, ILVisionForm args);

	bool VisualPrePack(string sAlgorithmCode, DataSet dsTasks, DataSet dsToContainers, ref DataSet dsEmptyContainerTasks, ILVisionForm args);
}
