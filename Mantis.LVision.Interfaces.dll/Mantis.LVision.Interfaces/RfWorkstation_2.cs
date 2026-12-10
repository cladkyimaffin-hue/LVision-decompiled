using System;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfWorkstation_2
{
	public int ID;

	public string Program;

	public string Username;

	public string ClientIP;

	public string LogonDate;

	public int LogisticSiteID;

	public int LogisticUnitID;

	public int LockedReplLocationID;

	public int LockedPutLocationID;

	public string[] Data;

	public string BuildVersion;

	public string BuildDate;

	public string ConnectionString;

	public string RFServer;
}
