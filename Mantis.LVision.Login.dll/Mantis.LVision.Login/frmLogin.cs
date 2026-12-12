using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Login;

public class frmLogin : Form, ILVisionForm
{
	public delegate void ConnectionErrorHandler(object sender, ConnectionErrorEventArgs e);

	public delegate void LiveUpdateHandler(object sender, LiveUpdateEventArgs e);

	public class ConnectionErrorEventArgs : EventArgs
	{
		public bool Cancel;

		public bool ExitApplication;

		public string ConnectionString;

		public Exception ex;

		public ConnectionErrorEventArgs()
		{
			Cancel = true;
			ExitApplication = false;
		}
	}

	public class LiveUpdateEventArgs : EventArgs
	{
	}

	public delegate void LogisticSiteChangedEventHandler(object sender, EventArgs e);

	private LVMessage[] m_Messages;

	private Thread m_Thread;

	public bool IsEasy;

	public int Right2Left;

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

	private LVisionInfo m_Info;

	private ILVisionForm.OnProgressEventHandler m_Progress;

	private int m_DataBaseVersionMajor;

	private int m_DataBaseVersionMinor;

	private bool m_Local;

	private int[] m_MultipleIDs;

	private string m_DatasetPath;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDC")]
	private LVLabel _lblDC;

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
	[AccessedThroughProperty("lblLanguage")]
	private LVLabel _lblLanguage;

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
	[AccessedThroughProperty("btnOK")]
	private LVButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private LVButton _btnCancel;

	private CParameters m_Parameters;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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
	[AccessedThroughProperty("lblLogisticSite")]
	private LVLabel _lblLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLogisticSite")]
	private LVCombobox _cboLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("picConfig")]
	private PictureBox _picConfig;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("picLiveUpdate")]
	private PictureBox _picLiveUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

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

	internal virtual LVLabel lblDC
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
			_lblDC = value;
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
			_lblUser = value;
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
			_lblPassword = value;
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
			_lblLanguage = value;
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
			KeyPressEventHandler value2 = cboDC_KeyPress;
			LVCombobox lVCombobox = _cboDC;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
				lVCombobox.KeyPress -= value2;
			}
			_cboDC = value;
			lVCombobox = _cboDC;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
				lVCombobox.KeyPress += value2;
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

	internal virtual GroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox1 = value;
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
			_lblLogisticSite = value;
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
			LVCombobox.SelectedIndexChangedEventHandler obj = cboLogisticSite_SelectedIndexChanged;
			LVCombobox lVCombobox = _cboLogisticSite;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cboLogisticSite = value;
			lVCombobox = _cboLogisticSite;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual PictureBox picConfig
	{
		[CompilerGenerated]
		get
		{
			return _picConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = picConfig_DoubleClick;
			PictureBox pictureBox = _picConfig;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick -= value2;
			}
			_picConfig = value;
			pictureBox = _picConfig;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick += value2;
			}
		}
	}

	internal virtual PictureBox picLiveUpdate
	{
		[CompilerGenerated]
		get
		{
			return _picLiveUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = picLiveUpdate_DoubleClick;
			PictureBox pictureBox = _picLiveUpdate;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick -= value2;
			}
			_picLiveUpdate = value;
			pictureBox = _picLiveUpdate;
			if (pictureBox != null)
			{
				pictureBox.DoubleClick += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[CompilerGenerated]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual PictureBox PictureBox2
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox2 = value;
		}
	}

	public event LogisticSiteChangedEventHandler LogisticSiteChanged;

	public event ConnectionErrorHandler ConnectionError;

	public event LiveUpdateHandler LiveUpdate;

	public frmLogin()
	{
		Load += frmLogin_Load;
		IsEasy = false;
		m_UserInfoDataset = null;
		m_DebugLevel = 0;
		m_MaxRecords = 0;
		m_isOverride = false;
		m_ShowMaximized = false;
		m_Test = false;
		m_Info = new LVisionInfo();
		m_Local = false;
		m_MultipleIDs = null;
		m_Parameters = new CParameters();
		InitializeComponent();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager(typeof(Mantis.LVision.Login.frmLogin));
		this._cboLang = new Mantis.LVision.Win32.LVCombobox();
		this._txtUser = new Mantis.LVision.Win32.LVTextBox();
		this._lblDC = new Mantis.LVision.Win32.LVLabel();
		this._lblUser = new Mantis.LVision.Win32.LVLabel();
		this._lblPassword = new Mantis.LVision.Win32.LVLabel();
		this._txtPwd = new Mantis.LVision.Win32.LVTextBox();
		this._btnCancel = new Mantis.LVision.Win32.LVButton();
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._lblLanguage = new Mantis.LVision.Win32.LVLabel();
		this._cboDC = new Mantis.LVision.Win32.LVCombobox();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._lblLogisticSite = new Mantis.LVision.Win32.LVLabel();
		this._cboLogisticSite = new Mantis.LVision.Win32.LVCombobox();
		this._PictureBox1 = new System.Windows.Forms.PictureBox();
		this._picConfig = new System.Windows.Forms.PictureBox();
		this._picLiveUpdate = new System.Windows.Forms.PictureBox();
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this._PictureBox2 = new System.Windows.Forms.PictureBox();
		base.SuspendLayout();
		this._cboLang.AllowMultipleUpdate = true;
		this._cboLang.Condition = "";
		this._cboLang.DefaultValue = null;
		this._cboLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboLang.DropDownWidth = 192;
		this._cboLang.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboLang.FieldName = null;
		this._cboLang.FieldValue = null;
		this._cboLang.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboLang.Fill_DataChanged = null;
		this._cboLang.Fill_Form = null;
		this._cboLang.Fill_Method = null;
		this._cboLang.Fill_Parameter = null;
		this._cboLang.Fill_Result = null;
		this._cboLang.Fill_TypeName = "FillCombo";
		this._cboLang.Identifier = 0;
		this._cboLang.IdentifierName = null;
		this._cboLang.Loading = false;
		this._cboLang.Location = new System.Drawing.Point(192, 176);
		this._cboLang.LVLabelControl = null;
		this._cboLang.LVLinkLabelControl = null;
		this._cboLang.MessageCode = "0";
		this._cboLang.Name = "cboLang";
		this._cboLang.previouscolor = System.Drawing.Color.Empty;
		this._cboLang.PreviousIndex = -1;
		this._cboLang.Required = false;
		this._cboLang.ReverseSearch = false;
		this._cboLang.SearchValue = null;
		this._cboLang.SecureAccess = true;
		this._cboLang.SelectField = "";
		this._cboLang.ShowContnentToolTip = true;
		this._cboLang.Size = new System.Drawing.Size(192, 21);
		this._cboLang.TabIndex = 7;
		this._cboLang.TableName = "";
		this._txtUser.Location = new System.Drawing.Point(8, 216);
		this._txtUser.Name = "txtUser";
		this._txtUser.Size = new System.Drawing.Size(176, 20);
		this._txtUser.TabIndex = 3;
		this._txtUser.Text = "";
		this._lblDC.BackColor = System.Drawing.Color.Transparent;
		this._lblDC.ExtraMessageCodes = null;
		this._lblDC.FieldName = null;
		this._lblDC.Location = new System.Drawing.Point(8, 160);
		this._lblDC.MessageCode = "Domain";
		this._lblDC.Name = "lblDC";
		this._lblDC.Size = new System.Drawing.Size(176, 16);
		this._lblDC.TabIndex = 0;
		this._lblDC.TableName = "";
		this._lblDC.Text = "Domain";
		this._lblDC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblUser.BackColor = System.Drawing.Color.Transparent;
		this._lblUser.ExtraMessageCodes = null;
		this._lblUser.FieldName = null;
		this._lblUser.Location = new System.Drawing.Point(8, 200);
		this._lblUser.MessageCode = "UserName";
		this._lblUser.Name = "lblUser";
		this._lblUser.Size = new System.Drawing.Size(168, 16);
		this._lblUser.TabIndex = 2;
		this._lblUser.TableName = "";
		this._lblUser.Text = "User Name";
		this._lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblPassword.BackColor = System.Drawing.Color.Transparent;
		this._lblPassword.ExtraMessageCodes = null;
		this._lblPassword.FieldName = null;
		this._lblPassword.Location = new System.Drawing.Point(8, 240);
		this._lblPassword.MessageCode = "Password";
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(184, 16);
		this._lblPassword.TabIndex = 4;
		this._lblPassword.TableName = "";
		this._lblPassword.Text = "Password";
		this._lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtPwd.Location = new System.Drawing.Point(8, 256);
		this._txtPwd.Name = "txtPwd";
		this._txtPwd.PasswordChar = '*';
		this._txtPwd.Size = new System.Drawing.Size(176, 20);
		this._txtPwd.TabIndex = 5;
		this._txtPwd.Text = "";
		this._btnCancel.AllowMultipleUpdate = true;
		this._btnCancel.ExtraMessageCodes = null;
		this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnCancel.Location = new System.Drawing.Point(266, 256);
		this._btnCancel.MessageCode = "Cancel";
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.SecureAccess = true;
		this._btnCancel.Size = new System.Drawing.Size(72, 24);
		this._btnCancel.TabIndex = 11;
		this._btnCancel.Text = "Cancel";
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnOK.Location = new System.Drawing.Point(192, 256);
		this._btnOK.MessageCode = "OK";
		this._btnOK.Name = "btnOK";
		this._btnOK.SecureAccess = true;
		this._btnOK.Size = new System.Drawing.Size(72, 24);
		this._btnOK.TabIndex = 10;
		this._btnOK.Text = "OK";
		this._lblLanguage.BackColor = System.Drawing.Color.Transparent;
		this._lblLanguage.ExtraMessageCodes = null;
		this._lblLanguage.FieldName = null;
		this._lblLanguage.Location = new System.Drawing.Point(192, 160);
		this._lblLanguage.MessageCode = "Language";
		this._lblLanguage.Name = "lblLanguage";
		this._lblLanguage.Size = new System.Drawing.Size(176, 16);
		this._lblLanguage.TabIndex = 6;
		this._lblLanguage.TableName = "";
		this._lblLanguage.Text = "Language";
		this._lblLanguage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cboDC.AllowMultipleUpdate = true;
		this._cboDC.Condition = "";
		this._cboDC.DefaultValue = null;
		this._cboDC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
		this._cboDC.DropDownWidth = 192;
		this._cboDC.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboDC.FieldName = null;
		this._cboDC.FieldValue = null;
		this._cboDC.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboDC.Fill_DataChanged = null;
		this._cboDC.Fill_Form = null;
		this._cboDC.Fill_Method = null;
		this._cboDC.Fill_Parameter = null;
		this._cboDC.Fill_Result = null;
		this._cboDC.Fill_TypeName = "FillCombo";
		this._cboDC.Identifier = 0;
		this._cboDC.IdentifierName = null;
		this._cboDC.Loading = false;
		this._cboDC.Location = new System.Drawing.Point(8, 176);
		this._cboDC.LVLabelControl = null;
		this._cboDC.LVLinkLabelControl = null;
		this._cboDC.MessageCode = "0";
		this._cboDC.Name = "cboDC";
		this._cboDC.previouscolor = System.Drawing.Color.Empty;
		this._cboDC.PreviousIndex = -1;
		this._cboDC.Required = false;
		this._cboDC.ReverseSearch = false;
		this._cboDC.SearchValue = null;
		this._cboDC.SecureAccess = true;
		this._cboDC.SelectField = "";
		this._cboDC.ShowContnentToolTip = true;
		this._cboDC.Size = new System.Drawing.Size(176, 21);
		this._cboDC.TabIndex = 1;
		this._cboDC.TableName = "";
		this._GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this._GroupBox1.Location = new System.Drawing.Point(8, 288);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(392, 4);
		this._GroupBox1.TabIndex = 8;
		this._GroupBox1.TabStop = false;
		this._lblLogisticSite.BackColor = System.Drawing.Color.Transparent;
		this._lblLogisticSite.ExtraMessageCodes = null;
		this._lblLogisticSite.FieldName = null;
		this._lblLogisticSite.Location = new System.Drawing.Point(192, 200);
		this._lblLogisticSite.MessageCode = "LogisticSite";
		this._lblLogisticSite.Name = "lblLogisticSite";
		this._lblLogisticSite.Size = new System.Drawing.Size(176, 16);
		this._lblLogisticSite.TabIndex = 8;
		this._lblLogisticSite.TableName = "";
		this._lblLogisticSite.Text = "Logistic Site";
		this._lblLogisticSite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cboLogisticSite.AllowMultipleUpdate = true;
		this._cboLogisticSite.Condition = "";
		this._cboLogisticSite.DefaultValue = null;
		this._cboLogisticSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboLogisticSite.DropDownWidth = 192;
		this._cboLogisticSite.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboLogisticSite.FieldName = null;
		this._cboLogisticSite.FieldValue = null;
		this._cboLogisticSite.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboLogisticSite.Fill_DataChanged = null;
		this._cboLogisticSite.Fill_Form = null;
		this._cboLogisticSite.Fill_Method = null;
		this._cboLogisticSite.Fill_Parameter = null;
		this._cboLogisticSite.Fill_Result = null;
		this._cboLogisticSite.Fill_TypeName = "FillCombo";
		this._cboLogisticSite.Identifier = 0;
		this._cboLogisticSite.IdentifierName = null;
		this._cboLogisticSite.Loading = false;
		this._cboLogisticSite.Location = new System.Drawing.Point(192, 216);
		this._cboLogisticSite.LVLabelControl = null;
		this._cboLogisticSite.LVLinkLabelControl = null;
		this._cboLogisticSite.MessageCode = "0";
		this._cboLogisticSite.Name = "cboLogisticSite";
		this._cboLogisticSite.previouscolor = System.Drawing.Color.Empty;
		this._cboLogisticSite.PreviousIndex = -1;
		this._cboLogisticSite.Required = false;
		this._cboLogisticSite.ReverseSearch = false;
		this._cboLogisticSite.SearchValue = null;
		this._cboLogisticSite.SecureAccess = true;
		this._cboLogisticSite.SelectField = "";
		this._cboLogisticSite.ShowContnentToolTip = true;
		this._cboLogisticSite.Size = new System.Drawing.Size(192, 21);
		this._cboLogisticSite.TabIndex = 9;
		this._cboLogisticSite.TableName = "";
		this._PictureBox1.Image = (System.Drawing.Bitmap)resourceManager.GetObject("PictureBox1.Image");
		this._PictureBox1.Name = "PictureBox1";
		this._PictureBox1.Size = new System.Drawing.Size(400, 152);
		this._PictureBox1.TabIndex = 13;
		this._PictureBox1.TabStop = false;
		this._picConfig.BackColor = System.Drawing.Color.Gainsboro;
		this._picConfig.Image = (System.Drawing.Bitmap)resourceManager.GetObject("picConfig.Image");
		this._picConfig.Location = new System.Drawing.Point(344, 259);
		this._picConfig.Name = "picConfig";
		this._picConfig.Size = new System.Drawing.Size(18, 18);
		this._picConfig.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picConfig.TabIndex = 14;
		this._picConfig.TabStop = false;
		this._ToolTip1.SetToolTip(this._picConfig, "Configuration");
		this._picLiveUpdate.BackColor = System.Drawing.Color.Gainsboro;
		this._picLiveUpdate.Image = (System.Drawing.Bitmap)resourceManager.GetObject("picLiveUpdate.Image");
		this._picLiveUpdate.Location = new System.Drawing.Point(368, 259);
		this._picLiveUpdate.Name = "picLiveUpdate";
		this._picLiveUpdate.Size = new System.Drawing.Size(18, 18);
		this._picLiveUpdate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._picLiveUpdate.TabIndex = 15;
		this._picLiveUpdate.TabStop = false;
		this._ToolTip1.SetToolTip(this._picLiveUpdate, "Live update");
		this._PictureBox2.Image = (System.Drawing.Bitmap)resourceManager.GetObject("PictureBox2.Image");
		this._PictureBox2.Location = new System.Drawing.Point(328, 320);
		this._PictureBox2.Name = "PictureBox2";
		this._PictureBox2.Size = new System.Drawing.Size(400, 152);
		this._PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this._PictureBox2.TabIndex = 16;
		this._PictureBox2.TabStop = false;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		this.BackColor = System.Drawing.Color.WhiteSmoke;
		this.BackgroundImage = (System.Drawing.Bitmap)resourceManager.GetObject("$this.BackgroundImage");
		base.ClientSize = new System.Drawing.Size(390, 292);
		base.Controls.AddRange(new System.Windows.Forms.Control[17]
		{
			this._PictureBox2, this._picLiveUpdate, this._picConfig, this._PictureBox1, this._lblLogisticSite, this._cboLogisticSite, this._GroupBox1, this._btnCancel, this._btnOK, this._txtPwd,
			this._lblPassword, this._lblUser, this._cboLang, this._lblDC, this._cboDC, this._lblLanguage, this._txtUser
		});
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		base.HelpButton = true;
		base.Icon = (System.Drawing.Icon)resourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmLogin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Mantis Logistics Vision";
		base.ResumeLayout(false);
	}

	private void FillDcCombo(ComboBox cboDC)
	{
		try
		{
			while (true)
			{
				try
				{
					WsConnectInfo wsConnectInfo = new WsConnectInfo();
					m_LogisticSiteDataset = wsConnectInfo.Open(this, m_WebServiceConnectUrl);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ConnectionErrorEventArgs e = new ConnectionErrorEventArgs();
					e.Cancel = true;
					e.ex = ex2;
					e.ExitApplication = false;
					e.ConnectionString = m_OriginalConnectionString;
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
				MessageBox.Show("Can't Get the Available Logistic Sites.");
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
				MessageBox.Show("Can't Connect to Logistic Sites.");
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
				MessageBox.Show("No languages found in Logistic Sites.");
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
			WsLogisticSite wsLogisticSite = new WsLogisticSite();
			DataSet dataSet = wsLogisticSite.OpenLogisticSite(this);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				controlRoutines = new ControlRoutines();
				controlRoutines.FillCombo(cboLogisticSite, dataSet, "los_Description", "los_ID");
				cboLogisticSite.Fill_Result = dataSet;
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
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception pex2 = ex2;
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
				MessageBox.Show(GetFormMessage("MSG_PasswordExpired"), Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
			CException.Message(pex);
			ProjectData.ClearProjectError();
			return;
		}
		m_UserID = Conversions.ToInteger(userLoginInfo.Tables[0].Rows[0]["usr_ID"]);
		m_UserName = Conversions.ToString(userLoginInfo.Tables[0].Rows[0]["usr_Login"]);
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
				Right2Left = 1;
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
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Messages messages = null;
		}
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

	private void frmLogin_Load(object sender, EventArgs e)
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
			PictureBox1.Image = PictureBox2.Image;
			PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			PictureBox1.Refresh();
		}
		if (Operators.CompareString(ExecutablePath, ".", TextCompare: false) != 0 && Operators.CompareString(Path.GetDirectoryName(Application.ExecutablePath).ToLower(CultureInfo.InvariantCulture), ExecutablePath.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
		{
			picLiveUpdate.Visible = false;
		}
		StartThread();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		btnOKClick(txtUser, txtPwd);
	}

	private void cboDC_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboDCChange(cboDC, txtUser, txtPwd, cboLang, btnOK);
	}

	private void cboLang_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboLangChange(cboLang);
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

	private void cboLogisticSite_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void txtUser_Leave(object sender, EventArgs e)
	{
		txtPwd.Text = "";
	}

	private void txtPwd_Leave(object sender, EventArgs e)
	{
		try
		{
			GetDefaultSite();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
			if (!userInfo.Tables[0].Rows[0].IsNull("usr_LogisticSiteID"))
			{
				cboLogisticSite.SelectedValue = RuntimeHelpers.GetObjectValue(userInfo.Tables[0].Rows[0]["usr_LogisticSiteID"]);
			}
			if (!userInfo.Tables[0].Rows[0].IsNull("usr_LanguageID"))
			{
				cboLang.SelectedValue = RuntimeHelpers.GetObjectValue(userInfo.Tables[0].Rows[0]["usr_LanguageID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void picConfig_DoubleClick(object sender, EventArgs em)
	{
		ConnectionErrorEventArgs e = new ConnectionErrorEventArgs();
		try
		{
			e.Cancel = true;
			e.ex = null;
			e.ExitApplication = false;
			e.ConnectionString = m_OriginalConnectionString;
			ConnectionError?.Invoke(this, e);
			if (!e.Cancel)
			{
				cboDC.Items.Clear();
				FillDcCombo(cboDC);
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

	private void picLiveUpdate_DoubleClick(object sender, EventArgs em)
	{
		LiveUpdateEventArgs e = new LiveUpdateEventArgs();
		try
		{
			LiveUpdate?.Invoke(this, e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cboDC_KeyPress(object sender, KeyPressEventArgs e)
	{
	}
}
