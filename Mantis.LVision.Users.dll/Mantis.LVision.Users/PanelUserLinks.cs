#define TRACE
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class PanelUserLinks : LVPanelControl
{
	private struct SHFILEINFO
	{
		public IntPtr hIcon;

		public int iIcon;

		public int dwAttributes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szDisplayName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string szTypeName;
	}

	private const int SHGFI_ICON = 256;

	private const int SHGFI_SMALLICON = 1;

	private const int SHGFI_LARGEICON = 0;

	private const int SHGFI_USEFILEATTRIBUTES = 16;

	private LVBasicForm m_frm;

	private ToolTip m_Tooltip;

	private DataSet m_dsUserFavoritesFolder;

	private DataSet m_dsUserFavoritesAction;

	private const int Action_Remove = 1;

	private const int Action_NewAction = 2;

	private const int Action_Rename = 3;

	private int m_x;

	private int m_y;

	private int m_CurrentUserID;

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int DestroyIcon(int hIcon);

	[DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr SHGetFileInfo([MarshalAs(UnmanagedType.VBByRefStr)] ref string pszPath, int dwFileAttributes, ref SHFILEINFO psfi, int cbFileInfo, int uFlags);

	public PanelUserLinks()
	{
		DragOver += PanelUserLinks_DragOver;
		DragDrop += PanelUserLinks_DragDrop;
		Resize += PanelUserLinks_Resize;
		m_x = 16;
		m_y = 4;
		AllowDrop = true;
		BackColor = SystemColors.Window;
		AutoScroll = true;
	}

	public void Init(LVBasicForm frm, int user_id = -1)
	{
		try
		{
			m_Tooltip = new ToolTip();
			m_frm = frm;
			if (user_id == -1)
			{
				m_CurrentUserID = m_frm.UserID;
			}
			else
			{
				m_CurrentUserID = user_id;
			}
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
		bool flag = true;
		m_y = 0;
		while (flag)
		{
			flag = false;
			foreach (Control control in Controls)
			{
				if ((control is ActionLink) | (control is PictureBox))
				{
					Controls.Remove(control);
					flag = true;
					break;
				}
			}
		}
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
				AddLink(row, DBNull.Value);
			}
			else
			{
				AddLink(row, RuntimeHelpers.GetObjectValue(row["urc_Image"]));
			}
		}
	}

	private void Link_ItemRename(object sender, EventArgs e)
	{
		try
		{
			if (!(sender is ActionLink) || !(((ActionLink)sender).Tag is DataRow))
			{
				return;
			}
			DataRow dataRow = (DataRow)((ActionLink)sender).Tag;
			WsUsers wsUsers = new WsUsers();
			string text = default;
			if (!dataRow.IsNull("urc_Name"))
			{
				text = Conversions.ToString(dataRow["urc_Name"]);
			}
			if (!dataRow.IsNull("urc_Description") && Operators.ConditionalCompareObjectNotEqual(dataRow["urc_Description"], string.Empty, TextCompare: false))
			{
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text += " - ";
				}
				text = Conversions.ToString(Operators.ConcatenateObject(text, dataRow["urc_Description"]));
			}
			text = Interaction.InputBox("Name", Parent.Text, text);
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && wsUsers.RenameUserFavorite(Conversions.ToInteger(dataRow["urc_ID"]), text, "", m_frm) > 0)
			{
				LoadUserAction();
				PanelUserLinks_Resize(this, new EventArgs());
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

	private void Link_ItemRemoved(object sender, EventArgs e)
	{
		try
		{
			if (sender is ActionLink && ((ActionLink)sender).Tag is DataRow)
			{
				DataRow dataRow = (DataRow)((ActionLink)sender).Tag;
				WsUsers wsUsers = new WsUsers();
				if (wsUsers.RemoveUserFavorite(Conversions.ToInteger(dataRow["urc_ID"]), m_frm) > 0)
				{
					LoadUserAction();
					PanelUserLinks_Resize(this, new EventArgs());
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

	private void Link_Clicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (m_frm.UserID == m_CurrentUserID && sender is ActionLink && ((ActionLink)sender).Tag is DataRow)
			{
				DataRow dataRow = (DataRow)((ActionLink)sender).Tag;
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
		ActionLink actionLink = new ActionLink(m_frm);
		actionLink.DisplayNew = false;
		actionLink.Location = new Point(30, m_y);
		checked
		{
			if (Parent != null)
			{
				actionLink.Size = new Size(Parent.Width - 16, 28);
			}
			actionLink.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			actionLink.Tag = rowAction;
			if (!rowAction.IsNull("urc_Name"))
			{
				actionLink.Text = Conversions.ToString(rowAction["urc_Name"]);
			}
			if (!rowAction.IsNull("urc_Description") && Operators.ConditionalCompareObjectNotEqual(rowAction["urc_Description"], string.Empty, TextCompare: false))
			{
				if (Operators.CompareString(actionLink.Text, string.Empty, TextCompare: false) != 0)
				{
					actionLink.Text += " - ";
				}
				ActionLink actionLink2;
				(actionLink2 = actionLink).Text = Conversions.ToString(Operators.ConcatenateObject(actionLink2.Text, rowAction["urc_Description"]));
			}
			actionLink.ItemRename += Link_ItemRename;
			actionLink.ItemRemoved += Link_ItemRemoved;
			actionLink.LinkClicked += Link_Clicked;
			Controls.Add(actionLink);
			m_Tooltip.SetToolTip(actionLink, actionLink.Text);
			if (img is byte[] && ((byte[])img).Length > 1 && img != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(img)))
			{
				PictureBox pictureBox = new PictureBox();
				pictureBox.Size = new Size(16, 16);
				pictureBox.Location = new Point(8, m_y);
				if (img is Image)
				{
					pictureBox.Image = (Image)img;
				}
				else
				{
					try
					{
						pictureBox.Image = CImage.DeserializeImage((byte[])img);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Trace.WriteLine(ex2.Message + "\r\n" + ex2.StackTrace);
						ProjectData.ClearProjectError();
					}
				}
				if (pictureBox.Image != null)
				{
					((Bitmap)pictureBox.Image).MakeTransparent();
				}
				actionLink.Picture = pictureBox;
				Controls.Add(pictureBox);
				m_Tooltip.SetToolTip(pictureBox, actionLink.Text);
			}
			m_y += actionLink.ClientSize.Height + 3;
		}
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
			}
			else
			{
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("FileName", autoConvert: true));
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
					return;
				}
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("FileName", autoConvert: true));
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
		Image image = LoadIcon(inputfile);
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
				dataRow["urc_Image"] = CImage.SerializeImage(image);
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

	private void AppendLinkToList(LVListViewItemData data)
	{
		LVListView.LVListViewItem lVListViewItem = (LVListView.LVListViewItem)data.Item;
		if (Operators.CompareString(data.EditAssemply, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string value = lVListViewItem.Text + " ";
			string caption = default;
			if (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) != 0)
			{
				caption = data.Caption;
			}
			else if (data.Item.ListView.GetContainerControl() is Form)
			{
				caption = ((Form)data.Item.ListView.GetContainerControl()).Text;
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
			dataRow["urc_Description"] = caption;
			dataRow["urc_RecordID"] = RuntimeHelpers.GetObjectValue(lVListViewItem.Tag);
			dataRow["urc_DomainID"] = m_frm.DomainID;
			if (dataRow.Table.Columns.Contains("urc_Image"))
			{
				dataRow["urc_Image"] = new byte[1];
			}
			dataSet.Tables[0].Rows.Add(dataRow);
			if (wsUsers.UpdateUserFavorite(dataSet, m_frm) > 0)
			{
				AddLink(dataSet.Tables[0].Rows[0], DBNull.Value);
			}
		}
	}

	private void PanelUserLinks_Resize(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				m_y = 0;
				foreach (Control control in Controls)
				{
					if (control is ActionLink)
					{
						control.Location = new Point(30, m_y);
						Graphics graphics = control.CreateGraphics();
						SizeF sizeF = graphics.MeasureString(control.Text, control.Font, Width - 30);
						graphics.Dispose();
						graphics = null;
						control.Size = new Size(Width - 30, (int)Math.Round(sizeF.Height));
						if (((ActionLink)control).Picture != null)
						{
							((ActionLink)control).Picture.Size = new Size(16, 16);
							((ActionLink)control).Picture.Location = new Point(8, m_y);
						}
						m_y += control.ClientSize.Height + 5;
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

	private Image LoadIcon(string filename)
	{
		SHFILEINFO psfi = new SHFILEINFO
		{
			szDisplayName = new string('\0', 260),
			szTypeName = new string('\0', 80)
		};
		string pszPath = filename;
		IntPtr intPtr = SHGetFileInfo(ref pszPath, 0, ref psfi, Marshal.SizeOf(psfi), 273);
		Icon icon = default;
		try
		{
			icon = Icon.FromHandle(psfi.hIcon);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		if (icon != null)
		{
			return icon.ToBitmap();
		}
		Image result = default;
		return result;
	}
}
