using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmSearchUsers : frmSearchUsers_Design
{
	private DataSet m_dsUsers;

	private DataSet m_dsUserCategories;

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			EnableExtraFrom = true;
			lvwUsers.EditAssemply = "Mantis.LVision.Users";
			lvwUsers.EditTypeName = "frmManageUsers";
			MasterTable = "V_Users";
			Identity = "usr_ID";
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvUser);
			if (ConstructParam is ParamUser)
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSelect, enmLVImage.lvSeparator, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			}
			else
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvReset, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvPrint, enmLVImage.lvHelp, enmLVImage.lvExit);
			}
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[6]
			{
				new lvColumnsInfo(1, "FirstName", "usr_FirstName", 110, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "LastName", "usr_LastName", 110, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "Address", "usr_Address", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(4, "Login", "usr_Login", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(5, "Department", "cmd_Description", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(6, "LogisticSite", "LogisticSite", 220, HorizontalAlignment.Left)
			};
			InitializeForm(lvwUsers, arrColumns, "usr_ID", "Users", new LVMessage[1]
			{
				new LVMessage("Users")
			});
			Text = GetFormMessage("Users") + " - " + GetFormMessage("Search");
			lvwUsers.Caption = GetFormMessage("Users");
			if (DatasetExtensions.IsEmpty(m_dsUserCategories))
			{
				WsUsers wsUsers = new WsUsers();
				m_dsUserCategories = wsUsers.getUserCategories(this);
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillCombo(cboUserCategory, m_dsUserCategories, "usc_Code", "usc_ID", "usc_Description");
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnInit", this);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			LVToolbar lVToolbar = null;
			lvColumnsInfo[] arrColumns = null;
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		WsUsers wsUsers = new WsUsers();
		WsSchemas wsSchemas = new WsSchemas();
		try
		{
			DataSet dsCriteria = wsSchemas.Open(this, "V_SQLCriteria");
			DataSet dsData = wsSchemas.Open(this, "V_Users");
			ControlRoutines controlRoutines = new ControlRoutines();
			DataSet dsHaving = null;
			controlRoutines.AssignCriteriaFromFormData(this, dsData, ref dsCriteria, ref dsHaving);
			m_dsUsers = wsUsers.SearchUser(dsCriteria, Identity, this, ExtraFields, ExtraFrom, ExtraWhere);
			return m_dsUsers;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			wsUsers = null;
		}
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateUsers(this, ref ds);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			result = 0L;
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUsers wsUsers = null;
		}
		return result;
	}

	public override bool LV_OnDisplayRecord(int RowId)
	{
		bool result = default;
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			result = controlRoutines.ShowFormFromAssembly(this, "Mantis.Lvision.Users", "frmManageUsers", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Edit);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnDisplayRecord", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
		}
		return result;
	}

	public override bool LV_OnResetRecord()
	{
		ControlRoutines.ResetControl(tabSearchUser);
		lvwUsers.Items.Clear();
		staRecordsFound.Items[0].Text = string.Empty;
		return true;
	}

	public override void OnMenuClick(object sender, object tag)
	{
		string left = tag.ToString().ToLower(CultureInfo.InvariantCulture);
		if (Operators.CompareString(left, "Select".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			if (ConstructParam is ParamUser)
			{
				DoSelect();
				Close();
			}
		}
		else
		{
			base.OnMenuClick(RuntimeHelpers.GetObjectValue(sender), RuntimeHelpers.GetObjectValue(tag));
		}
	}

	private void DoSelect()
	{
		checked
		{
			try
			{
				if (lvwUsers.SelectedItems == null || lvwUsers.SelectedItems.Count == 0)
				{
					return;
				}
				CUserInfo[] array = new CUserInfo[lvwUsers.SelectedItems.Count - 1 + 1];
				int num = lvwUsers.SelectedItems.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					DataRow dataRow = m_dsUsers.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(lvwUsers.SelectedItems[i].Tag));
					if (dataRow != null)
					{
						array[i] = new CUserInfo();
						array[i].UserID = Conversions.ToInteger(dataRow["usr_ID"]);
						array[i].FirstName = Conversions.ToString(dataRow["usr_FirstName"]);
						array[i].LastName = Conversions.ToString(dataRow["usr_LastName"]);
						array[i].Login = Conversions.ToString(dataRow["usr_Login"]);
					}
				}
				((ParamUser)ConstructParam).UserInfo = array;
				((ParamUser)ConstructParam).Selected = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "Select", this);
				ProjectData.ClearProjectError();
			}
		}
	}
}
