using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Users;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class PanelUserFavorites : Panel
{
	private LVBasicForm m_frm;

	private ContextMenuStrip m_Menu;

	private DataSet m_dsUserFavoritesFolder;

	private DataSet m_dsUserFavoritesAction;

	private const int Action_Remove = 1;

	private const int Action_NewAction = 2;

	private int m_x;

	private int m_y;

	private int m_CurrentUserID;

	public PanelUserFavorites()
	{
		Resize += PanelUserFavorites_Resize;
		m_x = 16;
		BackColor = Color.White;
		AutoScroll = true;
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
			m_Menu = new ContextMenuStrip();
			LVMenuStripItem lVMenuStripItem = new LVMenuStripItem();
			lVMenuStripItem.Text = m_frm.GetFormMessage("NewAction");
			lVMenuStripItem.Tag = "NewAction";
			lVMenuStripItem.Enabled = true;
			lVMenuStripItem.Click += MenuHandler;
			m_Menu.Items.Add(lVMenuStripItem);
			ContextMenuStrip = m_Menu;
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
		DataSet dataSet = wsUsers.OpenUserFavoriteAction(m_CurrentUserID, m_frm);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			dataSet.Tables[0].TableName = "V_UserFavoritesAction";
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				AddUserFavorite(row, RuntimeHelpers.GetObjectValue(row["ufa_Image"]));
			}
		}
		dataSet = null;
	}

	private void Link_ItemAdd(object sender, EventArgs e)
	{
		try
		{
			ControlRoutines controlRoutines = new ControlRoutines();
			frmAction frmAction2 = (frmAction)controlRoutines.CreateFormFromAssembly(m_frm, "LVMain", "frmAction", 0, AllowMultiple: false, null, modal: true);
			controlRoutines.ShowForm(frmAction2, modal: true);
			if (frmAction2.Datarow != null)
			{
				AddAction(frmAction2.Datarow, frmAction2.ActionImage);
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
					LoadUserFavorites();
					PanelUserFavorites_Resize(this, new EventArgs());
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
			if (sender is ActionLink && ((ActionLink)sender).Tag is DataRow)
			{
				DataRow dataRow = (DataRow)((ActionLink)sender).Tag;
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(), "V_UserFavoritesAction".ToLower(), TextCompare: false) == 0 && (!dataRow.IsNull("act_AssemblyName") & !dataRow.IsNull("act_ClassName")))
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
		ActionLink actionLink = new ActionLink(m_frm);
		actionLink.Location = new Point(30, m_y);
		checked
		{
			if (Parent != null)
			{
				actionLink.Size = new Size(Parent.Width - 16, 28);
			}
			actionLink.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			actionLink.Tag = rowAction;
			actionLink.Text = Conversions.ToString(rowAction["ActionName"]);
			actionLink.ItemAdd += Link_ItemAdd;
			actionLink.ItemRemoved += Link_ItemRemoved;
			actionLink.LinkClicked += Link_Clicked;
			Controls.Add(actionLink);
			if (img != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(img)))
			{
				PictureBox pictureBox = new PictureBox();
				pictureBox.Size = new Size(16, 16);
				pictureBox.Location = new Point(8, m_y);
				pictureBox.Image = Mantis.LVision.Users.CImage.DeserializeImage((byte[])img);
				if (pictureBox.Image != null)
				{
					((Bitmap)pictureBox.Image).MakeTransparent();
				}
				actionLink.Picture = pictureBox;
				Controls.Add(pictureBox);
			}
			m_y += 27;
		}
	}

	private void MenuHandler(object sender, EventArgs e)
	{
		try
		{
			if (!(sender is LVMenuStripItem))
			{
				return;
			}
			LVMenuStripItem lVMenuStripItem = (LVMenuStripItem)sender;
			if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "NewAction", TextCompare: false) == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				frmAction frmAction2 = (frmAction)controlRoutines.CreateFormFromAssembly(m_frm, "LVMain", "frmAction", 0, AllowMultiple: false, null, modal: true);
				controlRoutines.ShowForm(frmAction2, modal: true);
				if (frmAction2.Datarow != null)
				{
					AddAction(frmAction2.Datarow, frmAction2.ActionImage);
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

	private void AddAction(DataRow row, byte[] actionImage)
	{
		if (m_dsUserFavoritesAction == null)
		{
			WsSchemas wsSchemas = new WsSchemas();
			m_dsUserFavoritesAction = wsSchemas.Open(m_frm, "V_UserFavoritesAction");
			wsSchemas = null;
		}
		DataSet dataSet = m_dsUserFavoritesAction.Clone();
		DataRow dataRow = dataSet.Tables[0].NewRow();
		dataRow["ufa_id"] = -1;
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
		dataSet.Tables[0].Rows.Add(dataRow);
		WsUsers wsUsers = new WsUsers();
		if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0)
		{
			if (actionImage != null)
			{
				AddUserFavorite(dataSet.Tables[0].Rows[0], actionImage);
			}
			else
			{
				AddUserFavorite(dataSet.Tables[0].Rows[0], DBNull.Value);
			}
		}
	}

	private void PanelUserFavorites_Resize(object sender, EventArgs e)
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
}
