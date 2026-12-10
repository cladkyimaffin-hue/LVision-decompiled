using System;
using System.Data;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmSkills : frmSkills_Design
{
	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			CurrentID = 1;
			LVToolbar lVToolbar = new LVToolbar();
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			InitializeManageGridForm(tbrMain, grdSkills, new LVMessage[4]
			{
				new LVMessage("Code"),
				new LVMessage("Description"),
				new LVMessage("Skills"),
				new LVMessage("Skill")
			}, "Skills");
			Text = GetFormMessage("Skills") + " - " + GetFormMessage("Manage");
			grdSkills.CaptionText = GetFormMessage("Skills");
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			LVToolbar lVToolbar = null;
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		DataSet result = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.OpenSkills(this);
			return result;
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
			WsUsers wsUsers = null;
		}
		return result;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds, ref int id)
	{
		long result = default;
		try
		{
			id = 1;
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateSkills(ref ds, this);
			return result;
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
			WsUsers wsUsers = null;
		}
		return result;
	}

	public override bool LV_OnValidateRecord(DataSet ds)
	{
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(grdSkills.DataSource, null, "Tables", new object[1] { 0 }, null, null, null), null, "HasErrors", new object[0], null, null, null)))
		{
			Interaction.Beep();
			return false;
		}
		return true;
	}

	public override void LV_OnDefineGrid()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("skl_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("skl_Code");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.Width = 100;
			lVDataGridColumnInfo.MessageCode = "Code";
			lVDataGridColumnInfo.Validation.Required = true;
			lVDataGridColumnInfo.Validation.MissingMessageCode = "ValueRequired";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("skl_Name");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.Width = 180;
			lVDataGridColumnInfo.MessageCode = "Description";
			lVDataGridColumnInfo.Validation.Required = true;
			lVDataGridColumnInfo.Validation.MissingMessageCode = "ValueRequired";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("skl_SkillGroupID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("skl_SkillTypeID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsUsers wsUsers = new WsUsers();
			lVDataGridColumnInfo = grdSkills.ColumnInfos.Add("MessageName");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.Width = 120;
			lVDataGridColumnInfo.MessageCode = "SkillType";
			lVDataGridColumnInfo.comboDataSource = wsUsers.OpenSkillTypes(this);
			lVDataGridColumnInfo.ValueMember = "skt_ID";
			lVDataGridColumnInfo.DisplayMember = "MessageName";
			lVDataGridColumnInfo.ValueColumnName = "skl_SkillTypeID";
			lVDataGridColumnInfo.IsVisible = true;
			grdSkills.UniqueValues = "skl_Code";
			grdSkills.UniqueViolationField = "skl_Code";
			grdSkills.UniqueViolationMessageCode = "ValueAlreadyExists";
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
			WsUsers wsUsers = null;
		}
	}
}
