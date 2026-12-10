using System.Data;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public interface IPrePackAlgorithm_2
{
	bool AutomaticPrePack(string sAlgorithmCode, DataSet dsTasks, DataSet dsToContainers, ref DataSet dsEmptyContainerTasks, DataSet dsPackTypes, ILVisionForm args);
}
