using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class CUserTools
{
	public static void FillNodeOfUsers(LVBasicForm frm, LVTreeNode tvItem)
	{
		try
		{
			frm.Cursor = Cursors.WaitCursor;
			tvItem.Nodes.Clear();
			WsUsers wsUsers = new WsUsers();
			DataSet dataSet = wsUsers.ViewUsers(frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				string text = "";
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["usr_FirstName"])))
				{
					text = Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(row["usr_FirstName"], " ")));
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["usr_LastName"])))
				{
					text = Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(row["usr_LastName"], " ")));
				}
				LVTreeNode lVTreeNode = new LVTreeNode(tvItem, text, "Mantis.Lvision.Users", "UsersComponent", RuntimeHelpers.GetObjectValue(tvItem.Tag));
				lVTreeNode.ImageIndex = tvItem.ChildImageIndex;
				lVTreeNode.SelectedImageIndex = tvItem.ChildImageIndex;
				lVTreeNode.CurrentID = Conversions.ToInteger(row["usr_ID"]);
				lVTreeNode.DefaultAction = enmExecuteAction.Edit;
				lVTreeNode.ContextMenuActions = new int[1] { 2 };
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			frm.Cursor = Cursors.Default;
			throw;
		}
		finally
		{
			frm.Cursor = Cursors.Default;
			DataSet dataSet = null;
			WsUsers wsUsers = null;
		}
	}

	public static void FillNodeOfCategories(LVBasicForm frm, LVTreeNode tvItem)
	{
		try
		{
			frm.Cursor = Cursors.WaitCursor;
			tvItem.Nodes.Clear();
			WsUsers wsUsers = new WsUsers();
			DataSet userCategories = wsUsers.getUserCategories(frm);
			foreach (DataRow row in userCategories.Tables[0].Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["usc_Description"])))
				{
					LVTreeNode lVTreeNode = new LVTreeNode(tvItem, Conversions.ToString(row["usc_Description"]), "Mantis.Lvision.Users", "UsersComponent", RuntimeHelpers.GetObjectValue(tvItem.Tag));
					lVTreeNode.ImageIndex = tvItem.ChildImageIndex;
					lVTreeNode.SelectedImageIndex = tvItem.ChildImageIndex;
					lVTreeNode.DefaultAction = enmExecuteAction.Edit;
					lVTreeNode.CurrentID = Conversions.ToInteger(row["usc_ID"]);
					lVTreeNode.ContextMenuActions = new int[1] { 2 };
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			frm.Cursor = Cursors.Default;
			throw;
		}
		finally
		{
			frm.Cursor = Cursors.Default;
			WsUsers wsUsers = null;
			DataSet userCategories = null;
		}
	}

	public static void FillNodeOfDepartments(LVBasicForm frm, LVTreeNode tvItem)
	{
		try
		{
			frm.Cursor = Cursors.WaitCursor;
			tvItem.Nodes.Clear();
			WsUsers wsUsers = new WsUsers();
			DataSet departments = wsUsers.GetDepartments(frm);
			foreach (DataRow row in departments.Tables[0].Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["cmd_Description"])))
				{
					LVTreeNode lVTreeNode = new LVTreeNode(tvItem, Conversions.ToString(row["cmd_Description"]), "Mantis.Lvision.Users", "UsersComponent", RuntimeHelpers.GetObjectValue(tvItem.Tag));
					lVTreeNode.ImageIndex = tvItem.ChildImageIndex;
					lVTreeNode.SelectedImageIndex = tvItem.ChildImageIndex;
					lVTreeNode.CurrentID = Conversions.ToInteger(row["cmd_ID"]);
					lVTreeNode.DefaultAction = enmExecuteAction.Edit;
					lVTreeNode.ContextMenuActions = new int[1] { 2 };
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			frm.Cursor = Cursors.Default;
			throw;
		}
		finally
		{
			frm.Cursor = Cursors.Default;
			WsUsers wsUsers = null;
			DataSet departments = null;
		}
	}

	public static int ChangeGridIncrementSeed(DataSet ds, LVDataGrid grid)
	{
		if (ds.Tables[0].Rows.Count == 0)
		{
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdformrights", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"ucr_ID").IncrementSeed = -1;
				grid.ColumnInfos.get_Item((object)"ucr_ID").IncrementStep = -1;
				return 1;
			}
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdfieldrights", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"ufr_ID").IncrementSeed = -1;
				grid.ColumnInfos.get_Item((object)"ufr_ID").IncrementStep = -1;
				return 1;
			}
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grduserdepositors", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"usd_ID").IncrementSeed = -1;
				grid.ColumnInfos.get_Item((object)"usd_ID").IncrementStep = -1;
				return 1;
			}
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdvoiceprofiles", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"usv_ID").IncrementSeed = -1;
				grid.ColumnInfos.get_Item((object)"usv_ID").IncrementStep = -1;
				return 1;
			}
			if (grid.Name.Equals("grdDashboards", StringComparison.InvariantCultureIgnoreCase))
			{
				grid.ColumnInfos.get_Item((object)"ubr_ID").IncrementSeed = -1;
				grid.ColumnInfos.get_Item((object)"ubr_ID").IncrementStep = -1;
				return 1;
			}
		}
		int num = 0;
		int num2 = -1;
		foreach (DataRow row in ds.Tables[0].Rows)
		{
			if (!((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached)))
			{
				continue;
			}
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdformrights", TextCompare: false) == 0)
			{
				if (Operators.ConditionalCompareObjectGreater(num2, row["ucr_ID"], TextCompare: false))
				{
					num2 = Conversions.ToInteger(row["ucr_ID"]);
				}
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdfieldrights", TextCompare: false) == 0)
			{
				if (Operators.ConditionalCompareObjectGreater(num2, row["ufr_ID"], TextCompare: false))
				{
					num2 = Conversions.ToInteger(row["ufr_ID"]);
				}
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grduserdepositors", TextCompare: false) == 0)
			{
				if (Operators.ConditionalCompareObjectGreater(num2, row["usd_ID"], TextCompare: false))
				{
					num2 = Conversions.ToInteger(row["usd_ID"]);
				}
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdvoiceprofiles", TextCompare: false) == 0)
			{
				if (Operators.ConditionalCompareObjectGreater(num2, row["usv_ID"], TextCompare: false))
				{
					num2 = Conversions.ToInteger(row["usv_ID"]);
				}
			}
			else if (grid.Name.Equals("grdDashboards", StringComparison.InvariantCultureIgnoreCase) && Operators.ConditionalCompareObjectGreater(num2, row["ubr_ID"], TextCompare: false))
			{
				num2 = Conversions.ToInteger(row["ubr_ID"]);
			}
		}
		checked
		{
			if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdformrights", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"ucr_ID").IncrementSeed = num2 - 1;
				grid.ColumnInfos.get_Item((object)"ucr_ID").IncrementStep = -1;
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdfieldrights", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"ufr_ID").IncrementSeed = num2 - 1;
				grid.ColumnInfos.get_Item((object)"ufr_ID").IncrementStep = -1;
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grduserdepositors", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"usd_ID").IncrementSeed = num2 - 1;
				grid.ColumnInfos.get_Item((object)"usd_ID").IncrementStep = -1;
			}
			else if (Operators.CompareString(grid.Name.ToLower(CultureInfo.InvariantCulture), "grdvoiceprofiles", TextCompare: false) == 0)
			{
				grid.ColumnInfos.get_Item((object)"usv_ID").IncrementSeed = num2 - 1;
				grid.ColumnInfos.get_Item((object)"usv_ID").IncrementStep = -1;
			}
			else if (grid.Name.Equals("grdDashboards", StringComparison.InvariantCultureIgnoreCase))
			{
				grid.ColumnInfos.get_Item((object)"ubr_ID").IncrementSeed = num2 - 1;
				grid.ColumnInfos.get_Item((object)"ubr_ID").IncrementStep = -1;
			}
			return num2 - 1;
		}
	}

	public static void DefineGridSkillsByEmployee(LVBasicForm frm, int employeeID, LVDataGrid grd)
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grd.ColumnInfos.Add("ske_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grd.ColumnInfos.Add("ske_EmployeeID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(employeeID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grd.ColumnInfos.Add("ske_SkillID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.SearchField = true;
			lVDataGridColumnInfo.IsVisible = false;
			grd.UniqueValues = "ske_SkillID";
			grd.UniqueViolationField = "skl_Name";
			grd.UniqueViolationMessage = "ValueAlreadyExists";
			grd.UniqueViolationMessageCode = "ValueAlreadyExists";
			WsUsers wsUsers = new WsUsers();
			lVDataGridColumnInfo = grd.ColumnInfos.Add("skl_Name");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.comboDataSource = wsUsers.OpenSkills(frm);
			lVDataGridColumnInfo.ValueMember = "skl_ID";
			lVDataGridColumnInfo.DisplayMember = "skl_Name";
			lVDataGridColumnInfo.ValueColumnName = "ske_SkillID";
			lVDataGridColumnInfo.Width = 300;
			lVDataGridColumnInfo.MessageCode = "Skill";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grd.ColumnInfos.Add("ske_AbilityToExecute");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "AbilityToExecute";
			lVDataGridColumnInfo.SearchField = true;
			lVDataGridColumnInfo.Width = 160;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grd.ColumnInfos.Add("ske_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(frm.DomainID);
			lVDataGridColumnInfo.IsVisible = false;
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
}
