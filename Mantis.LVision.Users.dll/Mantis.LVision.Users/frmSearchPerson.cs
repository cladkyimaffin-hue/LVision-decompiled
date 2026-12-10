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

public class frmSearchPerson : frmSearchPerson_Design
{
	private DataSet m_dsPerson;

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			lvwSearchPerson.EditAssemply = "Mantis.LVision.Users";
			lvwSearchPerson.EditTypeName = "frmManagePerson";
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvPersons);
			if (ConstructParam is ParamPerson)
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvAppendSearch, enmLVImage.lvSeparator, enmLVImage.lvSelect, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvSeparator, enmLVImage.lvExit);
				lvwSearchPerson.MultiSelect = false;
			}
			else
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvAppendSearch, enmLVImage.lvSeparator, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvExit);
				lvwSearchPerson.MultiSelect = true;
			}
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[6]
			{
				new lvColumnsInfo(1, "Code", "per_Code", 80, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "FirstName", "per_FirstName", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "LastName", "per_LastName", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(4, "Address", "per_Address", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(5, "Craft", "cra_Name", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(6, "Company", "cmp_FullName", 150, HorizontalAlignment.Left)
			};
			lvwSearchPerson.View = View.Details;
			InitializeForm(lvwSearchPerson, arrColumns, "per_ID", "Persons", new LVMessage[7]
			{
				new LVMessage("Person"),
				new LVMessage("UpdateDone"),
				new LVMessage("Specific"),
				new LVMessage("Manage"),
				new LVMessage("Search"),
				new LVMessage("Craft"),
				new LVMessage("Persons")
			});
			Text = GetFormMessage("Persons") + " - " + GetFormMessage("Search");
			if (ConstructParam is ParamPerson)
			{
				chkExternalLed.CheckState = CheckState.Unchecked;
				chkExternalLed.Enabled = false;
			}
			else
			{
				chkExternalLed.CheckState = CheckState.Indeterminate;
			}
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
		DataSet dsPerson = default;
		try
		{
			WsSchemas wsSchemas = new WsSchemas();
			DataSet dsCriteria = wsSchemas.Open(this, "V_SQLCriteria");
			DataSet dataSet = wsSchemas.Open(this, "V_SearchPerson");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["per_ID"] = 0;
			dataRow["per_DomainID"] = DomainID;
			dataSet.Tables[0].Rows.Add(dataRow);
			ControlRoutines controlRoutines = new ControlRoutines();
			ControlRoutines controlRoutines2 = controlRoutines;
			DataSet dsHaving = null;
			controlRoutines2.AssignCriteriaFromFormData(this, dataSet, ref dsCriteria, ref dsHaving);
			WsUsers wsUsers = new WsUsers();
			m_dsPerson = wsUsers.SearchPerson(dsCriteria, Identity, this);
			dsPerson = m_dsPerson;
			return dsPerson;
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
		return dsPerson;
	}

	public override bool LV_OnDisplayRecord(int RowId)
	{
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			if (ConstructParam is ParamPerson)
			{
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManagePerson", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Add, modal: true);
			}
			else
			{
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManagePerson", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Edit);
			}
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
		ControlRoutines.ResetControl(tabSearchPerson);
		lvwSearchPerson.Items.Clear();
		staRecordsFound.Items[0].Text = string.Empty;
		return true;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdatePerson(ref ds, this);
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
			if (ConstructParam is ParamPerson)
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
		try
		{
			if (lvwSearchPerson.SelectedItems == null || lvwSearchPerson.SelectedItems.Count == 0 || lvwSearchPerson.SelectedItems.Count != 1)
			{
				return;
			}
			DataRow dataRow = m_dsPerson.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(lvwSearchPerson.SelectedItems[0].Tag));
			if (dataRow != null)
			{
				CPersonInfo cPersonInfo = new CPersonInfo();
				cPersonInfo.PersonID = Conversions.ToInteger(dataRow["per_ID"]);
				cPersonInfo.Code = Conversions.ToString(dataRow["per_Code"]);
				cPersonInfo.FirstName = Conversions.ToString(dataRow["per_FirstName"]);
				cPersonInfo.LastName = Conversions.ToString(dataRow["per_LastName"]);
				if (dataRow.IsNull("per_CraftID"))
				{
					cPersonInfo.CraftID = 0;
				}
				else
				{
					cPersonInfo.CraftID = Conversions.ToInteger(dataRow["per_CraftID"]);
				}
				if (dataRow.IsNull("cra_Name"))
				{
					cPersonInfo.CraftName = string.Empty;
				}
				else
				{
					cPersonInfo.CraftName = Conversions.ToString(dataRow["cra_Name"]);
				}
				((ParamPerson)ConstructParam).PersonInfo = cPersonInfo;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "Select", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}
}
