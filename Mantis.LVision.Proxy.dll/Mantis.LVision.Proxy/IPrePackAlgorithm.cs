using System.Data;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public interface IPrePackAlgorithm
{
	bool AutomaticPrePack(string sAlgorithmCode, DataSet dsTasks, DataSet dsContainers, DataSet dsPackTypes, ILVisionForm args);
}
