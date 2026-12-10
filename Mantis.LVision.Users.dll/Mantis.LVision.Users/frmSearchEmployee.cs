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

public class frmSearchEmployee : frmSearchEmployee_Design
{
	private DataSet m_dsEmployee;

	private DataSet m_dsSkillsByEmployee;

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			EnableExtraFrom = true;
			lvwSearchEmployee.EditAssemply = "Mantis.LVision.Users";
			lvwSearchEmployee.EditTypeName = "frmManageEmployee";
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvEmployees);
			if (ConstructParam is ParamEmployee)
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvSelect, enmLVImage.lvSeparator, enmLVImage.lvExit);
			}
			else
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvAppendSearch, enmLVImage.lvSeparator, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvExit);
			}
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[5]
			{
				new lvColumnsInfo(1, "Code", "per_Code", 80, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "FirstName", "Name", 160, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "HiredDate", "emp_HireDate", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(4, "Card", "emp_Card", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(5, "LogisticUnit", "LUDescription", 160, HorizontalAlignment.Left)
			};
			CUserTools.DefineGridSkillsByEmployee(this, CurrentID, grdSkillsByEmployee);
			WsSchemas wsSchemas = new WsSchemas();
			grdSkillsByEmployee.InitializeGrid(this, wsSchemas.Open(this, "V_SkillsByEmployee"));
			lvwSearchEmployee.View = View.Details;
			InitializeForm(lvwSearchEmployee, arrColumns, "emp_ID", "Employees", new LVMessage[9]
			{
				new LVMessage("Employees"),
				new LVMessage("UpdateDone"),
				new LVMessage("Specific"),
				new LVMessage("Manage"),
				new LVMessage("Search"),
				new LVMessage("Craft"),
				new LVMessage("SkillsByEmployee"),
				new LVMessage("TIP_EnterValue"),
				new LVMessage("Persons")
			});
			m_dsSkillsByEmployee = wsSchemas.Open(this, "V_SkillsByEmployee");
			grdSkillsByEmployee.InitializeGrid(this, m_dsSkillsByEmployee);
			grdSkillsByEmployee.CaptionText = GetFormMessage("SkillsByEmployee");
			Text = GetFormMessage("Employees") + " - " + GetFormMessage("Search");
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
			WsSchemas wsSchemas = null;
			LVToolbar lVToolbar = null;
			lvColumnsInfo[] arrColumns = null;
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		DataSet result = default;
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			DataSet dsCriteria = wsSchemas.Open(this, "V_SQLCriteria");
			DataSet dataSet = wsSchemas.Open(this, "V_Employee");
			if (Conversions.ToBoolean(NewLateBinding.LateGet(grdSkillsByEmployee.DataSource, null, "HasErrors", new object[0], null, null, null)))
			{
				result = dataSet;
				return result;
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			ControlRoutines controlRoutines2 = controlRoutines;
			DataSet dsHaving = null;
			controlRoutines2.AssignCriteriaFromFormData(this, dataSet, ref dsCriteria, ref dsHaving);
			WsUsers wsUsers = new WsUsers();
			m_dsEmployee = wsUsers.SearchEmployee(dsCriteria, Identity, this, ExtraFields, ExtraFrom, ExtraWhere);
			result = m_dsEmployee;
			return result;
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
			WsSchemas wsSchemas = null;
			ControlRoutines controlRoutines = null;
		}
		return result;
	}

	public override bool LV_OnDisplayRecord(int RowId)
	{
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManageEmployee", RowId, null, AllowMultiple: false, null, enmExecuteAction.Edit);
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
		bool result = default;
		return result;
	}

	public override bool LV_OnResetRecord()
	{
		ControlRoutines.ResetControl(tabSearchEmployee);
		lvwSearchEmployee.Items.Clear();
		staRecordsFound.Items[0].Text = string.Empty;
		grdSkillsByEmployee.InitializeGrid(this, m_dsSkillsByEmployee);
		return true;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateEmployee(ref ds, this);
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

	public override void OnMenuClick(object sender, object tag)
	{
		string left = tag.ToString().ToLower(CultureInfo.InvariantCulture);
		if (Operators.CompareString(left, "Select".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			if (ConstructParam is ParamEmployee)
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
				if (lvwSearchEmployee.SelectedItems == null || lvwSearchEmployee.SelectedItems.Count == 0)
				{
					return;
				}
				CEmployeeInfo[] array = new CEmployeeInfo[lvwSearchEmployee.SelectedItems.Count - 1 + 1];
				int num = lvwSearchEmployee.SelectedItems.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					DataRow dataRow = m_dsEmployee.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(lvwSearchEmployee.SelectedItems[i].Tag));
					if (dataRow != null)
					{
						array[i] = new CEmployeeInfo();
						array[i].EmployeeID = Conversions.ToInteger(dataRow["emp_ID"]);
						array[i].Code = Conversions.ToString(dataRow["per_Code"]);
						array[i].Name = Conversions.ToString(dataRow["Name"]);
					}
				}
				((ParamEmployee)ConstructParam).EmployeeInfo = array;
				((ParamEmployee)ConstructParam).Selected = true;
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
