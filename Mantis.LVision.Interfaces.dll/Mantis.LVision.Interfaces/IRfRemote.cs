namespace Mantis.LVision.Interfaces;

public interface IRfRemote
{
	bool Details { get; set; }

	event RefreshEventHandler Refresh;

	event ConnectedEventHandler Connected;

	event DisconnectedEventHandler Disconnected;

	event AlertEventHandler Alert;

	event LogChangedEventHandler LogChanged;

	event TableChangedEventHandler TableChanged;

	event LocationChangedEventHandler LocationChanged;

	event LocationTransactionChangedEventHandler LocationTransactionChanged;

	string Screen(int id);

	bool Open();

	bool Close();

	RfInfo Info(int id);

	RfInfo[] Infos();

	bool Kill(int Id);

	bool SendMessage(int Id, string message, string from);

	bool SendBroadcast(string message, string from);
}
