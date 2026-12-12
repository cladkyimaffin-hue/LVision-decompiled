using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Login.My.Resources;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.UI;

namespace Mantis.LVision.Login;

[DesignerGenerated]
public class frmNewLogin : Form, ILVisionForm
{
	public delegate void LogisticSiteChangedEventHandler(object sender, EventArgs e);

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LogoPanel")]
	private LVPanelControl _LogoPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("MainSplashPanel")]
	private LVPanelControl _MainSplashPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("StatusPanel")]
	private LVPanelControl _StatusPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUser")]
	private LVLabel _lblUser;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblPassword")]
	private LVLabel _lblPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDC")]
	private LVLinklabel _lblDC;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboDC")]
	private LVCombobox _cboDC;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLang")]
	private LVCombobox _cboLang;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLogisticSite")]
	private LVCombobox _cboLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLogisticSite")]
	private LVLabel _lblLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLanguage")]
	private LVLabel _lblLanguage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private LVButton _btnCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private LVButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtUser")]
	private LVTextBox _txtUser;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtPwd")]
	private LVTextBox _txtPwd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLiveUpdate")]
	private LinkLabel _lblLiveUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblEasy")]
	private Label _lblEasy;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCopyright")]
	private RadLabel _lblCopyright;

	public const int WM_NCLBUTTONDOWN = 161;

	public const int HT_CAPTION = 2;

	private bool _UseLSAccessLED;

	private int m_logonType;

	private string m_WebServiceConnectUrl;

	private DataSet m_UserInfoDataset;

	private string m_UserCategories;

	private DataSet m_LogisticSiteDataset;

	private DataSet m_LanguagesDataset;

	private string m_ConnectionString;

	private string m_OriginalConnectionString;

	private int m_LanguageID;

	private string m_UserName;

	private int m_UserID;

	private int m_DomainID;

	private int m_LogisticSiteID;

	private int m_DebugLevel;

	private int m_CurrentID;

	private int m_DataBaseType;

	private int m_MetricSystemID;

	private string m_ExecutablePath;

	private int m_SessionID;

	private string m_RemoteMachine;

	private string m_RemoteTcpPort;

	private int[] m_DepositorAccess;

	private int[] m_LogisticSiteAccess;

	private int m_LogisticUnitID;

	private int m_EmployeeID;

	private int m_MaxRecords;

	private bool m_isOverride;

	private bool m_ShowMaximized;

	private bool m_Test;

	private bool m_isEasy;

	private Thread m_Thread;

	private LVMessage[] m_Messages;

	private int m_Right2Left;

	private LVisionInfo m_Info;

	private ILVisionForm.OnProgressEventHandler m_Progress;

	private int m_DataBaseVersionMajor;

	private int m_DataBaseVersionMinor;

	private bool m_Local;

	private int[] m_MultipleIDs;

	private string m_DatasetPath;

	private CParameters m_Parameters;

	internal virtual LVPanelControl LogoPanel
	{
		[CompilerGenerated]
		get
		{
			return _LogoPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVPanelControl lVPanelControl = _LogoPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove -= value2;
			}
			_LogoPanel = value;
			lVPanelControl = _LogoPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove += value2;
			}
		}
	}

	internal virtual LVPanelControl MainSplashPanel
	{
		[CompilerGenerated]
		get
		{
			return _MainSplashPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVPanelControl lVPanelControl = _MainSplashPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove -= value2;
			}
			_MainSplashPanel = value;
			lVPanelControl = _MainSplashPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove += value2;
			}
		}
	}

	internal virtual LVPanelControl StatusPanel
	{
		[CompilerGenerated]
		get
		{
			return _StatusPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVPanelControl lVPanelControl = _StatusPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove -= value2;
			}
			_StatusPanel = value;
			lVPanelControl = _StatusPanel;
			if (lVPanelControl != null)
			{
				lVPanelControl.MouseMove += value2;
			}
		}
	}

	internal virtual LVLabel lblUser
	{
		[CompilerGenerated]
		get
		{
			return _lblUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVLabel lVLabel = _lblUser;
			if (lVLabel != null)
			{
				lVLabel.MouseMove -= value2;
			}
			_lblUser = value;
			lVLabel = _lblUser;
			if (lVLabel != null)
			{
				lVLabel.MouseMove += value2;
			}
		}
	}

	internal virtual LVLabel lblPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVLabel lVLabel = _lblPassword;
			if (lVLabel != null)
			{
				lVLabel.MouseMove -= value2;
			}
			_lblPassword = value;
			lVLabel = _lblPassword;
			if (lVLabel != null)
			{
				lVLabel.MouseMove += value2;
			}
		}
	}

	internal virtual LVLinklabel lblDC
	{
		[CompilerGenerated]
		get
		{
			return _lblDC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblDC_LinkClicked;
			MouseEventHandler value3 = FormOnMouseMove;
			LVLinklabel lVLinklabel = _lblDC;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked -= value2;
				lVLinklabel.MouseMove -= value3;
			}
			_lblDC = value;
			lVLinklabel = _lblDC;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked += value2;
				lVLinklabel.MouseMove += value3;
			}
		}
	}

	internal virtual LVCombobox cboDC
	{
		[CompilerGenerated]
		get
		{
			return _cboDC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cboDC_SelectedIndexChanged;
			EventHandler value2 = cboDC_DropDown;
			EventHandler value3 = cboDC_DropDownClosed;
			LVCombobox lVCombobox = _cboDC;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
				lVCombobox.DropDown -= value2;
				lVCombobox.DropDownClosed -= value3;
			}
			_cboDC = value;
			lVCombobox = _cboDC;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
				lVCombobox.DropDown += value2;
				lVCombobox.DropDownClosed += value3;
			}
		}
	}

	internal virtual LVCombobox cboLang
	{
		[CompilerGenerated]
		get
		{
			return _cboLang;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cboLang_SelectedIndexChanged;
			LVCombobox lVCombobox = _cboLang;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cboLang = value;
			lVCombobox = _cboLang;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual LVCombobox cboLogisticSite
	{
		[CompilerGenerated]
		get
		{
			return _cboLogisticSite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboLogisticSite = value;
		}
	}

	internal virtual LVLabel lblLogisticSite
	{
		[CompilerGenerated]
		get
		{
			return _lblLogisticSite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVLabel lVLabel = _lblLogisticSite;
			if (lVLabel != null)
			{
				lVLabel.MouseMove -= value2;
			}
			_lblLogisticSite = value;
			lVLabel = _lblLogisticSite;
			if (lVLabel != null)
			{
				lVLabel.MouseMove += value2;
			}
		}
	}

	internal virtual LVLabel lblLanguage
	{
		[CompilerGenerated]
		get
		{
			return _lblLanguage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			LVLabel lVLabel = _lblLanguage;
			if (lVLabel != null)
			{
				lVLabel.MouseMove -= value2;
			}
			_lblLanguage = value;
			lVLabel = _lblLanguage;
			if (lVLabel != null)
			{
				lVLabel.MouseMove += value2;
			}
		}
	}

	internal virtual LVButton btnCancel
	{
		[CompilerGenerated]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCancel_Click;
			LVButton lVButton = _btnCancel;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnCancel = value;
			lVButton = _btnCancel;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVButton btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOK_Click;
			LVButton lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnOK = value;
			lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	public virtual LVTextBox txtUser
	{
		[CompilerGenerated]
		get
		{
			return _txtUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtUser_Leave;
			LVTextBox lVTextBox = _txtUser;
			if (lVTextBox != null)
			{
				lVTextBox.Leave -= value2;
			}
			_txtUser = value;
			lVTextBox = _txtUser;
			if (lVTextBox != null)
			{
				lVTextBox.Leave += value2;
			}
		}
	}

	public virtual LVTextBox txtPwd
	{
		[CompilerGenerated]
		get
		{
			return _txtPwd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtPwd_Leave;
			LVTextBox lVTextBox = _txtPwd;
			if (lVTextBox != null)
			{
				lVTextBox.Leave -= value2;
			}
			_txtPwd = value;
			lVTextBox = _txtPwd;
			if (lVTextBox != null)
			{
				lVTextBox.Leave += value2;
			}
		}
	}

	internal virtual LinkLabel lblLiveUpdate
	{
		[CompilerGenerated]
		get
		{
			return _lblLiveUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblLiveUpdate_LinkClicked;
			MouseEventHandler value3 = FormOnMouseMove;
			LinkLabel linkLabel = _lblLiveUpdate;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
				linkLabel.MouseMove -= value3;
			}
			_lblLiveUpdate = value;
			linkLabel = _lblLiveUpdate;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
				linkLabel.MouseMove += value3;
			}
		}
	}

	internal virtual Label lblEasy
	{
		[CompilerGenerated]
		get
		{
			return _lblEasy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEasy = value;
		}
	}

	internal virtual RadLabel lblCopyright
	{
		[CompilerGenerated]
		get
		{
			return _lblCopyright;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCopyright = value;
		}
	}

	public string LogOnUsername { get; set; }

	public int SelectedDC
	{
		get
		{
			int result = default;
			try
			{
				result = Conversions.ToInteger(cboDC.SelectedValue);
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public int Right2Left
	{
		get
		{
			return m_Right2Left;
		}
		set
		{
			m_Right2Left = value;
		}
	}

	public bool IsEasy
	{
		get
		{
			return m_isEasy;
		}
		set
		{
			m_isEasy = value;
		}
	}

	public bool Test
	{
		get
		{
			return m_Test;
		}
		set
		{
			m_Test = value;
		}
	}

	public string UserCategories
	{
		get
		{
			return m_UserCategories;
		}
		set
		{
			m_UserCategories = value;
		}
	}

	public string WebServiceConnectUrl
	{
		get
		{
			return m_WebServiceConnectUrl;
		}
		set
		{
			m_WebServiceConnectUrl = value;
		}
	}

	public DataSet UserInfo
	{
		get
		{
			return m_UserInfoDataset;
		}
		set
		{
			m_UserInfoDataset = value;
		}
	}

	public LVisionInfo Info
	{
		get
		{
			return m_Info;
		}
		set
		{
			m_Info = value;
		}
	}

	public bool ShowMaximized
	{
		get
		{
			return m_ShowMaximized;
		}
		set
		{
			m_ShowMaximized = value;
		}
	}

	public bool OrerrideLocationCapacity
	{
		get
		{
			return m_isOverride;
		}
		set
		{
			m_isOverride = value;
		}
	}

	public int MaxRecords
	{
		get
		{
			return m_MaxRecords;
		}
		set
		{
			m_MaxRecords = value;
		}
	}

	public ILVisionForm.OnProgressEventHandler Progress
	{
		get
		{
			return m_Progress;
		}
		set
		{
			m_Progress = value;
		}
	}

	public int DataBaseVersionMajor
	{
		get
		{
			return m_DataBaseVersionMajor;
		}
		set
		{
			m_DataBaseVersionMajor = value;
		}
	}

	public int DataBaseVersionMinor
	{
		get
		{
			return m_DataBaseVersionMinor;
		}
		set
		{
			m_DataBaseVersionMinor = value;
		}
	}

	public int LogisticUnitID
	{
		get
		{
			return m_LogisticUnitID;
		}
		set
		{
			m_LogisticUnitID = value;
		}
	}

	public int[] DepositorAccess
	{
		get
		{
			return m_DepositorAccess;
		}
		set
		{
			m_DepositorAccess = value;
		}
	}

	public int[] LogisticSiteAccess
	{
		get
		{
			return m_LogisticSiteAccess;
		}
		set
		{
			m_LogisticSiteAccess = value;
		}
	}

	public string RemoteMachine
	{
		get
		{
			return m_RemoteMachine;
		}
		set
		{
			m_RemoteMachine = value;
		}
	}

	public string RemoteTcpPort
	{
		get
		{
			return m_RemoteTcpPort;
		}
		set
		{
			m_RemoteTcpPort = value;
		}
	}

	public int SessionID
	{
		get
		{
			return m_SessionID;
		}
		set
		{
			m_SessionID = value;
		}
	}

	public bool Local
	{
		get
		{
			return m_Local;
		}
		set
		{
			m_Local = value;
		}
	}

	public int[] MultipleIDs
	{
		[DebuggerStepThrough]
		get
		{
			return m_MultipleIDs;
		}
		[DebuggerStepThrough]
		set
		{
			m_MultipleIDs = value;
		}
	}

	public string DatasetPath
	{
		get
		{
			return m_DatasetPath;
		}
		set
		{
			m_DatasetPath = value;
		}
	}

	public string ExecutablePath
	{
		get
		{
			return m_ExecutablePath;
		}
		set
		{
			m_ExecutablePath = value;
		}
	}

	public int DataBaseType
	{
		get
		{
			return m_DataBaseType;
		}
		set
		{
			m_DataBaseType = value;
		}
	}

	public int CurrentID
	{
		get
		{
			return m_CurrentID;
		}
		set
		{
			m_CurrentID = value;
		}
	}

	public int DebugLevel
	{
		get
		{
			return m_DebugLevel;
		}
		set
		{
			m_DebugLevel = value;
		}
	}

	public int DomainID
	{
		get
		{
			return m_DomainID;
		}
		set
		{
			m_DomainID = value;
		}
	}

	public int LogisticsSiteID
	{
		get
		{
			return m_LogisticSiteID;
		}
		set
		{
			m_LogisticSiteID = value;
		}
	}

	public int EmployeeID
	{
		get
		{
			return m_EmployeeID;
		}
		set
		{
			m_EmployeeID = value;
		}
	}

	public int UserID
	{
		get
		{
			return m_UserID;
		}
		set
		{
			m_UserID = value;
		}
	}

	public string UserName
	{
		get
		{
			return m_UserName;
		}
		set
		{
			m_UserName = value;
		}
	}

	public int MetricSystemID
	{
		get
		{
			return m_MetricSystemID;
		}
		set
		{
			m_MetricSystemID = value;
		}
	}

	public string ConnectionString
	{
		get
		{
			return m_ConnectionString;
		}
		set
		{
			m_ConnectionString = value;
		}
	}

	public int LanguageID
	{
		get
		{
			return m_LanguageID;
		}
		set
		{
			m_LanguageID = value;
		}
	}

	public CParameters Parameters
	{
		get
		{
			return m_Parameters;
		}
		set
		{
			m_Parameters = value;
		}
	}

	public event LogisticSiteChangedEventHandler LogisticSiteChanged;

	public event frmLogin.ConnectionErrorHandler ConnectionError;

	public event frmLogin.LiveUpdateHandler LiveUpdate;

	public frmNewLogin()
	{
		Load += frmNewLogin_Load;
		MouseMove += FormOnMouseMove;
		m_UserInfoDataset = null;
		m_DebugLevel = 0;
		m_MaxRecords = 0;
		m_isOverride = false;
		m_ShowMaximized = false;
		m_Test = false;
		m_isEasy = false;
		m_Info = new LVisionInfo();
		m_Local = false;
		m_MultipleIDs = null;
		m_Parameters = new CParameters();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			if (LogoPanel.BackgroundImage != null)
			{
				LogoPanel.BackgroundImage.Dispose();
				LogoPanel.BackgroundImage = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mantis.LVision.Login.frmNewLogin));
		this._MainSplashPanel = new Mantis.LVision.Win32.LVPanelControl();
		this._StatusPanel = new Mantis.LVision.Win32.LVPanelControl();
		this._lblLiveUpdate = new System.Windows.Forms.LinkLabel();
		this._btnCancel = new Mantis.LVision.Win32.LVButton();
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._cboLogisticSite = new Mantis.LVision.Win32.LVCombobox();
		this._cboLang = new Mantis.LVision.Win32.LVCombobox();
		this._lblLogisticSite = new Mantis.LVision.Win32.LVLabel();
		this._lblLanguage = new Mantis.LVision.Win32.LVLabel();
		this._lblDC = new Mantis.LVision.Win32.LVLinklabel();
		this._cboDC = new Mantis.LVision.Win32.LVCombobox();
		this._lblUser = new Mantis.LVision.Win32.LVLabel();
		this._txtUser = new Mantis.LVision.Win32.LVTextBox();
		this._lblPassword = new Mantis.LVision.Win32.LVLabel();
		this._txtPwd = new Mantis.LVision.Win32.LVTextBox();
		this._LogoPanel = new Mantis.LVision.Win32.LVPanelControl();
		this._lblEasy = new System.Windows.Forms.Label();
		this._lblCopyright = new Telerik.WinControls.UI.RadLabel();
		this._MainSplashPanel.SuspendLayout();
		this._StatusPanel.SuspendLayout();
		this._LogoPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lblCopyright).BeginInit();
		base.SuspendLayout();
		this._MainSplashPanel.BackColor = System.Drawing.Color.White;
		this._MainSplashPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._MainSplashPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._MainSplashPanel.Controls.Add(this._StatusPanel);
		this._MainSplashPanel.Controls.Add(this._LogoPanel);
		this._MainSplashPanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this._MainSplashPanel.ExtraMessageCodes = null;
		this._MainSplashPanel.Location = new System.Drawing.Point(0, 0);
		this._MainSplashPanel.Name = "MainSplashPanel";
		this._MainSplashPanel.Padding = new System.Windows.Forms.Padding(5);
		this._MainSplashPanel.Size = new System.Drawing.Size(386, 346);
		this._MainSplashPanel.TabIndex = 1;
		this._StatusPanel.Controls.Add(this._lblLiveUpdate);
		this._StatusPanel.Controls.Add(this._btnCancel);
		this._StatusPanel.Controls.Add(this._btnOK);
		this._StatusPanel.Controls.Add(this._cboLogisticSite);
		this._StatusPanel.Controls.Add(this._cboLang);
		this._StatusPanel.Controls.Add(this._lblLogisticSite);
		this._StatusPanel.Controls.Add(this._lblLanguage);
		this._StatusPanel.Controls.Add(this._lblDC);
		this._StatusPanel.Controls.Add(this._cboDC);
		this._StatusPanel.Controls.Add(this._lblUser);
		this._StatusPanel.Controls.Add(this._txtUser);
		this._StatusPanel.Controls.Add(this._lblPassword);
		this._StatusPanel.Controls.Add(this._txtPwd);
		this._StatusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this._StatusPanel.ExtraMessageCodes = null;
		this._StatusPanel.Location = new System.Drawing.Point(5, 189);
		this._StatusPanel.Name = "StatusPanel";
		this._StatusPanel.Padding = new System.Windows.Forms.Padding(9);
		this._StatusPanel.Size = new System.Drawing.Size(374, 150);
		this._StatusPanel.TabIndex = 4;
		this._lblLiveUpdate.AutoSize = true;
		this._lblLiveUpdate.Location = new System.Drawing.Point(299, 128);
		this._lblLiveUpdate.Name = "lblLiveUpdate";
		this._lblLiveUpdate.Size = new System.Drawing.Size(63, 13);
		this._lblLiveUpdate.TabIndex = 9;
		this._lblLiveUpdate.TabStop = true;
		this._lblLiveUpdate.Text = "Live update";
		this._btnCancel.AllowMultipleUpdate = true;
		this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnCancel.ExtraMessageCodes = null;
		this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnCancel.Image = null;
		this._btnCancel.Location = new System.Drawing.Point(287, 99);
		this._btnCancel.MessageCode = "Cancel";
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.Size = new System.Drawing.Size(75, 23);
		this._btnCancel.TabIndex = 6;
		this._btnCancel.Text = "Cancel";
		this._btnCancel.UseVisualStyleBackColor = false;
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnOK.Image = null;
		this._btnOK.Location = new System.Drawing.Point(196, 99);
		this._btnOK.MessageCode = "OK";
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(75, 23);
		this._btnOK.TabIndex = 5;
		this._btnOK.Text = "OK";
		this._btnOK.UseVisualStyleBackColor = false;
		this._cboLogisticSite.AllowMultipleUpdate = true;
		this._cboLogisticSite.Condition = "";
		this._cboLogisticSite.DefaultValue = null;
		this._cboLogisticSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboLogisticSite.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboLogisticSite.FieldName = null;
		this._cboLogisticSite.FieldValue = null;
		this._cboLogisticSite.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboLogisticSite.Fill_DataChanged = null;
		this._cboLogisticSite.Fill_Form = null;
		this._cboLogisticSite.Fill_Method = null;
		this._cboLogisticSite.Fill_OnOpenOnly = false;
		this._cboLogisticSite.Fill_Parameter = null;
		this._cboLogisticSite.Fill_Result = null;
		this._cboLogisticSite.Fill_TypeName = "FillCombo";
		this._cboLogisticSite.Identifier = 0;
		this._cboLogisticSite.IdentifierName = null;
		this._cboLogisticSite.Loading = false;
		this._cboLogisticSite.Location = new System.Drawing.Point(196, 65);
		this._cboLogisticSite.LVLabelControl = null;
		this._cboLogisticSite.LVLinkLabelControl = null;
		this._cboLogisticSite.MessageCode = null;
		this._cboLogisticSite.Name = "cboLogisticSite";
		this._cboLogisticSite.previouscolor = System.Drawing.Color.Empty;
		this._cboLogisticSite.PreviousIndex = -1;
		this._cboLogisticSite.Required = false;
		this._cboLogisticSite.ReverseSearch = false;
		this._cboLogisticSite.SearchValue = null;
		this._cboLogisticSite.SelectField = "";
		this._cboLogisticSite.ShowContnentToolTip = true;
		this._cboLogisticSite.Size = new System.Drawing.Size(166, 21);
		this._cboLogisticSite.TabIndex = 4;
		this._cboLogisticSite.TableName = "";
		this._cboLang.AllowMultipleUpdate = true;
		this._cboLang.Condition = "";
		this._cboLang.DefaultValue = null;
		this._cboLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboLang.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboLang.FieldName = null;
		this._cboLang.FieldValue = null;
		this._cboLang.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboLang.Fill_DataChanged = null;
		this._cboLang.Fill_Form = null;
		this._cboLang.Fill_Method = null;
		this._cboLang.Fill_OnOpenOnly = false;
		this._cboLang.Fill_Parameter = null;
		this._cboLang.Fill_Result = null;
		this._cboLang.Fill_TypeName = "FillCombo";
		this._cboLang.Identifier = 0;
		this._cboLang.IdentifierName = null;
		this._cboLang.Loading = false;
		this._cboLang.Location = new System.Drawing.Point(196, 25);
		this._cboLang.LVLabelControl = null;
		this._cboLang.LVLinkLabelControl = null;
		this._cboLang.MessageCode = "";
		this._cboLang.Name = "cboLang";
		this._cboLang.previouscolor = System.Drawing.Color.Empty;
		this._cboLang.PreviousIndex = -1;
		this._cboLang.Required = false;
		this._cboLang.ReverseSearch = false;
		this._cboLang.SearchValue = null;
		this._cboLang.SelectField = "";
		this._cboLang.ShowContnentToolTip = true;
		this._cboLang.Size = new System.Drawing.Size(166, 21);
		this._cboLang.TabIndex = 3;
		this._cboLang.TableName = "";
		this._lblLogisticSite.ExtraMessageCodes = null;
		this._lblLogisticSite.FieldName = null;
		this._lblLogisticSite.Location = new System.Drawing.Point(196, 49);
		this._lblLogisticSite.MessageCode = "LogisticSite";
		this._lblLogisticSite.Name = "lblLogisticSite";
		this._lblLogisticSite.Size = new System.Drawing.Size(166, 13);
		this._lblLogisticSite.TabIndex = 8;
		this._lblLogisticSite.TableName = "";
		this._lblLogisticSite.Text = "Logistic Site";
		this._lblLanguage.ExtraMessageCodes = null;
		this._lblLanguage.FieldName = null;
		this._lblLanguage.Location = new System.Drawing.Point(196, 9);
		this._lblLanguage.MessageCode = "Language";
		this._lblLanguage.Name = "lblLanguage";
		this._lblLanguage.Size = new System.Drawing.Size(166, 13);
		this._lblLanguage.TabIndex = 8;
		this._lblLanguage.TableName = "";
		this._lblLanguage.Text = "Language";
		this._lblDC.ExtraMessageCodes = null;
		this._lblDC.FieldName = null;
		this._lblDC.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._lblDC.Info_AssemblyName = null;
		this._lblDC.Info_ConstructParam = null;
		this._lblDC.Info_ConstructParamObject = null;
		this._lblDC.Info_DataCombo = null;
		this._lblDC.Info_DataComboMultiple = null;
		this._lblDC.Info_FormName = null;
		this._lblDC.Info_FormNameSearch = null;
		this._lblDC.Info_MainForm = null;
		this._lblDC.LinkColor = System.Drawing.Color.FromArgb(0, 0, 192);
		this._lblDC.Location = new System.Drawing.Point(9, 9);
		this._lblDC.ManualLink = false;
		this._lblDC.MessageCode = "Domain";
		this._lblDC.Name = "lblDC";
		this._lblDC.Size = new System.Drawing.Size(169, 13);
		this._lblDC.TabIndex = 8;
		this._lblDC.TableName = "";
		this._lblDC.Text = "Domain";
		this._cboDC.AllowMouseWheel = false;
		this._cboDC.AllowMultipleUpdate = true;
		this._cboDC.Condition = "";
		this._cboDC.DefaultValue = null;
		this._cboDC.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboDC.FieldName = null;
		this._cboDC.FieldValue = null;
		this._cboDC.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboDC.Fill_DataChanged = null;
		this._cboDC.Fill_Form = null;
		this._cboDC.Fill_Method = null;
		this._cboDC.Fill_OnOpenOnly = false;
		this._cboDC.Fill_Parameter = null;
		this._cboDC.Fill_Result = null;
		this._cboDC.Fill_TypeName = "FillCombo";
		this._cboDC.Identifier = 0;
		this._cboDC.IdentifierName = null;
		this._cboDC.Loading = false;
		this._cboDC.Location = new System.Drawing.Point(12, 25);
		this._cboDC.LVLabelControl = null;
		this._cboDC.LVLinkLabelControl = null;
		this._cboDC.MessageCode = "";
		this._cboDC.Name = "cboDC";
		this._cboDC.previouscolor = System.Drawing.Color.Empty;
		this._cboDC.PreviousIndex = -1;
		this._cboDC.Required = false;
		this._cboDC.ReverseSearch = false;
		this._cboDC.SearchValue = null;
		this._cboDC.SelectField = "";
		this._cboDC.ShowContnentToolTip = true;
		this._cboDC.Size = new System.Drawing.Size(166, 21);
		this._cboDC.TabIndex = 0;
		this._cboDC.TableName = "";
		this._lblUser.ExtraMessageCodes = null;
		this._lblUser.FieldName = null;
		this._lblUser.Location = new System.Drawing.Point(9, 49);
		this._lblUser.MessageCode = "UserName";
		this._lblUser.Name = "lblUser";
		this._lblUser.Size = new System.Drawing.Size(169, 13);
		this._lblUser.TabIndex = 6;
		this._lblUser.TableName = "";
		this._lblUser.Text = "User Name";
		this._txtUser.AllowMultipleUpdate = true;
		this._txtUser.Condition = "";
		this._txtUser.Conversion = null;
		this._txtUser.DefaultText = null;
		this._txtUser.ExtraMessageCodes = null;
		this._txtUser.FieldName = null;
		this._txtUser.Identifier = 0;
		this._txtUser.IdentifierName = null;
		this._txtUser.Location = new System.Drawing.Point(12, 65);
		this._txtUser.LVLabelControl = null;
		this._txtUser.LVLinkLabelControl = null;
		this._txtUser.MessageCode = null;
		this._txtUser.Name = "txtUser";
		this._txtUser.previouscolor = System.Drawing.Color.Empty;
		this._txtUser.Required = false;
		this._txtUser.ReverseSearch = false;
		this._txtUser.SearchUOMCombo = null;
		this._txtUser.SearchValue = null;
		this._txtUser.SelectField = "";
		this._txtUser.Size = new System.Drawing.Size(166, 20);
		this._txtUser.TabIndex = 1;
		this._txtUser.TableName = "";
		this._txtUser.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblPassword.ExtraMessageCodes = null;
		this._lblPassword.FieldName = null;
		this._lblPassword.Location = new System.Drawing.Point(9, 88);
		this._lblPassword.MessageCode = "Password";
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(169, 13);
		this._lblPassword.TabIndex = 4;
		this._lblPassword.TableName = "";
		this._lblPassword.Text = "Password";
		this._txtPwd.AllowMultipleUpdate = true;
		this._txtPwd.Condition = "";
		this._txtPwd.Conversion = null;
		this._txtPwd.DefaultText = null;
		this._txtPwd.ExtraMessageCodes = null;
		this._txtPwd.FieldName = null;
		this._txtPwd.Identifier = 0;
		this._txtPwd.IdentifierName = null;
		this._txtPwd.Location = new System.Drawing.Point(12, 102);
		this._txtPwd.LVLabelControl = null;
		this._txtPwd.LVLinkLabelControl = null;
		this._txtPwd.MessageCode = null;
		this._txtPwd.Name = "txtPwd";
		this._txtPwd.PasswordChar = '*';
		this._txtPwd.previouscolor = System.Drawing.Color.Empty;
		this._txtPwd.Required = false;
		this._txtPwd.ReverseSearch = false;
		this._txtPwd.SearchUOMCombo = null;
		this._txtPwd.SearchValue = null;
		this._txtPwd.SelectField = "";
		this._txtPwd.Size = new System.Drawing.Size(166, 20);
		this._txtPwd.TabIndex = 2;
		this._txtPwd.TableName = "";
		this._txtPwd.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtPwd.UseSystemPasswordChar = true;
		this._LogoPanel.BackgroundImage = Mantis.LVision.Login.My.Resources.Resources.LoginLogo;
		this._LogoPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._LogoPanel.Controls.Add(this._lblEasy);
		this._LogoPanel.Controls.Add(this._lblCopyright);
		this._LogoPanel.Dock = System.Windows.Forms.DockStyle.Top;
		this._LogoPanel.ExtraMessageCodes = null;
		this._LogoPanel.Location = new System.Drawing.Point(5, 5);
		this._LogoPanel.Name = "LogoPanel";
		this._LogoPanel.Size = new System.Drawing.Size(374, 184);
		this._LogoPanel.TabIndex = 3;
		this._lblEasy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._lblEasy.AutoSize = true;
		this._lblEasy.BackColor = System.Drawing.Color.Transparent;
		this._lblEasy.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 161);
		this._lblEasy.ForeColor = System.Drawing.Color.White;
		this._lblEasy.Location = new System.Drawing.Point(321, 156);
		this._lblEasy.Name = "lblEasy";
		this._lblEasy.Size = new System.Drawing.Size(50, 25);
		this._lblEasy.TabIndex = 0;
		this._lblEasy.Text = "Easy";
		this._lblEasy.Visible = false;
		this._lblCopyright.BackColor = System.Drawing.Color.Transparent;
		this._lblCopyright.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._lblCopyright.ForeColor = System.Drawing.Color.White;
		this._lblCopyright.Location = new System.Drawing.Point(140, 147);
		this._lblCopyright.Name = "lblCopyright";
		this._lblCopyright.Size = new System.Drawing.Size(178, 14);
		this._lblCopyright.TabIndex = 4;
		this._lblCopyright.Text = "<html><span style=\"font-size: 7pt; color: #ffffff\">© ANT Technologies. All rights reserved</span></html>";
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		base.CancelButton = this._btnCancel;
		base.ClientSize = new System.Drawing.Size(386, 346);
		base.Controls.Add(this._MainSplashPanel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmNewLogin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ant LVision";
		this._MainSplashPanel.ResumeLayout(false);
		this._StatusPanel.ResumeLayout(false);
		this._StatusPanel.PerformLayout();
		this._LogoPanel.ResumeLayout(false);
		this._LogoPanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._lblCopyright).EndInit();
		base.ResumeLayout(false);
	}

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

	[DllImport("user32.dll")]
	public static extern bool ReleaseCapture();

	public void AssignPropertiesToForm(ILVisionForm destination, ILVisionForm source)
	{
		if (source.Info != null)
		{
			destination.Info = source.Info.Copy();
		}
		else
		{
			destination.Info = new LVisionInfo();
		}
		destination.ConnectionString = source.ConnectionString;
		destination.LanguageID = source.LanguageID;
		destination.DomainID = source.DomainID;
		destination.LogisticSiteID = source.LogisticSiteID;
		destination.UserID = source.UserID;
		destination.UserName = source.UserName;
		destination.DataBaseType = source.DataBaseType;
		destination.MetricSystemID = source.MetricSystemID;
		destination.ExecutablePath = source.ExecutablePath;
		destination.DebugLevel = source.DebugLevel;
		destination.DatasetPath = source.DatasetPath;
		destination.Local = source.Local;
		destination.SessionID = source.SessionID;
		destination.Parameters = source.Parameters;
		destination.RemoteMachine = source.RemoteMachine;
		destination.RemoteTcpPort = source.RemoteTcpPort;
		destination.DepositorAccess = source.DepositorAccess;
		destination.LogisticSiteAccess = source.LogisticSiteAccess;
		destination.LogisticUnitID = source.LogisticUnitID;
		destination.EmployeeID = source.EmployeeID;
		destination.Progress = source.Progress;
		destination.MaxRecords = source.MaxRecords;
		destination.ShowMaximized = source.ShowMaximized;
		destination.DataBaseVersionMajor = source.DataBaseVersionMajor;
		destination.DataBaseVersionMinor = source.DataBaseVersionMinor;
	}

	void ILVisionForm.AssignPropertiesToForm(ILVisionForm destination, ILVisionForm source)
	{
		//ILSpy generated this explicit interface implementation from .override directive in AssignPropertiesToForm
		this.AssignPropertiesToForm(destination, source);
	}

	private void FillDcCombo(ComboBox cboDC)
	{
		try
		{
			while (true)
			{
				try
				{
					if (Operators.CompareString(ConnectionString, string.Empty, TextCompare: false) == 0)
					{
						frmLogin.ConnectionErrorEventArgs e = new frmLogin.ConnectionErrorEventArgs();
						e.ConnectionString = m_OriginalConnectionString;
						e.Cancel = true;
						e.ExitApplication = false;
						ConnectionError?.Invoke(this, e);
						if (e.ExitApplication)
						{
							Close();
							return;
						}
						if (e.Cancel)
						{
							Close();
						}
					}
					WsConnectInfo wsConnectInfo = new WsConnectInfo();
					m_LogisticSiteDataset = wsConnectInfo.Open(this, m_WebServiceConnectUrl);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					frmLogin.ConnectionErrorEventArgs e = new frmLogin.ConnectionErrorEventArgs();
					e.ConnectionString = m_OriginalConnectionString;
					e.Cancel = true;
					e.ex = ex2;
					e.ExitApplication = false;
					ConnectionError?.Invoke(this, e);
					if (e.ExitApplication)
					{
						Close();
						ProjectData.ClearProjectError();
						return;
					}
					if (e.Cancel)
					{
						throw ex2;
					}
					ProjectData.ClearProjectError();
					continue;
				}
				break;
			}
			if (m_LogisticSiteDataset.Tables[0].Rows.Count == 0)
			{
				TopMost = false;
				MessageBox.Show(this, "Can't Get the Available Logistic Sites.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillCombo((LVCombobox)cboDC, m_LogisticSiteDataset, "cnn_DistributionCenterCode", "cnn_DistributionCenterID", "cnn_DistributionCenterDesc");
			if (m_LogisticSiteDataset.Tables[0].Rows.Count == 1)
			{
				cboDC.SelectedIndex = 0;
				cboDC.Enabled = false;
			}
			else if (DomainID > 0)
			{
				try
				{
					this.cboDC.SelectedValue = DomainID;
					return;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception pex = ex5;
			TopMost = false;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
			WsConnectInfo wsConnectInfo = null;
		}
	}

	private void cboDCChange(LVCombobox cboDC, TextBox txtUser, TextBox txtPwd, LVCombobox cboLang, LVButton btnOK)
	{
		if (m_Test)
		{
			MessageBox.Show("DC Change Step 1");
		}
		if (cboDC.SelectedValue == null)
		{
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(Parameters["DataPath"]);
		Parameters.Clear();
		if (objectValue != null)
		{
			Parameters.Add("DataPath", RuntimeHelpers.GetObjectValue(objectValue));
		}
		txtUser.Enabled = false;
		txtPwd.Enabled = false;
		cboLang.Enabled = false;
		cboLogisticSite.Enabled = false;
		btnOK.Enabled = false;
		try
		{
			Mantis.LVision.Common.Tools tools = new Mantis.LVision.Common.Tools();
			m_WebServiceConnectUrl = GetLogisticSiteWebServiceUrl(m_LogisticSiteDataset, RuntimeHelpers.GetObjectValue(cboDC.SelectedValue));
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 2");
			}
			m_ConnectionString = GetLogisticSiteConnectionString(m_LogisticSiteDataset, RuntimeHelpers.GetObjectValue(cboDC.SelectedValue), ref m_DataBaseType, ref m_RemoteMachine, ref m_RemoteTcpPort);
			m_OriginalConnectionString = m_ConnectionString;
			if (Strings.Len(m_ConnectionString) == 0)
			{
				TopMost = false;
				MessageBox.Show(this, "Can't Connect to Logistic Sites.");
				return;
			}
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 3");
			}
			m_DomainID = Conversions.ToInteger(cboDC.SelectedValue);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			TopMost = false;
			CException.Message(pex);
			ProjectData.ClearProjectError();
			return;
		}
		LogisticSiteChanged?.Invoke(this, new EventArgs());
		if (m_Test)
		{
			MessageBox.Show("DC Change Step 4");
		}
		try
		{
			WsLanguages wsLanguages = new WsLanguages();
			m_LanguagesDataset = wsLanguages.Open(this, "");
			if (m_LanguagesDataset.Tables[0].Rows.Count == 0)
			{
				TopMost = false;
				MessageBox.Show(this, "No languages found in Logistic Sites.");
				return;
			}
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 5");
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillCombo(cboLang, m_LanguagesDataset, "lan_Description", "lan_ID");
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 6");
			}
			if (cboLang.Items.Count > 0)
			{
				cboLang.SelectedIndex = 0;
			}
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 7");
			}
			WsParameters wsParameters = new WsParameters();
			DataSet dataSet = wsParameters.OpenSystemParameters(this);
			if (!DatasetExtensions.IsEmpty(dataSet) && dataSet.Tables[0].Columns.Contains("sys_UseLSAccessLED") && !dataSet.Tables[0].Rows[0].IsNull("sys_UseLSAccessLED") && Conversions.ToInteger(dataSet.Tables[0].Rows[0]["sys_UseLSAccessLED"]) == 1)
			{
				_UseLSAccessLED = true;
			}
			else
			{
				_UseLSAccessLED = false;
			}
			cboLogisticSite.Clear();
			cboLogisticSite.SelectedValue = null;
			if (!_UseLSAccessLED)
			{
				WsLogisticSite wsLogisticSite = new WsLogisticSite();
				DataSet dataSet2 = wsLogisticSite.OpenLogisticSite(this);
				if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
				{
					controlRoutines = new ControlRoutines();
					controlRoutines.FillCombo(cboLogisticSite, dataSet2, "los_Description", "los_ID", null, addEmpty: false, clearItems: true, "los_Description");
					cboLogisticSite.Fill_Result = dataSet2;
				}
			}
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 8");
			}
			txtUser.Enabled = true;
			txtPwd.Enabled = true;
			cboLang.Enabled = true;
			cboLogisticSite.Enabled = true;
			btnOK.Enabled = true;
			if (m_Test)
			{
				MessageBox.Show("DC Change Step 9");
			}
			m_logonType = 0;
			if (Operators.CompareString(LogOnUsername, string.Empty, TextCompare: false) != 0)
			{
				WsUsers wsUsers = new WsUsers();
				m_logonType = wsUsers.GetLogonType(LogOnUsername, this);
				if (m_logonType == 1)
				{
					txtUser.Text = LogOnUsername;
					txtUser.Enabled = false;
					txtPwd.Enabled = false;
					txtPwd.Text = "** DOMAIN **";
				}
				else
				{
					txtPwd.Text = "";
				}
				if (_UseLSAccessLED)
				{
					cboLogisticSite.Clear();
					cboLogisticSite.SelectedValue = null;
				}
				GetDefaultSite();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception pex2 = ex2;
			TopMost = false;
			CException.Message(pex2);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (m_Test)
			{
				MessageBox.Show("DC Change Step Finally");
			}
			WsLanguages wsLanguages = null;
			ControlRoutines controlRoutines = null;
			Mantis.LVision.Common.Tools tools = null;
		}
	}

	private string GetLogisticSiteWebServiceUrl(DataSet LogisticSiteDataset, object LogisticSiteID)
	{
		DataRow dataRow = null;
		string result = "";
		if (LogisticSiteID != null)
		{
			bool flag = false;
			foreach (DataRow row in LogisticSiteDataset.Tables[0].Rows)
			{
				dataRow = row;
				if (Operators.CompareString(dataRow["cnn_DistributionCenterID"].ToString(), LogisticSiteID.ToString(), TextCompare: false) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_WebServiceUrl"])))
			{
				result = dataRow["cnn_WebServiceUrl"].ToString();
			}
		}
		return result;
	}

	private string GetLogisticSiteConnectionString(DataSet LogisticSiteDataset, object LogisticSiteID, ref int dbType, ref string remoteName, ref string remotePort)
	{
		string text = default;
		if (LogisticSiteID != null)
		{
			bool flag = false;
			DataRow dataRow = default;
			foreach (DataRow row in LogisticSiteDataset.Tables[0].Rows)
			{
				dataRow = row;
				if (Operators.CompareString(dataRow["cnn_DistributionCenterID"].ToString(), LogisticSiteID.ToString(), TextCompare: false) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			text = "";
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_ConnectionString"])))
			{
				text = dataRow["cnn_ConnectionString"].ToString();
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerType"])) && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerType"])))
			{
				dbType = Conversions.ToInteger(dataRow["cnn_DBServerType"]);
			}
			if (dataRow.Table.Columns.Contains("cnn_DBServerMajor") && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerMajor"])) && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerMajor"])))
			{
				m_DataBaseVersionMajor = Conversions.ToInteger(dataRow["cnn_DBServerMajor"]);
			}
			if (dataRow.Table.Columns.Contains("cnn_DBServerMinor") && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerMinor"])) && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dataRow["cnn_DBServerMinor"])))
			{
				m_DataBaseVersionMinor = Conversions.ToInteger(dataRow["cnn_DBServerMinor"]);
			}
			if (m_DataBaseVersionMajor == 0 && m_DataBaseVersionMinor == 0 && dbType == 2)
			{
				m_DataBaseVersionMajor = 9;
				m_DataBaseVersionMinor = 2;
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_RemoteName"])))
			{
				remoteName = Conversions.ToString(dataRow["cnn_RemoteName"]);
			}
			if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_RemoteTcpPort"])))
			{
				remotePort = Conversions.ToString(dataRow["cnn_RemoteTcpPort"]);
			}
			if (Strings.Len(text) == 0)
			{
				text = "Provider=SQLOLEDB;";
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_ServerName"])))
				{
					text = text + "Data Source=" + dataRow["cnn_ServerName"].ToString() + ";";
				}
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_DataBaseName"])))
				{
					text = text + "Initial catalog=" + dataRow["cnn_DataBaseName"].ToString() + ";";
				}
				if (!Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_UserId"])))
				{
					text = text + "User ID=" + dataRow["cnn_UserId"].ToString() + ";";
				}
				text = (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["cnn_UserPassword"])) ? (text + "Password=;") : (text + "Password=" + dataRow["cnn_UserPassword"].ToString() + ";"));
			}
		}
		return text;
	}

	private void cboDC_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboDCChange(cboDC, txtUser, txtPwd, cboLang, btnOK);
	}

	private void frmNewLogin_Load(object sender, EventArgs e)
	{
		txtUser.Enabled = false;
		txtPwd.Enabled = false;
		cboLang.Enabled = false;
		cboLogisticSite.Enabled = false;
		btnOK.Enabled = false;
		CancelButton = btnCancel;
		AcceptButton = btnOK;
		if (IsEasy)
		{
			lblEasy.Visible = true;
		}
		else
		{
			lblEasy.Visible = false;
		}
		if (Operators.CompareString(ExecutablePath, ".", TextCompare: false) != 0 && Operators.CompareString(Path.GetDirectoryName(Application.ExecutablePath).ToLower(CultureInfo.InvariantCulture), ExecutablePath.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
		{
			lblLiveUpdate.Visible = false;
		}
		StartThread();
	}

	private void StartThread()
	{
		FillDcCombo(cboDC);
		if (m_Thread != null)
		{
			m_Thread.Abort();
			m_Thread = null;
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		btnOKClick(txtUser, txtPwd);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		if (m_Thread != null)
		{
			m_Thread.Abort();
			m_Thread = null;
		}
		Close();
	}

	private void cboLang_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboLangChange(cboLang);
	}

	private void txtUser_Leave(object sender, EventArgs e)
	{
		if (_UseLSAccessLED)
		{
			cboLogisticSite.Clear();
			cboLogisticSite.SelectedValue = null;
		}
		txtPwd.Text = "";
	}

	private void txtPwd_Leave(object sender, EventArgs e)
	{
		try
		{
			if (_UseLSAccessLED)
			{
				cboLogisticSite.Clear();
				cboLogisticSite.SelectedValue = null;
			}
			GetDefaultSite();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			txtPwd.Text = string.Empty;
			Interaction.Beep();
			ProjectData.ClearProjectError();
		}
	}

	private void btnOKClick(TextBox txtUser, TextBox txtPwd)
	{
		if (Strings.Len(txtUser.Text) == 0)
		{
			txtUser.Focus();
			return;
		}
		if (Strings.Len(txtPwd.Text) == 0)
		{
			txtPwd.Focus();
			return;
		}
		if (cboLogisticSite.SelectedValue == null)
		{
			GetDefaultSite();
		}
		if (cboLogisticSite.SelectedValue == null)
		{
			cboLogisticSite.Focus();
			return;
		}
		if (cboLogisticSite.SelectedValue != null)
		{
			m_LogisticSiteID = Conversions.ToInteger(cboLogisticSite.SelectedValue);
			if (cboLogisticSite.Fill_Result != null)
			{
				DataRow dataRow = ((DataSet)cboLogisticSite.Fill_Result).Tables[0].Rows.Find(m_LogisticSiteID);
				if (dataRow != null)
				{
					if (dataRow.IsNull("los_WMSLogisticUnitID"))
					{
						Interaction.Beep();
					}
					else
					{
						m_LogisticUnitID = Conversions.ToInteger(dataRow["los_WMSLogisticUnitID"]);
					}
				}
			}
		}
		WsUsers wsUsers = new WsUsers();
		DataSet userLoginInfo;
		try
		{
			ConnectionString = m_ConnectionString;
			userLoginInfo = wsUsers.GetUserLoginInfo(txtUser.Text, txtPwd.Text, this);
			if (userLoginInfo.Tables[0].Rows.Count == 0)
			{
				Interaction.Beep();
				return;
			}
			if (userLoginInfo.Tables[0].Columns.Contains("_EXPIRED_") && !userLoginInfo.Tables[0].Rows[0].IsNull("_EXPIRED_") && Operators.ConditionalCompareObjectEqual(userLoginInfo.Tables[0].Rows[0]["_EXPIRED_"], 1, TextCompare: false))
			{
				TopMost = false;
				MessageBox.Show(this, GetFormMessage("MSG_PasswordExpired"), Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				frmChangePassword frmChangePassword2 = new frmChangePassword();
				UserName = txtUser.Text;
				AssignPropertiesToForm(frmChangePassword2, this);
				frmChangePassword2.LVInitialize();
				frmChangePassword2.ShowDialog(this);
				return;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			TopMost = false;
			CException.Message(pex);
			ProjectData.ClearProjectError();
			return;
		}
		m_UserID = Conversions.ToInteger(userLoginInfo.Tables[0].Rows[0]["usr_ID"]);
		m_UserName = Conversions.ToString(userLoginInfo.Tables[0].Rows[0]["usr_Login"]);
		int num = -1;
		int num2 = -1;
		if (userLoginInfo.Tables[0].Columns.Contains("usr_LogisticUnitID") && !userLoginInfo.Tables[0].Rows[0].IsNull("usr_LogisticUnitID"))
		{
			num = Conversions.ToInteger(userLoginInfo.Tables[0].Rows[0]["usr_LogisticUnitID"]);
		}
		if (userLoginInfo.Tables[0].Columns.Contains("usr_LogisticSiteID") && !userLoginInfo.Tables[0].Rows[0].IsNull("usr_LogisticSiteID"))
		{
			num2 = Conversions.ToInteger(userLoginInfo.Tables[0].Rows[0]["usr_LogisticSiteID"]);
		}
		if (num > 0 && num2 > 0 && m_LogisticSiteID == num2)
		{
			m_LogisticUnitID = num;
		}
		if (!userLoginInfo.Tables[0].Rows[0].IsNull("emp_ID"))
		{
			m_EmployeeID = Conversions.ToInteger(userLoginInfo.Tables[0].Rows[0]["emp_ID"]);
		}
		m_UserInfoDataset = userLoginInfo;
		try
		{
			DataSet ds = wsUsers.UserCategoriesByUserID(m_UserID, this);
			UserCategories = Mantis.LVision.Common.Tools.GetDelimitedString(ds, "uro_CategoryID");
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception pex2 = ex2;
			TopMost = false;
			CException.Message(pex2);
			ProjectData.ClearProjectError();
			return;
		}
		finally
		{
			wsUsers = null;
		}
		Close();
	}

	private void cboLangChange(LVCombobox cboLang)
	{
		DataRow dataRow = null;
		if (cboLang.SelectedValue == null)
		{
			return;
		}
		foreach (DataRow row in m_LanguagesDataset.Tables[0].Rows)
		{
			dataRow = row;
			if (Operators.CompareString(dataRow["lan_ID"].ToString(), cboLang.SelectedValue.ToString(), TextCompare: false) == 0)
			{
				m_LanguageID = Conversions.ToInteger(dataRow["lan_ID"]);
				break;
			}
		}
		if (dataRow == null)
		{
			return;
		}
		try
		{
			if (dataRow.Table.Columns.Contains("lan_RightToLeftLED") && !dataRow.IsNull("lan_RightToLeftLED") && Operators.ConditionalCompareObjectEqual(dataRow["lan_RightToLeftLED"], 1, TextCompare: false))
			{
				m_Right2Left = 1;
			}
			else
			{
				m_Right2Left = 0;
			}
			m_Messages = new LVMessage[1]
			{
				new LVMessage("MSG_PasswordExpired")
			};
			Messages messages = new Messages();
			messages.AssignMessagesToControls(this, ref m_Messages);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			TopMost = false;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Messages messages = null;
		}
	}

	private void GetDefaultSite()
	{
		if (cboLogisticSite.SelectedValue != null || ((Operators.CompareString(txtUser.Text, string.Empty, TextCompare: false) == 0) | (Operators.CompareString(txtPwd.Text, string.Empty, TextCompare: false) == 0)))
		{
			return;
		}
		ConnectionString = m_ConnectionString;
		LogisticsSiteID = 0;
		WsUsers wsUsers = new WsUsers();
		DataSet userInfo = wsUsers.GetUserInfo(txtUser.Text, txtPwd.Text, this);
		if (userInfo == null || userInfo.Tables.Count <= 0 || userInfo.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		try
		{
			if (_UseLSAccessLED)
			{
				cboLogisticSite.Clear();
				WsLogisticSite wsLogisticSite = new WsLogisticSite();
				DataSet dataSet = wsLogisticSite.OpenLogisticSite(this);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					DataSet dataSet2 = wsUsers.UserLogisticSiteAccessTable(Conversions.ToInteger(userInfo.Tables[0].Rows[0]["usr_ID"]), this);
					if (!DatasetExtensions.IsEmpty(dataSet2))
					{
						DataRow[] array = dataSet.Tables[0].Select();
						foreach (DataRow dataRow in array)
						{
							if (dataSet2.Tables[0].Select("lua_LogisticSiteID = " + dataRow["los_ID"].ToString()).Length == 0)
							{
								dataRow.Delete();
							}
						}
						dataSet.AcceptChanges();
					}
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.FillCombo(cboLogisticSite, dataSet, "los_Description", "los_ID", null, addEmpty: false, clearItems: true, "los_Description");
					cboLogisticSite.Fill_Result = dataSet;
				}
			}
			if (userInfo.Tables[0].Rows[0].IsNull("usr_AllLSLED") || Conversions.ToInteger(userInfo.Tables[0].Rows[0]["usr_AllLSLED"]) == 1)
			{
			}
			if (!userInfo.Tables[0].Rows[0].IsNull("usr_LogisticSiteID"))
			{
				cboLogisticSite.SelectedValue = RuntimeHelpers.GetObjectValue(userInfo.Tables[0].Rows[0]["usr_LogisticSiteID"]);
			}
			if (!userInfo.Tables[0].Rows[0].IsNull("usr_LanguageID"))
			{
				cboLang.SelectedValue = RuntimeHelpers.GetObjectValue(userInfo.Tables[0].Rows[0]["usr_LanguageID"]);
			}
			if (cboLogisticSite.SelectedValue == null && cboLogisticSite.Fill_Result != null && !DatasetExtensions.IsEmpty((DataSet)cboLogisticSite.Fill_Result) && ((DataSet)cboLogisticSite.Fill_Result).Tables[0].Rows.Count == 1)
			{
				cboLogisticSite.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private string GetFormMessage(string code)
	{
		if (m_Messages != null)
		{
			LVMessage[] messages = m_Messages;
			foreach (LVMessage lVMessage in messages)
			{
				if (Operators.CompareString(lVMessage.Code.ToLower(CultureInfo.InvariantCulture), code.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					return lVMessage.Message;
				}
			}
		}
		return "";
	}

	private void lblDC_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		frmLogin.ConnectionErrorEventArgs e2 = new frmLogin.ConnectionErrorEventArgs();
		try
		{
			e2.Cancel = true;
			e2.ex = null;
			e2.ExitApplication = false;
			e2.ConnectionString = m_OriginalConnectionString;
			ConnectionError?.Invoke(this, e2);
			if (!e2.Cancel)
			{
				cboDC.Items.Clear();
				FillDcCombo(cboDC);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			TopMost = false;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void lblLiveUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		frmLogin.LiveUpdateEventArgs e2 = new frmLogin.LiveUpdateEventArgs();
		try
		{
			LiveUpdate?.Invoke(this, e2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cboDC_DropDown(object sender, EventArgs e)
	{
		cboDC.AllowMouseWheel = true;
	}

	private void cboDC_DropDownClosed(object sender, EventArgs e)
	{
		cboDC.AllowMouseWheel = false;
	}

	private void FormOnMouseMove(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			ReleaseCapture();
			SendMessage(Handle, 161, 2, 0);
		}
	}
}
