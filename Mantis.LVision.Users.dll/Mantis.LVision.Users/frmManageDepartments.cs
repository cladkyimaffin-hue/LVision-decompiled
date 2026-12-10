using System;
using System.Data;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmManageDepartments : frmManageDepartments_Design
{
	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvDepartments);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvDelete, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			InitializeManageForm(tbrMain, new LVMessage[2]
			{
				new LVMessage("Departments"),
				new LVMessage("Manage")
			}, "departments");
			Text = GetFormMessage("Departments") + " - " + GetFormMessage("Manage");
			if (CurrentID > 0)
			{
				Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", LVDatasets[0].Tables[0].Rows[0]["cmd_Code"]), " - "), LVDatasets[0].Tables[0].Rows[0]["cmd_Description"])));
			}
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
		}
		return result;
	}

	public override DataSet LV_OnEmptyRecord()
	{
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			DataSet dataSet = wsSchemas.Open(this, "V_CompanyDepartment");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["cmd_ID"] = 1;
			dataRow["cmd_DomainID"] = DomainID;
			dataRow["cmd_Code"] = " ";
			dataSet.Tables[0].Rows.Add(dataRow);
			return dataSet;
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

	public override DataSet LV_OnOpenRecord()
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			DataSet departmentFromId = wsUsers.GetDepartmentFromId(this, CurrentID);
			Text = GetFormMessage("Departments") + " - " + GetFormMessage("Manage");
			if (CurrentID > 0)
			{
				Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", departmentFromId.Tables[0].Rows[0]["cmd_Code"]), " - "), departmentFromId.Tables[0].Rows[0]["cmd_Description"])));
			}
			return departmentFromId;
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

	public override long LV_OnDeleteRecord(ref DataSet ds, ref int id)
	{
		if (ds.Tables[0].Rows.Count > 0)
		{
			ds.Tables[0].Rows[0].Delete();
			return LV_OnUpdateRecord(ref ds, ref id);
		}
		long result = default;
		return result;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds, ref int id)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			int num = wsUsers.UpdateDepartments(this, ref ds);
			if (num > 0)
			{
				id = Conversions.ToInteger(ds.Tables[0].Rows[0]["cmd_ID"]);
			}
			result = num;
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
}
