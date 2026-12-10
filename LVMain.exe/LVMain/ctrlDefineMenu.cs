using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.Layouts;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Docking;

namespace LVMain;

[DesignerGenerated]
public class ctrlDefineMenu : UserControl
{
	private struct RootTreeNodeInfo
	{
		public string Text;

		public string MessageCode;

		public DataRow[] rows;

		public RootTreeNodeInfo(string caption, string code)
		{
			this = default;
			Text = caption;
			MessageCode = code;
		}

		public RootTreeNodeInfo(string caption, string code, DataRow[] arrRows)
		{
			this = default;
			Text = caption;
			MessageCode = code;
			rows = arrRows;
		}
	}

	public delegate void CloseFormEventHandler(object sender, EventArgs e);

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("splitContainer")]
	private RadSplitContainer _splitContainer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SplitPanel1")]
	private SplitPanel _SplitPanel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tvActions")]
	private CustomRadTreeView _tvActions;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SplitPanel2")]
	private SplitPanel _SplitPanel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tvMenu")]
	private RadTreeView _tvMenu;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblActions")]
	private LVLabel _lblActions;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel2")]
	private LVLabel _LvLabel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMenuFilter")]
	private RadTextBox _txtMenuFilter;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtActionFilter")]
	private RadTextBox _txtActionFilter;

	private LVBasicForm m_frm;

	private TreeNode m_Nodedrag;

	private ContextMenuStrip m_Menu;

	private DataSet m_dsActionSchema;

	private bool m_Saved;

	private enmDefineMenuType m_type;

	private string m_File;

	private const int Action_NewFolder = 0;

	private const int Action_Remove = 1;

	private const int Action_Separator = 2;

	private const int Action_New = 3;

	private const int Action_Edit = 4;

	internal virtual RadSplitContainer splitContainer
	{
		[CompilerGenerated]
		get
		{
			return _splitContainer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_splitContainer = value;
		}
	}

	internal virtual SplitPanel SplitPanel1
	{
		[CompilerGenerated]
		get
		{
			return _SplitPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SplitPanel1 = value;
		}
	}

	internal virtual CustomRadTreeView tvActions
	{
		[CompilerGenerated]
		get
		{
			return _tvActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			RadTreeView.TreeViewEventHandler value2 = tvActions_NodeExpandedChanged;
			EventHandler<RadTreeViewDragCancelEventArgs> value3 = tvActions_DragOverNode;
			RadTreeView.DragEndingHandler value4 = tvActions_DragEnding;
			CustomRadTreeView customRadTreeView = _tvActions;
			if (customRadTreeView != null)
			{
				customRadTreeView.NodeExpandedChanged -= value2;
				customRadTreeView.DragOverNode -= value3;
				customRadTreeView.DragEnding -= value4;
			}
			_tvActions = value;
			customRadTreeView = _tvActions;
			if (customRadTreeView != null)
			{
				customRadTreeView.NodeExpandedChanged += value2;
				customRadTreeView.DragOverNode += value3;
				customRadTreeView.DragEnding += value4;
			}
		}
	}

	internal virtual SplitPanel SplitPanel2
	{
		[CompilerGenerated]
		get
		{
			return _SplitPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SplitPanel2 = value;
		}
	}

	internal virtual RadTreeView tvMenu
	{
		[CompilerGenerated]
		get
		{
			return _tvMenu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			RadTreeView.RadTreeViewCancelEventHandler value2 = tvMenu_BeforeSelect;
			RadTreeView.RadTreeViewEventHandler value3 = tvMenu_AfterSelect;
			TreeNodeEditorInitializedEventHandler value4 = tvMenu_EditorInitialized;
			TreeNodeEditingEventHandler value5 = tvMenu_BeforeLabelEdit;
			TreeNodeEditedEventHandler value6 = tvMenu_AfterLabelEdit;
			EventHandler<RadTreeViewDragCancelEventArgs> value7 = tvMenu_DragOverNode;
			RadTreeView.DragEndingHandler value8 = tvMenu_DragEnding;
			RadTreeView radTreeView = _tvMenu;
			if (radTreeView != null)
			{
				radTreeView.SelectedNodeChanging -= value2;
				radTreeView.SelectedNodeChanged -= value3;
				radTreeView.EditorInitialized -= value4;
				radTreeView.Editing -= value5;
				radTreeView.Edited -= value6;
				radTreeView.DragOverNode -= value7;
				radTreeView.DragEnding -= value8;
			}
			_tvMenu = value;
			radTreeView = _tvMenu;
			if (radTreeView != null)
			{
				radTreeView.SelectedNodeChanging += value2;
				radTreeView.SelectedNodeChanged += value3;
				radTreeView.EditorInitialized += value4;
				radTreeView.Editing += value5;
				radTreeView.Edited += value6;
				radTreeView.DragOverNode += value7;
				radTreeView.DragEnding += value8;
			}
		}
	}

	internal virtual LVLabel lblActions
	{
		[CompilerGenerated]
		get
		{
			return _lblActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblActions = value;
		}
	}

	internal virtual LVLabel LvLabel2
	{
		[CompilerGenerated]
		get
		{
			return _LvLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvLabel2 = value;
		}
	}

	internal virtual ImageList ImageList1
	{
		[CompilerGenerated]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual RadTextBox txtMenuFilter
	{
		[CompilerGenerated]
		get
		{
			return _txtMenuFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtMenuFilter_TextChanged;
			RadTextBox radTextBox = _txtMenuFilter;
			if (radTextBox != null)
			{
				radTextBox.TextChanged -= value2;
			}
			_txtMenuFilter = value;
			radTextBox = _txtMenuFilter;
			if (radTextBox != null)
			{
				radTextBox.TextChanged += value2;
			}
		}
	}

	internal virtual RadTextBox txtActionFilter
	{
		[CompilerGenerated]
		get
		{
			return _txtActionFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtActionFilter_TextChanged;
			RadTextBox radTextBox = _txtActionFilter;
			if (radTextBox != null)
			{
				radTextBox.TextChanged -= value2;
			}
			_txtActionFilter = value;
			radTextBox = _txtActionFilter;
			if (radTextBox != null)
			{
				radTextBox.TextChanged += value2;
			}
		}
	}

	public enmDefineMenuType MenuType
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public string MenuFile
	{
		get
		{
			return m_File;
		}
		set
		{
			m_File = value;
		}
	}

	public bool Saved => m_Saved;

	public event CloseFormEventHandler CloseForm;

	public ctrlDefineMenu()
	{
		m_Saved = true;
		m_type = enmDefineMenuType.MODULES;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.ctrlDefineMenu));
		this._splitContainer = new Telerik.WinControls.UI.RadSplitContainer();
		this._SplitPanel1 = new Telerik.WinControls.UI.SplitPanel();
		this._tvActions = new LVMain.CustomRadTreeView();
		this._ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this._txtActionFilter = new Telerik.WinControls.UI.RadTextBox();
		this._lblActions = new Mantis.LVision.Win32.LVLabel();
		this._SplitPanel2 = new Telerik.WinControls.UI.SplitPanel();
		this._tvMenu = new Telerik.WinControls.UI.RadTreeView();
		this._txtMenuFilter = new Telerik.WinControls.UI.RadTextBox();
		this._LvLabel2 = new Mantis.LVision.Win32.LVLabel();
		((System.ComponentModel.ISupportInitialize)this._splitContainer).BeginInit();
		this._splitContainer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel1).BeginInit();
		this._SplitPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._tvActions).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._txtActionFilter).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel2).BeginInit();
		this._SplitPanel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._tvMenu).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._txtMenuFilter).BeginInit();
		base.SuspendLayout();
		this._splitContainer.Controls.Add(this._SplitPanel1);
		this._splitContainer.Controls.Add(this._SplitPanel2);
		this._splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
		this._splitContainer.Location = new System.Drawing.Point(0, 0);
		this._splitContainer.Name = "splitContainer";
		this._splitContainer.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._splitContainer.Size = new System.Drawing.Size(674, 369);
		this._splitContainer.SplitterWidth = 4;
		this._splitContainer.TabIndex = 0;
		this._splitContainer.TabStop = false;
		this._splitContainer.Text = "RadSplitContainer1";
		this._SplitPanel1.Controls.Add(this._tvActions);
		this._SplitPanel1.Controls.Add(this._txtActionFilter);
		this._SplitPanel1.Controls.Add(this._lblActions);
		this._SplitPanel1.Location = new System.Drawing.Point(0, 0);
		this._SplitPanel1.Name = "SplitPanel1";
		this._SplitPanel1.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._SplitPanel1.Size = new System.Drawing.Size(222, 369);
		this._SplitPanel1.SizeInfo.AbsoluteSize = new System.Drawing.Size(222, 200);
		this._SplitPanel1.SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Absolute;
		this._SplitPanel1.TabIndex = 0;
		this._SplitPanel1.TabStop = false;
		this._SplitPanel1.Text = "SplitPanel1";
		this._tvActions.AllowArbitraryItemHeight = true;
		this._tvActions.AllowDragDrop = true;
		this._tvActions.BackColor = System.Drawing.SystemColors.Control;
		this._tvActions.Cursor = System.Windows.Forms.Cursors.Default;
		this._tvActions.Dock = System.Windows.Forms.DockStyle.Fill;
		this._tvActions.Font = new System.Drawing.Font("Segoe UI", 8.25f);
		this._tvActions.ForeColor = System.Drawing.Color.Black;
		this._tvActions.ImageList = this._ImageList1;
		this._tvActions.LineStyle = Telerik.WinControls.UI.TreeLineStyle.Solid;
		this._tvActions.Location = new System.Drawing.Point(0, 25);
		this._tvActions.Name = "tvActions";
		this._tvActions.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this._tvActions.Size = new System.Drawing.Size(222, 324);
		this._tvActions.SpacingBetweenNodes = -1;
		this._tvActions.TabIndex = 0;
		this._tvActions.Text = "tvActions";
		this._ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this._ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this._ImageList1.Images.SetKeyName(0, "Closed");
		this._ImageList1.Images.SetKeyName(1, "Opened");
		this._ImageList1.Images.SetKeyName(2, "Clear");
		this._ImageList1.Images.SetKeyName(3, "menuMain");
		this._ImageList1.Images.SetKeyName(4, "menuSeparator");
		this._ImageList1.Images.SetKeyName(5, "menuItem");
		this._txtActionFilter.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._txtActionFilter.Location = new System.Drawing.Point(0, 349);
		this._txtActionFilter.Name = "txtActionFilter";
		this._txtActionFilter.NullText = "Search";
		this._txtActionFilter.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
		this._txtActionFilter.Size = new System.Drawing.Size(222, 20);
		this._txtActionFilter.TabIndex = 5;
		this._txtActionFilter.TabStop = false;
		this._lblActions.Dock = System.Windows.Forms.DockStyle.Top;
		this._lblActions.ExtraMessageCodes = null;
		this._lblActions.FieldName = null;
		this._lblActions.Location = new System.Drawing.Point(0, 0);
		this._lblActions.MessageCode = "AvailableActions";
		this._lblActions.Name = "lblActions";
		this._lblActions.Size = new System.Drawing.Size(222, 25);
		this._lblActions.TabIndex = 1;
		this._lblActions.TableName = "";
		this._lblActions.Text = "AvailableActions";
		this._lblActions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._SplitPanel2.Controls.Add(this._tvMenu);
		this._SplitPanel2.Controls.Add(this._txtMenuFilter);
		this._SplitPanel2.Controls.Add(this._LvLabel2);
		this._SplitPanel2.Location = new System.Drawing.Point(226, 0);
		this._SplitPanel2.Name = "SplitPanel2";
		this._SplitPanel2.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._SplitPanel2.Size = new System.Drawing.Size(448, 369);
		this._SplitPanel2.TabIndex = 1;
		this._SplitPanel2.TabStop = false;
		this._SplitPanel2.Text = "SplitPanel2";
		this._tvMenu.AllowDragDrop = true;
		this._tvMenu.AllowEdit = true;
		this._tvMenu.BackColor = System.Drawing.SystemColors.Control;
		this._tvMenu.Cursor = System.Windows.Forms.Cursors.Default;
		this._tvMenu.Dock = System.Windows.Forms.DockStyle.Fill;
		this._tvMenu.Font = new System.Drawing.Font("Segoe UI", 8.25f);
		this._tvMenu.ForeColor = System.Drawing.Color.Black;
		this._tvMenu.ImageList = this._ImageList1;
		this._tvMenu.LineStyle = Telerik.WinControls.UI.TreeLineStyle.Solid;
		this._tvMenu.Location = new System.Drawing.Point(0, 25);
		this._tvMenu.Name = "tvMenu";
		this._tvMenu.RightToLeft = System.Windows.Forms.RightToLeft.No;
		this._tvMenu.Size = new System.Drawing.Size(448, 324);
		this._tvMenu.SpacingBetweenNodes = -1;
		this._tvMenu.TabIndex = 0;
		this._tvMenu.Text = "tvMenu";
		this._txtMenuFilter.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._txtMenuFilter.Location = new System.Drawing.Point(0, 349);
		this._txtMenuFilter.Name = "txtMenuFilter";
		this._txtMenuFilter.NullText = "Search";
		this._txtMenuFilter.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
		this._txtMenuFilter.Size = new System.Drawing.Size(448, 20);
		this._txtMenuFilter.TabIndex = 4;
		this._txtMenuFilter.TabStop = false;
		this._LvLabel2.Dock = System.Windows.Forms.DockStyle.Top;
		this._LvLabel2.ExtraMessageCodes = null;
		this._LvLabel2.FieldName = null;
		this._LvLabel2.Location = new System.Drawing.Point(0, 0);
		this._LvLabel2.MessageCode = "MenuLayout";
		this._LvLabel2.Name = "LvLabel2";
		this._LvLabel2.Size = new System.Drawing.Size(448, 25);
		this._LvLabel2.TabIndex = 2;
		this._LvLabel2.TableName = "";
		this._LvLabel2.Text = "MenuLayout";
		this._LvLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this._splitContainer);
		base.Name = "ctrlDefineMenu";
		base.Size = new System.Drawing.Size(674, 369);
		((System.ComponentModel.ISupportInitialize)this._splitContainer).EndInit();
		this._splitContainer.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._SplitPanel1).EndInit();
		this._SplitPanel1.ResumeLayout(false);
		this._SplitPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._tvActions).EndInit();
		((System.ComponentModel.ISupportInitialize)this._txtActionFilter).EndInit();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel2).EndInit();
		this._SplitPanel2.ResumeLayout(false);
		this._SplitPanel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._tvMenu).EndInit();
		((System.ComponentModel.ISupportInitialize)this._txtMenuFilter).EndInit();
		base.ResumeLayout(false);
	}

	public bool Initialize(LVBasicForm frm)
	{
		m_frm = frm;
		CActions.FillActions(m_frm, tvActions);
		m_Menu = new ContextMenuStrip();
		LVMenuStripItem lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("NewFolder");
		lVMenuStripItem.Tag = "NewFolder";
		lVMenuStripItem.Enabled = true;
		lVMenuStripItem.Click += AddNode_Menu;
		m_Menu.Items.Add(lVMenuStripItem);
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("Remove");
		lVMenuStripItem.Tag = "Remove";
		lVMenuStripItem.Enabled = false;
		lVMenuStripItem.Click += DeleteNode_Menu;
		m_Menu.Items.Add(lVMenuStripItem);
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("Separator");
		lVMenuStripItem.Tag = "Separator";
		lVMenuStripItem.Enabled = false;
		lVMenuStripItem.Click += SeparatorNode_Menu;
		m_Menu.Items.Add(lVMenuStripItem);
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("New");
		lVMenuStripItem.Tag = "New";
		lVMenuStripItem.Enabled = true;
		lVMenuStripItem.Click += NewNode_Menu;
		m_Menu.Items.Add(lVMenuStripItem);
		lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = m_frm.GetFormMessage("Edit");
		lVMenuStripItem.Tag = "Edit";
		lVMenuStripItem.Enabled = true;
		lVMenuStripItem.Click += EditNode_Menu;
		m_Menu.Items.Add(lVMenuStripItem);
		tvMenu.ContextMenuStrip = m_Menu;
		tvMenu.TreeViewElement.FilterPredicate = [SpecialName] [DebuggerHidden] (RadTreeNode a0) => FilterMenuNode((LVRadTreeNode)a0);
		tvActions.TreeViewElement.FilterPredicate = [SpecialName] [DebuggerHidden] (RadTreeNode a0) => FilterActionNode((LVRadTreeNode)a0);
		txtMenuFilter.NullText = m_frm.GetFormMessage("Search");
		txtActionFilter.NullText = m_frm.GetFormMessage("Search");
		CreateFilterTextBox(txtMenuFilter);
		CreateFilterTextBox(txtActionFilter);
		return true;
	}

	private void CreateFilterTextBox(RadTextBox txtControl)
	{
		RadImageItem radImageItem = (RadImageItem)(txtControl.Tag = new RadImageItem());
		radImageItem.Click += button_Click;
		radImageItem.Padding = new Padding(2, 0, 2, -2);
		radImageItem.Margin = new Padding(0, 0, 0, 0);
		radImageItem.Image = ImageList1.Images["Clear"];
		radImageItem.Enabled = false;
		radImageItem.Alignment = ContentAlignment.MiddleCenter;
		radImageItem.Tag = txtControl;
		StackLayoutElement stackLayoutElement = new StackLayoutElement();
		stackLayoutElement.Orientation = Orientation.Horizontal;
		stackLayoutElement.Margin = new Padding(1, 0, 1, 0);
		stackLayoutElement.Children.Add(radImageItem);
		RadTextBoxItem textBoxItem = txtControl.TextBoxElement.TextBoxItem;
		txtControl.TextBoxElement.Children.Remove(textBoxItem);
		DockLayoutPanel dockLayoutPanel = new DockLayoutPanel();
		dockLayoutPanel.Children.Add(stackLayoutElement);
		dockLayoutPanel.Children.Add(textBoxItem);
		DockLayoutPanel.SetDock(textBoxItem, Telerik.WinControls.Layouts.Dock.Left);
		DockLayoutPanel.SetDock(stackLayoutElement, Telerik.WinControls.Layouts.Dock.Right);
		txtControl.TextBoxElement.Children.Add(dockLayoutPanel);
		txtControl.TextBoxElement.Padding = new Padding(1, 1, 1, 1);
		textBoxItem.Margin = new Padding(0, 1, 0, 0);
	}

	private void button_Click(object sender, EventArgs e)
	{
		if (sender is RadImageItem && ((RadImageItem)sender).Tag != null)
		{
			((RadTextBox)((RadImageItem)sender).Tag).Text = "";
		}
	}

	public void Clear()
	{
		tvMenu.Nodes.Clear();
		m_Saved = true;
	}

	public bool LoadMenu()
	{
		try
		{
			tvMenu.Nodes.Clear();
			if (Operators.CompareString(m_File, string.Empty, TextCompare: false) != 0)
			{
				MenuStrip menuStrip = new MenuStrip();
				if (File.Exists(m_File))
				{
					menuStrip.Items.AddRange(MenuStripXML.LoadMenu(m_frm, m_File, null));
					Messages messages = new Messages();
					messages.AssignMessageToMenu(m_frm, menuStrip);
					CreateTreeFromMenu(menuStrip);
				}
				else
				{
					CreateTreeFromDefaultMenu();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		bool result = default;
		return result;
	}

	public bool SaveMenu()
	{
		string text = "";
		if (Operators.CompareString(m_File, string.Empty, TextCompare: false) != 0)
		{
			text = txtMenuFilter.Text;
			txtMenuFilter.Text = "";
			MenuStripXML.SaveMenu(GenerateMenu(), m_File);
			m_Saved = true;
			txtMenuFilter.Text = text;
			return true;
		}
		return false;
	}

	public bool SaveAsMenu(string filename)
	{
		string text = "";
		if (Operators.CompareString(m_File, string.Empty, TextCompare: false) != 0)
		{
			text = txtMenuFilter.Text;
			txtMenuFilter.Text = "";
			MenuStripXML.SaveMenu(GenerateMenu(), filename);
			m_Saved = true;
			txtMenuFilter.Text = text;
			return true;
		}
		return false;
	}

	public void OnMenuClick(object sender, object tag)
	{
		try
		{
			string text = "";
			if (tag is string && Operators.CompareString(Conversions.ToString(tag).ToLower(CultureInfo.InvariantCulture), "refresh", TextCompare: false) == 0)
			{
				text = txtMenuFilter.Text;
				txtMenuFilter.Text = "";
				m_frm.MainMenuStrip = GenerateMenu();
				txtMenuFilter.Text = text;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void CreateTreeFromDefaultMenu()
	{
		Messages messages = new Messages();
		if (m_dsActionSchema == null)
		{
			WsSchemas wsSchemas = new WsSchemas();
			m_dsActionSchema = LoadSchema();
		}
		DataSet dataSet = m_dsActionSchema.Copy();
		LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
		lVRadTreeNode.Text = Messages.GetMessage("GRP_Users", m_frm.LanguageID);
		lVRadTreeNode.Tag = "GRP_Users";
		lVRadTreeNode.ImageKey = "menuMain";
		DataRow dataRow = dataSet.Tables[0].NewRow();
		dataRow["act_ID"] = DatasetTools.GetNextID(dataSet, "act_ID");
		dataRow["act_MessageCode"] = "Users";
		dataRow["act_AssemblyName"] = "Mantis.LVision.Users";
		dataRow["act_ClassName"] = "frmSearchUsers";
		dataRow["act_Parameter"] = "";
		dataRow["ActionDescription"] = Messages.GetMessage("Users", m_frm.LanguageID);
		dataRow["act_DomainID"] = m_frm.DomainID;
		dataRow["Enabled"] = true;
		dataRow["ShortcutKey"] = Keys.None;
		dataRow["AllowMultiple"] = "False";
		LVRadTreeNode lVRadTreeNode2 = new LVRadTreeNode();
		lVRadTreeNode2.Tag = dataRow;
		lVRadTreeNode2.Text = Conversions.ToString(dataRow["ActionDescription"]);
		lVRadTreeNode2.ImageKey = "menuItem";
		lVRadTreeNode.Nodes.Add(lVRadTreeNode2);
		dataRow = dataSet.Tables[0].NewRow();
		dataRow["act_ID"] = DatasetTools.GetNextID(dataSet, "act_ID");
		dataRow["act_MessageCode"] = "DefineModuleMenu";
		dataRow["act_AssemblyName"] = "LVMain";
		dataRow["act_ClassName"] = "frmDefineMenu";
		dataRow["act_Parameter"] = "";
		dataRow["ActionDescription"] = Messages.GetMessage("DefineModuleMenu", m_frm.LanguageID);
		dataRow["act_DomainID"] = m_frm.DomainID;
		dataRow["Enabled"] = true;
		dataRow["ShortcutKey"] = Keys.None;
		dataRow["AllowMultiple"] = "False";
		lVRadTreeNode2 = new LVRadTreeNode();
		lVRadTreeNode2.Tag = dataRow;
		lVRadTreeNode2.Text = Conversions.ToString(dataRow["ActionDescription"]);
		lVRadTreeNode2.ImageKey = "menuItem";
		lVRadTreeNode.Nodes.Add(lVRadTreeNode2);
		tvMenu.Nodes.Add(lVRadTreeNode);
	}

	private void CreateTreeFromMenu(MenuStrip mnuMain)
	{
		try
		{
			if (m_dsActionSchema == null)
			{
				WsSchemas wsSchemas = new WsSchemas();
				m_dsActionSchema = LoadSchema();
			}
			AddTreeNodeItems(mnuMain.Items, tvMenu.Nodes, m_dsActionSchema.Copy());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void EnableMenu()
	{
		if (tvMenu.SelectedNode == null)
		{
			m_Menu.Items[1].Enabled = false;
			m_Menu.Items[0].Enabled = true;
		}
		else
		{
			m_Menu.Items[1].Enabled = true;
			m_Menu.Items[0].Enabled = true;
		}
		if (tvMenu.SelectedNode != null && tvMenu.SelectedNode.Parent != null)
		{
			m_Menu.Items[2].Enabled = true;
		}
		else
		{
			m_Menu.Items[2].Enabled = false;
		}
		if (tvMenu.SelectedNode != null && (tvMenu.SelectedNode.Tag == null || tvMenu.SelectedNode.Tag is string))
		{
			m_Menu.Items[3].Enabled = true;
		}
		else
		{
			m_Menu.Items[3].Enabled = false;
		}
		if (tvMenu.SelectedNode != null)
		{
			if (Operators.CompareString(tvMenu.SelectedNode.ImageKey, "menuSeparator", TextCompare: false) == 0)
			{
				m_Menu.Items[4].Enabled = false;
			}
			else
			{
				m_Menu.Items[4].Enabled = true;
			}
		}
		else
		{
			m_Menu.Items[4].Enabled = true;
		}
		tvMenu.ContextMenuStrip = m_Menu;
	}

	private MenuStrip GenerateMenu()
	{
		MenuStrip menuStrip = new MenuStrip();
		foreach (LVRadTreeNode node in tvMenu.Nodes)
		{
			if (node.Tag == null || node.Tag is string)
			{
				LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(null, null, null, null, m_frm);
				lVMenuStripItem.Text = node.Text;
				if (node.Tag is string)
				{
					lVMenuStripItem.MessageCode = Conversions.ToString(node.Tag);
				}
				AddMenuItem(node, lVMenuStripItem);
				menuStrip.Items.Add(lVMenuStripItem);
			}
			else if (node.Tag is DataRow)
			{
				DataRow dataRow = (DataRow)node.Tag;
				object obj = ((!dataRow.IsNull("act_Parameter")) ? RuntimeHelpers.GetObjectValue(dataRow["act_Parameter"]) : null);
				string messagecodeParam = ((!dataRow.IsNull("act_MessageCode")) ? Conversions.ToString(dataRow["act_MessageCode"]) : null);
				string assemblynameParam = ((!dataRow.IsNull("act_AssemblyName")) ? Conversions.ToString(dataRow["act_AssemblyName"]) : null);
				string typenameParam = ((!dataRow.IsNull("act_ClassName")) ? Conversions.ToString(dataRow["act_ClassName"]) : null);
				LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(null, messagecodeParam, assemblynameParam, typenameParam, m_frm, null, RuntimeHelpers.GetObjectValue(obj));
				lVMenuStripItem.Text = node.Text;
				if (!dataRow.IsNull("ShortcutKey"))
				{
					lVMenuStripItem.Shortcut = (Keys)Conversions.ToInteger(dataRow["ShortcutKey"]);
				}
				lVMenuStripItem.AllowMultipleWindow = Conversions.ToBoolean(dataRow["AllowMultiple"]);
				lVMenuStripItem.Enabled = Conversions.ToBoolean(dataRow["Enabled"]);
				menuStrip.Items.Add(lVMenuStripItem);
			}
		}
		return menuStrip;
	}

	private void AddTreeNodeItems(ToolStripItemCollection mnumain, RadTreeNodeCollection tvParent, DataSet ds)
	{
		List<LVRadTreeNode> list = new List<LVRadTreeNode>();
		foreach (object item in mnumain)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (objectValue is LVMenuStripItem)
			{
				LVMenuStripItem lVMenuStripItem = (LVMenuStripItem)objectValue;
				if (lVMenuStripItem.MenuItems != null && lVMenuStripItem.MenuItems.Count > 0)
				{
					if (!lVMenuStripItem.MdiList)
					{
						LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
						lVRadTreeNode.Text = lVMenuStripItem.Text;
						lVRadTreeNode.Tag = lVMenuStripItem.MessageCode;
						if (lVMenuStripItem.OwnerItem == null)
						{
							lVRadTreeNode.ImageKey = "menuMain";
						}
						else
						{
							lVRadTreeNode.ImageKey = "menuItem";
						}
						list.Add(lVRadTreeNode);
						AddTreeNodeItems(lVMenuStripItem.MenuItems, lVRadTreeNode.Nodes, ds);
					}
				}
				else
				{
					DataRow dataRow = ds.Tables[0].NewRow();
					dataRow["act_ID"] = DatasetTools.GetNextID(ds, "act_ID");
					if (Operators.CompareString(lVMenuStripItem.MessageCode, string.Empty, TextCompare: false) != 0)
					{
						dataRow["act_MessageCode"] = lVMenuStripItem.MessageCode;
					}
					dataRow["act_AssemblyName"] = lVMenuStripItem.AssemblyName;
					dataRow["act_ClassName"] = lVMenuStripItem.TypeName;
					dataRow["act_Parameter"] = RuntimeHelpers.GetObjectValue(lVMenuStripItem.ConstructParam);
					dataRow["ActionDescription"] = lVMenuStripItem.Text;
					dataRow["act_DomainID"] = m_frm.DomainID;
					dataRow["Enabled"] = lVMenuStripItem.Enabled;
					dataRow["ShortcutKey"] = lVMenuStripItem.ShortcutKeys;
					dataRow["AllowMultiple"] = lVMenuStripItem.AllowMultipleWindow;
					if (lVMenuStripItem.Tag is ActionClass && ((ActionClass)lVMenuStripItem.Tag).Tag != null && ((ActionClass)lVMenuStripItem.Tag).Tag is string)
					{
						dataRow["Tag"] = ((ActionClass)lVMenuStripItem.Tag).Tag;
					}
					LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
					lVRadTreeNode.Tag = dataRow;
					if (string.IsNullOrEmpty(lVMenuStripItem.Text))
					{
						lVRadTreeNode.Text = lVMenuStripItem.MessageCode;
						lVRadTreeNode.ForeColor = Color.DarkOrange;
					}
					else
					{
						lVRadTreeNode.Text = lVMenuStripItem.Text;
					}
					if (lVMenuStripItem.OwnerItem == null)
					{
						lVRadTreeNode.ImageKey = "menuMain";
					}
					else
					{
						lVRadTreeNode.ImageKey = "menuItem";
					}
					list.Add(lVRadTreeNode);
				}
			}
			if (objectValue is ToolStripSeparator)
			{
				DataRow dataRow = ds.Tables[0].NewRow();
				dataRow["act_ID"] = DatasetTools.GetNextID(ds, "act_ID");
				dataRow["act_MessageCode"] = "-";
				dataRow["act_AssemblyName"] = "";
				dataRow["act_ClassName"] = "";
				dataRow["act_Parameter"] = "";
				dataRow["ActionDescription"] = "-";
				dataRow["act_DomainID"] = m_frm.DomainID;
				LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
				lVRadTreeNode.Tag = dataRow;
				lVRadTreeNode.Text = m_frm.GetFormMessage("Separator");
				lVRadTreeNode.ForeColor = Color.Blue;
				lVRadTreeNode.ImageKey = "menuSeparator";
				list.Add(lVRadTreeNode);
			}
		}
		tvParent.AddRange(list);
	}

	private void tvMenu_BeforeSelect(object sender, RadTreeViewCancelEventArgs e)
	{
		EnableMenu();
	}

	private void tvMenu_AfterSelect(object sender, RadTreeViewEventArgs e)
	{
		EnableMenu();
	}

	private void EditNode_Menu(object sender, EventArgs e)
	{
		try
		{
			if (tvMenu.SelectedNode.Tag == null || tvMenu.SelectedNode.Tag is string)
			{
				tvMenu.SelectedNode.BeginEdit();
				return;
			}
			DataRow dataRow = (DataRow)tvMenu.SelectedNode.Tag;
			LVRadTreeNode lVRadTreeNode = (LVRadTreeNode)tvMenu.SelectedNode;
			ControlRoutines controlRoutines = new ControlRoutines();
			frmNewAction frmNewAction2 = (frmNewAction)controlRoutines.CreateFormFromAssembly(m_frm, "LVMain", "frmNewAction", 0, AllowMultiple: false, null, modal: false, null, IsMDIChild: false);
			if (!dataRow.IsNull("act_MessageCode"))
			{
				frmNewAction2.MessageCode = Conversions.ToString(dataRow["act_MessageCode"]);
			}
			else
			{
				frmNewAction2.MessageCode = "";
			}
			if (!dataRow.IsNull("act_AssemblyName"))
			{
				frmNewAction2.Assembly = Conversions.ToString(dataRow["act_AssemblyName"]);
			}
			else
			{
				frmNewAction2.Assembly = "";
			}
			if (!dataRow.IsNull("act_ClassName"))
			{
				frmNewAction2.ClassName = Conversions.ToString(dataRow["act_ClassName"]);
			}
			else
			{
				frmNewAction2.ClassName = "";
			}
			if (!dataRow.IsNull("act_Parameter"))
			{
				frmNewAction2.Parameter = Conversions.ToString(dataRow["act_Parameter"]);
			}
			else
			{
				frmNewAction2.Parameter = "";
			}
			if (!dataRow.IsNull("ActionDescription"))
			{
				frmNewAction2.Description = Conversions.ToString(dataRow["ActionDescription"]);
			}
			else
			{
				frmNewAction2.Description = "";
			}
			if (!dataRow.IsNull("Enabled"))
			{
				frmNewAction2.Active = Conversions.ToBoolean(dataRow["Enabled"]);
			}
			else
			{
				frmNewAction2.Active = true;
			}
			if (!dataRow.IsNull("AllowMultiple"))
			{
				frmNewAction2.AllowMultiple = Conversions.ToBoolean(dataRow["AllowMultiple"]);
			}
			else
			{
				frmNewAction2.AllowMultiple = false;
			}
			if (!dataRow.IsNull("ShortcutKey"))
			{
				frmNewAction2.ShortcutKey = (Keys)Conversions.ToInteger(dataRow["ShortcutKey"]);
			}
			else
			{
				frmNewAction2.ShortcutKey = Keys.None;
			}
			if (!dataRow.IsNull("Tag"))
			{
				frmNewAction2.ActionTag = Conversions.ToString(dataRow["Tag"]);
			}
			else
			{
				frmNewAction2.ActionTag = "";
			}
			controlRoutines.ShowForm(frmNewAction2, modal: true);
			if (frmNewAction2.DialogResult == DialogResult.OK)
			{
				if (!string.IsNullOrEmpty(frmNewAction2.MessageCode))
				{
					dataRow["act_MessageCode"] = frmNewAction2.MessageCode;
					lVRadTreeNode.Text = frmNewAction2.MessageCode;
					lVRadTreeNode.ForeColor = Color.Blue;
				}
				else
				{
					dataRow["act_MessageCode"] = DBNull.Value;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Assembly))
				{
					dataRow["act_AssemblyName"] = frmNewAction2.Assembly;
				}
				else
				{
					dataRow["act_AssemblyName"] = DBNull.Value;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.ClassName))
				{
					dataRow["act_ClassName"] = frmNewAction2.ClassName;
				}
				else
				{
					dataRow["act_ClassName"] = DBNull.Value;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Parameter))
				{
					dataRow["act_Parameter"] = frmNewAction2.Parameter;
				}
				else
				{
					dataRow["act_Parameter"] = DBNull.Value;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Description))
				{
					dataRow["ActionDescription"] = frmNewAction2.Description;
					lVRadTreeNode.Text = frmNewAction2.Description;
					lVRadTreeNode.ForeColor = Color.Black;
				}
				else
				{
					dataRow["ActionDescription"] = DBNull.Value;
				}
				dataRow["Enabled"] = frmNewAction2.Active;
				dataRow["AllowMultiple"] = frmNewAction2.AllowMultiple;
				dataRow["ShortcutKey"] = frmNewAction2.ShortcutKey;
				dataRow["Tag"] = frmNewAction2.ActionTag;
				if (!string.IsNullOrEmpty(frmNewAction2.ActionTag) && string.IsNullOrEmpty(Conversions.ToString(dataRow["ActionDescription"])) && string.IsNullOrEmpty(Conversions.ToString(dataRow["act_MessageCode"])))
				{
					dataRow["act_MessageCode"] = frmNewAction2.ActionMessageCode;
					dataRow["ActionDescription"] = frmNewAction2.ActionMessage;
					lVRadTreeNode.Text = frmNewAction2.Description;
					lVRadTreeNode.ForeColor = Color.Black;
				}
				m_Saved = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void NewNode_Menu(object sender, EventArgs e)
	{
		try
		{
			if (tvMenu.SelectedNode == null)
			{
				return;
			}
			ControlRoutines controlRoutines = new ControlRoutines();
			frmNewAction frmNewAction2 = (frmNewAction)controlRoutines.CreateFormFromAssembly(m_frm, "LVMain", "frmNewAction", 0, AllowMultiple: false, null, modal: false, null, IsMDIChild: false);
			controlRoutines.ShowForm(frmNewAction2, modal: true);
			if (frmNewAction2.DialogResult == DialogResult.OK)
			{
				LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
				if (m_dsActionSchema == null)
				{
					WsSchemas wsSchemas = new WsSchemas();
					m_dsActionSchema = LoadSchema();
				}
				DataSet dataSet = m_dsActionSchema.Copy();
				DataRow dataRow = dataSet.Tables[0].NewRow();
				dataRow["act_ID"] = DatasetTools.GetNextID(dataSet, "act_ID");
				if (!string.IsNullOrEmpty(frmNewAction2.MessageCode))
				{
					dataRow["act_MessageCode"] = frmNewAction2.MessageCode;
					lVRadTreeNode.Text = frmNewAction2.MessageCode;
					lVRadTreeNode.ForeColor = Color.Blue;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Assembly))
				{
					dataRow["act_AssemblyName"] = frmNewAction2.Assembly;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.ClassName))
				{
					dataRow["act_ClassName"] = frmNewAction2.ClassName;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Parameter))
				{
					dataRow["act_Parameter"] = frmNewAction2.Parameter;
				}
				if (!string.IsNullOrEmpty(frmNewAction2.Description))
				{
					dataRow["ActionDescription"] = frmNewAction2.Description;
					lVRadTreeNode.Text = frmNewAction2.Description;
					lVRadTreeNode.ForeColor = Color.Black;
				}
				dataRow["Enabled"] = frmNewAction2.Active;
				dataRow["AllowMultiple"] = frmNewAction2.AllowMultiple;
				dataRow["ShortcutKey"] = frmNewAction2.ShortcutKey;
				dataRow["act_DomainID"] = m_frm.DomainID;
				dataRow["Tag"] = frmNewAction2.ActionTag;
				if (!string.IsNullOrEmpty(frmNewAction2.ActionTag) && string.IsNullOrEmpty(Conversions.ToString(dataRow["ActionDescription"])) && string.IsNullOrEmpty(Conversions.ToString(dataRow["act_MessageCode"])))
				{
					dataRow["act_MessageCode"] = frmNewAction2.ActionMessageCode;
					dataRow["ActionDescription"] = frmNewAction2.ActionMessage;
					lVRadTreeNode.Text = frmNewAction2.Description;
					lVRadTreeNode.ForeColor = Color.Black;
				}
				lVRadTreeNode.Tag = dataRow;
				lVRadTreeNode.ImageKey = "menuItem";
				tvMenu.SelectedNode.Nodes.Add(lVRadTreeNode);
				m_Saved = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void SeparatorNode_Menu(object sender, EventArgs e)
	{
		try
		{
			if (tvMenu.SelectedNode != null && tvMenu.SelectedNode.Parent != null)
			{
				if (m_dsActionSchema == null)
				{
					WsSchemas wsSchemas = new WsSchemas();
					m_dsActionSchema = LoadSchema();
				}
				DataSet dataSet = m_dsActionSchema.Copy();
				DataRow dataRow = dataSet.Tables[0].NewRow();
				dataRow["act_ID"] = DatasetTools.GetNextID(dataSet, "act_ID");
				dataRow["act_MessageCode"] = "-";
				dataRow["act_AssemblyName"] = "";
				dataRow["act_ClassName"] = "";
				dataRow["act_Parameter"] = DBNull.Value;
				dataRow["ActionDescription"] = "-";
				dataRow["act_DomainID"] = m_frm.DomainID;
				LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
				lVRadTreeNode.Tag = dataRow;
				lVRadTreeNode.Text = m_frm.GetFormMessage("Separator");
				lVRadTreeNode.ForeColor = Color.Blue;
				lVRadTreeNode.ImageKey = "menuSeparator";
				tvMenu.SelectedNode.Parent.Nodes.Insert(tvMenu.SelectedNode.Index, lVRadTreeNode);
				m_Saved = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DeleteNode_Menu(object sender, EventArgs e)
	{
		try
		{
			tvMenu.SelectedNode.Remove();
			m_Saved = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void AddNode_Menu(object sender, EventArgs e)
	{
		try
		{
			string text = Interaction.InputBox(m_frm.GetFormMessage("NewFolder"));
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
				lVRadTreeNode.Text = text;
				lVRadTreeNode.Tag = text;
				lVRadTreeNode.ImageKey = "menuMain";
				if (tvMenu.SelectedNode == null)
				{
					tvMenu.Nodes.Add(lVRadTreeNode);
					m_Saved = false;
				}
				else if (tvMenu.SelectedNode.Tag == null || tvMenu.SelectedNode.Tag is string)
				{
					tvMenu.SelectedNode.Nodes.Add(lVRadTreeNode);
					m_Saved = false;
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

	private void txtActionFilter_TextChanged(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(tvActions.TreeViewElement.Filter, "1", TextCompare: false))
		{
			tvActions.TreeViewElement.Filter = "0";
		}
		else
		{
			tvActions.TreeViewElement.Filter = "1";
		}
		if (Operators.CompareString(txtActionFilter.Text, "", TextCompare: false) == 0)
		{
			((RadImageItem)txtActionFilter.Tag).Enabled = false;
		}
		else
		{
			((RadImageItem)txtActionFilter.Tag).Enabled = true;
		}
	}

	private void txtMenuFilter_TextChanged(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(tvMenu.TreeViewElement.Filter, "1", TextCompare: false))
		{
			tvMenu.TreeViewElement.Filter = "0";
		}
		else
		{
			tvMenu.TreeViewElement.Filter = "1";
		}
		if (Operators.CompareString(txtMenuFilter.Text, "", TextCompare: false) == 0)
		{
			((RadImageItem)txtMenuFilter.Tag).Enabled = false;
		}
		else
		{
			((RadImageItem)txtMenuFilter.Tag).Enabled = true;
		}
	}

	private bool NodeParentContainsText(LVRadTreeNode node, string txt)
	{
		if (node.Parent == null)
		{
			return false;
		}
		if (node.Parent.Text.IndexOf(txt, StringComparison.CurrentCultureIgnoreCase) >= 0)
		{
			return true;
		}
		return NodeParentContainsText((LVRadTreeNode)node.Parent, txt);
	}

	private bool NodeContainsText(LVRadTreeNode node, string txt)
	{
		if (node.Text.IndexOf(txt, StringComparison.CurrentCultureIgnoreCase) >= 0)
		{
			return true;
		}
		if (node.Nodes.Count <= 0)
		{
			return false;
		}
		foreach (LVRadTreeNode node2 in node.Nodes)
		{
			if (NodeContainsText(node2, txt))
			{
				return true;
			}
		}
		return false;
	}

	private bool FilterMenuNode(LVRadTreeNode node)
	{
		if (Operators.CompareString(txtMenuFilter.Text, "", TextCompare: false) == 0)
		{
			return true;
		}
		if (NodeContainsText(node, txtMenuFilter.Text))
		{
			return true;
		}
		return NodeParentContainsText(node, txtMenuFilter.Text);
	}

	private bool FilterActionNode(LVRadTreeNode node)
	{
		if (Operators.CompareString(txtActionFilter.Text, "", TextCompare: false) == 0)
		{
			return true;
		}
		if (NodeContainsText(node, txtActionFilter.Text))
		{
			return true;
		}
		return NodeParentContainsText(node, txtActionFilter.Text);
	}

	private void tvMenu_EditorInitialized(object sender, TreeNodeEditorInitializedEventArgs e)
	{
		e.Editor.Value = e.Node.Text;
	}

	private void tvMenu_BeforeLabelEdit(object sender, TreeNodeEditingEventArgs e)
	{
		try
		{
			if (Operators.CompareString(e.Node.Text, "-", TextCompare: false) == 0)
			{
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void AddMenuItem(LVRadTreeNode parentNode, LVMenuStripItem parentMenu)
	{
		MenuStrip menuStrip = new MenuStrip();
		foreach (LVRadTreeNode node in parentNode.Nodes)
		{
			if (node.Tag == null || node.Tag is string)
			{
				LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(parentMenu, null, null, null, m_frm);
				lVMenuStripItem.Text = node.Text;
				if (node.Tag is string)
				{
					lVMenuStripItem.MessageCode = Conversions.ToString(node.Tag);
				}
				AddMenuItem(node, lVMenuStripItem);
			}
			else if (node.Tag is DataRow)
			{
				DataRow dataRow = (DataRow)node.Tag;
				object obj = ((!dataRow.IsNull("act_Parameter")) ? RuntimeHelpers.GetObjectValue(dataRow["act_Parameter"]) : null);
				string messagecodeParam = ((!dataRow.IsNull("act_MessageCode")) ? Conversions.ToString(dataRow["act_MessageCode"]) : null);
				string assemblynameParam = ((!dataRow.IsNull("act_AssemblyName")) ? Conversions.ToString(dataRow["act_AssemblyName"]) : null);
				string typenameParam = ((!dataRow.IsNull("act_ClassName")) ? Conversions.ToString(dataRow["act_ClassName"]) : null);
				LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(parentMenu, messagecodeParam, assemblynameParam, typenameParam, m_frm, null, RuntimeHelpers.GetObjectValue(obj));
				lVMenuStripItem.Available = true;
				lVMenuStripItem.Text = node.Text;
				if (!dataRow.IsNull("ShortcutKey"))
				{
					lVMenuStripItem.ShortcutKeys = (Keys)Conversions.ToInteger(dataRow["ShortcutKey"]);
				}
				if (!dataRow.IsNull("Enabled"))
				{
					lVMenuStripItem.Enabled = Conversions.ToBoolean(dataRow["Enabled"]);
				}
				if (!dataRow.IsNull("AllowMultiple"))
				{
					lVMenuStripItem.AllowMultipleWindow = Conversions.ToBoolean(dataRow["AllowMultiple"]);
				}
				if (!dataRow.IsNull("Tag"))
				{
					lVMenuStripItem.Tag = RuntimeHelpers.GetObjectValue(dataRow["Tag"]);
				}
			}
		}
	}

	private void tvMenu_AfterLabelEdit(object sender, TreeNodeEditedEventArgs e)
	{
		m_Saved = false;
	}

	private void tvActions_NodeExpandedChanged(object sender, RadTreeViewEventArgs e)
	{
		if (!string.IsNullOrEmpty(e.Node.ImageKey))
		{
			if (e.Node.Expanded)
			{
				e.Node.ImageKey = "Opened";
			}
			else
			{
				e.Node.ImageKey = "Closed";
			}
		}
	}

	private void tvActions_DragOverNode(object sender, RadTreeViewDragCancelEventArgs e)
	{
		if (e.TargetNode.TreeView == tvActions)
		{
			e.Cancel = true;
		}
		else if (e.TargetNode.Tag is DataRow && e.DropPosition == DropPosition.AsChildNode)
		{
			e.Cancel = true;
		}
	}

	private void tvActions_DragEnding(object sender, RadTreeViewDragCancelEventArgs e)
	{
		checked
		{
			try
			{
				if (e.TargetNode.TreeView != tvMenu)
				{
					return;
				}
				if (e.Node.Tag is string || e.Node.Tag == null)
				{
					LVRadTreeNode lVRadTreeNode = new LVRadTreeNode();
					lVRadTreeNode.Text = e.Node.Text;
					lVRadTreeNode.Tag = RuntimeHelpers.GetObjectValue(e.Node.Tag);
					lVRadTreeNode.ImageKey = "menuItem";
					foreach (LVRadTreeNode node in e.Node.Nodes)
					{
						DataRow dataRow = (DataRow)node.Tag;
						LVRadTreeNode lVRadTreeNode3 = new LVRadTreeNode();
						lVRadTreeNode3.Tag = dataRow;
						if (dataRow.IsNull("ActionDescription") || string.IsNullOrEmpty(Conversions.ToString(dataRow["ActionDescription"])))
						{
							lVRadTreeNode3.Text = Conversions.ToString(dataRow["act_MessageCode"]);
							lVRadTreeNode3.ForeColor = Color.DarkOrange;
						}
						else
						{
							lVRadTreeNode3.Text = Conversions.ToString(dataRow["ActionDescription"]);
						}
						lVRadTreeNode3.ImageKey = "menuItem";
						lVRadTreeNode.Nodes.Add(lVRadTreeNode3);
					}
					switch (e.DropPosition)
					{
					case DropPosition.AsChildNode:
						e.TargetNode.Nodes.Add(lVRadTreeNode);
						break;
					case DropPosition.BeforeNode:
					case DropPosition.AfterNode:
					{
						int num;
						if (e.TargetNode == null)
						{
							num = 0;
						}
						else
						{
							num = e.TargetNode.Index;
							if (e.DropPosition == DropPosition.AfterNode)
							{
								num++;
							}
						}
						if (e.TargetNode.Parent != null)
						{
							e.TargetNode.Parent.Nodes.Insert(num, lVRadTreeNode);
							break;
						}
						e.TargetNode.TreeView.Nodes.Insert(num, lVRadTreeNode);
						lVRadTreeNode.ImageKey = "menuMain";
						break;
					}
					case DropPosition.None:
						return;
					}
					m_Saved = false;
				}
				else if (e.Node.Tag is DataRow)
				{
					DataRow dataRow = (DataRow)e.Node.Tag;
					LVRadTreeNode lVRadTreeNode3 = new LVRadTreeNode();
					lVRadTreeNode3.Tag = dataRow;
					if (dataRow.IsNull("ActionDescription") || string.IsNullOrEmpty(Conversions.ToString(dataRow["ActionDescription"])))
					{
						lVRadTreeNode3.Text = Conversions.ToString(dataRow["act_MessageCode"]);
						lVRadTreeNode3.ForeColor = Color.DarkOrange;
					}
					else
					{
						lVRadTreeNode3.Text = Conversions.ToString(dataRow["ActionDescription"]);
					}
					lVRadTreeNode3.ImageKey = "menuItem";
					switch (e.DropPosition)
					{
					case DropPosition.AsChildNode:
						e.TargetNode.Nodes.Add(lVRadTreeNode3);
						break;
					case DropPosition.BeforeNode:
					case DropPosition.AfterNode:
					{
						int num;
						if (e.TargetNode == null)
						{
							num = 0;
						}
						else
						{
							num = e.TargetNode.Index;
							if (e.DropPosition == DropPosition.AfterNode)
							{
								num++;
							}
						}
						if (e.TargetNode.Parent != null)
						{
							e.TargetNode.Parent.Nodes.Insert(num, lVRadTreeNode3);
							break;
						}
						e.TargetNode.TreeView.Nodes.Insert(num, lVRadTreeNode3);
						lVRadTreeNode3.ImageKey = "menuMain";
						break;
					}
					case DropPosition.None:
						return;
					}
					m_Saved = false;
				}
				m_Saved = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex);
				ProjectData.ClearProjectError();
			}
			finally
			{
				e.Cancel = true;
			}
		}
	}

	private void tvMenu_DragOverNode(object sender, RadTreeViewDragCancelEventArgs e)
	{
		if (e.TargetNode == null)
		{
			e.Cancel = true;
		}
		bool flag = e.TargetNode.Tag == null || e.TargetNode.Tag is string;
		bool flag2 = e.TargetNode.Tag is DataRow && Operators.CompareString(e.TargetNode.ImageKey, "menuSeparator", TextCompare: false) != 0;
		bool flag3 = e.TargetNode.Tag is DataRow && Operators.CompareString(e.TargetNode.ImageKey, "menuSeparator", TextCompare: false) == 0;
		bool flag4 = e.Node.Tag == null || e.Node.Tag is string;
		bool flag5 = e.Node.Tag is DataRow && Operators.CompareString(e.Node.ImageKey, "menuSeparator", TextCompare: false) != 0;
		bool flag6 = e.Node.Tag is DataRow && Operators.CompareString(e.Node.ImageKey, "menuSeparator", TextCompare: false) == 0;
		if (flag4 && (flag2 || flag3))
		{
			if (e.DropPosition == DropPosition.AsChildNode)
			{
				e.Cancel = true;
			}
		}
		else if (flag5 && (flag2 || flag3))
		{
			if (e.DropPosition == DropPosition.AsChildNode)
			{
				e.Cancel = true;
			}
		}
		else if (flag6)
		{
			if (e.TargetNode.Parent == null)
			{
				e.Cancel = true;
			}
			else if ((flag3 || flag2) && e.DropPosition == DropPosition.AsChildNode)
			{
				e.Cancel = true;
			}
		}
	}

	private void tvMenu_DragEnding(object sender, RadTreeViewDragCancelEventArgs e)
	{
		if (e.TargetNode.TreeView == tvActions)
		{
			e.Node.Remove();
			e.Cancel = true;
			m_Saved = false;
			return;
		}
		m_Saved = false;
		if (e.Node.Tag is DataRow && e.TargetNode.Parent == null)
		{
			if (Operators.CompareString(e.Node.ImageKey, "menuItem", TextCompare: false) == 0)
			{
				e.Node.ImageKey = "menuMain";
			}
			else
			{
				e.Node.ImageKey = "menuItem";
			}
		}
	}

	private DataSet LoadSchema()
	{
		WsSchemas wsSchemas = new WsSchemas();
		DataSet dataSet = wsSchemas.Open(m_frm, "V_Actions");
		if (dataSet != null)
		{
			dataSet.Tables[0].Columns.Add("Enabled", typeof(bool));
			dataSet.Tables[0].Columns.Add("AllowMultiple", typeof(bool));
			dataSet.Tables[0].Columns.Add("ShortcutKey", typeof(Keys));
			dataSet.Tables[0].Columns.Add("Tag", typeof(string));
		}
		return dataSet;
	}
}
