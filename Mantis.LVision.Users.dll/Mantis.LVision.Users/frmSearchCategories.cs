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

public class frmSearchCategories : frmSearchCategories_Design
{
	private DataSet m_dsUserCategories;

	public override LVListView lvwCategories
	{
		[CompilerGenerated]
		get
		{
			return base.lvwCategories;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVListView.GetMenuOptionsEventHandler obj = lvwCategories_GetMenuOptions;
			LVListView lVListView = base.lvwCategories;
			if (lVListView != null)
			{
				lVListView.GetMenuOptions -= obj;
			}
			base.lvwCategories = value;
			lVListView = base.lvwCategories;
			if (lVListView != null)
			{
				lVListView.GetMenuOptions += obj;
			}
		}
	}

	public override bool LV_OnInit()
	{
		bool result;
		try
		{
			Cursor = Cursors.WaitCursor;
			lvwCategories.EditAssemply = "Mantis.LVision.Users";
			lvwCategories.EditTypeName = "frmManageCategories";
			LVToolbar lVToolbar = new LVToolbar();
			Icon = lVToolbar.GetIcon(this, enmLVImage.lvCategories);
			if (ConstructParam is ParamCategory)
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvSelect, enmLVImage.lvSeparator, enmLVImage.lvExit);
			}
			else
			{
				lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSearch, enmLVImage.lvSeparator, enmLVImage.lvNew, enmLVImage.lvEdit, enmLVImage.lvDelete, enmLVImage.lvSeparator, enmLVImage.lvPrint, enmLVImage.lvHelp, enmLVImage.lvExit);
			}
			lvColumnsInfo[] arrColumns = new lvColumnsInfo[2]
			{
				new lvColumnsInfo(1, "Code", "usc_Code", 100, HorizontalAlignment.Left),
				new lvColumnsInfo(2, "Category", "usc_Description", 200, HorizontalAlignment.Left)
			};
			InitializeForm(lvwCategories, arrColumns, "usc_ID", "Categories", new LVMessage[2]
			{
				new LVMessage("Copy"),
				new LVMessage("Categories")
			});
			Text = GetFormMessage("Categories") + " - " + GetFormMessage("Search");
			lvwCategories.Caption = GetFormMessage("Categories");
			DoSearch();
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
			LVToolbar lVToolbar = null;
			lvColumnsInfo[] arrColumns = null;
		}
		return result;
	}

	public override DataSet LV_OnOpenRecord()
	{
		DataSet dsUserCategories = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			m_dsUserCategories = wsUsers.getUserCategories(this);
			dsUserCategories = m_dsUserCategories;
			return dsUserCategories;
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
		}
		return dsUserCategories;
	}

	public override long LV_OnUpdateRecord(ref DataSet ds)
	{
		long result;
		try
		{
			WsUsers wsUsers = new WsUsers();
			result = wsUsers.UpdateUserCategories(ref ds, this);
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

	public override bool LV_OnDisplayRecord(int RowId)
	{
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			return controlRoutines.ShowFormFromAssembly(this, "Mantis.Lvision.Users", "frmManageCategories", RowId, null, AllowMultiple: false, RuntimeHelpers.GetObjectValue(ConstructParam), enmExecuteAction.Edit);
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

	public override void OnMenuClick(object sender, object tag)
	{
		string left = tag.ToString().ToLower(CultureInfo.InvariantCulture);
		if (Operators.CompareString(left, "Select".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			if (ConstructParam is ParamCategory)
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
				if (lvwCategories.SelectedItems == null || lvwCategories.SelectedItems.Count == 0)
				{
					return;
				}
				CCategoryInfo[] array = new CCategoryInfo[lvwCategories.SelectedItems.Count - 1 + 1];
				int num = lvwCategories.SelectedItems.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					DataRow dataRow = m_dsUserCategories.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(lvwCategories.SelectedItems[i].Tag));
					if (dataRow != null)
					{
						array[i] = new CCategoryInfo();
						array[i].CategoryID = Conversions.ToInteger(dataRow["usc_ID"]);
						array[i].Description = Conversions.ToString(dataRow["usc_Description"]);
					}
				}
				((ParamCategory)ConstructParam).CategoryInfo = array;
				((ParamCategory)ConstructParam).Selected = true;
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

	private void lvwCategories_GetMenuOptions(object sender, ListViewMenuEventArgs e)
	{
		try
		{
			if (lvwCategories.Items == null || lvwCategories.Items.Count == 0 || lvwCategories.SelectedItems == null || lvwCategories.SelectedItems.Count != 1)
			{
				return;
			}
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
			contextMenuStrip.Items.Clear();
			contextMenuStrip.Items.Add(GetFormMessage("Copy"), null, MenuCopyCategory);
			if (e.ContextMenuStrip == null)
			{
				e.ContextMenuStrip = contextMenuStrip;
				return;
			}
			while (contextMenuStrip.Items.Count > 0)
			{
				e.ContextMenuStrip.Items.Add(contextMenuStrip.Items[0]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "", this);
			ProjectData.ClearProjectError();
		}
	}

	private void MenuCopyCategory(object sender, EventArgs e)
	{
		int num = 0;
		try
		{
			num = SelectedID();
			if (num != 0)
			{
				cCopyCategory constructParam = new cCopyCategory(num);
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(this, "Mantis.LVision.Users", "frmManageCategories", num, null, AllowMultiple: true, constructParam);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "MenuCopyCategory", this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
			cCopyCategory constructParam = null;
		}
	}

	private int SelectedID()
	{
		if (lvwCategories.Items == null)
		{
			return 0;
		}
		if (lvwCategories.Items.Count == 0)
		{
			return 0;
		}
		if (lvwCategories.SelectedItems == null)
		{
			return 0;
		}
		if (lvwCategories.SelectedItems.Count != 1)
		{
			return 0;
		}
		if (lvwCategories.SelectedItems[0].Tag == null)
		{
			return 0;
		}
		return Conversions.ToInteger(lvwCategories.SelectedItems[0].Tag);
	}
}
