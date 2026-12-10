using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.Localization;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Localization;

namespace LVMain;

public class frmMainBase : LVBasicForm, IMainForm
{
	public delegate void CheckForNewVersionEventHandler(frmMainBase frm, string server, int port);

	internal delegate void FormRegisteredEventHandler(object sender, FormEventArgs e);

	private static frmMainTDI m_TDIfrm;

	private static frmMainClassic m_MDIfrm;

	private static frmMainRibbon m_Ribbonfrm;

	private static int m_CurrentUIType = 0;

	private static bool m_CurrentUIWithRibbon = false;

	private static frmMainBase m_CurrentMainForm;

	private static frmMainBase m_NewMainForm;

	private static bool m_ResetDockFile = false;

	private List<Form> m_MdiFormsCopy;

	private MdiController m_mdiController;

	private MainToolbars m_MainToolbars;

	private bool m_Restart;

	private bool m_DisplayExitMessage;

	private bool m_InInsertMdiChildren;

	private static StringKeyValuePairSettingsManager<LVInterfaceSettingClass> m_Settings;

	private HelpProvider m_helpProvider;

	private bool m_SaveLayout;

	private string m_BackgroundImageFile;

	private bool m_themeInitialized;

	private string m_LastKnownCustomMenuFile;

	private string m_LastKnownMainMenuFile;

	private bool m_LogSQL;

	private RealTimeRefresh m_Remote;

	private string[] m_StartupAssembly;

	private string m_StartupMenu;

	private string[] m_StartupTypeName;

	private string[] m_StartupParam;

	private bool m_RemoteEnabled;

	private CParameters m_FormParam;

	private bool m_IsEasy;

	private string m_LicCompany;

	private DateTime m_LicExpireDate;

	private string m_LicKey;

	private int m_LicMaxUsers;

	private string m_LicModules;

	private string m_LVHelpFile;

	private string m_HostIP;

	private string m_HostName;

	public int _TerminalCheckCount;

	public bool IsLicValid;

	public virtual Form ActiveWindow
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CheckForNewVersionEventHandler CheckForNewVersionCallback { get; set; }

	public bool Logoff { get; set; }

	public bool Restart => m_Restart;

	internal MainToolbars MainToolbars
	{
		get
		{
			return m_MainToolbars;
		}
		set
		{
			m_MainToolbars = value;
		}
	}

	[DefaultValue(false)]
	public bool AutoDetectMdiChildren
	{
		get
		{
			return MdiController.Enabled;
		}
		set
		{
			MdiController.Enabled = value;
		}
	}

	internal MdiController MdiController
	{
		get
		{
			if (m_mdiController == null)
			{
				m_mdiController = new MdiController(this);
			}
			return m_mdiController;
		}
	}

	internal static bool ResetDockFile
	{
		get
		{
			return m_ResetDockFile;
		}
		set
		{
			m_ResetDockFile = value;
		}
	}

	internal static frmMainBase CurrentMainForm => m_CurrentMainForm;

	internal static frmMainBase NewMainForm
	{
		get
		{
			return m_NewMainForm;
		}
		set
		{
			m_NewMainForm = value;
		}
	}

	internal bool InInsertMdiChildren => m_InInsertMdiChildren;

	internal static StringKeyValuePairSettingsManager<LVInterfaceSettingClass> Settings => m_Settings;

	public bool SaveLayout
	{
		get
		{
			return m_SaveLayout;
		}
		set
		{
			m_SaveLayout = value;
		}
	}

	public override Image BackgroundImage
	{
		get
		{
			return base.BackgroundImage;
		}
		set
		{
			base.BackgroundImage = value;
			BackgroundImageLayout = ImageLayout.Center;
		}
	}

	public string BackgroundImageFile
	{
		get
		{
			return m_BackgroundImageFile;
		}
		set
		{
			m_BackgroundImageFile = value;
		}
	}

	public string LastKnownCustomMenuFile
	{
		get
		{
			return m_LastKnownCustomMenuFile;
		}
		set
		{
			m_LastKnownCustomMenuFile = value;
		}
	}

	public string LastKnownMainMenuFile
	{
		get
		{
			return m_LastKnownMainMenuFile;
		}
		set
		{
			m_LastKnownMainMenuFile = value;
		}
	}

	public bool LogSQL
	{
		get
		{
			return m_LogSQL;
		}
		set
		{
			m_LogSQL = value;
		}
	}

	[Browsable(false)]
	public override Form[] MdiChildren
	{
		get
		{
			if (MdiController.Enabled)
			{
				return MdiController.MdiChildren.ToArray();
			}
			return base.MdiChildren;
		}
	}

	public RealTimeRefresh Remote
	{
		get
		{
			return m_Remote;
		}
		set
		{
			m_Remote = value;
		}
	}

	public override RightToLeft RightToLeft
	{
		[DebuggerStepThrough]
		get
		{
			return base.RightToLeft;
		}
		[DebuggerStepThrough]
		set
		{
			base.RightToLeft = value;
		}
	}

	public string[] StartupAssembly
	{
		get
		{
			return m_StartupAssembly;
		}
		set
		{
			m_StartupAssembly = value;
		}
	}

	public string StartupMenu
	{
		get
		{
			return m_StartupMenu;
		}
		set
		{
			m_StartupMenu = value;
		}
	}

	public string[] StartupTypeName
	{
		get
		{
			return m_StartupTypeName;
		}
		set
		{
			m_StartupTypeName = value;
		}
	}

	public string[] StartupParam
	{
		get
		{
			return m_StartupParam;
		}
		set
		{
			m_StartupParam = value;
		}
	}

	public override string Text
	{
		[DebuggerStepThrough]
		get
		{
			return base.Text;
		}
		[DebuggerStepThrough]
		set
		{
			base.Text = value;
		}
	}

	public bool RemoteEnabled
	{
		get
		{
			return m_RemoteEnabled;
		}
		set
		{
			m_RemoteEnabled = value;
		}
	}

	public string BuildDate => BuildInfoNew.BuildDate;

	public string BuildVersion => BuildInfoNew.BuildVersion;

	public override object FormParameters
	{
		get
		{
			return m_FormParam;
		}
		set
		{
			m_FormParam = (CParameters)value;
		}
	}

	public bool IsEasy
	{
		get
		{
			return m_IsEasy;
		}
		set
		{
			m_IsEasy = value;
		}
	}

	public string LicCompany
	{
		get
		{
			return m_LicCompany;
		}
		set
		{
			m_LicCompany = value;
		}
	}

	public int LicenseModules
	{
		get
		{
			int result = default;
			try
			{
				if (Operators.CompareString(LicModules, string.Empty, TextCompare: false) != 0)
				{
					result = int.Parse(LicModules, NumberStyles.AllowHexSpecifier);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = 1;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public DateTime LicExpireDate
	{
		get
		{
			return m_LicExpireDate;
		}
		set
		{
			m_LicExpireDate = value;
		}
	}

	public string LicKey
	{
		get
		{
			return m_LicKey;
		}
		set
		{
			m_LicKey = value;
		}
	}

	public int LicMaxUsers
	{
		get
		{
			return m_LicMaxUsers;
		}
		set
		{
			m_LicMaxUsers = value;
		}
	}

	public string LicModules
	{
		get
		{
			return m_LicModules;
		}
		set
		{
			m_LicModules = value;
		}
	}

	public string LVHelpFile
	{
		get
		{
			return m_LVHelpFile;
		}
		set
		{
			m_LVHelpFile = value;
		}
	}

	protected virtual object MainStatusInterface => null;

	protected virtual object MdiClientWindowInterface => null;

	public object MainStatus => MainStatusInterface;

	public string HostIP
	{
		get
		{
			return m_HostIP;
		}
		set
		{
			m_HostIP = value;
		}
	}

	public string HostName
	{
		get
		{
			return m_HostName;
		}
		set
		{
			m_HostName = value;
		}
	}

	internal event FormRegisteredEventHandler FormRegistered;

	public void JobChanged(string schedulername, string schedulerport, int id)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) == 0 || Operators.CompareString(schedulerport, string.Empty, TextCompare: false) == 0)
			{
				return;
			}
			Scheduler scheduler = new Scheduler();
			scheduler.SetInfo(schedulername, schedulerport);
			Task task = new Task([SpecialName] () =>
			{
				try
				{
					scheduler.JobChanged(this, id);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
			});
			task.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISchedulerCommunication.JobChanged(string schedulername, string schedulerport, int id)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobChanged
		this.JobChanged(schedulername, schedulerport, id);
	}

	public void JobRestart(string schedulername, string schedulerport, int id)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) != 0 && Operators.CompareString(schedulerport, string.Empty, TextCompare: false) != 0)
			{
				Scheduler scheduler = new Scheduler();
				scheduler.SetInfo(schedulername, schedulerport);
				Task task = new Task([SpecialName] () =>
				{
					scheduler.JobRestart(this, id);
				});
				task.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISchedulerCommunication.JobRestart(string schedulername, string schedulerport, int id)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobRestart
		this.JobRestart(schedulername, schedulerport, id);
	}

	public void JobStartNow(string schedulername, string schedulerport, int id)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) != 0 && Operators.CompareString(schedulerport, string.Empty, TextCompare: false) != 0)
			{
				Scheduler scheduler = new Scheduler();
				scheduler.SetInfo(schedulername, schedulerport);
				Task task = new Task([SpecialName] () =>
				{
					scheduler.JobStartNow(this, id);
				});
				task.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISchedulerCommunication.JobStartNow(string schedulername, string schedulerport, int id)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobStartNow
		this.JobStartNow(schedulername, schedulerport, id);
	}

	public string JobCommandOptions(string schedulername, string schedulerport, int id)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) != 0 && Operators.CompareString(schedulerport, string.Empty, TextCompare: false) != 0)
			{
				Scheduler scheduler = new Scheduler();
				scheduler.SetInfo(schedulername, schedulerport);
				return scheduler.JobCommandOptions(this, id);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return null;
	}

	string ISchedulerCommunication.JobCommandOptions(string schedulername, string schedulerport, int id)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobCommandOptions
		return this.JobCommandOptions(schedulername, schedulerport, id);
	}

	public void JobCommand(string schedulername, string schedulerport, int id, string options)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) != 0 && Operators.CompareString(schedulerport, string.Empty, TextCompare: false) != 0)
			{
				Scheduler scheduler = new Scheduler();
				scheduler.SetInfo(schedulername, schedulerport);
				Task task = new Task([SpecialName] () =>
				{
					scheduler.JobCommand(this, id, options);
				});
				task.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISchedulerCommunication.JobCommand(string schedulername, string schedulerport, int id, string options)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobCommand
		this.JobCommand(schedulername, schedulerport, id, options);
	}

	public void JobStop(string schedulername, string schedulerport, int id)
	{
		try
		{
			if (Operators.CompareString(schedulername, string.Empty, TextCompare: false) != 0 && Operators.CompareString(schedulerport, string.Empty, TextCompare: false) != 0)
			{
				Scheduler scheduler = new Scheduler();
				scheduler.SetInfo(schedulername, schedulerport);
				Task task = new Task([SpecialName] () =>
				{
					scheduler.JobStop(this, id);
				});
				task.Start();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISchedulerCommunication.JobStop(string schedulername, string schedulerport, int id)
	{
		//ILSpy generated this explicit interface implementation from .override directive in JobStop
		this.JobStop(schedulername, schedulerport, id);
	}

	public static frmMainBase GetMainForm(ILVisionForm frm)
	{
		MantisLocalizationManager.LoadMessages(frm);
		LocalizationProvider<RadDockLocalizationProvider>.CurrentProvider = new DockingLocalizationProvider();
		LocalizationProvider<RadPageViewLocalizationProvider>.CurrentProvider = new PageViewLocalizationProvider();
		LocalizationProvider<RadWizardLocalizationProvider>.CurrentProvider = new WizardLocalizationProvider();
		LocalizationProvider<Telerik.WinControls.UI.Localization.PdfViewerLocalizationProvider>.CurrentProvider = new PdfViewerLocalizationProvider();
		m_Settings = new StringKeyValuePairSettingsManager<LVInterfaceSettingClass>("UI", frm, Environment.SpecialFolder.LocalApplicationData);
		m_CurrentUIType = m_Settings.Settings.UserInterfaceType;
		switch (m_Settings.Settings.UserInterfaceType)
		{
		case 0:
			if (m_Settings.Settings.UseRibbon)
			{
				m_CurrentMainForm = new frmMainRibbon();
				m_CurrentUIWithRibbon = true;
			}
			else
			{
				m_CurrentMainForm = new frmMainTDI();
			}
			break;
		case 1:
			m_CurrentMainForm = new frmMainClassic();
			break;
		}
		m_CurrentMainForm.SaveLayout = m_Settings.Settings.KeepFormsOnClose;
		m_CurrentMainForm.Shown += [SpecialName] (object sender, EventArgs e) =>
		{
			if (m_CurrentMainForm is frmMainRibbon)
			{
				((RadRibbonFormBehavior)m_CurrentMainForm.FormBehavior).AllowTheming = m_Settings.Settings.AeroMode;
			}
			else
			{
				m_CurrentMainForm.AllowTheming = !m_Settings.Settings.AeroMode;
			}
		};
		return m_CurrentMainForm;
	}

	public frmMainBase()
	{
		m_Restart = false;
		m_DisplayExitMessage = true;
		m_InInsertMdiChildren = false;
		m_SaveLayout = false;
		m_themeInitialized = false;
		m_LastKnownCustomMenuFile = "";
		m_LastKnownMainMenuFile = "";
		m_LogSQL = false;
		m_RemoteEnabled = false;
		m_IsEasy = false;
		_TerminalCheckCount = 0;
		IsLicValid = false;
		if (m_Settings != null)
		{
			m_Settings.SettingChanged += OnSettingChanged;
			m_Settings.SettingChanging += OnSettingChanging;
			m_Settings.SettingsLoaded += OnSettingsLoaded;
			m_Settings.SettingsSaving += OnSettingsSaving;
		}
		FormParameters = new CParameters();
	}

	protected virtual void OnSettingChanged(object sender, SettingChangedEventArgs<string> e)
	{
	}

	protected virtual void OnSettingChanging(object sender, SettingChangingEventArgs<string> e)
	{
	}

	protected virtual void OnSettingsLoaded(object sender, EventArgs e)
	{
	}

	protected virtual void OnSettingsSaving(object sender, CancelEventArgs e)
	{
		if (m_CurrentUIType != m_Settings.Settings.UserInterfaceType)
		{
			if (m_DisplayExitMessage)
			{
				MessageBox.Show(m_CurrentMainForm.GetFormMessage("MSG_RestartToApplyChanges"), m_CurrentMainForm.Text);
				m_Restart = true;
				m_DisplayExitMessage = false;
				Close();
			}
		}
		else if (m_CurrentUIWithRibbon != m_Settings.Settings.UseRibbon && m_CurrentUIType == 0)
		{
			if (m_DisplayExitMessage)
			{
				MessageBox.Show(m_CurrentMainForm.GetFormMessage("MSG_RestartToApplyChanges"), m_CurrentMainForm.Text);
				m_Restart = true;
				m_DisplayExitMessage = false;
				Close();
			}
		}
		else
		{
			m_CurrentMainForm.SaveLayout = m_Settings.Settings.KeepFormsOnClose;
		}
		if (m_CurrentMainForm is frmMainRibbon)
		{
			((RadRibbonFormBehavior)m_CurrentMainForm.FormBehavior).AllowTheming = m_Settings.Settings.AeroMode;
		}
		else
		{
			m_CurrentMainForm.AllowTheming = !m_Settings.Settings.AeroMode;
		}
		if (m_ResetDockFile && m_DisplayExitMessage)
		{
			MessageBox.Show(m_CurrentMainForm.GetFormMessage("MSG_RestartToApplyChanges"), m_CurrentMainForm.Text);
			m_Restart = true;
			m_DisplayExitMessage = false;
			Close();
		}
	}

	protected virtual void InsertMdiChildren(object sender, EventArgs e)
	{
		try
		{
			m_InInsertMdiChildren = true;
			foreach (Form item in m_MdiFormsCopy)
			{
				if (item.MdiParent == null)
				{
					item.Parent = null;
				}
				item.MdiParent = null;
				item.MdiParent = this;
				if (item is LVBasicForm)
				{
					((LVBasicForm)item).MainForm = this;
				}
				item.Show();
			}
			m_InInsertMdiChildren = false;
			m_MdiFormsCopy = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	public virtual string GetStatusBarPanelText(string name)
	{
		return "";
	}

	public virtual int AddStatusBarPanel(string name, string text)
	{
		int result = default;
		return result;
	}

	int IMainForm.AddStatusBarPanel(string name, string text)
	{
		//ILSpy generated this explicit interface implementation from .override directive in AddStatusBarPanel
		return this.AddStatusBarPanel(name, text);
	}

	public virtual void ChangeStatusBarPanel(string name, string text)
	{
	}

	public new void Close()
	{
		base.Close();
	}

	void IMainForm.Close()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Close
		this.Close();
	}

	public new void Dispose()
	{
		m_Settings.SettingChanged -= OnSettingChanged;
		m_Settings.SettingChanging -= OnSettingChanging;
		m_Settings.SettingsLoaded -= OnSettingsLoaded;
		m_Settings.SettingsSaving -= OnSettingsSaving;
		base.Dispose();
	}

	void IMainForm.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}

	public new string GetFormMessage(string code)
	{
		return base.GetFormMessage(code);
	}

	string IMainForm.GetFormMessage(string code)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetFormMessage
		return this.GetFormMessage(code);
	}

	public void ThemeInit()
	{
		if (!m_themeInitialized)
		{
			m_themeInitialized = true;
			LVisionTheme.PreLoading = false;
			ToolStripManager.RendererChanged += ToolStripRendererChanged;
			LVisionTheme.Instance.LoadTheme(m_Settings.Settings.Theme);
		}
	}

	private void ToolStripRendererChanged(object sender, EventArgs e)
	{
		try
		{
			foreach (Control control in Controls)
			{
				if (control is ToolStripContainer toolStripContainer)
				{
					toolStripContainer.LeftToolStripPanel.Renderer = ToolStripManager.Renderer;
					toolStripContainer.RightToolStripPanel.Renderer = ToolStripManager.Renderer;
					toolStripContainer.BottomToolStripPanel.Renderer = ToolStripManager.Renderer;
					toolStripContainer.TopToolStripPanel.Renderer = ToolStripManager.Renderer;
				}
				else if (control is ToolStripPanel toolStripPanel)
				{
					toolStripPanel.Renderer = ToolStripManager.Renderer;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	public virtual void Init()
	{
	}

	void IMainForm.Init()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Init
		this.Init();
	}

	internal virtual void HelpInit()
	{
		Inithelp();
	}

	void IMainForm.InitHelp()
	{
		//ILSpy generated this explicit interface implementation from .override directive in HelpInit
		this.HelpInit();
	}

	protected override void Inithelp()
	{
		if (Operators.CompareString(LVHelpFile, string.Empty, TextCompare: false) != 0 && Operators.CompareString(LVHelpFile.ToLower(), "debughelp", TextCompare: false) != 0)
		{
			m_helpProvider = new HelpProvider();
			m_helpProvider.HelpNamespace = LVHelpFile;
			m_helpProvider.SetHelpNavigator(this, HelpNavigator.Index);
		}
	}

	public virtual void RefreshMenu()
	{
	}

	void IMainForm.RefreshMenu()
	{
		//ILSpy generated this explicit interface implementation from .override directive in RefreshMenu
		this.RefreshMenu();
	}

	public void ShowFirstForms()
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		if (StartupAssembly == null || StartupTypeName == null || StartupAssembly.Length != StartupTypeName.Length)
		{
			return;
		}
		checked
		{
			int num = StartupAssembly.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				try
				{
					if (i < StartupParam.Length && Operators.CompareString(StartupParam[i], string.Empty, TextCompare: false) != 0)
					{
						controlRoutines.ShowFormFromAssembly(this, StartupAssembly[i], StartupTypeName[i], 0, null, AllowMultiple: false, StartupParam[i]);
					}
					else
					{
						controlRoutines.ShowFormFromAssembly(this, StartupAssembly[i], StartupTypeName[i]);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception pex = ex;
					CException.Message(pex);
					ProjectData.ClearProjectError();
				}
			}
		}
	}

	void IMainForm.ShowFirstForms()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ShowFirstForms
		this.ShowFirstForms();
	}

	public RfWorkstation_3 GetWorkstationInfo()
	{
		if (m_Remote != null)
		{
			return m_Remote.GetMyWorkstationInfo_3();
		}
		return null;
	}

	RfWorkstation_3 IRemoteWorkstation.GetWorkstationInfo()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetWorkstationInfo
		return this.GetWorkstationInfo();
	}

	public RfWorkstation_3[] GetWorkstationsInfo()
	{
		if (m_Remote != null)
		{
			return m_Remote.GetAllWorkstationInfo_3();
		}
		return null;
	}

	RfWorkstation_3[] IRemoteWorkstation.GetWorkstationsInfo()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetWorkstationsInfo
		return this.GetWorkstationsInfo();
	}

	public bool SetWorkstationInfo(RfWorkstation_3 info)
	{
		if (info != null && m_Remote != null && m_RemoteEnabled)
		{
			m_Remote.SetMyWorkstationInfo_3(info);
		}
		bool result = default;
		return result;
	}

	bool IRemoteWorkstation.SetWorkstationInfo(RfWorkstation_3 info)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetWorkstationInfo
		return this.SetWorkstationInfo(info);
	}

	public virtual void AddControl(Control ctrl)
	{
	}

	void ILVMainForm.AddControl(Control ctrl)
	{
		//ILSpy generated this explicit interface implementation from .override directive in AddControl
		this.AddControl(ctrl);
	}

	protected void ShowOptionsForm()
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		frmUIOptions frmUIOptions2 = (frmUIOptions)controlRoutines.CreateFormFromAssembly(this, "LVMain", "frmUIOptions", 0, AllowMultiple: false, null, modal: true);
		frmUIOptions2.MainForm = this;
		frmUIOptions2.Owner = this;
		frmUIOptions2.Init(Settings);
		try
		{
			controlRoutines.ShowForm(frmUIOptions2, modal: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ShowErrorMessage(string msg)
	{
		MessageBox.Show(this, msg, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	public void CloseLV()
	{
		Close();
	}

	public void ValidateLicense()
	{
		if (_TerminalCheckCount == 0)
		{
			modMain.CheckForTerminalServices();
		}
		checked
		{
			_TerminalCheckCount++;
			if (_TerminalCheckCount > 5)
			{
				_TerminalCheckCount = 0;
			}
			try
			{
				if (!IsLicValid)
				{
					if (Operators.CompareString(m_LicCompany, "0959", TextCompare: false) == 0)
					{
						IsLicValid = true;
					}
					object userDefaultLinks = Security.GetUserDefaultLinks(this);
					if (Operators.ConditionalCompareObjectNotEqual(userDefaultLinks, string.Empty, TextCompare: false))
					{
						m_Remote.ValidateLicense(m_LicKey, CLicense.CryptActivationKey(Conversions.ToString(userDefaultLinks)).Replace("'", "''"));
					}
					else
					{
						m_Remote.ValidateLicense(m_LicKey, "");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	public bool ShowLicenceFrom()
	{
		SQLExecutedEventHandler sQLExecuted = Info.SQLExecuted;
		bool result;
		bool flag;
		try
		{
			Info.SQLExecuted = null;
			if (Remote == null)
			{
				result = false;
			}
			else
			{
				int maxUsers = default;
				string sCompany = default;
				DateTime sExpireDate = default;
				int daysLeft = default;
				string sModules = default;
				int maxUsers2 = default;
				string sCompany2 = default;
				DateTime sExpireDate2 = default;
				string sModules2 = default;
				while (true)
				{
					flag = false;
					try
					{
						frmLicense frmLicense2 = new frmLicense();
						string text = Security.GenerateActivationKey(this);
						frmLicense2.txtActivation.Text = Security.MakeDisplayActivationKeyString(this, LicCompany, CLicense.CryptActivationKey(text));
						if (Operators.CompareString(LicKey, string.Empty, TextCompare: false) != 0 && LicKey.Length == 32)
						{
							frmLicense2.txtKey1.Text = LicKey.Substring(0, 4);
							frmLicense2.txtKey2.Text = LicKey.Substring(4, 4);
							frmLicense2.txtKey3.Text = LicKey.Substring(8, 4);
							frmLicense2.txtKey4.Text = LicKey.Substring(12, 4);
							frmLicense2.txtKey5.Text = LicKey.Substring(16, 4);
							frmLicense2.txtKey6.Text = LicKey.Substring(20, 4);
							frmLicense2.txtKey7.Text = LicKey.Substring(24, 4);
							frmLicense2.txtKey8.Text = LicKey.Substring(28, 4);
							frmLicense2.GroupBox1.Visible = true;
							frmLicense2.GroupBoxWebKey.Visible = false;
						}
						else
						{
							frmLicense2.GroupBox1.Visible = false;
							frmLicense2.GroupBoxWebKey.Visible = true;
							frmLicense2.TextBoxWebKey.Text = LicKey;
						}
						string text2;
						try
						{
							while (true)
							{
								switch (frmLicense2.ShowDialog(this))
								{
								case DialogResult.OK:
									text2 = ((Operators.CompareString(frmLicense2.TextBoxWebKey.Text, string.Empty, TextCompare: false) == 0) ? (frmLicense2.txtKey1.Text + frmLicense2.txtKey2.Text + frmLicense2.txtKey3.Text + frmLicense2.txtKey4.Text + frmLicense2.txtKey5.Text + frmLicense2.txtKey6.Text + frmLicense2.txtKey7.Text + frmLicense2.txtKey8.Text) : frmLicense2.TextBoxWebKey.Text);
									break;
								case DialogResult.Yes:
									goto IL_02a3;
								default:
									text2 = string.Empty;
									break;
								}
								break;
								IL_02a3:
								LogUsers logUsers = new LogUsers();
								logUsers.XX(this, frmLicense2.txtActivation.Text, LicKey);
							}
							frmLicense2.Close();
							frmLicense2.Dispose();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							result = false;
							ProjectData.ClearProjectError();
							goto end_IL_003b;
						}
						if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
						{
							if (Operators.CompareString(LicKey, string.Empty, TextCompare: false) != 0 && Operators.CompareString(LicKey, text2, TextCompare: false) == 0)
							{
								try
								{
									bool flag2 = true;
									bool bIsPartner = false;
									if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
									{
										flag2 = Security.ValidateKey(this, text2, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, text, ref sModules, null, ref bIsPartner);
										if (flag2 && !bIsPartner)
										{
											Security.SetUserDefaultLinks(this, CLicense.CryptActivationKey(text));
										}
									}
									if (flag2 && !bIsPartner)
									{
										if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
										{
											Security.Reset(text2, CLicense.CryptActivationKey(text), this);
										}
										else
										{
											Security.Reset(text2, null, this);
										}
										if (Remote != null && Operators.CompareString(CLicense.CryptActivationKey(text), Security.GetUserDefaultLinks(this), TextCompare: false) == 0)
										{
											Remote.ChangeLicense(text2, CLicense.CryptActivationKey(text).Replace("'", "''"));
										}
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									ProjectData.ClearProjectError();
								}
								flag = true;
							}
							else if (text2.Length < 255)
							{
								bool bIsPartner2 = false;
								bool flag3 = Security.ValidateKey(this, text2, ref maxUsers2, ref sCompany2, ref sExpireDate2, ref daysLeft, text, ref sModules2, null, ref bIsPartner2);
								if (flag3 && bIsPartner2)
								{
									LicMaxUsers = maxUsers2;
									LicCompany = sCompany2;
									LicModules = sModules2;
									LicExpireDate = sExpireDate2;
									LicKey = text2;
									flag = true;
								}
								else if (flag3)
								{
									if (Operators.CompareString(LicCompany, string.Empty, TextCompare: false) == 0 || Operators.CompareString(sCompany2, string.Empty, TextCompare: false) == 0 || Operators.CompareString(LicCompany, sCompany2, TextCompare: false) != 0)
									{
									}
									int num = ((Operators.CompareString(sModules2, string.Empty, TextCompare: false) != 0) ? int.Parse(sModules2, NumberStyles.AllowHexSpecifier) : 0);
									if ((num & 0x8000) != 32768)
									{
										throw new SecurityExceptions.LicenceWrongVersionException();
									}
									WsDepositors wsDepositors = new WsDepositors();
									if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
									{
										Security.SetUserDefaultLinks(this, CLicense.CryptActivationKey(text));
									}
									if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
									{
										Security.Reset(text2, CLicense.CryptActivationKey(text), this);
									}
									else
									{
										Security.Reset(text2, null, this);
									}
									try
									{
										if (Remote != null)
										{
											if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
											{
												Remote.ChangeLicense(text2, CLicense.CryptActivationKey(text).Replace("'", "''"));
											}
											else
											{
												Remote.ChangeLicense(text2, "");
											}
										}
									}
									catch (Exception ex5)
									{
										ProjectData.SetProjectError(ex5);
										Exception ex6 = ex5;
										ProjectData.ClearProjectError();
									}
									LicMaxUsers = maxUsers2;
									LicCompany = sCompany2;
									LicModules = sModules2;
									LicExpireDate = sExpireDate2;
									LicKey = text2;
									flag = true;
								}
							}
						}
						goto IL_082c;
						end_IL_003b:;
					}
					catch (SecurityExceptions.LicenceWrongVersionException ex7)
					{
						ProjectData.SetProjectError(ex7);
						SecurityExceptions.LicenceWrongVersionException ex8 = ex7;
						string text3 = GetFormMessage("MSG_NoAccessToForm");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "You do not have access rights for this operation";
						}
						MessageBox.Show(text3 + ": Version 3+", Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.ExpiredKeyException ex9)
					{
						ProjectData.SetProjectError(ex9);
						SecurityExceptions.ExpiredKeyException ex10 = ex9;
						string text3 = GetFormMessage("MSG_LicenseExpiredError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "Licence Key has Expired";
						}
						MessageBox.Show(text3, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.LicenceViolationException ex11)
					{
						ProjectData.SetProjectError(ex11);
						SecurityExceptions.LicenceViolationException ex12 = ex11;
						MessageBox.Show(GetFormMessage("MSG_MaxUsersConnected"), Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.InvalidKeyException ex13)
					{
						ProjectData.SetProjectError(ex13);
						SecurityExceptions.InvalidKeyException ex14 = ex13;
						string text3 = GetFormMessage("MSG_InvalidKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "The license key is invalid. Please enter a valid license key.";
						}
						MessageBox.Show(text3, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.MissingKeyException ex15)
					{
						ProjectData.SetProjectError(ex15);
						SecurityExceptions.MissingKeyException ex16 = ex15;
						string text3 = GetFormMessage("MSG_NoLicenseKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "No license key found. Please enter a license key.";
						}
						MessageBox.Show(text3, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						string text3 = GetFormMessage("MSG_InvalidKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "The license key is invalid. Please enter a valid license key.";
						}
						MessageBox.Show(text3, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					break;
					IL_082c:
					if (flag)
					{
						IsLicValid = true;
					}
					goto IL_084f;
				}
			}
		}
		finally
		{
			Info.SQLExecuted = sQLExecuted;
		}
		goto IL_0855;
		IL_084f:
		result = flag;
		goto IL_0855;
		IL_0855:
		return result;
	}

	protected void ShowAboutForm()
	{
		try
		{
			frmAbout frmAbout2 = new frmAbout();
			frmAbout2.IsEasy = IsEasy;
			if (IsEasy)
			{
				frmAbout2.Text = "ant LVision Easy";
			}
			else
			{
				frmAbout2.Text = "ant LVision";
			}
			if (ConfigurationManager.AppSettings.AllKeys.Contains("SupportMailAddress"))
			{
				string value = ConfigurationManager.AppSettings["SupportMailAddress"];
				if (!string.IsNullOrEmpty(value))
				{
					frmAbout2.linkEmail2Value.Text = value;
				}
			}
			frmAbout2.AppExpireDate = LicExpireDate.ToShortDateString();
			frmAbout2.AppCompany = LicCompany;
			frmAbout2.AppMaxUsers = LicMaxUsers;
			frmAbout2.AppKey = Security.MakeDisplayActivationKeyString(this, LicCompany, null);
			frmAbout2.ShowDialog(this);
			frmAbout2.Close();
			frmAbout2.Dispose();
			frmAbout2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	protected override void OnLoad(Size desiredSize)
	{
		base.OnLoad(desiredSize);
		MdiController.Load();
		MdiController.FormClose += MdiControllerFormClose;
		MdiController.FormRegistered += MdiControllerFormRegistered;
		MdiController.FormTextChanged += MdiControllerFormTextChanged;
		MdiController.FormTextChanged += OnFormRegistered;
	}

	internal void OnFormRegistered(object sender, FormEventArgs e)
	{
		FormRegistered?.Invoke(this, e);
	}

	internal virtual void MdiControllerFormClose(object sender, FormEventArgs e)
	{
	}

	internal virtual void MdiControllerFormRegistered(object sender, FormEventArgs e)
	{
	}

	internal virtual void MdiControllerFormTextChanged(object sender, FormEventArgs e)
	{
	}

	protected override void OnBackColorChanged(EventArgs e)
	{
		base.OnBackColorChanged(e);
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
	}

	public static T FindAncestor<T>(Control child) where T : Control
	{
		T result;
		if (child == null)
		{
			result = null;
		}
		else
		{
			Control control = child.Parent;
			while (control != null)
			{
				if (!(control is T result2))
				{
					control = control.Parent;
					continue;
				}
				return result2;
			}
			result = null;
		}
		return result;
	}

	public static T FindDescendant<T>(Control parent) where T : Control
	{
		T result;
		if (parent == null)
		{
			result = null;
		}
		else
		{
			Queue<Control> queue = new Queue<Control>();
			queue.Enqueue(parent);
			while (queue.Count > 0)
			{
				Control control = queue.Dequeue();
				foreach (Control control2 in control.Controls)
				{
					if (!(control2 is T result2))
					{
						queue.Enqueue(control2);
						continue;
					}
					return result2;
				}
			}
			result = null;
		}
		return result;
	}

	internal Bitmap GetImage(Icon icon, Size size)
	{
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.Transparent);
			graphics.DrawIcon(icon, new Rectangle(0, 0, size.Width, size.Height));
		}
		return bitmap;
	}

	protected virtual void ShowTraceForm(frmMainBase child)
	{
		try
		{
			if ((LicenseModules & -1) == 0)
			{
				return;
			}
			frmSQLTrace frmSQLTrace2 = child.MdiChildren.OfType<frmSQLTrace>().FirstOrDefault();
			if (frmSQLTrace2 == null)
			{
				SQLExecutedEventHandler sQLExecuted = [SpecialName] (object sender, SQLExecutedEventArgs e) =>
				{
					try
					{
						if (frmSQLTrace2 != null)
						{
							ListViewItem listViewItem = frmSQLTrace2.lvTrace.Items.Add(e.Time.ToString("hh:mm:ss.ffff"));
							listViewItem.SubItems.Add(e.Duration.ToString());
							listViewItem.SubItems.Add(e.SQL);
							listViewItem.EnsureVisible();
						}
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						ProjectData.ClearProjectError();
					}
				};
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(child, "LVMain", "frmSQLTrace");
				frmSQLTrace2 = child.MdiChildren.OfType<frmSQLTrace>().FirstOrDefault();
				if (frmSQLTrace2 == null)
				{
					return;
				}
				frmSQLTrace2.FormClosed += [SpecialName] (object ss, FormClosedEventArgs ee) =>
				{
					try
					{
						child.Info.SQLExecuted = null;
						Form[] mdiChildren3 = child.MdiChildren;
						foreach (Form form3 in mdiChildren3)
						{
							if (form3 is LVBasicForm)
							{
								LVBasicForm lVBasicForm3 = (LVBasicForm)form3;
								lVBasicForm3.Info.SQLExecuted = null;
							}
						}
						while (true)
						{
							IEnumerable<TextWriterTraceListener> enumerable2 = Trace.Listeners.OfType<TextWriterTraceListener>();
							if (enumerable2 == null || enumerable2.Count() == 0)
							{
								break;
							}
							Trace.Listeners.Remove(enumerable2.ElementAt(0));
						}
					}
					catch (Exception ex2)
					{
						ProjectData.SetProjectError(ex2);
						Exception ex3 = ex2;
						ProjectData.ClearProjectError();
					}
				};
				Trace.Listeners.Add(new TextWriterTraceListener(new SQLTraceListener(frmSQLTrace2.lvTrace)));
				Form[] mdiChildren = child.MdiChildren;
				foreach (Form form in mdiChildren)
				{
					if (form is LVBasicForm)
					{
						LVBasicForm lVBasicForm = (LVBasicForm)form;
						lVBasicForm.Info.SQLExecuted = sQLExecuted;
					}
				}
				child.Info.SQLExecuted = sQLExecuted;
				return;
			}
			child.Info.SQLExecuted = null;
			Form[] mdiChildren2 = child.MdiChildren;
			foreach (Form form2 in mdiChildren2)
			{
				if (form2 is LVBasicForm)
				{
					LVBasicForm lVBasicForm2 = (LVBasicForm)form2;
					lVBasicForm2.Info.SQLExecuted = null;
				}
			}
			frmSQLTrace2.Close();
			frmSQLTrace2.Dispose();
			while (true)
			{
				IEnumerable<TextWriterTraceListener> enumerable = Trace.Listeners.OfType<TextWriterTraceListener>();
				if (enumerable == null || enumerable.Count() == 0)
				{
					break;
				}
				Trace.Listeners.Remove(enumerable.ElementAt(0));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}
}
