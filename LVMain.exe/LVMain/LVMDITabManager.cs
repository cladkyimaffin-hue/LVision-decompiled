using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Localization;
using Telerik.WinControls.UI;

namespace LVMain;

public class LVMDITabManager : RadPageView
{
	private Form m_ParentForm;

	private MdiClient m_MdiClient;

	private MenuStrip m_MenuStrip;

	private bool m_AutoDocking;

	private bool m_Docked;

	private List<ToolStripItem> m_HiddenMenuItems;

	private RadPageViewStripButtonElement m_UndockButton;

	private bool m_WasDocked;

	private Dictionary<Form, Size> m_RestoreSize;

	private Form m_ResizingForm;

	public bool AutoDocking
	{
		get
		{
			return m_AutoDocking;
		}
		set
		{
			m_AutoDocking = value;
			RefreshUI(checkStateOfWindows: true);
		}
	}

	public bool Docked
	{
		get
		{
			return m_Docked;
		}
		set
		{
			m_Docked = value;
			m_WasDocked = value;
			if (m_Docked)
			{
				if (m_MdiClient != null)
				{
					m_MdiClient.BackColor = BackColor;
				}
			}
			else if (m_MdiClient != null)
			{
				m_MdiClient.BackColor = SystemColors.AppWorkspace;
			}
		}
	}

	public override string ThemeClassName
	{
		get
		{
			return "Telerik.WinControls.UI.RadPageView";
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	public LVMDITabManager()
	{
		m_AutoDocking = false;
		m_Docked = false;
		m_HiddenMenuItems = new List<ToolStripItem>();
		m_WasDocked = false;
		m_RestoreSize = new Dictionary<Form, Size>();
		m_ResizingForm = null;
		ModifyPageViewUI();
		AddUnDockButton();
		Visible = false;
	}

	private void ModifyPageViewUI()
	{
		((RadPageViewStripElement)GetChildAt(0)).NewItemVisibility = StripViewNewItemVisibility.Hidden;
		((RadPageViewStripElement)GetChildAt(0)).StripButtons = StripViewButtons.All;
		((RadPageViewStripElement)GetChildAt(0)).DefaultSize = new Size(0, 35);
		((RadPageViewStripElement)GetChildAt(0)).Padding = new Padding(5, 5, 6, 0);
		((RadPageViewLabelElement)GetChildAt(0).GetChildAt(2)).Visibility = ElementVisibility.Collapsed;
		((RadPageViewLabelElement)GetChildAt(0).GetChildAt(3)).Visibility = ElementVisibility.Collapsed;
		((RadPageViewContentAreaElement)GetChildAt(0).GetChildAt(1)).Visibility = ElementVisibility.Hidden;
		Dock = DockStyle.Top;
		Height = 35;
	}

	private void AddUnDockButton()
	{
		Predicate<RadElement> predicate = IsStripViewButtonsPanel;
		List<RadElement> descendants = ViewElement.GetDescendants(predicate, TreeTraversalMode.BreadthFirst);
		if (descendants.Count > 0)
		{
			RadPageViewLocalizationProvider currentProvider = LocalizationProvider<RadPageViewLocalizationProvider>.CurrentProvider;
			m_UndockButton = new RadPageViewStripButtonElement();
			StripViewButtonsPanel stripViewButtonsPanel = (StripViewButtonsPanel)descendants[0];
			m_UndockButton.ThemeRole = "StripViewCloseButton";
			m_UndockButton.Image = GenerateUnDockImage();
			m_UndockButton.Tag = StripViewButtons.All;
			m_UndockButton.ToolTipText = "UnDock";
			m_UndockButton.Click += OnUndockClick;
			stripViewButtonsPanel.Children.Insert(checked(stripViewButtonsPanel.Children.Count - 2), m_UndockButton);
		}
	}

	private bool IsStripViewButtonsPanel(RadElement obj)
	{
		if (obj is StripViewButtonsPanel)
		{
			return true;
		}
		return false;
	}

	private void OnUndockClick(object sender, EventArgs e)
	{
		UndockWindows();
	}

	protected virtual Image GenerateUnDockImage()
	{
		string s = "iVBORw0KGgoAAAANSUhEUgAAAAsAAAALCAYAAACprHcmAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAADRJREFUKFNjYCAT/Afqw4dRjCVZMS5HgQwCA2JMJF8xPuthNsOdQdCtyG4mSTHR4Ut0HAIAJcIzzTDrVJoAAAAASUVORK5CYII=";
		byte[] array = Convert.FromBase64String(s);
		MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
		memoryStream.Write(array, 0, array.Length);
		return Image.FromStream(memoryStream, useEmbeddedColorManagement: true);
	}

	protected override void OnPageRemoving(RadPageViewCancelEventArgs e)
	{
		if (e.Page.Tag is Form form)
		{
			form.Close();
			e.Cancel = true;
		}
		else
		{
			base.OnPageRemoving(e);
		}
	}

	protected override void OnPageRemoved(RadPageViewEventArgs e)
	{
		base.OnPageRemoved(e);
		if (Pages.Count == 0 && Docked)
		{
			m_UndockButton.Enabled = false;
		}
	}

	protected override void OnPageAdded(RadPageViewEventArgs e)
	{
		base.OnPageAdded(e);
		if (Docked)
		{
			m_UndockButton.Enabled = true;
		}
	}

	protected override void OnParentChanged(EventArgs e)
	{
		base.OnParentChanged(e);
		if (Parent != null)
		{
			m_ParentForm = Parent as Form;
			if (m_ParentForm == null)
			{
				return;
			}
			if (m_ParentForm.IsMdiContainer)
			{
				m_ParentForm.MdiChildActivate += MDIFormActive;
				m_ParentForm.ControlAdded -= MainFormMDIAdded;
				foreach (Control control in m_ParentForm.Controls)
				{
					if (control is MdiClient)
					{
						m_MdiClient = (MdiClient)control;
						if (m_MenuStrip != null)
						{
							break;
						}
					}
					else if (control is MenuStrip)
					{
						if (m_MenuStrip == null)
						{
							m_MenuStrip = (MenuStrip)control;
						}
						if (m_MdiClient != null)
						{
							break;
						}
					}
				}
				if (m_MdiClient != null)
				{
					m_MdiClient.ControlAdded += MDIFormAdded;
					m_MdiClient.ControlRemoved += MDIFormRemoved;
				}
				if (m_MenuStrip != null)
				{
					m_MenuStrip.ItemAdded += MenuStripItemAdd;
				}
				else
				{
					m_ParentForm.ControlAdded += MainFormMDIAdded;
				}
			}
			else
			{
				m_ParentForm.ControlAdded += MainFormMDIAdded;
			}
		}
		else
		{
			Visible = false;
		}
	}

	protected override void OnSelectedPageChanged(EventArgs e)
	{
		base.OnSelectedPageChanged(e);
		RadPageViewPage selectedPage = SelectedPage;
		if (selectedPage != null && SelectedPage.Tag is Form form)
		{
			form.Activate();
		}
	}

	private void MDIFormActive(object sender, EventArgs e)
	{
		Form activeMdiChild = m_ParentForm.ActiveMdiChild;
		foreach (RadPageViewPage page in Pages)
		{
			if (page.Tag == activeMdiChild)
			{
				SelectedPage = page;
			}
		}
	}

	private void MainFormMDIAdded(object sender, ControlEventArgs e)
	{
		if (e.Control is MdiClient)
		{
			OnParentChanged(EventArgs.Empty);
		}
		else if (e.Control is MenuStrip && m_MenuStrip == null)
		{
			m_MenuStrip = (MenuStrip)e.Control;
			m_MenuStrip.ItemAdded += MenuStripItemAdd;
			if (m_MdiClient != null)
			{
				m_ParentForm.ControlAdded -= MainFormMDIAdded;
			}
		}
	}

	private void MenuStripItemAdd(object sender, ToolStripItemEventArgs e)
	{
		if (!m_AutoDocking)
		{
			return;
		}
		if (Operators.CompareString(e.Item.GetType().ToString(), "System.Windows.Forms.MdiControlStrip+ControlBoxMenuItem", TextCompare: false) == 0)
		{
			e.Item.Visible = false;
			if (!m_HiddenMenuItems.Contains(e.Item))
			{
				m_HiddenMenuItems.Add(e.Item);
			}
			if (!Docked)
			{
				DockWindows();
			}
		}
		else if (Operators.CompareString(e.Item.GetType().ToString(), "System.Windows.Forms.MdiControlStrip+SystemMenuItem", TextCompare: false) == 0)
		{
			e.Item.Visible = false;
			if (!m_HiddenMenuItems.Contains(e.Item))
			{
				m_HiddenMenuItems.Add(e.Item);
			}
			if (!Docked)
			{
				DockWindows();
			}
		}
	}

	private Bitmap GetImage(Icon icon, Size size)
	{
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.Clear(Color.Transparent);
			graphics.DrawIcon(icon, new Rectangle(0, 0, size.Width, size.Height));
		}
		return bitmap;
	}

	private void MDIFormAdded(object sender, ControlEventArgs e)
	{
		if (!(e.Control is Form form))
		{
			return;
		}
		if (!m_RestoreSize.ContainsKey(form))
		{
			m_RestoreSize.Add(form, form.Size);
		}
		else
		{
			m_RestoreSize[form] = form.Size;
		}
		RadPageViewPage radPageViewPage = new RadPageViewPage();
		radPageViewPage.Text = form.Text;
		radPageViewPage.Tag = form;
		if (form is LVBasicForm lVBasicForm)
		{
			FormTypeAttribute attribute = ExtendAttribute.GetAttribute<FormTypeAttribute>(lVBasicForm.GetType());
			if (attribute != null && attribute.FormImage != null)
			{
				radPageViewPage.Image = attribute.FormImage;
			}
			else if (m_ParentForm is frmMainClassic frmMainClassic2 && lVBasicForm.SecurityCode != null && frmMainClassic2.MainToolbars.SecurityCodes.ContainsKey(lVBasicForm.SecurityCode))
			{
				radPageViewPage.Image = frmMainClassic2.MainToolbars.ImageProvider.get_ImageList(ImageSizeEnum.Small).Images[frmMainClassic2.MainToolbars.SecurityCodes[lVBasicForm.SecurityCode]];
				if (radPageViewPage.Image != null)
				{
					lVBasicForm.Icon = Icon.FromHandle(((Bitmap)radPageViewPage.Image).GetHicon());
				}
				else
				{
					radPageViewPage.Image = GetImage(form.Icon, new Size(16, 16));
				}
			}
		}
		else
		{
			radPageViewPage.Image = GetImage(form.Icon, new Size(16, 16));
		}
		form.Closed += MDIFormClosed;
		form.SizeChanged += MDIFormSizeChange;
		form.TextChanged += MDIFormTextChanged;
		if (form is LVBasicForm)
		{
			((LVBasicForm)form).ActivatingForm += ActivateForm;
		}
		else
		{
			form.Activated += ActivateForm;
		}
		Pages.Add(radPageViewPage);
		if (Docked)
		{
			form.WindowState = FormWindowState.Maximized;
		}
	}

	private void ActivateForm(object sender, EventArgs e)
	{
		if (sender is Form form)
		{
			form.Activate();
		}
	}

	private void MDIFormRemoved(object sender, EventArgs e)
	{
		MDIFormClosed(RuntimeHelpers.GetObjectValue(sender), EventArgs.Empty);
	}

	private void MDIFormClosed(object sender, EventArgs e)
	{
		if (!(sender is MdiClient))
		{
			foreach (RadPageViewPage page in Pages)
			{
				if (page.Tag == sender)
				{
					((Form)page.Tag).Closed -= MDIFormClosed;
					((Form)page.Tag).SizeChanged -= MDIFormSizeChange;
					((Form)page.Tag).TextChanged -= MDIFormTextChanged;
					page.Tag = null;
					Pages.Remove(page);
					break;
				}
			}
			if (m_RestoreSize.ContainsKey((Form)sender))
			{
				m_RestoreSize.Remove((Form)sender);
			}
		}
		else if (Pages.Count == 0 && Docked)
		{
			UndockWindows();
			m_WasDocked = true;
		}
	}

	private void MDIFormTextChanged(object sender, EventArgs e)
	{
		foreach (RadPageViewPage page in Pages)
		{
			if (page.Tag == sender)
			{
				page.Text = ((Form)sender).Text;
				break;
			}
		}
	}

	private void MDIFormSizeChange(object sender, EventArgs e)
	{
		if (sender is Form { WindowState: FormWindowState.Maximized })
		{
			RefreshUI(checkStateOfWindows: false);
		}
	}

	private void RefreshUI(bool checkStateOfWindows)
	{
		bool flag = false;
		if (checkStateOfWindows)
		{
			foreach (RadPageViewPage page in Pages)
			{
				if (page.Tag is Form { WindowState: FormWindowState.Maximized })
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag && m_AutoDocking)
		{
			if (!Docked)
			{
				DockWindows();
			}
		}
		else
		{
			if (!(!m_AutoDocking & Docked))
			{
				return;
			}
			Visible = false;
			foreach (ToolStripItem hiddenMenuItem in m_HiddenMenuItems)
			{
				hiddenMenuItem.Visible = true;
			}
			Docked = false;
		}
	}

	protected virtual void DockWindows()
	{
		Height = 35;
		Visible = true;
		Docked = true;
	}

	protected virtual void UndockWindows()
	{
		Height = 35;
		Visible = false;
		Docked = false;
		if (SelectedPage != null && SelectedPage.Tag is Form form)
		{
			form.WindowState = FormWindowState.Normal;
			if (m_RestoreSize.ContainsKey(form))
			{
				form.Size = m_RestoreSize[form];
			}
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Middle)
		{
			RadPageViewItem radPageViewItem = ViewElement.ItemFromPoint(e.Location);
			if (radPageViewItem != null && radPageViewItem.Page.Tag != null)
			{
				Form form = (Form)radPageViewItem.Page.Tag;
				form.Close();
			}
		}
		else
		{
			base.OnMouseUp(e);
		}
	}

	protected override void OnMouseDoubleClick(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			RadPageViewItem radPageViewItem = ViewElement.ItemFromPoint(e.Location);
			if (radPageViewItem != null && radPageViewItem.Page.Tag != null)
			{
				OnUndockClick(null, null);
			}
		}
		else
		{
			base.OnMouseDoubleClick(e);
		}
	}
}
