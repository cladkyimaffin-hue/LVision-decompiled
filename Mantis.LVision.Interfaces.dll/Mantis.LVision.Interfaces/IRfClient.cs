namespace Mantis.LVision.Interfaces;

public interface IRfClient
{
	void Refresh(object sender, EventArgsRefresh e);

	void Connected(object sender, EventArgsConnected e);

	void Disconnected(object sender, EventArgsDisconnected e);

	void Alert(object sender, EventArgsAlert e);

	void LogChanged(object sender, EventArgsLogChanged e);

	void TableChanged(object sender, EventArgsTableChanged e);

	void LocationChanged(object sender, EventArgsLocationChanged e);
}
