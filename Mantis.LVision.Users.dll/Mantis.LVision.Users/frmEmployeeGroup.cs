using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmEmployeeGroup : frmEmployeeGroup_Design
{
	private enum enmIdx
	{
		EmployeeGroup,
		EmployeeByGroup,
		OperationByGroup
	}

	public override LVButton btnAdd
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

	public override LVButton btnRemove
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

	public override bool LV_OnInitToolBar()
	{
		bool result;
		try
		{
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvCategories);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "LV_OnInitToolBar", this);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			LVToolbar lVToolbar = null;
		}
		return result;
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			lvColumnsInfo[] columnsInfo = new lvColumnsInfo[3]
			{
				new lvColumnsInfo(1, "Code", "per_Code", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "Employee", "Person", 200, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "EmployeeID", "ebg_EmployeeID", 0, HorizontalAlignment.Left)
			};
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.DefineListView(lvwEmployees, columnsInfo);
			lvwEmployees.View = View.Details;
			DefineGridOperationsByGroup();
			WsSchemas wsSchemas = new WsSchemas();
			grdOperations.InitializeGrid(this, wsSchemas.Open(this, "V_OperationsByGroup"));
			InitializeManageForm(tbrMain, new LVMessage[2]
			{
				new LVMessage("ProductTitle"),
				new LVMessage("EmployeeGroup")
			}, "EmployeeGroup");
			cboLogisticSite.ResetControls = new Control[1] { lvwEmployees };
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
			WsSchemas wsSchemas = null;
			ControlRoutines controlRoutines = null;
			lvColumnsInfo[] columnsInfo = null;
		}
		return result;
	}

	public override DataSet[] LV_OnOpenRecords()
	{
		DataSet[] array = new DataSet[3];
		try
		{
			WsUsers wsUsers = new WsUsers();
			DataSet OperationsByGroupDs = default;
			wsUsers.OpenEmployeeGroupDatasets(CurrentID, ref array[0], ref array[1], ref OperationsByGroupDs, this);
			array[2] = OperationsByGroupDs.Clone();
			array[2].Merge(OperationsByGroupDs.Tables[0].Select("", "Operation"));
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillListview(lvwEmployees, array[1], "ebg_ID");
			grdOperations.InitializeGrid(this, array[2]);
			cboLogisticSite.Enabled = false;
			Text = GetFormMessage("EmployeeGroup") + " - " + GetFormMessage("Manage");
			Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", array[0].Tables[0].Rows[0]["egr_Code"]), " - "), array[0].Tables[0].Rows[0]["egr_Name"])));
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
			ControlRoutines controlRoutines = null;
		}
	}

	public override DataSet[] LV_OnEmptyRecords()
	{
		DataSet[] array = new DataSet[3];
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			array[0] = wsSchemas.Open(this, "V_EmployeeGroup");
			DataRow dataRow = array[0].Tables[0].NewRow();
			dataRow["egr_ID"] = 0;
			dataRow["egr_LogisticSiteID"] = LogisticSiteID;
			dataRow["egr_DomainID"] = DomainID;
			array[0].Tables[0].Rows.Add(dataRow);
			array[1] = wsSchemas.Open(this, "V_EmployeesbyGroup");
			array[2] = wsSchemas.Open(this, "V_OperationsByGroup");
			grdOperations.InitializeGrid(this, array[2]);
			Text = GetFormMessage("EmployeeGroup") + " - " + GetFormMessage("Manage");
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

	public override DataSet LV_OnGetDatasetFromControls(DataSet ds, int index)
	{
		checked
		{
			switch (index)
			{
			case 0:
				return null;
			case 1:
			{
				DataRow[] array = ds.Tables[0].Select();
				foreach (DataRow dataRow in array)
				{
					bool flag = false;
					int num = lvwEmployees.Items.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						if (Operators.ConditionalCompareObjectEqual(dataRow["ebg_ID"], lvwEmployees.Items[j].Tag, TextCompare: false))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						dataRow.Delete();
					}
				}
				DataSet dataSet = ds.Copy();
				int num2 = -1;
				int num3 = lvwEmployees.Items.Count - 1;
				for (int j = 0; j <= num3; j++)
				{
					if (Operators.ConditionalCompareObjectLess(lvwEmployees.Items[j].Tag, 0, TextCompare: false))
					{
						DataRow dataRow = dataSet.Tables[0].NewRow();
						dataRow["ebg_ID"] = num2;
						dataRow["ebg_GroupID"] = CurrentID;
						dataRow["ebg_EmployeeID"] = Conversions.ToInteger(lvwEmployees.Items[j].SubItems[2].Text);
						dataRow["ebg_DomainID"] = DomainID;
						dataSet.Tables[0].Rows.Add(dataRow);
					}
					num2--;
				}
				return dataSet.Copy();
			}
			case 2:
				txtCode.Focus();
				return (DataSet)grdOperations.DataSource;
			default:
			{
				DataSet result = default;
				return result;
			}
			}
		}
	}

	public override long LV_OnUpdateRecord(ref DataSet[] ds, ref int id)
	{
		long result;
		try
		{
			if (((DataSet)grdOperations.DataSource).HasErrors)
			{
				result = 0L;
			}
			else
			{
				WsUsers wsUsers = new WsUsers();
				int num = wsUsers.UpdateEmployeeGroupDatasets(ref ds[0], ref ds[1], ref ds[2], this);
				if (num > 0)
				{
					id = Conversions.ToInteger(ds[0].Tables[0].Rows[0]["egr_ID"]);
					grdOperations.ColumnInfos.get_Item((object)"obg_GroupID").DefaultValue = Conversions.ToString(id);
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

	public override bool LV_OnResetRecord()
	{
		bool result = default;
		return result;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		SelectEmployee();
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			if (lvwEmployees.SelectedItems != null)
			{
				while (lvwEmployees.SelectedItems.Count > 0)
				{
					lvwEmployees.SelectedItems[0].Remove();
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

	private bool SelectEmployee()
	{
		bool result = false;
		checked
		{
			try
			{
				ParamEmployee paramEmployee = new ParamEmployee();
				paramEmployee.Selected = false;
				paramEmployee.EmployeeInfo = null;
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchEmployee", 0, null, AllowMultiple: false, paramEmployee, enmExecuteAction.Add, modal: true);
				if (paramEmployee.Selected)
				{
					int num = Information.UBound(paramEmployee.EmployeeInfo);
					for (int i = 0; i <= num; i++)
					{
						bool flag = false;
						int num2 = lvwEmployees.Items.Count - 1;
						for (int j = 0; j <= num2; j++)
						{
							if (Conversions.ToInteger(lvwEmployees.Items[j].SubItems[2].Text) == paramEmployee.EmployeeInfo[i].EmployeeID)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							LVListView.LVListViewItem lVListViewItem = new LVListView.LVListViewItem();
							lVListViewItem.Text = paramEmployee.EmployeeInfo[i].Code;
							lVListViewItem.SubItems.Add(paramEmployee.EmployeeInfo[i].Name);
							lVListViewItem.SubItems.Add(Conversions.ToString(paramEmployee.EmployeeInfo[i].EmployeeID));
							lVListViewItem.Tag = -1;
							lvwEmployees.Items.Add(lVListViewItem);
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
				ParamEmployee paramEmployee = null;
				ControlRoutines controlRoutines = null;
			}
		}
	}

	private void DefineGridOperationsByGroup()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdOperations.ColumnInfos.Add("obg_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdOperations.ColumnInfos.Add("obg_GroupID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdOperations.ColumnInfos.Add("obg_OperationID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsStock wsStock = new WsStock();
			DataSet dataSet = wsStock.OpenOperations(this);
			DataSet dataSet2 = dataSet.Clone();
			dataSet2.Merge(dataSet.Tables[0].Select(string.Empty, "trt_Code ASC"));
			lVDataGridColumnInfo = grdOperations.ColumnInfos.Add("Operation");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.Width = 200;
			lVDataGridColumnInfo.comboDataSource = dataSet2;
			lVDataGridColumnInfo.ValueMember = "trt_ID";
			lVDataGridColumnInfo.DisplayMember = "trt_Code";
			lVDataGridColumnInfo.DisplayMember2 = "Message";
			lVDataGridColumnInfo.ValueColumnName = "obg_OperationID";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdOperations.ColumnInfos.Add("obg_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdOperations.UniqueValues = "Operation";
			grdOperations.UniqueViolationField = "Operation";
			grdOperations.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = null;
			WsStock wsStock = null;
		}
	}
}
