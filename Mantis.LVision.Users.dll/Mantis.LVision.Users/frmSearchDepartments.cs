using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmSearchDepartments : frmSearchDepartments_Design
{
	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			lvwDept.EditAssemply = "Mantis.LVision.Users";
			lvwDept.EditTypeName = "frmManageDepartments";
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvDepartments);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvNew, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvPrint, enmLVImage.lvHelp, enmLVImage.lvExit);
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[3]
			{
				new lvColumnsInfo(1, "", "cmd_ID", 0, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "Code", "cmd_Code", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "Description", "cmd_Description", 100, HorizontalAlignment.Left)
			};
			InitializeForm(lvwDept, arrColumns, "cmd_ID", "departments", new LVMessage[1]
			{
				new LVMessage("Departments")
			});
			Text = GetFormMessage("Departments") + " - " + GetFormMessage("Search");
			lvwDept.Caption = GetFormMessage("Departments");
			DoSearch();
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
			LVToolbar lVToolbar = null;
			lvColumnsInfo[] arrColumns = null;
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		DataSet departments = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			departments = wsUsers.GetDepartments(this);
			return departments;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnOpenRecord", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUsers wsUsers = null;
		}
		return departments;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateDepartments(this, ref ds);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnUpdateRecord", this);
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
			result = controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManageDepartments", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Edit);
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
}
