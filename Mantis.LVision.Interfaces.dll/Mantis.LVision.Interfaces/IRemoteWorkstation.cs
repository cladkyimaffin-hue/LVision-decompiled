namespace Mantis.LVision.Interfaces;

public interface IRemoteWorkstation
{
	bool RemoteEnabled { get; set; }

	bool SetWorkstationInfo(RfWorkstation_3 info);

	RfWorkstation_3 GetWorkstationInfo();

	RfWorkstation_3[] GetWorkstationsInfo();
}
