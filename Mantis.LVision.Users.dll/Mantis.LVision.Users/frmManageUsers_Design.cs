using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Combo;
using Mantis.LVision.LVForms;
using Mantis.LVision.Win32;

namespace Mantis.LVision.Users;

public class frmManageUsers_Design : LVManageForm
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tbrMain")]
	private LVToolbarControl _tbrMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnAdd")]
	private LVButton _btnAdd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnRemove")]
	private LVButton _btnRemove;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvGroups")]
	private LVListView _lvGroups;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlUserFavorites")]
	private PanelUserFavorites _pnlUserFavorites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboCopyUser")]
	private LVUserCombo _cboCopyUser;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpDepositors")]
	private LVGroupBox _grpDepositors;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grdUserDepositors")]
	private LVDataGrid _grdUserDepositors;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpLogisticSites")]
	private LVGroupBox _grpLogisticSites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grdLogisticSites")]
	private LVDataGrid _grdLogisticSites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllDepositors")]
	private LVCheckBox _chkAllDepositors;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllLS")]
	private LVCheckBox _chkAllLS;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpGeneral")]
	private LVGroupBox _grpGeneral;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tabGeneral")]
	private LVTabControl _tabGeneral;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgGeneral")]
	private LVTabPage _pgGeneral;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgMemberOf")]
	private LVTabPage _pgMemberOf;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgFavorites")]
	private LVTabPage _pgFavorites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgDepositors")]
	private LVTabPage _pgDepositors;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgLogisticSites")]
	private LVTabPage _pgLogisticSites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlPerson")]
	private LVPanelControl _pnlPerson;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtName")]
	private LVTextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lnkPerson")]
	private LVLinklabel _lnkPerson;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtCode")]
	private LVTextBox _txtCode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCode")]
	private LVLabel _lblCode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLogisticSite")]
	private LVLogisticSite _cboLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLogin")]
	private LVLabel _lblLogin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtLogin")]
	private LVTextBox _txtLogin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtPassword")]
	private LVTextBox _txtPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblPassword")]
	private LVLabel _lblPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLang")]
	private Mantis.LVision.Win32.LVCombobox _cboLang;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLanguage")]
	private LVLabel _lblLanguage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtDC")]
	private LVTextBox _txtDC;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtVoicePassword")]
	private LVTextBox _txtVoicePassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblVoicePassword")]
	private LVLabel _lblVoicePassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgVoiceOperations")]
	private LVTabPage _pgVoiceOperations;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cbVoiceProfileVersion")]
	private Mantis.LVision.Win32.LVCombobox _cbVoiceProfileVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblVoiceProfileVersion")]
	private LVLabel _lblVoiceProfileVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlVoiceVersion")]
	private LVPanelControl _pnlVoiceVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlVoiceProfiles")]
	private LVPanelControl _pnlVoiceProfiles;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grdVoiceProfiles")]
	private LVDataGrid _grdVoiceProfiles;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllVProfiles")]
	private LVCheckBox _chkAllVProfiles;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFolder")]
	private LVLabel _lblFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtFolder")]
	private LVTextBox _txtFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdBrowse")]
	private LVButton _cmdBrowse;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblRFFolder")]
	private LVLabel _lblRFFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtRFFolder")]
	private LVTextBox _txtRFFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdBrowseRF")]
	private LVButton _cmdBrowseRF;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelUserQueriesTop")]
	private LVPanelControl _panelUserQueriesTop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboCopyUserQueries")]
	private LVUserCombo _cboCopyUserQueries;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvUserQueries")]
	private LVListView _lvUserQueries;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelFillUserQueries")]
	private LVPanelControl _panelFillUserQueries;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgCustom")]
	private LVTabPage _pgCustom;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUserQuery")]
	private LVLabel _lblUserQuery;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvCustomizeListView")]
	private LVListView _lvCustomizeListView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCustomizeListView")]
	private LVLabel _lblCustomizeListView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelFavTop")]
	private LVPanelControl _panelFavTop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelFormTop")]
	private LVPanelControl _panelFormTop;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelFormFill")]
	private LVPanelControl _panelFormFill;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Splitter1")]
	private Splitter _Splitter1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllowFormModification")]
	private LVCheckBox _chkAllowFormModification;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpFolder")]
	private LVGroupBox _grpFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFormFolder")]
	private LVLabel _lblFormFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtFormFolder")]
	private LVTextBox _txtFormFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboUserValidationType")]
	private Mantis.LVision.Win32.LVCombobox _cboUserValidationType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUserValidationType")]
	private LVLabel _lblUserValidationType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLogisticUnit")]
	private LVLogisticUnit _cboLogisticUnit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboIdleTimeoutAction")]
	private Mantis.LVision.Win32.LVCombobox _cboIdleTimeoutAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblIdleTimeoutAction")]
	private LVLabel _lblIdleTimeoutAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblIdleTimeLimit")]
	private LVLabel _lblIdleTimeLimit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtIdleTimeLimit")]
	private LVTextBox _txtIdleTimeLimit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvCheckBox1")]
	private LVCheckBox _LvCheckBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBoxInactive")]
	private LVCheckBox _CheckBoxInactive;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pgDashboards")]
	private LVTabPage _pgDashboards;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grdDashboards")]
	private LVDataGrid _grdDashboards;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grbDashboard")]
	private LVGroupBox _grbDashboard;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllDashboard")]
	private LVCheckBox _chkAllDashboard;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdBrowseForm")]
	private LVButton _cmdBrowseForm;

	internal virtual LVToolbarControl tbrMain
	{
		[CompilerGenerated]
		get
		{
			return _tbrMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tbrMain = value;
		}
	}

	internal virtual LVButton btnAdd
	{
		[CompilerGenerated]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnAdd = value;
		}
	}

	internal virtual LVButton btnRemove
	{
		[CompilerGenerated]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnRemove = value;
		}
	}

	internal virtual LVListView lvGroups
	{
		[CompilerGenerated]
		get
		{
			return _lvGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lvGroups = value;
		}
	}

	internal virtual PanelUserFavorites pnlUserFavorites
	{
		[CompilerGenerated]
		get
		{
			return _pnlUserFavorites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlUserFavorites = value;
		}
	}

	internal virtual LVUserCombo cboCopyUser
	{
		[CompilerGenerated]
		get
		{
			return _cboCopyUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboCopyUser = value;
		}
	}

	internal virtual LVGroupBox grpDepositors
	{
		[CompilerGenerated]
		get
		{
			return _grpDepositors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpDepositors = value;
		}
	}

	internal virtual LVDataGrid grdUserDepositors
	{
		[CompilerGenerated]
		get
		{
			return _grdUserDepositors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdUserDepositors = value;
		}
	}

	internal virtual LVGroupBox grpLogisticSites
	{
		[CompilerGenerated]
		get
		{
			return _grpLogisticSites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpLogisticSites = value;
		}
	}

	internal virtual LVDataGrid grdLogisticSites
	{
		[CompilerGenerated]
		get
		{
			return _grdLogisticSites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdLogisticSites = value;
		}
	}

	internal virtual LVCheckBox chkAllDepositors
	{
		[CompilerGenerated]
		get
		{
			return _chkAllDepositors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllDepositors = value;
		}
	}

	internal virtual LVCheckBox chkAllLS
	{
		[CompilerGenerated]
		get
		{
			return _chkAllLS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllLS = value;
		}
	}

	internal virtual LVGroupBox grpGeneral
	{
		[CompilerGenerated]
		get
		{
			return _grpGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpGeneral = value;
		}
	}

	internal virtual LVTabControl tabGeneral
	{
		[CompilerGenerated]
		get
		{
			return _tabGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tabGeneral = value;
		}
	}

	internal virtual LVTabPage pgGeneral
	{
		[CompilerGenerated]
		get
		{
			return _pgGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgGeneral = value;
		}
	}

	internal virtual LVTabPage pgMemberOf
	{
		[CompilerGenerated]
		get
		{
			return _pgMemberOf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgMemberOf = value;
		}
	}

	internal virtual LVTabPage pgFavorites
	{
		[CompilerGenerated]
		get
		{
			return _pgFavorites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgFavorites = value;
		}
	}

	internal virtual LVTabPage pgDepositors
	{
		[CompilerGenerated]
		get
		{
			return _pgDepositors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgDepositors = value;
		}
	}

	internal virtual LVTabPage pgLogisticSites
	{
		[CompilerGenerated]
		get
		{
			return _pgLogisticSites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgLogisticSites = value;
		}
	}

	internal virtual LVPanelControl pnlPerson
	{
		[CompilerGenerated]
		get
		{
			return _pnlPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlPerson = value;
		}
	}

	internal virtual LVTextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
		}
	}

	internal virtual LVLinklabel lnkPerson
	{
		[CompilerGenerated]
		get
		{
			return _lnkPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lnkPerson = value;
		}
	}

	internal virtual LVTextBox txtCode
	{
		[CompilerGenerated]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual LVLabel lblCode
	{
		[CompilerGenerated]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual LVLogisticSite cboLogisticSite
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

	internal virtual LVLabel lblLogin
	{
		[CompilerGenerated]
		get
		{
			return _lblLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLogin = value;
		}
	}

	internal virtual LVTextBox txtLogin
	{
		[CompilerGenerated]
		get
		{
			return _txtLogin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtLogin = value;
		}
	}

	internal virtual LVTextBox txtPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPassword = value;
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

	internal virtual Mantis.LVision.Win32.LVCombobox cboLang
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
			_cboLang = value;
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

	internal virtual LVTextBox txtDC
	{
		[CompilerGenerated]
		get
		{
			return _txtDC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDC = value;
		}
	}

	internal virtual LVTextBox txtVoicePassword
	{
		[CompilerGenerated]
		get
		{
			return _txtVoicePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtVoicePassword = value;
		}
	}

	internal virtual LVLabel lblVoicePassword
	{
		[CompilerGenerated]
		get
		{
			return _lblVoicePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblVoicePassword = value;
		}
	}

	internal virtual LVTabPage pgVoiceOperations
	{
		[CompilerGenerated]
		get
		{
			return _pgVoiceOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgVoiceOperations = value;
		}
	}

	internal virtual Mantis.LVision.Win32.LVCombobox cbVoiceProfileVersion
	{
		[CompilerGenerated]
		get
		{
			return _cbVoiceProfileVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cbVoiceProfileVersion = value;
		}
	}

	internal virtual LVLabel lblVoiceProfileVersion
	{
		[CompilerGenerated]
		get
		{
			return _lblVoiceProfileVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblVoiceProfileVersion = value;
		}
	}

	internal virtual LVPanelControl pnlVoiceVersion
	{
		[CompilerGenerated]
		get
		{
			return _pnlVoiceVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlVoiceVersion = value;
		}
	}

	internal virtual LVPanelControl pnlVoiceProfiles
	{
		[CompilerGenerated]
		get
		{
			return _pnlVoiceProfiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlVoiceProfiles = value;
		}
	}

	internal virtual LVDataGrid grdVoiceProfiles
	{
		[CompilerGenerated]
		get
		{
			return _grdVoiceProfiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdVoiceProfiles = value;
		}
	}

	internal virtual LVCheckBox chkAllVProfiles
	{
		[CompilerGenerated]
		get
		{
			return _chkAllVProfiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllVProfiles = value;
		}
	}

	internal virtual LVLabel lblFolder
	{
		[CompilerGenerated]
		get
		{
			return _lblFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFolder = value;
		}
	}

	internal virtual LVTextBox txtFolder
	{
		[CompilerGenerated]
		get
		{
			return _txtFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFolder = value;
		}
	}

	internal virtual LVButton cmdBrowse
	{
		[CompilerGenerated]
		get
		{
			return _cmdBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdBrowse = value;
		}
	}

	internal virtual LVLabel lblRFFolder
	{
		[CompilerGenerated]
		get
		{
			return _lblRFFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRFFolder = value;
		}
	}

	internal virtual LVTextBox txtRFFolder
	{
		[CompilerGenerated]
		get
		{
			return _txtRFFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRFFolder = value;
		}
	}

	internal virtual LVButton cmdBrowseRF
	{
		[CompilerGenerated]
		get
		{
			return _cmdBrowseRF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdBrowseRF = value;
		}
	}

	internal virtual LVPanelControl panelUserQueriesTop
	{
		[CompilerGenerated]
		get
		{
			return _panelUserQueriesTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelUserQueriesTop = value;
		}
	}

	internal virtual LVUserCombo cboCopyUserQueries
	{
		[CompilerGenerated]
		get
		{
			return _cboCopyUserQueries;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboCopyUserQueries = value;
		}
	}

	internal virtual LVListView lvUserQueries
	{
		[CompilerGenerated]
		get
		{
			return _lvUserQueries;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lvUserQueries = value;
		}
	}

	internal virtual LVPanelControl panelFillUserQueries
	{
		[CompilerGenerated]
		get
		{
			return _panelFillUserQueries;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelFillUserQueries = value;
		}
	}

	internal virtual LVTabPage pgCustom
	{
		[CompilerGenerated]
		get
		{
			return _pgCustom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgCustom = value;
		}
	}

	internal virtual LVLabel lblUserQuery
	{
		[CompilerGenerated]
		get
		{
			return _lblUserQuery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUserQuery = value;
		}
	}

	internal virtual LVListView lvCustomizeListView
	{
		[CompilerGenerated]
		get
		{
			return _lvCustomizeListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lvCustomizeListView = value;
		}
	}

	internal virtual LVLabel lblCustomizeListView
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomizeListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomizeListView = value;
		}
	}

	internal virtual LVPanelControl panelFavTop
	{
		[CompilerGenerated]
		get
		{
			return _panelFavTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelFavTop = value;
		}
	}

	internal virtual LVPanelControl panelFormTop
	{
		[CompilerGenerated]
		get
		{
			return _panelFormTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelFormTop = value;
		}
	}

	internal virtual LVPanelControl panelFormFill
	{
		[CompilerGenerated]
		get
		{
			return _panelFormFill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelFormFill = value;
		}
	}

	internal virtual Splitter Splitter1
	{
		[CompilerGenerated]
		get
		{
			return _Splitter1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Splitter1 = value;
		}
	}

	internal virtual LVCheckBox chkAllowFormModification
	{
		[CompilerGenerated]
		get
		{
			return _chkAllowFormModification;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllowFormModification = value;
		}
	}

	internal virtual LVGroupBox grpFolder
	{
		[CompilerGenerated]
		get
		{
			return _grpFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpFolder = value;
		}
	}

	internal virtual LVLabel lblFormFolder
	{
		[CompilerGenerated]
		get
		{
			return _lblFormFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFormFolder = value;
		}
	}

	internal virtual LVTextBox txtFormFolder
	{
		[CompilerGenerated]
		get
		{
			return _txtFormFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtFormFolder = value;
		}
	}

	internal virtual Mantis.LVision.Win32.LVCombobox cboUserValidationType
	{
		[CompilerGenerated]
		get
		{
			return _cboUserValidationType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboUserValidationType = value;
		}
	}

	internal virtual LVLabel lblUserValidationType
	{
		[CompilerGenerated]
		get
		{
			return _lblUserValidationType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUserValidationType = value;
		}
	}

	internal virtual LVLogisticUnit cboLogisticUnit
	{
		[CompilerGenerated]
		get
		{
			return _cboLogisticUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboLogisticUnit = value;
		}
	}

	public virtual Mantis.LVision.Win32.LVCombobox cboIdleTimeoutAction
	{
		[CompilerGenerated]
		get
		{
			return _cboIdleTimeoutAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboIdleTimeoutAction = value;
		}
	}

	internal virtual LVLabel lblIdleTimeoutAction
	{
		[CompilerGenerated]
		get
		{
			return _lblIdleTimeoutAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIdleTimeoutAction = value;
		}
	}

	public virtual LVLabel lblIdleTimeLimit
	{
		[CompilerGenerated]
		get
		{
			return _lblIdleTimeLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblIdleTimeLimit = value;
		}
	}

	public virtual LVTextBox txtIdleTimeLimit
	{
		[CompilerGenerated]
		get
		{
			return _txtIdleTimeLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtIdleTimeLimit = value;
		}
	}

	internal virtual LVCheckBox LvCheckBox1
	{
		[CompilerGenerated]
		get
		{
			return _LvCheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvCheckBox1 = value;
		}
	}

	protected virtual LVCheckBox CheckBoxInactive
	{
		[CompilerGenerated]
		get
		{
			return _CheckBoxInactive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CheckBoxInactive = value;
		}
	}

	internal virtual LVTabPage pgDashboards
	{
		[CompilerGenerated]
		get
		{
			return _pgDashboards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pgDashboards = value;
		}
	}

	public virtual LVDataGrid grdDashboards
	{
		[CompilerGenerated]
		get
		{
			return _grdDashboards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grdDashboards = value;
		}
	}

	public virtual LVGroupBox grbDashboard
	{
		[CompilerGenerated]
		get
		{
			return _grbDashboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grbDashboard = value;
		}
	}

	public virtual LVCheckBox chkAllDashboard
	{
		[CompilerGenerated]
		get
		{
			return _chkAllDashboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllDashboard = value;
		}
	}

	internal virtual LVButton cmdBrowseForm
	{
		[CompilerGenerated]
		get
		{
			return _cmdBrowseForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdBrowseForm = value;
		}
	}

	public frmManageUsers_Design()
	{
		InitializeComponent();
		txtVoicePassword.LVModule = LogisticVisionModules.Automation;
		pgVoiceOperations.LVModule = LogisticVisionModules.Automation;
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
		this._lvGroups = new Mantis.LVision.Win32.LVListView();
		this._btnRemove = new Mantis.LVision.Win32.LVButton();
		this._btnAdd = new Mantis.LVision.Win32.LVButton();
		this._pgGeneral = new Mantis.LVision.Win32.LVTabPage();
		this._grpGeneral = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._CheckBoxInactive = new Mantis.LVision.Win32.LVCheckBox();
		this._LvCheckBox1 = new Mantis.LVision.Win32.LVCheckBox();
		this._cboIdleTimeoutAction = new Mantis.LVision.Win32.LVCombobox();
		this._lblIdleTimeoutAction = new Mantis.LVision.Win32.LVLabel();
		this._lblIdleTimeLimit = new Mantis.LVision.Win32.LVLabel();
		this._txtIdleTimeLimit = new Mantis.LVision.Win32.LVTextBox();
		this._cboLogisticUnit = new Mantis.LVision.Combo.LVLogisticUnit();
		this._cboUserValidationType = new Mantis.LVision.Win32.LVCombobox();
		this._lblUserValidationType = new Mantis.LVision.Win32.LVLabel();
		this._grpFolder = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._lblRFFolder = new Mantis.LVision.Win32.LVLabel();
		this._txtRFFolder = new Mantis.LVision.Win32.LVTextBox();
		this._txtFolder = new Mantis.LVision.Win32.LVTextBox();
		this._lblFolder = new Mantis.LVision.Win32.LVLabel();
		this._cmdBrowseRF = new Mantis.LVision.Win32.LVButton();
		this._cmdBrowse = new Mantis.LVision.Win32.LVButton();
		this._txtVoicePassword = new Mantis.LVision.Win32.LVTextBox();
		this._lblVoicePassword = new Mantis.LVision.Win32.LVLabel();
		this._cboLang = new Mantis.LVision.Win32.LVCombobox();
		this._lblLanguage = new Mantis.LVision.Win32.LVLabel();
		this._cboLogisticSite = new Mantis.LVision.Combo.LVLogisticSite();
		this._lblLogin = new Mantis.LVision.Win32.LVLabel();
		this._txtLogin = new Mantis.LVision.Win32.LVTextBox();
		this._txtPassword = new Mantis.LVision.Win32.LVTextBox();
		this._lblPassword = new Mantis.LVision.Win32.LVLabel();
		this._pnlPerson = new Mantis.LVision.Win32.LVPanelControl();
		this._txtDC = new Mantis.LVision.Win32.LVTextBox();
		this._txtName = new Mantis.LVision.Win32.LVTextBox();
		this._lnkPerson = new Mantis.LVision.Win32.LVLinklabel();
		this._txtCode = new Mantis.LVision.Win32.LVTextBox();
		this._lblCode = new Mantis.LVision.Win32.LVLabel();
		this._pgMemberOf = new Mantis.LVision.Win32.LVTabPage();
		this._tbrMain = new Mantis.LVision.Win32.LVToolbarControl();
		this._tabGeneral = new Mantis.LVision.Win32.LVTabControl();
		this._pgCustom = new Mantis.LVision.Win32.LVTabPage();
		this._panelFillUserQueries = new Mantis.LVision.Win32.LVPanelControl();
		this._Splitter1 = new System.Windows.Forms.Splitter();
		this._panelFormFill = new Mantis.LVision.Win32.LVPanelControl();
		this._lvCustomizeListView = new Mantis.LVision.Win32.LVListView();
		this._lblCustomizeListView = new Mantis.LVision.Win32.LVLabel();
		this._panelFormTop = new Mantis.LVision.Win32.LVPanelControl();
		this._lvUserQueries = new Mantis.LVision.Win32.LVListView();
		this._lblUserQuery = new Mantis.LVision.Win32.LVLabel();
		this._panelUserQueriesTop = new Mantis.LVision.Win32.LVPanelControl();
		this._lblFormFolder = new Mantis.LVision.Win32.LVLabel();
		this._txtFormFolder = new Mantis.LVision.Win32.LVTextBox();
		this._cmdBrowseForm = new Mantis.LVision.Win32.LVButton();
		this._chkAllowFormModification = new Mantis.LVision.Win32.LVCheckBox();
		this._cboCopyUserQueries = new Mantis.LVision.Combo.LVUserCombo();
		this._pgFavorites = new Mantis.LVision.Win32.LVTabPage();
		this._panelFavTop = new Mantis.LVision.Win32.LVPanelControl();
		this._cboCopyUser = new Mantis.LVision.Combo.LVUserCombo();
		this._pgLogisticSites = new Mantis.LVision.Win32.LVTabPage();
		this._grpLogisticSites = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._grdLogisticSites = new Mantis.LVision.Win32.LVDataGrid();
		this._chkAllLS = new Mantis.LVision.Win32.LVCheckBox();
		this._pgDepositors = new Mantis.LVision.Win32.LVTabPage();
		this._grpDepositors = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._grdUserDepositors = new Mantis.LVision.Win32.LVDataGrid();
		this._chkAllDepositors = new Mantis.LVision.Win32.LVCheckBox();
		this._pgVoiceOperations = new Mantis.LVision.Win32.LVTabPage();
		this._pnlVoiceProfiles = new Mantis.LVision.Win32.LVPanelControl();
		this._grdVoiceProfiles = new Mantis.LVision.Win32.LVDataGrid();
		this._pnlVoiceVersion = new Mantis.LVision.Win32.LVPanelControl();
		this._chkAllVProfiles = new Mantis.LVision.Win32.LVCheckBox();
		this._lblVoiceProfileVersion = new Mantis.LVision.Win32.LVLabel();
		this._cbVoiceProfileVersion = new Mantis.LVision.Win32.LVCombobox();
		this._pgDashboards = new Mantis.LVision.Win32.LVTabPage();
		this._grbDashboard = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._grdDashboards = new Mantis.LVision.Win32.LVDataGrid();
		this._chkAllDashboard = new Mantis.LVision.Win32.LVCheckBox();
		this._pnlUserFavorites = new Mantis.LVision.Users.PanelUserFavorites();
		this._pgGeneral.SuspendLayout();
		this._grpGeneral.SuspendLayout();
		this._grpFolder.SuspendLayout();
		this._pnlPerson.SuspendLayout();
		this._pgMemberOf.SuspendLayout();
		this._tabGeneral.SuspendLayout();
		this._pgCustom.SuspendLayout();
		this._panelFillUserQueries.SuspendLayout();
		this._panelFormFill.SuspendLayout();
		this._panelFormTop.SuspendLayout();
		this._panelUserQueriesTop.SuspendLayout();
		this._pgFavorites.SuspendLayout();
		this._panelFavTop.SuspendLayout();
		this._pgLogisticSites.SuspendLayout();
		this._grpLogisticSites.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdLogisticSites).BeginInit();
		this._pgDepositors.SuspendLayout();
		this._grpDepositors.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdUserDepositors).BeginInit();
		this._pgVoiceOperations.SuspendLayout();
		this._pnlVoiceProfiles.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdVoiceProfiles).BeginInit();
		this._pnlVoiceVersion.SuspendLayout();
		this._pgDashboards.SuspendLayout();
		this._grbDashboard.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._grdDashboards).BeginInit();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._lvGroups.AllowEdit = true;
		this._lvGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lvGroups.ExtraMessageCodes = new string[12]
		{
			"Search", "OK", "Cancel", "Field", "Edit", "Delete", "reset", "Refresh", "Add", "Value",
			"SelectAll", "GroupBy"
		};
		this._lvGroups.HideSelection = false;
		this._lvGroups.ItemInit = null;
		this._lvGroups.Location = new System.Drawing.Point(8, 18);
		this._lvGroups.ManualSorting = false;
		this._lvGroups.Name = "lvGroups";
		this._lvGroups.ParentForm = null;
		this._lvGroups.SelectionInProgress = false;
		this._lvGroups.ShowAdd = true;
		this._lvGroups.ShowCustomizeListView = true;
		this._lvGroups.ShowDelete = true;
		this._lvGroups.ShowEdit = true;
		this._lvGroups.ShowReset = true;
		this._lvGroups.ShowSearch = true;
		this._lvGroups.ShowSelectAll = true;
		this._lvGroups.Size = new System.Drawing.Size(470, 403);
		this._lvGroups.TabIndex = 0;
		this._lvGroups.UseCompatibleStateImageBehavior = false;
		this._btnRemove.AllowMultipleUpdate = true;
		this._btnRemove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btnRemove.ExtraMessageCodes = null;
		this._btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnRemove.Image = null;
		this._btnRemove.Location = new System.Drawing.Point(96, 431);
		this._btnRemove.MessageCode = "Remove";
		this._btnRemove.Name = "btnRemove";
		this._btnRemove.Size = new System.Drawing.Size(75, 26);
		this._btnRemove.TabIndex = 2;
		this._btnRemove.Text = "Remove";
		this._btnAdd.AllowMultipleUpdate = true;
		this._btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btnAdd.ExtraMessageCodes = null;
		this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnAdd.Image = null;
		this._btnAdd.Location = new System.Drawing.Point(8, 431);
		this._btnAdd.MessageCode = "Add";
		this._btnAdd.Name = "btnAdd";
		this._btnAdd.Size = new System.Drawing.Size(75, 26);
		this._btnAdd.TabIndex = 1;
		this._btnAdd.Text = "Add";
		this._pgGeneral.Controls.Add(this._grpGeneral);
		this._pgGeneral.Controls.Add(this._pnlPerson);
		this._pgGeneral.Location = new System.Drawing.Point(4, 40);
		this._pgGeneral.Name = "pgGeneral";
		this._pgGeneral.Size = new System.Drawing.Size(486, 482);
		this._pgGeneral.TabIndex = 0;
		this._pgGeneral.Tag = "General";
		this._pgGeneral.Text = "General";
		this._pgGeneral.UseVisualStyleBackColor = true;
		this._grpGeneral.Condition = null;
		this._grpGeneral.Controls.Add(this._CheckBoxInactive);
		this._grpGeneral.Controls.Add(this._LvCheckBox1);
		this._grpGeneral.Controls.Add(this._cboIdleTimeoutAction);
		this._grpGeneral.Controls.Add(this._lblIdleTimeoutAction);
		this._grpGeneral.Controls.Add(this._lblIdleTimeLimit);
		this._grpGeneral.Controls.Add(this._txtIdleTimeLimit);
		this._grpGeneral.Controls.Add(this._cboLogisticUnit);
		this._grpGeneral.Controls.Add(this._cboUserValidationType);
		this._grpGeneral.Controls.Add(this._lblUserValidationType);
		this._grpGeneral.Controls.Add(this._grpFolder);
		this._grpGeneral.Controls.Add(this._txtVoicePassword);
		this._grpGeneral.Controls.Add(this._lblVoicePassword);
		this._grpGeneral.Controls.Add(this._cboLang);
		this._grpGeneral.Controls.Add(this._lblLanguage);
		this._grpGeneral.Controls.Add(this._cboLogisticSite);
		this._grpGeneral.Controls.Add(this._lblLogin);
		this._grpGeneral.Controls.Add(this._txtLogin);
		this._grpGeneral.Controls.Add(this._txtPassword);
		this._grpGeneral.Controls.Add(this._lblPassword);
		this._grpGeneral.DifferentSubSelect = false;
		this._grpGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grpGeneral.ExtraMessageCodes = null;
		this._grpGeneral.FieldName = null;
		this._grpGeneral.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._grpGeneral.Identity = null;
		this._grpGeneral.Location = new System.Drawing.Point(0, 55);
		this._grpGeneral.MessageCode = null;
		this._grpGeneral.Name = "grpGeneral";
		this._grpGeneral.Operant = null;
		this._grpGeneral.Selectfield = null;
		this._grpGeneral.Size = new System.Drawing.Size(486, 427);
		this._grpGeneral.TabIndex = 1;
		this._grpGeneral.TableName = "";
		this._grpGeneral.TabStop = false;
		this._CheckBoxInactive.AllowMultipleUpdate = true;
		this._CheckBoxInactive.Condition = "";
		this._CheckBoxInactive.ExtraMessageCodes = null;
		this._CheckBoxInactive.FieldName = "usr_InactiveLED";
		this._CheckBoxInactive.FieldValue = null;
		this._CheckBoxInactive.Identifier = 0;
		this._CheckBoxInactive.IdentifierName = null;
		this._CheckBoxInactive.Location = new System.Drawing.Point(6, 288);
		this._CheckBoxInactive.MessageCode = "LED_Inactive";
		this._CheckBoxInactive.Name = "CheckBoxInactive";
		this._CheckBoxInactive.SelectField = "";
		this._CheckBoxInactive.Size = new System.Drawing.Size(415, 19);
		this._CheckBoxInactive.TabIndex = 31;
		this._CheckBoxInactive.TableName = "V_Users";
		this._CheckBoxInactive.Text = "LED_Inactive";
		this._LvCheckBox1.AllowMultipleUpdate = true;
		this._LvCheckBox1.Condition = "";
		this._LvCheckBox1.ExtraMessageCodes = null;
		this._LvCheckBox1.FieldName = "usr_LogErrorsLED";
		this._LvCheckBox1.FieldValue = null;
		this._LvCheckBox1.Identifier = 0;
		this._LvCheckBox1.IdentifierName = null;
		this._LvCheckBox1.Location = new System.Drawing.Point(6, 263);
		this._LvCheckBox1.MessageCode = "LED_LogErrors";
		this._LvCheckBox1.Name = "LvCheckBox1";
		this._LvCheckBox1.SelectField = "";
		this._LvCheckBox1.Size = new System.Drawing.Size(415, 19);
		this._LvCheckBox1.TabIndex = 30;
		this._LvCheckBox1.TableName = "V_Users";
		this._LvCheckBox1.Text = "LED_LogErrors";
		this._cboIdleTimeoutAction.AllowMultipleUpdate = true;
		this._cboIdleTimeoutAction.Condition = "";
		this._cboIdleTimeoutAction.DefaultValue = null;
		this._cboIdleTimeoutAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboIdleTimeoutAction.DropDownWidth = 192;
		this._cboIdleTimeoutAction.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboIdleTimeoutAction.FieldName = "usr_IdleTimeoutAction";
		this._cboIdleTimeoutAction.FieldValue = null;
		this._cboIdleTimeoutAction.Fill_AssemblyName = "";
		this._cboIdleTimeoutAction.Fill_DataChanged = null;
		this._cboIdleTimeoutAction.Fill_Form = null;
		this._cboIdleTimeoutAction.Fill_Method = "";
		this._cboIdleTimeoutAction.Fill_OnOpenOnly = false;
		this._cboIdleTimeoutAction.Fill_Parameter = null;
		this._cboIdleTimeoutAction.Fill_Result = null;
		this._cboIdleTimeoutAction.Fill_TypeName = "";
		this._cboIdleTimeoutAction.Identifier = 0;
		this._cboIdleTimeoutAction.IdentifierName = null;
		this._cboIdleTimeoutAction.Items.AddRange(new object[2] { "MSG:Idle_Lock", "MSG:Idle_Close" });
		this._cboIdleTimeoutAction.Loading = false;
		this._cboIdleTimeoutAction.Location = new System.Drawing.Point(257, 236);
		this._cboIdleTimeoutAction.LVLabelControl = this._lblIdleTimeoutAction;
		this._cboIdleTimeoutAction.LVLinkLabelControl = null;
		this._cboIdleTimeoutAction.MessageCode = "0";
		this._cboIdleTimeoutAction.Name = "cboIdleTimeoutAction";
		this._cboIdleTimeoutAction.previouscolor = System.Drawing.Color.Empty;
		this._cboIdleTimeoutAction.PreviousIndex = -1;
		this._cboIdleTimeoutAction.Required = false;
		this._cboIdleTimeoutAction.ReverseSearch = false;
		this._cboIdleTimeoutAction.SearchValue = null;
		this._cboIdleTimeoutAction.SelectField = "";
		this._cboIdleTimeoutAction.ShowContnentToolTip = true;
		this._cboIdleTimeoutAction.Size = new System.Drawing.Size(164, 21);
		this._cboIdleTimeoutAction.TabIndex = 29;
		this._cboIdleTimeoutAction.TableName = "V_Users";
		this._lblIdleTimeoutAction.BackColor = System.Drawing.Color.Transparent;
		this._lblIdleTimeoutAction.ExtraMessageCodes = null;
		this._lblIdleTimeoutAction.FieldName = null;
		this._lblIdleTimeoutAction.Location = new System.Drawing.Point(257, 187);
		this._lblIdleTimeoutAction.MessageCode = "IdleTimeoutAction";
		this._lblIdleTimeoutAction.Name = "lblIdleTimeoutAction";
		this._lblIdleTimeoutAction.Size = new System.Drawing.Size(164, 46);
		this._lblIdleTimeoutAction.TabIndex = 28;
		this._lblIdleTimeoutAction.TableName = "";
		this._lblIdleTimeoutAction.Text = "IdleTimeoutAction";
		this._lblIdleTimeoutAction.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._lblIdleTimeLimit.ExtraMessageCodes = null;
		this._lblIdleTimeLimit.FieldName = null;
		this._lblIdleTimeLimit.Location = new System.Drawing.Point(8, 187);
		this._lblIdleTimeLimit.MessageCode = "IdleTimeLimit";
		this._lblIdleTimeLimit.Name = "lblIdleTimeLimit";
		this._lblIdleTimeLimit.Size = new System.Drawing.Size(233, 46);
		this._lblIdleTimeLimit.TabIndex = 26;
		this._lblIdleTimeLimit.TableName = "";
		this._lblIdleTimeLimit.Text = "IdleTimeLimit";
		this._lblIdleTimeLimit.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._txtIdleTimeLimit.AllowMultipleUpdate = true;
		this._txtIdleTimeLimit.Condition = "";
		this._txtIdleTimeLimit.Conversion = null;
		this._txtIdleTimeLimit.Country = null;
		this._txtIdleTimeLimit.CountryText = null;
		this._txtIdleTimeLimit.DefaultText = null;
		this._txtIdleTimeLimit.ExtraMessageCodes = null;
		this._txtIdleTimeLimit.FieldName = "usr_IdleTimeLimit";
		this._txtIdleTimeLimit.Identifier = 0;
		this._txtIdleTimeLimit.IdentifierName = null;
		this._txtIdleTimeLimit.Location = new System.Drawing.Point(8, 236);
		this._txtIdleTimeLimit.LVLabelControl = this._lblIdleTimeLimit;
		this._txtIdleTimeLimit.LVLinkLabelControl = null;
		this._txtIdleTimeLimit.MessageCode = null;
		this._txtIdleTimeLimit.Name = "txtIdleTimeLimit";
		this._txtIdleTimeLimit.previouscolor = System.Drawing.Color.Empty;
		this._txtIdleTimeLimit.Required = false;
		this._txtIdleTimeLimit.ReverseSearch = false;
		this._txtIdleTimeLimit.SearchUOMCombo = null;
		this._txtIdleTimeLimit.SearchValue = null;
		this._txtIdleTimeLimit.SelectField = "";
		this._txtIdleTimeLimit.Size = new System.Drawing.Size(233, 20);
		this._txtIdleTimeLimit.TabIndex = 27;
		this._txtIdleTimeLimit.TableName = "V_Users";
		this._txtIdleTimeLimit.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._cboLogisticUnit.FieldName = "usr_LogisticUnitID";
		this._cboLogisticUnit.FieldValue = null;
		this._cboLogisticUnit.Fill_Method = "LogisticUnitWMS";
		this._cboLogisticUnit.Fill_Result = null;
		this._cboLogisticUnit.Location = new System.Drawing.Point(211, 99);
		this._cboLogisticUnit.MessageCode = "LogisticUnit";
		this._cboLogisticUnit.Name = "cboLogisticUnit";
		this._cboLogisticUnit.Required = false;
		this._cboLogisticUnit.ResetControls = null;
		this._cboLogisticUnit.SelectedIndex = -1;
		this._cboLogisticUnit.SelectedValue = null;
		this._cboLogisticUnit.SelectField = "";
		this._cboLogisticUnit.Size = new System.Drawing.Size(210, 38);
		this._cboLogisticUnit.TabIndex = 18;
		this._cboLogisticUnit.TableName = "V_Users";
		this._cboUserValidationType.AllowMultipleUpdate = true;
		this._cboUserValidationType.Condition = "";
		this._cboUserValidationType.DefaultValue = null;
		this._cboUserValidationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboUserValidationType.DropDownWidth = 192;
		this._cboUserValidationType.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboUserValidationType.FieldName = "usr_UserValidationType";
		this._cboUserValidationType.FieldValue = null;
		this._cboUserValidationType.Fill_AssemblyName = "";
		this._cboUserValidationType.Fill_DataChanged = null;
		this._cboUserValidationType.Fill_Form = this;
		this._cboUserValidationType.Fill_Method = "";
		this._cboUserValidationType.Fill_OnOpenOnly = false;
		this._cboUserValidationType.Fill_Parameter = null;
		this._cboUserValidationType.Fill_Result = null;
		this._cboUserValidationType.Fill_TypeName = "";
		this._cboUserValidationType.Identifier = 0;
		this._cboUserValidationType.IdentifierName = null;
		this._cboUserValidationType.Loading = false;
		this._cboUserValidationType.Location = new System.Drawing.Point(211, 73);
		this._cboUserValidationType.LVLabelControl = this._lblUserValidationType;
		this._cboUserValidationType.LVLinkLabelControl = null;
		this._cboUserValidationType.MessageCode = "0";
		this._cboUserValidationType.Name = "cboUserValidationType";
		this._cboUserValidationType.previouscolor = System.Drawing.Color.Empty;
		this._cboUserValidationType.PreviousIndex = -1;
		this._cboUserValidationType.Required = false;
		this._cboUserValidationType.ReverseSearch = false;
		this._cboUserValidationType.SearchValue = null;
		this._cboUserValidationType.SelectField = "";
		this._cboUserValidationType.ShowContnentToolTip = true;
		this._cboUserValidationType.Size = new System.Drawing.Size(210, 21);
		this._cboUserValidationType.TabIndex = 17;
		this._cboUserValidationType.TableName = "V_Users";
		this._lblUserValidationType.BackColor = System.Drawing.Color.Transparent;
		this._lblUserValidationType.ExtraMessageCodes = null;
		this._lblUserValidationType.FieldName = null;
		this._lblUserValidationType.Location = new System.Drawing.Point(211, 55);
		this._lblUserValidationType.MessageCode = "UserValidationType";
		this._lblUserValidationType.Name = "lblUserValidationType";
		this._lblUserValidationType.Size = new System.Drawing.Size(210, 18);
		this._lblUserValidationType.TabIndex = 16;
		this._lblUserValidationType.TableName = "";
		this._lblUserValidationType.Text = "User validation type";
		this._lblUserValidationType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._grpFolder.Condition = null;
		this._grpFolder.Controls.Add(this._lblRFFolder);
		this._grpFolder.Controls.Add(this._txtRFFolder);
		this._grpFolder.Controls.Add(this._txtFolder);
		this._grpFolder.Controls.Add(this._cmdBrowseRF);
		this._grpFolder.Controls.Add(this._cmdBrowse);
		this._grpFolder.Controls.Add(this._lblFolder);
		this._grpFolder.DifferentSubSelect = false;
		this._grpFolder.ExtraMessageCodes = null;
		this._grpFolder.FieldName = null;
		this._grpFolder.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._grpFolder.Identity = null;
		this._grpFolder.Location = new System.Drawing.Point(8, 331);
		this._grpFolder.MessageCode = "Folder";
		this._grpFolder.Name = "grpFolder";
		this._grpFolder.Operant = null;
		this._grpFolder.Selectfield = null;
		this._grpFolder.Size = new System.Drawing.Size(376, 108);
		this._grpFolder.TabIndex = 15;
		this._grpFolder.TableName = "";
		this._grpFolder.TabStop = false;
		this._grpFolder.Text = "Folder";
		this._lblRFFolder.ExtraMessageCodes = null;
		this._lblRFFolder.FieldName = null;
		this._lblRFFolder.Location = new System.Drawing.Point(8, 66);
		this._lblRFFolder.MessageCode = "RFFolder";
		this._lblRFFolder.Name = "lblRFFolder";
		this._lblRFFolder.Size = new System.Drawing.Size(304, 18);
		this._lblRFFolder.TabIndex = 12;
		this._lblRFFolder.TableName = "";
		this._lblRFFolder.Text = "RF Folder";
		this._lblRFFolder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtRFFolder.AllowMultipleUpdate = true;
		this._txtRFFolder.Condition = "";
		this._txtRFFolder.Conversion = null;
		this._txtRFFolder.Country = null;
		this._txtRFFolder.CountryText = null;
		this._txtRFFolder.DefaultText = null;
		this._txtRFFolder.ExtraMessageCodes = null;
		this._txtRFFolder.FieldName = "usr_RFFolder";
		this._txtRFFolder.Identifier = 0;
		this._txtRFFolder.IdentifierName = null;
		this._txtRFFolder.Location = new System.Drawing.Point(8, 84);
		this._txtRFFolder.LVLabelControl = this._lblRFFolder;
		this._txtRFFolder.LVLinkLabelControl = null;
		this._txtRFFolder.MessageCode = null;
		this._txtRFFolder.Name = "txtRFFolder";
		this._txtRFFolder.previouscolor = System.Drawing.Color.Empty;
		this._txtRFFolder.Required = false;
		this._txtRFFolder.ReverseSearch = false;
		this._txtRFFolder.SearchUOMCombo = null;
		this._txtRFFolder.SearchValue = null;
		this._txtRFFolder.SelectField = "";
		this._txtRFFolder.Size = new System.Drawing.Size(304, 20);
		this._txtRFFolder.TabIndex = 13;
		this._txtRFFolder.TableName = "V_Users";
		this._txtRFFolder.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtFolder.AllowMultipleUpdate = true;
		this._txtFolder.Condition = "";
		this._txtFolder.Conversion = null;
		this._txtFolder.Country = null;
		this._txtFolder.CountryText = null;
		this._txtFolder.DefaultText = null;
		this._txtFolder.ExtraMessageCodes = null;
		this._txtFolder.FieldName = "usr_Folder";
		this._txtFolder.Identifier = 0;
		this._txtFolder.IdentifierName = null;
		this._txtFolder.Location = new System.Drawing.Point(8, 38);
		this._txtFolder.LVLabelControl = this._lblFolder;
		this._txtFolder.LVLinkLabelControl = null;
		this._txtFolder.MessageCode = null;
		this._txtFolder.Name = "txtFolder";
		this._txtFolder.previouscolor = System.Drawing.Color.Empty;
		this._txtFolder.Required = false;
		this._txtFolder.ReverseSearch = false;
		this._txtFolder.SearchUOMCombo = null;
		this._txtFolder.SearchValue = null;
		this._txtFolder.SelectField = "";
		this._txtFolder.Size = new System.Drawing.Size(304, 20);
		this._txtFolder.TabIndex = 10;
		this._txtFolder.TableName = "V_Users";
		this._txtFolder.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblFolder.ExtraMessageCodes = null;
		this._lblFolder.FieldName = null;
		this._lblFolder.Location = new System.Drawing.Point(8, 20);
		this._lblFolder.MessageCode = "Folder";
		this._lblFolder.Name = "lblFolder";
		this._lblFolder.Size = new System.Drawing.Size(304, 18);
		this._lblFolder.TabIndex = 9;
		this._lblFolder.TableName = "";
		this._lblFolder.Text = "Folder";
		this._lblFolder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cmdBrowseRF.AllowMultipleUpdate = true;
		this._cmdBrowseRF.ExtraMessageCodes = null;
		this._cmdBrowseRF.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdBrowseRF.Image = null;
		this._cmdBrowseRF.Location = new System.Drawing.Point(320, 84);
		this._cmdBrowseRF.MessageCode = null;
		this._cmdBrowseRF.Name = "cmdBrowseRF";
		this._cmdBrowseRF.Size = new System.Drawing.Size(24, 23);
		this._cmdBrowseRF.TabIndex = 14;
		this._cmdBrowseRF.Text = "...";
		this._cmdBrowse.AllowMultipleUpdate = true;
		this._cmdBrowse.ExtraMessageCodes = null;
		this._cmdBrowse.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdBrowse.Image = null;
		this._cmdBrowse.Location = new System.Drawing.Point(320, 38);
		this._cmdBrowse.MessageCode = null;
		this._cmdBrowse.Name = "cmdBrowse";
		this._cmdBrowse.Size = new System.Drawing.Size(24, 23);
		this._cmdBrowse.TabIndex = 11;
		this._cmdBrowse.Text = "...";
		this._txtVoicePassword.AllowMultipleUpdate = true;
		this._txtVoicePassword.Condition = "";
		this._txtVoicePassword.Conversion = null;
		this._txtVoicePassword.Country = null;
		this._txtVoicePassword.CountryText = null;
		this._txtVoicePassword.DefaultText = null;
		this._txtVoicePassword.ExtraMessageCodes = null;
		this._txtVoicePassword.FieldName = "usr_VoicePassword";
		this._txtVoicePassword.Identifier = 0;
		this._txtVoicePassword.IdentifierName = null;
		this._txtVoicePassword.Location = new System.Drawing.Point(8, 74);
		this._txtVoicePassword.LVLabelControl = this._lblVoicePassword;
		this._txtVoicePassword.LVLinkLabelControl = null;
		this._txtVoicePassword.MessageCode = null;
		this._txtVoicePassword.Name = "txtVoicePassword";
		this._txtVoicePassword.PasswordChar = '*';
		this._txtVoicePassword.previouscolor = System.Drawing.Color.Empty;
		this._txtVoicePassword.Required = false;
		this._txtVoicePassword.ReverseSearch = false;
		this._txtVoicePassword.SearchUOMCombo = null;
		this._txtVoicePassword.SearchValue = null;
		this._txtVoicePassword.SelectField = "";
		this._txtVoicePassword.Size = new System.Drawing.Size(192, 20);
		this._txtVoicePassword.TabIndex = 5;
		this._txtVoicePassword.TableName = "V_Users";
		this._txtVoicePassword.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblVoicePassword.ExtraMessageCodes = null;
		this._lblVoicePassword.FieldName = null;
		this._lblVoicePassword.Location = new System.Drawing.Point(8, 56);
		this._lblVoicePassword.MessageCode = "VoicePassword";
		this._lblVoicePassword.Name = "lblVoicePassword";
		this._lblVoicePassword.Size = new System.Drawing.Size(192, 18);
		this._lblVoicePassword.TabIndex = 4;
		this._lblVoicePassword.TableName = "";
		this._lblVoicePassword.Text = "Voice Password";
		this._lblVoicePassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cboLang.AllowMultipleUpdate = true;
		this._cboLang.Condition = "";
		this._cboLang.DefaultValue = null;
		this._cboLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboLang.DropDownWidth = 192;
		this._cboLang.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboLang.FieldName = "usr_LanguageID";
		this._cboLang.FieldValue = null;
		this._cboLang.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboLang.Fill_DataChanged = null;
		this._cboLang.Fill_Form = this;
		this._cboLang.Fill_Method = "Languages";
		this._cboLang.Fill_OnOpenOnly = false;
		this._cboLang.Fill_Parameter = null;
		this._cboLang.Fill_Result = null;
		this._cboLang.Fill_TypeName = "FillCombo";
		this._cboLang.Identifier = 0;
		this._cboLang.IdentifierName = null;
		this._cboLang.Loading = false;
		this._cboLang.Location = new System.Drawing.Point(8, 162);
		this._cboLang.LVLabelControl = this._lblLanguage;
		this._cboLang.LVLinkLabelControl = null;
		this._cboLang.MessageCode = "0";
		this._cboLang.Name = "cboLang";
		this._cboLang.previouscolor = System.Drawing.Color.Empty;
		this._cboLang.PreviousIndex = -1;
		this._cboLang.Required = false;
		this._cboLang.ReverseSearch = false;
		this._cboLang.SearchValue = null;
		this._cboLang.SelectField = "";
		this._cboLang.ShowContnentToolTip = true;
		this._cboLang.Size = new System.Drawing.Size(413, 21);
		this._cboLang.TabIndex = 8;
		this._cboLang.TableName = "V_Users";
		this._lblLanguage.BackColor = System.Drawing.Color.Transparent;
		this._lblLanguage.ExtraMessageCodes = null;
		this._lblLanguage.FieldName = null;
		this._lblLanguage.Location = new System.Drawing.Point(8, 144);
		this._lblLanguage.MessageCode = "Language";
		this._lblLanguage.Name = "lblLanguage";
		this._lblLanguage.Size = new System.Drawing.Size(410, 18);
		this._lblLanguage.TabIndex = 7;
		this._lblLanguage.TableName = "";
		this._lblLanguage.Text = "Language";
		this._lblLanguage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._cboLogisticSite.FieldName = "usr_LogisticSiteID";
		this._cboLogisticSite.FieldValue = null;
		this._cboLogisticSite.Fill_Method = "LogisticSite";
		this._cboLogisticSite.Fill_Result = null;
		this._cboLogisticSite.Location = new System.Drawing.Point(8, 99);
		this._cboLogisticSite.MessageCode = "LogisticSite";
		this._cboLogisticSite.Name = "cboLogisticSite";
		this._cboLogisticSite.Required = true;
		this._cboLogisticSite.ResetControls = null;
		this._cboLogisticSite.SelectedIndex = -1;
		this._cboLogisticSite.SelectedValue = null;
		this._cboLogisticSite.SelectField = "";
		this._cboLogisticSite.Size = new System.Drawing.Size(192, 38);
		this._cboLogisticSite.TabIndex = 6;
		this._cboLogisticSite.TableName = "V_Users";
		this._lblLogin.ExtraMessageCodes = null;
		this._lblLogin.FieldName = null;
		this._lblLogin.Location = new System.Drawing.Point(8, 12);
		this._lblLogin.MessageCode = "Login";
		this._lblLogin.Name = "lblLogin";
		this._lblLogin.Size = new System.Drawing.Size(192, 19);
		this._lblLogin.TabIndex = 0;
		this._lblLogin.TableName = "";
		this._lblLogin.Text = "Login";
		this._lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtLogin.AllowMultipleUpdate = true;
		this._txtLogin.Condition = "";
		this._txtLogin.Conversion = null;
		this._txtLogin.Country = null;
		this._txtLogin.CountryText = null;
		this._txtLogin.DefaultText = null;
		this._txtLogin.ExtraMessageCodes = null;
		this._txtLogin.FieldName = "usr_Login";
		this._txtLogin.Identifier = 0;
		this._txtLogin.IdentifierName = null;
		this._txtLogin.Location = new System.Drawing.Point(8, 31);
		this._txtLogin.LVLabelControl = this._lblLogin;
		this._txtLogin.LVLinkLabelControl = null;
		this._txtLogin.MessageCode = null;
		this._txtLogin.Name = "txtLogin";
		this._txtLogin.previouscolor = System.Drawing.Color.Empty;
		this._txtLogin.Required = true;
		this._txtLogin.ReverseSearch = false;
		this._txtLogin.SearchUOMCombo = null;
		this._txtLogin.SearchValue = null;
		this._txtLogin.SelectField = "";
		this._txtLogin.Size = new System.Drawing.Size(192, 20);
		this._txtLogin.TabIndex = 1;
		this._txtLogin.TableName = "V_Users";
		this._txtLogin.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtPassword.AllowMultipleUpdate = true;
		this._txtPassword.Condition = "";
		this._txtPassword.Conversion = null;
		this._txtPassword.Country = null;
		this._txtPassword.CountryText = null;
		this._txtPassword.DefaultText = null;
		this._txtPassword.ExtraMessageCodes = null;
		this._txtPassword.FieldName = "usr_Password";
		this._txtPassword.Identifier = 0;
		this._txtPassword.IdentifierName = null;
		this._txtPassword.Location = new System.Drawing.Point(208, 31);
		this._txtPassword.LVLabelControl = this._lblPassword;
		this._txtPassword.LVLinkLabelControl = null;
		this._txtPassword.MessageCode = null;
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.PasswordChar = '*';
		this._txtPassword.previouscolor = System.Drawing.Color.Empty;
		this._txtPassword.Required = true;
		this._txtPassword.ReverseSearch = false;
		this._txtPassword.SearchUOMCombo = null;
		this._txtPassword.SearchValue = null;
		this._txtPassword.SelectField = "";
		this._txtPassword.Size = new System.Drawing.Size(168, 20);
		this._txtPassword.TabIndex = 3;
		this._txtPassword.TableName = "V_Users";
		this._txtPassword.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblPassword.ExtraMessageCodes = null;
		this._lblPassword.FieldName = null;
		this._lblPassword.Location = new System.Drawing.Point(208, 12);
		this._lblPassword.MessageCode = "Password";
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(168, 19);
		this._lblPassword.TabIndex = 2;
		this._lblPassword.TableName = "";
		this._lblPassword.Text = "Password";
		this._lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._pnlPerson.BackColor = System.Drawing.SystemColors.Info;
		this._pnlPerson.Controls.Add(this._txtDC);
		this._pnlPerson.Controls.Add(this._txtName);
		this._pnlPerson.Controls.Add(this._lnkPerson);
		this._pnlPerson.Controls.Add(this._txtCode);
		this._pnlPerson.Controls.Add(this._lblCode);
		this._pnlPerson.Dock = System.Windows.Forms.DockStyle.Top;
		this._pnlPerson.ExtraMessageCodes = null;
		this._pnlPerson.Location = new System.Drawing.Point(0, 0);
		this._pnlPerson.Name = "pnlPerson";
		this._pnlPerson.Size = new System.Drawing.Size(486, 55);
		this._pnlPerson.TabIndex = 0;
		this._txtDC.AllowMultipleUpdate = true;
		this._txtDC.Condition = "";
		this._txtDC.Conversion = null;
		this._txtDC.Country = null;
		this._txtDC.CountryText = null;
		this._txtDC.DefaultText = null;
		this._txtDC.ExtraMessageCodes = null;
		this._txtDC.FieldName = "usr_DomainID";
		this._txtDC.Identifier = 0;
		this._txtDC.IdentifierName = null;
		this._txtDC.Location = new System.Drawing.Point(456, 18);
		this._txtDC.LVLabelControl = null;
		this._txtDC.LVLinkLabelControl = null;
		this._txtDC.MessageCode = null;
		this._txtDC.Name = "txtDC";
		this._txtDC.previouscolor = System.Drawing.Color.Empty;
		this._txtDC.Required = false;
		this._txtDC.ReverseSearch = false;
		this._txtDC.SearchUOMCombo = null;
		this._txtDC.SearchValue = null;
		this._txtDC.SelectField = "";
		this._txtDC.Size = new System.Drawing.Size(16, 20);
		this._txtDC.TabIndex = 4;
		this._txtDC.TableName = "V_Users";
		this._txtDC.Text = "txtDC";
		this._txtDC.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtDC.Visible = false;
		this._txtName.AllowMultipleUpdate = true;
		this._txtName.Condition = "";
		this._txtName.Conversion = null;
		this._txtName.Country = null;
		this._txtName.CountryText = null;
		this._txtName.DefaultText = null;
		this._txtName.ExtraMessageCodes = null;
		this._txtName.FieldName = "usr_Name";
		this._txtName.Identifier = 0;
		this._txtName.IdentifierName = null;
		this._txtName.Location = new System.Drawing.Point(176, 18);
		this._txtName.LVLabelControl = null;
		this._txtName.LVLinkLabelControl = this._lnkPerson;
		this._txtName.MessageCode = null;
		this._txtName.Name = "txtName";
		this._txtName.previouscolor = System.Drawing.Color.Empty;
		this._txtName.Required = true;
		this._txtName.ReverseSearch = false;
		this._txtName.SearchUOMCombo = null;
		this._txtName.SearchValue = null;
		this._txtName.SelectField = "";
		this._txtName.Size = new System.Drawing.Size(268, 20);
		this._txtName.TabIndex = 3;
		this._txtName.TableName = "V_Users";
		this._txtName.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lnkPerson.ExtraMessageCodes = null;
		this._lnkPerson.FieldName = null;
		this._lnkPerson.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._lnkPerson.Info_AssemblyName = null;
		this._lnkPerson.Info_ConstructParam = null;
		this._lnkPerson.Info_ConstructParamObject = null;
		this._lnkPerson.Info_DataCombo = null;
		this._lnkPerson.Info_DataComboMultiple = null;
		this._lnkPerson.Info_FormName = null;
		this._lnkPerson.Info_FormNameSearch = null;
		this._lnkPerson.Info_MainForm = null;
		this._lnkPerson.LinkColor = System.Drawing.Color.FromArgb(0, 0, 192);
		this._lnkPerson.Location = new System.Drawing.Point(176, 1);
		this._lnkPerson.ManualLink = false;
		this._lnkPerson.MessageCode = "Person";
		this._lnkPerson.Name = "lnkPerson";
		this._lnkPerson.Size = new System.Drawing.Size(260, 19);
		this._lnkPerson.TabIndex = 2;
		this._lnkPerson.TableName = "";
		this._lnkPerson.Text = "Person";
		this._txtCode.AllowMultipleUpdate = true;
		this._txtCode.Condition = "";
		this._txtCode.Conversion = null;
		this._txtCode.Country = null;
		this._txtCode.CountryText = null;
		this._txtCode.DefaultText = null;
		this._txtCode.ExtraMessageCodes = null;
		this._txtCode.FieldName = "usr_Code";
		this._txtCode.Identifier = 0;
		this._txtCode.IdentifierName = null;
		this._txtCode.Location = new System.Drawing.Point(20, 18);
		this._txtCode.LVLabelControl = this._lblCode;
		this._txtCode.LVLinkLabelControl = null;
		this._txtCode.MessageCode = null;
		this._txtCode.Name = "txtCode";
		this._txtCode.previouscolor = System.Drawing.Color.Empty;
		this._txtCode.Required = true;
		this._txtCode.ReverseSearch = false;
		this._txtCode.SearchUOMCombo = null;
		this._txtCode.SearchValue = null;
		this._txtCode.SelectField = "";
		this._txtCode.Size = new System.Drawing.Size(150, 20);
		this._txtCode.TabIndex = 1;
		this._txtCode.TableName = "V_Users";
		this._txtCode.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblCode.ExtraMessageCodes = null;
		this._lblCode.FieldName = null;
		this._lblCode.Location = new System.Drawing.Point(20, 1);
		this._lblCode.MessageCode = "Code";
		this._lblCode.Name = "lblCode";
		this._lblCode.Size = new System.Drawing.Size(150, 19);
		this._lblCode.TabIndex = 0;
		this._lblCode.TableName = "";
		this._lblCode.Text = "Code";
		this._lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._pgMemberOf.Controls.Add(this._btnRemove);
		this._pgMemberOf.Controls.Add(this._btnAdd);
		this._pgMemberOf.Controls.Add(this._lvGroups);
		this._pgMemberOf.Location = new System.Drawing.Point(4, 22);
		this._pgMemberOf.Name = "pgMemberOf";
		this._pgMemberOf.Size = new System.Drawing.Size(486, 500);
		this._pgMemberOf.TabIndex = 1;
		this._pgMemberOf.Tag = "Member Of";
		this._pgMemberOf.Text = "Member Of";
		this._pgMemberOf.UseVisualStyleBackColor = true;
		this._tbrMain.BackColor = System.Drawing.Color.Transparent;
		this._tbrMain.ExtraMessageCodes = null;
		this._tbrMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this._tbrMain.Location = new System.Drawing.Point(5, 0);
		this._tbrMain.Name = "tbrMain";
		this._tbrMain.Size = new System.Drawing.Size(494, 25);
		this._tbrMain.TabIndex = 0;
		this._tabGeneral.Controls.Add(this._pgGeneral);
		this._tabGeneral.Controls.Add(this._pgCustom);
		this._tabGeneral.Controls.Add(this._pgFavorites);
		this._tabGeneral.Controls.Add(this._pgLogisticSites);
		this._tabGeneral.Controls.Add(this._pgMemberOf);
		this._tabGeneral.Controls.Add(this._pgDepositors);
		this._tabGeneral.Controls.Add(this._pgVoiceOperations);
		this._tabGeneral.Controls.Add(this._pgDashboards);
		this._tabGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
		this._tabGeneral.ExtraMessageCodes = null;
		this._tabGeneral.Location = new System.Drawing.Point(5, 25);
		this._tabGeneral.Multiline = true;
		this._tabGeneral.Name = "tabGeneral";
		this._tabGeneral.SelectedIndex = 0;
		this._tabGeneral.Size = new System.Drawing.Size(494, 526);
		this._tabGeneral.TabIndex = 1;
		this._pgCustom.Controls.Add(this._panelFillUserQueries);
		this._pgCustom.Controls.Add(this._panelUserQueriesTop);
		this._pgCustom.Location = new System.Drawing.Point(4, 22);
		this._pgCustom.Name = "pgCustom";
		this._pgCustom.Size = new System.Drawing.Size(486, 500);
		this._pgCustom.TabIndex = 6;
		this._pgCustom.Tag = "Form";
		this._pgCustom.Text = "Form";
		this._pgCustom.UseVisualStyleBackColor = true;
		this._panelFillUserQueries.Controls.Add(this._Splitter1);
		this._panelFillUserQueries.Controls.Add(this._panelFormFill);
		this._panelFillUserQueries.Controls.Add(this._panelFormTop);
		this._panelFillUserQueries.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelFillUserQueries.ExtraMessageCodes = null;
		this._panelFillUserQueries.Location = new System.Drawing.Point(0, 138);
		this._panelFillUserQueries.Name = "panelFillUserQueries";
		this._panelFillUserQueries.Size = new System.Drawing.Size(486, 362);
		this._panelFillUserQueries.TabIndex = 5;
		this._Splitter1.Dock = System.Windows.Forms.DockStyle.Top;
		this._Splitter1.Location = new System.Drawing.Point(0, 148);
		this._Splitter1.Name = "Splitter1";
		this._Splitter1.Size = new System.Drawing.Size(486, 3);
		this._Splitter1.TabIndex = 11;
		this._Splitter1.TabStop = false;
		this._panelFormFill.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this._panelFormFill.Controls.Add(this._lvCustomizeListView);
		this._panelFormFill.Controls.Add(this._lblCustomizeListView);
		this._panelFormFill.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelFormFill.ExtraMessageCodes = null;
		this._panelFormFill.Location = new System.Drawing.Point(0, 148);
		this._panelFormFill.Name = "panelFormFill";
		this._panelFormFill.Size = new System.Drawing.Size(486, 214);
		this._panelFormFill.TabIndex = 10;
		this._lvCustomizeListView.AllowEdit = true;
		this._lvCustomizeListView.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvCustomizeListView.ExtraMessageCodes = new string[12]
		{
			"Search", "OK", "Cancel", "Field", "Edit", "Delete", "reset", "Refresh", "Add", "Value",
			"SelectAll", "GroupBy"
		};
		this._lvCustomizeListView.HideSelection = false;
		this._lvCustomizeListView.ItemInit = null;
		this._lvCustomizeListView.Location = new System.Drawing.Point(0, 28);
		this._lvCustomizeListView.ManualSorting = false;
		this._lvCustomizeListView.Name = "lvCustomizeListView";
		this._lvCustomizeListView.ParentForm = null;
		this._lvCustomizeListView.SelectionInProgress = false;
		this._lvCustomizeListView.ShowAdd = true;
		this._lvCustomizeListView.ShowCustomizeListView = false;
		this._lvCustomizeListView.ShowDelete = false;
		this._lvCustomizeListView.ShowEdit = false;
		this._lvCustomizeListView.ShowReset = false;
		this._lvCustomizeListView.ShowSearch = false;
		this._lvCustomizeListView.ShowSelectAll = true;
		this._lvCustomizeListView.Size = new System.Drawing.Size(482, 182);
		this._lvCustomizeListView.TabIndex = 5;
		this._lvCustomizeListView.UseCompatibleStateImageBehavior = false;
		this._lblCustomizeListView.Dock = System.Windows.Forms.DockStyle.Top;
		this._lblCustomizeListView.ExtraMessageCodes = null;
		this._lblCustomizeListView.FieldName = null;
		this._lblCustomizeListView.Location = new System.Drawing.Point(0, 0);
		this._lblCustomizeListView.MessageCode = "CustomizeListView";
		this._lblCustomizeListView.Name = "lblCustomizeListView";
		this._lblCustomizeListView.Size = new System.Drawing.Size(482, 28);
		this._lblCustomizeListView.TabIndex = 8;
		this._lblCustomizeListView.TableName = "";
		this._lblCustomizeListView.Text = "CustomizeListView";
		this._lblCustomizeListView.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._panelFormTop.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this._panelFormTop.Controls.Add(this._lvUserQueries);
		this._panelFormTop.Controls.Add(this._lblUserQuery);
		this._panelFormTop.Dock = System.Windows.Forms.DockStyle.Top;
		this._panelFormTop.ExtraMessageCodes = null;
		this._panelFormTop.Location = new System.Drawing.Point(0, 0);
		this._panelFormTop.Name = "panelFormTop";
		this._panelFormTop.Size = new System.Drawing.Size(486, 148);
		this._panelFormTop.TabIndex = 9;
		this._lvUserQueries.AllowEdit = true;
		this._lvUserQueries.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvUserQueries.ExtraMessageCodes = new string[12]
		{
			"Search", "OK", "Cancel", "Field", "Edit", "Delete", "reset", "Refresh", "Add", "Value",
			"SelectAll", "GroupBy"
		};
		this._lvUserQueries.HideSelection = false;
		this._lvUserQueries.ItemInit = null;
		this._lvUserQueries.Location = new System.Drawing.Point(0, 18);
		this._lvUserQueries.ManualSorting = false;
		this._lvUserQueries.Name = "lvUserQueries";
		this._lvUserQueries.ParentForm = null;
		this._lvUserQueries.SelectionInProgress = false;
		this._lvUserQueries.ShowAdd = true;
		this._lvUserQueries.ShowCustomizeListView = true;
		this._lvUserQueries.ShowDelete = true;
		this._lvUserQueries.ShowEdit = true;
		this._lvUserQueries.ShowReset = true;
		this._lvUserQueries.ShowSearch = true;
		this._lvUserQueries.ShowSelectAll = true;
		this._lvUserQueries.Size = new System.Drawing.Size(482, 126);
		this._lvUserQueries.TabIndex = 4;
		this._lvUserQueries.UseCompatibleStateImageBehavior = false;
		this._lblUserQuery.Dock = System.Windows.Forms.DockStyle.Top;
		this._lblUserQuery.ExtraMessageCodes = null;
		this._lblUserQuery.FieldName = null;
		this._lblUserQuery.Location = new System.Drawing.Point(0, 0);
		this._lblUserQuery.MessageCode = "Queries";
		this._lblUserQuery.Name = "lblUserQuery";
		this._lblUserQuery.Size = new System.Drawing.Size(482, 18);
		this._lblUserQuery.TabIndex = 7;
		this._lblUserQuery.TableName = "";
		this._lblUserQuery.Text = "Queries";
		this._panelUserQueriesTop.Controls.Add(this._lblFormFolder);
		this._panelUserQueriesTop.Controls.Add(this._txtFormFolder);
		this._panelUserQueriesTop.Controls.Add(this._cmdBrowseForm);
		this._panelUserQueriesTop.Controls.Add(this._chkAllowFormModification);
		this._panelUserQueriesTop.Controls.Add(this._cboCopyUserQueries);
		this._panelUserQueriesTop.Dock = System.Windows.Forms.DockStyle.Top;
		this._panelUserQueriesTop.ExtraMessageCodes = null;
		this._panelUserQueriesTop.Location = new System.Drawing.Point(0, 0);
		this._panelUserQueriesTop.Name = "panelUserQueriesTop";
		this._panelUserQueriesTop.Size = new System.Drawing.Size(486, 138);
		this._panelUserQueriesTop.TabIndex = 3;
		this._lblFormFolder.ExtraMessageCodes = null;
		this._lblFormFolder.FieldName = null;
		this._lblFormFolder.Location = new System.Drawing.Point(8, 37);
		this._lblFormFolder.MessageCode = "FormFolder";
		this._lblFormFolder.Name = "lblFormFolder";
		this._lblFormFolder.Size = new System.Drawing.Size(304, 18);
		this._lblFormFolder.TabIndex = 18;
		this._lblFormFolder.TableName = "";
		this._lblFormFolder.Text = "Form Folder";
		this._lblFormFolder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtFormFolder.AllowMultipleUpdate = true;
		this._txtFormFolder.Condition = "";
		this._txtFormFolder.Conversion = null;
		this._txtFormFolder.Country = null;
		this._txtFormFolder.CountryText = null;
		this._txtFormFolder.DefaultText = null;
		this._txtFormFolder.ExtraMessageCodes = null;
		this._txtFormFolder.FieldName = "usr_FormFolder";
		this._txtFormFolder.Identifier = 0;
		this._txtFormFolder.IdentifierName = null;
		this._txtFormFolder.Location = new System.Drawing.Point(8, 55);
		this._txtFormFolder.LVLabelControl = this._lblFormFolder;
		this._txtFormFolder.LVLinkLabelControl = null;
		this._txtFormFolder.MessageCode = null;
		this._txtFormFolder.Name = "txtFormFolder";
		this._txtFormFolder.previouscolor = System.Drawing.Color.Empty;
		this._txtFormFolder.Required = false;
		this._txtFormFolder.ReverseSearch = false;
		this._txtFormFolder.SearchUOMCombo = null;
		this._txtFormFolder.SearchValue = null;
		this._txtFormFolder.SelectField = "";
		this._txtFormFolder.Size = new System.Drawing.Size(304, 20);
		this._txtFormFolder.TabIndex = 19;
		this._txtFormFolder.TableName = "V_Users";
		this._txtFormFolder.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._cmdBrowseForm.AllowMultipleUpdate = true;
		this._cmdBrowseForm.ExtraMessageCodes = null;
		this._cmdBrowseForm.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdBrowseForm.Image = null;
		this._cmdBrowseForm.Location = new System.Drawing.Point(320, 55);
		this._cmdBrowseForm.MessageCode = null;
		this._cmdBrowseForm.Name = "cmdBrowseForm";
		this._cmdBrowseForm.Size = new System.Drawing.Size(24, 23);
		this._cmdBrowseForm.TabIndex = 20;
		this._cmdBrowseForm.Text = "...";
		this._chkAllowFormModification.AllowMultipleUpdate = true;
		this._chkAllowFormModification.Condition = "";
		this._chkAllowFormModification.ExtraMessageCodes = null;
		this._chkAllowFormModification.FieldName = "usr_AllowFormModificationLED";
		this._chkAllowFormModification.FieldValue = null;
		this._chkAllowFormModification.Identifier = 0;
		this._chkAllowFormModification.IdentifierName = null;
		this._chkAllowFormModification.Location = new System.Drawing.Point(8, 9);
		this._chkAllowFormModification.MessageCode = "LED_AllowFormModification";
		this._chkAllowFormModification.Name = "chkAllowFormModification";
		this._chkAllowFormModification.SelectField = "";
		this._chkAllowFormModification.Size = new System.Drawing.Size(464, 19);
		this._chkAllowFormModification.TabIndex = 17;
		this._chkAllowFormModification.TableName = "V_Users";
		this._chkAllowFormModification.Text = "LED_AllowFormModification";
		this._cboCopyUserQueries.FieldName = "";
		this._cboCopyUserQueries.FieldValue = null;
		this._cboCopyUserQueries.Location = new System.Drawing.Point(8, 83);
		this._cboCopyUserQueries.MessageCode = "Copy";
		this._cboCopyUserQueries.Name = "cboCopyUserQueries";
		this._cboCopyUserQueries.Required = false;
		this._cboCopyUserQueries.SelectedIndex = -1;
		this._cboCopyUserQueries.SelectedValue = null;
		this._cboCopyUserQueries.SelectField = "";
		this._cboCopyUserQueries.Size = new System.Drawing.Size(336, 46);
		this._cboCopyUserQueries.TabIndex = 0;
		this._cboCopyUserQueries.TableName = "";
		this._pgFavorites.Controls.Add(this._pnlUserFavorites);
		this._pgFavorites.Controls.Add(this._panelFavTop);
		this._pgFavorites.Location = new System.Drawing.Point(4, 22);
		this._pgFavorites.Name = "pgFavorites";
		this._pgFavorites.Padding = new System.Windows.Forms.Padding(5);
		this._pgFavorites.Size = new System.Drawing.Size(486, 500);
		this._pgFavorites.TabIndex = 2;
		this._pgFavorites.Tag = "Favorites";
		this._pgFavorites.Text = "Favorites";
		this._pgFavorites.UseVisualStyleBackColor = true;
		this._panelFavTop.Controls.Add(this._cboCopyUser);
		this._panelFavTop.Dock = System.Windows.Forms.DockStyle.Top;
		this._panelFavTop.ExtraMessageCodes = null;
		this._panelFavTop.Location = new System.Drawing.Point(5, 5);
		this._panelFavTop.Name = "panelFavTop";
		this._panelFavTop.Size = new System.Drawing.Size(476, 68);
		this._panelFavTop.TabIndex = 2;
		this._cboCopyUser.FieldName = "";
		this._cboCopyUser.FieldValue = null;
		this._cboCopyUser.Location = new System.Drawing.Point(8, 9);
		this._cboCopyUser.MessageCode = "Copy";
		this._cboCopyUser.Name = "cboCopyUser";
		this._cboCopyUser.Required = false;
		this._cboCopyUser.SelectedIndex = -1;
		this._cboCopyUser.SelectedValue = null;
		this._cboCopyUser.SelectField = "";
		this._cboCopyUser.Size = new System.Drawing.Size(264, 46);
		this._cboCopyUser.TabIndex = 0;
		this._cboCopyUser.TableName = "";
		this._pgLogisticSites.Controls.Add(this._grpLogisticSites);
		this._pgLogisticSites.Controls.Add(this._chkAllLS);
		this._pgLogisticSites.Location = new System.Drawing.Point(4, 22);
		this._pgLogisticSites.Name = "pgLogisticSites";
		this._pgLogisticSites.Size = new System.Drawing.Size(486, 500);
		this._pgLogisticSites.TabIndex = 4;
		this._pgLogisticSites.Tag = "LogisticSites";
		this._pgLogisticSites.Text = "LogisticSites";
		this._pgLogisticSites.UseVisualStyleBackColor = true;
		this._grpLogisticSites.Condition = null;
		this._grpLogisticSites.Controls.Add(this._grdLogisticSites);
		this._grpLogisticSites.DifferentSubSelect = false;
		this._grpLogisticSites.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grpLogisticSites.ExtraMessageCodes = null;
		this._grpLogisticSites.FieldName = null;
		this._grpLogisticSites.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._grpLogisticSites.Identity = null;
		this._grpLogisticSites.Location = new System.Drawing.Point(0, 28);
		this._grpLogisticSites.MessageCode = "LogisticSites";
		this._grpLogisticSites.Name = "grpLogisticSites";
		this._grpLogisticSites.Operant = null;
		this._grpLogisticSites.Selectfield = null;
		this._grpLogisticSites.Size = new System.Drawing.Size(486, 472);
		this._grpLogisticSites.TabIndex = 1;
		this._grpLogisticSites.TableName = "";
		this._grpLogisticSites.TabStop = false;
		this._grpLogisticSites.Text = "LogisticSites";
		this._grdLogisticSites.CanChangeCellFormat = false;
		this._grdLogisticSites.CaptionVisible = false;
		this._grdLogisticSites.ColumnInfosDisplay = null;
		this._grdLogisticSites.CustomColumnsHeaders = false;
		this._grdLogisticSites.CustomRowsInHeader = 2;
		this._grdLogisticSites.DataMember = "";
		this._grdLogisticSites.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grdLogisticSites.ExtraMessageCodes = new string[7] { "Search", "OK", "Cancel", "Field", "RPT_Card", "Value", "SequenceNumber" };
		this._grdLogisticSites.HeaderForeColor = System.Drawing.SystemColors.ControlText;
		this._grdLogisticSites.Identifier = 0;
		this._grdLogisticSites.IdentifierName = null;
		this._grdLogisticSites.Location = new System.Drawing.Point(3, 18);
		this._grdLogisticSites.MasterSeachFieldName = null;
		this._grdLogisticSites.Name = "grdLogisticSites";
		this._grdLogisticSites.Required = false;
		this._grdLogisticSites.ShowFixedColumn = false;
		this._grdLogisticSites.Size = new System.Drawing.Size(480, 451);
		this._grdLogisticSites.TabIndex = 0;
		this._grdLogisticSites.UniqueValues = null;
		this._grdLogisticSites.UniqueViolationField = null;
		this._grdLogisticSites.UniqueViolationMessage = null;
		this._grdLogisticSites.UniqueViolationMessageCode = null;
		this._chkAllLS.AllowMultipleUpdate = true;
		this._chkAllLS.Condition = "";
		this._chkAllLS.Dock = System.Windows.Forms.DockStyle.Top;
		this._chkAllLS.ExtraMessageCodes = null;
		this._chkAllLS.FieldName = "usr_AllLSLed";
		this._chkAllLS.FieldValue = null;
		this._chkAllLS.Identifier = 0;
		this._chkAllLS.IdentifierName = null;
		this._chkAllLS.Location = new System.Drawing.Point(0, 0);
		this._chkAllLS.MessageCode = "LED_AllLS";
		this._chkAllLS.Name = "chkAllLS";
		this._chkAllLS.SelectField = "";
		this._chkAllLS.Size = new System.Drawing.Size(486, 28);
		this._chkAllLS.TabIndex = 0;
		this._chkAllLS.TableName = "V_Users";
		this._chkAllLS.Text = "AllLS";
		this._pgDepositors.Controls.Add(this._grpDepositors);
		this._pgDepositors.Controls.Add(this._chkAllDepositors);
		this._pgDepositors.Location = new System.Drawing.Point(4, 22);
		this._pgDepositors.Name = "pgDepositors";
		this._pgDepositors.Size = new System.Drawing.Size(486, 500);
		this._pgDepositors.TabIndex = 3;
		this._pgDepositors.Tag = "Depositors";
		this._pgDepositors.Text = "Depositors";
		this._pgDepositors.UseVisualStyleBackColor = true;
		this._grpDepositors.Condition = null;
		this._grpDepositors.Controls.Add(this._grdUserDepositors);
		this._grpDepositors.DifferentSubSelect = false;
		this._grpDepositors.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grpDepositors.ExtraMessageCodes = null;
		this._grpDepositors.FieldName = null;
		this._grpDepositors.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._grpDepositors.Identity = null;
		this._grpDepositors.Location = new System.Drawing.Point(0, 28);
		this._grpDepositors.MessageCode = "Depositors";
		this._grpDepositors.Name = "grpDepositors";
		this._grpDepositors.Operant = null;
		this._grpDepositors.Selectfield = null;
		this._grpDepositors.Size = new System.Drawing.Size(486, 472);
		this._grpDepositors.TabIndex = 1;
		this._grpDepositors.TableName = "";
		this._grpDepositors.TabStop = false;
		this._grpDepositors.Text = "Depositors";
		this._grdUserDepositors.CanChangeCellFormat = false;
		this._grdUserDepositors.CaptionVisible = false;
		this._grdUserDepositors.ColumnInfosDisplay = null;
		this._grdUserDepositors.CustomColumnsHeaders = false;
		this._grdUserDepositors.CustomRowsInHeader = 2;
		this._grdUserDepositors.DataMember = "";
		this._grdUserDepositors.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grdUserDepositors.ExtraMessageCodes = new string[7] { "Search", "OK", "Cancel", "Field", "RPT_Card", "Value", "SequenceNumber" };
		this._grdUserDepositors.HeaderForeColor = System.Drawing.SystemColors.ControlText;
		this._grdUserDepositors.Identifier = 0;
		this._grdUserDepositors.IdentifierName = null;
		this._grdUserDepositors.Location = new System.Drawing.Point(3, 18);
		this._grdUserDepositors.MasterSeachFieldName = null;
		this._grdUserDepositors.Name = "grdUserDepositors";
		this._grdUserDepositors.Required = false;
		this._grdUserDepositors.ShowFixedColumn = false;
		this._grdUserDepositors.Size = new System.Drawing.Size(480, 451);
		this._grdUserDepositors.TabIndex = 0;
		this._grdUserDepositors.UniqueValues = null;
		this._grdUserDepositors.UniqueViolationField = null;
		this._grdUserDepositors.UniqueViolationMessage = null;
		this._grdUserDepositors.UniqueViolationMessageCode = null;
		this._chkAllDepositors.AllowMultipleUpdate = true;
		this._chkAllDepositors.Condition = "";
		this._chkAllDepositors.Dock = System.Windows.Forms.DockStyle.Top;
		this._chkAllDepositors.ExtraMessageCodes = null;
		this._chkAllDepositors.FieldName = "usr_AllDepositorsLed";
		this._chkAllDepositors.FieldValue = null;
		this._chkAllDepositors.Identifier = 0;
		this._chkAllDepositors.IdentifierName = null;
		this._chkAllDepositors.Location = new System.Drawing.Point(0, 0);
		this._chkAllDepositors.MessageCode = "LED_AllDepositors";
		this._chkAllDepositors.Name = "chkAllDepositors";
		this._chkAllDepositors.SelectField = "";
		this._chkAllDepositors.Size = new System.Drawing.Size(486, 28);
		this._chkAllDepositors.TabIndex = 0;
		this._chkAllDepositors.TableName = "V_Users";
		this._chkAllDepositors.Text = "AllDepositors";
		this._pgVoiceOperations.Controls.Add(this._pnlVoiceProfiles);
		this._pgVoiceOperations.Controls.Add(this._pnlVoiceVersion);
		this._pgVoiceOperations.Location = new System.Drawing.Point(4, 40);
		this._pgVoiceOperations.Name = "pgVoiceOperations";
		this._pgVoiceOperations.Padding = new System.Windows.Forms.Padding(5);
		this._pgVoiceOperations.Size = new System.Drawing.Size(486, 482);
		this._pgVoiceOperations.TabIndex = 5;
		this._pgVoiceOperations.Text = "VoiceOperations";
		this._pgVoiceOperations.UseVisualStyleBackColor = true;
		this._pnlVoiceProfiles.Controls.Add(this._grdVoiceProfiles);
		this._pnlVoiceProfiles.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlVoiceProfiles.ExtraMessageCodes = null;
		this._pnlVoiceProfiles.Location = new System.Drawing.Point(5, 64);
		this._pnlVoiceProfiles.Name = "pnlVoiceProfiles";
		this._pnlVoiceProfiles.Size = new System.Drawing.Size(476, 413);
		this._pnlVoiceProfiles.TabIndex = 4;
		this._grdVoiceProfiles.CanChangeCellFormat = false;
		this._grdVoiceProfiles.ColumnInfosDisplay = null;
		this._grdVoiceProfiles.CustomColumnsHeaders = false;
		this._grdVoiceProfiles.CustomRowsInHeader = 2;
		this._grdVoiceProfiles.DataMember = "";
		this._grdVoiceProfiles.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grdVoiceProfiles.ExtraMessageCodes = new string[7] { "Search", "OK", "Cancel", "Field", "RPT_Card", "Value", "SequenceNumber" };
		this._grdVoiceProfiles.HeaderForeColor = System.Drawing.SystemColors.ControlText;
		this._grdVoiceProfiles.Identifier = 0;
		this._grdVoiceProfiles.IdentifierName = null;
		this._grdVoiceProfiles.Location = new System.Drawing.Point(0, 0);
		this._grdVoiceProfiles.MasterSeachFieldName = null;
		this._grdVoiceProfiles.Name = "grdVoiceProfiles";
		this._grdVoiceProfiles.Required = false;
		this._grdVoiceProfiles.ShowFixedColumn = false;
		this._grdVoiceProfiles.Size = new System.Drawing.Size(476, 413);
		this._grdVoiceProfiles.TabIndex = 1;
		this._grdVoiceProfiles.UniqueValues = null;
		this._grdVoiceProfiles.UniqueViolationField = null;
		this._grdVoiceProfiles.UniqueViolationMessage = null;
		this._grdVoiceProfiles.UniqueViolationMessageCode = null;
		this._pnlVoiceVersion.Controls.Add(this._chkAllVProfiles);
		this._pnlVoiceVersion.Controls.Add(this._lblVoiceProfileVersion);
		this._pnlVoiceVersion.Controls.Add(this._cbVoiceProfileVersion);
		this._pnlVoiceVersion.Dock = System.Windows.Forms.DockStyle.Top;
		this._pnlVoiceVersion.ExtraMessageCodes = null;
		this._pnlVoiceVersion.Location = new System.Drawing.Point(5, 5);
		this._pnlVoiceVersion.Name = "pnlVoiceVersion";
		this._pnlVoiceVersion.Size = new System.Drawing.Size(476, 59);
		this._pnlVoiceVersion.TabIndex = 3;
		this._chkAllVProfiles.AllowMultipleUpdate = true;
		this._chkAllVProfiles.Condition = "";
		this._chkAllVProfiles.ExtraMessageCodes = null;
		this._chkAllVProfiles.FieldName = "usr_AllVProfilesLED";
		this._chkAllVProfiles.FieldValue = null;
		this._chkAllVProfiles.Identifier = 0;
		this._chkAllVProfiles.IdentifierName = null;
		this._chkAllVProfiles.Location = new System.Drawing.Point(8, 28);
		this._chkAllVProfiles.MessageCode = "LED_AllVProfiles";
		this._chkAllVProfiles.Name = "chkAllVProfiles";
		this._chkAllVProfiles.SelectField = "";
		this._chkAllVProfiles.Size = new System.Drawing.Size(216, 27);
		this._chkAllVProfiles.TabIndex = 3;
		this._chkAllVProfiles.TableName = "V_Users";
		this._chkAllVProfiles.Text = "AllVoiceProfiles";
		this._lblVoiceProfileVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lblVoiceProfileVersion.ExtraMessageCodes = null;
		this._lblVoiceProfileVersion.FieldName = null;
		this._lblVoiceProfileVersion.Location = new System.Drawing.Point(232, 9);
		this._lblVoiceProfileVersion.MessageCode = "VoiceProfileVersion";
		this._lblVoiceProfileVersion.Name = "lblVoiceProfileVersion";
		this._lblVoiceProfileVersion.Size = new System.Drawing.Size(240, 19);
		this._lblVoiceProfileVersion.TabIndex = 2;
		this._lblVoiceProfileVersion.TableName = "";
		this._lblVoiceProfileVersion.Text = "VoiceProfileVersion";
		this._cbVoiceProfileVersion.AllowMultipleUpdate = true;
		this._cbVoiceProfileVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._cbVoiceProfileVersion.Condition = "";
		this._cbVoiceProfileVersion.DefaultValue = null;
		this._cbVoiceProfileVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbVoiceProfileVersion.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cbVoiceProfileVersion.FieldName = "usr_VoiceProfileVersionID";
		this._cbVoiceProfileVersion.FieldValue = "VoiceProfileVersion";
		this._cbVoiceProfileVersion.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cbVoiceProfileVersion.Fill_DataChanged = null;
		this._cbVoiceProfileVersion.Fill_Form = null;
		this._cbVoiceProfileVersion.Fill_Method = null;
		this._cbVoiceProfileVersion.Fill_OnOpenOnly = false;
		this._cbVoiceProfileVersion.Fill_Parameter = null;
		this._cbVoiceProfileVersion.Fill_Result = null;
		this._cbVoiceProfileVersion.Fill_TypeName = "FillCombo";
		this._cbVoiceProfileVersion.Identifier = 0;
		this._cbVoiceProfileVersion.IdentifierName = null;
		this._cbVoiceProfileVersion.Loading = false;
		this._cbVoiceProfileVersion.Location = new System.Drawing.Point(232, 28);
		this._cbVoiceProfileVersion.LVLabelControl = this._lblVoiceProfileVersion;
		this._cbVoiceProfileVersion.LVLinkLabelControl = null;
		this._cbVoiceProfileVersion.MessageCode = null;
		this._cbVoiceProfileVersion.Name = "cbVoiceProfileVersion";
		this._cbVoiceProfileVersion.previouscolor = System.Drawing.Color.Empty;
		this._cbVoiceProfileVersion.PreviousIndex = -1;
		this._cbVoiceProfileVersion.Required = false;
		this._cbVoiceProfileVersion.ReverseSearch = false;
		this._cbVoiceProfileVersion.SearchValue = null;
		this._cbVoiceProfileVersion.SelectField = "";
		this._cbVoiceProfileVersion.ShowContnentToolTip = true;
		this._cbVoiceProfileVersion.Size = new System.Drawing.Size(240, 21);
		this._cbVoiceProfileVersion.TabIndex = 0;
		this._cbVoiceProfileVersion.TableName = "V_Users";
		this._pgDashboards.Controls.Add(this._grbDashboard);
		this._pgDashboards.Controls.Add(this._chkAllDashboard);
		this._pgDashboards.Location = new System.Drawing.Point(4, 40);
		this._pgDashboards.Name = "pgDashboards";
		this._pgDashboards.Size = new System.Drawing.Size(486, 482);
		this._pgDashboards.TabIndex = 7;
		this._pgDashboards.Tag = "Dashboard";
		this._pgDashboards.Text = "Dashboard";
		this._pgDashboards.UseVisualStyleBackColor = true;
		this._grbDashboard.Condition = null;
		this._grbDashboard.Controls.Add(this._grdDashboards);
		this._grbDashboard.DifferentSubSelect = false;
		this._grbDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grbDashboard.ExtraMessageCodes = null;
		this._grbDashboard.FieldName = null;
		this._grbDashboard.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._grbDashboard.Identity = null;
		this._grbDashboard.Location = new System.Drawing.Point(0, 28);
		this._grbDashboard.MessageCode = "Dashboard";
		this._grbDashboard.Name = "grbDashboard";
		this._grbDashboard.Operant = null;
		this._grbDashboard.Selectfield = null;
		this._grbDashboard.Size = new System.Drawing.Size(486, 454);
		this._grbDashboard.TabIndex = 3;
		this._grbDashboard.TableName = "";
		this._grbDashboard.TabStop = false;
		this._grbDashboard.Text = "Dashboard";
		this._grdDashboards.CanChangeCellFormat = false;
		this._grdDashboards.CaptionVisible = false;
		this._grdDashboards.ColumnInfosDisplay = null;
		this._grdDashboards.CustomColumnsHeaders = false;
		this._grdDashboards.CustomRowsInHeader = 2;
		this._grdDashboards.DataMember = "";
		this._grdDashboards.Dock = System.Windows.Forms.DockStyle.Fill;
		this._grdDashboards.ExtraMessageCodes = new string[7] { "Search", "OK", "Cancel", "Field", "RPT_Card", "Value", "SequenceNumber" };
		this._grdDashboards.HeaderForeColor = System.Drawing.SystemColors.ControlText;
		this._grdDashboards.Identifier = 0;
		this._grdDashboards.IdentifierName = null;
		this._grdDashboards.Location = new System.Drawing.Point(3, 18);
		this._grdDashboards.MasterSeachFieldName = null;
		this._grdDashboards.Name = "grdDashboards";
		this._grdDashboards.Required = false;
		this._grdDashboards.ShowFixedColumn = false;
		this._grdDashboards.Size = new System.Drawing.Size(480, 433);
		this._grdDashboards.TabIndex = 1;
		this._grdDashboards.UniqueValues = null;
		this._grdDashboards.UniqueViolationField = null;
		this._grdDashboards.UniqueViolationMessage = null;
		this._grdDashboards.UniqueViolationMessageCode = null;
		this._chkAllDashboard.AllowMultipleUpdate = true;
		this._chkAllDashboard.Condition = "";
		this._chkAllDashboard.Dock = System.Windows.Forms.DockStyle.Top;
		this._chkAllDashboard.ExtraMessageCodes = null;
		this._chkAllDashboard.FieldName = "usr_AllDashboardsLED";
		this._chkAllDashboard.FieldValue = null;
		this._chkAllDashboard.Identifier = 0;
		this._chkAllDashboard.IdentifierName = null;
		this._chkAllDashboard.Location = new System.Drawing.Point(0, 0);
		this._chkAllDashboard.MessageCode = "LED_AllDashboards";
		this._chkAllDashboard.Name = "chkAllDashboard";
		this._chkAllDashboard.SelectField = "";
		this._chkAllDashboard.Size = new System.Drawing.Size(486, 28);
		this._chkAllDashboard.TabIndex = 2;
		this._chkAllDashboard.TableName = "V_Users";
		this._chkAllDashboard.Text = "AllDashboard";
		this._pnlUserFavorites.AutoScroll = true;
		this._pnlUserFavorites.BackColor = System.Drawing.Color.White;
		this._pnlUserFavorites.Datasource = null;
		this._pnlUserFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlUserFavorites.ExtraMessageCodes = null;
		this._pnlUserFavorites.Location = new System.Drawing.Point(5, 73);
		this._pnlUserFavorites.Name = "pnlUserFavorites";
		this._pnlUserFavorites.Size = new System.Drawing.Size(476, 422);
		this._pnlUserFavorites.TabIndex = 1;
		base.ClientSize = new System.Drawing.Size(504, 551);
		base.Controls.Add(this._tabGeneral);
		base.Controls.Add(this._tbrMain);
		base.Name = "frmManageUsers_Design";
		base.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
		base.RootElement.ApplyShapeToControl = true;
		base.SecurityCode = "Users";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "frmManageUsers_Design";
		this._pgGeneral.ResumeLayout(false);
		this._grpGeneral.ResumeLayout(false);
		this._grpGeneral.PerformLayout();
		this._grpFolder.ResumeLayout(false);
		this._grpFolder.PerformLayout();
		this._pnlPerson.ResumeLayout(false);
		this._pnlPerson.PerformLayout();
		this._pgMemberOf.ResumeLayout(false);
		this._tabGeneral.ResumeLayout(false);
		this._pgCustom.ResumeLayout(false);
		this._panelFillUserQueries.ResumeLayout(false);
		this._panelFormFill.ResumeLayout(false);
		this._panelFormTop.ResumeLayout(false);
		this._panelUserQueriesTop.ResumeLayout(false);
		this._panelUserQueriesTop.PerformLayout();
		this._pgFavorites.ResumeLayout(false);
		this._panelFavTop.ResumeLayout(false);
		this._pgLogisticSites.ResumeLayout(false);
		this._grpLogisticSites.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdLogisticSites).EndInit();
		this._pgDepositors.ResumeLayout(false);
		this._grpDepositors.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdUserDepositors).EndInit();
		this._pgVoiceOperations.ResumeLayout(false);
		this._pnlVoiceProfiles.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdVoiceProfiles).EndInit();
		this._pnlVoiceVersion.ResumeLayout(false);
		this._pgDashboards.ResumeLayout(false);
		this._grbDashboard.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._grdDashboards).EndInit();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
