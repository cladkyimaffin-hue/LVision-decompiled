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

public class frmHosts : frmHosts_Design
{
	private readonly string HostType_PC;

	private readonly string HostType_RF;

	public override LVDataGrid grdHosts
	{
		[CompilerGenerated]
		get
		{
			return base.grdHosts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVDataGrid.RowDeletingEventHandler obj = grdHosts_RowDeleting;
			LVDataGrid.DataGridComboFillEventHandler obj2 = grdHosts_DataGridComboFill;
			LVDataGrid lVDataGrid = base.grdHosts;
			if (lVDataGrid != null)
			{
				lVDataGrid.RowDeleting -= obj;
				lVDataGrid.DataGridComboFill -= obj2;
			}
			base.grdHosts = value;
			lVDataGrid = base.grdHosts;
			if (lVDataGrid != null)
			{
				lVDataGrid.RowDeleting += obj;
				lVDataGrid.DataGridComboFill += obj2;
			}
		}
	}

	public frmHosts()
	{
		HostType_PC = "1";
		HostType_RF = "2";
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			CurrentID = 1;
			LVToolbar lVToolbar = new LVToolbar();
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			InitializeManageGridForm(tbrMain, grdHosts, new LVMessage[1]
			{
				new LVMessage("Hosts")
			}, "Hosts");
			Text = GetFormMessage("Hosts") + " - " + GetFormMessage("Manage");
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
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			return wsUsers.OpenHosts(this);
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

	public override long LV_OnUpdateRecord(ref DataSet ds, ref int id)
	{
		long result;
		try
		{
			id = 1;
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateHosts(this, ref ds);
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

	public override bool LV_OnValidateRecord(DataSet ds)
	{
		if (((DataSet)grdHosts.DataSource).Tables[0].HasErrors)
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
			LVDataGridColumnInfo lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_Name");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "Name";
			lVDataGridColumnInfo.Width = 220;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_IP");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "IP";
			lVDataGridColumnInfo.Width = 150;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_TypeID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("htt_Code");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsUsers wsUsers = new WsUsers();
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("HostTypeDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "Type";
			lVDataGridColumnInfo.comboDataSource = wsUsers.OpenHostTypes(this);
			lVDataGridColumnInfo.ValueMember = new object[2] { "htt_ID", "htt_Code" };
			lVDataGridColumnInfo.DisplayMember = "htt_Description";
			lVDataGridColumnInfo.ValueColumnName = new object[2] { "hst_TypeID", "htt_Code" };
			lVDataGridColumnInfo.Width = 100;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_PackLabelPrinter");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "Printer";
			lVDataGridColumnInfo.Width = 150;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_PackLabelID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsLabels wsLabels = new WsLabels();
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("PackLabel");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "LabelShipContainer";
			lVDataGridColumnInfo.comboDataSource = wsLabels.OpenPrintLabels(this, "6");
			lVDataGridColumnInfo.ValueMember = "prl_ID";
			lVDataGridColumnInfo.DisplayMember = "prl_Code";
			lVDataGridColumnInfo.DisplayMember2 = "prl_Description";
			lVDataGridColumnInfo.ValueColumnName = "hst_PackLabelID";
			lVDataGridColumnInfo.Width = 170;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_TerminalPointID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("TerminalPoint");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "ControlPoint";
			lVDataGridColumnInfo.ValueColumnName = "hst_TerminalPointID";
			lVDataGridColumnInfo.Width = 170;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdHosts.ColumnInfos.Add("hst_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdHosts.UniqueValues = new object[3] { "hst_Name", "hst_IP", "hst_TypeID" };
			grdHosts.UniqueViolationField = "hst_Name";
			grdHosts.UniqueViolationMessageCode = "ValueAlreadyExists";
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
			WsLabels wsLabels = null;
		}
	}

	private void grdHosts_RowDeleting(object sender, DataRowDeleteEventArgs e)
	{
		if (!e.Row.HasErrors)
		{
			e.Cancel = true;
		}
	}

	private void grdHosts_DataGridComboFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		try
		{
			if (Operators.CompareString(columnName, "TerminalPoint", TextCompare: false) == 0)
			{
				if (row.IsNull("htt_Code") || Operators.ConditionalCompareObjectNotEqual(row["htt_Code"], HostType_PC, TextCompare: false))
				{
					combo.Tag = null;
					combo.Clear();
				}
				else if (combo.Tag == null || !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(combo.Tag)) || !Operators.ConditionalCompareObjectEqual(combo.Tag, HostType_PC, TextCompare: false))
				{
					WsGate wsGate = new WsGate();
					DataSet dsFill = wsGate.OpenAdminTerminalPoint(this);
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.FillCombo(combo, dsFill, "apt_Code", "apt_ID", "apt_Description");
					combo.Tag = HostType_PC;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, null, this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
			WsGate wsGate = null;
		}
	}
}
