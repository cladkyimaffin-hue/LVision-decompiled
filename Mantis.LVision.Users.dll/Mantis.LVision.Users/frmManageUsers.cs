using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Combo;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.LVForms;
using Mantis.LVision.Proxy;
using Mantis.LVision.ProxyVoice;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmManageUsers : frmManageUsers_Design
{
	private enum enmIdx
	{
		Users,
		UserDepositors,
		UserFavorites,
		UserLogisticSites,
		UserVoiceProfiles,
		UserQueries,
		UserListFormat,
		UserDashboard
	}

	private struct FormCodes
	{
		public int FormID;

		public string FormCode;
	}

	private int m_PersonID;

	private DataSet m_VoiceProfilesDS;

	internal override LVUserCombo cboCopyUserQueries
	{
		[CompilerGenerated]
		get
		{
			return base.cboCopyUserQueries;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVUserCombo.SelectedIndexChangedEventHandler obj = cboCopyUserQueries_SelectedIndexChanged;
			LVUserCombo lVUserCombo = base.cboCopyUserQueries;
			if (lVUserCombo != null)
			{
				lVUserCombo.SelectedIndexChanged -= obj;
			}
			base.cboCopyUserQueries = value;
			lVUserCombo = base.cboCopyUserQueries;
			if (lVUserCombo != null)
			{
				lVUserCombo.SelectedIndexChanged += obj;
			}
		}
	}

	internal override LVButton cmdBrowse
	{
		[CompilerGenerated]
		get
		{
			return base.cmdBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmdBrowse_Click;
			LVButton lVButton = base.cmdBrowse;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.cmdBrowse = value;
			lVButton = base.cmdBrowse;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVButton cmdBrowseForm
	{
		[CompilerGenerated]
		get
		{
			return base.cmdBrowseForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmdBrowseForm_Click;
			LVButton lVButton = base.cmdBrowseForm;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.cmdBrowseForm = value;
			lVButton = base.cmdBrowseForm;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVButton cmdBrowseRF
	{
		[CompilerGenerated]
		get
		{
			return base.cmdBrowseRF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmdBrowseRF_Click;
			LVButton lVButton = base.cmdBrowseRF;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.cmdBrowseRF = value;
			lVButton = base.cmdBrowseRF;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVButton btnAdd
	{
		[CompilerGenerated]
		get
		{
			return base.btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnAdd_Click;
			LVButton lVButton = base.btnAdd;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.btnAdd = value;
			lVButton = base.btnAdd;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVButton btnRemove
	{
		[CompilerGenerated]
		get
		{
			return base.btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRemove_Click;
			LVButton lVButton = base.btnRemove;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.btnRemove = value;
			lVButton = base.btnRemove;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVUserCombo cboCopyUser
	{
		[CompilerGenerated]
		get
		{
			return base.cboCopyUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVUserCombo.SelectedIndexChangedEventHandler obj = cboCopyUser_SelectedIndexChanged;
			LVUserCombo lVUserCombo = base.cboCopyUser;
			if (lVUserCombo != null)
			{
				lVUserCombo.SelectedIndexChanged -= obj;
			}
			base.cboCopyUser = value;
			lVUserCombo = base.cboCopyUser;
			if (lVUserCombo != null)
			{
				lVUserCombo.SelectedIndexChanged += obj;
			}
		}
	}

	internal override LVLinklabel lnkPerson
	{
		[CompilerGenerated]
		get
		{
			return base.lnkPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkPerson_LinkClicked;
			LVLinklabel lVLinklabel = base.lnkPerson;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked -= value2;
			}
			base.lnkPerson = value;
			lVLinklabel = base.lnkPerson;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked += value2;
			}
		}
	}

	internal override LVCheckBox chkAllDepositors
	{
		[CompilerGenerated]
		get
		{
			return base.chkAllDepositors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAllDepositors_CheckedChanged;
			LVCheckBox lVCheckBox = base.chkAllDepositors;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			base.chkAllDepositors = value;
			lVCheckBox = base.chkAllDepositors;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	public override LVCheckBox chkAllDashboard
	{
		[CompilerGenerated]
		get
		{
			return base.chkAllDashboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAllDashboard_CheckedChanged;
			LVCheckBox lVCheckBox = base.chkAllDashboard;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			base.chkAllDashboard = value;
			lVCheckBox = base.chkAllDashboard;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	internal override LVCheckBox chkAllLS
	{
		[CompilerGenerated]
		get
		{
			return base.chkAllLS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAllLS_CheckedChanged;
			LVCheckBox lVCheckBox = base.chkAllLS;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			base.chkAllLS = value;
			lVCheckBox = base.chkAllLS;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	internal override LVCheckBox chkAllVProfiles
	{
		[CompilerGenerated]
		get
		{
			return base.chkAllVProfiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAllVProfiles_CheckedChanged;
			LVCheckBox lVCheckBox = base.chkAllVProfiles;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			base.chkAllVProfiles = value;
			lVCheckBox = base.chkAllVProfiles;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	internal override LVLogisticSite cboLogisticSite
	{
		[CompilerGenerated]
		get
		{
			return base.cboLogisticSite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVLogisticSite.SelectedIndexChangedEventHandler obj = cboLogisticSite_SelectedIndexChanged;
			LVLogisticSite lVLogisticSite = base.cboLogisticSite;
			if (lVLogisticSite != null)
			{
				lVLogisticSite.SelectedIndexChanged -= obj;
			}
			base.cboLogisticSite = value;
			lVLogisticSite = base.cboLogisticSite;
			if (lVLogisticSite != null)
			{
				lVLogisticSite.SelectedIndexChanged += obj;
			}
		}
	}

	internal override LVListView lvCustomizeListView
	{
		[CompilerGenerated]
		get
		{
			return base.lvCustomizeListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVListView.GetMenuOptionsEventHandler obj = lvCustomizeListView_GetMenuOptions;
			LVListView lVListView = base.lvCustomizeListView;
			if (lVListView != null)
			{
				lVListView.GetMenuOptions -= obj;
			}
			base.lvCustomizeListView = value;
			lVListView = base.lvCustomizeListView;
			if (lVListView != null)
			{
				lVListView.GetMenuOptions += obj;
			}
		}
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			cboLogisticSite.Combo.Loading = true;
			cboLogisticUnit.Combo.Loading = true;
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvUser);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvDelete, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.DefineListView(lvGroups, new lvColumnsInfo[1]
			{
				new lvColumnsInfo(1, "Categories", "usc_Description", 300, HorizontalAlignment.Left)
			});
			lvGroups.FullRowSelect = true;
			lvGroups.View = View.Details;
			DefineGridUserDepositors();
			DefineGridUserLogisticSites();
			DefineGridUserVoiceProfiles();
			DefineGridDashboards();
			WsSchemas wsSchemas = new WsSchemas();
			grdUserDepositors.InitializeGrid(this, wsSchemas.Open(this, "V_UserDepositors"));
			grdLogisticSites.InitializeGrid(this, wsSchemas.Open(this, "V_LSUserAccess"));
			grdVoiceProfiles.InitializeGrid(this, wsSchemas.Open(this, "V_UserVoiceProfiles"));
			DataSet dataSet = wsSchemas.Open(this, "LV_UserDBoardRights");
			dataSet.Tables[0].Columns.Add("Dashboard", typeof(string), Conversions.ToString(20));
			grdDashboards.InitializeGrid(this, dataSet);
			lvUserQueries.View = View.Details;
			controlRoutines.DefineListView(lvUserQueries, new lvColumnsInfo[2]
			{
				new lvColumnsInfo(1, "Name", "uqr_Name", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(1, "Form", "FormMessage", 300, HorizontalAlignment.Left)
			});
			lvCustomizeListView.View = View.Details;
			controlRoutines.DefineListView(lvCustomizeListView, new lvColumnsInfo[2]
			{
				new lvColumnsInfo(1, "Form", "FormName", 300, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "Code", "ulf_FormCode", 100, HorizontalAlignment.Left)
			});
			FillVoiceProfileVersionsCombo();
			CheckVoiceStatus();
			InitializeManageForm(tbrMain, new LVMessage[27]
			{
				new LVMessage("ProductTitle"),
				new LVMessage("InsertError"),
				new LVMessage("UpdateError"),
				new LVMessage("DeleteDone"),
				new LVMessage("DeleteError"),
				new LVMessage("DeleteConfirm"),
				new LVMessage("ResetConfirm"),
				new LVMessage("Users"),
				new LVMessage("Insert"),
				new LVMessage("Update"),
				new LVMessage("Manage"),
				new LVMessage("Remove"),
				new LVMessage("NewFolder"),
				new LVMessage("NewAction"),
				new LVMessage("LogisticSites"),
				new LVMessage("LogisticSite"),
				new LVMessage("MSG_SelectUserCategory"),
				new LVMessage("ValueAlreadyExists"),
				new LVMessage("Favorites"),
				new LVMessage("Depositors"),
				new LVMessage("Folder"),
				new LVMessage("UserValidation_LV"),
				new LVMessage("UserValidation_Win"),
				new LVMessage("UserValidation_Mix"),
				new LVMessage("CopyTo"),
				new LVMessage("RFFolder"),
				new LVMessage("DeleteConfirm")
			}, "ManageUsers");
			txtCode.ReadOnly = true;
			txtName.ReadOnly = true;
			Text = GetFormMessage("Users") + " - " + GetFormMessage("Manage");
			if (CurrentID > 0)
			{
				Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", LVDatasets[0].Tables[0].Rows[0]["usr_Code"]), " - "), LVDatasets[0].Tables[0].Rows[0]["usr_Name"])));
			}
			grdUserDepositors.CaptionText = GetFormMessage("Depositors");
			grdLogisticSites.CaptionText = GetFormMessage("LogisticSites");
			if (cboLogisticSite.SelectedIndex != -1)
			{
				foreach (DataRow row in ((DataSet)grdLogisticSites.DataSource).Tables[0].Rows)
				{
					if (Operators.ConditionalCompareObjectEqual(row["lua_LogisticSiteID"], cboLogisticSite.SelectedValue, TextCompare: false))
					{
						row["DefaultLS"] = "1";
					}
					else
					{
						row["DefaultLS"] = "0";
					}
				}
			}
			LVDatasets[3] = ((DataSet)grdLogisticSites.DataSource).Copy();
			cboLogisticSite.Combo.Loading = false;
			cboLogisticUnit.Combo.Loading = false;
			cboLogisticSite.ResetControls = new Control[1] { cboLogisticUnit };
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			Cursor = Cursors.Default;
			CException.Message(pex, "LV_OnInit", this);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			ControlRoutines controlRoutines = null;
			LVToolbar lVToolbar = null;
		}
		return result;
	}

	public override DataSet[] LV_OnEmptyRecords()
	{
		DataSet[] array = new DataSet[8];
		try
		{
			if (cboUserValidationType.Items.Count == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_LV"), 0);
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_Win"), 1);
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_Mix"), 2);
			}
			if (Parameters["sys_UserValidationType"] != null && Operators.CompareString(Parameters["sys_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
			{
				cboUserValidationType.Enabled = true;
			}
			else
			{
				cboUserValidationType.Enabled = false;
			}
			pnlUserFavorites.Datasource = null;
			pnlUserFavorites.Enabled = false;
			cboCopyUser.Enabled = false;
			txtDC.Text = Conversions.ToString(DomainID);
			WsSchemas wsSchemas = new WsSchemas();
			array[0] = wsSchemas.Open(this, "V_Users");
			array[1] = wsSchemas.Open(this, "V_UserDepositors");
			array[3] = wsSchemas.Open(this, "V_LSUserAccess");
			array[2] = wsSchemas.Open(this, "V_UserFavoritesAction");
			array[4] = wsSchemas.Open(this, "V_UserVoiceProfiles");
			array[5] = wsSchemas.Open(this, "V_UserQuery");
			array[6] = wsSchemas.Open(this, "V_UserListFormat");
			DataSet dataSet = wsSchemas.Open(this, "LV_UserDBoardRights");
			dataSet.Tables[0].Columns.Add("Dashboard", typeof(string), Conversions.ToString(int.MaxValue));
			array[7] = dataSet;
			CUserTools.ChangeGridIncrementSeed(array[1], grdUserDepositors);
			grdUserDepositors.InitializeGrid(this, array[1]);
			CUserTools.ChangeGridIncrementSeed(array[4], grdVoiceProfiles);
			grdVoiceProfiles.InitializeGrid(this, array[4]);
			CUserTools.ChangeGridIncrementSeed(array[7], grdDashboards);
			grdDashboards.InitializeGrid(this, array[7]);
			CUserTools.ChangeGridIncrementSeed(array[3], grdLogisticSites);
			DataColumn dataColumn = array[3].Tables[0].Columns.Add("DefaultLS");
			dataColumn.DefaultValue = 0;
			ManageLSRow(array[3]);
			grdLogisticSites.InitializeGrid(this, array[3]);
			lvUserQueries.Items.Clear();
			lvCustomizeListView.Items.Clear();
			return array;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsSchemas wsSchemas = null;
		}
	}

	public override DataSet[] LV_OnOpenRecords()
	{
		DataSet[] array = new DataSet[8];
		try
		{
			Cursor = Cursors.WaitCursor;
			pnlUserFavorites.Datasource = null;
			if (cboUserValidationType.Items.Count == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_LV"), 0);
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_Win"), 1);
				controlRoutines.AppendToCombo(cboUserValidationType, GetFormMessage("UserValidation_Mix"), 2);
			}
			WsUsers wsUsers = new WsUsers();
			WsLogisticSite wsLogisticSite = new WsLogisticSite();
			WsVoice wsVoice = new WsVoice();
			array[0] = wsUsers.GetUserByID(CurrentID, this);
			FillCategoriesOfUser();
			array[1] = wsUsers.OpenUserDepositors(CurrentID, this);
			CUserTools.ChangeGridIncrementSeed(array[1], grdUserDepositors);
			grdUserDepositors.InitializeGrid(this, array[1]);
			array[4] = wsVoice.OpenUserVoiceProfiles(CurrentID, this);
			CUserTools.ChangeGridIncrementSeed(array[4], grdVoiceProfiles);
			grdVoiceProfiles.InitializeGrid(this, array[4]);
			array[7] = wsUsers.OpenUserDashboard(this, CurrentID);
			CUserTools.ChangeGridIncrementSeed(array[7], grdDashboards);
			grdDashboards.InitializeGrid(this, array[7]);
			array[3] = wsUsers.UserLogisticSiteAccess(CurrentID, this);
			DataColumn dataColumn = array[3].Tables[0].Columns.Add("DefaultLS");
			dataColumn.DefaultValue = 0;
			CUserTools.ChangeGridIncrementSeed(array[3], grdLogisticSites);
			grdLogisticSites.InitializeGrid(this, array[3]);
			cboCopyUser.Enabled = true;
			pnlUserFavorites.Enabled = true;
			pnlUserFavorites.Init(this, CurrentID);
			array[2] = wsUsers.OpenUserFavoriteAction(CurrentID, this);
			Text = GetFormMessage("Users") + " - " + GetFormMessage("Manage");
			Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", array[0].Tables[0].Rows[0]["usr_Code"]), " - "), array[0].Tables[0].Rows[0]["usr_Name"])));
			array[5] = wsUsers.OpenUserQueryBySecurityCode(CurrentID, "", this);
			ControlRoutines controlRoutines2 = new ControlRoutines();
			controlRoutines2.FillListview(lvUserQueries, array[5], "uqr_ID");
			lvUserQueries.Tag = array[5];
			array[6] = wsUsers.GetUserListFormat(this, CurrentID);
			controlRoutines2.FillListview(lvCustomizeListView, array[6], "ulf_ID");
			lvCustomizeListView.Tag = array[6];
			return array;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			throw;
		}
		finally
		{
			Cursor = Cursors.Default;
			WsUsers wsUsers = null;
			WsLogisticSite wsLogisticSite = null;
		}
	}

	public override long LV_OnUpdateRecord(ref DataSet[] ds, ref int id)
	{
		int num = 0;
		checked
		{
			long result;
			try
			{
				Cursor = Cursors.WaitCursor;
				WsUsers wsUsers = new WsUsers();
				WsVoice wsVoice = new WsVoice();
				if (CurrentID == 0)
				{
					foreach (DataRow row in ds[0].Tables[0].Rows)
					{
						row["usr_PersonID"] = ((ParamPerson)ConstructParam).PersonInfo.PersonID;
					}
					num += wsUsers.UpdateUsers(this, ref ds[0]);
					CurrentID = Conversions.ToInteger(ds[0].Tables[0].Rows[0]["usr_ID"]);
					num += UpdateRoles(bNew: false);
					id = CurrentID;
				}
				else
				{
					num += wsUsers.UpdateUsers(this, ref ds[0]);
					num += UpdateRoles(bNew: false);
				}
				foreach (DataRow row2 in ds[1].Tables[0].Rows)
				{
					if ((row2.RowState != DataRowState.Deleted) & (row2.RowState != DataRowState.Detached))
					{
						row2["usd_UserID"] = CurrentID;
					}
				}
				num += wsUsers.UpdateUserDepositors(ref ds[1], this);
				foreach (DataRow row3 in ds[3].Tables[0].Rows)
				{
					if ((row3.RowState != DataRowState.Deleted) & (row3.RowState != DataRowState.Detached))
					{
						row3["lua_UserID"] = CurrentID;
					}
				}
				num += wsUsers.UpdateUserLogisticSiteAccess(ds[3], this);
				DataRow[] array = ds[4].Tables[0].Select();
				foreach (DataRow dataRow in array)
				{
					dataRow["usv_UserID"] = CurrentID;
				}
				num += wsVoice.UpdateUserVoiceProfilesAccess(ds[4], this);
				DataRow[] array2 = ds[7].Tables[0].Select();
				foreach (DataRow dataRow in array2)
				{
					dataRow["ubr_UserID"] = CurrentID;
				}
				num += wsUsers.UpdateUserDashboard(ref ds[7], this);
				if (pnlUserFavorites.Datasource != null)
				{
					num += wsUsers.UpdateUserFavoriteAction(pnlUserFavorites.Datasource, this);
				}
				foreach (DataRow row4 in ds[5].Tables[0].Rows)
				{
					if (row4.RowState == DataRowState.Added)
					{
						row4["uqr_UserID"] = CurrentID;
					}
				}
				DataSet ds2 = ds[5].GetChanges(DataRowState.Deleted);
				if (ds2 != null)
				{
					num += wsUsers.UpdateUserQuery(ref ds2, this);
				}
				ds2 = ds[5].GetChanges(DataRowState.Added | DataRowState.Modified);
				if (ds2 != null)
				{
					num += wsUsers.UpdateUserQuery(ref ds2, this);
				}
				foreach (DataRow row5 in ds[6].Tables[0].Rows)
				{
					if (row5.RowState == DataRowState.Added)
					{
						row5["ulf_UserID"] = CurrentID;
					}
				}
				ds2 = ds[6].GetChanges(DataRowState.Deleted);
				if (ds2 != null)
				{
					num += wsUsers.UpdateUserListFormat(this, ref ds2);
				}
				ds2 = ds[6].GetChanges(DataRowState.Added | DataRowState.Modified);
				if (ds2 != null)
				{
					num += wsUsers.UpdateUserListFormat(this, ref ds2);
				}
				if (num > 0)
				{
					FireDataChanged("users");
				}
				result = num;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				Cursor = Cursors.Default;
				CException.Message(pex, "LV_OnUpdateRecord", this);
				result = 0L;
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
				WsUsers wsUsers = null;
			}
			return result;
		}
	}

	public override DataSet LV_OnGetDatasetFromControls(DataSet ds, int index)
	{
		switch (index)
		{
		case 0:
		{
			if (CurrentID == 0)
			{
				txtDC.Text = Conversions.ToString(DomainID);
			}
			DataSet result = default;
			return result;
		}
		case 1:
			if (grdUserDepositors.DataSource == null)
			{
				return null;
			}
			return (DataSet)NewLateBinding.LateGet(grdUserDepositors.DataSource, null, "copy", new object[0], null, null, null);
		case 3:
			if (grdLogisticSites.DataSource == null)
			{
				return null;
			}
			return (DataSet)NewLateBinding.LateGet(grdLogisticSites.DataSource, null, "copy", new object[0], null, null, null);
		case 4:
			if (grdVoiceProfiles.DataSource == null)
			{
				return null;
			}
			return (DataSet)NewLateBinding.LateGet(grdVoiceProfiles.DataSource, null, "copy", new object[0], null, null, null);
		case 7:
			if (grdDashboards.DataSource == null)
			{
				return null;
			}
			return (DataSet)NewLateBinding.LateGet(grdDashboards.DataSource, null, "copy", new object[0], null, null, null);
		case 5:
			return (DataSet)lvUserQueries.Tag;
		case 6:
			return (DataSet)lvCustomizeListView.Tag;
		default:
			return null;
		}
	}

	public override bool LV_OnValidateRecord(DataSet[] ds)
	{
		if (ds[1].HasErrors)
		{
			tabGeneral.SelectedIndex = 5;
			return false;
		}
		if (ds[3].HasErrors)
		{
			tabGeneral.SelectedIndex = 3;
			return false;
		}
		if (ds[4].HasErrors)
		{
			tabGeneral.SelectedIndex = 6;
			return false;
		}
		if (ds[7].HasErrors)
		{
			tabGeneral.SelectedIndex = 7;
			return false;
		}
		if ((ds[3].Tables[0].Rows.Count == 0) & !chkAllLS.Checked)
		{
			chkAllLS.Checked = true;
			ds[0].Tables[0].Rows[0]["usr_AllLSLed"] = 1;
		}
		if ((ds[1].Tables[0].Rows.Count == 0) & !chkAllDepositors.Checked)
		{
			chkAllDepositors.Checked = true;
			ds[0].Tables[0].Rows[0]["usr_AllDepositorsLed"] = 1;
		}
		if (ds[7].Tables[0].Rows.Count == 0 && !chkAllDashboard.Checked)
		{
			chkAllDashboard.Checked = true;
			ds[0].Tables[0].Rows[0]["usr_AllDashboardsLED"] = 1;
		}
		if (lvGroups.Items.Count == 0)
		{
			MessageBox.Show(GetFormMessage("MSG_SelectUserCategory"), GetFormMessage("ProductTitle"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			tabGeneral.SelectedIndex = 1;
			return false;
		}
		return true;
	}

	public override long LV_OnDeleteRecord(ref DataSet ds, ref int id)
	{
		checked
		{
			long result = default;
			try
			{
				if (LVDatasets[0] != null && CurrentID != 0)
				{
					WsSchemas wsSchemas = new WsSchemas();
					WsUsers wsUsers = new WsUsers();
					LVDatasets[0].Tables[0].Rows[0].Delete();
					int num = wsUsers.UpdateUsers(this, ref LVDatasets[0]);
					int num2 = num;
					WsUsers wsUsers2 = wsUsers;
					DataSet ds2 = wsSchemas.Open(this, "V_UserDepositors");
					num = num2 + wsUsers2.UpdateUserDepositors(ref ds2, this);
					num += wsUsers.UpdateUserLogisticSiteAccess(wsSchemas.Open(this, "V_LSUserAccess"), this);
					num += wsUsers.UpdateUserFavoriteAction(pnlUserFavorites.Datasource, this);
					FireDataChanged("users");
					result = num;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "LV_OnDeleteRecord", this);
				result = 0L;
				ProjectData.ClearProjectError();
			}
			finally
			{
				WsUsers wsUsers = null;
				WsSchemas wsSchemas = null;
			}
			return result;
		}
	}

	private void cboCopyUserQueries_SelectedIndexChanged(object sender, EventArgs e)
	{
		CopyFromUser_UserListFormat(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void cmdBrowse_Click(object sender, EventArgs e)
	{
		frmSelectPath frmSelectPath2 = new frmSelectPath();
		frmSelectPath2.Text = GetFormMessage("Folder");
		if (frmSelectPath2.ShowDialog() == DialogResult.OK)
		{
			txtFolder.Text = frmSelectPath2.SelectedPath;
		}
	}

	private void cmdBrowseForm_Click(object sender, EventArgs e)
	{
		frmSelectPath frmSelectPath2 = new frmSelectPath();
		frmSelectPath2.Text = GetFormMessage("FormFolder");
		if (frmSelectPath2.ShowDialog() == DialogResult.OK)
		{
			txtFormFolder.Text = frmSelectPath2.SelectedPath;
		}
	}

	private void cmdBrowseRF_Click(object sender, EventArgs e)
	{
		frmSelectPath frmSelectPath2 = new frmSelectPath();
		frmSelectPath2.Text = GetFormMessage("RFFolder");
		if (frmSelectPath2.ShowDialog() == DialogResult.OK)
		{
			txtRFFolder.Text = frmSelectPath2.SelectedPath;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			SelectCatagories();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "Add", this);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			if (lvGroups.SelectedItems != null)
			{
				while (lvGroups.SelectedItems.Count > 0)
				{
					lvGroups.SelectedItems[0].Remove();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "btnRemove_Click", this);
			ProjectData.ClearProjectError();
		}
	}

	private void pnlUserTreeFavorites_Changed(object sender, EventArgs e)
	{
		try
		{
			pnlUserFavorites.Init(this, CurrentID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cboCopyUser_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			pnlUserFavorites.CopyFrom(Conversions.ToInteger(cboCopyUser.SelectedValue));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lnkPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtCode.Text, string.Empty, TextCompare: false) != 0)
			{
				int id = ((CurrentID != 0) ? Conversions.ToInteger(LVDatasets[0].Tables[0].Rows[0]["usr_PersonID"]) : m_PersonID);
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManagePerson", id, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Add, modal: true);
			}
			else
			{
				int id = SelectPerson();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "lnkPerson_LinkClicked", this);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllDepositors_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllDepositors.Checked)
			{
				grdUserDepositors.ReadOnly = true;
				if (((DataSet)grdUserDepositors.DataSource).Tables[0].Rows.Count > 0)
				{
					DataRow[] array = ((DataSet)grdUserDepositors.DataSource).Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						dataRow.Delete();
					}
					grdUserDepositors.InitializeGrid(this, (DataSet)grdUserDepositors.DataSource);
					grdUserDepositors.ReadOnly = true;
				}
			}
			else
			{
				grdUserDepositors.ReadOnly = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllDepositors_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllDashboard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllDashboard.Checked)
			{
				grdDashboards.ReadOnly = true;
				if (((DataSet)grdDashboards.DataSource).Tables[0].Rows.Count > 0)
				{
					DataRow[] array = ((DataSet)grdDashboards.DataSource).Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						dataRow.Delete();
					}
					grdDashboards.InitializeGrid(this, (DataSet)grdDashboards.DataSource);
					grdDashboards.ReadOnly = true;
				}
			}
			else
			{
				grdDashboards.ReadOnly = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllDashboard_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllLS_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllLS.Checked)
			{
				grdLogisticSites.ReadOnly = true;
				if (((DataSet)grdLogisticSites.DataSource).Tables[0].Rows.Count > 0)
				{
					DataRow[] array = ((DataSet)grdLogisticSites.DataSource).Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						dataRow.Delete();
					}
					grdLogisticSites.InitializeGrid(this, (DataSet)grdLogisticSites.DataSource);
				}
			}
			else
			{
				grdLogisticSites.ReadOnly = false;
				ManageLSRow((DataSet)grdLogisticSites.DataSource);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllLS_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllVProfiles_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllVProfiles.Checked)
			{
				grdVoiceProfiles.ReadOnly = true;
				if (((DataSet)grdVoiceProfiles.DataSource).Tables[0].Rows.Count > 0)
				{
					DataRow[] array = ((DataSet)grdVoiceProfiles.DataSource).Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						dataRow.Delete();
					}
					grdVoiceProfiles.InitializeGrid(this, (DataSet)grdVoiceProfiles.DataSource);
					grdVoiceProfiles.ReadOnly = true;
				}
			}
			else
			{
				grdVoiceProfiles.ReadOnly = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllVProfiles_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void cboLogisticSite_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (!cboLogisticSite.Combo.Loading)
			{
				ManageLSRow((DataSet)grdLogisticSites.DataSource);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllLS_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void lvCustomizeListView_GetMenuOptions(object sender, ListViewMenuEventArgs e)
	{
		try
		{
			if (lvCustomizeListView.Items == null || lvCustomizeListView.Items.Count == 0 || lvCustomizeListView.SelectedItems == null || lvCustomizeListView.SelectedItems.Count == 0)
			{
				return;
			}
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
			contextMenuStrip.Items.Clear();
			contextMenuStrip.Items.Add(GetFormMessage("CopyTo"), null, CopyToUser_UserListFormat);
			if (e.ContextMenuStrip == null)
			{
				e.ContextMenuStrip = contextMenuStrip;
				return;
			}
			while (contextMenuStrip.Items.Count > 0)
			{
				e.ContextMenuStrip.Items.Add(contextMenuStrip.Items[0]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "", this);
			ProjectData.ClearProjectError();
		}
	}

	private void CheckVoiceStatus()
	{
		if (m_VoiceProfilesDS.Tables[0].Select().Length == 0)
		{
			txtVoicePassword.Enabled = false;
			pgVoiceOperations.Enabled = false;
		}
	}

	private bool SelectCatagories()
	{
		bool result = false;
		checked
		{
			try
			{
				ParamCategory paramCategory = new ParamCategory();
				paramCategory.Selected = false;
				paramCategory.CategoryInfo = null;
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchCategories", 0, null, AllowMultiple: false, paramCategory, enmExecuteAction.Fill, modal: true);
				if (paramCategory.Selected)
				{
					int num = Microsoft.VisualBasic.Information.UBound(paramCategory.CategoryInfo);
					for (int i = 0; i <= num; i++)
					{
						bool flag = false;
						int num2 = lvGroups.Items.Count - 1;
						for (int j = 0; j <= num2; j++)
						{
							if (Operators.ConditionalCompareObjectEqual(lvGroups.Items[j].Tag, paramCategory.CategoryInfo[i].CategoryID, TextCompare: false))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							LVListView.LVListViewItem lVListViewItem = new LVListView.LVListViewItem();
							lVListViewItem.Text = paramCategory.CategoryInfo[i].Description;
							lVListViewItem.Tag = paramCategory.CategoryInfo[i].CategoryID;
							lvGroups.Items.Add(lVListViewItem);
							result = true;
						}
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
			finally
			{
				ParamCategory paramCategory = null;
				ControlRoutines controlRoutines = null;
			}
		}
	}

	private int SelectPerson()
	{
		int personID = default;
		try
		{
			ParamPerson paramPerson = new ParamPerson();
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchPerson", 0, null, AllowMultiple: false, paramPerson, enmExecuteAction.Add, modal: true);
			if (paramPerson.PersonInfo != null)
			{
				txtCode.Text = paramPerson.PersonInfo.Code;
				txtName.Text = paramPerson.PersonInfo.FirstName + " " + paramPerson.PersonInfo.LastName;
				txtCode.ReadOnly = true;
				txtName.ReadOnly = true;
				ConstructParam = paramPerson;
				personID = paramPerson.PersonInfo.PersonID;
				return personID;
			}
			ConstructParam = paramPerson;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			ParamPerson paramPerson = null;
			ControlRoutines controlRoutines = null;
		}
		return personID;
	}

	private void FillCategoriesOfUser()
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			DataSet roleByUserID = wsUsers.GetRoleByUserID(CurrentID, this);
			if (roleByUserID.Tables.Count > 0 && roleByUserID.Tables[0].Rows.Count > 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillListview(lvGroups, roleByUserID, "uro_CategoryID");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsUsers wsUsers = null;
			DataSet roleByUserID = null;
			ControlRoutines controlRoutines = null;
		}
	}

	private int UpdateRoles(bool bNew)
	{
		checked
		{
			try
			{
				WsUsers wsUsers = new WsUsers();
				DataSet ds;
				if (bNew)
				{
					ds = new DataSet();
					int num = 1;
					int num2 = lvGroups.Items.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						DataRow dataRow = ds.Tables[0].NewRow();
						dataRow["uro_CategoryID"] = Conversions.ToInteger(lvGroups.Items[i].Tag);
						dataRow["uro_UserID"] = CurrentID;
						dataRow["uro_ID"] = num;
						dataRow["usc_Description"] = "A";
						dataRow["uro_DomainID"] = DomainID;
						num++;
						ds.Tables[0].Rows.Add(dataRow);
					}
				}
				else
				{
					ds = wsUsers.GetRoleByUserID(CurrentID, this);
					int num = 0;
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						if (row.RowState != DataRowState.Deleted && Conversions.ToInteger(row["uro_ID"]) > num)
						{
							num = Conversions.ToInteger(row["uro_ID"]);
						}
					}
					num++;
					int num3 = lvGroups.Items.Count - 1;
					for (int i = 0; i <= num3; i++)
					{
						bool flag = false;
						foreach (DataRow row2 in ds.Tables[0].Rows)
						{
							if (row2.RowState != DataRowState.Deleted && Operators.CompareString(row2["uro_CategoryID"].ToString(), lvGroups.Items[i].Tag.ToString(), TextCompare: false) == 0)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							DataRow dataRow = ds.Tables[0].NewRow();
							dataRow["uro_CategoryID"] = Conversions.ToInteger(lvGroups.Items[i].Tag);
							dataRow["uro_UserID"] = CurrentID;
							dataRow["uro_ID"] = num;
							dataRow["usc_Description"] = "A";
							dataRow["uro_DomainID"] = DomainID;
							ds.Tables[0].Rows.Add(dataRow);
							num++;
						}
					}
					foreach (DataRow row3 in ds.Tables[0].Rows)
					{
						if (!((row3.RowState != DataRowState.Deleted) & (row3.RowState != DataRowState.Added)))
						{
							continue;
						}
						bool flag = false;
						int num4 = lvGroups.Items.Count - 1;
						for (int i = 0; i <= num4; i++)
						{
							if (Operators.CompareString(row3["uro_CategoryID"].ToString(), lvGroups.Items[i].Tag.ToString(), TextCompare: false) == 0)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							row3.Delete();
						}
					}
				}
				return wsUsers.UpdateUserRoles(ref ds, this);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	private void ManageLSRow(DataSet dsLogisticSite)
	{
		DataRow dataRow = null;
		DataRow[] array = null;
		DataRow dataRow2 = null;
		DataSet dataSet = null;
		try
		{
			if (chkAllLS.Checked)
			{
				return;
			}
			dataSet = (DataSet)cboLogisticSite.Fill_Result;
			dataRow2 = dataSet.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(cboLogisticSite.SelectedValue));
			if (dataRow2 == null)
			{
				foreach (DataRow row in dsLogisticSite.Tables[0].Rows)
				{
					if (((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached)) && Operators.ConditionalCompareObjectEqual(row["DefaultLS"], "1", TextCompare: false))
					{
						row.Delete();
						break;
					}
				}
				return;
			}
			if (dataRow2.IsNull("los_WMSLogisticUnitID"))
			{
				return;
			}
			array = dsLogisticSite.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("lua_LogisticSiteID = ", cboLogisticSite.Combo.SelectedValue)));
			if (array.Length > 0)
			{
				DataRow[] array2 = dsLogisticSite.Tables[0].Select("defaultLS = '1'");
				if (array2.Length > 0)
				{
					array2[0]["DefaultLS"] = "0";
				}
				array[0]["DefaultLS"] = "1";
				return;
			}
			array = dsLogisticSite.Tables[0].Select("defaultLS = '1'");
			if (array.Length > 0)
			{
				array[0]["lua_LogisticSiteID"] = RuntimeHelpers.GetObjectValue(cboLogisticSite.Combo.SelectedValue);
				dataRow2 = dataSet.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(cboLogisticSite.Combo.SelectedValue));
				array[0]["los_Description"] = RuntimeHelpers.GetObjectValue(dataRow2["los_Description"]);
				return;
			}
			dataRow = dsLogisticSite.Tables[0].NewRow();
			dataRow["lua_ID"] = DatasetTools.GetNextID(dsLogisticSite, "lua_ID");
			LVDataGridColumnInfo lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.get_Item((object)"lua_ID");
			lVDataGridColumnInfo.IncrementSeed = Conversions.ToInteger(Operators.SubtractObject(dataRow["lua_ID"], 1));
			dataRow["lua_UserID"] = CurrentID;
			dataRow["lua_LogisticSiteID"] = RuntimeHelpers.GetObjectValue(cboLogisticSite.Combo.SelectedValue);
			dataRow["los_Description"] = RuntimeHelpers.GetObjectValue(dataRow2["los_Description"]);
			dataRow["lua_DomainID"] = DomainID;
			dataRow["DefaultLS"] = "1";
			dsLogisticSite.Tables[0].Rows.Add(dataRow);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "ManageLSRow", this);
			ProjectData.ClearProjectError();
		}
	}

	private void DefineGridDashboards()
	{
		LVDataGridColumnInfo lVDataGridColumnInfo = grdDashboards.ColumnInfos.Add("ubr_ID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
		lVDataGridColumnInfo.IsVisible = false;
		lVDataGridColumnInfo = grdDashboards.ColumnInfos.Add("ubr_UserID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
		lVDataGridColumnInfo.IsVisible = false;
		lVDataGridColumnInfo = grdDashboards.ColumnInfos.Add("ubr_DashboardID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.IsVisible = false;
		WsUsers wsUsers = new WsUsers();
		lVDataGridColumnInfo = grdDashboards.ColumnInfos.Add("Dashboard");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
		lVDataGridColumnInfo.MessageCode = "Dashboard";
		lVDataGridColumnInfo.comboDataSource = wsUsers.OpenDashboard(this);
		lVDataGridColumnInfo.ValueMember = "dbd_ID";
		lVDataGridColumnInfo.DisplayMember = "dbd_Code";
		lVDataGridColumnInfo.DisplayMember2 = "dbdl_Description";
		lVDataGridColumnInfo.ValueColumnName = "ubr_DashboardID";
		lVDataGridColumnInfo.Width = 500;
		lVDataGridColumnInfo.IsVisible = true;
		lVDataGridColumnInfo = grdDashboards.ColumnInfos.Add("ubr_DomainID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
		lVDataGridColumnInfo.IsVisible = false;
		grdDashboards.UniqueValues = "Dashboard";
		grdDashboards.UniqueViolationField = "Dashboard";
		grdDashboards.UniqueViolationMessageCode = "ValueAlreadyExists";
	}

	private void DefineGridUserDepositors()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdUserDepositors.ColumnInfos.Add("usd_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdUserDepositors.ColumnInfos.Add("usd_UserID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdUserDepositors.ColumnInfos.Add("usd_DepositorID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsDepositors wsDepositors = new WsDepositors();
			lVDataGridColumnInfo = grdUserDepositors.ColumnInfos.Add("Depositor");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "Depositors";
			lVDataGridColumnInfo.comboDataSource = wsDepositors.OpenDepositors(this);
			lVDataGridColumnInfo.ValueMember = "dep_ID";
			lVDataGridColumnInfo.DisplayMember = "dep_Code";
			lVDataGridColumnInfo.DisplayMember2 = "cmp_ShortName";
			lVDataGridColumnInfo.ValueColumnName = "usd_DepositorID";
			lVDataGridColumnInfo.comboAssemblyName = "Mantis.LVision.Depositors";
			lVDataGridColumnInfo.comboTypeName = "frmManageDepositors";
			lVDataGridColumnInfo.Width = 300;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdUserDepositors.ColumnInfos.Add("usd_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdUserDepositors.UniqueValues = "Depositor";
			grdUserDepositors.UniqueViolationField = "Depositor";
			grdUserDepositors.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsDepositors wsDepositors = null;
		}
	}

	private void DefineGridUserLogisticSites()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.Add("lua_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.Add("lua_UserID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.Add("lua_LogisticSiteID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsLogisticSite wsLogisticSite = new WsLogisticSite();
			lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.Add("LogisticSite");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "LogisticSites";
			lVDataGridColumnInfo.comboDataSource = wsLogisticSite.OpenLogisticSite(this);
			lVDataGridColumnInfo.ValueMember = "los_ID";
			lVDataGridColumnInfo.DisplayMember = "los_Code";
			lVDataGridColumnInfo.DisplayMember2 = "los_Description";
			lVDataGridColumnInfo.ValueColumnName = "lua_LogisticSiteID";
			lVDataGridColumnInfo.comboAssemblyName = "Mantis.LVision.Depositors";
			lVDataGridColumnInfo.comboTypeName = "frmLogisticSite";
			lVDataGridColumnInfo.Width = 200;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdLogisticSites.ColumnInfos.Add("lua_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdLogisticSites.UniqueValues = "LogisticSite";
			grdLogisticSites.UniqueViolationField = "LogisticSite";
			grdLogisticSites.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsLogisticSite wsLogisticSite = null;
		}
	}

	private void DefineGridUserVoiceProfiles()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdVoiceProfiles.ColumnInfos.Add("usv_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdVoiceProfiles.ColumnInfos.Add("usv_UserID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdVoiceProfiles.ColumnInfos.Add("usv_VoiceProfileID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsVoice wsVoice = new WsVoice();
			lVDataGridColumnInfo = grdVoiceProfiles.ColumnInfos.Add("VoiceProfile");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "VoiceProfile";
			m_VoiceProfilesDS = wsVoice.GetVoiceProfiles(this);
			lVDataGridColumnInfo.comboDataSource = m_VoiceProfilesDS;
			lVDataGridColumnInfo.ValueMember = "vrp_ID";
			lVDataGridColumnInfo.DisplayMember = "VoiceProfile";
			lVDataGridColumnInfo.ValueColumnName = "usv_VoiceProfileID";
			lVDataGridColumnInfo.Width = 200;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdVoiceProfiles.ColumnInfos.Add("usv_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdVoiceProfiles.UniqueValues = "VoiceProfile";
			grdVoiceProfiles.UniqueViolationField = "VoiceProfile";
			grdVoiceProfiles.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsVoice wsVoice = null;
		}
	}

	private void FillVoiceProfileVersionsCombo()
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		try
		{
			WsVoice wsVoice = new WsVoice();
			DataSet dsFill = wsVoice.OpenVoiceProfileVersions(this);
			controlRoutines.FillCombo(cbVoiceProfileVersion, dsFill, "Description", "vve_ID");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsVoice wsVoice = null;
		}
	}

	public static int CopyUserInfo(int FromUserID, int[] ToUserID, ILVisionForm frm)
	{
		checked
		{
			int num3 = default;
			try
			{
				WsUsers wsUsers = new WsUsers();
				DataSet dataSet = wsUsers.OpenUserQueryBySecurityCode(FromUserID, "", frm);
				int j = default;
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					int num = ToUserID.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						DataSet ds = dataSet.Clone();
						DataSet dataSet2 = wsUsers.OpenUserQueryBySecurityCode(ToUserID[j], "", frm);
						if (dataSet2 != null && dataSet2.Tables.Count > 0)
						{
							ds.Merge(dataSet2);
							foreach (DataRow row in ds.Tables[0].Rows)
							{
								if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
								{
									row.Delete();
								}
							}
						}
						foreach (DataRow row2 in dataSet.Tables[0].Rows)
						{
							DataRow dataRow2 = ds.Tables[0].NewRow();
							int num2 = dataSet.Tables[0].Columns.Count - 1;
							for (j = 0; j <= num2; j++)
							{
								dataRow2[j] = RuntimeHelpers.GetObjectValue(row2[j]);
							}
							dataRow2["uqr_ID"] = DatasetTools.GetNextID(ds, "uqr_ID");
							dataRow2["uqr_UserID"] = ToUserID[j];
							ds.Tables[0].Rows.Add(dataRow2);
						}
						num3 += wsUsers.UpdateUserQuery(ref ds, frm);
					}
				}
				dataSet = wsUsers.GetUserListFormat(frm, FromUserID);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					int num4 = ToUserID.Length - 1;
					for (int i = 0; i <= num4; i++)
					{
						DataSet ds = dataSet.Clone();
						DataSet userListFormat = wsUsers.GetUserListFormat(frm, ToUserID[j]);
						if (userListFormat != null && userListFormat.Tables.Count > 0)
						{
							ds.Merge(userListFormat);
							foreach (DataRow row3 in ds.Tables[0].Rows)
							{
								if (row3.RowState != DataRowState.Deleted && row3.RowState != DataRowState.Detached)
								{
									row3.Delete();
								}
							}
						}
						foreach (DataRow row4 in dataSet.Tables[0].Rows)
						{
							DataRow dataRow2 = ds.Tables[0].NewRow();
							int num5 = dataSet.Tables[0].Columns.Count - 1;
							for (j = 0; j <= num5; j++)
							{
								dataRow2[j] = RuntimeHelpers.GetObjectValue(row4[j]);
							}
							dataRow2["ulf_ID"] = DatasetTools.GetNextID(ds, "ulf_ID");
							dataRow2["ulf_UserID"] = ToUserID[j];
							ds.Tables[0].Rows.Add(dataRow2);
						}
						num3 += wsUsers.UpdateUserQuery(ref ds, frm);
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
			return num3;
		}
	}

	private void CopyToUser_UserListFormat(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ParamUser paramUser = new ParamUser();
				paramUser.Selected = false;
				paramUser.UserInfo = null;
				if (CurrentID <= 0)
				{
					return;
				}
				WsUsers wsUsers = new WsUsers();
				DataSet userListFormat = wsUsers.GetUserListFormat(this, CurrentID);
				if (userListFormat == null || userListFormat.Tables.Count == 0 || userListFormat.Tables[0].Rows.Count == 0)
				{
					return;
				}
				string text = string.Empty;
				int num = lvCustomizeListView.SelectedItems.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						text += ", ";
					}
					text = Conversions.ToString(Operators.ConcatenateObject(text, lvCustomizeListView.SelectedItems[i].Tag));
				}
				DataSet dataSet = userListFormat.Clone();
				dataSet.Merge(userListFormat.Tables[0].Select("ulf_ID IN (" + text + ")"));
				userListFormat = dataSet;
				if (userListFormat == null || userListFormat.Tables.Count == 0 || userListFormat.Tables[0].Rows.Count == 0)
				{
					return;
				}
				userListFormat.AcceptChanges();
				FormCodes[] array = default;
				foreach (DataRow row in userListFormat.Tables[0].Rows)
				{
					array = ((array != null) ? ((FormCodes[])Utils.CopyArray(array, new FormCodes[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1])) : new FormCodes[1]);
					array[Microsoft.VisualBasic.Information.UBound(array)].FormID = Conversions.ToInteger(row["ulf_FormID"]);
					if (!row.IsNull("ulf_FormCode"))
					{
						array[Microsoft.VisualBasic.Information.UBound(array)].FormCode = Conversions.ToString(row["ulf_FormCode"]);
					}
					else
					{
						array[Microsoft.VisualBasic.Information.UBound(array)].FormCode = string.Empty;
					}
				}
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchUsers", 0, null, AllowMultiple: false, paramUser, enmExecuteAction.Add, modal: true);
				if (!paramUser.Selected)
				{
					return;
				}
				int num2 = 0;
				int num3 = Microsoft.VisualBasic.Information.UBound(paramUser.UserInfo);
				for (int i = 0; i <= num3; i++)
				{
					if (paramUser.UserInfo[i].UserID == CurrentID)
					{
						continue;
					}
					DataSet dsUserListFormat = wsUsers.GetUserListFormat(this, paramUser.UserInfo[i].UserID);
					if (dsUserListFormat != null && dsUserListFormat.Tables.Count > 0 && dsUserListFormat.Tables[0].Rows.Count > 0)
					{
						dataSet = dsUserListFormat.Clone();
						foreach (DataRow row2 in dsUserListFormat.Tables[0].Rows)
						{
							int num4 = array.Length - 1;
							for (int j = 0; j <= num4; j++)
							{
								if (Operators.ConditionalCompareObjectEqual(row2["ulf_FormID"], array[j].FormID, TextCompare: false) && ((row2.IsNull("ulf_FormCode") && Operators.CompareString(array[j].FormCode, string.Empty, TextCompare: false) == 0) || (!row2.IsNull("ulf_FormCode") && Operators.ConditionalCompareObjectEqual(row2["ulf_FormCode"], array[j].FormCode, TextCompare: false))))
								{
									dataSet.Merge(new DataRow[1] { row2 });
								}
							}
						}
						dsUserListFormat = dataSet;
					}
					if (dsUserListFormat != null && dsUserListFormat.Tables.Count > 0 && dsUserListFormat.Tables[0].Rows.Count > 0)
					{
						DataRow[] array2 = dsUserListFormat.Tables[0].Select();
						foreach (DataRow dataRow in array2)
						{
							dataRow.Delete();
						}
						wsUsers.UpdateUserListFormat(this, ref dsUserListFormat);
					}
					DataSet dsUserListFormat2 = userListFormat.Clone();
					foreach (DataRow row3 in userListFormat.Tables[0].Rows)
					{
						DataRow dataRow2 = dsUserListFormat2.Tables[0].NewRow();
						int num5 = row3.Table.Columns.Count - 1;
						for (int j = 0; j <= num5; j++)
						{
							dataRow2[j] = RuntimeHelpers.GetObjectValue(row3[j]);
						}
						dataRow2["ulf_UserID"] = paramUser.UserInfo[i].UserID;
						dsUserListFormat2.Tables[0].Rows.Add(dataRow2);
					}
					num2 += wsUsers.UpdateUserListFormat(this, ref dsUserListFormat2);
				}
				if (num2 > 0)
				{
					MessageBox.Show(GetFormMessage("UpdateDone"), GetFormMessage("ProductTitle").ToString(), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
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
				ControlRoutines controlRoutines = null;
				ParamUser paramUser = null;
			}
		}
	}

	private void CopyFromUser_UserListFormat(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (cboCopyUserQueries.SelectedValue == null)
				{
					return;
				}
				WsUsers wsUsers = new WsUsers();
				DataSet dataSet = wsUsers.OpenUserQueryBySecurityCode(Conversions.ToInteger(cboCopyUserQueries.SelectedValue), "", this);
				DataSet dataSet2 = dataSet.Clone();
				if (lvUserQueries.Tag != null)
				{
					dataSet2.Merge((DataSet)lvUserQueries.Tag);
					DataRow[] array = dataSet2.Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						if (dataRow.RowState != DataRowState.Deleted && dataRow.RowState != DataRowState.Detached)
						{
							dataRow.Delete();
						}
					}
				}
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					DataRow dataRow2 = dataSet2.Tables[0].NewRow();
					int num = dataSet.Tables[0].Columns.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						dataRow2[j] = RuntimeHelpers.GetObjectValue(row[j]);
					}
					dataRow2["uqr_ID"] = DatasetTools.GetNextID(dataSet2, "uqr_ID");
					dataRow2["uqr_UserID"] = CurrentID;
					dataSet2.Tables[0].Rows.Add(dataRow2);
				}
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillListview(lvUserQueries, dataSet2, "uqr_ID");
				lvUserQueries.Tag = dataSet2.Copy();
				dataSet = wsUsers.GetUserListFormat(this, Conversions.ToInteger(cboCopyUserQueries.SelectedValue));
				dataSet2 = dataSet.Clone();
				if (lvCustomizeListView.Tag != null)
				{
					dataSet2.Merge((DataSet)lvCustomizeListView.Tag);
					DataRow[] array2 = dataSet2.Tables[0].Select();
					foreach (DataRow dataRow in array2)
					{
						if (dataRow.RowState != DataRowState.Deleted && dataRow.RowState != DataRowState.Detached)
						{
							dataRow.Delete();
						}
					}
				}
				foreach (DataRow row2 in dataSet.Tables[0].Rows)
				{
					DataRow dataRow2 = dataSet2.Tables[0].NewRow();
					int num2 = dataSet.Tables[0].Columns.Count - 1;
					for (int j = 0; j <= num2; j++)
					{
						dataRow2[j] = RuntimeHelpers.GetObjectValue(row2[j]);
					}
					dataRow2["ulf_ID"] = DatasetTools.GetNextID(dataSet2, "ulf_ID");
					dataRow2["ulf_UserID"] = CurrentID;
					dataSet2.Tables[0].Rows.Add(dataRow2);
				}
				controlRoutines = new ControlRoutines();
				controlRoutines.FillListview(lvCustomizeListView, dataSet2, "ulf_ID");
				lvCustomizeListView.Tag = dataSet2.Copy();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}
}
