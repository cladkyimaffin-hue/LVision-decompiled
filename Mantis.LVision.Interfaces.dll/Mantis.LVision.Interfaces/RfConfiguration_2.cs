using System;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfConfiguration_2
{
	public bool EventRefresh;

	public bool EventConnected;

	public bool EventDisconnected;

	public bool EventAlert;

	public bool EventLogChanged;

	public bool EventTableChanged;

	public bool EventLocationChanged;

	public bool EventLocationTransactionChanged;

	public RfConfiguration.eClientType ClientType;

	public string ClientHostName;

	public string ClientIPAddress;

	public string ClientApplication;

	public string MaxUsers;

	public string RFServerName;

	public string DBName;

	public string DBServer;

	public RfConfiguration_2()
	{
		EventRefresh = false;
		EventConnected = false;
		EventDisconnected = false;
		EventAlert = false;
		EventLogChanged = false;
		EventTableChanged = false;
		EventLocationChanged = false;
		EventLocationTransactionChanged = false;
	}
}
