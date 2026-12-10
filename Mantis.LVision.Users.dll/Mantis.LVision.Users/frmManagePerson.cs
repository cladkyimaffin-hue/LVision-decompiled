using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Combo;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmManagePerson : frmManagePerson_Design
{
	private enum enmIdx
	{
		Person,
		TransportMeans
	}

	public override LVCombobox cboSecurityCard
	{
		[CompilerGenerated]
		get
		{
			return base.cboSecurityCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyPressEventHandler value2 = cboSecurityCard_KeyPress;
			LVCombobox lVCombobox = base.cboSecurityCard;
			if (lVCombobox != null)
			{
				lVCombobox.KeyPress -= value2;
			}
			base.cboSecurityCard = value;
			lVCombobox = base.cboSecurityCard;
			if (lVCombobox != null)
			{
				lVCombobox.KeyPress += value2;
			}
		}
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvPersons);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
			DefineGridTransportMeans();
			WsSchemas wsSchemas = new WsSchemas();
			grdTransportMeans.InitializeGrid(this, wsSchemas.Open(this, "VGT_PersonTransportMean"));
			InitializeManageForm(tbrMain, new LVMessage[1]
			{
				new LVMessage("Persons")
			}, "ManageUsers");
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "OnInit", this);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			LVToolbar lVToolbar = null;
			WsSchemas wsSchemas = null;
		}
		return result;
	}

	public override DataSet[] LV_OnEmptyRecords()
	{
		DataSet[] array = new DataSet[2];
		try
		{
			WsUsers wsUsers = new WsUsers();
			wsUsers.OpenPersonDatasets(this, 0, ref array[0], ref array[1]);
			grdTransportMeans.InitializeGrid(this, array[1]);
			Text = GetFormMessage("Persons") + " - " + GetFormMessage("Manage");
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
			WsUsers wsUsers = null;
		}
	}

	public override DataSet[] LV_OnOpenRecords()
	{
		DataSet[] array = new DataSet[2];
		try
		{
			WsUsers wsUsers = new WsUsers();
			wsUsers.OpenPersonDatasets(this, CurrentID, ref array[0], ref array[1]);
			grdTransportMeans.InitializeGrid(this, array[1]);
			Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(GetFormMessage("Persons") + " - " + GetFormMessage("Manage") + " : ", array[0].Tables[0].Rows[0]["per_Code"]), " - "), array[0].Tables[0].Rows[0]["per_FirstName"]), " "), array[0].Tables[0].Rows[0]["per_LastName"]));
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
			WsUsers wsUsers = null;
		}
	}

	public override long LV_OnUpdateRecord(ref DataSet[] ds, ref int id)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			int num = wsUsers.UpdatePersonDatasets(this, ref ds[0], ref ds[1]);
			if (num > 0)
			{
				id = Conversions.ToInteger(ds[0].Tables[0].Rows[0]["per_ID"]);
				grdTransportMeans.ColumnInfos.get_Item((object)"ptm_PersonID").DefaultValue = Conversions.ToString(id);
				FireDataChanged("Persons");
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "OnUpdate", this);
			result = 0L;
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
		DataSet dataSet = default;
		return index switch
		{
			0 => null, 
			1 => ((DataSet)grdTransportMeans.DataSource).Copy(), 
			_ => dataSet, 
		};
	}

	public override bool LV_OnValidateRecord(DataSet[] ds)
	{
		if (ds[1].Tables[0].HasErrors)
		{
			Interaction.Beep();
			grdTransportMeans.Focus();
			return false;
		}
		return true;
	}

	private void DefineGridTransportMeans()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_PersonID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_TransportMeanID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			WsResources wsResources = new WsResources();
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("TransportMean");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.MessageCode = "TransportMean";
			lVDataGridColumnInfo.comboDataSource = wsResources.OpenTruck(this, Conversions.ToInteger(Mantis.LVision.Common.Constants.TMT_RoadVehicle));
			lVDataGridColumnInfo.ValueMember = "trk_ID";
			lVDataGridColumnInfo.DisplayMember = "trk_Code";
			lVDataGridColumnInfo.DisplayMember2 = "trk_Plate";
			lVDataGridColumnInfo.ValueColumnName = "ptm_TransportMeanID";
			lVDataGridColumnInfo.comboAssemblyName = "Mantis.LVision.Gate";
			lVDataGridColumnInfo.comboTypeName = "frmManageMOT";
			lVDataGridColumnInfo.Validation.Required = true;
			lVDataGridColumnInfo.Validation.MissingMessageCode = "ValueRequired";
			lVDataGridColumnInfo.Width = 220;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_DefaultLED");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.MessageCode = "DefaultValue";
			lVDataGridColumnInfo.Width = 120;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_TMSecurityNumber");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "SecurityNumber";
			lVDataGridColumnInfo.Width = 150;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdTransportMeans.ColumnInfos.Add("ptm_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdTransportMeans.UniqueValues = "ptm_TransportMeanID";
			grdTransportMeans.UniqueViolationField = "TransportMean";
			grdTransportMeans.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			WsResources wsResources = null;
		}
	}

	private void cboSecurityCard_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
			{
				Cursor = Cursors.WaitCursor;
				WsGate wsGate = new WsGate();
				DataSet dsFill = wsGate.OpenSecurityCard(this, cboSecurityCard.Text);
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillCombo(cboSecurityCard, dsFill, "scc_Code", "scc_ID");
				FillCombo.OpenCombo();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			Cursor = Cursors.Default;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			WsGate wsGate = null;
			ControlRoutines controlRoutines = null;
		}
	}
}
