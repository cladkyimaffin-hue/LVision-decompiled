namespace Mantis.LVision.Interfaces;

public interface ILogisticSitemOrderWaveParameters
{
	int SiteID { get; set; }

	object Parameters { get; set; }

	bool HasParameters { get; }

	object Empty(ILVisionForm args);

	object Deserialize(ILVisionForm args, string data);

	string Serialize(ILVisionForm args, object code);
}
