using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Data;
using Telerik.WinControls.UI;

namespace LVMain;

[DesignerGenerated]
public class frmCustomizeRibbon : LVBasicForm
{
	internal delegate void NewToolStripEventHandler(ToolStrip ts);

	public enum CustomizeType
	{
		Ribbon,
		ToolStrip
	}

	public enum ObjectTypeImage
	{
		Category,
		TabOrStrip,
		Group,
		ActionGroup,
		Action,
		Separator
	}

	private class VisualObject
	{
		private object m_VisualObject;

		private object m_SaveObject;

		public object VisualObject
		{
			get
			{
				return m_VisualObject;
			}
			set
			{
				m_VisualObject = RuntimeHelpers.GetObjectValue(value);
			}
		}

		public object SaveObject
		{
			get
			{
				return m_SaveObject;
			}
			set
			{
				m_SaveObject = RuntimeHelpers.GetObjectValue(value);
			}
		}

		public VisualObject(object visualObject, object saveObject)
		{
			m_VisualObject = RuntimeHelpers.GetObjectValue(visualObject);
			m_SaveObject = RuntimeHelpers.GetObjectValue(saveObject);
		}
	}

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CommandPages")]
	private RadPageView _CommandPages;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadSplitContainer1")]
	private RadSplitContainer _RadSplitContainer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SplitPanel1")]
	private SplitPanel _SplitPanel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SplitPanel2")]
	private SplitPanel _SplitPanel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlButtons")]
	private LVPanelControl _pnlButtons;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnClose")]
	private LVButton _btnClose;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReset")]
	private LVButton _btnReset;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolsTree")]
	private RadTreeView _ToolsTree;

	private MainToolbars m_MainToolbars;

	private EventHandler m_CustomActionHandler;

	private RadRibbonBar m_RibbonBar;

	private bool m_EditNode;

	private ImageList m_ImageList;

	private ToolItemsLayout m_ToolItemsLayout;

	private Dictionary<string, RadPageViewPage> m_CommandPagesByName;

	private CustomizeType m_Customize;

	private ToolStripPanel[] m_ToolStripPanels;

	private LVButton btnAdd;

	private LVButton btnEdit;

	private LVButton btnDelete;

	private LVPanelControl panel;

	private ToolStripItem prev_Item;

	private Color prev_ItemBackColor;

	internal virtual RadPageView CommandPages
	{
		[CompilerGenerated]
		get
		{
			return _CommandPages;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CommandPages = value;
		}
	}

	internal virtual RadSplitContainer RadSplitContainer1
	{
		[CompilerGenerated]
		get
		{
			return _RadSplitContainer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadSplitContainer1 = value;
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

	internal virtual LVPanelControl pnlButtons
	{
		[CompilerGenerated]
		get
		{
			return _pnlButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlButtons = value;
		}
	}

	internal virtual LVButton btnClose
	{
		[CompilerGenerated]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnClose_Click;
			LVButton lVButton = _btnClose;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnClose = value;
			lVButton = _btnClose;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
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

	internal virtual LVButton btnReset
	{
		[CompilerGenerated]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReset_Click;
			LVButton lVButton = _btnReset;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnReset = value;
			lVButton = _btnReset;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual RadTreeView ToolsTree
	{
		[CompilerGenerated]
		get
		{
			return _ToolsTree;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = ToolsTree_MouseClick;
			TreeNodeEditingEventHandler value3 = ToolsTree_BeginEdit;
			TreeNodeEditedEventHandler value4 = ToolsTree_EndEdit;
			EventHandler<RadTreeViewDragCancelEventArgs> value5 = ToolsTree_DragOverNode;
			RadTreeView.DragEndingHandler value6 = ToolsTree_DragEnding;
			MouseEventHandler value7 = ToolsTree_MouseUp;
			RadTreeView.RadTreeViewEventHandler value8 = ToolsTree_SelectedNodeChanged;
			RadTreeView radTreeView = _ToolsTree;
			if (radTreeView != null)
			{
				radTreeView.MouseClick -= value2;
				radTreeView.Editing -= value3;
				radTreeView.Edited -= value4;
				radTreeView.DragOverNode -= value5;
				radTreeView.DragEnding -= value6;
				radTreeView.MouseUp -= value7;
				radTreeView.SelectedNodeChanged -= value8;
			}
			_ToolsTree = value;
			radTreeView = _ToolsTree;
			if (radTreeView != null)
			{
				radTreeView.MouseClick += value2;
				radTreeView.Editing += value3;
				radTreeView.Edited += value4;
				radTreeView.DragOverNode += value5;
				radTreeView.DragEnding += value6;
				radTreeView.MouseUp += value7;
				radTreeView.SelectedNodeChanged += value8;
			}
		}
	}

	public ImageList Images
	{
		get
		{
			return m_ImageList;
		}
		set
		{
			m_ImageList = value;
			ToolsTree.ImageList = m_ImageList;
			CommandPages.ImageList = m_ImageList;
		}
	}

	public CustomizeType Customize
	{
		get
		{
			return m_Customize;
		}
		set
		{
			m_Customize = value;
		}
	}

	public ToolItemsLayout ToolItemsLayout
	{
		get
		{
			return m_ToolItemsLayout;
		}
		set
		{
			m_ToolItemsLayout = value;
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
		}
	}

	public ToolStripPanel[] ToolStripPanels
	{
		get
		{
			return m_ToolStripPanels;
		}
		set
		{
			m_ToolStripPanels = value;
		}
	}

	public MainToolbars MainToolbars
	{
		set
		{
			m_MainToolbars = value;
		}
	}

	public EventHandler CustomActionHandler
	{
		get
		{
			return m_CustomActionHandler;
		}
		set
		{
			m_CustomActionHandler = value;
		}
	}

	internal event NewToolStripEventHandler NewToolStrip;

	public frmCustomizeRibbon()
	{
		m_EditNode = false;
		m_ToolStripPanels = new ToolStripPanel[4];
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmCustomizeRibbon));
		this._CommandPages = new Telerik.WinControls.UI.RadPageView();
		this._RadSplitContainer1 = new Telerik.WinControls.UI.RadSplitContainer();
		this._SplitPanel1 = new Telerik.WinControls.UI.SplitPanel();
		this._ToolsTree = new Telerik.WinControls.UI.RadTreeView();
		this._ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this._SplitPanel2 = new Telerik.WinControls.UI.SplitPanel();
		this._pnlButtons = new Mantis.LVision.Win32.LVPanelControl();
		this._btnReset = new Mantis.LVision.Win32.LVButton();
		this._btnClose = new Mantis.LVision.Win32.LVButton();
		((System.ComponentModel.ISupportInitialize)this._CommandPages).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._RadSplitContainer1).BeginInit();
		this._RadSplitContainer1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel1).BeginInit();
		this._SplitPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._ToolsTree).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel2).BeginInit();
		this._SplitPanel2.SuspendLayout();
		this._pnlButtons.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._CommandPages.Dock = System.Windows.Forms.DockStyle.Fill;
		this._CommandPages.Location = new System.Drawing.Point(0, 0);
		this._CommandPages.Name = "CommandPages";
		this._CommandPages.Size = new System.Drawing.Size(338, 415);
		this._CommandPages.TabIndex = 1;
		this._CommandPages.ViewMode = Telerik.WinControls.UI.PageViewMode.Outlook;
		this._RadSplitContainer1.Controls.Add(this._SplitPanel1);
		this._RadSplitContainer1.Controls.Add(this._SplitPanel2);
		this._RadSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._RadSplitContainer1.Location = new System.Drawing.Point(8, 8);
		this._RadSplitContainer1.Name = "RadSplitContainer1";
		this._RadSplitContainer1.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._RadSplitContainer1.Size = new System.Drawing.Size(676, 415);
		this._RadSplitContainer1.TabIndex = 2;
		this._RadSplitContainer1.TabStop = false;
		this._RadSplitContainer1.Text = "RadSplitContainer1";
		this._SplitPanel1.Controls.Add(this._ToolsTree);
		this._SplitPanel1.Location = new System.Drawing.Point(0, 0);
		this._SplitPanel1.Name = "SplitPanel1";
		this._SplitPanel1.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._SplitPanel1.Size = new System.Drawing.Size(335, 415);
		this._SplitPanel1.SizeInfo.AutoSizeScale = new System.Drawing.SizeF(-0.002228826f, 0f);
		this._SplitPanel1.SizeInfo.SplitterCorrection = new System.Drawing.Size(-1, 0);
		this._SplitPanel1.TabIndex = 0;
		this._SplitPanel1.TabStop = false;
		this._SplitPanel1.Text = "SplitPanel1";
		this._ToolsTree.AllowDragDrop = true;
		this._ToolsTree.AllowDrop = true;
		this._ToolsTree.AllowEdit = true;
		this._ToolsTree.BackColor = System.Drawing.SystemColors.Window;
		this._ToolsTree.Cursor = System.Windows.Forms.Cursors.Default;
		this._ToolsTree.Dock = System.Windows.Forms.DockStyle.Fill;
		this._ToolsTree.Font = new System.Drawing.Font("Segoe UI", 8.25f);
		this._ToolsTree.ForeColor = System.Drawing.Color.Black;
		this._ToolsTree.ImageList = this._ImageList1;
		this._ToolsTree.Location = new System.Drawing.Point(0, 0);
		this._ToolsTree.Name = "ToolsTree";
		this._ToolsTree.Size = new System.Drawing.Size(335, 415);
		this._ToolsTree.SpacingBetweenNodes = -1;
		this._ToolsTree.TabIndex = 0;
		this._ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this._ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this._ImageList1.Images.SetKeyName(0, "tab");
		this._ImageList1.Images.SetKeyName(1, "separator");
		this._ImageList1.Images.SetKeyName(2, "menu");
		this._ImageList1.Images.SetKeyName(3, "group");
		this._ImageList1.Images.SetKeyName(4, "btnGroup");
		this._ImageList1.Images.SetKeyName(5, "item");
		this._ImageList1.Images.SetKeyName(6, "strip");
		this._SplitPanel2.Controls.Add(this._CommandPages);
		this._SplitPanel2.Location = new System.Drawing.Point(338, 0);
		this._SplitPanel2.Name = "SplitPanel2";
		this._SplitPanel2.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._SplitPanel2.Size = new System.Drawing.Size(338, 415);
		this._SplitPanel2.SizeInfo.AutoSizeScale = new System.Drawing.SizeF(0.002228796f, 0f);
		this._SplitPanel2.SizeInfo.SplitterCorrection = new System.Drawing.Size(1, 0);
		this._SplitPanel2.TabIndex = 1;
		this._SplitPanel2.TabStop = false;
		this._SplitPanel2.Text = "SplitPanel2";
		this._pnlButtons.Controls.Add(this._btnReset);
		this._pnlButtons.Controls.Add(this._btnClose);
		this._pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._pnlButtons.ExtraMessageCodes = null;
		this._pnlButtons.Location = new System.Drawing.Point(8, 423);
		this._pnlButtons.Name = "pnlButtons";
		this._pnlButtons.Size = new System.Drawing.Size(676, 35);
		this._pnlButtons.TabIndex = 3;
		this._btnReset.AllowMultipleUpdate = true;
		this._btnReset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnReset.ExtraMessageCodes = null;
		this._btnReset.Image = null;
		this._btnReset.Location = new System.Drawing.Point(489, 6);
		this._btnReset.MessageCode = "Reset";
		this._btnReset.Name = "btnReset";
		this._btnReset.Size = new System.Drawing.Size(96, 23);
		this._btnReset.TabIndex = 1;
		this._btnReset.Text = "&Reset";
		this._btnReset.UseVisualStyleBackColor = true;
		this._btnClose.AllowMultipleUpdate = true;
		this._btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnClose.ExtraMessageCodes = null;
		this._btnClose.Image = null;
		this._btnClose.Location = new System.Drawing.Point(591, 6);
		this._btnClose.MessageCode = "ContextMenuClose";
		this._btnClose.Name = "btnClose";
		this._btnClose.Size = new System.Drawing.Size(75, 23);
		this._btnClose.TabIndex = 1;
		this._btnClose.Text = "&Close";
		this._btnClose.UseVisualStyleBackColor = true;
		base.AcceptButton = this._btnClose;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(692, 466);
		base.ControlBox = false;
		base.Controls.Add(this._RadSplitContainer1);
		base.Controls.Add(this._pnlButtons);
		this.MaximumSize = new System.Drawing.Size(700, 500);
		this.MinimumSize = new System.Drawing.Size(700, 500);
		base.Name = "frmCustomizeRibbon";
		base.Padding = new System.Windows.Forms.Padding(8);
		base.RootElement.ApplyShapeToControl = true;
		base.RootElement.MaxSize = new System.Drawing.Size(700, 500);
		base.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
		this.Text = "frmCustomizeRibbon";
		((System.ComponentModel.ISupportInitialize)this._CommandPages).EndInit();
		((System.ComponentModel.ISupportInitialize)this._RadSplitContainer1).EndInit();
		this._RadSplitContainer1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._SplitPanel1).EndInit();
		this._SplitPanel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._ToolsTree).EndInit();
		((System.ComponentModel.ISupportInitialize)this._SplitPanel2).EndInit();
		this._SplitPanel2.ResumeLayout(false);
		this._pnlButtons.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		CenterToParent();
		m_CommandPagesByName = new Dictionary<string, RadPageViewPage>();
		InitializeFormMessage(new LVMessage[15]
		{
			new LVMessage("CustomTools"),
			new LVMessage("Separator"),
			new LVMessage("CustomizeToolbars"),
			new LVMessage("AddRibbonTab"),
			new LVMessage("DeleteRibbonTab"),
			new LVMessage("AddToolbar"),
			new LVMessage("DeleteToolbar"),
			new LVMessage("AddGroup"),
			new LVMessage("DeleteGroup"),
			new LVMessage("AddButtonGroup"),
			new LVMessage("DeleteButtonGroup"),
			new LVMessage("Orientation"),
			new LVMessage("Horizontal"),
			new LVMessage("Vertical"),
			new LVMessage("Delete")
		});
		ToolsTree.Nodes.CollectionChanged += TreeNodesChange;
		ToolsTree.NodeCheckedChanged += TreeNodeCheckChanged;
		FillAvailableCommands();
		FillCurrentUITools();
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		StringEnumerator enumerator = ImageList1.Images.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string current = enumerator.Current;
			if (!m_ImageList.Images.ContainsKey(current))
			{
				m_ImageList.Images.Add(current, ImageList1.Images[current]);
			}
		}
		ToolsTree.TreeViewElement.EditMode = TreeNodeEditMode.Text;
		Text = GetFormMessage("CustomizeToolbars");
		return true;
	}

	private void TreeNodeCheckChanged(object sender, RadTreeViewEventArgs e)
	{
		if (e.Node.Tag != null && ((VisualObject)e.Node.Tag).SaveObject is CommandGroup)
		{
			CommandGroup commandGroup = (CommandGroup)((VisualObject)e.Node.Tag).SaveObject;
			if (((VisualObject)e.Node.Tag).VisualObject is ToolStrip toolStrip)
			{
				toolStrip.Visible = e.Node.Checked;
			}
			else if (((VisualObject)e.Node.Tag).VisualObject is RibbonTab ribbonTab)
			{
				ribbonTab.Visibility = (ElementVisibility)Conversions.ToInteger(Interaction.IIf(e.Node.Checked, ElementVisibility.Visible, ElementVisibility.Collapsed));
			}
			commandGroup.Visible = e.Node.Checked;
		}
	}

	private void TreeNodesChange(object sender, Telerik.WinControls.Data.NotifyCollectionChangedEventArgs e)
	{
		foreach (object newItem in e.NewItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(newItem);
			RadTreeNode radTreeNode = objectValue as RadTreeNode;
			if (radTreeNode != null)
			{
				if (radTreeNode.Tag != null)
				{
					if (((VisualObject)radTreeNode.Tag).SaveObject is CommandGroup)
					{
						radTreeNode.CheckType = CheckType.CheckBox;
						radTreeNode.Checked = ((CommandGroup)((VisualObject)radTreeNode.Tag).SaveObject).Visible;
					}
					else
					{
						radTreeNode.CheckType = CheckType.None;
					}
				}
				else
				{
					radTreeNode.CheckType = CheckType.None;
				}
			}
			else
			{
				radTreeNode.CheckType = CheckType.None;
			}
		}
	}

	private void FillAvailableCommands()
	{
		RadPageViewPage categoryPage = GetCategoryPage("AvailableActions");
		foreach (LVCommandGroup value in m_MainToolbars.CommandGroups.Values)
		{
			RadTreeView radTreeView = (RadTreeView)categoryPage.Controls[0];
			radTreeView.Nodes.Add(AddCommandGroupToNode(value));
		}
		foreach (string key in m_MainToolbars.CommandCategories.Keys)
		{
			List<LVCommandCategory> list = m_MainToolbars.CommandCategories[key];
			categoryPage = GetCategoryPage(key);
			foreach (LVCommandCategory item in list)
			{
				AddCommandCategoryToPage(item, categoryPage);
			}
		}
		categoryPage = GetCategoryPage("CustomTools");
		foreach (Action value2 in m_ToolItemsLayout.CustomActions.Values)
		{
			RadTreeView radTreeView = (RadTreeView)categoryPage.Controls[0];
			radTreeView.Nodes.Add(AddActionToNode(value2));
		}
	}

	private RadPageViewPage GetCategoryPage(string name)
	{
		if (m_CommandPagesByName.ContainsKey(name))
		{
			return m_CommandPagesByName[name];
		}
		return GenerateCommandPage(name);
	}

	private RadPageViewPage GenerateCommandPage(string name)
	{
		RadPageViewPage radPageViewPage = new RadPageViewPage();
		RadTreeView radTreeView = new RadTreeView();
		radTreeView.DragEnding += CommandTree_DragEnding;
		radTreeView.DragOverNode += CommandTree_DragOverNode;
		radTreeView.AllowDragDrop = true;
		radTreeView.Dock = DockStyle.Fill;
		radTreeView.ImageList = m_ImageList;
		radPageViewPage.Text = GetTranslatedText(name);
		radPageViewPage.Name = name;
		radPageViewPage.Controls.Add(radTreeView);
		Control control = GenerateExtraControl(name, radTreeView);
		if (control != null)
		{
			control.Dock = DockStyle.Bottom;
			radPageViewPage.Controls.Add(control);
		}
		m_CommandPagesByName.Add(name, radPageViewPage);
		CommandPages.Pages.Add(radPageViewPage);
		return radPageViewPage;
	}

	private Control GenerateExtraControl(string name, RadTreeView tree)
	{
		if (Operators.CompareString(name, "CustomTools", TextCompare: false) == 0)
		{
			panel = new LVPanelControl();
			btnAdd = new LVButton();
			btnEdit = new LVButton();
			btnDelete = new LVButton();
			panel.Size = new Size(250, 29);
			btnAdd.Text = "Add...";
			btnEdit.Text = "Edit...";
			btnDelete.Text = "Delete";
			btnAdd.UseVisualStyleBackColor = true;
			btnEdit.UseVisualStyleBackColor = true;
			btnDelete.UseVisualStyleBackColor = true;
			btnAdd.MessageCode = "Add";
			btnEdit.MessageCode = "Edit";
			btnDelete.MessageCode = "Delete";
			btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnAdd.Size = new Size(75, 23);
			btnEdit.Size = new Size(75, 23);
			btnDelete.Size = new Size(75, 23);
			btnAdd.Location = new Point(10, 3);
			btnEdit.Location = new Point(91, 3);
			btnDelete.Location = new Point(172, 3);
			btnEdit.Enabled = false;
			btnDelete.Enabled = false;
			panel.Controls.AddRange(new Control[3] { btnAdd, btnEdit, btnDelete });
			tree.SelectedNodeChanged += changeButtonStatus;
			btnAdd.Click += btnAdd_Click;
			btnEdit.Click += btnEdit_Click;
			btnDelete.Click += btnDelete_Click;
			btnAdd.Tag = tree;
			btnEdit.Tag = tree;
			btnDelete.Tag = tree;
		}
		return panel;
	}

	private void changeButtonStatus(object sender, RadTreeViewEventArgs e)
	{
		btnEdit.Enabled = e.Node != null;
		btnDelete.Enabled = e.Node != null;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		frmCustomCommand frmCustomCommand2 = (frmCustomCommand)controlRoutines.CreateFormFromAssembly(this, "LVMain", "frmCustomCommand", 0, AllowMultiple: false, null, modal: true, null, IsMDIChild: false);
		controlRoutines.ShowForm(frmCustomCommand2, modal: true);
		if (frmCustomCommand2.DialogResult == DialogResult.OK)
		{
			RadTreeView radTreeView = (RadTreeView)GetCategoryPage("CustomTools").Controls[0];
			radTreeView.Nodes.Add(AddActionToNode(frmCustomCommand2.CustomAction));
			m_ToolItemsLayout.CustomActions.Add(frmCustomCommand2.CustomAction.Identity, frmCustomCommand2.CustomAction);
		}
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		RadTreeView radTreeView = (RadTreeView)btnEdit.Tag;
		if (radTreeView.SelectedNode != null)
		{
			frmCustomCommand frmCustomCommand2 = (frmCustomCommand)controlRoutines.CreateFormFromAssembly(this, "LVMain", "frmCustomCommand", 0, AllowMultiple: false, null, modal: true, null, IsMDIChild: false);
			frmCustomCommand2.CustomAction = (Action)radTreeView.SelectedNode.Tag;
			string identity = frmCustomCommand2.CustomAction.Identity;
			controlRoutines.ShowForm(frmCustomCommand2, modal: true);
			if (frmCustomCommand2.DialogResult == DialogResult.OK)
			{
				m_ToolItemsLayout.CustomActions.Remove(identity);
				m_ToolItemsLayout.CustomActions.Add(frmCustomCommand2.CustomAction.Identity, frmCustomCommand2.CustomAction);
				radTreeView.SelectedNode.Tag = frmCustomCommand2.CustomAction;
				radTreeView.SelectedNode.Text = frmCustomCommand2.CustomAction.Name;
			}
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		RadTreeView radTreeView = (RadTreeView)btnEdit.Tag;
		if (radTreeView.SelectedNode == null)
		{
			return;
		}
		Action action = (Action)radTreeView.SelectedNode.Tag;
		string identity = action.Identity;
		List<Action> list = SearchForItem(identity);
		foreach (Action item in list)
		{
			if (Customize == CustomizeType.Ribbon)
			{
				RemoveRadItem(item);
			}
			else
			{
				RemoveToolStripItem(item);
			}
		}
		radTreeView.SelectedNode.Remove();
		m_ToolItemsLayout.CustomActions.Remove(identity);
	}

	private void RemoveRadItem(Action item)
	{
		RadTreeNode radTreeNode = FindTreeNode(RuntimeHelpers.GetObjectValue(item.VisualObject), ToolsTree.Nodes);
		RadTreeNode radTreeNode2 = radTreeNode.Parent;
		VisualObject visualObject = (VisualObject)radTreeNode2.Tag;
		if (visualObject.VisualObject is RadRibbonBarGroup radRibbonBarGroup)
		{
			radRibbonBarGroup.Items.Remove((RadItem)item.VisualObject);
		}
		else
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup = visualObject.VisualObject as RadRibbonBarButtonGroup;
			radRibbonBarButtonGroup.Items.Remove((RadItem)item.VisualObject);
		}
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		itemGroup.Actions.Remove(item.Identity);
		radTreeNode.Remove();
		FixIndexes(radTreeNode2);
	}

	private void RemoveToolStripItem(Action item)
	{
		RadTreeNode radTreeNode = FindTreeNode(RuntimeHelpers.GetObjectValue(item.VisualObject), ToolsTree.Nodes);
		RadTreeNode radTreeNode2 = radTreeNode.Parent;
		ToolStrip toolStrip = FindToolStrip(radTreeNode);
		toolStrip.Items.Remove((ToolStripItem)item.VisualObject);
		VisualObject visualObject = (VisualObject)radTreeNode2.Tag;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		itemGroup.Actions.Remove(item.Identity);
		radTreeNode.Remove();
		FixIndexes(radTreeNode2);
	}

	private RadTreeNode FindTreeNode(object item, RadTreeNodeCollection nodes)
	{
		foreach (RadTreeNode node in nodes)
		{
			if (((VisualObject)node.Tag).VisualObject == item)
			{
				return node;
			}
			if (node.Nodes.Count > 0)
			{
				RadTreeNode radTreeNode = FindTreeNode(RuntimeHelpers.GetObjectValue(item), node.Nodes);
				if (radTreeNode != null)
				{
					return radTreeNode;
				}
			}
		}
		return null;
	}

	private List<Action> SearchForItem(string identity)
	{
		List<Action> list = new List<Action>();
		foreach (CommandGroup value in m_ToolItemsLayout.CommandGroups.Values)
		{
			list.AddRange(SearchForItem(identity, value));
		}
		return list;
	}

	private List<Action> SearchForItem(string identity, CommandGroup cg)
	{
		List<Action> list = new List<Action>();
		foreach (ItemGroup value in cg.ItemGroups.Values)
		{
			list.AddRange(SearchForItem(identity, value));
		}
		return list;
	}

	private List<Action> SearchForItem(string identity, ItemGroup itemGroup)
	{
		List<Action> list = new List<Action>();
		foreach (ItemGroup value in itemGroup.ItemGroups.Values)
		{
			list.AddRange(SearchForItem(identity, value));
		}
		foreach (Action value2 in itemGroup.Actions.Values)
		{
			if (Operators.CompareString(value2.Identity, identity, TextCompare: false) == 0)
			{
				list.Add(value2);
			}
		}
		return list;
	}

	private void AddCommandCategoryToPage(LVCommandCategory commandCategory, RadPageViewPage page)
	{
		RadTreeView radTreeView = (RadTreeView)page.Controls[0];
		RadTreeNode radTreeNode = new RadTreeNode(commandCategory.Name);
		radTreeNode.ImageKey = commandCategory.NameCode;
		radTreeNode.Tag = commandCategory;
		foreach (LVCommandGroup group in commandCategory.Groups)
		{
			AddCommandGroupToNode(radTreeNode, group);
		}
		radTreeView.Nodes.Add(radTreeNode);
	}

	private RadTreeNode AddCommandGroupToNode(LVCommandGroup commandGroup)
	{
		RadTreeNode radTreeNode = new RadTreeNode(commandGroup.Name);
		radTreeNode.ImageKey = commandGroup.NameCode;
		radTreeNode.Tag = commandGroup;
		foreach (LVActionGroup actionGroup in commandGroup.ActionGroups)
		{
			AddActionGroupToNode(radTreeNode, actionGroup);
		}
		return radTreeNode;
	}

	private void AddCommandGroupToNode(RadTreeNode parentNode, LVCommandGroup commandGroup)
	{
		parentNode.Nodes.Add(AddCommandGroupToNode(commandGroup));
	}

	private void AddActionGroupToNode(RadTreeNode parentNode, LVActionGroup actionGroup)
	{
		RadTreeNode radTreeNode = default;
		if (actionGroup.Orientation != ActionGroupOrientation.None)
		{
			radTreeNode = ((Customize != CustomizeType.Ribbon) ? new RadTreeNode(GetFormMessage("Group")) : new RadTreeNode(Enum.GetName(typeof(ActionGroupOrientation), actionGroup.Orientation)));
			radTreeNode.Tag = actionGroup;
		}
		foreach (ICommand action in actionGroup.Actions)
		{
			if (radTreeNode == null)
			{
				AddActionToNode(parentNode, action);
			}
			else
			{
				AddActionToNode(radTreeNode, action);
			}
		}
		if (radTreeNode != null)
		{
			parentNode.Nodes.Add(radTreeNode);
		}
	}

	private void AddActionToNode(RadTreeNode parentNode, ICommand command)
	{
		RadTreeNode radTreeNode = new RadTreeNode(command.Name);
		if (command is LVFormCommand)
		{
			radTreeNode.Text = command.Name;
		}
		radTreeNode.Tag = command;
		radTreeNode.ImageKey = command.NameCode;
		parentNode.Nodes.Add(radTreeNode);
	}

	private RadTreeNode AddActionToNode(Action action)
	{
		if (!m_ImageList.Images.ContainsKey(action.Command) && action.Images[0] != null && action.Images[1] != null)
		{
			m_MainToolbars.ImageProvider.AddImages(action.Command, action.Images);
			m_ImageList.Images.Add(action.Command, m_MainToolbars.ImageProvider.GetImage(action.Command, ImageSizeEnum.Small));
		}
		RadTreeNode radTreeNode = new RadTreeNode(action.Name);
		radTreeNode.Tag = action;
		radTreeNode.ImageKey = action.Command;
		return radTreeNode;
	}

	private string GetImageKey(ObjectTypeImage type)
	{
		switch (type)
		{
		case ObjectTypeImage.Action:
			return "item";
		case ObjectTypeImage.ActionGroup:
			return "btnGroup";
		case ObjectTypeImage.Group:
			return "group";
		case ObjectTypeImage.Separator:
			return "separator";
		case ObjectTypeImage.TabOrStrip:
			if (m_Customize == CustomizeType.Ribbon)
			{
				return "tab";
			}
			return "strip";
		default:
			return "item";
		}
	}

	private void FillCurrentUITools()
	{
		ArrayList arrayList = OrderCommandGroups(m_ToolItemsLayout.CommandGroups);
		foreach (CommandGroup item in arrayList)
		{
			ToolsTree.Nodes.Add(GenerateCommandGroupNode(item));
		}
	}

	private RadTreeNode GenerateCommandGroupNode(CommandGroup commandGroup)
	{
		RadTreeNode radTreeNode = new RadTreeNode(commandGroup.Text, expanded: true);
		radTreeNode.Name = commandGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.TabOrStrip);
		radTreeNode.Tag = new VisualObject(RuntimeHelpers.GetObjectValue(commandGroup.VisualObject), commandGroup);
		foreach (ItemGroup value in commandGroup.ItemGroups.Values)
		{
			radTreeNode.Nodes.Add(GenerateItemGroupNode(value, actionGroupLevel: false));
		}
		radTreeNode.Checked = commandGroup.Visible;
		return radTreeNode;
	}

	private RadTreeNode GenerateItemGroupNode(ItemGroup iGroup, bool actionGroupLevel)
	{
		RadTreeNode radTreeNode = new RadTreeNode(iGroup.Text, expanded: true);
		if (actionGroupLevel)
		{
			if (Customize == CustomizeType.Ribbon)
			{
				radTreeNode.Text = Enum.GetName(typeof(Orientation), iGroup.Orientation);
			}
			else
			{
				radTreeNode.Text = iGroup.Name;
			}
		}
		radTreeNode.Name = iGroup.Name;
		if (actionGroupLevel)
		{
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.ActionGroup);
		}
		else
		{
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		}
		radTreeNode.Tag = new VisualObject(RuntimeHelpers.GetObjectValue(iGroup.VisualObject), iGroup);
		ArrayList arrayList = OrderItemGroupItems(iGroup);
		foreach (object item in arrayList)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (objectValue is ItemGroup)
			{
				radTreeNode.Nodes.Add(GenerateItemGroupNode((ItemGroup)objectValue, actionGroupLevel: true));
			}
			else
			{
				radTreeNode.Nodes.Add(GenerateToolStripAction((Action)objectValue));
			}
		}
		return radTreeNode;
	}

	private RadTreeNode GenerateToolStripAction(Action action)
	{
		RadTreeNode radTreeNode;
		if (m_MainToolbars.IdentityCommands.ContainsKey(action.Identity))
		{
			ICommand command = m_MainToolbars.IdentityCommands[action.Identity];
			radTreeNode = new RadTreeNode(command.Name);
			if (command is LVFormCommand)
			{
				radTreeNode.Text = command.Name;
			}
		}
		else
		{
			radTreeNode = new RadTreeNode(action.Name);
		}
		radTreeNode.Name = action.Name;
		radTreeNode.Tag = new VisualObject(RuntimeHelpers.GetObjectValue(action.VisualObject), action);
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Action);
		return radTreeNode;
	}

	private ArrayList OrderCommandGroups(SerializableDictionary<CommandGroup> groups)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		ArrayList arrayList = new ArrayList();
		foreach (CommandGroup value in groups.Values)
		{
			if (!dictionary.ContainsKey(value.Index))
			{
				dictionary.Add(value.Index, value);
			}
		}
		foreach (int item in from key in dictionary.Keys
			select (key) into key
			orderby key
			select key)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(dictionary[item]));
		}
		return arrayList;
	}

	private ArrayList OrderItemGroupItems(ItemGroup ig)
	{
		Dictionary<int, object> dictionary = new Dictionary<int, object>();
		ArrayList arrayList = new ArrayList();
		foreach (Action value in ig.Actions.Values)
		{
			if (!dictionary.ContainsKey(value.Index))
			{
				dictionary.Add(value.Index, value);
			}
		}
		foreach (ItemGroup value2 in ig.ItemGroups.Values)
		{
			if (!dictionary.ContainsKey(value2.Index))
			{
				dictionary.Add(value2.Index, value2);
			}
		}
		foreach (int item in from key in dictionary.Keys
			select (key) into key
			orderby key
			select key)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(dictionary[item]));
		}
		return arrayList;
	}

	private string GetTranslatedText(string code)
	{
		string formMessage = MainForm.GetFormMessage(code);
		if (formMessage.Length == 0)
		{
			return code;
		}
		return formMessage;
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		if (m_EditNode)
		{
			ToolsTree.EndEdit();
			m_EditNode = false;
		}
		else
		{
			DialogResult = DialogResult.OK;
			Close();
		}
		if (Customize != CustomizeType.ToolStrip)
		{
			return;
		}
		ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
		foreach (ToolStripPanel toolStripPanel in toolStripPanels)
		{
			foreach (Control control in toolStripPanel.Controls)
			{
				if (control is ToolStrip)
				{
					LVCustomRenderer lVCustomRenderer = (LVCustomRenderer)((ToolStrip)control).Renderer;
					lVCustomRenderer.HightLightItems.Clear();
					control.Invalidate();
				}
			}
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Retry;
		if (Customize == CustomizeType.Ribbon)
		{
			m_RibbonBar.CommandTabs.Clear();
		}
		else
		{
			List<Control> list = new List<Control>();
			ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
			foreach (ToolStripPanel toolStripPanel in toolStripPanels)
			{
				foreach (Control control in toolStripPanel.Controls)
				{
					if (!(control is StatusStrip) && !(control is MenuStrip))
					{
						list.Add(control);
					}
				}
			}
			foreach (Control item in list)
			{
				item.Parent.Controls.Remove(item);
			}
		}
		LVSettingsManager lVSettingsManager = new LVSettingsManager("ToolStrip", this, typeof(ToolItemsLayout), Environment.SpecialFolder.LocalApplicationData);
		if (lVSettingsManager.FileExists)
		{
			File.Delete(lVSettingsManager.Fullname);
		}
		lVSettingsManager.Dispose();
		Close();
	}

	private void ToolsTree_MouseClick(object sender, MouseEventArgs e)
	{
		string code;
		string code2;
		if (Customize == CustomizeType.Ribbon)
		{
			code = "AddRibbonTab";
			code2 = "DeleteRibbonTab";
		}
		else
		{
			code = "AddToolbar";
			code2 = "DeleteToolbar";
		}
		ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
		if (e.Button == MouseButtons.Right)
		{
			RadTreeNode radTreeNode = ToolsTree.GetNodeAt(e.X, e.Y);
			if (radTreeNode == null)
			{
				if (ToolsTree.SelectedNode == null && ToolsTree.Nodes.Count > 0)
				{
					ToolsTree.SelectedNode = ToolsTree.Nodes[0];
				}
				radTreeNode = ToolsTree.SelectedNode;
			}
			if (radTreeNode == null)
			{
				LVMenuStripItem value = new LVMenuStripItem(GetFormMessage(code), AddCommandGroup);
				contextMenuStrip.Items.Add(value);
			}
			else
			{
				switch (radTreeNode.ImageKey)
				{
				case "tab":
				case "strip":
				{
					LVMenuStripItem value = new LVMenuStripItem(GetFormMessage(code), AddCommandGroup);
					contextMenuStrip.Items.Add(value);
					value = new LVMenuStripItem(GetFormMessage(code2), DeleteCommandGroup);
					contextMenuStrip.Items.Add(value);
					contextMenuStrip.Items.Add(new ToolStripSeparator());
					value = new LVMenuStripItem(GetFormMessage("AddGroup"), AddGroup);
					contextMenuStrip.Items.Add(value);
					break;
				}
				case "group":
				{
					LVMenuStripItem value = new LVMenuStripItem(GetFormMessage("DeleteGroup"), DeleteGroup);
					contextMenuStrip.Items.Add(value);
					contextMenuStrip.Items.Add(new ToolStripSeparator());
					value = new LVMenuStripItem(GetFormMessage("AddButtonGroup"), AddBtnGroup);
					contextMenuStrip.Items.Add(value);
					break;
				}
				case "btnGroup":
				{
					LVMenuStripItem value = new LVMenuStripItem(GetFormMessage("AddButtonGroup"), AddBtnGroup);
					contextMenuStrip.Items.Add(value);
					value = new LVMenuStripItem(GetFormMessage("DeleteButtonGroup"), DeleteBtnGroup);
					contextMenuStrip.Items.Add(value);
					if (Customize != CustomizeType.Ribbon)
					{
						break;
					}
					VisualObject visualObject = (VisualObject)radTreeNode.Tag;
					if (visualObject.SaveObject is ItemGroup)
					{
						value = new LVMenuStripItem(GetFormMessage("Orientation"));
						LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(GetFormMessage("Horizontal"), ChangeRibbonBtnGroupOrientation);
						lVMenuStripItem.Tag = Orientation.Horizontal;
						if (((ItemGroup)visualObject.SaveObject).Orientation == Orientation.Horizontal)
						{
							lVMenuStripItem.Checked = true;
						}
						value.MenuItems.Add(lVMenuStripItem);
						lVMenuStripItem = new LVMenuStripItem(GetFormMessage("Vertical"), ChangeRibbonBtnGroupOrientation);
						lVMenuStripItem.Tag = Orientation.Vertical;
						if (((ItemGroup)visualObject.SaveObject).Orientation == Orientation.Vertical)
						{
							lVMenuStripItem.Checked = true;
						}
						value.MenuItems.Add(lVMenuStripItem);
						contextMenuStrip.Items.Add(value);
					}
					break;
				}
				case "item":
				{
					LVMenuStripItem value = new LVMenuStripItem(GetFormMessage("Edit"), EditItem);
					contextMenuStrip.Items.Add(value);
					value = new LVMenuStripItem(GetFormMessage("Delete"), DeleteItem);
					contextMenuStrip.Items.Add(value);
					break;
				}
				}
			}
		}
		contextMenuStrip?.Show(ToolsTree, e.X, e.Y);
	}

	private void ToolsTree_BeginEdit(object sender, TreeNodeEditingEventArgs e)
	{
		e.Editor.Value = e.Node.Text;
		m_EditNode = true;
	}

	private void ToolsTree_EndEdit(object sender, TreeNodeEditedEventArgs e)
	{
		m_EditNode = false;
		if (e.Node != null && e.Node.Tag != null)
		{
			VisualObject vo = e.Node.Tag as VisualObject;
			SetText(vo, e.Node.Text);
		}
	}

	private void SetText(VisualObject vo, string text)
	{
		if (vo.SaveObject is CommandGroup)
		{
			((CommandGroup)vo.SaveObject).Text = text;
			if (vo.VisualObject is RibbonTab)
			{
				((RibbonTab)vo.VisualObject).Text = text;
			}
			else if (vo.VisualObject is ToolStrip)
			{
				((ToolStrip)vo.VisualObject).Text = text;
			}
		}
		else if (vo.SaveObject is ItemGroup)
		{
			((ItemGroup)vo.SaveObject).Text = text;
			if (vo.VisualObject is RadRibbonBarButtonGroup)
			{
				((RadRibbonBarButtonGroup)vo.VisualObject).Text = text;
			}
			else if (vo.VisualObject is RadRibbonBarGroup)
			{
				((RadRibbonBarGroup)vo.VisualObject).Text = text;
			}
		}
		else if (vo.SaveObject is Action)
		{
			((Action)vo.SaveObject).Name = text;
			if (vo.VisualObject is RadItem)
			{
				((RadItem)vo.VisualObject).Text = text;
			}
			else if (vo.VisualObject is ToolStripItem)
			{
				((ToolStripItem)vo.VisualObject).Text = text;
			}
		}
	}

	private void AddCommandGroup(object sender, EventArgs e)
	{
		try
		{
			if (Customize == CustomizeType.Ribbon)
			{
				AddRibbonTab();
			}
			else
			{
				AddToolStrip();
			}
			FixIndexes(ToolsTree.Nodes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void AddRibbonTab()
	{
		CommandGroup commandGroup = new CommandGroup();
		RadTreeNode radTreeNode = new RadTreeNode("New tab");
		RibbonTab ribbonTab = new RibbonTab("New tab");
		ribbonTab.Name = GetNextName("CustomToolStrip");
		ribbonTab.Tag = commandGroup;
		radTreeNode.Tag = new VisualObject(ribbonTab, commandGroup);
		radTreeNode.Name = ribbonTab.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.TabOrStrip);
		commandGroup.Name = ribbonTab.Name;
		commandGroup.Text = ribbonTab.Text;
		commandGroup.Visible = true;
		commandGroup.VisualObject = ribbonTab;
		ToolsTree.Nodes.Add(radTreeNode);
		RibbonBar.CommandTabs.Add(ribbonTab);
		m_ToolItemsLayout.CommandGroups.Add(commandGroup.Name, commandGroup);
		radTreeNode.BeginEdit();
	}

	private void AddToolStrip()
	{
		CommandGroup commandGroup = new CommandGroup();
		RadTreeNode radTreeNode = new RadTreeNode("New ToolStrip");
		ToolStrip toolStrip = new ToolStrip();
		NewToolStrip?.Invoke(toolStrip);
		toolStrip.Text = "New ToolStrip";
		toolStrip.Name = GetNextName("CustomToolStrip");
		toolStrip.Tag = commandGroup;
		radTreeNode.Tag = new VisualObject(toolStrip, commandGroup);
		radTreeNode.Name = toolStrip.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.TabOrStrip);
		commandGroup.Name = toolStrip.Name;
		commandGroup.Text = toolStrip.Text;
		commandGroup.Visible = true;
		commandGroup.VisualObject = toolStrip;
		commandGroup.Position = CommandGroupPositionEnum.Top;
		ToolsTree.Nodes.Add(radTreeNode);
		ToolStripPanels[0].Join(toolStrip, 0, 0);
		m_ToolItemsLayout.CommandGroups.Add(commandGroup.Name, commandGroup);
		radTreeNode.BeginEdit();
	}

	private void DeleteCommandGroup(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					DeleteRibbonTab(selectedNode);
				}
				else
				{
					DeleteToolStrip(selectedNode);
				}
			}
			FixIndexes(ToolsTree.Nodes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void DeleteRibbonTab(RadTreeNode node)
	{
		RibbonTab value = (RibbonTab)((VisualObject)node.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)node.Tag).SaveObject;
		RibbonBar.CommandTabs.Remove(value);
		node.Remove();
		m_ToolItemsLayout.CommandGroups.Remove(commandGroup.Name);
	}

	private void DeleteToolStrip(RadTreeNode node)
	{
		ToolStrip toolStrip = (ToolStrip)((VisualObject)node.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)node.Tag).SaveObject;
		((ToolStripPanel)toolStrip.Parent).Controls.Remove(toolStrip);
		node.Remove();
		m_ToolItemsLayout.CommandGroups.Remove(commandGroup.Name);
	}

	private void AddGroup(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					AddRibbonGroup(selectedNode);
				}
				else
				{
					AddToolStripGroup(selectedNode);
				}
			}
			FixIndexes(selectedNode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void AddRibbonGroup(RadTreeNode parentNode)
	{
		RibbonTab ribbonTab = (RibbonTab)((VisualObject)parentNode.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)parentNode.Tag).SaveObject;
		ItemGroup itemGroup = new ItemGroup();
		RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
		RadTreeNode radTreeNode = new RadTreeNode("New group");
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.Orientation = Orientation.Horizontal;
		itemGroup.Text = "New group";
		itemGroup.VisualObject = radRibbonBarGroup;
		radRibbonBarGroup.Name = itemGroup.Name;
		radRibbonBarGroup.Text = itemGroup.Text;
		radRibbonBarGroup.Orientation = itemGroup.Orientation;
		radRibbonBarGroup.Tag = itemGroup;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		radTreeNode.Tag = new VisualObject(radRibbonBarGroup, itemGroup);
		parentNode.Nodes.Add(radTreeNode);
		ribbonTab.Items.Add(radRibbonBarGroup);
		itemGroup.Index = ribbonTab.Items.IndexOf(radRibbonBarGroup);
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		radTreeNode.BeginEdit();
	}

	private void AddToolStripGroup(RadTreeNode parentNode)
	{
		ToolStrip toolStrip = (ToolStrip)((VisualObject)parentNode.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)parentNode.Tag).SaveObject;
		ItemGroup itemGroup = new ItemGroup();
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		toolStripSeparator.Tag = "StartGroup";
		RadTreeNode radTreeNode = new RadTreeNode("New group");
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.Orientation = Orientation.Horizontal;
		itemGroup.Text = "New group";
		itemGroup.VisualObject = toolStripSeparator;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		radTreeNode.Tag = new VisualObject(toolStripSeparator, itemGroup);
		parentNode.Nodes.Add(radTreeNode);
		toolStrip.Items.Add(toolStripSeparator);
		itemGroup.Index = toolStrip.Items.IndexOf(toolStripSeparator);
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
	}

	private void DeleteGroup(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			RadTreeNode parentNode = selectedNode.Parent;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					DeleteRibbonGroup(selectedNode);
				}
				else
				{
					DeleteToolStripGroup(selectedNode);
				}
			}
			FixIndexes(parentNode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void DeleteRibbonGroup(RadTreeNode node)
	{
		RibbonTab ribbonTab = (RibbonTab)((VisualObject)node.Parent.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)node.Parent.Tag).SaveObject;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)node.Tag).SaveObject;
		RadRibbonBarGroup value = (RadRibbonBarGroup)((VisualObject)node.Tag).VisualObject;
		ribbonTab.Items.Remove(value);
		commandGroup.ItemGroups.Remove(itemGroup.Name);
		node.Remove();
	}

	private void DeleteToolStripGroup(RadTreeNode node)
	{
		List<ToolStripItem> list = new List<ToolStripItem>();
		ToolStrip toolStrip = FindToolStrip(node);
		CommandGroup commandGroup = (CommandGroup)((VisualObject)node.Parent.Tag).SaveObject;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)node.Tag).SaveObject;
		ToolStripSeparator value = (ToolStripSeparator)((VisualObject)node.Tag).VisualObject;
		int num = toolStrip.Items.IndexOf(value);
		int num2 = FindLastIndexOfGroup(toolStrip, itemGroup);
		for (int i = num; i <= num2; i = checked(i + 1))
		{
			list.Add(toolStrip.Items[i]);
		}
		foreach (ToolStripItem item in list)
		{
			toolStrip.Items.Remove(item);
		}
		commandGroup.ItemGroups.Remove(itemGroup.Name);
		node.Remove();
	}

	private void AddBtnGroup(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					AddRibbonButtonGroup(selectedNode);
				}
				else
				{
					AddToolStripButtonGroup(selectedNode);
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

	private void AddRibbonButtonGroup(RadTreeNode parentNode)
	{
		RadRibbonBarGroup radRibbonBarGroup = default;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = default;
		if (((VisualObject)parentNode.Tag).VisualObject is RadRibbonBarGroup)
		{
			radRibbonBarGroup = (RadRibbonBarGroup)((VisualObject)parentNode.Tag).VisualObject;
		}
		else if (((VisualObject)parentNode.Tag).VisualObject is RadRibbonBarButtonGroup)
		{
			radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)((VisualObject)parentNode.Tag).VisualObject;
		}
		ItemGroup itemGroup = (ItemGroup)((VisualObject)parentNode.Tag).SaveObject;
		ItemGroup itemGroup2 = new ItemGroup();
		RadRibbonBarButtonGroup radRibbonBarButtonGroup2 = new RadRibbonBarButtonGroup();
		RadTreeNode radTreeNode = new RadTreeNode("Horizontal");
		itemGroup2.Name = GetNextName("ItemGroup");
		itemGroup2.Orientation = Orientation.Horizontal;
		itemGroup2.Text = GetFormMessage("Horizontal");
		itemGroup2.VisualObject = radRibbonBarButtonGroup2;
		radRibbonBarButtonGroup2.Name = itemGroup2.Name;
		radRibbonBarButtonGroup2.Text = itemGroup2.Text;
		radRibbonBarButtonGroup2.Orientation = itemGroup2.Orientation;
		radRibbonBarButtonGroup2.Tag = itemGroup2;
		radTreeNode.Text = itemGroup2.Text;
		radTreeNode.Name = itemGroup2.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.ActionGroup);
		radTreeNode.Tag = new VisualObject(radRibbonBarButtonGroup2, itemGroup2);
		parentNode.Nodes.Add(radTreeNode);
		if (radRibbonBarGroup != null)
		{
			radRibbonBarGroup.Items.Add(radRibbonBarButtonGroup2);
			itemGroup2.Index = radRibbonBarGroup.Items.IndexOf(radRibbonBarButtonGroup2);
		}
		else
		{
			radRibbonBarButtonGroup.Items.Add(radRibbonBarButtonGroup2);
			itemGroup2.Index = radRibbonBarButtonGroup.Items.IndexOf(radRibbonBarButtonGroup2);
		}
		itemGroup.ItemGroups.Add(itemGroup2.Name, itemGroup2);
	}

	private void AddToolStripButtonGroup(RadTreeNode parentNode)
	{
		ToolStrip toolStrip = default;
		CommandGroup commandGroup = default;
		ItemGroup itemGroup = default;
		if (((VisualObject)parentNode.Tag).VisualObject is ToolStrip)
		{
			toolStrip = (ToolStrip)((VisualObject)parentNode.Tag).VisualObject;
			commandGroup = (CommandGroup)((VisualObject)parentNode.Tag).SaveObject;
		}
		else if (((VisualObject)parentNode.Tag).VisualObject is ToolStripSeparator)
		{
			ToolStripSeparator toolStripSeparator = (ToolStripSeparator)((VisualObject)parentNode.Tag).VisualObject;
			itemGroup = (ItemGroup)((VisualObject)parentNode.Tag).SaveObject;
		}
		ItemGroup itemGroup2 = new ItemGroup();
		ToolStripSeparator toolStripSeparator2 = new ToolStripSeparator();
		RadTreeNode radTreeNode = new RadTreeNode("Horizontal");
		itemGroup2.Name = GetNextName("ItemGroup");
		itemGroup2.Orientation = Orientation.Horizontal;
		itemGroup2.Text = itemGroup2.Name;
		itemGroup2.VisualObject = toolStripSeparator2;
		radTreeNode.Text = itemGroup2.Text;
		radTreeNode.Name = itemGroup2.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.ActionGroup);
		radTreeNode.Tag = new VisualObject(toolStripSeparator2, itemGroup2);
		parentNode.Nodes.Add(radTreeNode);
		if (toolStrip == null)
		{
			toolStrip = FindToolStrip(parentNode);
			int index = checked(FindLastIndexOfGroup(toolStrip, itemGroup) + 1);
			toolStrip.Items.Insert(index, toolStripSeparator2);
		}
		else
		{
			toolStrip.Items.Add(toolStripSeparator2);
		}
		if (commandGroup == null)
		{
			itemGroup.ItemGroups.Add(itemGroup2.Name, itemGroup2);
		}
		else
		{
			commandGroup.ItemGroups.Add(itemGroup2.Name, itemGroup2);
		}
		itemGroup2.Index = toolStrip.Items.IndexOf(toolStripSeparator2);
	}

	private ToolStrip FindToolStrip(RadTreeNode node)
	{
		if (node == null)
		{
			return null;
		}
		VisualObject visualObject = (VisualObject)node.Tag;
		if (visualObject.SaveObject is CommandGroup)
		{
			return (ToolStrip)visualObject.VisualObject;
		}
		return FindToolStrip(node.Parent);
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

	private void DeleteBtnGroup(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					DeleteRibbonBtnGroup(selectedNode);
				}
				else
				{
					DeleteToolStripBtnGroup(selectedNode);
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

	private void DeleteRibbonBtnGroup(RadTreeNode node)
	{
		RadRibbonBarGroup radRibbonBarGroup = default;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = default;
		if (((VisualObject)node.Parent.Tag).VisualObject is RadRibbonBarGroup)
		{
			radRibbonBarGroup = (RadRibbonBarGroup)((VisualObject)node.Parent.Tag).VisualObject;
		}
		else if (((VisualObject)node.Parent.Tag).VisualObject is RadRibbonBarButtonGroup)
		{
			radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)((VisualObject)node.Parent.Tag).VisualObject;
		}
		ItemGroup itemGroup = (ItemGroup)((VisualObject)node.Parent.Tag).SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)((VisualObject)node.Tag).SaveObject;
		RadRibbonBarButtonGroup value = (RadRibbonBarButtonGroup)((VisualObject)node.Tag).VisualObject;
		if (radRibbonBarButtonGroup != null)
		{
			radRibbonBarButtonGroup.Items.Remove(value);
		}
		else
		{
			radRibbonBarGroup.Items.Remove(value);
		}
		itemGroup.ItemGroups.Remove(itemGroup2.Name);
		node.Remove();
	}

	private void DeleteToolStripBtnGroup(RadTreeNode node)
	{
		List<ToolStripItem> list = new List<ToolStripItem>();
		ToolStrip toolStrip = FindToolStrip(node);
		ItemGroup itemGroup = (ItemGroup)((VisualObject)node.Parent.Tag).SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)((VisualObject)node.Tag).SaveObject;
		ToolStripSeparator value = (ToolStripSeparator)((VisualObject)node.Tag).VisualObject;
		int num = toolStrip.Items.IndexOf(value);
		int num2 = FindLastIndexOfGroup(toolStrip, itemGroup2);
		for (int i = num; i <= num2; i = checked(i + 1))
		{
			list.Add(toolStrip.Items[i]);
		}
		foreach (ToolStripItem item in list)
		{
			toolStrip.Items.Remove(item);
		}
		itemGroup.ItemGroups.Remove(itemGroup2.Name);
		node.Remove();
	}

	private void EditItem(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			RadTreeNode radTreeNode = selectedNode.Parent;
			if (selectedNode != null && selectedNode.Tag is VisualObject vo)
			{
				string left = EditAction(vo);
				if (Operators.CompareString(left, string.Empty, TextCompare: false) != 0)
				{
					selectedNode.Text = left;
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

	private void DeleteItem(object sender, EventArgs e)
	{
		try
		{
			RadTreeNode selectedNode = ToolsTree.SelectedNode;
			RadTreeNode parentNode = selectedNode.Parent;
			if (selectedNode != null)
			{
				if (Customize == CustomizeType.Ribbon)
				{
					DeleteRibbonItem(selectedNode);
				}
				else
				{
					DeleteToolStripItem(selectedNode);
				}
			}
			FixIndexes(parentNode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void DeleteRibbonItem(RadTreeNode node)
	{
		VisualObject visualObject = (VisualObject)node.Tag;
		RadItem value = (RadItem)visualObject.VisualObject;
		Action action = (Action)visualObject.SaveObject;
		visualObject = (VisualObject)node.Parent.Tag;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		if (!(visualObject.VisualObject is RadRibbonBarGroup radRibbonBarGroup))
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup = visualObject.VisualObject as RadRibbonBarButtonGroup;
			radRibbonBarButtonGroup.Items.Remove(value);
		}
		else
		{
			radRibbonBarGroup.Items.Remove(value);
		}
		itemGroup.Actions.Remove(action.Identity);
		node.Remove();
	}

	private void DeleteToolStripItem(RadTreeNode node)
	{
		ToolStrip toolStrip = FindToolStrip(node);
		VisualObject visualObject = (VisualObject)node.Tag;
		ToolStripItem value = (ToolStripItem)visualObject.VisualObject;
		Action action = (Action)visualObject.SaveObject;
		visualObject = (VisualObject)node.Parent.Tag;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		itemGroup.Actions.Remove(action.Identity);
		toolStrip.Items.Remove(value);
		node.Remove();
	}

	private string EditAction(VisualObject vo)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		string result = string.Empty;
		Action action = (Action)vo.SaveObject;
		RadItem radItem = default;
		ToolStripItem toolStripItem = default;
		if (Customize == CustomizeType.Ribbon)
		{
			radItem = (RadItem)vo.VisualObject;
		}
		else
		{
			toolStripItem = (ToolStripItem)vo.VisualObject;
		}
		frmEditAction frmEditAction2 = (frmEditAction)controlRoutines.CreateFormFromAssembly(this, "LVMain", "frmEditAction", 0, AllowMultiple: false, null, modal: true, null, IsMDIChild: false);
		frmEditAction2.Action = action;
		if (Customize == CustomizeType.Ribbon)
		{
			frmEditAction2.ActionImage = GetImageFromRadItem(radItem);
			frmEditAction2.ActionText = radItem.Text;
			frmEditAction2.DisplayImage = GetShowImageFromRadItem(radItem);
			frmEditAction2.DisplayText = GetShowTextFromRadItem(radItem);
		}
		else
		{
			frmEditAction2.ActionImage = toolStripItem.Image;
			frmEditAction2.ActionText = toolStripItem.Text;
			frmEditAction2.DisplayImage = (toolStripItem.DisplayStyle == ToolStripItemDisplayStyle.Image) | (toolStripItem.DisplayStyle == ToolStripItemDisplayStyle.ImageAndText);
			frmEditAction2.DisplayText = (toolStripItem.DisplayStyle == ToolStripItemDisplayStyle.Text) | (toolStripItem.DisplayStyle == ToolStripItemDisplayStyle.ImageAndText);
		}
		controlRoutines.ShowForm(frmEditAction2, modal: true);
		if (frmEditAction2.DialogResult == DialogResult.OK)
		{
			if (radItem != null)
			{
				if (frmEditAction2.ActionTextChanged)
				{
					radItem.Text = frmEditAction2.ActionText;
					action.Name = frmEditAction2.ActionText;
					result = frmEditAction2.ActionText;
				}
				if (frmEditAction2.DisplayImage)
				{
					if (frmEditAction2.ImageChanged)
					{
						SetImageToRadItem(radItem, frmEditAction2.ActionImage);
					}
					if (frmEditAction2.DisplayText)
					{
						SetDisplayToRadItem(radItem, DisplayStyle.ImageAndText, TextImageRelation.ImageBeforeText);
						action.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
						action.TextImageRelation = TextImageRelation.ImageBeforeText;
					}
					else
					{
						SetDisplayToRadItem(radItem, DisplayStyle.Image, TextImageRelation.ImageBeforeText);
						action.DisplayStyle = ToolStripItemDisplayStyle.Image;
						action.TextImageRelation = TextImageRelation.ImageBeforeText;
					}
				}
				else
				{
					SetDisplayToRadItem(radItem, DisplayStyle.Text, TextImageRelation.ImageBeforeText);
					action.DisplayStyle = ToolStripItemDisplayStyle.Text;
					action.TextImageRelation = TextImageRelation.ImageBeforeText;
				}
			}
			else
			{
				if (frmEditAction2.ActionTextChanged)
				{
					toolStripItem.Text = frmEditAction2.ActionText;
					action.Name = frmEditAction2.ActionText;
					result = frmEditAction2.ActionText;
				}
				if (frmEditAction2.DisplayImage)
				{
					if (frmEditAction2.ImageChanged)
					{
						toolStripItem.Image = frmEditAction2.ActionImage;
						action.Images = new Image[2] { frmEditAction2.ActionImage, frmEditAction2.ActionImage };
					}
					if (frmEditAction2.DisplayText)
					{
						toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
						toolStripItem.TextImageRelation = TextImageRelation.ImageBeforeText;
						action.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
						action.TextImageRelation = TextImageRelation.ImageBeforeText;
					}
					else
					{
						toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
						toolStripItem.TextImageRelation = TextImageRelation.ImageBeforeText;
						action.DisplayStyle = ToolStripItemDisplayStyle.Image;
						action.TextImageRelation = TextImageRelation.ImageBeforeText;
					}
				}
				else
				{
					toolStripItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
					toolStripItem.TextImageRelation = TextImageRelation.ImageBeforeText;
					action.DisplayStyle = ToolStripItemDisplayStyle.Text;
					action.TextImageRelation = TextImageRelation.ImageBeforeText;
				}
			}
		}
		return result;
	}

	private Image GetImageFromRadItem(RadItem item)
	{
		if (item is RadButtonElement)
		{
			return ((RadButtonElement)item).Image;
		}
		if (item is RadSplitButtonElement)
		{
			return ((RadSplitButtonElement)item).Image;
		}
		if (item is RadLabelElement)
		{
			return ((RadLabelElement)item).Image;
		}
		if (item is RadToggleButtonElement)
		{
			return ((RadToggleButtonElement)item).Image;
		}
		return null;
	}

	private void SetImageToRadItem(RadItem item, Image image)
	{
		if (item is RadButtonElement)
		{
			((RadButtonElement)item).DisplayStyle = DisplayStyle.ImageAndText;
			((RadButtonElement)item).Image = image;
			((RadButtonElement)item).TextImageRelation = TextImageRelation.ImageBeforeText;
		}
		else if (item is RadSplitButtonElement)
		{
			((RadSplitButtonElement)item).DisplayStyle = DisplayStyle.ImageAndText;
			((RadSplitButtonElement)item).Image = image;
			((RadSplitButtonElement)item).TextImageRelation = TextImageRelation.ImageBeforeText;
		}
		else if (item is RadLabelElement)
		{
			((RadLabelElement)item).Image = image;
			((RadLabelElement)item).TextImageRelation = TextImageRelation.ImageBeforeText;
		}
		else if (item is RadToggleButtonElement)
		{
			((RadToggleButtonElement)item).DisplayStyle = DisplayStyle.ImageAndText;
			((RadToggleButtonElement)item).Image = image;
			((RadToggleButtonElement)item).TextImageRelation = TextImageRelation.ImageBeforeText;
		}
	}

	private void ChangeRibbonBtnGroupOrientation(object sender, EventArgs e)
	{
		RadTreeNode selectedNode = ToolsTree.SelectedNode;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)((VisualObject)selectedNode.Tag).VisualObject;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)selectedNode.Tag).SaveObject;
		if (radRibbonBarButtonGroup.Orientation == Orientation.Horizontal)
		{
			radRibbonBarButtonGroup.Orientation = Orientation.Vertical;
		}
		else
		{
			radRibbonBarButtonGroup.Orientation = Orientation.Horizontal;
		}
		itemGroup.Orientation = radRibbonBarButtonGroup.Orientation;
		itemGroup.Name = Enum.GetName(typeof(Orientation), itemGroup.Orientation);
		selectedNode.Text = Enum.GetName(typeof(Orientation), radRibbonBarButtonGroup.Orientation);
	}

	private void CommandTree_DragOverNode(object sender, RadTreeViewDragCancelEventArgs e)
	{
		if (e.TargetNode != null && e.TargetNode.TreeView == ToolsTree)
		{
			switch (e.TargetNode.ImageKey)
			{
			case "tab":
			case "strip":
				if (!(e.Node.Tag is LVCommandGroup) && !(e.Node.Tag is LVCommandCategory))
				{
					e.Cancel = true;
				}
				break;
			case "group":
			case "btnGroup":
				e.Cancel = false;
				break;
			case "item":
				if (e.DropPosition == DropPosition.AsChildNode)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = false;
				}
				break;
			default:
				e.Cancel = true;
				break;
			}
			HighLightTarget(e.TargetNode, e);
		}
		else if (e.TargetNode != null)
		{
			if (e.TargetNode.TreeView != ToolsTree)
			{
				e.Cancel = true;
			}
		}
		else
		{
			e.Cancel = false;
		}
	}

	private void CommandTree_DragEnding(object sender, RadTreeViewDragCancelEventArgs e)
	{
		try
		{
			ClearHighLightTarget();
			if (e.Node.Tag is LVCommandCategory || e.Node.Tag is LVCommandGroup || e.Node.Tag is LVActionGroup)
			{
				if (e.TargetNode == null)
				{
					InsertGroupAsCommandGroup(e);
				}
				else
				{
					switch (e.TargetNode.ImageKey)
					{
					case "tab":
					case "strip":
						if (!(e.Node.Tag is LVActionGroup))
						{
							if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
							{
								InsertGroupAsCommandGroup(e);
							}
							else
							{
								AddGroupAsUIGroupInCommandGroup(e);
							}
						}
						else
						{
							e.Cancel = true;
						}
						break;
					case "group":
						if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
						{
							InsertGroupAsUIGroup(e);
						}
						else
						{
							AddGroupAsBtnGroup(e);
						}
						break;
					case "btnGroup":
						if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
						{
							InsertGroupAsBtnGroup(e);
						}
						else
						{
							AddGroupAsBtnGroup(e);
						}
						break;
					case "item":
						if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
						{
							InsertGroupNextToItem(e);
						}
						break;
					default:
						e.Cancel = true;
						break;
					}
				}
			}
			else if (e.TargetNode == null)
			{
				e.Cancel = true;
			}
			else
			{
				switch (e.TargetNode.ImageKey)
				{
				case "item":
					if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
					{
						InsertItemInGroup(e);
					}
					else
					{
						e.Cancel = true;
					}
					break;
				case "group":
					if (e.DropPosition == DropPosition.AsChildNode)
					{
						AddItemInGroup(e);
					}
					else
					{
						e.Cancel = true;
					}
					break;
				case "btnGroup":
					if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
					{
						InsertItemInBtnGroup(e);
					}
					else
					{
						AddItemInBtnGroup(e);
					}
					break;
				default:
					e.Cancel = true;
					break;
				}
			}
			e.Cancel = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			e.Cancel = true;
			ProjectData.ClearProjectError();
		}
	}

	private void InsertGroupAsCommandGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertGroupAsTab(e);
		}
		else
		{
			InsertGroupAsToolStrip(e);
		}
	}

	private void InsertGroupAsTab(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		RadTreeNode radTreeNode = new RadTreeNode();
		RibbonTab ribbonTab = new RibbonTab();
		CommandGroup commandGroup = new CommandGroup();
		VisualObject tag = new VisualObject(ribbonTab, commandGroup);
		radTreeNode.Tag = tag;
		commandGroup.VisualObject = ribbonTab;
		commandGroup.Name = GetNextName("Tab");
		ribbonTab.Name = commandGroup.Name;
		radTreeNode.Name = commandGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.TabOrStrip);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			ribbonTab.Text = lVCommandCategory.Name;
			commandGroup.Category = lVCommandCategory.Category;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			ribbonTab.Text = lVCommandGroup.Name;
			commandGroup.Category = "";
		}
		commandGroup.Position = CommandGroupPositionEnum.Top;
		commandGroup.Visible = true;
		commandGroup.Text = ribbonTab.Text;
		radTreeNode.Text = ribbonTab.Text;
		if (e.TargetNode == null)
		{
			num = 0;
		}
		else
		{
			num = e.TargetNode.Index;
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num = checked(num + 1);
			}
		}
		RibbonBar.CommandTabs.Insert(num, ribbonTab);
		m_ToolItemsLayout.CommandGroups.Add(commandGroup.Name, commandGroup);
		ToolsTree.Nodes.Insert(num, radTreeNode);
		FixIndexes(ToolsTree.Nodes);
		if (lVCommandGroup != null)
		{
			InsertGroupItemsInTab(lVCommandGroup, ribbonTab, commandGroup, radTreeNode);
		}
		else if (lVCommandCategory != null)
		{
			InsertCategoryItemsInTab(lVCommandCategory, ribbonTab, commandGroup, radTreeNode);
		}
	}

	private void InsertGroupAsToolStrip(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		RadTreeNode radTreeNode = new RadTreeNode();
		ToolStrip toolStrip = new ToolStrip();
		NewToolStrip?.Invoke(toolStrip);
		CommandGroup commandGroup = new CommandGroup();
		VisualObject tag = new VisualObject(toolStrip, commandGroup);
		radTreeNode.Tag = tag;
		commandGroup.VisualObject = toolStrip;
		commandGroup.Name = GetNextName("Tab");
		toolStrip.Name = commandGroup.Name;
		radTreeNode.Name = commandGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.TabOrStrip);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			toolStrip.Text = lVCommandCategory.Name;
			commandGroup.Category = lVCommandCategory.Category;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			toolStrip.Text = lVCommandGroup.Name;
			commandGroup.Category = "";
		}
		commandGroup.Position = CommandGroupPositionEnum.Top;
		commandGroup.Visible = true;
		commandGroup.Text = toolStrip.Text;
		radTreeNode.Text = toolStrip.Text;
		if (e.TargetNode == null)
		{
			num = 0;
		}
		else
		{
			num = e.TargetNode.Index;
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num = checked(num + 1);
			}
		}
		ToolStripPanels[0].Join(toolStrip, num);
		m_ToolItemsLayout.CommandGroups.Add(commandGroup.Name, commandGroup);
		ToolsTree.Nodes.Insert(num, radTreeNode);
		FixIndexes(ToolsTree.Nodes);
		if (lVCommandGroup != null)
		{
			InsertGroupItemsInToolStrip(lVCommandGroup, toolStrip, commandGroup, radTreeNode);
		}
		else if (lVCommandCategory != null)
		{
			InsertCategoryItemsInToolStrip(lVCommandCategory, toolStrip, commandGroup, radTreeNode);
		}
	}

	private void InsertGroupItemsInTab(LVCommandGroup cGroup, RibbonTab tab, CommandGroup commandGroup, RadTreeNode parentNode)
	{
		RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
		ItemGroup itemGroup = new ItemGroup();
		RadTreeNode radTreeNode = new RadTreeNode();
		radRibbonBarGroup.Name = tab.Name;
		radRibbonBarGroup.Text = tab.Text;
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.Text = tab.Text;
		itemGroup.Index = 0;
		itemGroup.Orientation = Orientation.Horizontal;
		itemGroup.VisualObject = radRibbonBarGroup;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		radTreeNode.Tag = new VisualObject(radRibbonBarGroup, itemGroup);
		parentNode.Nodes.Add(radTreeNode);
		tab.Items.Add(radRibbonBarGroup);
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		foreach (LVActionGroup actionGroup in cGroup.ActionGroups)
		{
			foreach (ICommand action4 in actionGroup.Actions)
			{
				RadItem radItem = m_MainToolbars.GenerateRibbonItem(action4.Identity);
				Action action = new Action(action4.Identity, isCustom: false);
				Action action2;
				ToolStripItemDisplayStyle displayStyle = (action2 = action).DisplayStyle;
				Action action3;
				TextImageRelation textImageRelation = (action3 = action).TextImageRelation;
				GetDisplayStyleFromRadItem(radItem, ref displayStyle, ref textImageRelation);
				action3.TextImageRelation = textImageRelation;
				action2.DisplayStyle = displayStyle;
				if (!itemGroup.Actions.ContainsKey(action.Identity))
				{
					RadTreeNode radTreeNode2 = new RadTreeNode(action4.Name);
					if (action4 is LVFormCommand)
					{
						radTreeNode2.Text = action4.Name;
					}
					radTreeNode2.Tag = new VisualObject(radItem, action);
					radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Action);
					radRibbonBarGroup.Items.Add(radItem);
					radTreeNode.Nodes.Add(radTreeNode2);
					itemGroup.Actions.Add(action.Identity, action);
					action.Index = 0;
					action.VisualObject = radItem;
				}
			}
		}
		FixIndexes(parentNode);
	}

	private void InsertCategoryItemsInTab(LVCommandCategory cCategory, RibbonTab tab, CommandGroup commandGroup, RadTreeNode parentNode)
	{
		foreach (LVCommandGroup group in cCategory.Groups)
		{
			RadTreeNode radTreeNode = new RadTreeNode();
			RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
			ItemGroup itemGroup = (ItemGroup)(radRibbonBarGroup.Tag = new ItemGroup());
			radRibbonBarGroup.Text = group.Name;
			itemGroup.Index = 0;
			itemGroup.Name = GetNextName("ItemGroup");
			itemGroup.Text = group.Name;
			itemGroup.Orientation = Orientation.Horizontal;
			itemGroup.VisualObject = radRibbonBarGroup;
			radTreeNode.Name = itemGroup.Name;
			radTreeNode.Text = itemGroup.Text;
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
			radTreeNode.Tag = new VisualObject(radRibbonBarGroup, itemGroup);
			tab.Items.Add(radRibbonBarGroup);
			commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
			parentNode.Nodes.Add(radTreeNode);
			foreach (LVActionGroup actionGroup in group.ActionGroups)
			{
				InsertActionGroupInRibbonGroup(actionGroup, radRibbonBarGroup.Items, itemGroup, radTreeNode);
			}
		}
		FixIndexes(parentNode.Nodes);
	}

	private void InsertGroupItemsInToolStrip(LVCommandGroup cGroup, ToolStrip ts, CommandGroup commandGroup, RadTreeNode parentNode)
	{
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		ItemGroup itemGroup = new ItemGroup();
		RadTreeNode radTreeNode = new RadTreeNode();
		toolStripSeparator.Name = ts.Name;
		toolStripSeparator.Text = ts.Text;
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.Text = ts.Text;
		itemGroup.Index = 0;
		itemGroup.Orientation = Orientation.Horizontal;
		itemGroup.VisualObject = toolStripSeparator;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		radTreeNode.Tag = new VisualObject(toolStripSeparator, itemGroup);
		parentNode.Nodes.Add(radTreeNode);
		ts.Items.Add(toolStripSeparator);
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		foreach (LVActionGroup actionGroup in cGroup.ActionGroups)
		{
			foreach (ICommand action2 in actionGroup.Actions)
			{
				ToolStripItem toolStripItem = m_MainToolbars.GenerateToolStripItem(action2.Identity);
				Action action = new Action(action2.Identity, isCustom: false);
				action.DisplayStyle = toolStripItem.DisplayStyle;
				action.TextImageRelation = toolStripItem.TextImageRelation;
				if (!itemGroup.Actions.ContainsKey(action.Identity))
				{
					RadTreeNode radTreeNode2 = new RadTreeNode(action2.Name);
					if (action2 is LVFormCommand)
					{
						radTreeNode2.Text = action2.Name;
					}
					radTreeNode2.Tag = new VisualObject(toolStripItem, action);
					radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Action);
					ts.Items.Add(toolStripItem);
					radTreeNode.Nodes.Add(radTreeNode2);
					itemGroup.Actions.Add(action.Identity, action);
					action.Index = 0;
					action.VisualObject = toolStripItem;
				}
			}
		}
		FixIndexes(parentNode);
	}

	private void InsertCategoryItemsInToolStrip(LVCommandCategory cCategory, ToolStrip ts, CommandGroup commandGroup, RadTreeNode parentNode)
	{
		foreach (LVCommandGroup group in cCategory.Groups)
		{
			RadTreeNode radTreeNode = new RadTreeNode();
			ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
			ItemGroup itemGroup = (ItemGroup)(toolStripSeparator.Tag = new ItemGroup());
			toolStripSeparator.Text = group.Name;
			itemGroup.Index = 0;
			itemGroup.Name = GetNextName("ItemGroup");
			itemGroup.Text = group.Name;
			itemGroup.Orientation = Orientation.Horizontal;
			itemGroup.VisualObject = toolStripSeparator;
			radTreeNode.Name = itemGroup.Name;
			radTreeNode.Text = itemGroup.Text;
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
			radTreeNode.Tag = new VisualObject(toolStripSeparator, itemGroup);
			ts.Items.Add(toolStripSeparator);
			commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
			parentNode.Nodes.Add(radTreeNode);
			foreach (LVActionGroup actionGroup in group.ActionGroups)
			{
				InsertActionGroupInToolStrip(actionGroup, ts, itemGroup, radTreeNode, -1, -1);
			}
		}
		FixIndexes(parentNode.Nodes);
	}

	private void InsertActionGroupInRibbonGroup(LVActionGroup aGroup, RadItemOwnerCollection ribbonGroupItems, ItemGroup iGroup, RadTreeNode parentNode, int targetIndex = -1)
	{
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = new RadRibbonBarButtonGroup();
		ItemGroup itemGroup = new ItemGroup();
		RadTreeNode radTreeNode = new RadTreeNode();
		itemGroup.Index = 0;
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.VisualObject = radRibbonBarButtonGroup;
		radRibbonBarButtonGroup.Name = itemGroup.Name;
		if (aGroup.Orientation == ActionGroupOrientation.None)
		{
			itemGroup.Orientation = Orientation.Horizontal;
		}
		else if (aGroup.Orientation == ActionGroupOrientation.Horizontal)
		{
			itemGroup.Orientation = Orientation.Horizontal;
		}
		else
		{
			itemGroup.Orientation = Orientation.Vertical;
		}
		radRibbonBarButtonGroup.Orientation = itemGroup.Orientation;
		radRibbonBarButtonGroup.Tag = itemGroup;
		itemGroup.Text = Enum.GetName(typeof(Orientation), itemGroup.Orientation);
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.Tag = new VisualObject(radRibbonBarButtonGroup, itemGroup);
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.ActionGroup);
		if (targetIndex >= 0)
		{
			parentNode.Nodes.Insert(targetIndex, radTreeNode);
			itemGroup.Index = targetIndex;
			iGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
			ribbonGroupItems.Insert(targetIndex, radRibbonBarButtonGroup);
		}
		else
		{
			parentNode.Nodes.Add(radTreeNode);
			iGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
			ribbonGroupItems.Add(radRibbonBarButtonGroup);
		}
		foreach (ICommand action4 in aGroup.Actions)
		{
			RadItem radItem = m_MainToolbars.GenerateRibbonItem(action4.Identity);
			Action action = new Action(action4.Identity, isCustom: false);
			Action action2;
			ToolStripItemDisplayStyle displayStyle = (action2 = action).DisplayStyle;
			Action action3;
			TextImageRelation textImageRelation = (action3 = action).TextImageRelation;
			GetDisplayStyleFromRadItem(radItem, ref displayStyle, ref textImageRelation);
			action3.TextImageRelation = textImageRelation;
			action2.DisplayStyle = displayStyle;
			if (!itemGroup.Actions.ContainsKey(action.Identity))
			{
				RadTreeNode radTreeNode2 = new RadTreeNode(action4.Name);
				if (action4 is LVFormCommand)
				{
					radTreeNode2.Text = action4.Name;
				}
				radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Action);
				radTreeNode2.Tag = new VisualObject(radItem, action);
				radRibbonBarButtonGroup.Items.Add(radItem);
				radTreeNode.Nodes.Add(radTreeNode2);
				itemGroup.Actions.Add(action.Identity, action);
				action.Index = 0;
				action.VisualObject = radItem;
			}
		}
		FixIndexes(parentNode);
	}

	private void InsertActionGroupInToolStrip(LVActionGroup aGroup, ToolStrip ts, ItemGroup iGroup, RadTreeNode parentNode, int nodeIndex, int targetIndex)
	{
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		ItemGroup itemGroup = new ItemGroup();
		RadTreeNode radTreeNode = new RadTreeNode();
		itemGroup.Index = 0;
		itemGroup.Name = GetNextName("ItemGroup");
		itemGroup.VisualObject = toolStripSeparator;
		toolStripSeparator.Name = itemGroup.Name;
		if (aGroup.Orientation == ActionGroupOrientation.None)
		{
			itemGroup.Orientation = Orientation.Horizontal;
		}
		else if (aGroup.Orientation == ActionGroupOrientation.Horizontal)
		{
			itemGroup.Orientation = Orientation.Horizontal;
		}
		else
		{
			itemGroup.Orientation = Orientation.Vertical;
		}
		toolStripSeparator.Tag = itemGroup;
		itemGroup.Text = itemGroup.Name;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.Tag = new VisualObject(toolStripSeparator, itemGroup);
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.ActionGroup);
		if (nodeIndex >= 0)
		{
			parentNode.Nodes.Insert(nodeIndex, radTreeNode);
		}
		else
		{
			parentNode.Nodes.Add(radTreeNode);
		}
		checked
		{
			if (targetIndex >= 0)
			{
				itemGroup.Index = targetIndex;
				iGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
				ts.Items.Insert(targetIndex, toolStripSeparator);
				targetIndex++;
			}
			else
			{
				iGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
				ts.Items.Add(toolStripSeparator);
			}
			foreach (ICommand action2 in aGroup.Actions)
			{
				ToolStripItem toolStripItem = m_MainToolbars.GenerateToolStripItem(action2.Identity);
				Action action = new Action(action2.Identity, isCustom: false);
				action.DisplayStyle = toolStripItem.DisplayStyle;
				action.TextImageRelation = toolStripItem.TextImageRelation;
				if (!itemGroup.Actions.ContainsKey(action.Identity))
				{
					RadTreeNode radTreeNode2 = new RadTreeNode(action2.Name);
					if (action2 is LVFormCommand)
					{
						radTreeNode2.Text = action2.Name;
					}
					radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Action);
					radTreeNode2.Tag = new VisualObject(toolStripItem, action);
					if (targetIndex >= 0)
					{
						ts.Items.Insert(targetIndex, toolStripItem);
						targetIndex++;
					}
					else
					{
						ts.Items.Add(toolStripItem);
					}
					radTreeNode.Nodes.Add(radTreeNode2);
					itemGroup.Actions.Add(action.Identity, action);
					action.Index = 0;
					action.VisualObject = toolStripItem;
				}
			}
			FixIndexes(parentNode);
		}
	}

	private void AddGroupAsUIGroupInCommandGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddGroupAsUIGroupInTab(e);
		}
		else
		{
			AddGroupAsUIGroupInToolStrip(e);
		}
	}

	private void AddGroupAsUIGroupInTab(RadTreeViewDragCancelEventArgs e)
	{
		RadTreeNode targetNode = e.TargetNode;
		RibbonTab ribbonTab = (RibbonTab)((VisualObject)e.TargetNode.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		ItemGroup itemGroup = new ItemGroup();
		RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
		RadTreeNode radTreeNode = new RadTreeNode();
		VisualObject tag = new VisualObject(radRibbonBarGroup, itemGroup);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			itemGroup.Text = lVCommandCategory.Name;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			itemGroup.Text = lVCommandGroup.Name;
		}
		radRibbonBarGroup.Text = itemGroup.Text;
		itemGroup.VisualObject = radRibbonBarGroup;
		itemGroup.Name = GetNextName("ItemGroup");
		radTreeNode.Tag = tag;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		ribbonTab.Items.Add(radRibbonBarGroup);
		itemGroup.Index = 0;
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		targetNode.Nodes.Add(radTreeNode);
		FixIndexes(ToolsTree.Nodes);
		if (lVCommandGroup != null)
		{
			InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarGroup.Items, itemGroup, radTreeNode);
		}
		else if (lVCommandCategory != null)
		{
			InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarGroup.Items, itemGroup, radTreeNode);
		}
	}

	private void AddGroupAsUIGroupInToolStrip(RadTreeViewDragCancelEventArgs e)
	{
		RadTreeNode targetNode = e.TargetNode;
		ToolStrip toolStrip = (ToolStrip)((VisualObject)e.TargetNode.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		ItemGroup itemGroup = new ItemGroup();
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		RadTreeNode radTreeNode = new RadTreeNode();
		VisualObject tag = new VisualObject(toolStripSeparator, itemGroup);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			itemGroup.Text = lVCommandCategory.Name;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			itemGroup.Text = lVCommandGroup.Name;
		}
		toolStripSeparator.Text = itemGroup.Text;
		itemGroup.VisualObject = toolStripSeparator;
		itemGroup.Name = GetNextName("ItemGroup");
		radTreeNode.Tag = tag;
		radTreeNode.Name = itemGroup.Name;
		radTreeNode.Text = itemGroup.Text;
		radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Group);
		toolStrip.Items.Add(toolStripSeparator);
		itemGroup.Index = 0;
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		targetNode.Nodes.Add(radTreeNode);
		FixIndexes(ToolsTree.Nodes);
		if (lVCommandGroup != null)
		{
			InsertActionGroupsInToolStrip(lVCommandGroup, toolStrip, itemGroup, radTreeNode, -1, -1);
		}
		else if (lVCommandCategory != null)
		{
			InsertGroupsInToolStrip(lVCommandCategory, toolStrip, itemGroup, radTreeNode, -1, -1);
		}
	}

	private void InsertActionGroupsInRibbonGroup(LVCommandGroup cGroup, RadItemOwnerCollection ribbonGroupItems, ItemGroup itemGroup, RadTreeNode parentNode, int targetIndex = -1)
	{
		foreach (LVActionGroup actionGroup in cGroup.ActionGroups)
		{
			InsertActionGroupInRibbonGroup(actionGroup, ribbonGroupItems, itemGroup, parentNode, targetIndex);
		}
	}

	private void InsertActionGroupsInToolStrip(LVCommandGroup cGroup, ToolStrip toolstrip, ItemGroup itemGroup, RadTreeNode parentNode, int nodeIndex, int targetIndex)
	{
		foreach (LVActionGroup actionGroup in cGroup.ActionGroups)
		{
			InsertActionGroupInToolStrip(actionGroup, toolstrip, itemGroup, parentNode, nodeIndex, targetIndex);
		}
	}

	private void InsertGroupsInRibbonGroup(LVCommandCategory cCategory, RadItemOwnerCollection ribbonGroupItems, ItemGroup itemGroup, RadTreeNode parentNode, int targetIndex = -1)
	{
		foreach (LVCommandGroup group in cCategory.Groups)
		{
			InsertActionGroupsInRibbonGroup(group, ribbonGroupItems, itemGroup, parentNode, targetIndex);
		}
	}

	private void InsertGroupsInToolStrip(LVCommandCategory cCategory, ToolStrip toolstrip, ItemGroup itemGroup, RadTreeNode parentNode, int nodeIndex, int targetIndex)
	{
		foreach (LVCommandGroup group in cCategory.Groups)
		{
			InsertActionGroupsInToolStrip(group, toolstrip, itemGroup, parentNode, nodeIndex, targetIndex);
		}
	}

	private void InsertGroupAsUIGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertGroupAsUIGroupRibbon(e);
		}
		else
		{
			InsertGroupAsUIGroupToolStrip(e);
		}
	}

	private void InsertGroupAsUIGroupRibbon(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		RibbonTab ribbonTab = (RibbonTab)((VisualObject)e.TargetNode.Parent.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		RadTreeNode radTreeNode = e.TargetNode.Parent;
		RadTreeNode radTreeNode2 = new RadTreeNode();
		RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
		ItemGroup itemGroup = new ItemGroup();
		VisualObject tag = new VisualObject(radRibbonBarGroup, itemGroup);
		radTreeNode2.Tag = tag;
		itemGroup.VisualObject = radRibbonBarGroup;
		itemGroup.Name = GetNextName("ItemGroup");
		radRibbonBarGroup.Name = itemGroup.Name;
		radTreeNode2.Name = itemGroup.Name;
		radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Group);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			radRibbonBarGroup.Text = lVCommandCategory.Name;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			radRibbonBarGroup.Text = lVCommandGroup.Name;
		}
		itemGroup.Text = radRibbonBarGroup.Text;
		radTreeNode2.Text = radRibbonBarGroup.Text;
		num = e.TargetNode.Index;
		if (e.DropPosition == DropPosition.AfterNode)
		{
			num = checked(num + 1);
		}
		ribbonTab.Items.Insert(num, radRibbonBarGroup);
		commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
		radTreeNode.Nodes.Insert(num, radTreeNode2);
		FixIndexes(radTreeNode.Nodes);
		if (lVCommandGroup != null)
		{
			InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarGroup.Items, itemGroup, radTreeNode2);
		}
		else if (lVCommandCategory != null)
		{
			InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarGroup.Items, itemGroup, radTreeNode2);
		}
	}

	private void InsertGroupAsUIGroupToolStrip(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		int num2 = -1;
		ToolStrip toolStrip = (ToolStrip)((VisualObject)e.TargetNode.Parent.Tag).VisualObject;
		CommandGroup commandGroup = (CommandGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		RadTreeNode radTreeNode = e.TargetNode.Parent;
		RadTreeNode radTreeNode2 = new RadTreeNode();
		ToolStripSeparator toolStripSeparator = new ToolStripSeparator();
		ItemGroup itemGroup = new ItemGroup();
		VisualObject tag = new VisualObject(toolStripSeparator, itemGroup);
		radTreeNode2.Tag = tag;
		itemGroup.VisualObject = toolStripSeparator;
		itemGroup.Name = GetNextName("ItemGroup");
		toolStripSeparator.Name = itemGroup.Name;
		radTreeNode2.Name = itemGroup.Name;
		radTreeNode2.ImageKey = GetImageKey(ObjectTypeImage.Group);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
			toolStripSeparator.Text = lVCommandCategory.Name;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
			toolStripSeparator.Text = lVCommandGroup.Name;
		}
		itemGroup.Text = toolStripSeparator.Text;
		radTreeNode2.Text = toolStripSeparator.Text;
		num = toolStrip.Items.IndexOf((ToolStripItem)((VisualObject)e.TargetNode.Tag).VisualObject);
		num2 = e.TargetNode.Index;
		checked
		{
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num++;
			}
			toolStrip.Items.Insert(num, toolStripSeparator);
			commandGroup.ItemGroups.Add(itemGroup.Name, itemGroup);
			radTreeNode.Nodes.Insert(num2, radTreeNode2);
			FixIndexes(radTreeNode.Nodes);
			num++;
			if (lVCommandGroup != null)
			{
				InsertActionGroupsInToolStrip(lVCommandGroup, toolStrip, itemGroup, radTreeNode2, -1, num);
			}
			else if (lVCommandCategory != null)
			{
				InsertGroupsInToolStrip(lVCommandCategory, toolStrip, itemGroup, radTreeNode2, -1, num);
			}
		}
	}

	private void InsertGroupAsBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertGroupAsRibbonBtnGroup(e);
		}
		else
		{
			InsertGroupAsToolStripBtnGroup(e);
		}
	}

	private void InsertGroupAsRibbonBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		RadRibbonBarGroup radRibbonBarGroup = ((VisualObject)e.TargetNode.Parent.Tag).VisualObject as RadRibbonBarGroup;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = default;
		if (radRibbonBarGroup == null)
		{
			radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject;
		}
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		RadTreeNode parentNode = e.TargetNode.Parent;
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		num = e.TargetNode.Index;
		if (e.DropPosition == DropPosition.AfterNode)
		{
			num = checked(num + 1);
		}
		if (lVCommandGroup != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarGroup.Items, itemGroup, parentNode, num);
			}
			else
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarButtonGroup.Items, itemGroup, parentNode, num);
			}
		}
		else if (lVCommandCategory != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarGroup.Items, itemGroup, parentNode, num);
			}
			else
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarButtonGroup.Items, itemGroup, parentNode, num);
			}
		}
	}

	private void InsertGroupAsToolStripBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		int num2 = -1;
		ToolStripSeparator value = ((VisualObject)e.TargetNode.Tag).VisualObject as ToolStripSeparator;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		ToolStrip toolStrip = FindToolStrip(e.TargetNode.Parent);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		num2 = e.TargetNode.Index;
		checked
		{
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num2++;
			}
			num = toolStrip.Items.IndexOf(value);
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num = FindLastIndexOfGroup(toolStrip, itemGroup) + 1;
			}
			if (lVCommandGroup != null)
			{
				InsertActionGroupsInToolStrip(lVCommandGroup, toolStrip, itemGroup2, e.TargetNode.Parent, num2, num);
			}
			else if (lVCommandCategory != null)
			{
				InsertGroupsInToolStrip(lVCommandCategory, toolStrip, itemGroup2, e.TargetNode.Parent, num2, num);
			}
		}
	}

	private void AddGroupAsBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddGroupAsBtnGroupRibbon(e);
		}
		else
		{
			AddGroupAsBtnGroupToolStrip(e);
		}
	}

	private void AddGroupAsBtnGroupRibbon(RadTreeViewDragCancelEventArgs e)
	{
		RadRibbonBarGroup radRibbonBarGroup = ((VisualObject)e.TargetNode.Tag).VisualObject as RadRibbonBarGroup;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = default;
		if (radRibbonBarGroup == null)
		{
			radRibbonBarButtonGroup = ((VisualObject)e.TargetNode.Tag).VisualObject as RadRibbonBarButtonGroup;
		}
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		RadTreeNode targetNode = e.TargetNode;
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		if (lVCommandGroup != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarGroup.Items, itemGroup, targetNode);
			}
			else
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarButtonGroup.Items, itemGroup, targetNode);
			}
		}
		else if (lVCommandCategory != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarGroup.Items, itemGroup, targetNode);
			}
			else
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarButtonGroup.Items, itemGroup, targetNode);
			}
		}
		FixIndexes(targetNode);
	}

	private void AddGroupAsBtnGroupToolStrip(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		ToolStripSeparator toolStripSeparator = ((VisualObject)e.TargetNode.Tag).VisualObject as ToolStripSeparator;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		RadTreeNode targetNode = e.TargetNode;
		ToolStrip toolstrip = FindToolStrip(targetNode);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		num = checked(FindLastIndexOfGroup(toolstrip, itemGroup) + 1);
		if (lVCommandGroup != null)
		{
			InsertActionGroupsInToolStrip(lVCommandGroup, toolstrip, itemGroup, targetNode, -1, num);
		}
		else if (lVCommandCategory != null)
		{
			InsertGroupsInToolStrip(lVCommandCategory, toolstrip, itemGroup, targetNode, -1, num);
		}
		FixIndexes(targetNode);
	}

	private void InsertGroupNextToItem(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertGroupNextToRibbonItem(e);
		}
		else
		{
			InsertGroupNextToToolStripItem(e);
		}
	}

	private void InsertGroupNextToRibbonItem(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		RadRibbonBarGroup radRibbonBarGroup = ((VisualObject)e.TargetNode.Parent.Tag).VisualObject as RadRibbonBarGroup;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = default;
		if (radRibbonBarGroup == null)
		{
			radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject;
		}
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		RadTreeNode parentNode = e.TargetNode.Parent;
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		num = e.TargetNode.Index;
		if (e.DropPosition == DropPosition.AfterNode)
		{
			num = checked(num + 1);
		}
		if (lVCommandGroup != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarGroup.Items, itemGroup, parentNode, num);
			}
			else
			{
				InsertActionGroupsInRibbonGroup(lVCommandGroup, radRibbonBarButtonGroup.Items, itemGroup, parentNode, num);
			}
		}
		else if (lVCommandCategory != null)
		{
			if (radRibbonBarGroup != null)
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarGroup.Items, itemGroup, parentNode, num);
			}
			else
			{
				InsertGroupsInRibbonGroup(lVCommandCategory, radRibbonBarButtonGroup.Items, itemGroup, parentNode, num);
			}
		}
	}

	private void InsertGroupNextToToolStripItem(RadTreeViewDragCancelEventArgs e)
	{
		int num = -1;
		int num2 = -1;
		ToolStripItem value = ((VisualObject)e.TargetNode.Tag).VisualObject as ToolStripItem;
		ItemGroup itemGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		RadTreeNode radTreeNode = e.TargetNode.Parent;
		ToolStrip toolStrip = FindToolStrip(e.TargetNode);
		LVCommandCategory lVCommandCategory = default;
		LVCommandGroup lVCommandGroup = default;
		if (e.Node.Tag is LVCommandCategory)
		{
			lVCommandCategory = (LVCommandCategory)e.Node.Tag;
		}
		else
		{
			if (!(e.Node.Tag is LVCommandGroup))
			{
				if (e.Node.Tag is LVActionGroup)
				{
					e.Cancel = true;
				}
				else
				{
					e.Cancel = true;
				}
				return;
			}
			lVCommandGroup = (LVCommandGroup)e.Node.Tag;
		}
		num2 = e.TargetNode.Index;
		checked
		{
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num2++;
			}
			num = toolStrip.Items.IndexOf(value);
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num++;
			}
			if (lVCommandGroup != null)
			{
				InsertActionGroupsInToolStrip(lVCommandGroup, toolStrip, itemGroup, e.TargetNode.Parent, num2, num);
			}
			else if (lVCommandCategory != null)
			{
				InsertGroupsInToolStrip(lVCommandCategory, toolStrip, itemGroup, e.TargetNode.Parent, num2, num);
			}
		}
	}

	private void InsertItemInGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertItemInRibbonGroup(e);
		}
		else
		{
			InsertItemInToolStripGroup(e);
		}
	}

	private void InsertItemInRibbonGroup(RadTreeViewDragCancelEventArgs e)
	{
		int num = e.TargetNode.Index;
		if (e.DropPosition == DropPosition.AfterNode)
		{
			num = checked(num + 1);
		}
		RadItemOwnerCollection items;
		ItemGroup iGroup;
		if (((VisualObject)e.TargetNode.Parent.Tag).VisualObject is RadRibbonBarGroup)
		{
			items = ((RadRibbonBarGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject).Items;
			iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		}
		else
		{
			if (!(((VisualObject)e.TargetNode.Parent.Tag).VisualObject is RadRibbonBarButtonGroup))
			{
				e.Cancel = true;
				return;
			}
			items = ((RadRibbonBarButtonGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject).Items;
			iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		}
		AddRibbonItem(items, iGroup, e.TargetNode.Parent, e.Node, num);
	}

	private void InsertItemInToolStripGroup(RadTreeViewDragCancelEventArgs e)
	{
		ToolStrip toolStrip = FindToolStrip(e.TargetNode);
		int num = toolStrip.Items.IndexOf((ToolStripItem)((VisualObject)e.TargetNode.Tag).VisualObject);
		int num2 = e.TargetNode.Index;
		checked
		{
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num++;
				num2++;
			}
			ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
			AddToolStripItem(toolStrip, iGroup, e.TargetNode.Parent, e.Node, num2, num);
		}
	}

	private void AddItemInGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddItemInRibbonGroup(e);
		}
		else
		{
			AddItemInToolStripGroup(e);
		}
	}

	private void AddItemInRibbonGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (((VisualObject)e.TargetNode.Tag).VisualObject is RadRibbonBarGroup)
		{
			RadItemOwnerCollection items = ((RadRibbonBarGroup)((VisualObject)e.TargetNode.Tag).VisualObject).Items;
			ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
			AddRibbonItem(items, iGroup, e.TargetNode, e.Node);
		}
		else
		{
			e.Cancel = true;
		}
	}

	private void AddItemInToolStripGroup(RadTreeViewDragCancelEventArgs e)
	{
		ToolStrip ts = FindToolStrip(e.TargetNode);
		ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		AddToolStripItem(ts, iGroup, e.TargetNode, e.Node, -1, -1);
	}

	private void InsertItemInBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			InsertItemInRibbonBtnGroup(e);
		}
		else
		{
			InsertItemInToolStripBtnGroup(e);
		}
	}

	private void InsertItemInRibbonBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		int num = e.TargetNode.Index;
		if (e.DropPosition == DropPosition.AfterNode)
		{
			num = checked(num + 1);
		}
		RadItemOwnerCollection items;
		ItemGroup iGroup;
		if (((VisualObject)e.TargetNode.Parent.Tag).VisualObject is RadRibbonBarButtonGroup)
		{
			items = ((RadRibbonBarButtonGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject).Items;
			iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		}
		else
		{
			if (!(((VisualObject)e.TargetNode.Parent.Tag).VisualObject is RadRibbonBarGroup))
			{
				e.Cancel = true;
				return;
			}
			items = ((RadRibbonBarGroup)((VisualObject)e.TargetNode.Parent.Tag).VisualObject).Items;
			iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
		}
		AddRibbonItem(items, iGroup, e.TargetNode.Parent, e.Node, num);
	}

	private void InsertItemInToolStripBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		ToolStrip toolStrip = FindToolStrip(e.TargetNode);
		int num = toolStrip.Items.IndexOf((ToolStripItem)((VisualObject)e.TargetNode.Tag).VisualObject);
		int num2 = e.TargetNode.Index;
		checked
		{
			if (e.DropPosition == DropPosition.AfterNode)
			{
				num++;
				num2++;
			}
			ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Parent.Tag).SaveObject;
			AddToolStripItem(toolStrip, iGroup, e.TargetNode.Parent, e.Node, num2, num);
		}
	}

	private void AddItemInBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddItemInRibbonBtnGroup(e);
		}
		else
		{
			AddItemInToolStripBtnGroup(e);
		}
	}

	private void AddItemInRibbonBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		if (((VisualObject)e.TargetNode.Tag).VisualObject is RadRibbonBarButtonGroup)
		{
			RadItemOwnerCollection items = ((RadRibbonBarButtonGroup)((VisualObject)e.TargetNode.Tag).VisualObject).Items;
			ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
			AddRibbonItem(items, iGroup, e.TargetNode, e.Node);
		}
		else
		{
			e.Cancel = true;
		}
	}

	private void AddItemInToolStripBtnGroup(RadTreeViewDragCancelEventArgs e)
	{
		ToolStrip ts = FindToolStrip(e.TargetNode);
		ItemGroup iGroup = (ItemGroup)((VisualObject)e.TargetNode.Tag).SaveObject;
		AddToolStripItem(ts, iGroup, e.TargetNode, e.Node, -1, -1);
	}

	private void AddRibbonItem(RadItemOwnerCollection addToItems, ItemGroup iGroup, RadTreeNode parentNode, RadTreeNode itemNode, int targetIndex = -1)
	{
		Action action;
		RadItem radItem;
		if (itemNode.Tag is Action)
		{
			action = (Action)itemNode.Tag;
			if (action.IsCustomAction)
			{
				RadButtonElement radButtonElement = new RadButtonElement();
				radItem = radButtonElement;
				action = m_ToolItemsLayout.CustomActions[action.Identity].Copy();
				if (action.Images != null && action.Images.Length > 1)
				{
					if (action.BigIcon)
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
				SetDisplayToRadItem(radButtonElement, (DisplayStyle)action.DisplayStyle, action.TextImageRelation);
				radButtonElement.Click += m_CustomActionHandler;
				radItem = radButtonElement;
			}
			else
			{
				radItem = m_MainToolbars.GenerateRibbonItem(action.Identity);
			}
		}
		else
		{
			ICommand command = (ICommand)itemNode.Tag;
			radItem = m_MainToolbars.GenerateRibbonItem(command.Identity);
			action = new Action(command.Identity, isCustom: false);
			RadItem item = radItem;
			Action action2;
			ToolStripItemDisplayStyle displayStyle = (action2 = action).DisplayStyle;
			Action action3;
			TextImageRelation textImageRelation = (action3 = action).TextImageRelation;
			GetDisplayStyleFromRadItem(item, ref displayStyle, ref textImageRelation);
			action3.TextImageRelation = textImageRelation;
			action2.DisplayStyle = displayStyle;
		}
		if (!iGroup.Actions.ContainsKey(action.Identity))
		{
			RadTreeNode radTreeNode = new RadTreeNode(itemNode.Text);
			radTreeNode.Tag = new VisualObject(radItem, action);
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Action);
			if (targetIndex >= 0)
			{
				addToItems.Insert(targetIndex, radItem);
				parentNode.Nodes.Insert(targetIndex, radTreeNode);
			}
			else
			{
				addToItems.Add(radItem);
				parentNode.Nodes.Add(radTreeNode);
			}
			iGroup.Actions.Add(action.Identity, action);
			action.Index = targetIndex;
			action.VisualObject = radItem;
			FixIndexes(parentNode);
		}
	}

	private void GetDisplayStyleFromRadItem(RadItem item, ref ToolStripItemDisplayStyle displayStyle, ref TextImageRelation textImageRelation)
	{
		if (item is RadButtonElement)
		{
			displayStyle = (ToolStripItemDisplayStyle)((RadButtonElement)item).DisplayStyle;
			textImageRelation = ((RadButtonElement)item).TextImageRelation;
		}
		else if (item is RadSplitButtonElement)
		{
			displayStyle = (ToolStripItemDisplayStyle)((RadSplitButtonElement)item).DisplayStyle;
			textImageRelation = ((RadSplitButtonElement)item).TextImageRelation;
		}
		else if (item is RadLabelElement)
		{
			displayStyle = ToolStripItemDisplayStyle.ImageAndText;
			textImageRelation = ((RadLabelElement)item).TextImageRelation;
		}
		else if (item is RadToggleButtonElement)
		{
			displayStyle = (ToolStripItemDisplayStyle)((RadToggleButtonElement)item).DisplayStyle;
			textImageRelation = ((RadToggleButtonElement)item).TextImageRelation;
		}
	}

	private bool GetShowImageFromRadItem(RadItem item)
	{
		DisplayStyle displayStyle = default;
		if (item is RadButtonElement)
		{
			displayStyle = ((RadButtonElement)item).DisplayStyle;
		}
		else if (item is RadSplitButtonElement)
		{
			displayStyle = ((RadSplitButtonElement)item).DisplayStyle;
		}
		else if (item is RadLabelElement)
		{
			displayStyle = DisplayStyle.ImageAndText;
		}
		else if (item is RadToggleButtonElement)
		{
			displayStyle = ((RadToggleButtonElement)item).DisplayStyle;
		}
		return (displayStyle == DisplayStyle.Image) | (displayStyle == DisplayStyle.ImageAndText);
	}

	private bool GetShowTextFromRadItem(RadItem item)
	{
		DisplayStyle displayStyle = default;
		if (item is RadButtonElement)
		{
			displayStyle = ((RadButtonElement)item).DisplayStyle;
		}
		else if (item is RadSplitButtonElement)
		{
			displayStyle = ((RadSplitButtonElement)item).DisplayStyle;
		}
		else if (item is RadLabelElement)
		{
			displayStyle = DisplayStyle.ImageAndText;
		}
		else if (item is RadToggleButtonElement)
		{
			displayStyle = ((RadToggleButtonElement)item).DisplayStyle;
		}
		return (displayStyle == DisplayStyle.Text) | (displayStyle == DisplayStyle.ImageAndText);
	}

	private void SetDisplayToRadItem(RadItem item, DisplayStyle displayStyle, TextImageRelation textImageRelation)
	{
		if (item is RadButtonElement)
		{
			((RadButtonElement)item).DisplayStyle = displayStyle;
			((RadButtonElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadSplitButtonElement)
		{
			((RadSplitButtonElement)item).DisplayStyle = displayStyle;
			((RadSplitButtonElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadLabelElement)
		{
			((RadLabelElement)item).TextImageRelation = textImageRelation;
		}
		else if (item is RadToggleButtonElement)
		{
			((RadToggleButtonElement)item).DisplayStyle = displayStyle;
			((RadToggleButtonElement)item).TextImageRelation = textImageRelation;
		}
	}

	private void AddToolStripItem(ToolStrip ts, ItemGroup iGroup, RadTreeNode targetNode, RadTreeNode itemNode, int nodeIndex, int targetIndex)
	{
		Action action;
		ToolStripItem toolStripItem;
		if (itemNode.Tag is Action)
		{
			action = (Action)itemNode.Tag;
			if (action.IsCustomAction)
			{
				ToolStripButton toolStripButton = new ToolStripButton();
				toolStripItem = toolStripButton;
				action = m_ToolItemsLayout.CustomActions[action.Identity].Copy();
				if (action.Images != null && action.Images.Length > 1)
				{
					if (action.BigIcon)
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
				toolStripButton.Text = action.Name;
				toolStripButton.ToolTipText = action.Command;
				toolStripButton.Tag = action;
				toolStripButton.DisplayStyle = action.DisplayStyle;
				toolStripButton.TextImageRelation = action.TextImageRelation;
				toolStripButton.Click += m_CustomActionHandler;
			}
			else
			{
				toolStripItem = m_MainToolbars.GenerateToolStripItem(action.Identity);
			}
		}
		else
		{
			ICommand command = (ICommand)itemNode.Tag;
			toolStripItem = m_MainToolbars.GenerateToolStripItem(command.Identity);
			action = new Action(command.Identity, isCustom: false);
			action.DisplayStyle = toolStripItem.DisplayStyle;
			action.TextImageRelation = toolStripItem.TextImageRelation;
		}
		if (!iGroup.Actions.ContainsKey(action.Identity))
		{
			RadTreeNode radTreeNode = new RadTreeNode(itemNode.Text);
			radTreeNode.Tag = new VisualObject(toolStripItem, action);
			radTreeNode.ImageKey = GetImageKey(ObjectTypeImage.Action);
			if (nodeIndex >= 0)
			{
				targetNode.Nodes.Insert(nodeIndex, radTreeNode);
			}
			else
			{
				targetNode.Nodes.Add(radTreeNode);
			}
			if (targetIndex >= 0)
			{
				ts.Items.Insert(targetIndex, toolStripItem);
			}
			else
			{
				ts.Items.Add(toolStripItem);
			}
			iGroup.Actions.Add(action.Identity, action);
			action.Index = targetIndex;
			action.VisualObject = toolStripItem;
			FixIndexes(targetNode);
		}
	}

	private void FixIndexes(RadTreeNodeCollection nodes)
	{
		foreach (RadTreeNode node in nodes)
		{
			VisualObject visualObject = (VisualObject)node.Tag;
			if (visualObject.SaveObject is Action)
			{
				((Action)visualObject.SaveObject).Index = nodes.IndexOf(node);
			}
			else if (visualObject.SaveObject is ItemGroup)
			{
				((ItemGroup)visualObject.SaveObject).Index = nodes.IndexOf(node);
				FixIndexes(node);
			}
			else if (visualObject.SaveObject is CommandGroup)
			{
				((CommandGroup)visualObject.SaveObject).Index = nodes.IndexOf(node);
				FixIndexes(node);
			}
		}
	}

	private void FixIndexes(RadTreeNode parentNode)
	{
		foreach (RadTreeNode node in parentNode.Nodes)
		{
			VisualObject visualObject = (VisualObject)node.Tag;
			if (visualObject.SaveObject is Action)
			{
				((Action)visualObject.SaveObject).Index = parentNode.Nodes.IndexOf(node);
			}
			else if (visualObject.SaveObject is ItemGroup)
			{
				((ItemGroup)visualObject.SaveObject).Index = parentNode.Nodes.IndexOf(node);
				FixIndexes(node);
			}
			else if (visualObject.SaveObject is CommandGroup)
			{
				((CommandGroup)visualObject.SaveObject).Index = parentNode.Nodes.IndexOf(node);
				FixIndexes(node);
			}
		}
	}

	private void ToolsTree_DragOverNode(object sender, RadTreeViewDragCancelEventArgs e)
	{
		switch (e.Node.ImageKey)
		{
		case "tab":
		case "strip":
		{
			string imageKey = e.TargetNode.ImageKey;
			if (Operators.CompareString(imageKey, "tab", TextCompare: false) == 0 || Operators.CompareString(imageKey, "strip", TextCompare: false) == 0)
			{
				if (e.DropPosition == DropPosition.AsChildNode)
				{
					e.Cancel = true;
				}
			}
			else
			{
				e.Cancel = true;
			}
			break;
		}
		case "group":
			switch (e.TargetNode.ImageKey)
			{
			case "tab":
			case "strip":
				if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
				{
					e.Cancel = true;
				}
				break;
			case "group":
				if (e.DropPosition == DropPosition.AsChildNode)
				{
					e.Cancel = true;
				}
				break;
			default:
				e.Cancel = true;
				break;
			}
			break;
		case "btnGroup":
			switch (e.TargetNode.ImageKey)
			{
			case "group":
				if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
				{
					e.Cancel = true;
				}
				break;
			case "btnGroup":
				e.Cancel = false;
				break;
			case "item":
				if (e.DropPosition == DropPosition.AsChildNode)
				{
					e.Cancel = true;
				}
				break;
			case "tab":
			case "strip":
				e.Cancel = true;
				break;
			}
			break;
		case "item":
			switch (e.TargetNode.ImageKey)
			{
			case "group":
				if ((e.DropPosition == DropPosition.AfterNode) | (e.DropPosition == DropPosition.BeforeNode))
				{
					e.Cancel = true;
				}
				break;
			case "btnGroup":
				e.Cancel = false;
				break;
			case "item":
				if (e.DropPosition == DropPosition.AsChildNode)
				{
					e.Cancel = true;
				}
				break;
			case "tab":
			case "strip":
				e.Cancel = true;
				break;
			}
			break;
		}
		HighLightTarget(e.TargetNode, e);
	}

	private void HighLightTarget(RadTreeNode targetNode, RadTreeViewDragCancelEventArgs e)
	{
		if (Customize != CustomizeType.ToolStrip)
		{
			return;
		}
		if (!e.Cancel)
		{
			if (e.TargetNode != null)
			{
				ToolStrip toolStrip = FindToolStrip(e.TargetNode);
				LVCustomRenderer lVCustomRenderer = (LVCustomRenderer)toolStrip.Renderer;
				lVCustomRenderer.HighLightInsertColor = Color.FromArgb(180, Color.Black);
				VisualObject visualObject = (VisualObject)e.TargetNode.Tag;
				switch (e.TargetNode.ImageKey)
				{
				case "item":
				{
					ToolStripItem hightLightInsertItem = (ToolStripItem)visualObject.VisualObject;
					lVCustomRenderer.HightLightInsertItem = hightLightInsertItem;
					if (e.DropPosition == DropPosition.BeforeNode)
					{
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Left;
					}
					else
					{
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Right;
					}
					break;
				}
				case "group":
				{
					ToolStripItem hightLightInsertItem = (ToolStripItem)visualObject.VisualObject;
					if (e.DropPosition == DropPosition.BeforeNode)
					{
						lVCustomRenderer.HightLightInsertItem = hightLightInsertItem;
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Left;
					}
					else
					{
						lVCustomRenderer.HightLightInsertItem = toolStrip.Items[FindLastIndexOfGroup(toolStrip, (ItemGroup)visualObject.SaveObject)];
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Right;
					}
					break;
				}
				case "btnGroup":
					if (e.DropPosition == DropPosition.BeforeNode)
					{
						ToolStripItem hightLightInsertItem = default;
						lVCustomRenderer.HightLightInsertItem = hightLightInsertItem;
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Left;
					}
					else
					{
						lVCustomRenderer.HightLightInsertItem = toolStrip.Items[FindLastIndexOfGroup(toolStrip, (ItemGroup)visualObject.SaveObject)];
						lVCustomRenderer.HighLightInsertDirection = DirectionEnum.Right;
					}
					break;
				}
				toolStrip.Invalidate();
				return;
			}
			ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
			foreach (ToolStripPanel toolStripPanel in toolStripPanels)
			{
				foreach (Control control3 in toolStripPanel.Controls)
				{
					if (control3 is ToolStrip)
					{
						((LVCustomRenderer)((ToolStrip)control3).Renderer).HightLightInsertItem = null;
					}
					control3.Invalidate();
				}
			}
			return;
		}
		ToolStripPanel[] toolStripPanels2 = m_ToolStripPanels;
		foreach (ToolStripPanel toolStripPanel2 in toolStripPanels2)
		{
			foreach (Control control4 in toolStripPanel2.Controls)
			{
				if (control4 is ToolStrip)
				{
					((LVCustomRenderer)((ToolStrip)control4).Renderer).HightLightInsertItem = null;
				}
				control4.Invalidate();
			}
		}
	}

	private void ClearHighLightTarget()
	{
		if (Customize != CustomizeType.ToolStrip)
		{
			return;
		}
		ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
		foreach (ToolStripPanel toolStripPanel in toolStripPanels)
		{
			foreach (Control control in toolStripPanel.Controls)
			{
				if (control is ToolStrip && ((LVCustomRenderer)((ToolStrip)control).Renderer).HightLightInsertItem != null)
				{
					((LVCustomRenderer)((ToolStrip)control).Renderer).HightLightInsertItem = null;
					control.Invalidate();
				}
			}
		}
	}

	private void ToolsTree_DragEnding(object sender, RadTreeViewDragCancelEventArgs e)
	{
		try
		{
			ClearHighLightTarget();
			ToolsTree_DragOverNode(RuntimeHelpers.GetObjectValue(sender), e);
			if (!e.Cancel)
			{
				string imageKey = e.TargetNode.ImageKey;
				switch (e.Node.ImageKey)
				{
				case "tab":
				case "strip":
					if (Operators.CompareString(imageKey, "tab", TextCompare: false) == 0 && ((e.DropPosition == DropPosition.BeforeNode) | (e.DropPosition == DropPosition.AfterNode)))
					{
						MoveTab(e.Node, e.TargetNode, e.DropPosition == DropPosition.BeforeNode);
						FixIndexes(ToolsTree.Nodes);
					}
					break;
				case "group":
					switch (imageKey)
					{
					case "tab":
					case "strip":
						if (e.DropPosition == DropPosition.AsChildNode)
						{
							GroupChangeTab(e.Node.Parent, e.Node, e.TargetNode);
						}
						break;
					case "group":
						if ((e.DropPosition == DropPosition.BeforeNode) | (e.DropPosition == DropPosition.AfterNode))
						{
							MoveGroup(e.Node.Parent, e.TargetNode.Parent, e.Node, e.TargetNode, e.DropPosition == DropPosition.BeforeNode);
						}
						break;
					}
					break;
				case "btnGroup":
					switch (imageKey)
					{
					case "group":
						if (e.DropPosition == DropPosition.AsChildNode)
						{
							BtnGroupChangeGroup(e.Node.Parent, e.Node, e.TargetNode);
						}
						break;
					case "btnGroup":
						MoveBtnGroup(e.Node.Parent, e.TargetNode.Parent, e.Node, e.TargetNode, e.DropPosition);
						break;
					case "item":
						if ((e.DropPosition == DropPosition.BeforeNode) | (e.DropPosition == DropPosition.AfterNode))
						{
							MoveBtnGroup(e.Node.Parent, e.TargetNode.Parent, e.Node, e.TargetNode, e.DropPosition);
						}
						break;
					}
					break;
				case "item":
					switch (e.TargetNode.ImageKey)
					{
					case "group":
						if (e.DropPosition == DropPosition.AsChildNode)
						{
							AddItemToGroup(e.Node, e.Node.Parent, e.TargetNode);
						}
						break;
					case "btnGroup":
						if (e.DropPosition == DropPosition.AsChildNode)
						{
							AddItemToBtnGroup(e.Node, e.Node.Parent, e.TargetNode);
						}
						else
						{
							MoveItem(e.Node.Parent, e.TargetNode.Parent, e.Node, e.TargetNode, e.DropPosition == DropPosition.BeforeNode);
						}
						break;
					case "item":
						if ((e.DropPosition == DropPosition.BeforeNode) | (e.DropPosition == DropPosition.AfterNode))
						{
							MoveItem(e.Node.Parent, e.TargetNode.Parent, e.Node, e.TargetNode, e.DropPosition == DropPosition.BeforeNode);
						}
						break;
					}
					break;
				}
			}
			e.Cancel = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			e.Cancel = true;
			ProjectData.ClearProjectError();
		}
	}

	private void ToolsTree_MouseUp(object sender, MouseEventArgs e)
	{
		ClearHighLightTarget();
	}

	private void MoveTab(RadTreeNode moveNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			RibbonMoveTab(moveNode, targetNode, moveAboveTarget);
		}
		else
		{
			ToolStripMoveToolStrip(moveNode, targetNode, moveAboveTarget);
		}
	}

	private void ToolStripMoveToolStrip(RadTreeNode moveNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		ToolStrip toolStrip = (ToolStrip)visualObject.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		ToolStrip control = (ToolStrip)visualObject2.VisualObject;
		ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
		ToolStripPanel toolStripPanel2 = default;
		foreach (ToolStripPanel toolStripPanel in toolStripPanels)
		{
			if (toolStripPanel.Controls.Contains(toolStrip))
			{
				toolStripPanel2 = toolStripPanel;
				break;
			}
		}
		ToolStripPanel[] toolStripPanels2 = m_ToolStripPanels;
		ToolStripPanel toolStripPanel4 = default;
		foreach (ToolStripPanel toolStripPanel3 in toolStripPanels2)
		{
			if (toolStripPanel3.Controls.Contains(control))
			{
				toolStripPanel4 = toolStripPanel3;
				break;
			}
		}
		toolStripPanel2.Controls.Remove(toolStrip);
		ToolsTree.Nodes.Remove(moveNode);
		int num = toolStripPanel4.Controls.IndexOf(control);
		if (!moveAboveTarget)
		{
			num = checked(num + 1);
		}
		toolStripPanel4.Join(toolStrip);
		ToolsTree.Nodes.Insert(num, moveNode);
		moveNode.Selected = true;
		commandGroup.Index = num;
	}

	private void RibbonMoveTab(RadTreeNode moveNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		RibbonTab ribbonTab = (RibbonTab)visualObject.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		RibbonTab value = (RibbonTab)visualObject2.VisualObject;
		m_RibbonBar.CommandTabs.Remove(ribbonTab);
		ToolsTree.Nodes.Remove(moveNode);
		int num = m_RibbonBar.CommandTabs.IndexOf(value);
		if (!moveAboveTarget)
		{
			num = checked(num + 1);
		}
		m_RibbonBar.CommandTabs.Insert(num, ribbonTab);
		ToolsTree.Nodes.Insert(num, moveNode);
		ribbonTab.IsSelected = true;
		moveNode.Selected = true;
		commandGroup.Index = num;
	}

	private void MoveGroup(RadTreeNode moveNode, RadTreeNode targetNode, RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, bool moveAboveTarget)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			RibbonMoveGroup(moveNode, targetNode, moveGroupNode, targetGroupNode, moveAboveTarget);
		}
		else
		{
			ToolStripMoveGroup(moveNode, targetNode, moveGroupNode, targetGroupNode, moveAboveTarget);
		}
	}

	private void RibbonMoveGroup(RadTreeNode moveNode, RadTreeNode targetNode, RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, bool moveAboveTarget)
	{
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveGroupNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetGroupNode.Tag;
		RibbonTab ribbonTab = (RibbonTab)visualObject.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		RibbonTab ribbonTab2 = (RibbonTab)visualObject2.VisualObject;
		CommandGroup commandGroup2 = (CommandGroup)visualObject2.SaveObject;
		RadRibbonBarGroup value = (RadRibbonBarGroup)visualObject3.VisualObject;
		RadRibbonBarGroup value2 = (RadRibbonBarGroup)visualObject4.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		ribbonTab.Items.Remove(value);
		commandGroup.ItemGroups.Remove(itemGroup.Name);
		moveNode.Nodes.Remove(moveGroupNode);
		int num = ribbonTab2.Items.IndexOf(value2);
		targetNode.Nodes.Insert(num, moveGroupNode);
		if (!moveAboveTarget)
		{
			num = checked(num + 1);
		}
		ribbonTab2.Items.Insert(num, value);
		commandGroup2.ItemGroups.Add(itemGroup.Name, itemGroup);
		itemGroup.Index = num;
		FixIndexes(moveNode);
		FixIndexes(targetNode);
	}

	private void ToolStripMoveGroup(RadTreeNode moveNode, RadTreeNode targetNode, RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, bool moveAboveTarget)
	{
		Dictionary<int, ToolStripItem> dictionary = new Dictionary<int, ToolStripItem>();
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveGroupNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetGroupNode.Tag;
		ToolStrip toolStrip = (ToolStrip)visualObject.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		ToolStrip toolStrip2 = (ToolStrip)visualObject2.VisualObject;
		CommandGroup commandGroup2 = (CommandGroup)visualObject2.SaveObject;
		ToolStripSeparator value = (ToolStripSeparator)visualObject3.VisualObject;
		ToolStripSeparator value2 = (ToolStripSeparator)visualObject4.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject4.SaveObject;
		int num = 0;
		int num2 = toolStrip.Items.IndexOf(value);
		int num3 = FindLastIndexOfGroup(toolStrip, itemGroup);
		checked
		{
			for (int i = num2; i <= num3; i++)
			{
				dictionary.Add(num, toolStrip.Items[i]);
				num++;
			}
			foreach (ToolStripItem value3 in dictionary.Values)
			{
				toolStrip.Items.Remove(value3);
			}
			commandGroup.ItemGroups.Remove(itemGroup.Name);
			moveNode.Nodes.Remove(moveGroupNode);
			int num4 = toolStrip2.Items.IndexOf(value2);
			if (!moveAboveTarget)
			{
				num4 = FindLastIndexOfGroup(toolStrip2, itemGroup2) + 1;
			}
			int num5 = targetGroupNode.Index;
			if (!moveAboveTarget)
			{
				num5++;
			}
			targetNode.Nodes.Insert(num5, moveGroupNode);
			foreach (int key in dictionary.Keys)
			{
				toolStrip2.Items.Insert(num4 + key, dictionary[key]);
			}
			commandGroup2.ItemGroups.Add(itemGroup.Name, itemGroup);
			itemGroup.Index = num4;
			FixIndexes(moveNode);
			FixIndexes(targetNode);
		}
	}

	private void GroupChangeTab(RadTreeNode moveNode, RadTreeNode moveGroupNode, RadTreeNode targetNode)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			RibbonGroupChangeTab(moveNode, moveGroupNode, targetNode);
		}
		else
		{
			ToolStripGroupChangeToolStrip(moveNode, moveGroupNode, targetNode);
		}
	}

	private void RibbonGroupChangeTab(RadTreeNode moveNode, RadTreeNode moveGroupNode, RadTreeNode targetNode)
	{
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveGroupNode.Tag;
		RibbonTab ribbonTab = (RibbonTab)visualObject.VisualObject;
		RibbonTab ribbonTab2 = (RibbonTab)visualObject2.VisualObject;
		RadRibbonBarGroup value = (RadRibbonBarGroup)visualObject3.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		CommandGroup commandGroup2 = (CommandGroup)visualObject2.SaveObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		ribbonTab.Items.Remove(value);
		moveNode.Nodes.Remove(moveGroupNode);
		commandGroup.ItemGroups.Remove(itemGroup.Name);
		ribbonTab2.Items.Add(value);
		targetNode.Nodes.Add(moveGroupNode);
		commandGroup2.ItemGroups.Add(itemGroup.Name, itemGroup);
		FixIndexes(moveNode);
		FixIndexes(targetNode);
	}

	private void ToolStripGroupChangeToolStrip(RadTreeNode moveNode, RadTreeNode moveGroupNode, RadTreeNode targetNode)
	{
		Dictionary<int, ToolStripItem> dictionary = new Dictionary<int, ToolStripItem>();
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveGroupNode.Tag;
		ToolStrip toolStrip = (ToolStrip)visualObject.VisualObject;
		ToolStrip toolStrip2 = (ToolStrip)visualObject2.VisualObject;
		ToolStripSeparator value = (ToolStripSeparator)visualObject3.VisualObject;
		CommandGroup commandGroup = (CommandGroup)visualObject.SaveObject;
		CommandGroup commandGroup2 = (CommandGroup)visualObject2.SaveObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		int num = 0;
		int num2 = toolStrip.Items.IndexOf(value);
		int num3 = FindLastIndexOfGroup(toolStrip, itemGroup);
		checked
		{
			for (int i = num2; i <= num3; i++)
			{
				dictionary.Add(num, toolStrip.Items[i]);
				num++;
			}
			foreach (ToolStripItem value2 in dictionary.Values)
			{
				toolStrip.Items.Remove(value2);
			}
			moveNode.Nodes.Remove(moveGroupNode);
			commandGroup.ItemGroups.Remove(itemGroup.Name);
			foreach (ToolStripItem value3 in dictionary.Values)
			{
				toolStrip2.Items.Add(value3);
			}
			targetNode.Nodes.Add(moveGroupNode);
			commandGroup2.ItemGroups.Add(itemGroup.Name, itemGroup);
			FixIndexes(moveNode);
			FixIndexes(targetNode);
		}
	}

	private void BtnGroupChangeGroup(RadTreeNode moveNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetNode)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			RibbonBtnGroupChangeGroup(moveNode, moveBtnGroupNode, targetNode);
		}
		else
		{
			ToolStripBtnGroupChangeGroup(moveNode, moveBtnGroupNode, targetNode);
		}
	}

	private void RibbonBtnGroupChangeGroup(RadTreeNode moveNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetNode)
	{
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveBtnGroupNode.Tag;
		RadItem radItem = (RadItem)visualObject.VisualObject;
		RadItem radItem2 = (RadItem)visualObject2.VisualObject;
		RadRibbonBarButtonGroup value = (RadRibbonBarButtonGroup)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject2.SaveObject;
		ItemGroup itemGroup3 = (ItemGroup)visualObject3.SaveObject;
		RadItemOwnerCollection items;
		if (!(radItem is RadRibbonBarGroup radRibbonBarGroup))
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup = radItem as RadRibbonBarButtonGroup;
			items = radRibbonBarButtonGroup.Items;
		}
		else
		{
			items = radRibbonBarGroup.Items;
		}
		RadItemOwnerCollection items2;
		if (!(radItem2 is RadRibbonBarGroup radRibbonBarGroup2))
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup = radItem2 as RadRibbonBarButtonGroup;
			items2 = radRibbonBarButtonGroup.Items;
		}
		else
		{
			items2 = radRibbonBarGroup2.Items;
		}
		items.Remove(value);
		moveNode.Nodes.Remove(moveBtnGroupNode);
		itemGroup.ItemGroups.Remove(itemGroup3.Name);
		items2.Add(value);
		targetNode.Nodes.Add(moveBtnGroupNode);
		itemGroup2.ItemGroups.Add(itemGroup3.Name, itemGroup3);
		FixIndexes(moveNode);
		FixIndexes(targetNode);
	}

	private void ToolStripBtnGroupChangeGroup(RadTreeNode moveNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetNode)
	{
		Dictionary<int, ToolStripItem> dictionary = new Dictionary<int, ToolStripItem>();
		VisualObject visualObject = (VisualObject)moveNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveBtnGroupNode.Tag;
		ToolStripSeparator toolStripSeparator = (ToolStripSeparator)visualObject.VisualObject;
		ToolStripSeparator toolStripSeparator2 = (ToolStripSeparator)visualObject2.VisualObject;
		ToolStripSeparator value = (ToolStripSeparator)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject2.SaveObject;
		ItemGroup itemGroup3 = (ItemGroup)visualObject3.SaveObject;
		ToolStrip toolStrip = FindToolStrip(moveNode);
		ToolStrip toolStrip2 = FindToolStrip(targetNode);
		int num = 0;
		int num2 = toolStrip.Items.IndexOf(value);
		int num3 = FindLastIndexOfGroup(toolStrip, itemGroup3);
		checked
		{
			for (int i = num2; i <= num3; i++)
			{
				dictionary.Add(num, toolStrip.Items[i]);
				num++;
			}
			foreach (ToolStripItem value2 in dictionary.Values)
			{
				toolStrip.Items.Remove(value2);
			}
			moveNode.Nodes.Remove(moveBtnGroupNode);
			itemGroup.ItemGroups.Remove(itemGroup3.Name);
			foreach (ToolStripItem value3 in dictionary.Values)
			{
				toolStrip2.Items.Add(value3);
			}
			targetNode.Nodes.Add(moveBtnGroupNode);
			itemGroup2.ItemGroups.Add(itemGroup3.Name, itemGroup3);
			FixIndexes(moveNode);
			FixIndexes(targetNode);
		}
	}

	private void MoveBtnGroup(RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetBtnGroupNode, DropPosition direction)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			RibbonMoveBtnGroup(moveGroupNode, targetGroupNode, moveBtnGroupNode, targetBtnGroupNode, direction);
		}
		else
		{
			ToolStripMoveBtnGroup(moveGroupNode, targetGroupNode, moveBtnGroupNode, targetBtnGroupNode, direction);
		}
	}

	private void RibbonMoveBtnGroup(RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetBtnGroupNode, DropPosition direction)
	{
		VisualObject visualObject = (VisualObject)moveGroupNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetGroupNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveBtnGroupNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetBtnGroupNode.Tag;
		RadItem radItem = (RadItem)visualObject.VisualObject;
		RadItem radItem2 = (RadItem)visualObject2.VisualObject;
		RadRibbonBarButtonGroup value = (RadRibbonBarButtonGroup)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject2.SaveObject;
		ItemGroup itemGroup3 = (ItemGroup)visualObject3.SaveObject;
		RadItemOwnerCollection items;
		if (!(radItem is RadRibbonBarGroup radRibbonBarGroup))
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup = radItem as RadRibbonBarButtonGroup;
			items = radRibbonBarButtonGroup.Items;
		}
		else
		{
			items = radRibbonBarGroup.Items;
		}
		if ((direction == DropPosition.AfterNode) | (direction == DropPosition.BeforeNode))
		{
			RadItem value2 = (RadItem)visualObject4.VisualObject;
			RadItemOwnerCollection items2;
			if (!(radItem2 is RadRibbonBarGroup radRibbonBarGroup2))
			{
				RadRibbonBarButtonGroup radRibbonBarButtonGroup = radItem2 as RadRibbonBarButtonGroup;
				items2 = radRibbonBarButtonGroup.Items;
			}
			else
			{
				items2 = radRibbonBarGroup2.Items;
			}
			items.Remove(value);
			moveGroupNode.Nodes.Remove(moveBtnGroupNode);
			itemGroup.ItemGroups.Remove(itemGroup3.Name);
			int num = items2.IndexOf(value2);
			if (direction == DropPosition.AfterNode)
			{
				num = checked(num + 1);
			}
			items2.Insert(num, value);
			targetGroupNode.Nodes.Insert(num, moveBtnGroupNode);
			itemGroup2.ItemGroups.Add(itemGroup3.Name, itemGroup3);
		}
		else
		{
			RadRibbonBarButtonGroup radRibbonBarButtonGroup2 = (RadRibbonBarButtonGroup)visualObject4.VisualObject;
			ItemGroup itemGroup4 = (ItemGroup)visualObject4.SaveObject;
			items.Remove(value);
			moveGroupNode.Nodes.Remove(moveBtnGroupNode);
			itemGroup.ItemGroups.Remove(itemGroup3.Name);
			radRibbonBarButtonGroup2.Items.Add(value);
			targetBtnGroupNode.Nodes.Add(moveBtnGroupNode);
			itemGroup4.ItemGroups.Add(itemGroup3.Name, itemGroup3);
		}
		FixIndexes(moveGroupNode);
		FixIndexes(targetGroupNode);
	}

	private void ToolStripMoveBtnGroup(RadTreeNode moveGroupNode, RadTreeNode targetGroupNode, RadTreeNode moveBtnGroupNode, RadTreeNode targetBtnGroupNode, DropPosition direction)
	{
		Dictionary<int, ToolStripItem> dictionary = new Dictionary<int, ToolStripItem>();
		VisualObject visualObject = (VisualObject)moveGroupNode.Tag;
		VisualObject visualObject2 = (VisualObject)targetGroupNode.Tag;
		VisualObject visualObject3 = (VisualObject)moveBtnGroupNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetBtnGroupNode.Tag;
		ToolStripSeparator toolStripSeparator = (ToolStripSeparator)visualObject.VisualObject;
		ToolStripSeparator toolStripSeparator2 = (ToolStripSeparator)visualObject2.VisualObject;
		ToolStripSeparator value = (ToolStripSeparator)visualObject3.VisualObject;
		ToolStripSeparator toolStripSeparator3 = visualObject4.VisualObject as ToolStripSeparator;
		ToolStripItem toolStripItem = default;
		if (toolStripSeparator3 == null)
		{
			toolStripItem = visualObject4.VisualObject as ToolStripItem;
		}
		ItemGroup itemGroup = (ItemGroup)visualObject.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject2.SaveObject;
		ItemGroup itemGroup3 = (ItemGroup)visualObject3.SaveObject;
		ItemGroup itemGroup4 = default;
		if (toolStripSeparator3 != null)
		{
			itemGroup4 = (ItemGroup)visualObject4.SaveObject;
		}
		ToolStrip toolStrip = FindToolStrip(moveBtnGroupNode);
		ToolStrip toolStrip2 = FindToolStrip(targetBtnGroupNode);
		int num = 0;
		int num2 = toolStrip.Items.IndexOf(value);
		int num3 = FindLastIndexOfGroup(toolStrip, itemGroup3);
		checked
		{
			for (int i = num2; i <= num3; i++)
			{
				dictionary.Add(num, toolStrip.Items[i]);
				num++;
			}
			if ((direction == DropPosition.AfterNode) | (direction == DropPosition.BeforeNode))
			{
				int num4;
				if (toolStripItem == null)
				{
					num4 = toolStrip2.Items.IndexOf(toolStripSeparator3);
					if (direction != DropPosition.BeforeNode)
					{
						num4 = FindLastIndexOfGroup(toolStrip2, itemGroup4) + 1;
					}
				}
				else
				{
					num4 = toolStrip2.Items.IndexOf(toolStripItem);
					if (direction != DropPosition.BeforeNode)
					{
						num4++;
					}
				}
				int num5 = targetBtnGroupNode.Index;
				if (direction != DropPosition.BeforeNode)
				{
					num5++;
				}
				foreach (ToolStripItem value2 in dictionary.Values)
				{
					toolStrip.Items.Remove(value2);
				}
				moveGroupNode.Nodes.Remove(moveBtnGroupNode);
				itemGroup.ItemGroups.Remove(itemGroup3.Name);
				foreach (int key in dictionary.Keys)
				{
					toolStrip2.Items.Insert(num4 + key, dictionary[key]);
				}
				targetGroupNode.Nodes.Insert(num5, moveBtnGroupNode);
				itemGroup2.ItemGroups.Add(itemGroup3.Name, itemGroup3);
			}
			else
			{
				foreach (ToolStripItem value3 in dictionary.Values)
				{
					toolStrip.Items.Remove(value3);
				}
				moveGroupNode.Nodes.Remove(moveBtnGroupNode);
				itemGroup.ItemGroups.Remove(itemGroup3.Name);
				foreach (ToolStripItem value4 in dictionary.Values)
				{
					toolStrip.Items.Add(value4);
				}
				targetBtnGroupNode.Nodes.Add(moveBtnGroupNode);
				itemGroup4.ItemGroups.Add(itemGroup3.Name, itemGroup3);
			}
			FixIndexes(moveGroupNode);
			FixIndexes(targetGroupNode);
		}
	}

	private void AddItemToGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToGroupNode)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddItemToRibbonGroup(itemNode, parentNode, addToGroupNode);
		}
		else
		{
			AddItemToToolStripGroup(itemNode, parentNode, addToGroupNode);
		}
	}

	private void AddItemToRibbonGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToGroupNode)
	{
		VisualObject visualObject = (VisualObject)parentNode.Tag;
		VisualObject visualObject2 = (VisualObject)itemNode.Tag;
		VisualObject visualObject3 = (VisualObject)addToGroupNode.Tag;
		RadItem value = (RadItem)visualObject2.VisualObject;
		RadItem radItem = (RadItem)visualObject.VisualObject;
		RadRibbonBarGroup radRibbonBarGroup = (RadRibbonBarGroup)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		Action action = (Action)visualObject2.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject.SaveObject;
		if (!itemGroup.Actions.ContainsKey(action.Identity))
		{
			if (radItem is RadRibbonBarGroup radRibbonBarGroup2)
			{
				radRibbonBarGroup2.Items.Remove(value);
			}
			else
			{
				RadRibbonBarButtonGroup radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)radItem;
				radRibbonBarButtonGroup.Items.Remove(value);
			}
			parentNode.Nodes.Remove(itemNode);
			itemGroup2.Actions.Remove(action.Identity);
			radRibbonBarGroup.Items.Add(value);
			itemGroup.Actions.Add(action.Identity, action);
			addToGroupNode.Nodes.Add(itemNode);
			FixIndexes(parentNode);
			FixIndexes(addToGroupNode);
		}
	}

	private void AddItemToToolStripGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToGroupNode)
	{
		ToolStrip toolStrip = FindToolStrip(itemNode);
		ToolStrip toolStrip2 = FindToolStrip(addToGroupNode);
		VisualObject visualObject = (VisualObject)parentNode.Tag;
		VisualObject visualObject2 = (VisualObject)itemNode.Tag;
		VisualObject visualObject3 = (VisualObject)addToGroupNode.Tag;
		ToolStripItem value = (ToolStripItem)visualObject2.VisualObject;
		ToolStripSeparator toolStripSeparator = (ToolStripSeparator)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		Action action = (Action)visualObject2.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject.SaveObject;
		if (!itemGroup.Actions.ContainsKey(action.Identity))
		{
			toolStrip.Items.Remove(value);
			parentNode.Nodes.Remove(itemNode);
			itemGroup2.Actions.Remove(action.Identity);
			int index = checked(FindLastIndexOfGroup(toolStrip2, itemGroup) + 1);
			toolStrip2.Items.Insert(index, value);
			itemGroup.Actions.Add(action.Identity, action);
			addToGroupNode.Nodes.Add(itemNode);
			FixIndexes(parentNode);
			FixIndexes(addToGroupNode);
		}
	}

	private void AddItemToBtnGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToBtnGroupNode)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			AddItemToRibbonBtnGroup(itemNode, parentNode, addToBtnGroupNode);
		}
		else
		{
			AddItemToToolStripBtnGroup(itemNode, parentNode, addToBtnGroupNode);
		}
	}

	private void AddItemToRibbonBtnGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToBtnGroupNode)
	{
		VisualObject visualObject = (VisualObject)itemNode.Tag;
		VisualObject visualObject2 = (VisualObject)parentNode.Tag;
		VisualObject visualObject3 = (VisualObject)addToBtnGroupNode.Tag;
		RadItem value = (RadItem)visualObject.VisualObject;
		RadItem radItem = (RadItem)visualObject2.VisualObject;
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = (RadRibbonBarButtonGroup)visualObject3.VisualObject;
		Action action = (Action)visualObject.SaveObject;
		ItemGroup itemGroup = (ItemGroup)visualObject2.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject3.SaveObject;
		if (!itemGroup2.Actions.ContainsKey(action.Identity))
		{
			if (radItem is RadRibbonBarGroup radRibbonBarGroup)
			{
				radRibbonBarGroup.Items.Remove(value);
			}
			else
			{
				RadRibbonBarButtonGroup radRibbonBarButtonGroup2 = (RadRibbonBarButtonGroup)radItem;
				radRibbonBarButtonGroup2.Items.Remove(value);
			}
			parentNode.Nodes.Remove(itemNode);
			itemGroup.Actions.Remove(action.Identity);
			radRibbonBarButtonGroup.Items.Add(value);
			addToBtnGroupNode.Nodes.Add(itemNode);
			itemGroup2.Actions.Add(action.Identity, action);
			FixIndexes(parentNode);
			FixIndexes(addToBtnGroupNode);
		}
	}

	private void AddItemToToolStripBtnGroup(RadTreeNode itemNode, RadTreeNode parentNode, RadTreeNode addToBtnGroupNode)
	{
		ToolStrip toolStrip = FindToolStrip(itemNode);
		ToolStrip toolStrip2 = FindToolStrip(addToBtnGroupNode);
		VisualObject visualObject = (VisualObject)parentNode.Tag;
		VisualObject visualObject2 = (VisualObject)itemNode.Tag;
		VisualObject visualObject3 = (VisualObject)addToBtnGroupNode.Tag;
		ToolStripItem value = (ToolStripItem)visualObject2.VisualObject;
		ToolStripSeparator toolStripSeparator = (ToolStripSeparator)visualObject3.VisualObject;
		ItemGroup itemGroup = (ItemGroup)visualObject3.SaveObject;
		Action action = (Action)visualObject2.SaveObject;
		ItemGroup itemGroup2 = (ItemGroup)visualObject.SaveObject;
		if (!itemGroup.Actions.ContainsKey(action.Identity))
		{
			toolStrip.Items.Remove(value);
			parentNode.Nodes.Remove(itemNode);
			itemGroup2.Actions.Remove(action.Identity);
			int index = checked(FindLastIndexOfGroup(toolStrip2, itemGroup) + 1);
			toolStrip2.Items.Insert(index, value);
			itemGroup.Actions.Add(action.Identity, action);
			addToBtnGroupNode.Nodes.Add(itemNode);
			FixIndexes(parentNode);
			FixIndexes(addToBtnGroupNode);
		}
	}

	private void MoveItem(RadTreeNode parentItemNode, RadTreeNode parentTargetItemNode, RadTreeNode itemNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		if (Customize == CustomizeType.Ribbon)
		{
			MoveRibbonItem(parentItemNode, parentTargetItemNode, itemNode, targetNode, moveAboveTarget);
		}
		else
		{
			MoveToolStripItem(parentItemNode, parentTargetItemNode, itemNode, targetNode, moveAboveTarget);
		}
	}

	private void MoveRibbonItem(RadTreeNode parentItemNode, RadTreeNode parentTargetItemNode, RadTreeNode itemNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		VisualObject visualObject = (VisualObject)parentItemNode.Tag;
		VisualObject visualObject2 = (VisualObject)parentTargetItemNode.Tag;
		VisualObject visualObject3 = (VisualObject)itemNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetNode.Tag;
		RadItemOwnerCollection radItemOwnerCollection = ((!(visualObject.VisualObject is RadRibbonBarButtonGroup radRibbonBarButtonGroup)) ? ((RadRibbonBarGroup)visualObject.VisualObject).Items : radRibbonBarButtonGroup.Items);
		RadItemOwnerCollection radItemOwnerCollection2 = ((!(visualObject2.VisualObject is RadRibbonBarButtonGroup radRibbonBarButtonGroup2)) ? ((RadRibbonBarGroup)visualObject2.VisualObject).Items : radRibbonBarButtonGroup2.Items);
		radItemOwnerCollection.Remove((RadItem)visualObject3.VisualObject);
		((ItemGroup)visualObject.SaveObject).Actions.Remove(((Action)visualObject3.SaveObject).Identity);
		parentItemNode.Nodes.Remove(itemNode);
		int num = radItemOwnerCollection2.IndexOf((RadItem)visualObject4.VisualObject);
		if (!moveAboveTarget)
		{
			num = checked(num + 1);
		}
		radItemOwnerCollection2.Insert(num, (RadItem)visualObject3.VisualObject);
		((ItemGroup)visualObject2.SaveObject).Actions.Add(((Action)visualObject3.SaveObject).Identity, (Action)visualObject3.SaveObject);
		parentTargetItemNode.Nodes.Insert(num, itemNode);
		FixIndexes(parentItemNode);
		FixIndexes(parentTargetItemNode);
	}

	private void MoveToolStripItem(RadTreeNode parentItemNode, RadTreeNode parentTargetItemNode, RadTreeNode itemNode, RadTreeNode targetNode, bool moveAboveTarget)
	{
		VisualObject visualObject = (VisualObject)parentItemNode.Tag;
		VisualObject visualObject2 = (VisualObject)parentTargetItemNode.Tag;
		VisualObject visualObject3 = (VisualObject)itemNode.Tag;
		VisualObject visualObject4 = (VisualObject)targetNode.Tag;
		ToolStrip toolStrip = FindToolStrip(itemNode);
		ToolStrip toolStrip2 = FindToolStrip(targetNode);
		toolStrip.Items.Remove((ToolStripItem)visualObject3.VisualObject);
		((ItemGroup)visualObject.SaveObject).Actions.Remove(((Action)visualObject3.SaveObject).Identity);
		parentItemNode.Nodes.Remove(itemNode);
		int num = toolStrip2.Items.IndexOf((ToolStripItem)visualObject4.VisualObject);
		checked
		{
			if (!moveAboveTarget)
			{
				num++;
			}
			int num2 = targetNode.Index;
			if (!moveAboveTarget)
			{
				num2++;
			}
			toolStrip2.Items.Insert(num, (ToolStripItem)visualObject3.VisualObject);
			((ItemGroup)visualObject2.SaveObject).Actions.Add(((Action)visualObject3.SaveObject).Identity, (Action)visualObject3.SaveObject);
			parentTargetItemNode.Nodes.Insert(num2, itemNode);
			FixIndexes(parentItemNode);
			FixIndexes(parentTargetItemNode);
		}
	}

	private string GetNextName(string prefix)
	{
		return prefix + SearchTree(ToolsTree.Nodes, prefix, 1);
	}

	private int SearchTree(RadTreeNodeCollection nodes, string prefix, int i)
	{
		foreach (RadTreeNode node in nodes)
		{
			if (node.Name.StartsWith(prefix))
			{
				string s = node.Name.Replace(prefix, "");
				if (int.TryParse(s, out var result) && result >= i)
				{
					i = checked(result + 1);
				}
			}
			if (node.Nodes.Count > 0)
			{
				i = SearchTree(node.Nodes, prefix, i);
			}
		}
		return i;
	}

	private void AddHightLight(LVCustomRenderer rend, RadTreeNode node)
	{
		VisualObject visualObject = (VisualObject)node.Tag;
		ToolStripItem item = (ToolStripItem)visualObject.VisualObject;
		rend.HightLightItems.Add(item);
		if (node.Nodes.Count <= 0)
		{
			return;
		}
		foreach (RadTreeNode node2 in node.Nodes)
		{
			AddHightLight(rend, node2);
		}
	}

	private void ToolsTree_SelectedNodeChanged(object sender, RadTreeViewEventArgs e)
	{
		if (Customize != CustomizeType.ToolStrip)
		{
			return;
		}
		ToolStrip toolStrip = FindToolStrip(e.Node);
		if (toolStrip != null)
		{
			LVCustomRenderer lVCustomRenderer = (LVCustomRenderer)toolStrip.Renderer;
			lVCustomRenderer.HighLightItemsColor = Color.Red;
			lVCustomRenderer.HightLightItems.Clear();
			switch (e.Node.ImageKey)
			{
			case "item":
			case "btnGroup":
			case "group":
				AddHightLight(lVCustomRenderer, e.Node);
				break;
			}
		}
		ToolStripPanel[] toolStripPanels = m_ToolStripPanels;
		foreach (ToolStripPanel toolStripPanel in toolStripPanels)
		{
			foreach (Control control in toolStripPanel.Controls)
			{
				control.Invalidate();
			}
		}
	}
}
