using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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

public class PanelModules : UserControl
{
	public delegate void ModuleChangedEventHandler(object sender, EventArgsModule e);

	private IContainer components;

	private int m_x;

	private int m_y;

	private LVBasicForm m_frm;

	public event ModuleChangedEventHandler ModuleChanged;

	public PanelModules()
	{
		m_x = 16;
		InitializeComponent();
		BackColor = Color.White;
		AutoScroll = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
	}

	public void Init(LVBasicForm frm)
	{
		try
		{
			m_frm = frm;
			LoadModules();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadModules()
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
		DataSet dataSet = wsUsers.OpenModule(m_frm);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if ((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached))
				{
					AddModule(row, null);
				}
			}
		}
		dataSet = null;
	}

	private void AddModule(DataRow rowAction, object img)
	{
		if (rowAction.IsNull("mod_InstalledLED") || Operators.ConditionalCompareObjectNotEqual(rowAction["mod_InstalledLED"], 1, TextCompare: false))
		{
			return;
		}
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
			actionLink.Text = Conversions.ToString(rowAction["ModuleName"]);
			actionLink.LinkClicked += Link_Clicked;
			Controls.Add(actionLink);
			if (img != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(img)) && img is byte[] && ((byte[])img).Length > 0)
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
			m_y += 35;
		}
	}

	private void Link_Clicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (sender is ActionLink && ((ActionLink)sender).Tag is DataRow)
			{
				DataRow dataRow = (DataRow)((ActionLink)sender).Tag;
				ModuleChanged?.Invoke(this, new EventArgsModule(Conversions.ToString(dataRow["ModuleName"]), Conversions.ToString(dataRow["mod_ShortName"]), Conversions.ToInteger(dataRow["mod_ID"])));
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
}
