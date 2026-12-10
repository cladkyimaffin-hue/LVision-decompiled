using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class PanelUserLinks : RadListControl
{
	public delegate void UserLinksChangedEventHandler(object sender, UserLinkChangeEventArgs e);

	private LVBasicForm m_frm;

	private RadContextMenu m_menuItems;

	private int m_CurrentUserID;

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

	public event UserLinksChangedEventHandler UserLinksChanged;

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public PanelUserLinks()
	{
		DoubleClick += [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
		{
			ClickItem(RuntimeHelpers.GetObjectValue(a0), (MouseEventArgs)a1);
		};
		DragOver += PanelUserLinks_DragOver;
		DragDrop += PanelUserLinks_DragDrop;
		m_menuItems = new RadContextMenu();
		AllowDrop = true;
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
			RadMenuItem radMenuItem = new RadMenuItem();
			radMenuItem.Text = m_frm.GetFormMessage("Edit");
			radMenuItem.Tag = "Rename";
			radMenuItem.Enabled = true;
			radMenuItem.Click += RenameItem;
			m_menuItems.Items.Add(radMenuItem);
			radMenuItem = new RadMenuItem();
			radMenuItem.Text = m_frm.GetFormMessage("Remove");
			radMenuItem.Tag = "Remove";
			radMenuItem.Enabled = true;
			radMenuItem.Click += RemoveItem;
			m_menuItems.Items.Add(radMenuItem);
			LoadUserAction();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadUserAction()
	{
		Items.Clear();
		WsUsers wsUsers = new WsUsers();
		DataSet dataSet = wsUsers.OpenUserFavorite(m_CurrentUserID, m_frm);
		if (dataSet == null || dataSet.Tables.Count <= 0)
		{
			return;
		}
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			if (row.IsNull("urc_Image"))
			{
				AddLink(row, (Image)null);
			}
			else
			{
				AddLink(row, RuntimeHelpers.GetObjectValue(row["urc_Image"]));
			}
		}
	}

	private void RenameItem(object sender, EventArgs e)
	{
		try
		{
			if (SelectedItem != null && SelectedItem is UserLinkDataItem)
			{
				DataRow dataRow = ((UserLinkDataItem)SelectedItem).DataRow;
				WsUsers wsUsers = new WsUsers();
				string defaultResponse = default;
				if (!dataRow.IsNull("urc_Name"))
				{
					defaultResponse = Conversions.ToString(dataRow["urc_Name"]);
				}
				defaultResponse = Interaction.InputBox("Name", Parent.Text, defaultResponse);
				if (Operators.CompareString(defaultResponse, string.Empty, TextCompare: false) != 0 && wsUsers.RenameUserFavorite(Conversions.ToInteger(dataRow["urc_ID"]), defaultResponse, "", m_frm) > 0)
				{
					((UserLinkDataItem)SelectedItem).Text = defaultResponse;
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

	private void RemoveItem(object sender, EventArgs e)
	{
		try
		{
			if (SelectedItem != null && SelectedItem is UserLinkDataItem)
			{
				DataRow dataRow = ((UserLinkDataItem)SelectedItem).DataRow;
				WsUsers wsUsers = new WsUsers();
				if (wsUsers.RemoveUserFavorite(Conversions.ToInteger(dataRow["urc_ID"]), m_frm) > 0)
				{
					Items.Remove(SelectedItem);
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

	private void ClickItem(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.Button == MouseButtons.Left && SelectedItem != null)
			{
				UserLinkDataItem userLinkDataItem = (UserLinkDataItem)SelectedItem;
				DataRow dataRow = userLinkDataItem.DataRow;
				if (!dataRow.IsNull("urc_AssemblyName") & !dataRow.IsNull("urc_ClassName"))
				{
					object obj = ((!dataRow.Table.Columns.Contains("urc_Param") || dataRow.IsNull("urc_Param")) ? null : RuntimeHelpers.GetObjectValue(dataRow["urc_Param"]));
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.ShowFormFromAssembly(m_frm, Conversions.ToString(dataRow["urc_AssemblyName"]), Conversions.ToString(dataRow["urc_ClassName"]), Conversions.ToInteger(dataRow["urc_RecordID"]), null, AllowMultiple: true, RuntimeHelpers.GetObjectValue(obj));
				}
				else if (!dataRow.IsNull("urc_ClassName"))
				{
					Process.Start(Conversions.ToString(dataRow["urc_ClassName"]));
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

	private void AddLink(DataRow rowAction, object img)
	{
		if (img is byte[])
		{
			AddLink(rowAction, (byte[])img);
		}
		else if (img is Image)
		{
			AddLink(rowAction, (Image)img);
		}
		else
		{
			AddLink(rowAction, (Image)null);
		}
	}

	private void AddLink(DataRow rowAction, byte[] img)
	{
		if (img.Length > 0)
		{
			Image img2 = default;
			try
			{
				img2 = Tools.DeserializeImage(img);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			AddLink(rowAction, img2);
		}
	}

	private void AddLink(DataRow rowAction, Image img)
	{
		string text = Conversions.ToString(rowAction["urc_Name"]);
		if (!rowAction.IsNull("urc_Description") && Operators.ConditionalCompareObjectNotEqual(rowAction["urc_Description"], string.Empty, TextCompare: false))
		{
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				text += "-";
			}
			text = Conversions.ToString(Operators.ConcatenateObject(text, rowAction["urc_Description"]));
		}
		UserLinkDataItem userLinkDataItem = new UserLinkDataItem(text);
		userLinkDataItem.DataRow = rowAction;
		userLinkDataItem.TextImageRelation = TextImageRelation.ImageBeforeText;
		if (img != null)
		{
			userLinkDataItem.Image = img;
		}
		Items.Add(userLinkDataItem);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			UserLinkDataItem itemAtPoint = GetItemAtPoint(e.Location);
			if (itemAtPoint != null)
			{
				SelectedItem = itemAtPoint;
				m_menuItems.Show(PointToScreen(e.Location));
			}
		}
		base.OnMouseDown(e);
	}

	private UserLinkDataItem GetItemAtPoint(Point p)
	{
		RadElement elementAtPoint = ElementTree.GetElementAtPoint(p);
		if (elementAtPoint is RadListVisualItem)
		{
			return (UserLinkDataItem)((RadListVisualItem)elementAtPoint).Data;
		}
		return null;
	}

	private void PanelUserLinks_DragOver(object sender, DragEventArgs e)
	{
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("LVListViewItemData", autoConvert: true));
			if (objectValue != null)
			{
				if (objectValue is LVListViewItemData)
				{
					LVListViewItemData lVListViewItemData = (LVListViewItemData)objectValue;
					e.Effect = DragDropEffects.Link;
				}
				else if (objectValue is LVListViewItemData[])
				{
					LVListViewItemData[] array = (LVListViewItemData[])objectValue;
					e.Effect = DragDropEffects.Link;
				}
				else if (objectValue is LVListViewItemTelerikData)
				{
					LVListViewItemTelerikData lVListViewItemTelerikData = (LVListViewItemTelerikData)objectValue;
					e.Effect = DragDropEffects.Link;
				}
				else if (objectValue is LVListViewItemTelerikData[])
				{
					LVListViewItemTelerikData[] array2 = (LVListViewItemTelerikData[])objectValue;
					e.Effect = DragDropEffects.Link;
				}
			}
			else
			{
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("FileNameW", autoConvert: true));
				if (objectValue != null)
				{
					e.Effect = DragDropEffects.Link;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			e.Effect = DragDropEffects.None;
			ProjectData.ClearProjectError();
		}
	}

	private void PanelUserLinks_DragDrop(object sender, DragEventArgs e)
	{
		checked
		{
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("LVListViewItemData", autoConvert: true));
				if (objectValue != null)
				{
					if (objectValue is LVListViewItemData)
					{
						LVListViewItemData data = (LVListViewItemData)objectValue;
						AppendLinkToList(data);
						return;
					}
					if (objectValue is LVListViewItemData[])
					{
						LVListViewItemData[] array = (LVListViewItemData[])objectValue;
						{
							foreach (LVListViewItemData item in (IEnumerable)objectValue)
							{
								AppendLinkToList(item);
							}
							return;
						}
					}
					if (objectValue is LVListViewItemTelerikData)
					{
						LVListViewItemTelerikData data2 = (LVListViewItemTelerikData)objectValue;
						AppendLinkToList(data2);
					}
					else
					{
						if (!(objectValue is LVListViewItemTelerikData[]))
						{
							return;
						}
						LVListViewItemTelerikData[] array2 = (LVListViewItemTelerikData[])objectValue;
						{
							foreach (LVListViewItemTelerikData item2 in (IEnumerable)objectValue)
							{
								AppendLinkToList(item2);
							}
							return;
						}
					}
					return;
				}
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("FileNameW", autoConvert: true));
				if (objectValue != null)
				{
					int num = ((Array)objectValue).Length - 1;
					for (int i = 0; i <= num; i++)
					{
						AppendFileLinkToList(Conversions.ToString(NewLateBinding.LateIndexGet((Array)objectValue, new object[1] { i }, null)));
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

	private void AppendFileLinkToList(string inputfile)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputfile);
		Image image = ShellIcon.GetSmallIcon(inputfile).ToBitmap();
		WsUsers wsUsers = new WsUsers();
		WsSchemas wsSchemas = new WsSchemas();
		DataSet dataSet = wsSchemas.Open(m_frm, "LV_UserFavoriteRecord");
		DataRow dataRow = dataSet.Tables[0].NewRow();
		dataRow["urc_ID"] = -1;
		dataRow["urc_UserID"] = m_CurrentUserID;
		dataRow["urc_AssemblyName"] = DBNull.Value;
		dataRow["urc_ClassName"] = inputfile;
		dataRow["urc_Name"] = fileNameWithoutExtension;
		if (dataRow.Table.Columns.Contains("urc_Image"))
		{
			if (image != null)
			{
				dataRow["urc_Image"] = Tools.SerializeImage(image);
			}
			else
			{
				dataRow["urc_Image"] = new byte[1];
			}
		}
		dataRow["urc_Description"] = DBNull.Value;
		dataRow["urc_RecordID"] = DBNull.Value;
		dataRow["urc_DomainID"] = m_frm.DomainID;
		dataSet.Tables[0].Rows.Add(dataRow);
		if (wsUsers.UpdateUserFavorite(dataSet, m_frm) > 0)
		{
			AddLink(dataSet.Tables[0].Rows[0], image);
		}
	}

	private void AppendLinkToList(LVListViewItemTelerikData data)
	{
		LVListViewTelerik.LVListViewItem item = data.Item;
		if (Operators.CompareString(data.EditAssembly, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string value = item.Text;
			string value2 = ((Operators.CompareString(data.Caption, string.Empty, TextCompare: false) == 0) ? "UNKNOWN" : data.Caption);
			WsUsers wsUsers = new WsUsers();
			WsSchemas wsSchemas = new WsSchemas();
			DataSet dataSet = wsSchemas.Open(m_frm, "LV_UserFavoriteRecord");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["urc_ID"] = -1;
			dataRow["urc_UserID"] = m_CurrentUserID;
			dataRow["urc_AssemblyName"] = data.EditAssembly;
			dataRow["urc_ClassName"] = data.EditTypeName;
			if (dataRow.Table.Columns.Contains("urc_Param") && Operators.CompareString(data.EditParam, string.Empty, TextCompare: false) != 0)
			{
				dataRow["urc_Param"] = data.EditParam;
			}
			dataRow["urc_Name"] = value;
			dataRow["urc_Description"] = value2;
			dataRow["urc_RecordID"] = RuntimeHelpers.GetObjectValue(item.Tag);
			dataRow["urc_DomainID"] = m_frm.DomainID;
			if (dataRow.Table.Columns.Contains("urc_Image"))
			{
				dataRow["urc_Image"] = new byte[1];
			}
			dataSet.Tables[0].Rows.Add(dataRow);
			if (wsUsers.UpdateUserFavorite(dataSet, m_frm) > 0)
			{
				AddLink(dataSet.Tables[0].Rows[0], (Image)null);
			}
		}
	}

	private void AppendLinkToList(LVListViewItemData data)
	{
		LVListView.LVListViewItem lVListViewItem = (LVListView.LVListViewItem)data.Item;
		if (Operators.CompareString(data.EditAssemply, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string value = lVListViewItem.Text;
			string value2;
			if (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) != 0)
			{
				value2 = data.Caption;
			}
			else
			{
				value2 = ((!(data.Item.ListView.GetContainerControl() is Form)) ? "UNKNOWN" : ((Form)data.Item.ListView.GetContainerControl()).Text);
			}
			WsUsers wsUsers = new WsUsers();
			WsSchemas wsSchemas = new WsSchemas();
			DataSet dataSet = wsSchemas.Open(m_frm, "LV_UserFavoriteRecord");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["urc_ID"] = -1;
			dataRow["urc_UserID"] = m_CurrentUserID;
			dataRow["urc_AssemblyName"] = data.EditAssemply;
			dataRow["urc_ClassName"] = data.EditTypeName;
			if (dataRow.Table.Columns.Contains("urc_Param") && Operators.CompareString(data.EditParam, string.Empty, TextCompare: false) != 0)
			{
				dataRow["urc_Param"] = data.EditParam;
			}
			dataRow["urc_Name"] = value;
			dataRow["urc_Description"] = value2;
			dataRow["urc_RecordID"] = RuntimeHelpers.GetObjectValue(lVListViewItem.Tag);
			dataRow["urc_DomainID"] = m_frm.DomainID;
			if (dataRow.Table.Columns.Contains("urc_Image"))
			{
				dataRow["urc_Image"] = new byte[1];
			}
			dataSet.Tables[0].Rows.Add(dataRow);
			if (wsUsers.UpdateUserFavorite(dataSet, m_frm) > 0)
			{
				AddLink(dataSet.Tables[0].Rows[0], (Image)null);
			}
		}
	}

	protected override void OnItemDataBinding(object sender, ListItemDataBindingEventArgs args)
	{
		args.NewItem = new UserLinkDataItem();
		base.OnItemDataBinding(RuntimeHelpers.GetObjectValue(sender), args);
	}
}
