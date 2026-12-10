using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.LVForms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Resources.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmManageCategories : frmManageCategories_Design
{
	private enum enmIdx
	{
		UserCategories,
		UserRoles,
		FormRights,
		FieldRights,
		Dashboard
	}

	private struct FieldInfo
	{
		public string FieldName;

		public string TableName;

		public string MessageCode;

		public string Text;
	}

	private struct FieldInfoCache
	{
		public string AssemblyName;

		public string ClassName;

		public FieldInfo[] Info;
	}

	private bool m_InLoading;

	private DataSet[] m_arrDS;

	private int[] m_arrRightsValues;

	private string m_GroupMessageCode;

	private bool m_bCheckLvwOnEnter;

	private bool m_bCustomUncheck;

	private bool m_bUpdateDone;

	private DataSet m_dsActions;

	private DataSet m_dsFormGroups;

	private int m_CurrentFormID;

	private FieldInfoCache[] m_FieldInfoCache;

	[SpecialName]
	private int _0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init;

	public override LVCheckBox chkAllDashboard
	{
		[CompilerGenerated]
		get
		{
			return base.chkAllDashboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAllDashboard_CheckedChanged;
			LVCheckBox lVCheckBox = base.chkAllDashboard;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			base.chkAllDashboard = value;
			lVCheckBox = base.chkAllDashboard;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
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

	public override LVListView lvwFormGroups
	{
		[CompilerGenerated]
		get
		{
			return base.lvwFormGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lvwFormGroups_SelectedIndexChanged;
			ItemCheckEventHandler value3 = lvwFormGroups_ItemCheck;
			LVListView lVListView = base.lvwFormGroups;
			if (lVListView != null)
			{
				lVListView.SelectedIndexChanged -= value2;
				lVListView.ItemCheck -= value3;
			}
			base.lvwFormGroups = value;
			lVListView = base.lvwFormGroups;
			if (lVListView != null)
			{
				lVListView.SelectedIndexChanged += value2;
				lVListView.ItemCheck += value3;
			}
		}
	}

	public override LVDataGrid grdFormRights
	{
		[CompilerGenerated]
		get
		{
			return base.grdFormRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVDataGrid.DataGridComboFillEventHandler obj = grdFormRights_DataGridComboFill;
			EventHandler value2 = grdFormRights_Leave;
			LVDataGrid.ColumnChangingEventHandler obj2 = grdFormRights_ColumnChanging;
			LVDataGrid.RowDeletingEventHandler obj3 = grdFormRights_RowDeleting;
			LVDataGrid.CellChangedEventHandler obj4 = grdFormRights_CellChanged;
			LVDataGrid lVDataGrid = base.grdFormRights;
			if (lVDataGrid != null)
			{
				lVDataGrid.DataGridComboFill -= obj;
				lVDataGrid.Leave -= value2;
				lVDataGrid.ColumnChanging -= obj2;
				lVDataGrid.RowDeleting -= obj3;
				lVDataGrid.CellChanged -= obj4;
			}
			base.grdFormRights = value;
			lVDataGrid = base.grdFormRights;
			if (lVDataGrid != null)
			{
				lVDataGrid.DataGridComboFill += obj;
				lVDataGrid.Leave += value2;
				lVDataGrid.ColumnChanging += obj2;
				lVDataGrid.RowDeleting += obj3;
				lVDataGrid.CellChanged += obj4;
			}
		}
	}

	public override LVDataGrid grdFieldRights
	{
		[CompilerGenerated]
		get
		{
			return base.grdFieldRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVDataGrid.RowDeletedEventHandler obj = grdFieldRights_RowDeleted;
			LVDataGrid.RowChangingEventHandler obj2 = grdFieldRights_RowChanging;
			LVDataGrid.RowChangedEventHandler obj3 = grdFieldRights_RowChanged;
			LVDataGrid.DataGridComboFillEventHandler obj4 = grdFieldRights_DataGridComboFill;
			LVDataGrid lVDataGrid = base.grdFieldRights;
			if (lVDataGrid != null)
			{
				lVDataGrid.RowDeleted -= obj;
				lVDataGrid.RowChanging -= obj2;
				lVDataGrid.RowChanged -= obj3;
				lVDataGrid.DataGridComboFill -= obj4;
			}
			base.grdFieldRights = value;
			lVDataGrid = base.grdFieldRights;
			if (lVDataGrid != null)
			{
				lVDataGrid.RowDeleted += obj;
				lVDataGrid.RowChanging += obj2;
				lVDataGrid.RowChanged += obj3;
				lVDataGrid.DataGridComboFill += obj4;
			}
		}
	}

	public frmManageCategories()
	{
		Closing += frmManageCategories_Closing;
		m_InLoading = false;
		m_arrDS = new DataSet[5];
		m_arrRightsValues = new int[7] { 1, 2, 4, 8, 16, 32, 64 };
		m_bCheckLvwOnEnter = false;
		m_bCustomUncheck = false;
		m_bUpdateDone = false;
		m_CurrentFormID = 0;
		m_FieldInfoCache = null;
	}

	public override bool LV_OnInitToolBar()
	{
		try
		{
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvCategories);
			lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvReset, enmLVImage.lvSeparator, enmLVImage.lvHelp, enmLVImage.lvExit);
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
			Cursor = Cursors.WaitCursor;
			WsUsers wsUsers = new WsUsers();
			m_dsActions = wsUsers.OpenActions(this);
			m_dsFormGroups = wsUsers.OpenFormGroups(this);
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.DefineListView(lvUserGroups, new lvColumnsInfo[3]
			{
				new lvColumnsInfo(1, "FirstName", "usr_FirstName", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "LastName", "usr_LastName", 120, HorizontalAlignment.Left),
				new lvColumnsInfo(3, "Login", "usr_Login", 150, HorizontalAlignment.Left)
			});
			lvUserGroups.View = View.Details;
			DefineGridFormRights();
			DefineGridFieldRights();
			DefineGridDashboard();
			WsSchemas wsSchemas = new WsSchemas();
			grdFormRights.InitializeGrid(this, wsSchemas.Open(this, "V_FormUserRights"));
			m_arrDS[3] = wsSchemas.Open(this, "V_FieldUserRights");
			m_arrDS[3].Tables[0].Columns.Add("_AccessRight", typeof(string));
			grdFieldRights.InitializeGrid(this, m_arrDS[3]);
			DataSet dataSet = wsSchemas.Open(this, "LV_UserCategoryDboardRights");
			dataSet.Tables[0].Columns.Add("Dashboard", typeof(string), Conversions.ToString(20));
			grdDashboard.InitializeGrid(this, dataSet);
			m_CurrentFormID = 0;
			controlRoutines.DefineListView(lvwFormGroups, new lvColumnsInfo[1]
			{
				new lvColumnsInfo(1, "Group", "GroupDescription", 140, HorizontalAlignment.Left)
			});
			lvwFormGroups.View = View.Details;
			InitializeManageForm(tbrMain, new LVMessage[14]
			{
				new LVMessage("ProductTitle"),
				new LVMessage("CodeNotFound"),
				new LVMessage("Categories"),
				new LVMessage("Storage"),
				new LVMessage("Order"),
				new LVMessage("Stock"),
				new LVMessage("LED_ReadOnly"),
				new LVMessage("Invisible"),
				new LVMessage("Repack"),
				new LVMessage("ValueAlreadyExists"),
				new LVMessage("Product"),
				new LVMessage("Receipt"),
				new LVMessage("Task"),
				new LVMessage("Manage")
			}, "categories");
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
			ControlRoutines controlRoutines = null;
			WsSchemas wsSchemas = null;
		}
		return result;
	}

	public override DataSet[] LV_OnEmptyRecords()
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			wsUsers.OpenUserCategoriesDatasets(CurrentID, ref m_arrDS[0], ref m_arrDS[1], ref m_arrDS[2], ref m_arrDS[3], ref m_arrDS[4], this);
			DataRow dataRow = m_arrDS[0].Tables[0].NewRow();
			dataRow["usc_ID"] = CurrentID;
			dataRow["usc_DomainID"] = DomainID;
			m_arrDS[0].Tables[0].Rows.Add(dataRow);
			if (!m_arrDS[3].Tables[0].Columns.Contains("_AccessRight"))
			{
				m_arrDS[3].Tables[0].Columns.Add("_AccessRight", typeof(string));
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.FillListview(lvwFormGroups, m_dsFormGroups, "GroupDescription");
			AssignRightsToAllForms(m_arrDS[2], bNoRightsForAllForms: true);
			grdDashboard.InitializeGrid(this, m_arrDS[4]);
			DataSet dataSet = m_arrDS[2].Clone();
			dataSet.Merge(m_arrDS[2].Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("GroupDescription = '", lvwFormGroups.Items[0].Tag), '\''))));
			grdFormRights.InitializeGrid(this, dataSet);
			grdFieldRights.InitializeGrid(this, m_arrDS[3].Clone());
			m_CurrentFormID = 0;
			lvUserGroups.Items.Clear();
			CheckGroups();
			Text = GetFormMessage("Categories") + " - " + GetFormMessage("Manage");
			return m_arrDS;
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
			WsUsers wsUsers = null;
		}
	}

	public override DataSet[] LV_OnOpenRecords()
	{
		DataSet[] array = new DataSet[5];
		checked
		{
			try
			{
				if (ConstructParam != null && ConstructParam is cCopyCategory)
				{
					CurrentID = ((cCopyCategory)ConstructParam).SourceID;
				}
				WsUsers wsUsers = new WsUsers();
				wsUsers.OpenUserCategoriesDatasets(CurrentID, ref m_arrDS[0], ref m_arrDS[1], ref m_arrDS[2], ref m_arrDS[3], ref m_arrDS[4], this);
				if (ConstructParam != null && ConstructParam is cCopyCategory)
				{
					CopyCategory(m_arrDS, CurrentID, ref ((cCopyCategory)ConstructParam).NewID);
					CurrentID = ((cCopyCategory)ConstructParam).NewID;
					grdFormRights.ColumnInfos.get_Item((object)"ucr_CategoryID").DefaultValue = Conversions.ToString(CurrentID);
					grdFieldRights.ColumnInfos.get_Item((object)"ufr_CategoryID").DefaultValue = Conversions.ToString(CurrentID);
				}
				if (!m_arrDS[3].Tables[0].Columns.Contains("_AccessRight"))
				{
					m_arrDS[3].Tables[0].Columns.Add("_AccessRight", typeof(string));
				}
				foreach (DataRow row in m_arrDS[3].Tables[0].Rows)
				{
					if (!row.IsNull("ufr_AccessRight"))
					{
						if (Operators.ConditionalCompareObjectEqual(row["ufr_AccessRight"], 0, TextCompare: false))
						{
							row["_AccessRight"] = GetFormMessage("LED_ReadOnly");
						}
						else if (!Operators.ConditionalCompareObjectEqual(row["ufr_AccessRight"], 1, TextCompare: false) && Operators.ConditionalCompareObjectEqual(row["ufr_AccessRight"], 2, TextCompare: false))
						{
							row["_AccessRight"] = GetFormMessage("Invisible");
						}
					}
				}
				DataRow[] array2 = m_arrDS[3].Tables[0].Select();
				foreach (DataRow dataRow in array2)
				{
					if (!dataRow.IsNull("ufr_AccessRight") && Operators.ConditionalCompareObjectEqual(dataRow["ufr_AccessRight"], 1, TextCompare: false))
					{
						dataRow.Delete();
					}
				}
				if (ConstructParam == null)
				{
					m_arrDS[3].AcceptChanges();
					m_arrDS[4].AcceptChanges();
				}
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.FillListview(lvwFormGroups, m_dsFormGroups, "GroupDescription");
				SetDefaultValuesToCheckBoxes(AssignRightsToAllForms(m_arrDS[2], bNoRightsForAllForms: false));
				if (m_arrDS[2].Tables[0].Rows.Count == 0)
				{
					grdFormRights.InitializeGrid(this, m_arrDS[2].Clone());
				}
				grdDashboard.InitializeGrid(this, m_arrDS[4]);
				CheckGroups();
				FixFieldRightsDataset();
				grdFieldRights.InitializeGrid(this, m_arrDS[3].Clone());
				m_CurrentFormID = 0;
				if (m_arrDS[1].Tables[0].Rows.Count > 0)
				{
					controlRoutines.FillListview(lvUserGroups, m_arrDS[1], "uro_UserID");
				}
				int num = m_arrDS.Length - 1;
				for (int j = 0; j <= num; j++)
				{
					array[j] = m_arrDS[j].Copy();
				}
				Text = GetFormMessage("Categories") + " - " + GetFormMessage("Manage");
				Text = Conversions.ToString(Operators.ConcatenateObject(Text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" : ", array[0].Tables[0].Rows[0]["usc_Code"]), " - "), array[0].Tables[0].Rows[0]["usc_Description"])));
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
	}

	public override bool LV_OnSetDatasetToControls(DataSet ds)
	{
		if (ds.Tables[0].TableName.Equals("LV_UserCategoryDboardRights", StringComparison.InvariantCultureIgnoreCase))
		{
			grdDashboard.InitializeGrid(this, ds);
			return false;
		}
		return base.LV_OnSetDatasetToControls(ds);
	}

	public override DataSet LV_OnGetDatasetFromControls(DataSet ds, int index)
	{
		switch (index)
		{
		case 0:
			return null;
		case 1:
			GetUsersOfCategoryDataset();
			if (m_arrDS[1] == null)
			{
				return null;
			}
			return m_arrDS[1].Copy();
		case 2:
			if (m_arrDS[2] == null)
			{
				return null;
			}
			return m_arrDS[2].Copy();
		case 3:
			if (m_arrDS[3] == null)
			{
				return null;
			}
			return m_arrDS[3].Copy();
		case 4:
			return ((DataSet)grdDashboard.DataSource).Copy();
		default:
		{
			DataSet result = default;
			return result;
		}
		}
	}

	public override bool LV_OnValidateRecord(DataSet[] ds)
	{
		if (Conversions.ToBoolean(NewLateBinding.LateGet(grdDashboard.DataSource, null, "HasErrors", new object[0], null, null, null)))
		{
			tabUserCategories.SelectedIndex = 3;
			return false;
		}
		return true;
	}

	public override long LV_OnUpdateRecord(ref DataSet[] ds, ref int id)
	{
		long result;
		try
		{
			DatasetTools.SetForeignID(ref ds[1], "uro_CategoryID", CurrentID);
			DatasetTools.SetForeignID(ref ds[2], "ucr_CategoryID", CurrentID);
			DatasetTools.SetForeignID(ref ds[3], "ufr_CategoryID", CurrentID);
			DatasetTools.SetForeignID(ref ds[4], "udr_UserCategoryID", CurrentID);
			WsUsers wsUsers = new WsUsers();
			int num = wsUsers.UpdateUserCategoriesDatasets(ref ds[0], ref ds[1], ref ds[2], ref ds[3], ref ds[4], this);
			if (num > 0)
			{
				m_bUpdateDone = true;
				id = Conversions.ToInteger(ds[0].Tables[0].Rows[0]["usc_ID"]);
				if (ConstructParam != null && ConstructParam is cCopyCategory)
				{
					ConstructParam = null;
				}
			}
			if (grdFormRights.DataSource != null && ((DataSet)grdFormRights.DataSource).Tables[0].Rows.Count > 0 && ((DataSet)grdFormRights.DataSource).HasChanges())
			{
				((DataSet)grdFormRights.DataSource).AcceptChanges();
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

	private void CopyCategory(DataSet[] arrDS, int SourceID, ref int NewID)
	{
		try
		{
			DataRow sourceRow = arrDS[0].Tables[0].Rows.Find(SourceID);
			DataRow dataRow = DatasetTools.CopyRow(ref arrDS[0], ref sourceRow);
			dataRow["usc_Code"] = DBNull.Value;
			NewID = Conversions.ToInteger(dataRow["usc_ID"]);
			arrDS[0].Tables[0].Rows.Add(dataRow);
			CopyRelatedToCategory(ref arrDS, SourceID, NewID);
			DeleteCategory(arrDS, SourceID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void CopyRelatedToCategory(ref DataSet[] arrDS, int SourceID, int NewID)
	{
		checked
		{
			try
			{
				arrDS[1] = arrDS[1].Clone();
				DataRow[] array = arrDS[2].Tables[0].Select("ucr_CategoryID = " + Conversions.ToString(SourceID));
				for (int i = 0; i < array.Length; i++)
				{
					DataRow sourceRow = array[i];
					DataRow dataRow = DatasetTools.CopyRow(ref arrDS[2], ref sourceRow);
					dataRow["ucr_CategoryID"] = NewID;
					arrDS[2].Tables[0].Rows.Add(dataRow);
				}
				DataRow[] array2 = arrDS[3].Tables[0].Select("ufr_CategoryID = " + Conversions.ToString(SourceID));
				for (int j = 0; j < array2.Length; j++)
				{
					DataRow sourceRow = array2[j];
					DataRow dataRow = DatasetTools.CopyRow(ref arrDS[3], ref sourceRow);
					dataRow["ufr_CategoryID"] = NewID;
					arrDS[3].Tables[0].Rows.Add(dataRow);
				}
				DataRow[] array3 = arrDS[4].Tables[0].Select("udr_UserCategoryID = " + Conversions.ToString(SourceID));
				for (int k = 0; k < array3.Length; k++)
				{
					DataRow sourceRow = array3[k];
					DataRow dataRow = DatasetTools.CopyRow(ref arrDS[4], ref sourceRow);
					dataRow["udr_UserCategoryID"] = NewID;
					arrDS[4].Tables[0].Rows.Add(dataRow);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	private void DeleteCategory(DataSet[] arrDS, int id)
	{
		checked
		{
			try
			{
				DataRow dataRow = arrDS[0].Tables[0].Rows.Find(id);
				if (dataRow != null)
				{
					dataRow.Delete();
					dataRow.AcceptChanges();
				}
				DataRow[] array = arrDS[2].Tables[0].Select("ucr_CategoryID = " + Conversions.ToString(id));
				for (int i = 0; i < array.Length; i++)
				{
					dataRow = array[i];
					dataRow.Delete();
					dataRow.AcceptChanges();
				}
				DataRow[] array2 = arrDS[3].Tables[0].Select("ufr_CategoryID = " + Conversions.ToString(id));
				for (int j = 0; j < array2.Length; j++)
				{
					dataRow = array2[j];
					dataRow.Delete();
					dataRow.AcceptChanges();
				}
				DataRow[] array3 = arrDS[4].Tables[0].Select("udr_UserCategoryID = " + Conversions.ToString(id));
				for (int k = 0; k < array3.Length; k++)
				{
					dataRow = array3[k];
					dataRow.Delete();
					dataRow.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	private void chkAllDashboard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllDashboard.Checked)
			{
				grdDashboard.ReadOnly = true;
				if (((DataSet)grdDashboard.DataSource).Tables[0].Rows.Count > 0)
				{
					DataRow[] array = ((DataSet)grdDashboard.DataSource).Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						dataRow.Delete();
					}
					grdDashboard.InitializeGrid(this, (DataSet)grdDashboard.DataSource);
					grdDashboard.ReadOnly = true;
				}
			}
			else
			{
				grdDashboard.ReadOnly = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "chkAllDashboard_CheckedChanged", this);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			SelectUsers();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "btnAdd_Click", this);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			if (lvUserGroups.SelectedItems != null)
			{
				while (lvUserGroups.SelectedItems.Count > 0)
				{
					lvUserGroups.SelectedItems[0].Remove();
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

	private void lvwFormGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool flag = true;
		checked
		{
			try
			{
				m_bCustomUncheck = false;
				m_CurrentFormID = 0;
				grdFieldRights.InitializeGrid(this, m_arrDS[3].Clone());
				grdFieldRights.Enabled = false;
				if (lvwFormGroups.SelectedItems.Count <= 0)
				{
					return;
				}
				m_GroupMessageCode = Conversions.ToString(lvwFormGroups.SelectedItems[0].Tag);
				if (m_arrDS[2] == null)
				{
					return;
				}
				DataRow[] rows = m_arrDS[2].Tables[0].Select("GroupDescription = '" + m_GroupMessageCode + "'");
				DataSet dataSet = m_arrDS[2].Clone();
				dataSet.Merge(rows);
				SetDefaultValuesToCheckBoxes(dataSet);
				if (lvwFormGroups.SelectedItems[0].Checked)
				{
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						int num = m_arrRightsValues.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (Operators.ConditionalCompareObjectEqual(Operators.AndObject(row["ucr_AccessRight"], m_arrRightsValues[i]), m_arrRightsValues[i], TextCompare: false))
							{
								switch (m_arrRightsValues[i])
								{
								case 1:
									row["rRead"] = 1;
									break;
								case 2:
									row["rAdd"] = 1;
									break;
								case 4:
									row["rEdit"] = 1;
									break;
								case 8:
									row["rDelete"] = 1;
									break;
								case 16:
									row["rPrint"] = 1;
									break;
								case 32:
									row["rExport"] = 1;
									break;
								case 64:
									row["rExportManage"] = 1;
									break;
								}
							}
							else
							{
								switch (m_arrRightsValues[i])
								{
								case 1:
									row["rRead"] = 0;
									break;
								case 2:
									row["rAdd"] = 0;
									break;
								case 4:
									row["rEdit"] = 0;
									break;
								case 8:
									row["rDelete"] = 0;
									break;
								case 16:
									row["rPrint"] = 0;
									break;
								case 32:
									row["rExport"] = 0;
									break;
								case 64:
									row["rExportManage"] = 0;
									break;
								}
							}
						}
					}
				}
				else if (!lvwFormGroups.SelectedItems[0].Checked)
				{
					foreach (DataRow row2 in dataSet.Tables[0].Rows)
					{
						int num2 = m_arrRightsValues.Length - 1;
						for (int i = 0; i <= num2; i++)
						{
							if (Operators.ConditionalCompareObjectEqual(Operators.AndObject(row2["ucr_AccessRight"], m_arrRightsValues[i]), m_arrRightsValues[i], TextCompare: false))
							{
								switch (m_arrRightsValues[i])
								{
								case 1:
									row2["rRead"] = 1;
									break;
								case 2:
									row2["rAdd"] = 1;
									break;
								case 4:
									row2["rEdit"] = 1;
									break;
								case 8:
									row2["rDelete"] = 1;
									break;
								case 16:
									row2["rPrint"] = 1;
									break;
								case 32:
									row2["rExport"] = 1;
									break;
								case 64:
									row2["rExportManage"] = 1;
									break;
								}
							}
							else
							{
								switch (m_arrRightsValues[i])
								{
								case 1:
									row2["rRead"] = 0;
									break;
								case 2:
									row2["rAdd"] = 0;
									break;
								case 4:
									row2["rEdit"] = 0;
									break;
								case 8:
									row2["rDelete"] = 0;
									break;
								case 16:
									row2["rPrint"] = 0;
									break;
								case 32:
									row2["rExport"] = 0;
									break;
								case 64:
									row2["rExportManage"] = 0;
									break;
								}
							}
						}
					}
				}
				CUserTools.ChangeGridIncrementSeed(m_arrDS[2], grdFormRights);
				grdFormRights.InitializeGrid(this, dataSet);
				grdFormRights.CaptionText = Conversions.ToString(lvwFormGroups.SelectedItems[0].Tag);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "lvwFormGroups_SelectedIndexChanged", this);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void lvwFormGroups_ItemCheck(object sender, ItemCheckEventArgs e)
	{
		int try0001_dispatch = -1;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					if (m_InLoading)
					{
						return;
					}
					if (m_bCustomUncheck)
					{
						e.NewValue = CheckState.Unchecked;
						m_bCustomUncheck = false;
						return;
					}
					break;
				case 53:
					break;
				}
				WsUsers wsUsers = new WsUsers();
				lvwFormGroups.Items[e.Index].Selected = true;
				m_GroupMessageCode = Conversions.ToString(lvwFormGroups.SelectedItems[0].Tag);
				if (m_arrDS[2] != null)
				{
					DataRow[] rows = m_arrDS[2].Tables[0].Select("GroupDescription = '" + m_GroupMessageCode + "'");
					DataSet dataSet = m_arrDS[2].Clone();
					dataSet.Merge(rows);
					SetDefaultValuesToCheckBoxes(dataSet);
					if (e.NewValue == CheckState.Checked)
					{
						CheckOrUncheckAll(dataSet, bCheck: true);
						lvwFormGroups.SelectedItems[0].ForeColor = Color.Blue;
						m_arrDS[2].Merge(dataSet);
					}
					else if (e.NewValue == CheckState.Unchecked)
					{
						CheckOrUncheckAll(dataSet, bCheck: false);
						lvwFormGroups.SelectedItems[0].ForeColor = Color.Gray;
						m_arrDS[2].Merge(dataSet);
					}
					CUserTools.ChangeGridIncrementSeed(m_arrDS[2], grdFormRights);
					grdFormRights.InitializeGrid(this, dataSet);
					grdFormRights.CaptionText = Conversions.ToString(lvwFormGroups.SelectedItems[0].Tag);
				}
				break;
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ProjectData.SetProjectError(ex);
				ArgumentOutOfRangeException ex2 = ex;
				ProjectData.ClearProjectError();
				try0001_dispatch = 53;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception pex = ex3;
				CException.Message(pex, "lvwFormGroups_ItemCheck", this);
				ProjectData.ClearProjectError();
				break;
			}
		}
	}

	private void grdFormRights_DataGridComboFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		try
		{
			if (Operators.CompareString(columnName.ToLower(CultureInfo.InvariantCulture), "FormDescription".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
			{
				combo.Items.Clear();
				WsUsers wsUsers = new WsUsers();
				if (Operators.CompareString(m_GroupMessageCode, "", TextCompare: false) != 0)
				{
					DataSet dsFill = wsUsers.OpenFormsByGroup(m_GroupMessageCode, this);
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.FillCombo(combo, dsFill, "FormDescription", new object[1] { "frm_ID" });
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "grdFormRights_DataGridComboFill", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
			WsUsers wsUsers = null;
		}
	}

	private void grdFormRights_Leave(object sender, EventArgs e)
	{
		DataRow[] array = new DataRow[1];
		try
		{
			if (!grdFieldRights.Focused)
			{
				SendKeys.SendWait("{RIGHT}");
			}
			foreach (DataRow row in ((DataSet)grdFormRights.DataSource).Tables[0].Rows)
			{
				if (((uint)(0 - (((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached)) ? 1 : 0)) & (uint)row.RowState) != 0)
				{
					row["ucr_AccessRight"] = 0;
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rRead"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rRead"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rRead"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 1);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rAdd"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rAdd"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rAdd"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 2);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rEdit"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rEdit"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rEdit"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 4);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rDelete"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rDelete"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rDelete"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 8);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rPrint"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rPrint"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rPrint"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 16);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rExport"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rExport"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rExport"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 32);
					}
					if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["rExportManage"], 0, TextCompare: false), Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["rExportManage"])))))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 0);
					}
					else if (Operators.ConditionalCompareObjectEqual(row["rExportManage"], 1, TextCompare: false))
					{
						DataRow dataRow2;
						(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 64);
					}
					if (row.RowState == DataRowState.Added)
					{
						row["GroupDescription"] = m_GroupMessageCode;
					}
					array[0] = row;
					m_arrDS[2].Merge(array);
				}
				else if (row.RowState == DataRowState.Deleted)
				{
					array[0] = row;
					m_arrDS[2].Merge(array);
				}
			}
			AdjustGroupColor((DataSet)grdFormRights.DataSource);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "grdFormRights_Leave", this);
			ProjectData.ClearProjectError();
		}
	}

	private void grdFieldRights_RowDeleted(object sender, DataRowChangeEventArgs e)
	{
		try
		{
			foreach (DataRow row in m_arrDS[3].Tables[0].Rows)
			{
				if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached && Operators.ConditionalCompareObjectEqual(e.Row["ufr_ID", DataRowVersion.Original], row["ufr_ID"], TextCompare: false))
				{
					row.Delete();
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdFieldRights_RowChanging(object sender, DataRowChangeEventArgs e)
	{
	}

	private void grdFieldRights_RowChanged(object sender, DataRowChangeEventArgs e)
	{
		if (_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init, ref lockTaken);
			if (_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init.State == 0)
			{
				_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init.State = 2;
				_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress = 0;
			}
			else if (_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress_0024Init);
			}
		}
		if (_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress == 1)
		{
			return;
		}
		checked
		{
			try
			{
				_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress = 1;
				if (e.Action == DataRowAction.Add)
				{
					if (!e.Row.IsNull("ufr_FieldName"))
					{
						DataRow row = e.Row;
						row["ufr_ID"] = DatasetTools.GetNextID(m_arrDS[3], "ufr_ID");
						if (row.IsNull("ufr_MessageCode") && !row.IsNull("FieldDescription"))
						{
							row["ufr_FieldDescription"] = RuntimeHelpers.GetObjectValue(row["FieldDescription"]);
						}
						m_arrDS[3].Tables[0].ImportRow(row);
					}
					return;
				}
				if (e.Action == DataRowAction.Change)
				{
					foreach (DataRow row2 in m_arrDS[3].Tables[0].Rows)
					{
						if (row2.RowState != DataRowState.Deleted && row2.RowState != DataRowState.Detached && Operators.ConditionalCompareObjectEqual(e.Row["ufr_ID"], row2["ufr_ID"], TextCompare: false))
						{
							int num = row2.Table.Columns.Count - 1;
							for (int i = 0; i <= num; i++)
							{
								if (Operators.CompareString(row2.Table.Columns[i].ColumnName, "_AccessRight", TextCompare: false) != 0)
								{
								}
								row2[i] = RuntimeHelpers.GetObjectValue(e.Row[i]);
							}
							if (row2.IsNull("ufr_MessageCode") && !row2.IsNull("FieldDescription"))
							{
								row2["ufr_FieldDescription"] = RuntimeHelpers.GetObjectValue(row2["FieldDescription"]);
							}
						}
					}
					return;
				}
				if (e.Action != DataRowAction.Delete)
				{
					return;
				}
				foreach (DataRow row3 in m_arrDS[3].Tables[0].Rows)
				{
					if (row3.RowState != DataRowState.Deleted && row3.RowState != DataRowState.Detached && Operators.ConditionalCompareObjectEqual(e.Row["ufr_ID", DataRowVersion.Original], row3["ufr_ID"], TextCompare: false))
					{
						row3.Delete();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				_0024STATIC_0024grdFieldRights_RowChanged_002420211C1281FD_0024RowChangedInProgress = 0;
			}
		}
	}

	private void grdFormRights_ColumnChanging(object sender, DataColumnChangeEventArgs e)
	{
		try
		{
			switch (e.Column.ColumnName.ToLower(CultureInfo.InvariantCulture))
			{
			case "rread":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 0, TextCompare: false))
				{
					e.Row["radd"] = 0;
					e.Row["redit"] = 0;
					e.Row["rdelete"] = 0;
					e.Row["rprint"] = 0;
					e.Row["rexport"] = 0;
					e.Row["rexportManage"] = 0;
				}
				break;
			case "radd":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			case "redit":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			case "rdelete":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			case "rprint":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			case "rexport":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			case "rexportmanage":
				if (Operators.ConditionalCompareObjectEqual(e.ProposedValue, 1, TextCompare: false))
				{
					e.Row["rread"] = 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "grdFormRights_ColumnChanging", this);
			ProjectData.ClearProjectError();
		}
	}

	private void grdFormRights_RowDeleting(object sender, DataRowDeleteEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmManageCategories_Closing(object sender, CancelEventArgs e)
	{
		tbrMain.Focus();
	}

	private void DefineGridFormRights()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("ucr_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("ucr_CategoryID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("ucr_FormID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("ucr_AccessRight");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = "0";
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("FormDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "Form";
			lVDataGridColumnInfo.Width = 130;
			lVDataGridColumnInfo.IsReadOnly = true;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rRead");
			lVDataGridColumnInfo.MessageCode = "acc_Read";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rAdd");
			lVDataGridColumnInfo.MessageCode = "acc_Create";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rEdit");
			lVDataGridColumnInfo.MessageCode = "acc_Update";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rDelete");
			lVDataGridColumnInfo.MessageCode = "acc_Delete";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rPrint");
			lVDataGridColumnInfo.MessageCode = "acc_Print";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rExport");
			lVDataGridColumnInfo.MessageCode = "acc_Export";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("rExportManage");
			lVDataGridColumnInfo.MessageCode = "acc_ExportManage";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_CheckBox;
			lVDataGridColumnInfo.Width = 70;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("GroupDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFormRights.ColumnInfos.Add("ucr_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdFormRights.UniqueValues = "ucr_FormID";
			grdFormRights.UniqueViolationField = "FormDescription";
			grdFormRights.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private DataSet CheckOrUncheckAll(DataSet ds, bool bCheck)
	{
		checked
		{
			DataSet result = default;
			try
			{
				if (bCheck)
				{
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						row["ucr_AccessRight"] = 0;
						int num = ds.Tables[0].Columns.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							switch (ds.Tables[0].Columns[i].ColumnName.ToLower(CultureInfo.InvariantCulture))
							{
							case "rread":
							{
								row["rRead"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 1);
								break;
							}
							case "radd":
							{
								row["rAdd"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 2);
								break;
							}
							case "redit":
							{
								row["rEdit"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 4);
								break;
							}
							case "rdelete":
							{
								row["rDelete"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 8);
								break;
							}
							case "rprint":
							{
								row["rPrint"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 16);
								break;
							}
							case "rexport":
							{
								row["rExport"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 32);
								break;
							}
							case "rexportmanage":
							{
								row["rExportManage"] = 1;
								DataRow dataRow2;
								(dataRow2 = row)["ucr_AccessRight"] = Operators.AddObject(dataRow2["ucr_AccessRight"], 64);
								break;
							}
							}
						}
					}
				}
				else if (!bCheck)
				{
					foreach (DataRow row2 in ds.Tables[0].Rows)
					{
						int num2 = ds.Tables[0].Columns.Count - 1;
						for (int i = 0; i <= num2; i++)
						{
							switch (ds.Tables[0].Columns[i].ColumnName.ToLower(CultureInfo.InvariantCulture))
							{
							case "rread":
								row2["rRead"] = 0;
								break;
							case "radd":
								row2["rAdd"] = 0;
								break;
							case "redit":
								row2["rEdit"] = 0;
								break;
							case "rdelete":
								row2["rDelete"] = 0;
								break;
							case "rprint":
								row2["rPrint"] = 0;
								break;
							case "rexport":
								row2["rExport"] = 0;
								break;
							case "rexportmanage":
								row2["rExportManage"] = 0;
								break;
							}
						}
						row2["ucr_AccessRight"] = 0;
					}
				}
				result = ds;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "CheckOrUncheckAll_Function", this);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void GetUsersOfCategoryDataset()
	{
		checked
		{
			try
			{
				int num;
				if (CurrentID <= 0)
				{
					WsSchemas wsSchemas = new WsSchemas();
					m_arrDS[1] = wsSchemas.Open(this, "V_UserRoleInfo");
					num = 1;
					int num2 = lvUserGroups.Items.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						DataRow dataRow = m_arrDS[1].Tables[0].NewRow();
						dataRow["uro_UserID"] = Conversions.ToInteger(lvUserGroups.Items[i].Tag);
						dataRow["uro_CategoryID"] = CurrentID;
						dataRow["uro_ID"] = num;
						dataRow["usr_Code"] = "A";
						dataRow["uro_DomainID"] = DomainID;
						m_arrDS[1].Tables[0].Rows.Add(dataRow);
						num++;
					}
					return;
				}
				num = 0;
				foreach (DataRow row in m_arrDS[1].Tables[0].Rows)
				{
					if (row.RowState != DataRowState.Deleted && Conversions.ToInteger(row["uro_ID"]) > num)
					{
						num = Conversions.ToInteger(row["uro_ID"]);
					}
				}
				num++;
				int num3 = lvUserGroups.Items.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					bool flag = false;
					foreach (DataRow row2 in m_arrDS[1].Tables[0].Rows)
					{
						if (row2.RowState != DataRowState.Deleted && Operators.CompareString(row2["uro_UserID"].ToString(), lvUserGroups.Items[i].Tag.ToString(), TextCompare: false) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						DataRow dataRow = m_arrDS[1].Tables[0].NewRow();
						dataRow["uro_UserID"] = Conversions.ToInteger(lvUserGroups.Items[i].Tag);
						dataRow["uro_CategoryID"] = CurrentID;
						dataRow["uro_ID"] = num;
						dataRow["usr_Code"] = "A";
						dataRow["uro_DomainID"] = DomainID;
						m_arrDS[1].Tables[0].Rows.Add(dataRow);
						num++;
					}
				}
				foreach (DataRow row3 in m_arrDS[1].Tables[0].Rows)
				{
					if (!((row3.RowState != DataRowState.Deleted) & (row3.RowState != DataRowState.Added)))
					{
						continue;
					}
					bool flag = false;
					int num4 = lvUserGroups.Items.Count - 1;
					for (int i = 0; i <= num4; i++)
					{
						if (Operators.CompareString(row3["uro_UserID"].ToString(), lvUserGroups.Items[i].Tag.ToString(), TextCompare: false) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						row3.Delete();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	private bool SelectUsers()
	{
		bool result = false;
		checked
		{
			try
			{
				ParamUser paramUser = new ParamUser();
				paramUser.Selected = false;
				paramUser.UserInfo = null;
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmSearchUsers", 0, null, AllowMultiple: false, paramUser, enmExecuteAction.Add, modal: true);
				if (paramUser.Selected)
				{
					int num = Information.UBound(paramUser.UserInfo);
					for (int i = 0; i <= num; i++)
					{
						bool flag = false;
						int num2 = lvUserGroups.Items.Count - 1;
						for (int j = 0; j <= num2; j++)
						{
							if (Operators.ConditionalCompareObjectEqual(lvUserGroups.Items[j].Tag, paramUser.UserInfo[i].UserID, TextCompare: false))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							LVListView.LVListViewItem lVListViewItem = new LVListView.LVListViewItem();
							lVListViewItem.Text = paramUser.UserInfo[i].FirstName;
							lVListViewItem.Tag = paramUser.UserInfo[i].UserID;
							lVListViewItem.SubItems.Add(paramUser.UserInfo[i].LastName);
							lVListViewItem.SubItems.Add(paramUser.UserInfo[i].Login);
							lvUserGroups.Items.Add(lVListViewItem);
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
				ControlRoutines controlRoutines = null;
				ParamUser paramUser = null;
			}
		}
	}

	private void SetDefaultValuesToCheckBoxes(DataSet ds)
	{
		ds.Tables[0].Columns["rRead"].DefaultValue = 0;
		ds.Tables[0].Columns["rAdd"].DefaultValue = 0;
		ds.Tables[0].Columns["rEdit"].DefaultValue = 0;
		ds.Tables[0].Columns["rDelete"].DefaultValue = 0;
		ds.Tables[0].Columns["rPrint"].DefaultValue = 0;
		ds.Tables[0].Columns["rExport"].DefaultValue = 0;
		ds.Tables[0].Columns["rExportManage"].DefaultValue = 0;
	}

	private DataSet AssignRightsToAllForms(DataSet dsFormRights, bool bNoRightsForAllForms)
	{
		checked
		{
			DataSet result = default;
			try
			{
				WsUsers wsUsers = new WsUsers();
				if (!bNoRightsForAllForms)
				{
					int num = m_dsFormGroups.Tables[0].Rows.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						DataSet dataSet = wsUsers.OpenFormsByGroup(Conversions.ToString(m_dsFormGroups.Tables[0].Rows[i]["GroupDescription"]), this);
						foreach (DataRow row in dataSet.Tables[0].Rows)
						{
							if (dsFormRights.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ucr_FormId = ", row["frm_ID"]))).Length == 0)
							{
								DataRow dataRow2 = dsFormRights.Tables[0].NewRow();
								dataRow2["frm_SecurityCode"] = RuntimeHelpers.GetObjectValue(row["frm_SecurityCode"]);
								dataRow2["ucr_ID"] = DatasetTools.GetNextID(dsFormRights, "ucr_ID");
								dataRow2["ucr_CategoryID"] = CurrentID;
								dataRow2["ucr_FormID"] = RuntimeHelpers.GetObjectValue(row["frm_ID"]);
								dataRow2["ucr_AccessRight"] = 0;
								dataRow2["FormDescription"] = RuntimeHelpers.GetObjectValue(row["FormDescription"]);
								dataRow2["rRead"] = 0;
								dataRow2["rAdd"] = 0;
								dataRow2["rEdit"] = 0;
								dataRow2["rDelete"] = 0;
								dataRow2["rPrint"] = 0;
								dataRow2["rExport"] = 0;
								dataRow2["rExportManage"] = 0;
								dataRow2["GroupDescription"] = RuntimeHelpers.GetObjectValue(row["GroupDescription"]);
								dataRow2["ucr_DomainID"] = DomainID;
								dsFormRights.Tables[0].Rows.Add(dataRow2);
							}
						}
					}
				}
				else
				{
					int num2 = m_dsFormGroups.Tables[0].Rows.Count - 1;
					for (int i = 0; i <= num2; i++)
					{
						DataSet dataSet = wsUsers.OpenFormsByGroup(Conversions.ToString(m_dsFormGroups.Tables[0].Rows[i]["GroupDescription"]), this);
						foreach (DataRow row2 in dataSet.Tables[0].Rows)
						{
							DataRow dataRow2 = dsFormRights.Tables[0].NewRow();
							dataRow2["frm_SecurityCode"] = RuntimeHelpers.GetObjectValue(row2["frm_SecurityCode"]);
							dataRow2["ucr_ID"] = DatasetTools.GetNextID(dsFormRights, "ucr_ID");
							dataRow2["ucr_CategoryID"] = CurrentID;
							dataRow2["ucr_FormID"] = RuntimeHelpers.GetObjectValue(row2["frm_ID"]);
							dataRow2["ucr_AccessRight"] = 0;
							dataRow2["FormDescription"] = RuntimeHelpers.GetObjectValue(row2["FormDescription"]);
							dataRow2["rRead"] = 0;
							dataRow2["rAdd"] = 0;
							dataRow2["rEdit"] = 0;
							dataRow2["rDelete"] = 0;
							dataRow2["rPrint"] = 0;
							dataRow2["rExport"] = 0;
							dataRow2["rExportManage"] = 0;
							dataRow2["GroupDescription"] = RuntimeHelpers.GetObjectValue(row2["GroupDescription"]);
							dataRow2["ucr_DomainID"] = DomainID;
							dsFormRights.Tables[0].Rows.Add(dataRow2);
						}
					}
				}
				result = dsFormRights;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "AssignRightsToAllForms", this);
				ProjectData.ClearProjectError();
			}
			finally
			{
				WsUsers wsUsers = null;
			}
			return result;
		}
	}

	private void AdjustGroupColor(DataSet dsFormRights)
	{
		int num = 0;
		try
		{
			m_bCustomUncheck = false;
			bool flag = default;
			foreach (DataRow row in dsFormRights.Tables[0].Rows)
			{
				if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectLess(0, row["ucr_AccessRight"], TextCompare: false), Operators.CompareObjectLess(row["ucr_AccessRight"], 127, TextCompare: false))))
				{
					flag = false;
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(row["ucr_AccessRight"], 127, TextCompare: false))
				{
					flag = false;
					num = checked(num + 1);
				}
				else if (Operators.ConditionalCompareObjectEqual(row["ucr_AccessRight"], 0, TextCompare: false))
				{
					flag = true;
				}
			}
			LVListView.LVListViewItem lVListViewItem = default;
			foreach (LVListView.LVListViewItem item in lvwFormGroups.Items)
			{
				lVListViewItem = item;
				if (Operators.CompareString(Conversions.ToString(lVListViewItem.Tag).ToLower(CultureInfo.InvariantCulture), Conversions.ToString(dsFormRights.Tables[0].Rows[0]["GroupDescription"]).ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					break;
				}
			}
			if (flag)
			{
				m_bCustomUncheck = true;
				lVListViewItem.Checked = false;
				lVListViewItem.ForeColor = Color.Gray;
			}
			else if (!flag & (num == dsFormRights.Tables[0].Rows.Count))
			{
				lVListViewItem.ForeColor = Color.Blue;
			}
			else if (!flag & (num != dsFormRights.Tables[0].Rows.Count))
			{
				m_bCustomUncheck = true;
				lVListViewItem.Checked = false;
				lVListViewItem.ForeColor = Color.Black;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "AdjustGroupColor", this);
			ProjectData.ClearProjectError();
		}
	}

	private void CheckGroups()
	{
		int num = 0;
		bool flag = true;
		checked
		{
			try
			{
				m_InLoading = true;
				int num2 = lvwFormGroups.Items.Count - 1;
				bool flag2 = default;
				for (int i = 0; i <= num2; i++)
				{
					num = 0;
					flag = true;
					DataRow[] rows = m_arrDS[2].Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("GroupDescription = '", lvwFormGroups.Items[i].Tag), '\'')));
					DataSet dataSet = m_arrDS[2].Clone();
					dataSet.Merge(rows);
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectLess(0, row["ucr_AccessRight"], TextCompare: false), Operators.CompareObjectLess(row["ucr_AccessRight"], 127, TextCompare: false))))
						{
							flag2 = false;
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(row["ucr_AccessRight"], 127, TextCompare: false))
						{
							flag2 = false;
							flag = false;
							num++;
						}
						else if (Operators.ConditionalCompareObjectEqual(row["ucr_AccessRight"], 0, TextCompare: false))
						{
							flag2 = (flag ? true : false);
						}
						if (!flag2)
						{
							flag = false;
						}
					}
					if (flag2)
					{
						lvwFormGroups.Items[i].ForeColor = Color.Gray;
						lvwFormGroups.Items[i].Checked = false;
					}
					else if (!flag2 & (num == dataSet.Tables[0].Rows.Count))
					{
						lvwFormGroups.Items[i].ForeColor = Color.Blue;
						lvwFormGroups.Items[i].Checked = true;
					}
					else if (!flag2 & (num != dataSet.Tables[0].Rows.Count))
					{
						lvwFormGroups.Items[i].ForeColor = Color.Black;
						lvwFormGroups.Items[i].Checked = false;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex, "_CheckGroups", this);
				ProjectData.ClearProjectError();
			}
			finally
			{
				m_InLoading = false;
			}
		}
	}

	private void DefineGridDashboard()
	{
		LVDataGridColumnInfo lVDataGridColumnInfo = grdDashboard.ColumnInfos.Add("udr_ID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
		lVDataGridColumnInfo.IsVisible = false;
		lVDataGridColumnInfo = grdDashboard.ColumnInfos.Add("udr_UserCategoryID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
		lVDataGridColumnInfo.IsVisible = false;
		lVDataGridColumnInfo = grdDashboard.ColumnInfos.Add("udr_DashboardID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.IsVisible = false;
		WsUsers wsUsers = new WsUsers();
		lVDataGridColumnInfo = grdDashboard.ColumnInfos.Add("Dashboard");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
		lVDataGridColumnInfo.MessageCode = "Dashboard";
		lVDataGridColumnInfo.comboDataSource = wsUsers.OpenDashboard(this);
		lVDataGridColumnInfo.ValueMember = "dbd_ID";
		lVDataGridColumnInfo.DisplayMember = "dbd_Code";
		lVDataGridColumnInfo.DisplayMember2 = "dbdl_Description";
		lVDataGridColumnInfo.ValueColumnName = "udr_DashboardID";
		lVDataGridColumnInfo.Width = 500;
		lVDataGridColumnInfo.IsVisible = true;
		lVDataGridColumnInfo = grdDashboard.ColumnInfos.Add("udr_DomainID");
		lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
		lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
		lVDataGridColumnInfo.IsVisible = false;
		grdDashboard.UniqueValues = "Dashboard";
		grdDashboard.UniqueViolationField = "Dashboard";
		grdDashboard.UniqueViolationMessageCode = "ValueAlreadyExists";
	}

	private void DefineGridFieldRights()
	{
		try
		{
			LVDataGridColumnInfo lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_ID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_Identity;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_CategoryID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(CurrentID);
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_ActionID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("act_ClassNameManage");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("act_AssemblyNameManage");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("act_Parameter");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_FieldID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_FieldDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ActionDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxDropDown;
			lVDataGridColumnInfo.ValueColumnName = new object[4] { "ufr_ActionID", "act_ClassNameManage", "act_AssemblyNameManage", "act_Parameter" };
			lVDataGridColumnInfo.MessageCode = "Form";
			lVDataGridColumnInfo.ResetColumnName = new object[4] { "FieldDescription", "ufr_FieldName", "ufr_AccessRight", "rEdit" };
			lVDataGridColumnInfo.Width = 140;
			lVDataGridColumnInfo.Align = HorizontalAlignment.Center;
			lVDataGridColumnInfo.IsReadOnly = false;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("FieldDescription");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxList;
			lVDataGridColumnInfo.MessageCode = "Field";
			lVDataGridColumnInfo.ValueColumnName = new object[3] { "ufr_FieldName", "ufr_MessageCode", "ufr_Tablename" };
			lVDataGridColumnInfo.Width = 200;
			lVDataGridColumnInfo.Align = HorizontalAlignment.Center;
			lVDataGridColumnInfo.IsReadOnly = false;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_AccessRight");
			lVDataGridColumnInfo.MessageCode = "View";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("_AccessRight");
			lVDataGridColumnInfo.MessageCode = "AccessRight";
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_ComboBoxList;
			lVDataGridColumnInfo.Width = 170;
			lVDataGridColumnInfo.Align = HorizontalAlignment.Center;
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo.ValueColumnName = "ufr_AccessRight";
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_MessageCode");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.IsVisible = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_FieldName");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "Field";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo.Width = 140;
			lVDataGridColumnInfo.IsReadOnly = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_Tablename");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.MessageCode = "Table";
			lVDataGridColumnInfo.IsVisible = true;
			lVDataGridColumnInfo.Width = 140;
			lVDataGridColumnInfo.IsReadOnly = false;
			lVDataGridColumnInfo = grdFieldRights.ColumnInfos.Add("ufr_DomainID");
			lVDataGridColumnInfo.style = LVDataGridColumnStyles.ColumnStyle_TextBox;
			lVDataGridColumnInfo.DefaultValue = Conversions.ToString(DomainID);
			lVDataGridColumnInfo.IsVisible = false;
			grdFieldRights.UniqueValues = "ufr_FieldID";
			grdFieldRights.UniqueViolationField = "ufr_FieldName";
			grdFieldRights.UniqueViolationMessageCode = "ValueAlreadyExists";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void grdFieldRights_DataGridComboFill(DataGridComboBoxColumnStyle sender, DataGridComboBox combo, DataRow row, string columnName, CurrencyManager source)
	{
		checked
		{
			try
			{
				combo.Items.Clear();
				if (m_CurrentFormID <= 0)
				{
					return;
				}
				if (Operators.CompareString(columnName.ToLower(CultureInfo.InvariantCulture), "ActionDescription".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					DataSet dataSet = m_dsActions.Clone();
					dataSet.Merge(m_dsActions.Tables[0].Select("act_FormID = " + Conversions.ToString(m_CurrentFormID) + " AND NOT act_ClassNameManage IS NULL AND NOT act_AssemblyNameManage IS NULL"));
					if (dataSet.Tables.Count > 0)
					{
						ControlRoutines controlRoutines = new ControlRoutines();
						controlRoutines.FillCombo(combo, dataSet, "ActionDescription", new object[4] { "act_ID", "act_ClassNameManage", "act_AssemblyNameManage", "act_Parameter" });
						controlRoutines = null;
					}
				}
				else if (Operators.CompareString(columnName.ToLower(CultureInfo.InvariantCulture), "_AccessRight".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					combo.Items.Clear();
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.AppendToCombo(combo, GetFormMessage("LED_ReadOnly"), "0");
					controlRoutines.AppendToCombo(combo, GetFormMessage("Invisible"), "2");
				}
				else
				{
					if (Operators.CompareString(columnName.ToLower(CultureInfo.InvariantCulture), "FieldDescription".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
					{
						return;
					}
					combo.Items.Clear();
					if (row.IsNull("act_AssemblyNameManage") || row.IsNull("act_ClassNameManage"))
					{
						return;
					}
					Cursor = Cursors.WaitCursor;
					combo.Items.Clear();
					string[] array = Conversions.ToString(row["act_AssemblyNameManage"]).Split(',');
					string[] array2 = Conversions.ToString(row["act_ClassNameManage"]).Split(',');
					string[] array3 = ((!row.IsNull("act_Parameter")) ? Conversions.ToString(row["act_Parameter"]).Split(',') : null);
					if (array3 == null || array3.Length != array.Length)
					{
						array3 = (string[])Utils.CopyArray(array3, new string[array.Length - 1 + 1]);
					}
					FieldInfo sOld = default;
					if (!row.IsNull("ufr_FieldName"))
					{
						sOld = new FieldInfo
						{
							FieldName = Conversions.ToString(row["ufr_FieldName"])
						};
						if (!row.IsNull("ufr_Tablename"))
						{
							sOld.TableName = Conversions.ToString(row["ufr_Tablename"]);
						}
						if (!row.IsNull("ufr_MessageCode"))
						{
							sOld.MessageCode = Conversions.ToString(row["ufr_MessageCode"]);
						}
					}
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						FillFormFields(combo, array[i], array2[i], array3[i], sOld);
					}
					Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}

	private void grdFormRights_CellChanged(string fieldName, EventArgsCellChanged e)
	{
		try
		{
			FillFieldRights(Conversions.ToInteger(e.row["ucr_FormID"]));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void FillFieldRights(int iFormID)
	{
		try
		{
			if (m_CurrentFormID == iFormID)
			{
				return;
			}
			DataSet dataSet = m_arrDS[3].Clone();
			foreach (DataRow row in m_dsActions.Tables[0].Rows)
			{
				if (Operators.ConditionalCompareObjectEqual(row["act_FormID"], iFormID, TextCompare: false) && m_arrDS[3].Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ufr_ActionID = ", row["act_ID"]))).Length > 0)
				{
					dataSet.Merge(m_arrDS[3].Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ufr_ActionID = ", row["act_ID"]))));
				}
			}
			m_CurrentFormID = iFormID;
			if (m_CurrentFormID > 0)
			{
				grdFieldRights.Enabled = true;
			}
			grdFieldRights.InitializeGrid(this, dataSet);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdFieldRights.Enabled = false;
			m_CurrentFormID = 0;
			ProjectData.ClearProjectError();
		}
	}

	private void FillFormFields(Mantis.LVision.Win32.LVCombobox combo, string assemblyname, string typename, object param, FieldInfo sOld)
	{
		checked
		{
			try
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				int num2;
				if (m_FieldInfoCache != null)
				{
					int num = m_FieldInfoCache.Length - 1;
					num2 = 0;
					while (num2 <= num)
					{
						if (Operators.CompareString(m_FieldInfoCache[num2].AssemblyName, assemblyname, TextCompare: false) != 0 || Operators.CompareString(m_FieldInfoCache[num2].ClassName, typename, TextCompare: false) != 0)
						{
							num2++;
							continue;
						}
						goto IL_0065;
					}
				}
				LVBasicForm lVBasicForm = controlRoutines.CreateFormFromAssembly(this, assemblyname, typename, 0, AllowMultiple: true, RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(param)), null, RuntimeHelpers.GetObjectValue(param))));
				if (lVBasicForm == null)
				{
					return;
				}
				lVBasicForm.LVInitialize();
				Control[] controlsArray = lVBasicForm.ControlsArray;
				FieldInfo[] array = default;
				foreach (Control control in controlsArray)
				{
					if (control is LVTextBox && Operators.CompareString(((LVTextBox)control).FieldName, string.Empty, TextCompare: false) != 0)
					{
						if (((LVTextBox)control).LVLabelControl != null)
						{
							if (Operators.CompareString(((LVTextBox)control).LVLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((LVTextBox)control).FieldName;
								array[Information.UBound(array)].TableName = ((LVTextBox)control).TableName;
								array[Information.UBound(array)].MessageCode = ((LVTextBox)control).LVLabelControl.MessageCode;
							}
						}
						else if (((LVTextBox)control).LVLinkLabelControl != null)
						{
							if (Operators.CompareString(((LVTextBox)control).LVLinkLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((LVTextBox)control).FieldName;
								array[Information.UBound(array)].TableName = ((LVTextBox)control).TableName;
								array[Information.UBound(array)].MessageCode = ((LVTextBox)control).LVLinkLabelControl.MessageCode;
							}
						}
						else
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].Text = ((LVTextBox)control).FieldName;
							array[Information.UBound(array)].FieldName = ((LVTextBox)control).FieldName;
							array[Information.UBound(array)].TableName = ((LVTextBox)control).TableName;
							array[Information.UBound(array)].MessageCode = string.Empty;
						}
					}
					else if (control is LVCheckBox && Operators.CompareString(((LVCheckBox)control).FieldName, string.Empty, TextCompare: false) != 0)
					{
						if (Operators.CompareString(((LVCheckBox)control).MessageCode, string.Empty, TextCompare: false) != 0)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = ((LVCheckBox)control).FieldName;
							array[Information.UBound(array)].TableName = ((LVCheckBox)control).TableName;
							array[Information.UBound(array)].MessageCode = ((LVCheckBox)control).MessageCode;
						}
						else
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].Text = ((LVTextBox)control).FieldName;
							array[Information.UBound(array)].FieldName = ((LVCheckBox)control).FieldName;
							array[Information.UBound(array)].TableName = ((LVCheckBox)control).TableName;
							array[Information.UBound(array)].MessageCode = string.Empty;
						}
					}
					else if (control is Mantis.LVision.Win32.LVCombobox && Operators.CompareString(((Mantis.LVision.Win32.LVCombobox)control).FieldName, string.Empty, TextCompare: false) != 0)
					{
						if (((Mantis.LVision.Win32.LVCombobox)control).LVLabelControl != null)
						{
							if (Operators.CompareString(((Mantis.LVision.Win32.LVCombobox)control).LVLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((Mantis.LVision.Win32.LVCombobox)control).FieldName;
								array[Information.UBound(array)].TableName = ((Mantis.LVision.Win32.LVCombobox)control).TableName;
								array[Information.UBound(array)].MessageCode = ((Mantis.LVision.Win32.LVCombobox)control).LVLabelControl.MessageCode;
							}
						}
						else if (((Mantis.LVision.Win32.LVCombobox)control).LVLinkLabelControl != null)
						{
							if (Operators.CompareString(((Mantis.LVision.Win32.LVCombobox)control).LVLinkLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((Mantis.LVision.Win32.LVCombobox)control).FieldName;
								array[Information.UBound(array)].TableName = ((Mantis.LVision.Win32.LVCombobox)control).TableName;
								array[Information.UBound(array)].MessageCode = ((Mantis.LVision.Win32.LVCombobox)control).LVLinkLabelControl.MessageCode;
							}
						}
						else
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].Text = ((Mantis.LVision.Win32.LVCombobox)control).FieldName;
							array[Information.UBound(array)].FieldName = ((Mantis.LVision.Win32.LVCombobox)control).FieldName;
							array[Information.UBound(array)].TableName = ((Mantis.LVision.Win32.LVCombobox)control).TableName;
							array[Information.UBound(array)].MessageCode = string.Empty;
						}
					}
					else if (control is LVDateTimePicker && Operators.CompareString(((LVDateTimePicker)control).FieldName, string.Empty, TextCompare: false) != 0)
					{
						if (((LVDateTimePicker)control).LVLabelControl != null)
						{
							if (Operators.CompareString(((LVDateTimePicker)control).LVLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((LVDateTimePicker)control).FieldName;
								array[Information.UBound(array)].TableName = ((LVDateTimePicker)control).TableName;
								array[Information.UBound(array)].MessageCode = ((LVDateTimePicker)control).LVLabelControl.MessageCode;
							}
						}
						else if (((LVDateTimePicker)control).LVLinkLabelControl != null)
						{
							if (Operators.CompareString(((LVDateTimePicker)control).LVLinkLabelControl.MessageCode, string.Empty, TextCompare: false) != 0)
							{
								array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
								array[Information.UBound(array)].FieldName = ((LVDateTimePicker)control).FieldName;
								array[Information.UBound(array)].TableName = ((LVDateTimePicker)control).TableName;
								array[Information.UBound(array)].MessageCode = ((LVDateTimePicker)control).LVLinkLabelControl.MessageCode;
							}
						}
						else
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].Text = ((LVDateTimePicker)control).FieldName;
							array[Information.UBound(array)].FieldName = ((LVDateTimePicker)control).FieldName;
							array[Information.UBound(array)].TableName = ((LVDateTimePicker)control).TableName;
							array[Information.UBound(array)].MessageCode = string.Empty;
						}
					}
					else
					{
						if (!(control is LVDataGrid))
						{
							continue;
						}
						try
						{
							int count = ((LVDataGrid)control).ColumnInfos.Count;
							for (int j = 1; j <= count; j++)
							{
								if (((LVDataGrid)control).ColumnInfos.get_Item((object)j).IsVisible && Operators.CompareString(((LVDataGrid)control).ColumnInfos.get_Item((object)j).FieldName, string.Empty, TextCompare: false) != 0)
								{
									array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
									array[Information.UBound(array)].FieldName = ((LVDataGrid)control).ColumnInfos.get_Item((object)j).FieldName;
									array[Information.UBound(array)].TableName = ((LVDataGrid)control).DataMember;
									if (Operators.CompareString(((LVDataGrid)control).ColumnInfos.get_Item((object)j).MessageCode, string.Empty, TextCompare: false) != 0)
									{
										array[Information.UBound(array)].MessageCode = ((LVDataGrid)control).ColumnInfos.get_Item((object)j).MessageCode;
									}
									else if (Operators.CompareString(((LVDataGrid)control).ColumnInfos.get_Item((object)j).Caption, string.Empty, TextCompare: false) != 0)
									{
										array[Information.UBound(array)].Text = ((LVDataGrid)control).ColumnInfos.get_Item((object)j).Caption;
									}
									else
									{
										array[Information.UBound(array)].Text = ((LVDataGrid)control).ColumnInfos.get_Item((object)j).FieldName;
									}
								}
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
				if (lVBasicForm is LVManageForm)
				{
					LVManageForm lVManageForm = (LVManageForm)lVBasicForm;
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Customer) != 0)
					{
						WsCustomers wsCustomers = new WsCustomers();
						DataSet dataSet = wsCustomers.OpenCustomerAttributes(this);
						foreach (DataRow row in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row["cua_Name"]);
							array[Information.UBound(array)].TableName = "Customer";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("CustomerAttributes.", row["cua_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.CustomerBranch) != 0)
					{
						WsCustomers wsCustomers2 = new WsCustomers();
						DataSet dataSet = wsCustomers2.OpenCustomerAttributes(this);
						foreach (DataRow row2 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row2["cua_Name"]);
							array[Information.UBound(array)].TableName = "CustomerBranch";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("CustomerBranch.", row2["cua_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.DispatchList) != 0)
					{
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Document) != 0)
					{
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Order) != 0)
					{
						WsOrder wsOrder = new WsOrder();
						DataSet dataSet = wsOrder.OpenOrderAttributes(this);
						foreach (DataRow row3 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row3["oat_Name"]);
							array[Information.UBound(array)].TableName = "Order";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Order.", row3["oat_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.PurchaseOrder) != 0)
					{
						WsReceipt wsReceipt = new WsReceipt();
						DataSet dataSet = wsReceipt.OpenReceiptAttributes(this, ReceiptReturnAttributeType.PURCHASEORDER_ONLY);
						foreach (DataRow row4 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row4["rat_Name"]);
							array[Information.UBound(array)].TableName = "PurchaseOrder";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("PurchaseOrder.", row4["rat_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Receipt) != 0)
					{
						WsReceipt wsReceipt2 = new WsReceipt();
						DataSet dataSet = wsReceipt2.OpenReceiptAttributes(this, ReceiptReturnAttributeType.RECEIPT_ONLY);
						foreach (DataRow row5 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row5["rat_Name"]);
							array[Information.UBound(array)].TableName = "Receipt";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Receipt.", row5["rat_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Returns) != 0)
					{
						WsReceipt wsReceipt3 = new WsReceipt();
						DataSet dataSet = wsReceipt3.OpenReceiptAttributes(this, ReceiptReturnAttributeType.RETURN_ONLY);
						foreach (DataRow row6 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row6["rat_Name"]);
							array[Information.UBound(array)].TableName = "Returns";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Returns.", row6["rat_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Shipment) != 0)
					{
						WsOrder wsOrder2 = new WsOrder();
						DataSet dataSet = wsOrder2.OpenShipmentAttributes(this);
						foreach (DataRow row7 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row7["spa_Name"]);
							array[Information.UBound(array)].TableName = "Shipment";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Shipment.", row7["spa_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Stock) != 0)
					{
						WsAttributes wsAttributes = new WsAttributes();
						DataSet dataSet = wsAttributes.OpenStockAttributes(this);
						foreach (DataRow row8 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row8["sat_Name"]);
							array[Information.UBound(array)].TableName = "Stock";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Stock.", row8["sat_Name"]));
						}
					}
					if ((lVManageForm.AttributesUsed & enmIsAttribute.Supplier) != 0)
					{
						WsSupplier wsSupplier = new WsSupplier();
						DataSet dataSet = wsSupplier.OpenSupplierAttributes(this);
						foreach (DataRow row9 in dataSet.Tables[0].Rows)
						{
							array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
							array[Information.UBound(array)].FieldName = Conversions.ToString(row9["sua_Name"]);
							array[Information.UBound(array)].TableName = "Supplier";
							array[Information.UBound(array)].Text = Conversions.ToString(Operators.ConcatenateObject("Supplier.", row9["sua_Name"]));
						}
					}
				}
				lVBasicForm.Close();
				lVBasicForm.Dispose();
				lVBasicForm = null;
				if (m_FieldInfoCache == null)
				{
					m_FieldInfoCache = new FieldInfoCache[1];
				}
				else
				{
					ref FieldInfoCache[] fieldInfoCache = ref m_FieldInfoCache;
					fieldInfoCache = (FieldInfoCache[])Utils.CopyArray(fieldInfoCache, new FieldInfoCache[Information.UBound(m_FieldInfoCache) + 1 + 1]);
				}
				m_FieldInfoCache[Information.UBound(m_FieldInfoCache)].AssemblyName = assemblyname;
				m_FieldInfoCache[Information.UBound(m_FieldInfoCache)].ClassName = typename;
				m_FieldInfoCache[Information.UBound(m_FieldInfoCache)].Info = array;
				goto IL_1730;
				IL_0065:
				array = m_FieldInfoCache[num2].Info;
				goto IL_1730;
				IL_1730:
				if (Operators.CompareString(sOld.FieldName, string.Empty, TextCompare: false) != 0)
				{
					bool flag = true;
					int num3 = array.Length - 1;
					for (int k = 0; k <= num3; k++)
					{
						if (Operators.CompareString(array[k].FieldName, sOld.FieldName, TextCompare: false) == 0 && Operators.CompareString(array[k].TableName, sOld.TableName, TextCompare: false) == 0)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						array = ((array != null) ? ((FieldInfo[])Utils.CopyArray(array, new FieldInfo[Information.UBound(array) + 1 + 1])) : new FieldInfo[1]);
						array[Information.UBound(array)].FieldName = sOld.FieldName;
						array[Information.UBound(array)].TableName = sOld.TableName;
						array[Information.UBound(array)].MessageCode = sOld.MessageCode;
						array[Information.UBound(array)].Text = sOld.Text;
					}
				}
				if (array == null)
				{
					return;
				}
				int num4 = array.Length - 1;
				string text = default;
				for (num2 = 0; num2 <= num4; num2++)
				{
					if (Operators.CompareString(array[num2].MessageCode, string.Empty, TextCompare: false) != 0)
					{
						if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
						{
							text += ",";
						}
						text += array[num2].MessageCode;
					}
				}
				DataSet dataSet2 = default;
				try
				{
					if (Parameters["Message File"] != null)
					{
						dataSet2 = new DataSet();
						dataSet2.ReadXml(Conversions.ToString(Parameters["Message File"]));
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					dataSet2 = null;
					ProjectData.ClearProjectError();
				}
				if (dataSet2 == null)
				{
					WsMessages wsMessages = new WsMessages();
					dataSet2 = wsMessages.GetResourceString(text, this);
				}
				int num5 = array.Length - 1;
				for (num2 = 0; num2 <= num5; num2++)
				{
					if (Operators.CompareString(array[num2].MessageCode, string.Empty, TextCompare: false) != 0)
					{
						try
						{
							array[num2].Text = Conversions.ToString(dataSet2.Tables[0].Select("CODE = '" + array[num2].MessageCode + "'")[0]["xVALUE"]);
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							ProjectData.ClearProjectError();
						}
					}
				}
				int num6 = array.Length - 1;
				for (num2 = 0; num2 <= num6; num2++)
				{
					controlRoutines.AppendToCombo(combo, array[num2].Text, new object[3]
					{
						array[num2].FieldName,
						array[num2].MessageCode,
						array[num2].TableName
					});
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ProjectData.ClearProjectError();
			}
		}
	}

	~frmManageCategories()
	{
		base.Finalize();
		m_FieldInfoCache = null;
	}

	private void FixFieldRightsDataset()
	{
		try
		{
			foreach (DataRow row in m_arrDS[3].Tables[0].Rows)
			{
				if (!row.IsNull("FieldDescription") || row.IsNull("ufr_FieldName"))
				{
					continue;
				}
				if (!row.IsNull("ufr_FieldDescription"))
				{
					DataRowState rowState = row.RowState;
					row["FieldDescription"] = RuntimeHelpers.GetObjectValue(row["ufr_FieldDescription"]);
					if (rowState != DataRowState.Added)
					{
						row.AcceptChanges();
					}
				}
				else
				{
					DataRowState rowState2 = row.RowState;
					row["FieldDescription"] = RuntimeHelpers.GetObjectValue(row["ufr_FieldName"]);
					if (rowState2 != DataRowState.Added)
					{
						row.AcceptChanges();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
