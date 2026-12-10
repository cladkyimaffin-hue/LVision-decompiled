using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class CustomizeToolStrip : Component
{
	private LVSettingsManager m_LayoutManager;

	private ToolItemsLayout m_ToolStripLayout;

	private MenuStrip m_MainMenuStrip;

	private RadMenu m_LVRadMenu;

	private StatusStrip m_StatusStrip;

	private ContextMenuStrip m_ContextMenuStrip;

	private ToolStripContainer m_ToolStripContainer;

	private ToolStripPanel m_TopToolStripPanel;

	private ToolStripPanel m_BottomToolStripPanel;

	private ToolStripPanel m_LeftToolStripPanel;

	private ToolStripPanel m_RightToolStripPanel;

	private RadRibbonBar m_RibbonBar;

	private Dictionary<string, ContextualTabGroup> m_Categories;

	private Dictionary<string, RibbonTab> m_Tabs;

	private Dictionary<string, RadRibbonBarGroup> m_ActionGroups;

	private ToolStripPanel[] m_ToolStripPanels;

	private LVBasicForm m_Frm;

	private Dictionary<string, ToolStrip> m_ToolStrips;

	private ImageList m_ImageList;

	private static bool m_CustomizeStripsOpen = false;

	private MainToolbars m_MainToolbars;

	internal static bool CustomizeStripsOpen => m_CustomizeStripsOpen;

	public MainToolbars MainToolbars
	{
		set
		{
			m_MainToolbars = value;
			if (m_MainToolbars == null)
			{
				return;
			}
			foreach (string key in m_MainToolbars.CommandCategories.Keys)
			{
				foreach (LVCommandCategory item in m_MainToolbars.CommandCategories[key])
				{
					if (!m_Categories.ContainsKey(item.CategoryCode))
					{
						ContextualTabGroup contextualTabGroup = new ContextualTabGroup();
						contextualTabGroup.Text = item.Category;
						contextualTabGroup.Visibility = ElementVisibility.Hidden;
						contextualTabGroup.Tag = item;
						m_Categories.Add(item.CategoryCode, contextualTabGroup);
					}
				}
			}
			RibbonTab ribbonTab;
			RadRibbonBarGroup radRibbonBarGroup;
			foreach (string key2 in m_MainToolbars.CommandGroups.Keys)
			{
				LVCommandGroup lVCommandGroup = m_MainToolbars.CommandGroups[key2];
				if (!m_Tabs.ContainsKey(lVCommandGroup.NameCode))
				{
					ribbonTab = new RibbonTab();
					ribbonTab.Text = lVCommandGroup.Name;
					m_Tabs.Add(lVCommandGroup.NameCode, ribbonTab);
				}
				else
				{
					ribbonTab = m_Tabs[lVCommandGroup.NameCode];
				}
				if (lVCommandGroup.Parent != null)
				{
					ContextualTabGroup contextualTabGroup = m_Categories[lVCommandGroup.Parent.CategoryCode];
					contextualTabGroup.TabItems.Add(ribbonTab);
				}
				ribbonTab.Visibility = ElementVisibility.Hidden;
				ribbonTab.Tag = lVCommandGroup;
				foreach (LVActionGroup actionGroup in lVCommandGroup.ActionGroups)
				{
					if (!m_ActionGroups.ContainsKey(lVCommandGroup.NameCode))
					{
						radRibbonBarGroup = new RadRibbonBarGroup();
						radRibbonBarGroup.Text = lVCommandGroup.Name;
						if (actionGroup.Orientation == ActionGroupOrientation.Horizontal)
						{
							radRibbonBarGroup.Orientation = Orientation.Horizontal;
						}
						else if (actionGroup.Orientation == ActionGroupOrientation.Vertical)
						{
							radRibbonBarGroup.Orientation = Orientation.Vertical;
						}
						else
						{
							radRibbonBarGroup.Orientation = Orientation.Horizontal;
						}
					}
					else
					{
						radRibbonBarGroup = m_ActionGroups[lVCommandGroup.NameCode];
					}
					radRibbonBarGroup.Visibility = ElementVisibility.Hidden;
					radRibbonBarGroup.Tag = actionGroup;
					ribbonTab.Items.Add(radRibbonBarGroup);
				}
			}
			ribbonTab = new RibbonTab(GetTranslatedText("CustomTools"));
			ribbonTab.Visibility = ElementVisibility.Hidden;
			ribbonTab.Name = "Custom";
			m_Tabs.Add("Custom", ribbonTab);
			radRibbonBarGroup = new RadRibbonBarGroup();
			radRibbonBarGroup.Name = "Custom";
			radRibbonBarGroup.Text = GetTranslatedText("CustomTools");
			radRibbonBarGroup.Visibility = ElementVisibility.Hidden;
			ribbonTab.Items.Add(radRibbonBarGroup);
			m_ActionGroups.Add("Custom", radRibbonBarGroup);
		}
	}

	public RadRibbonBar RibbonBar
	{
		get
		{
			return m_RibbonBar;
		}
		set
		{
			m_RibbonBar = value;
			if (m_RibbonBar != null)
			{
				m_RibbonBar.ContextMenuStrip = m_ContextMenuStrip;
			}
		}
	}

	public StatusStrip StatusStrip
	{
		get
		{
			return m_StatusStrip;
		}
		set
		{
			m_StatusStrip = value;
			if (m_StatusStrip != null)
			{
				m_StatusStrip.ContextMenuStrip = m_ContextMenuStrip;
			}
		}
	}

	public RadMenu LVRadMenu
	{
		get
		{
			return m_LVRadMenu;
		}
		set
		{
			m_LVRadMenu = value;
			if (m_LVRadMenu != null)
			{
				m_LVRadMenu.ContextMenuStrip = m_ContextMenuStrip;
			}
		}
	}

	public MenuStrip MainMenuStrip
	{
		get
		{
			return m_MainMenuStrip;
		}
		set
		{
			m_MainMenuStrip = value;
			if (m_MainMenuStrip != null)
			{
				m_MainMenuStrip.ContextMenuStrip = m_ContextMenuStrip;
			}
		}
	}

	public ToolStripContainer ToolStripContainer
	{
		get
		{
			return m_ToolStripContainer;
		}
		set
		{
			if (value != null)
			{
				if (m_ToolStripContainer == null || value != m_ToolStripContainer)
				{
					m_ToolStripContainer = value;
					TopToolStripPanel = m_ToolStripContainer.TopToolStripPanel;
					BottomToolStripPanel = m_ToolStripContainer.BottomToolStripPanel;
					LeftToolStripPanel = m_ToolStripContainer.LeftToolStripPanel;
					RightToolStripPanel = m_ToolStripContainer.RightToolStripPanel;
				}
			}
			else if (m_ToolStripContainer != null)
			{
				m_ToolStripContainer = null;
				if (TopToolStripPanel != null)
				{
					TopToolStripPanel.ContextMenuStrip = null;
					TopToolStripPanel = null;
				}
				if (BottomToolStripPanel != null)
				{
					BottomToolStripPanel.ContextMenuStrip = null;
					BottomToolStripPanel = null;
				}
				if (LeftToolStripPanel != null)
				{
					LeftToolStripPanel.ContextMenuStrip = null;
					LeftToolStripPanel = null;
				}
				if (RightToolStripPanel != null)
				{
					RightToolStripPanel.ContextMenuStrip = null;
					RightToolStripPanel = null;
				}
			}
		}
	}

	public ToolStripPanel TopToolStripPanel
	{
		get
		{
			return m_TopToolStripPanel;
		}
		set
		{
			if (value == null)
			{
				if (m_TopToolStripPanel != null)
				{
					m_TopToolStripPanel.ControlAdded -= ToolStripAdded;
					m_TopToolStripPanel = null;
					m_ToolStripPanels[0] = m_TopToolStripPanel;
				}
				return;
			}
			if (m_TopToolStripPanel != null)
			{
				m_TopToolStripPanel.ControlAdded -= ToolStripAdded;
			}
			m_TopToolStripPanel = value;
			m_TopToolStripPanel.ContextMenuStrip = m_ContextMenuStrip;
			m_TopToolStripPanel.ControlAdded += ToolStripAdded;
			m_ToolStripPanels[0] = m_TopToolStripPanel;
		}
	}

	public ToolStripPanel BottomToolStripPanel
	{
		get
		{
			return m_BottomToolStripPanel;
		}
		set
		{
			if (value == null)
			{
				if (m_BottomToolStripPanel != null)
				{
					m_BottomToolStripPanel.ControlAdded -= ToolStripAdded;
					m_BottomToolStripPanel = null;
					m_ToolStripPanels[3] = m_BottomToolStripPanel;
				}
				return;
			}
			if (m_BottomToolStripPanel != null)
			{
				m_BottomToolStripPanel.ControlAdded -= ToolStripAdded;
			}
			m_BottomToolStripPanel = value;
			m_BottomToolStripPanel.ContextMenuStrip = m_ContextMenuStrip;
			m_BottomToolStripPanel.ControlAdded += ToolStripAdded;
			m_ToolStripPanels[3] = m_BottomToolStripPanel;
		}
	}

	public ToolStripPanel LeftToolStripPanel
	{
		get
		{
			return m_LeftToolStripPanel;
		}
		set
		{
			if (value == null)
			{
				if (m_LeftToolStripPanel != null)
				{
					m_LeftToolStripPanel.ControlAdded -= ToolStripAdded;
					m_LeftToolStripPanel = null;
					m_ToolStripPanels[1] = m_LeftToolStripPanel;
				}
				return;
			}
			if (m_LeftToolStripPanel != null)
			{
				m_LeftToolStripPanel.ControlAdded -= ToolStripAdded;
			}
			m_LeftToolStripPanel = value;
			m_LeftToolStripPanel.ContextMenuStrip = m_ContextMenuStrip;
			m_LeftToolStripPanel.ControlAdded += ToolStripAdded;
			m_ToolStripPanels[1] = m_LeftToolStripPanel;
		}
	}

	public ToolStripPanel RightToolStripPanel
	{
		get
		{
			return m_RightToolStripPanel;
		}
		set
		{
			if (value == null)
			{
				if (m_RightToolStripPanel != null)
				{
					m_RightToolStripPanel.ControlAdded -= ToolStripAdded;
					m_RightToolStripPanel = null;
					m_ToolStripPanels[2] = m_RightToolStripPanel;
				}
				return;
			}
			if (m_RightToolStripPanel != null)
			{
				m_RightToolStripPanel.ControlAdded -= ToolStripAdded;
			}
			m_RightToolStripPanel = value;
			m_RightToolStripPanel.ContextMenuStrip = m_ContextMenuStrip;
			m_RightToolStripPanel.ControlAdded += ToolStripAdded;
			m_ToolStripPanels[2] = m_RightToolStripPanel;
		}
	}

	public LVBasicForm Form
	{
		get
		{
			return m_Frm;
		}
		set
		{
			m_Frm = value;
		}
	}

	public CustomizeToolStrip()
	{
		m_ToolStripPanels = new ToolStripPanel[4];
		m_ContextMenuStrip = new ContextMenuStrip();
		m_ContextMenuStrip.Opening += PopulateContextMenuStrip;
		m_ToolStrips = new Dictionary<string, ToolStrip>();
		m_Categories = new Dictionary<string, ContextualTabGroup>();
		m_Tabs = new Dictionary<string, RibbonTab>();
		m_ActionGroups = new Dictionary<string, RadRibbonBarGroup>();
	}

	private string GetUserXMLDirectory(int userID)
	{
		string text = default;
		try
		{
			WsUsers wsUsers = new WsUsers();
			DataSet userByID = wsUsers.GetUserByID(userID, m_Frm);
			if (userByID != null && userByID.Tables.Count > 0 && userByID.Tables[0].Rows.Count > 0)
			{
				if (userByID.Tables[0].Columns.Contains("usr_Folder") && !userByID.Tables[0].Rows[0].IsNull("usr_Folder"))
				{
					text = Conversions.ToString(userByID.Tables[0].Rows[0]["usr_Folder"]);
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						text = text.Replace("$[APPPATH]", Application.StartupPath);
						if (!Directory.Exists(text))
						{
							text = Application.StartupPath;
						}
					}
				}
				userByID.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			text = Application.StartupPath;
			ProjectData.ClearProjectError();
		}
		return text;
	}

	public void Load()
	{
		try
		{
			if (m_Frm == null)
			{
				return;
			}
			if (m_LayoutManager == null)
			{
				m_LayoutManager = new LVSettingsManager("ToolStrip", m_Frm, typeof(ToolItemsLayout), Environment.SpecialFolder.LocalApplicationData);
				if (!m_LayoutManager.FileExists)
				{
					LVSettingsManager lVSettingsManager = new LVSettingsManager("ToolStrip", null, typeof(ToolItemsLayout), GetUserXMLDirectory(m_Frm.UserID));
					if (lVSettingsManager.FileExists)
					{
						m_LayoutManager.Save(RuntimeHelpers.GetObjectValue(lVSettingsManager.Load()));
					}
					else
					{
						lVSettingsManager = new LVSettingsManager("ToolStrip", null, typeof(ToolItemsLayout), Application.StartupPath);
						if (lVSettingsManager.FileExists)
						{
							m_LayoutManager.Save(RuntimeHelpers.GetObjectValue(lVSettingsManager.Load()));
						}
					}
					lVSettingsManager.Dispose();
				}
			}
			m_ToolStripLayout = (ToolItemsLayout)m_LayoutManager.Load();
			foreach (Action value in m_ToolStripLayout.CustomActions.Values)
			{
				m_MainToolbars.ImageProvider.AddImages(value.Command, value.Images);
			}
			if (RibbonBar != null)
			{
				RibbonBar.SuspendLayout();
				LoadRibbonBar();
				RibbonBar.ResumeLayout(performLayout: true);
				return;
			}
			TopToolStripPanel.SuspendLayout();
			BottomToolStripPanel.SuspendLayout();
			LeftToolStripPanel.SuspendLayout();
			RightToolStripPanel.SuspendLayout();
			LoadToolStripPanel(ToolStripPanelPositionEnum.Top);
			LoadToolStripPanel(ToolStripPanelPositionEnum.Bottom);
			LoadToolStripPanel(ToolStripPanelPositionEnum.Left);
			LoadToolStripPanel(ToolStripPanelPositionEnum.Right);
			TopToolStripPanel.ResumeLayout(performLayout: true);
			BottomToolStripPanel.ResumeLayout(performLayout: true);
			LeftToolStripPanel.ResumeLayout(performLayout: true);
			RightToolStripPanel.ResumeLayout(performLayout: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void ToolStripAdded(object sender, ControlEventArgs e)
	{
		if (!(e.Control is ToolStrip toolStrip))
		{
			return;
		}
		if (toolStrip.Parent != m_RightToolStripPanel)
		{
			if (toolStrip.Parent != m_LeftToolStripPanel)
			{
				{
					foreach (ToolStripItem item in toolStrip.Items)
					{
						item.TextDirection = ToolStripTextDirection.Horizontal;
					}
					return;
				}
			}
			{
				foreach (ToolStripItem item2 in toolStrip.Items)
				{
					item2.TextDirection = ToolStripTextDirection.Vertical270;
				}
				return;
			}
		}
		foreach (ToolStripItem item3 in toolStrip.Items)
		{
			item3.TextDirection = ToolStripTextDirection.Vertical90;
		}
	}

	private string GetTranslatedText(string code)
	{
		if (m_Frm == null)
		{
			return code;
		}
		string formMessage = m_Frm.GetFormMessage(code);
		if (formMessage.Length == 0)
		{
			return code;
		}
		return formMessage;
	}

	private void LoadRibbonBar()
	{
		AddRibbonHandlers(RibbonBar);
		foreach (GroupCategory value in m_ToolStripLayout.Categories.Values)
		{
			ContextualTabGroup contextualTabGroup = (ContextualTabGroup)(value.VisualObject = new ContextualTabGroup());
			contextualTabGroup.Name = value.Name;
			contextualTabGroup.Text = GetTranslatedText(value.Text);
			contextualTabGroup.BaseColor = value.Color;
			RibbonBar.ContextualTabGroups.Add(contextualTabGroup);
		}
		ArrayList arrayList = OrderCommandGroups(m_ToolStripLayout.CommandGroups);
		foreach (CommandGroup item in arrayList)
		{
			RibbonTab ribbonTab = (RibbonTab)(item.VisualObject = new RibbonTab());
			ribbonTab.Name = item.Name;
			ribbonTab.Text = GetTranslatedText(item.Text);
			if (Operators.CompareString(item.Category, "", TextCompare: false) != 0)
			{
				foreach (ContextualTabGroup contextualTabGroup3 in RibbonBar.ContextualTabGroups)
				{
					if (Operators.CompareString(contextualTabGroup3.Name, item.Category, TextCompare: false) == 0)
					{
						contextualTabGroup3.TabItems.Add(ribbonTab);
						break;
					}
				}
			}
			foreach (ItemGroup value2 in item.ItemGroups.Values)
			{
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3 = new ArrayList();
				RadRibbonBarGroup radRibbonBarGroup = (RadRibbonBarGroup)(value2.VisualObject = new RadRibbonBarGroup());
				radRibbonBarGroup.Name = value2.Name;
				radRibbonBarGroup.Text = GetTranslatedText(value2.Text);
				arrayList2 = OrderItemGroupItems(value2);
				foreach (object item2 in arrayList2)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(item2);
					if (objectValue is ItemGroup)
					{
						radRibbonBarGroup.Items.Add(GenerateRibbonItemGroup((ItemGroup)objectValue));
						continue;
					}
					RadItem radItem = GenerateRibbonAction((Action)objectValue);
					if (radItem != null)
					{
						radRibbonBarGroup.Items.Add(radItem);
					}
					else
					{
						arrayList3.Add(RuntimeHelpers.GetObjectValue(objectValue));
					}
				}
				foreach (Action item3 in arrayList3)
				{
					value2.Actions.Remove(item3.Identity);
				}
				ribbonTab.Items.Add(radRibbonBarGroup);
			}
			RibbonBar.CommandTabs.Add(ribbonTab);
			ribbonTab.Visibility = (ElementVisibility)Conversions.ToInteger(Interaction.IIf(item.Visible, ElementVisibility.Visible, ElementVisibility.Collapsed));
		}
	}

	private RadRibbonBarButtonGroup GenerateRibbonItemGroup(ItemGroup ig)
	{
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = new RadRibbonBarButtonGroup();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		radRibbonBarButtonGroup.Name = ig.Name;
		radRibbonBarButtonGroup.Orientation = ig.Orientation;
		radRibbonBarButtonGroup.Text = ig.Text;
		ig.VisualObject = radRibbonBarButtonGroup;
		arrayList = OrderItemGroupItems(ig);
		foreach (object item in arrayList)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (objectValue is ItemGroup)
			{
				radRibbonBarButtonGroup.Items.Add(GenerateRibbonItemGroup((ItemGroup)objectValue));
				continue;
			}
			RadItem radItem = GenerateRibbonAction((Action)objectValue);
			if (radItem != null)
			{
				radRibbonBarButtonGroup.Items.Add(radItem);
			}
			else
			{
				arrayList2.Add(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		foreach (Action item2 in arrayList2)
		{
			ig.Actions.Remove(item2.Identity);
		}
		return radRibbonBarButtonGroup;
	}

	private RadItem GenerateRibbonAction(Action a)
	{
		RadItem radItem;
		if (a.IsCustomAction)
		{
			RadButtonElement radButtonElement = new RadButtonElement();
			radItem = radButtonElement;
			if (!m_ToolStripLayout.CustomActions.ContainsKey(a.Identity))
			{
				return null;
			}
			Action action = m_ToolStripLayout.CustomActions[a.Identity].Copy();
			action.Index = a.Index;
			if (action.Images != null && action.Images.Length > 1)
			{
				if (a.BigIcon)
				{
					if (action.Images[1] != null)
					{
						radButtonElement.Image = action.Images[1];
					}
					else if (action.Images[0] != null)
					{
						radButtonElement.Image = action.Images[0];
					}
				}
				else if (action.Images[0] != null)
				{
					radButtonElement.Image = action.Images[0];
				}
				else if (action.Images[1] != null)
				{
					radButtonElement.Image = action.Images[1];
				}
			}
			radButtonElement.Text = action.Name;
			radButtonElement.ToolTipText = action.Command;
			radButtonElement.Tag = action;
			SetDisplayToRadItem(radButtonElement, a.DisplayStyle, a.TextImageRelation);
			radButtonElement.Click += CustomActionPerformAction;
		}
		else
		{
			radItem = m_MainToolbars.GenerateRibbonItem(a.Identity, (ImageSizeEnum)Conversions.ToInteger(Interaction.IIf(a.BigIcon, ImageSizeEnum.Large, ImageSizeEnum.Small)));
			if (radItem == null)
			{
				return null;
			}
			SetDisplayToRadItem(radItem, a.DisplayStyle, a.TextImageRelation);
		}
		if (a.Images.Length > 0)
		{
			if (a.BigIcon)
			{
				if (a.Images[1] != null)
				{
					SetImageToRadItem(radItem, a.Images[1]);
				}
				else if (a.Images[0] != null)
				{
					SetImageToRadItem(radItem, a.Images[0]);
				}
			}
			else if (a.Images[0] != null)
			{
				SetImageToRadItem(radItem, a.Images[0]);
			}
			else if (a.Images[1] != null)
			{
				SetImageToRadItem(radItem, a.Images[1]);
			}
		}
		if (Operators.CompareString(a.Name, string.Empty, TextCompare: false) != 0 && string.Compare(a.Name, a.Identity) != 0)
		{
			radItem.Text = a.Name;
		}
		a.VisualObject = radItem;
		return radItem;
	}

	private void SetDisplayToRadItem(RadItem item, ToolStripItemDisplayStyle displayStyle, TextImageRelation textImageRelation)
	{
		if (item is RadButtonElement)
		{
			((RadButtonElement)item).DisplayStyle = (DisplayStyle)displayStyle;
			((RadButtonElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadSplitButtonElement)
		{
			((RadSplitButtonElement)item).DisplayStyle = (DisplayStyle)displayStyle;
			((RadSplitButtonElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadLabelElement)
		{
			((RadLabelElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadToggleButtonElement)
		{
			((RadToggleButtonElement)item).DisplayStyle = (DisplayStyle)displayStyle;
			((RadToggleButtonElement)item).TextImageRelation = textImageRelation;
		}
	}

	private void SetImageToRadItem(RadItem item, Image image)
	{
		if (image != null)
		{
			if (item is RadButtonElement)
			{
				((RadButtonElement)item).Image = image;
			}
			else if (item is RadSplitButtonElement)
			{
				((RadSplitButtonElement)item).Image = image;
			}
			else if (item is RadLabelElement)
			{
				((RadLabelElement)item).Image = image;
			}
			else if (item is RadToggleButtonElement)
			{
				((RadToggleButtonElement)item).Image = image;
			}
		}
	}

	private ArrayList OrderCommandGroups(SerializableDictionary<CommandGroup> groups)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		int num = 0;
		foreach (CommandGroup value in groups.Values)
		{
			if (!dictionary.ContainsKey(value.Index))
			{
				dictionary.Add(value.Index, value);
				if (value.Index > num)
				{
					num = value.Index;
				}
			}
			else
			{
				arrayList2.Add(value);
			}
		}
		if (arrayList2.Count > 0)
		{
			foreach (CommandGroup item in arrayList2)
			{
				num = (item.Index = checked(num + 1));
				dictionary.Add(num, item);
			}
		}
		foreach (int item2 in from key in dictionary.Keys
			select (key) into key
			orderby key
			select key)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(dictionary[item2]));
		}
		return arrayList;
	}

	private ArrayList OrderItemGroupItems(ItemGroup ig)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		int num = 0;
		foreach (Action value in ig.Actions.Values)
		{
			if (!dictionary.ContainsKey(value.Index))
			{
				dictionary.Add(value.Index, value);
				if (value.Index > num)
				{
					num = value.Index;
				}
			}
			else
			{
				arrayList2.Add(value);
			}
		}
		foreach (ItemGroup value2 in ig.ItemGroups.Values)
		{
			if (!dictionary.ContainsKey(value2.Index))
			{
				dictionary.Add(value2.Index, value2);
				if (value2.Index > num)
				{
					num = value2.Index;
				}
			}
			else
			{
				arrayList2.Add(value2);
			}
		}
		if (arrayList2.Count > 0)
		{
			foreach (object item in arrayList2)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				num = checked(num + 1);
				if (objectValue is Action)
				{
					((Action)objectValue).Index = num;
				}
				else
				{
					((ItemGroup)objectValue).Index = num;
				}
				dictionary.Add(num, RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		foreach (int item2 in from key in dictionary.Keys
			select (key) into key
			orderby key
			select key)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(dictionary[item2]));
		}
		return arrayList;
	}

	private void LoadToolStripPanel(ToolStripPanelPositionEnum position)
	{
		ToolStripPanel toolStripPanel = default;
		switch (position)
		{
		case ToolStripPanelPositionEnum.Top:
			toolStripPanel = m_TopToolStripPanel;
			break;
		case ToolStripPanelPositionEnum.Bottom:
			toolStripPanel = m_BottomToolStripPanel;
			break;
		case ToolStripPanelPositionEnum.Left:
			toolStripPanel = m_LeftToolStripPanel;
			break;
		case ToolStripPanelPositionEnum.Right:
			toolStripPanel = m_RightToolStripPanel;
			break;
		}
		foreach (CommandGroup value2 in m_ToolStripLayout.CommandGroups.Values)
		{
			if (value2.Position != (CommandGroupPositionEnum)position)
			{
				continue;
			}
			ToolStrip toolStrip = new ToolStrip();
			AddToolStripHandlers(toolStrip);
			toolStrip.Name = value2.Name;
			toolStrip.Text = GetTranslatedText(value2.Text);
			toolStrip.Location = value2.Location;
			toolStrip.Visible = value2.Visible;
			value2.VisualObject = toolStrip;
			foreach (ItemGroup value3 in value2.ItemGroups.Values)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				arrayList = OrderItemGroupItems(value3);
				ToolStripSeparator value = (ToolStripSeparator)(value3.VisualObject = new ToolStripSeparator());
				toolStrip.Items.Add(value);
				foreach (object item in arrayList)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(item);
					if (objectValue is ItemGroup)
					{
						if (toolStrip.Items.Count > 0)
						{
							value = new ToolStripSeparator();
							((ItemGroup)objectValue).VisualObject = value;
							toolStrip.Items.Add(value);
						}
						toolStrip.Items.AddRange(GenerateToolStripItemGroup((ItemGroup)objectValue));
					}
					else
					{
						ToolStripItem toolStripItem = GenerateToolStripAction((Action)objectValue);
						if (toolStripItem != null)
						{
							toolStrip.Items.Add(toolStripItem);
						}
						else
						{
							arrayList2.Add(RuntimeHelpers.GetObjectValue(objectValue));
						}
					}
				}
				foreach (Action item2 in arrayList2)
				{
					value3.Actions.Remove(item2.Identity);
				}
			}
			toolStripPanel.Controls.Add(toolStrip);
			m_ToolStrips.Add(toolStrip.Name, toolStrip);
		}
	}

	private ToolStripItem[] GenerateToolStripItemGroup(ItemGroup ig)
	{
		List<ToolStripItem> list = new List<ToolStripItem>();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		arrayList = OrderItemGroupItems(ig);
		foreach (object item in arrayList)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (objectValue is ItemGroup)
			{
				list.AddRange(GenerateToolStripItemGroup((ItemGroup)objectValue));
				continue;
			}
			ToolStripItem toolStripItem = GenerateToolStripAction((Action)objectValue);
			if (toolStripItem != null)
			{
				list.Add(toolStripItem);
			}
			else
			{
				arrayList2.Add(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		foreach (Action item2 in arrayList2)
		{
			ig.Actions.Remove(item2.Identity);
		}
		return list.ToArray();
	}

	private ToolStripItem GenerateToolStripAction(Action a)
	{
		ToolStripItem toolStripItem;
		if (a.IsCustomAction)
		{
			ToolStripButton toolStripButton = new ToolStripButton();
			toolStripItem = toolStripButton;
			if (!m_ToolStripLayout.CustomActions.ContainsKey(a.Identity))
			{
				return null;
			}
			Action action = m_ToolStripLayout.CustomActions[a.Identity].Copy();
			action.Index = a.Index;
			if (action.Images != null && action.Images.Length > 1)
			{
				if (a.BigIcon)
				{
					if (action.Images[1] != null)
					{
						toolStripItem.Image = action.Images[1];
					}
					else if (action.Images[0] != null)
					{
						toolStripItem.Image = action.Images[0];
					}
				}
				else if (action.Images[0] != null)
				{
					toolStripItem.Image = action.Images[0];
				}
				else if (action.Images[1] != null)
				{
					toolStripItem.Image = action.Images[1];
				}
			}
			toolStripItem.Text = action.Name;
			toolStripItem.ToolTipText = action.Command;
			toolStripItem.Tag = action;
			toolStripItem.ImageScaling = ToolStripItemImageScaling.None;
			toolStripItem.DisplayStyle = a.DisplayStyle;
			toolStripItem.TextImageRelation = a.TextImageRelation;
			toolStripItem.Click += CustomActionPerformAction;
		}
		else
		{
			toolStripItem = m_MainToolbars.GenerateToolStripItem(a.Identity, (ImageSizeEnum)Conversions.ToInteger(Interaction.IIf(a.BigIcon, ImageSizeEnum.Large, ImageSizeEnum.Small)));
			if (toolStripItem == null)
			{
				return null;
			}
			toolStripItem.DisplayStyle = a.DisplayStyle;
			toolStripItem.TextImageRelation = a.TextImageRelation;
		}
		if (a.Images.Length > 0)
		{
			if (a.BigIcon)
			{
				if (a.Images[1] != null)
				{
					toolStripItem.Image = a.Images[1];
				}
				else if (a.Images[0] != null)
				{
					toolStripItem.Image = a.Images[0];
				}
			}
			else if (a.Images[0] != null)
			{
				toolStripItem.Image = a.Images[0];
			}
			else if (a.Images[1] != null)
			{
				toolStripItem.Image = a.Images[1];
			}
		}
		if (Operators.CompareString(a.Name, string.Empty, TextCompare: false) != 0 && string.Compare(a.Name, a.Identity) != 0)
		{
			toolStripItem.Text = a.Name;
		}
		a.VisualObject = toolStripItem;
		return toolStripItem;
	}

	public void Save()
	{
		try
		{
			if (m_RibbonBar == null)
			{
				RefreshToolStripPositions(ToolStripPanelPositionEnum.Top);
				RefreshToolStripPositions(ToolStripPanelPositionEnum.Bottom);
				RefreshToolStripPositions(ToolStripPanelPositionEnum.Left);
				RefreshToolStripPositions(ToolStripPanelPositionEnum.Right);
			}
			m_LayoutManager.Save(m_ToolStripLayout);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void RefreshToolStripPositions(ToolStripPanelPositionEnum position)
	{
		ToolStripPanel toolStripPanel = m_ToolStripPanels[(int)position];
		foreach (Control control in toolStripPanel.Controls)
		{
			if (control is MenuStrip || control is StatusStrip || !(control is ToolStrip) || !(control is ToolStrip toolStrip))
			{
				continue;
			}
			foreach (CommandGroup value in m_ToolStripLayout.CommandGroups.Values)
			{
				if (value.VisualObject == toolStrip)
				{
					value.Position = (CommandGroupPositionEnum)position;
					value.Location = toolStrip.Location;
					break;
				}
			}
		}
	}

	private void PopulateContextMenuStrip(object sender, CancelEventArgs e)
	{
		ContextMenuStrip contextMenuStrip = null;
		List<ToolStripMenuItem> list = new List<ToolStripMenuItem>();
		ToolStrip toolStrip = null;
		ToolStripMenuItem toolStripMenuItem = null;
		ToolStripMenuItem toolStripMenuItem2 = null;
		if (m_CustomizeStripsOpen)
		{
			e.Cancel = true;
			return;
		}
		m_ContextMenuStrip.Items.Clear();
		if (m_TopToolStripPanel == null && m_BottomToolStripPanel == null && m_LeftToolStripPanel == null && m_RightToolStripPanel == null && m_RibbonBar == null)
		{
			e.Cancel = true;
			return;
		}
		e.Cancel = false;
		foreach (CommandGroup value in m_ToolStripLayout.CommandGroups.Values)
		{
			toolStripMenuItem2 = new ToolStripMenuItem(value.Text, null, MenuItemClick);
			toolStripMenuItem2.Name = value.Name;
			toolStripMenuItem2.Checked = value.Visible;
			toolStripMenuItem2.Tag = value;
			list.Add(toolStripMenuItem2);
		}
		if (m_StatusStrip != null)
		{
			toolStripMenuItem = new ToolStripMenuItem("Status Bar", null, MenuItemClick);
			toolStripMenuItem.Tag = m_StatusStrip;
			toolStripMenuItem.Checked = m_StatusStrip.Visible;
		}
		if (list.Count > 0)
		{
			m_ContextMenuStrip.Items.AddRange(list.ToArray());
		}
		if (toolStripMenuItem != null)
		{
			if (m_ContextMenuStrip.Items.Count > 0)
			{
				m_ContextMenuStrip.Items.Add(new ToolStripSeparator());
			}
			m_ContextMenuStrip.Items.Add(toolStripMenuItem);
		}
		if (m_ContextMenuStrip.Items.Count > 0)
		{
			m_ContextMenuStrip.Items.Add(new ToolStripSeparator());
		}
		toolStripMenuItem2 = new ToolStripMenuItem(Form.GetFormMessage("CustomizeToolbars") + "...", null, CustomizeMenuClick);
		m_ContextMenuStrip.Items.Add(toolStripMenuItem2);
	}

	private void MenuItemClick(object sender, EventArgs e)
	{
		if (!(sender is ToolStripMenuItem toolStripMenuItem))
		{
			return;
		}
		if (toolStripMenuItem.Checked)
		{
			toolStripMenuItem.Checked = false;
		}
		else if (!toolStripMenuItem.Checked)
		{
			toolStripMenuItem.Checked = true;
		}
		CommandGroup commandGroup = default;
		ToolStrip toolStrip = default;
		if (toolStripMenuItem.Tag != null)
		{
			if (toolStripMenuItem.Tag is StatusStrip)
			{
				toolStrip = (ToolStrip)toolStripMenuItem.Tag;
			}
			else if (toolStripMenuItem.Tag is CommandGroup)
			{
				commandGroup = (CommandGroup)toolStripMenuItem.Tag;
			}
		}
		if (toolStrip != null)
		{
			toolStrip.Visible = toolStripMenuItem.Checked;
			return;
		}
		commandGroup.Visible = toolStripMenuItem.Checked;
		if (commandGroup.VisualObject is ToolStrip)
		{
			toolStrip = (ToolStrip)commandGroup.VisualObject;
			toolStrip.Visible = toolStripMenuItem.Checked;
		}
		else
		{
			RibbonTab ribbonTab = (RibbonTab)commandGroup.VisualObject;
			ribbonTab.Visibility = (ElementVisibility)Conversions.ToInteger(Interaction.IIf(toolStripMenuItem.Checked, ElementVisibility.Visible, ElementVisibility.Collapsed));
		}
	}

	private void CustomizeMenuClick(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		frmCustomizeRibbon frmCustomizeRibbon2 = (frmCustomizeRibbon)controlRoutines.CreateFormFromAssembly(m_Frm, "LVMain", "frmCustomizeRibbon", 0, AllowMultiple: false, null, modal: false, null, IsMDIChild: false);
		frmCustomizeRibbon2.Images = m_MainToolbars.ImageProvider.get_ImageList(ImageSizeEnum.Small);
		frmCustomizeRibbon2.CustomActionHandler = CustomActionPerformAction;
		frmCustomizeRibbon2.MainToolbars = m_MainToolbars;
		frmCustomizeRibbon2.ToolItemsLayout = m_ToolStripLayout;
		if (m_RibbonBar == null)
		{
			frmCustomizeRibbon2.Customize = frmCustomizeRibbon.CustomizeType.ToolStrip;
			frmCustomizeRibbon2.ToolStripPanels = m_ToolStripPanels;
		}
		else
		{
			frmCustomizeRibbon2.Customize = frmCustomizeRibbon.CustomizeType.Ribbon;
			frmCustomizeRibbon2.RibbonBar = m_RibbonBar;
		}
		try
		{
			frmCustomizeRibbon2.MainForm = m_Frm;
			frmCustomizeRibbon2.Owner = m_Frm;
			frmCustomizeRibbon2.NewToolStrip += AddToolStripHandlers;
			frmCustomizeRibbon2.FormClosing += CustomizeFormClosing;
			controlRoutines.ShowForm(frmCustomizeRibbon2);
			m_CustomizeStripsOpen = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	internal void CustomizeFormClosing(object sender, FormClosingEventArgs e)
	{
		frmCustomizeRibbon frmCustomizeRibbon2 = (frmCustomizeRibbon)sender;
		frmCustomizeRibbon2.FormClosing -= CustomizeFormClosing;
		frmCustomizeRibbon2.NewToolStrip -= AddToolStripHandlers;
		m_CustomizeStripsOpen = false;
		if (frmCustomizeRibbon2.DialogResult == DialogResult.Retry)
		{
			if (m_RibbonBar == null)
			{
				m_ToolStrips.Clear();
			}
			else
			{
				m_Tabs.Clear();
				m_ActionGroups.Clear();
				m_Categories.Clear();
			}
			m_LayoutManager.Dispose();
			m_LayoutManager = null;
			Load();
		}
		if (RibbonBar == null)
		{
			return;
		}
		if (RibbonBar.CommandTabs.Count == 0)
		{
			RibbonTab ribbonTab = new RibbonTab("");
			ribbonTab.Tag = "INVALID";
			RibbonBar.CommandTabs.Add(ribbonTab);
			if (RibbonBar.Expanded)
			{
				RibbonBar.ExpandButton.PerformClick();
			}
			RibbonBar.ShowExpandButton = false;
			RibbonBar.RootElement.InvalidateMeasure();
			return;
		}
		RibbonTab ribbonTab2 = default;
		foreach (RibbonTab commandTab in RibbonBar.CommandTabs)
		{
			ribbonTab2 = commandTab;
			if (ribbonTab2.Tag != null && ribbonTab2.Tag is string && Operators.ConditionalCompareObjectEqual(ribbonTab2.Tag, "INVALID", TextCompare: false))
			{
				break;
			}
		}
		if (ribbonTab2 == null || ribbonTab2.Tag == null || !(ribbonTab2.Tag is string) || !Operators.ConditionalCompareObjectEqual(ribbonTab2.Tag, "INVALID", TextCompare: false))
		{
			return;
		}
		if (RibbonBar.CommandTabs.Count != 1)
		{
			RibbonBar.CommandTabs.Remove(ribbonTab2);
			if (!RibbonBar.Expanded)
			{
				RibbonBar.ExpandButton.PerformClick();
			}
			RibbonBar.ShowExpandButton = true;
		}
		else
		{
			if (RibbonBar.Expanded)
			{
				RibbonBar.ExpandButton.PerformClick();
			}
			RibbonBar.ShowExpandButton = false;
			RibbonBar.RootElement.InvalidateMeasure();
		}
	}

	private void CustomActionPerformAction(object sender, EventArgs e)
	{
		try
		{
			if (CustomizeStripsOpen)
			{
				return;
			}
			if (sender is ToolStripItem toolStripItem)
			{
				if (toolStripItem.Tag == null)
				{
					return;
				}
				Action action = toolStripItem.Tag as Action;
				if (action.Command.StartsWith("Query:"))
				{
					LoadQuery(action);
					return;
				}
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = action.Command;
				if (action.IsExecutable)
				{
					processStartInfo.Arguments = action.Arguments;
					processStartInfo.WorkingDirectory = action.StartUpPath;
				}
				Process.Start(processStartInfo);
			}
			else
			{
				if (!(sender is RadItem { Tag: not null } radItem))
				{
					return;
				}
				Action action = radItem.Tag as Action;
				if (action.Command.StartsWith("Query:"))
				{
					LoadQuery(action);
					return;
				}
				ProcessStartInfo processStartInfo2 = new ProcessStartInfo();
				processStartInfo2.FileName = action.Command;
				if (action.IsExecutable)
				{
					processStartInfo2.Arguments = action.Arguments;
					processStartInfo2.WorkingDirectory = action.StartUpPath;
				}
				Process.Start(processStartInfo2);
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

	private void LoadQuery(Action action)
	{
		try
		{
			string[] array = action.Identity.Split(':');
			string assemblyName = array[0];
			string typeName = array[1];
			int id = int.Parse(array[2]);
			string constructParam = array[3];
			ControlRoutines controlRoutines = new ControlRoutines();
			controlRoutines.ShowFormFromAssembly(m_Frm, assemblyName, typeName, id, null, AllowMultiple: true, constructParam);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void AddRibbonHandlers(RadRibbonBar ribbon)
	{
		ribbon.DragOver += RibbonDragOver;
		ribbon.DragDrop += RibbonDragDrop;
		ribbon.AllowDrop = true;
	}

	private void AddToolStripHandlers(ToolStrip ts)
	{
		ts.DragOver += ToolStripDragOver;
		ts.DragDrop += ToolStripDragDrop;
		ts.AllowDrop = true;
	}

	private void RibbonDragOver(object sender, DragEventArgs e)
	{
		try
		{
			RadItem radItem = default;
			for (RadElement radElement = RibbonBar.ElementTree.GetElementAtPoint(RibbonBar.PointToClient(new Point(e.X, e.Y))); radElement != null; radElement = radElement.Parent)
			{
				if (radElement is RadRibbonBarButtonGroup)
				{
					radItem = (RadItem)radElement;
					break;
				}
				if (radElement is RadRibbonBarGroup)
				{
					radItem = (RadItem)radElement;
					break;
				}
			}
			if (radItem != null)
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
			else
			{
				e.Effect = DragDropEffects.None;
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

	private void RibbonDragDrop(object sender, DragEventArgs e)
	{
		checked
		{
			try
			{
				Point dropPoint = RibbonBar.PointToClient(new Point(e.X, e.Y));
				object objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("LVListViewItemData", autoConvert: true));
				if (objectValue != null)
				{
					if (objectValue is LVListViewItemData)
					{
						LVListViewItemData data = (LVListViewItemData)objectValue;
						AddRibbonButton(m_RibbonBar, data, dropPoint);
						return;
					}
					if (objectValue is LVListViewItemData[])
					{
						LVListViewItemData[] array = (LVListViewItemData[])objectValue;
						{
							foreach (LVListViewItemData item in (IEnumerable)objectValue)
							{
								AddRibbonButton(m_RibbonBar, item, dropPoint);
							}
							return;
						}
					}
					if (objectValue is LVListViewItemTelerikData)
					{
						LVListViewItemTelerikData data2 = (LVListViewItemTelerikData)objectValue;
						AddRibbonButton(m_RibbonBar, data2, dropPoint);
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
								AddRibbonButton(m_RibbonBar, item2, dropPoint);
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
						AddRibbonButtonFileLink(m_RibbonBar, Conversions.ToString(NewLateBinding.LateIndexGet((Array)objectValue, new object[1] { i }, null)), dropPoint);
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

	private ItemGroup GetItemGroup(RadRibbonBar ribbon, Point dropPoint, ref RadItemCollection visualItems)
	{
		RadItem radItem = default;
		for (RadElement radElement = RibbonBar.ElementTree.GetElementAtPoint(dropPoint); radElement != null; radElement = radElement.Parent)
		{
			if (radElement is RadRibbonBarButtonGroup)
			{
				radItem = (RadItem)radElement;
				break;
			}
			if (radElement is RadRibbonBarGroup)
			{
				radItem = (RadItem)radElement;
				break;
			}
		}
		ItemGroup itemGroup = default;
		if (radItem != null)
		{
			foreach (CommandGroup value in m_ToolStripLayout.CommandGroups.Values)
			{
				itemGroup = FindRibbonItemGroup(radItem, value.ItemGroups);
				if (itemGroup != null)
				{
					break;
				}
			}
		}
		else if (m_RibbonBar.SelectedCommandTab != null)
		{
			CommandGroup current = default;
			itemGroup = GetLastItemGroupFromRibbon(m_RibbonBar.SelectedCommandTab, ref current);
		}
		if (itemGroup.VisualObject is RadRibbonBarButtonGroup)
		{
			visualItems = ((RadRibbonBarButtonGroup)itemGroup.VisualObject).Items;
		}
		else
		{
			visualItems = ((RadRibbonBarGroup)itemGroup.VisualObject).Items;
		}
		return itemGroup;
	}

	private void AddRibbonButton(RadRibbonBar ribbon, LVListViewItemData data, Point dropPoint)
	{
		RadItemCollection visualItems = default;
		ItemGroup itemGroup = GetItemGroup(ribbon, dropPoint, ref visualItems);
		LVListView.LVListViewItem lVListViewItem = (LVListView.LVListViewItem)data.Item;
		if (Operators.CompareString(data.EditAssemply, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string text = lVListViewItem.Text;
			AddRibbonButton(desc: (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) == 0) ? "UNKNOWN" : data.Caption, visualItems: visualItems, ig: itemGroup, id: Conversions.ToInteger(lVListViewItem.Tag), assemblyName: data.EditAssemply, typeName: data.EditTypeName, editParam: data.EditParam, name: text, image: null);
		}
	}

	private void AddRibbonButton(RadRibbonBar ribbon, LVListViewItemTelerikData data, Point dropPoint)
	{
		RadItemCollection visualItems = default;
		ItemGroup itemGroup = GetItemGroup(ribbon, dropPoint, ref visualItems);
		LVListViewTelerik.LVListViewItem item = data.Item;
		if (Operators.CompareString(data.EditAssembly, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string text = item.Text;
			AddRibbonButton(desc: (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) == 0) ? "UNKNOWN" : data.Caption, visualItems: visualItems, ig: itemGroup, id: Conversions.ToInteger(item.Tag), assemblyName: data.EditAssembly, typeName: data.EditTypeName, editParam: data.EditParam, name: text, image: null);
		}
	}

	private void AddRibbonButton(RadItemCollection visualItems, ItemGroup ig, int id, string assemblyName, string typeName, string editParam, string name, string desc, Image image)
	{
		string text = assemblyName + ":" + typeName + ":" + Conversions.ToString(id) + ":" + editParam;
		Action action;
		if (!m_ToolStripLayout.CustomActions.ContainsKey(text))
		{
			action = new Action(images: (image == null) ? new Image[2] : new Image[2] { image, image }, name: name, identity: text, command: "Query:" + Conversions.ToString(id), args: "", startUpPath: "");
			m_ToolStripLayout.CustomActions.Add(action.Identity, action);
		}
		else
		{
			action = m_ToolStripLayout.CustomActions[text].Copy();
		}
		if (ig.Actions.ContainsKey(action.Identity))
		{
			return;
		}
		ig.Actions.Add(action.Identity, action);
		checked
		{
			foreach (Action value2 in ig.Actions.Values)
			{
				if (value2.Index == action.Index)
				{
					action.Index = value2.Index + 1;
				}
			}
			foreach (ItemGroup value3 in ig.ItemGroups.Values)
			{
				if (value3.Index == action.Index)
				{
					action.Index = value3.Index + 1;
				}
			}
			RadButtonElement value = (RadButtonElement)GenerateRibbonAction(action);
			visualItems.Add(value);
		}
	}

	private void AddRibbonButtonFileLink(RadRibbonBar ribbon, string inputFile, Point dropPoint)
	{
		RadItemCollection visualItems = default;
		ItemGroup itemGroup = GetItemGroup(ribbon, dropPoint, ref visualItems);
		if (!File.Exists(inputFile))
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(inputFile);
		Icon smallIcon = ShellIcon.GetSmallIcon(inputFile);
		Icon largeIcon = ShellIcon.GetLargeIcon(inputFile);
		Image[] array = new Image[2];
		if (smallIcon != null)
		{
			array[0] = smallIcon.ToBitmap();
		}
		if (largeIcon != null)
		{
			array[1] = largeIcon.ToBitmap();
		}
		else if (smallIcon != null)
		{
			array[1] = smallIcon.ToBitmap();
		}
		Action action;
		if (!m_ToolStripLayout.CustomActions.ContainsKey(fileInfo.FullName + "."))
		{
			action = new Action(fileInfo.Name, fileInfo.FullName + ".", fileInfo.FullName, "", "", array);
			m_ToolStripLayout.CustomActions.Add(action.Identity, action);
		}
		else
		{
			action = m_ToolStripLayout.CustomActions[fileInfo.FullName + "."].Copy();
		}
		if (itemGroup.Actions.ContainsKey(action.Identity))
		{
			return;
		}
		action.Index = 0;
		itemGroup.Actions.Add(action.Identity, action);
		checked
		{
			foreach (Action value2 in itemGroup.Actions.Values)
			{
				if (value2.Index == action.Index)
				{
					action.Index = value2.Index + 1;
				}
			}
			foreach (ItemGroup value3 in itemGroup.ItemGroups.Values)
			{
				if (value3.Index == action.Index)
				{
					action.Index = value3.Index + 1;
				}
			}
			RadItem value = GenerateRibbonAction(action);
			visualItems.Add(value);
		}
	}

	private ItemGroup FindRibbonItemGroup(RadItem radItem, SerializableDictionary<ItemGroup> search)
	{
		foreach (ItemGroup value in search.Values)
		{
			if (value.VisualObject == radItem)
			{
				return value;
			}
			if (value.ItemGroups.Count > 0)
			{
				return FindRibbonItemGroup(radItem, value.ItemGroups);
			}
		}
		return null;
	}

	private void ToolStripDragOver(object sender, DragEventArgs e)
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

	private void ToolStripDragDrop(object sender, DragEventArgs e)
	{
		ToolStrip ts = (ToolStrip)sender;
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
						AddToolStripButton(ts, data);
						return;
					}
					if (objectValue is LVListViewItemData[])
					{
						LVListViewItemData[] array = (LVListViewItemData[])objectValue;
						{
							foreach (LVListViewItemData item in (IEnumerable)objectValue)
							{
								AddToolStripButton(ts, item);
							}
							return;
						}
					}
					if (objectValue is LVListViewItemTelerikData)
					{
						LVListViewItemTelerikData data2 = (LVListViewItemTelerikData)objectValue;
						AddToolStripButton(ts, data2);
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
								AddToolStripButton(ts, item2);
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
						AddToolStripButtonFileLink(ts, Conversions.ToString(NewLateBinding.LateIndexGet((Array)objectValue, new object[1] { i }, null)));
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

	private void AddToolStripButton(ToolStrip ts, LVListViewItemData data)
	{
		LVListView.LVListViewItem lVListViewItem = (LVListView.LVListViewItem)data.Item;
		if (Operators.CompareString(data.EditAssemply, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string text = lVListViewItem.Text;
			AddToolStripButton(desc: (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) == 0) ? "UNKNOWN" : data.Caption, ts: ts, id: Conversions.ToInteger(lVListViewItem.Tag), assemblyName: data.EditAssemply, typeName: data.EditTypeName, editParam: data.EditParam, name: text, image: null);
		}
	}

	private void AddToolStripButton(ToolStrip ts, LVListViewItemTelerikData data)
	{
		LVListViewTelerik.LVListViewItem item = data.Item;
		if (Operators.CompareString(data.EditAssembly, string.Empty, TextCompare: false) != 0 && Operators.CompareString(data.EditTypeName, string.Empty, TextCompare: false) != 0)
		{
			string text = item.Text;
			AddToolStripButton(desc: (Operators.CompareString(data.Caption, string.Empty, TextCompare: false) == 0) ? "UNKNOWN" : data.Caption, ts: ts, id: Conversions.ToInteger(item.Tag), assemblyName: data.EditAssembly, typeName: data.EditTypeName, editParam: data.EditParam, name: text, image: null);
		}
	}

	private void AddToolStripButton(ToolStrip ts, int id, string assemblyName, string typeName, string editParam, string name, string desc, Image image)
	{
		string text = assemblyName + ":" + typeName + ":" + Conversions.ToString(id) + ":" + editParam;
		Action action;
		if (!m_ToolStripLayout.CustomActions.ContainsKey(text))
		{
			action = new Action(images: (image == null) ? new Image[2] : new Image[2] { image, image }, name: name, identity: text, command: "Query:" + Conversions.ToString(id), args: "", startUpPath: "");
			m_ToolStripLayout.CustomActions.Add(action.Identity, action);
		}
		else
		{
			action = m_ToolStripLayout.CustomActions[text].Copy();
		}
		CommandGroup cg = default;
		ItemGroup itemGroup = GetLastItemGroupFromToolstrip(ts, ref cg);
		if (itemGroup == null)
		{
			itemGroup = AddNewItemGroup(ts, cg);
		}
		if (!itemGroup.Actions.ContainsKey(action.Identity))
		{
			itemGroup.Actions.Add(action.Identity, action);
			int num = FindLastIndexOfGroup(ts, itemGroup);
			action.Index = checked(num + 1);
			ToolStripItem value = GenerateToolStripAction(action);
			ts.Items.Add(value);
		}
	}

	private void AddToolStripButtonFileLink(ToolStrip ts, string inputFile)
	{
		if (File.Exists(inputFile))
		{
			FileInfo fileInfo = new FileInfo(inputFile);
			Icon smallIcon = ShellIcon.GetSmallIcon(inputFile);
			Icon largeIcon = ShellIcon.GetLargeIcon(inputFile);
			Image[] array = new Image[2];
			if (smallIcon != null)
			{
				array[0] = smallIcon.ToBitmap();
			}
			if (largeIcon != null)
			{
				array[1] = largeIcon.ToBitmap();
			}
			else if (smallIcon != null)
			{
				array[1] = smallIcon.ToBitmap();
			}
			Action action;
			if (!m_ToolStripLayout.CustomActions.ContainsKey(fileInfo.FullName + "."))
			{
				action = new Action(fileInfo.Name, fileInfo.FullName + ".", fileInfo.FullName, "", "", array);
				m_ToolStripLayout.CustomActions.Add(action.Identity, action);
			}
			else
			{
				action = m_ToolStripLayout.CustomActions[fileInfo.FullName + "."].Copy();
			}
			CommandGroup cg = default;
			ItemGroup itemGroup = GetLastItemGroupFromToolstrip(ts, ref cg);
			if (itemGroup == null)
			{
				itemGroup = AddNewItemGroup(ts, cg);
			}
			if (!itemGroup.Actions.ContainsKey(action.Identity))
			{
				itemGroup.Actions.Add(action.Identity, action);
				int num = FindLastIndexOfGroup(ts, itemGroup);
				action.Index = checked(num + 1);
				ToolStripItem value = GenerateToolStripAction(action);
				ts.Items.Add(value);
			}
		}
	}

	private ItemGroup AddNewItemGroup(ToolStrip ts, CommandGroup cg)
	{
		ItemGroup itemGroup = new ItemGroup();
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		toolStripSeparator.Tag = "StartGroup";
		itemGroup.Name = "ItemGroup1";
		itemGroup.Orientation = Orientation.Horizontal;
		itemGroup.Text = "New group";
		itemGroup.VisualObject = toolStripSeparator;
		ts.Items.Add(toolStripSeparator);
		itemGroup.Index = ts.Items.IndexOf(toolStripSeparator);
		cg.ItemGroups.Add(itemGroup.Name, itemGroup);
		return itemGroup;
	}

	private ItemGroup GetLastItemGroupFromRibbon(RibbonTab tab, ref CommandGroup cg)
	{
		int num = 0;
		foreach (CommandGroup value in m_ToolStripLayout.CommandGroups.Values)
		{
			cg = value;
			if (tab.Equals(RuntimeHelpers.GetObjectValue(cg.VisualObject)))
			{
				break;
			}
		}
		ItemGroup result = default;
		foreach (ItemGroup value2 in cg.ItemGroups.Values)
		{
			if (value2.Index >= num)
			{
				num = value2.Index;
				result = value2;
			}
		}
		return result;
	}

	private ItemGroup GetLastItemGroupFromToolstrip(ToolStrip ts, ref CommandGroup cg)
	{
		int num = 0;
		foreach (CommandGroup value in m_ToolStripLayout.CommandGroups.Values)
		{
			cg = value;
			if (ts.Equals(RuntimeHelpers.GetObjectValue(cg.VisualObject)))
			{
				break;
			}
		}
		ItemGroup result = default;
		foreach (ItemGroup value2 in cg.ItemGroups.Values)
		{
			if (value2.Index >= num)
			{
				num = value2.Index;
				result = value2;
			}
		}
		return result;
	}

	private int FindLastIndexOfGroup(ToolStrip toolstrip, ItemGroup itemGroup)
	{
		int num = toolstrip.Items.IndexOf((ToolStripItem)itemGroup.VisualObject);
		foreach (object item in OrderItemGroupItems(itemGroup))
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (objectValue is ItemGroup)
			{
				num = FindLastIndexOfGroup(toolstrip, (ItemGroup)objectValue);
			}
			else if (toolstrip.Items.IndexOf((ToolStripItem)((Action)objectValue).VisualObject) > num)
			{
				num = toolstrip.Items.IndexOf((ToolStripItem)((Action)objectValue).VisualObject);
			}
		}
		return num;
	}
}
