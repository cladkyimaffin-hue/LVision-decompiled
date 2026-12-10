using System;
using System.Collections;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class ListViewFavorites : LVListView
{
	private LVBasicForm m_frm;

	public void Init(LVBasicForm frm)
	{
		m_frm = frm;
		LoadFavorites();
	}

	private void LoadFavorites()
	{
		try
		{
			Items.Clear();
			WsUsers wsUsers = new WsUsers();
			DataSet dataSet = wsUsers.OpenUserFavorite(m_frm.UserID, m_frm);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				try
				{
					if (!row.IsNull("urc_AssemblyName") & !row.IsNull("urc_ClassName") & !row.IsNull("urc_RecordID") & !row.IsNull("urc_Name"))
					{
						FavoritesListViewItem favoritesListViewItem = new FavoritesListViewItem();
						favoritesListViewItem.Text = Conversions.ToString(row["urc_Name"]);
						favoritesListViewItem.SubItems.Add(Conversions.ToString(row["urc_Description"]));
						favoritesListViewItem.EditAssembly = Conversions.ToString(row["urc_AssemblyName"]);
						favoritesListViewItem.EditTypeName = Conversions.ToString(row["urc_ClassName"]);
						if (row.Table.Columns.Contains("urc_Param") && !row.IsNull("urc_Param"))
						{
							favoritesListViewItem.EditParam = Conversions.ToString(row["urc_Param"]);
						}
						favoritesListViewItem.Tag = RuntimeHelpers.GetObjectValue(row["urc_RecordID"]);
						favoritesListViewItem.UserFavoriteID = Conversions.ToInteger(row["urc_ID"]);
						Items.Add(favoritesListViewItem);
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void lvwFavorites_ItemActivate(object sender, EventArgs e)
	{
		if (m_frm == null)
		{
			return;
		}
		try
		{
			FavoritesListViewItem favoritesListViewItem = (FavoritesListViewItem)SelectedItems[0];
			if ((Operators.CompareString(favoritesListViewItem.EditAssembly, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(favoritesListViewItem.EditTypeName, string.Empty, TextCompare: false) != 0))
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(m_frm, favoritesListViewItem.EditAssembly, favoritesListViewItem.EditTypeName, Conversions.ToInteger(favoritesListViewItem.Tag), null, AllowMultiple: true, favoritesListViewItem.EditParam);
				controlRoutines = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lvwFavorites_DragOver(object sender, DragEventArgs e)
	{
		if (m_frm != null)
		{
			e.Effect = DragDropEffects.Link;
		}
	}

	private void lvwFavorites_DragDrop(object sender, DragEventArgs e)
	{
		if (m_frm == null)
		{
			return;
		}
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("LVListViewItemData", autoConvert: true));
			if (objectValue is LVListViewItemData)
			{
				LVListViewItemData data = (LVListViewItemData)objectValue;
				AppendLinkToList(data);
			}
			else
			{
				if (!(objectValue is LVListViewItemData[]))
				{
					return;
				}
				LVListViewItemData[] array = (LVListViewItemData[])objectValue;
				{
					foreach (LVListViewItemData item in (IEnumerable)objectValue)
					{
						AppendLinkToList(item);
					}
					return;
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

	private void lvwFavorites_GiveFeedback(object sender, GiveFeedbackEventArgs e)
	{
		if (m_frm != null)
		{
			e.UseDefaultCursors = true;
		}
	}

	private void lvwFavorites_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (SelectedItems.Count == 0)
		{
			ContextMenuStrip = null;
		}
		else if (m_frm != null)
		{
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
			contextMenuStrip.Items.Add(m_frm.GetFormMessage("Edit"), null, lvwFavorites_ItemActivate);
			contextMenuStrip.Items.Add(m_frm.GetFormMessage("Remove"), null, FavoritesRemove);
			ContextMenuStrip = contextMenuStrip;
		}
	}

	private void AppendLinkToList(LVListViewItemData data)
	{
		LVListViewItem lVListViewItem = (LVListViewItem)data.Item;
		string text = lVListViewItem.Text + " ";
		string caption = default;
		if (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) != 0)
		{
			caption = data.Caption;
		}
		else if (data.Item.ListView.GetContainerControl() is Form)
		{
			caption = ((Form)data.Item.ListView.GetContainerControl()).Text;
		}
		FavoritesListViewItem favoritesListViewItem = new FavoritesListViewItem();
		favoritesListViewItem.Text = text;
		favoritesListViewItem.EditAssembly = data.EditAssemply;
		favoritesListViewItem.EditTypeName = data.EditTypeName;
		favoritesListViewItem.EditParam = data.EditParam;
		favoritesListViewItem.SubItems.Add(caption);
		favoritesListViewItem.Tag = RuntimeHelpers.GetObjectValue(lVListViewItem.Tag);
		favoritesListViewItem.EnsureVisible();
		favoritesListViewItem.Selected = true;
		favoritesListViewItem.UserFavoriteID = -1;
		Items.Add(favoritesListViewItem);
		WsUsers wsUsers = new WsUsers();
		WsSchemas wsSchemas = new WsSchemas();
		DataSet dataSet = wsSchemas.Open(m_frm, "LV_UserFavoriteRecord");
		DataRow dataRow = dataSet.Tables[0].NewRow();
		dataRow["urc_ID"] = -1;
		dataRow["urc_UserID"] = m_frm.UserID;
		dataRow["urc_AssemblyName"] = favoritesListViewItem.EditAssembly;
		dataRow["urc_ClassName"] = favoritesListViewItem.EditTypeName;
		if (dataRow.Table.Columns.Contains("urc_Param") && Operators.CompareString(favoritesListViewItem.EditParam, string.Empty, TextCompare: false) != 0)
		{
			dataRow["urc_Param"] = favoritesListViewItem.EditParam;
		}
		dataRow["urc_Name"] = favoritesListViewItem.Text;
		dataRow["urc_Description"] = caption;
		dataRow["urc_RecordID"] = RuntimeHelpers.GetObjectValue(favoritesListViewItem.Tag);
		dataRow["urc_DomainID"] = m_frm.DomainID;
		dataSet.Tables[0].Rows.Add(dataRow);
		if (wsUsers.UpdateUserFavorite(dataSet, m_frm) > 0)
		{
			favoritesListViewItem.UserFavoriteID = Conversions.ToInteger(dataSet.Tables[0].Rows[0]["urc_ID"]);
		}
	}

	private void FavoritesRemove(object sender, EventArgs e)
	{
		if (m_frm == null)
		{
			return;
		}
		try
		{
			if (SelectedItems.Count <= 0)
			{
				return;
			}
			while (SelectedItems.Count != 0)
			{
				if (SelectedItems[0] is FavoritesListViewItem)
				{
					FavoritesListViewItem favoritesListViewItem = (FavoritesListViewItem)SelectedItems[0];
					if (favoritesListViewItem.UserFavoriteID != -1)
					{
						WsUsers wsUsers = new WsUsers();
						wsUsers.RemoveUserFavorite(favoritesListViewItem.UserFavoriteID, m_frm);
					}
				}
				Items.RemoveAt(SelectedItems[0].Index);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public ListViewFavorites()
	{
		ItemActivate += lvwFavorites_ItemActivate;
		DragOver += lvwFavorites_DragOver;
		DragDrop += lvwFavorites_DragDrop;
		GiveFeedback += lvwFavorites_GiveFeedback;
		SelectedIndexChanged += lvwFavorites_SelectedIndexChanged;
		LVColumnHeader lVColumnHeader = new LVColumnHeader
		{
			Text = "",
			Width = 80
		};
		LVColumnHeader lVColumnHeader2 = new LVColumnHeader
		{
			Text = "",
			Width = 200
		};
		AllowDrop = true;
		Columns.AddRange(new LVColumnHeader[2] { lVColumnHeader, lVColumnHeader2 });
		FullRowSelect = true;
		View = View.Details;
	}
}
