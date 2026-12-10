using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class UserHistory : RadListControl
{
	public delegate void ChangedEventHandler(object sender, EventArgs e);

	private frmMainBase m_frm;

	private int m_CurrentUserID;

	private RadContextMenu m_menu;

	private RadContextMenu m_menuItems;

	private LVSettingsManager m_UserHistoryManager;

	private UserHistoryData m_UserHistory;

	private static UserHistory m_History;

	public static UserHistoryData History => m_History.m_UserHistory;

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

	public static void Save()
	{
		if (m_History != null)
		{
			m_History.UpdateUserHistory();
		}
	}

	public UserHistory()
	{
		DoubleClick += [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
		{
			Item_Clicked(RuntimeHelpers.GetObjectValue(a0), (MouseEventArgs)a1);
		};
		m_menu = new RadContextMenu();
		m_menuItems = new RadContextMenu();
		m_History = this;
	}

	public void Init(frmMainBase frm, int user_id = -1)
	{
		try
		{
			m_frm = frm;
			m_UserHistoryManager = new LVSettingsManager("UserHistory", m_frm, typeof(UserHistoryData), Environment.SpecialFolder.LocalApplicationData);
			m_frm.FormRegistered += OnFormRegistered;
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
			radMenuItem.Text = m_frm.GetFormMessage("Remove");
			radMenuItem.Tag = "Remove";
			radMenuItem.Enabled = true;
			radMenuItem.Click += RemoveItem;
			m_menuItems.Items.Add(radMenuItem);
			LoadUserHistory();
			UpdateUserHistory();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void OnFormRegistered(object sender, FormEventArgs e)
	{
		if (e.Form is LVBasicForm lVBasicForm)
		{
			Image image = default;
			if (lVBasicForm != null && lVBasicForm.SecurityCode != null && m_frm.MainToolbars.SecurityCodes.ContainsKey(lVBasicForm.SecurityCode))
			{
				image = m_frm.MainToolbars.ImageProvider.get_ImageList(ImageSizeEnum.Small).Images[m_frm.MainToolbars.SecurityCodes[lVBasicForm.SecurityCode]];
			}
			if (image == null)
			{
				image = GetImage(lVBasicForm.Icon, new Size(16, 16));
			}
			if (lVBasicForm.ConstructParam == null || lVBasicForm.ConstructParam is string || lVBasicForm.ConstructParam is int)
			{
				UserHistoryData.Execute data = new UserHistoryData.Execute(lVBasicForm.AssemblyName, lVBasicForm.TypeName, lVBasicForm.Text, RuntimeHelpers.GetObjectValue(lVBasicForm.ConstructParam), lVBasicForm.LVFormType, lVBasicForm.CurrentID, image);
				AddUserHistory(data);
			}
		}
	}

	internal Bitmap GetImage(Icon icon, Size size)
	{
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.Transparent);
			graphics.DrawIcon(icon, new Rectangle(0, 0, size.Width, size.Height));
		}
		return bitmap;
	}

	private void RemoveItem(object sender, EventArgs e)
	{
		bool flag = false;
		if (SelectedItem != null && SelectedItem is UserHistoryItem)
		{
			m_UserHistory.History.Remove(((UserHistoryItem)SelectedItem).Execute);
			Items.Remove(SelectedItem);
			UpdateUserHistory();
		}
	}

	private void AddUserHistory(UserHistoryData.Execute data)
	{
		UserHistoryData.Execute execute = (from e in m_UserHistory.History
			where Operators.CompareString(e.Identity, data.Identity, TextCompare: false) == 0
			select (e)).FirstOrDefault();
		if (execute == null)
		{
			string messageCode = data.MessageCode;
			UserHistoryItem userHistoryItem = new UserHistoryItem(messageCode);
			userHistoryItem.Execute = data;
			data.ListItem = userHistoryItem;
			userHistoryItem.TextImageRelation = TextImageRelation.ImageBeforeText;
			if (data.Image != null)
			{
				userHistoryItem.Image = data.Image;
			}
			if (m_UserHistory.History.Count >= m_UserHistory.MaximumHistory)
			{
				m_UserHistory.History.RemoveAt(0);
				m_UserHistory.History.Add(data);
				Items.RemoveAt(0);
				Items.Add(userHistoryItem);
			}
			else
			{
				m_UserHistory.History.Add(data);
				Items.Add(userHistoryItem);
			}
			UpdateUserHistory();
		}
		else
		{
			execute.ListItem.Text = data.MessageCode;
			execute.Assembly = data.Assembly;
			execute.ClassName = data.ClassName;
			execute.ConstructParam = data.ConstructParam;
			execute.FormType = data.FormType;
			execute.ID = data.ID;
			execute.Identity = data.Identity;
			execute.Image = data.Image;
			execute.MessageCode = data.MessageCode;
			UpdateUserHistory();
		}
	}

	private void LoadUserHistory()
	{
		m_UserHistory = (UserHistoryData)m_UserHistoryManager.Load();
		foreach (UserHistoryData.Execute item in m_UserHistory.History)
		{
			UserHistoryItem userHistoryItem = new UserHistoryItem(item.MessageCode);
			userHistoryItem.Execute = item;
			item.ListItem = userHistoryItem;
			userHistoryItem.TextImageRelation = TextImageRelation.ImageBeforeText;
			if (item.Image != null)
			{
				userHistoryItem.Image = item.Image;
			}
			Items.Add(userHistoryItem);
		}
	}

	private void UpdateUserHistory()
	{
		if (m_UserHistory.MaximumHistory < m_UserHistory.History.Count)
		{
			while (m_UserHistory.History.Count > m_UserHistory.MaximumHistory)
			{
				m_UserHistory.History.RemoveAt(0);
				Items.RemoveAt(0);
			}
		}
		m_UserHistoryManager.Save(m_UserHistory);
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

	private RadListDataItem GetItemAtPoint(Point p)
	{
		RadElement elementAtPoint = ElementTree.GetElementAtPoint(p);
		if (elementAtPoint is RadListVisualItem)
		{
			return ((RadListVisualItem)elementAtPoint).Data;
		}
		return null;
	}

	private void Item_Clicked(object sender, MouseEventArgs e)
	{
		try
		{
			if (e.Button == MouseButtons.Left && SelectedItem != null && m_frm.UserID == m_CurrentUserID)
			{
				UserHistoryItem userHistoryItem = (UserHistoryItem)SelectedItem;
				UserHistoryData.Execute execute = userHistoryItem.Execute;
				ControlRoutines controlRoutines = new ControlRoutines();
				controlRoutines.ShowFormFromAssembly(m_frm, execute.Assembly, execute.ClassName, execute.ID, null, AllowMultiple: true, execute.ConstructParam);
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
