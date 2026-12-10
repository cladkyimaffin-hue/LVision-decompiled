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

public class frmSearchEmployeeGroup : frmSearchEmployeeGroup_Design
{
	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			LVToolbar lVToolbar = new LVToolbar();
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[3]
			{
				new lvColumnsInfo(1, "Code", "egr_Code", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "Description", "egr_Name", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "LogisticSite", "LogisticSite", 150, HorizontalAlignment.Left)
			};
			InitializeForm(LvwSearch, arrColumns, "egr_ID", "EmployeeGroup", new LVMessage[1]
			{
				new LVMessage("EmployeeGroups")
			});
			Text = GetFormMessage("EmployeeGroups") + " - " + GetFormMessage("Search");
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
		try
		{
			WsUsers wsUsers = new WsUsers();
			return wsUsers.OpenEmployeeGroup(this);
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
		}
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateEmployeeGroup(ref ds, this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnUpdateRecord", this);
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
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			return controlRoutines.ShowFormFromAssembly(this, "Mantis.Lvision.Users", "frmEmployeeGroup", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			ControlRoutines controlRoutines = null;
		}
	}
}
