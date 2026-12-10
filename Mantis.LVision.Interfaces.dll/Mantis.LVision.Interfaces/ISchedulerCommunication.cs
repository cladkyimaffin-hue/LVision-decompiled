namespace Mantis.LVision.Interfaces;

public interface ISchedulerCommunication
{
	void JobChanged(string schedulername, string schedulerport, int id);

	void JobStop(string schedulername, string schedulerport, int id);

	void JobRestart(string schedulername, string schedulerport, int id);

	void JobStartNow(string schedulername, string schedulerport, int id);

	void JobCommand(string schedulername, string schedulerport, int id, string options);

	string JobCommandOptions(string schedulername, string schedulerport, int id);
}
