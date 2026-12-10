using System.Drawing;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;

namespace LVMain;

public interface IMainForm : ILVMainForm, ILVisionForm, IRemoteWorkstation, ISchedulerCommunication
{
	string LastKnownCustomMenuFile { get; set; }

	string LastKnownMainMenuFile { get; set; }

	string BackgroundImageFile { get; set; }

	Image BackgroundImage { get; set; }

	RealTimeRefresh Remote { get; set; }

	bool LogSQL { get; set; }

	string StartupMenu { get; set; }

	string[] StartupAssembly { get; set; }

	string[] StartupTypeName { get; set; }

	string[] StartupParam { get; set; }

	string Text { get; set; }

	RightToLeft RightToLeft { get; set; }

	bool SaveLayout { get; set; }

	Form[] MdiChildren { get; }

	int AddStatusBarPanel(string name, string text);

	string GetFormMessage(string msg);

	void RefreshMenu();

	void Init();

	void ShowFirstForms();

	void InitHelp();

	void Close();

	void Dispose();
}
