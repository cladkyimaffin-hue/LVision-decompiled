namespace LVMain;

public interface ISplashForm
{
	bool TerminalServices { get; set; }

	void SetStatusInfo(string NewStatusInfo);
}
