using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class UserFavorites : RadListControl
{
	public delegate void ChangedEventHandler(object sender, EventArgs e);

	private LVBasicForm m_frm;

	private RadContextMenu m_menu;

	private RadContextMenu m_menuItems;

	private DataSet m_dsUserFavoritesAction;

	private int m_CurrentUserID;

	private DataSet m_Datasource;

	public DataSet Datasource
	{
		get
		{
			return m_Datasource;
		}
		set
		{
			m_Datasource = value;
		}
	}

	public override string ThemeClassName
	{
		get
		{
			return "Telerik.WinControls.UI.RadListControl";
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	public event ChangedEventHandler Changed;

	public UserFavorites()
	{
		DoubleClick += [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
		{
			Item_Clicked(RuntimeHelpers.GetObjectValue(a0), (MouseEventArgs)a1);
		};
		m_menu = new RadContextMenu();
		m_menuItems = new RadContextMenu();
		m_Datasource = null;
	}

	public void Init(LVBasicForm frm, int user_id = -1)
	{
		try
		{
			m_frm = frm;
			if (user_id == -1)
			{
				m_CurrentUserID = m_frm.UserID;
			}
			else
			{
				m_CurrentUserID = user_id;
			}
			m_menu = new RadContextMenu();
			RadMenuItem radMenuItem = new RadMenuItem();
			radMenuItem.Text = m_frm.GetFormMessage("NewAction");
			radMenuItem.Tag = "NewAction";
			radMenuItem.Enabled = true;
			radMenuItem.Click += AddItem;
			m_menu.Items.Add(radMenuItem);
			radMenuItem = new RadMenuItem();
			radMenuItem.Text = m_frm.GetFormMessage("Remove");
			radMenuItem.Tag = "Remove";
			radMenuItem.Enabled = true;
			radMenuItem.Click += RemoveItem;
			m_menuItems.Items.Add(radMenuItem);
			LoadUserFavorites();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadUserFavorites()
	{
		bool flag = true;
		Items.Clear();
		DataSet dataSet;
		if (m_Datasource == null)
		{
			WsUsers wsUsers = new WsUsers();
			dataSet = wsUsers.OpenUserFavoriteAction(m_CurrentUserID, m_frm);
		}
		else
		{
			dataSet = m_Datasource.Copy();
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			dataSet.Tables[0].TableName = "V_UserFavoritesAction";
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if ((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached))
				{
					AddUserFavorite(row, RuntimeHelpers.GetObjectValue(row["ufa_Image"]));
				}
			}
			if (m_CurrentUserID != m_frm.UserID)
			{
				m_Datasource = dataSet.Copy();
			}
		}
		dataSet = null;
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			RadListDataItem itemAtPoint = GetItemAtPoint(e.Location);
			if (itemAtPoint == null)
			{
				m_menu.Show(PointToScreen(e.Location));
			}
			else
			{
				SelectedItem = itemAtPoint;
				m_menuItems.Show(PointToScreen(e.Location));
			}
		}
		base.OnMouseDown(e);
	}

	private void Item_Clicked(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.Button == MouseButtons.Left && SelectedItem != null && m_frm.UserID == m_CurrentUserID)
			{
				UserLinkDataItem userLinkDataItem = (UserLinkDataItem)SelectedItem;
				DataRow dataRow = userLinkDataItem.DataRow;
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && (!dataRow.IsNull("act_AssemblyName") & !dataRow.IsNull("act_ClassName")))
				{
					object obj = (dataRow.IsNull("act_Parameter") ? null : RuntimeHelpers.GetObjectValue(dataRow["act_Parameter"]));
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.ShowFormFromAssembly(m_frm, Conversions.ToString(dataRow["act_AssemblyName"]), Conversions.ToString(dataRow["act_ClassName"]), 0, null, AllowMultiple: true, RuntimeHelpers.GetObjectValue(obj));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void AddUserFavorite(DataRow rowAction, object img)
	{
		string text = Conversions.ToString(rowAction["ActionName"]);
		UserLinkDataItem userLinkDataItem = new UserLinkDataItem(text);
		userLinkDataItem.DataRow = rowAction;
		userLinkDataItem.TextImageRelation = TextImageRelation.ImageBeforeText;
		if (img != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(img)))
		{
			userLinkDataItem.Image = Tools.DeserializeImage((byte[])img);
		}
		Items.Add(userLinkDataItem);
	}

	private RadListDataItem GetItemAtPoint(Point p)
	{
		RadElement elementAtPoint = ElementTree.GetElementAtPoint(p);
		if (elementAtPoint is RadListVisualItem)
		{
			return ((RadListVisualItem)elementAtPoint).Data;
		}
		return null;
	}

	private void AddItem(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		frmAction frmAction2 = (frmAction)controlRoutines.CreateFormFromAssembly(m_frm, "Mantis.LVision.Users", "frmAction", 0, AllowMultiple: false, null, modal: true);
		controlRoutines.ShowForm(frmAction2, modal: true);
		if (frmAction2.Datarow != null)
		{
			AddAction(frmAction2.Datarow, frmAction2.ActionImage);
		}
	}

	private void RemoveItem(object sender, EventArgs e)
	{
		bool flag = false;
		if (SelectedItem == null || !(SelectedItem is UserLinkDataItem))
		{
			return;
		}
		DataRow dataRow = ((UserLinkDataItem)SelectedItem).DataRow;
		if (m_Datasource != null)
		{
			m_Datasource.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(dataRow["ufa_ID"])).Delete();
			flag = true;
		}
		else
		{
			DataSet dataSet = new DataSet();
			dataSet.Merge(new DataRow[1] { dataRow });
			if (dataSet.Tables[0].Rows[0].RowState == DataRowState.Added)
			{
				dataSet.AcceptChanges();
			}
			dataSet.Tables[0].Rows[0].Delete();
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			Items.Remove(SelectedItem);
		}
	}

	private void AddAction(DataRow row, byte[] actionImage)
	{
		bool flag = false;
		if (m_dsUserFavoritesAction == null)
		{
			WsSchemas wsSchemas = new WsSchemas();
			m_dsUserFavoritesAction = wsSchemas.Open(m_frm, "V_UserFavoritesAction");
			wsSchemas = null;
		}
		int num = ((m_Datasource != null) ? DatasetTools.GetNextID(m_Datasource, "ufa_ID") : (-1));
		DataRow dataRow;
		DataSet dataSet = default;
		if (m_Datasource != null)
		{
			dataRow = m_Datasource.Tables[0].NewRow();
		}
		else
		{
			dataSet = m_dsUserFavoritesAction.Clone();
			dataRow = dataSet.Tables[0].NewRow();
		}
		dataRow["ufa_ID"] = num;
		dataRow["ufa_ActionID"] = RuntimeHelpers.GetObjectValue(row["act_ID"]);
		dataRow["ufa_UserID"] = m_CurrentUserID;
		dataRow["ufa_FolderID"] = DBNull.Value;
		if (actionImage == null)
		{
			dataRow["ufa_Image"] = DBNull.Value;
		}
		else
		{
			dataRow["ufa_Image"] = actionImage;
		}
		dataRow["act_AssemblyName"] = RuntimeHelpers.GetObjectValue(row["act_AssemblyName"]);
		dataRow["act_ClassName"] = RuntimeHelpers.GetObjectValue(row["act_ClassName"]);
		dataRow["act_FormID"] = RuntimeHelpers.GetObjectValue(row["act_FormID"]);
		dataRow["act_Parameter"] = RuntimeHelpers.GetObjectValue(row["act_Parameter"]);
		dataRow["ActionName"] = RuntimeHelpers.GetObjectValue(row["ActionDescription"]);
		dataRow["GroupName"] = RuntimeHelpers.GetObjectValue(row["GroupDescription"]);
		dataRow["ufa_FolderID"] = DBNull.Value;
		dataRow["ufa_DomainID"] = m_frm.DomainID;
		if (m_Datasource != null)
		{
			m_Datasource.Tables[0].Rows.Add(dataRow);
			dataSet = m_Datasource;
			flag = true;
		}
		else
		{
			dataSet.Tables[0].Rows.Add(dataRow);
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			if (actionImage != null)
			{
				AddUserFavorite(dataRow, actionImage);
			}
			else
			{
				AddUserFavorite(dataRow, DBNull.Value);
			}
		}
		Changed?.Invoke(this, new EventArgs());
	}

	public void CopyFrom(int user_id)
	{
		checked
		{
			try
			{
				WsUsers wsUsers = new WsUsers();
				DataSet dataSet = wsUsers.OpenUserFavoriteAction(user_id, m_frm);
				if (dataSet == null || dataSet.Tables.Count <= 0)
				{
					return;
				}
				dataSet.Tables[0].TableName = "V_UserFavoritesAction";
				if (m_Datasource != null)
				{
					DataRow[] array = m_Datasource.Tables[0].Select();
					foreach (DataRow dataRow in array)
					{
						if ((dataRow.RowState != DataRowState.Deleted) & (dataRow.RowState != DataRowState.Detached))
						{
							m_Datasource.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(dataRow["ufa_ID"])).Delete();
						}
					}
				}
				else
				{
					m_Datasource = dataSet.Clone();
				}
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					DataRow dataRow2 = m_Datasource.Tables[0].NewRow();
					int num = dataSet.Tables[0].Columns.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						dataRow2[j] = RuntimeHelpers.GetObjectValue(row[j]);
					}
					dataRow2["ufa_ID"] = DatasetTools.GetNextID(m_Datasource, "ufa_ID");
					dataRow2["ufa_UserID"] = m_CurrentUserID;
					m_Datasource.Tables[0].Rows.Add(dataRow2);
				}
				LoadUserFavorites();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex);
				ProjectData.ClearProjectError();
			}
		}
	}

	protected override void OnItemDataBinding(object sender, ListItemDataBindingEventArgs args)
	{
		args.NewItem = new UserLinkDataItem();
		base.OnItemDataBinding(RuntimeHelpers.GetObjectValue(sender), args);
	}
}
