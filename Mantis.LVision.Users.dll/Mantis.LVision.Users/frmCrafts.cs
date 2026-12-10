using System;
using System.Data;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmCrafts : frmCrafts_Design
{
	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			CurrentID = 1;
			LVToolbar lVToolbar = new LVToolbar();
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			InitializeManageGridForm(tbrMain, grdCrafts, new LVMessage[4]
			{
				new LVMessage("Code"),
				new LVMessage("Description"),
				new LVMessage("Crafts"),
				new LVMessage("Craft")
			}, "Crafts");
			Text = GetFormMessage("Crafts") + " - " + GetFormMessage("Manage");
			grdCrafts.CaptionText = GetFormMessage("Crafts");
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

	public override void LV_OnDefineGrid()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("cra_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("cra_Code");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.Width = 100;
			lVDataGridColumnInfo.MessageCode = "Code";
			lVDataGridColumnInfo.Validation.Required = true;
			lVDataGridColumnInfo.Validation.MissingMessageCode = "ValueRequired";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("cra_Name");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.Width = 180;
			lVDataGridColumnInfo.MessageCode = "Description";
			lVDataGridColumnInfo.Validation.Required = true;
			lVDataGridColumnInfo.Validation.MissingMessageCode = "ValueRequired";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("cra_CraftGroupID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("cra_CraftTypeID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsUsers wsUsers = new WsUsers();
			lVDataGridColumnInfo = grdCrafts.ColumnInfos.Add("MessageName");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.Width = 120;
			lVDataGridColumnInfo.MessageCode = "CraftType";
			lVDataGridColumnInfo.comboDataSource = wsUsers.OpenCraftTypes(this);
			lVDataGridColumnInfo.ValueMember = "crt_ID";
			lVDataGridColumnInfo.DisplayMember = "MessageName";
			lVDataGridColumnInfo.ValueColumnName = "cra_CraftTypeID";
			lVDataGridColumnInfo.IsVisible = true;
			grdCrafts.UniqueValues = "cra_Code";
			grdCrafts.UniqueViolationField = "cra_Code";
			grdCrafts.UniqueViolationMessageCode = "ValueAlreadyExists";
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
			LVDataGridColumnInfo lVDataGridColumnInfo = null;
		}
	}

	public override DataSet LV_OnOpenRecord()
	{
		DataSet result = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.OpenCrafts(this);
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
			result = wsUsers.UpdateCrafts(ref ds, this);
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
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(grdCrafts.DataSource, null, "Tables", new object[1] { 0 }, null, null, null), null, "HasErrors", new object[0], null, null, null)))
		{
			Interaction.Beep();
			return false;
		}
		return true;
	}
}
