using System;
using System.Drawing;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class ActionLink : LinkLabel
{
	public delegate void ItemRenameEventHandler(object sender, EventArgs e);

	public delegate void ItemRemovedEventHandler(object sender, EventArgs e);

	public delegate void ItemAddEventHandler(object sender, EventArgs e);

	private LVBasicForm m_frm;

	private ContextMenuStrip m_Menu;

	public PictureBox Picture;

	public bool DisplayNew;

	public event ItemRenameEventHandler ItemRename;

	public event ItemRemovedEventHandler ItemRemoved;

	public event ItemAddEventHandler ItemAdd;

	public ActionLink(LVBasicForm frm)
	{
		DisplayNew = true;
		m_frm = frm;
		m_Menu = new ContextMenuStrip();
		LVMenuStripItem lVMenuStripItem;
		if (DisplayNew)
		{
			lVMenuStripItem = new LVMenuStripItem();
			lVMenuStripItem.Text = m_frm.GetFormMessage("NewAction");
			lVMenuStripItem.Tag = "NewAction";
			lVMenuStripItem.Enabled = true;
			lVMenuStripItem.Click += MenuHandler;
			m_Menu.Items.Add(lVMenuStripItem);
		}
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("Edit");
		lVMenuStripItem.Tag = "Rename";
		lVMenuStripItem.Enabled = true;
		lVMenuStripItem.Click += MenuHandler;
		m_Menu.Items.Add(lVMenuStripItem);
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("Remove");
		lVMenuStripItem.Tag = "Remove";
		lVMenuStripItem.Enabled = true;
		lVMenuStripItem.Click += MenuHandler;
		m_Menu.Items.Add(lVMenuStripItem);
		ContextMenuStrip = m_Menu;
	}

	private void MenuHandler(object sender, EventArgs e)
	{
		try
		{
			if (sender is LVMenuStripItem)
			{
				LVMenuStripItem lVMenuStripItem = (LVMenuStripItem)sender;
				if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "Remove", TextCompare: false) == 0)
				{
					ItemRemoved?.Invoke(this, new EventArgs());
				}
				else if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "NewAction", TextCompare: false) == 0)
				{
					ItemAdd?.Invoke(this, new EventArgs());
				}
				else if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "Rename", TextCompare: false) == 0)
				{
					ItemRename?.Invoke(this, new EventArgs());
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

	protected override void OnParentChanged(EventArgs e)
	{
		try
		{
			Size = new Size(checked(Parent.Width - 30), 28);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
