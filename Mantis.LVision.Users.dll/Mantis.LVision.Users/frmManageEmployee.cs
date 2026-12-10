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

public class frmManageEmployee : frmManageEmployee_Design
{
	private enum enmIdx
	{
		Employees,
		SkillsByEmployee,
		GroupsByEmployee
	}

	private int m_PersonID;

	public override LVLinklabel lnkPerson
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

	public override LVDataGrid grdEmployeeGroups
	{
		[CompilerGenerated]
		get
		{
			return base.grdEmployeeGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVDataGrid.DataGridComboFillEventHandler obj = grdEmployeeGroups_DataGridComboFill;
			LVDataGrid lVDataGrid = base.grdEmployeeGroups;
			if (lVDataGrid != null)
			{
				lVDataGrid.DataGridComboFill -= obj;
			}
			base.grdEmployeeGroups = value;
			lVDataGrid = base.grdEmployeeGroups;
			if (lVDataGrid != null)
			{
				lVDataGrid.DataGridComboFill += obj;
			}
		}
	}

	public override bool LV_OnInitToolBar()
	{
		try
		{
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvEmployees);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			LVToolbar lVToolbar = null;
		}
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			CUserTools.DefineGridSkillsByEmployee(this, CurrentID, grdSkillsByEmployee);
			DefineGridGroupsByEmployee();
			WsSchemas wsSchemas = new WsSchemas();
			grdSkillsByEmployee.InitializeGrid(this, wsSchemas.Open(this, "V_SkillsByEmployee"));
			grdEmployeeGroups.InitializeGrid(this, wsSchemas.Open(this, "V_GroupByEmployee"));
			lvColumnsInfo[] columnsInfo = new lvColumnsInfo[18]
			{
				new lvColumnsInfo(1, "Code", "tsk_Code", 70, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "CreateDate", "tsk_CreateTime", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "TransactionType", "Message", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(4, "Status", "MessageName", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(5, "Priority", "Priority", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(6, "Product", "ProductDescription", 160, HorizontalAlignment.Left),
				new lvColumnsInfo(7, "PackType", "ComboDescription", 130, HorizontalAlignment.Left),
				new lvColumnsInfo(8, "Quantity", "tsk_Quantity", 80, HorizontalAlignment.Left),
				new lvColumnsInfo(9, "SSCC", "tsk_SSCC", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(10, "FromLocation", "FromLocCode", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(11, "ToLocation", "tsk_ToLocationCode", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(12, "DestinationContainer", "ToSSCC", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(13, "TaskListCode", "tkl_Code", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(14, "CreateDate", "tkl_CreateDate", 70, HorizontalAlignment.Left),
				new lvColumnsInfo(15, "CreateUser", "CreateUser", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(16, "ExpectedUser", "ExpUser", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(17, "ActualUser", "ActualUser", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(18, "LogisticSite", "LogisticSite", 150, HorizontalAlignment.Left)
			};
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.DefineListView(lvwPendingTasks, columnsInfo);
			lvwPendingTasks.View = View.Details;
			InitializeManageForm(tbrMain, new LVMessage[11]
			{
				new LVMessage("Employee"),
				new LVMessage("UpdateDone"),
				new LVMessage("Specific"),
				new LVMessage("Manage"),
				new LVMessage("Craft"),
				new LVMessage("SkillsByEmployee"),
				new LVMessage("Skill"),
				new LVMessage("Status_Pending"),
				new LVMessage("Tasks"),
				new LVMessage("AbilityToExecute"),
				new LVMessage("Employees")
			}, "ManageEmployees");
			txtCraft.ReadOnly = true;
			txtName.ReadOnly = true;
			Text = GetFormMessage("Employee") + " - " + GetFormMessage("Manage");
			if (CurrentID > 0)
			{
				Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(" : ", LVDatasets[0].Tables[0].Rows[0]["Name"])));
			}
			grdSkillsByEmployee.CaptionText = GetFormMessage("SkillsByEmployee");
			cboLogisticUnit.ResetControls = new Control[1] { grdEmployeeGroups };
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
			ControlRoutines controlRoutines = null;
			WsSchemas wsSchemas = null;
			lvColumnsInfo[] columnsInfo = null;
		}
		return result;
	}

	public override DataSet[] LV_OnEmptyRecords()
	{
		DataSet[] array = new DataSet[3];
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillListview(lvwPendingTasks, wsSchemas.Open(this, "V_TaskSearch"));
			array[0] = wsSchemas.Open(this, "V_Employee");
			array[1] = wsSchemas.Open(this, "V_SkillsByEmployee");
			array[2] = wsSchemas.Open(this, "V_GroupByEmployee");
			grdSkillsByEmployee.InitializeGrid(this, array[1]);
			grdEmployeeGroups.InitializeGrid(this, array[2]);
			cboLogisticUnit.Enabled = true;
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
			ControlRoutines controlRoutines = null;
		}
	}

	public override DataSet[] LV_OnOpenRecords()
	{
		DataSet[] array = new DataSet[3];
		DataSet[] result = default;
		try
		{
			WsStock wsStock = new WsStock();
			DataSet dsData = wsStock.OpenPendingTasksByEmployee(CurrentID, this);
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillListview(lvwPendingTasks, dsData, "tsk_ID", bClear: true);
			WsUsers wsUsers = new WsUsers();
			array[0] = wsUsers.OpenEmployeeByID(CurrentID, this);
			array[1] = wsUsers.OpenSkillsByEmployee(CurrentID, this);
			array[2] = wsUsers.OpenEmployeeGroupByEmpID(CurrentID, this);
			grdSkillsByEmployee.InitializeGrid(this, array[1]);
			grdEmployeeGroups.InitializeGrid(this, array[2]);
			cboLogisticUnit.Enabled = false;
			Text = GetFormMessage("Employee") + " - " + GetFormMessage("Manage");
			Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(" : ", array[0].Tables[0].Rows[0]["Name"])));
			result = array;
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
			WsStock wsStock = null;
			ControlRoutines controlRoutines = null;
		}
		return result;
	}

	public override long LV_OnUpdateRecord(ref DataSet[] ds, ref int id)
	{
		int num = 0;
		checked
		{
			long result;
			try
			{
				if (Conversions.ToBoolean(NewLateBinding.LateGet(grdEmployeeGroups.DataSource, null, "HasErrors", new object[0], null, null, null)))
				{
					result = 0L;
				}
				else if (Conversions.ToBoolean(NewLateBinding.LateGet(grdSkillsByEmployee.DataSource, null, "haserrors", new object[0], null, null, null)))
				{
					result = 0L;
				}
				else
				{
					WsUsers wsUsers = new WsUsers();
					if (CurrentID == 0)
					{
						int personID = ((ParamPerson)ConstructParam).PersonInfo.PersonID;
						int craftID = ((ParamPerson)ConstructParam).PersonInfo.CraftID;
						foreach (DataRow row in ds[0].Tables[0].Rows)
						{
							row["emp_PersonID"] = personID;
							row["per_CraftID"] = craftID;
						}
						num += wsUsers.UpdateEmployee(ref ds[0], this);
						int num2 = Conversions.ToInteger(ds[0].Tables[0].Rows[0]["emp_ID"]);
						foreach (DataRow row2 in ds[1].Tables[0].Rows)
						{
							row2["ske_EmployeeID"] = num2;
						}
						foreach (DataRow row3 in ds[2].Tables[0].Rows)
						{
							row3["ebg_EmployeeID"] = num2;
						}
						num += wsUsers.UpdateSkillsByEmployee(ref ds[1], this);
						num += wsUsers.UpdateEmployeesByGroup(ref ds[2], this);
						id = num2;
					}
					else
					{
						num += wsUsers.UpdateEmployee(ref ds[0], this);
						num += wsUsers.UpdateSkillsByEmployee(ref ds[1], this);
						num += wsUsers.UpdateEmployeesByGroup(ref ds[2], this);
					}
					if (num > 0)
					{
						FireDataChanged("Employees");
					}
					result = num;
				}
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

	public override long LV_OnDeleteRecord(ref DataSet ds, ref int id)
	{
		long result = default;
		try
		{
			if (ds.Tables[0].Rows.Count > 0)
			{
				ds.Tables[0].Rows[0].Delete();
				WsUsers wsUsers = new WsUsers();
				int num = wsUsers.UpdateEmployee(ref ds, this);
				FireDataChanged("Employees");
				result = num;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnDeleteRecord", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUsers wsUsers = null;
		}
		return result;
	}

	public override DataSet LV_OnGetDatasetFromControls(DataSet ds, int index)
	{
		switch (index)
		{
		case 1:
			if (grdSkillsByEmployee.DataSource == null)
			{
				return null;
			}
			return ((DataSet)grdSkillsByEmployee.DataSource).Copy();
		case 2:
			if (grdEmployeeGroups.DataSource == null)
			{
				return null;
			}
			return ((DataSet)grdEmployeeGroups.DataSource).Copy();
		default:
			return null;
		}
	}

	private void lnkPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (Operators.CompareString(txtName.Text, string.Empty, TextCompare: false) != 0)
		{
			int id = ((CurrentID != 0) ? Conversions.ToInteger(LVDatasets[0].Tables[0].Rows[0]["emp_PersonID"]) : m_PersonID);
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManagePerson", id, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Add, modal: true);
		}
		else
		{
			m_PersonID = SelectPerson();
		}
	}

	private int SelectPerson()
	{
		try
		{
			ParamPerson paramPerson = new ParamPerson();
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchPerson", 0, null, AllowMultiple: false, paramPerson, enmExecuteAction.Add, modal: true);
			if (paramPerson.PersonInfo == null)
			{
				return 0;
			}
			txtCraft.Text = paramPerson.PersonInfo.CraftName;
			txtName.Text = paramPerson.PersonInfo.FirstName + " " + paramPerson.PersonInfo.LastName;
			txtName.ReadOnly = true;
			txtCraft.ReadOnly = true;
			ConstructParam = paramPerson;
			return paramPerson.PersonInfo.PersonID;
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
	}

	private void grdEmployeeGroups_DataGridComboFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			ControlRoutines controlRoutines = new ControlRoutines();
			DataSet dsFill = wsUsers.OpenEmployeeGroupByLS(this);
			controlRoutines.FillCombo(combo, dsFill, "egr_Code", "egr_ID", "egr_Name");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "grdEmployeeGroups_DataGridComboFill", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			WsUsers wsUsers = null;
			ControlRoutines controlRoutines = null;
		}
	}

	private void DefineGridGroupsByEmployee()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdEmployeeGroups.ColumnInfos.Add("ebg_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdEmployeeGroups.ColumnInfos.Add("ebg_EmployeeID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdEmployeeGroups.ColumnInfos.Add("ebg_GroupID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdEmployeeGroups.ColumnInfos.Add("GroupName");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.Width = 300;
			lVDataGridColumnInfo.MessageCode = "Group";
			lVDataGridColumnInfo.ValueColumnName = "ebg_GroupID";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdEmployeeGroups.ColumnInfos.Add("ebg_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdEmployeeGroups.UniqueValues = "GroupName";
			grdEmployeeGroups.UniqueViolationField = "GroupName";
			grdEmployeeGroups.UniqueViolationMessage = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}
}
