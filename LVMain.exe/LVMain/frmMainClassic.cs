#define TRACE
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LVMain.My.Resources;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.UI;

namespace LVMain;

[DesignerGenerated]
public class frmMainClassic : frmMainBase
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("MdiClient1")]
	private MdiClient _MdiClient1;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVMDITabManager1")]
	private LVMDITabManager _LVMDITabManager1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVPanelBar")]
	private RadPageView _LVPanelBar;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpPanelFavorites")]
	private RadPageViewPage _grpPanelFavorites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvwFavorites")]
	private PanelUserLinks _lvwFavorites;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpPanelModules")]
	private RadPageViewPage _grpPanelModules;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlModules")]
	private NewPanelModules _pnlModules;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpPanelAction")]
	private RadPageViewPage _grpPanelAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelAction")]
	private UserFavorites _panelAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpPanelHistory")]
	private RadPageViewPage _grpPanelHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelHistory")]
	private UserHistory _panelHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVHideSplitter1")]
	private LVHideSplitter _LVHideSplitter1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RightToolStripPanel")]
	private ToolStripPanel _RightToolStripPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LeftToolStripPanel")]
	private ToolStripPanel _LeftToolStripPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TopToolStripPanel")]
	private ToolStripPanel _TopToolStripPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BottomToolStripPanel")]
	private ToolStripPanel _BottomToolStripPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVStatusStrip")]
	private StatusStrip _LVStatusStrip;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVMainMenu")]
	private LVMenuStrip _LVMainMenu;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CustomizeToolStrip1")]
	private CustomizeToolStrip _CustomizeToolStrip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVisionTheme1")]
	private LVisionTheme _LVisionTheme1;

	private MantisLocalizationManager m_MantisLocalization;

	private ToolStripMenuItem m_MenuItemPanelBar;

	internal virtual MdiClient MdiClient1
	{
		[CompilerGenerated]
		get
		{
			return _MdiClient1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			PaintEventHandler value2 = MdiClient1_Paint;
			MdiClient mdiClient = _MdiClient1;
			if (mdiClient != null)
			{
				mdiClient.Paint -= value2;
			}
			_MdiClient1 = value;
			mdiClient = _MdiClient1;
			if (mdiClient != null)
			{
				mdiClient.Paint += value2;
			}
		}
	}

	internal virtual LVMDITabManager LVMDITabManager1
	{
		[CompilerGenerated]
		get
		{
			return _LVMDITabManager1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVMDITabManager1 = value;
		}
	}

	internal virtual RadPageView LVPanelBar
	{
		[CompilerGenerated]
		get
		{
			return _LVPanelBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = LVPanelBar_DockStateChanged;
			RadPageView radPageView = _LVPanelBar;
			if (radPageView != null)
			{
				radPageView.VisibleChanged -= value2;
			}
			_LVPanelBar = value;
			radPageView = _LVPanelBar;
			if (radPageView != null)
			{
				radPageView.VisibleChanged += value2;
			}
		}
	}

	internal virtual RadPageViewPage grpPanelFavorites
	{
		[CompilerGenerated]
		get
		{
			return _grpPanelFavorites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPanelFavorites = value;
		}
	}

	internal virtual PanelUserLinks lvwFavorites
	{
		[CompilerGenerated]
		get
		{
			return _lvwFavorites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lvwFavorites = value;
		}
	}

	internal virtual RadPageViewPage grpPanelModules
	{
		[CompilerGenerated]
		get
		{
			return _grpPanelModules;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPanelModules = value;
		}
	}

	internal virtual NewPanelModules pnlModules
	{
		[CompilerGenerated]
		get
		{
			return _pnlModules;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			NewPanelModules.ModuleChangedEventHandler obj = ModuleChanged;
			NewPanelModules newPanelModules = _pnlModules;
			if (newPanelModules != null)
			{
				newPanelModules.ModuleChanged -= obj;
			}
			_pnlModules = value;
			newPanelModules = _pnlModules;
			if (newPanelModules != null)
			{
				newPanelModules.ModuleChanged += obj;
			}
		}
	}

	internal virtual RadPageViewPage grpPanelAction
	{
		[CompilerGenerated]
		get
		{
			return _grpPanelAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPanelAction = value;
		}
	}

	internal virtual UserFavorites panelAction
	{
		[CompilerGenerated]
		get
		{
			return _panelAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelAction = value;
		}
	}

	internal virtual RadPageViewPage grpPanelHistory
	{
		[CompilerGenerated]
		get
		{
			return _grpPanelHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpPanelHistory = value;
		}
	}

	internal virtual UserHistory panelHistory
	{
		[CompilerGenerated]
		get
		{
			return _panelHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelHistory = value;
		}
	}

	internal virtual LVHideSplitter LVHideSplitter1
	{
		[CompilerGenerated]
		get
		{
			return _LVHideSplitter1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVHideSplitter1 = value;
		}
	}

	internal virtual ToolStripPanel RightToolStripPanel
	{
		[CompilerGenerated]
		get
		{
			return _RightToolStripPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RightToolStripPanel = value;
		}
	}

	internal virtual ToolStripPanel LeftToolStripPanel
	{
		[CompilerGenerated]
		get
		{
			return _LeftToolStripPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LeftToolStripPanel = value;
		}
	}

	internal virtual ToolStripPanel TopToolStripPanel
	{
		[CompilerGenerated]
		get
		{
			return _TopToolStripPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TopToolStripPanel = value;
		}
	}

	internal virtual ToolStripPanel BottomToolStripPanel
	{
		[CompilerGenerated]
		get
		{
			return _BottomToolStripPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_BottomToolStripPanel = value;
		}
	}

	internal virtual StatusStrip LVStatusStrip
	{
		[CompilerGenerated]
		get
		{
			return _LVStatusStrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVStatusStrip = value;
		}
	}

	internal virtual LVMenuStrip LVMainMenu
	{
		[CompilerGenerated]
		get
		{
			return _LVMainMenu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVMainMenu = value;
		}
	}

	internal virtual CustomizeToolStrip CustomizeToolStrip1
	{
		[CompilerGenerated]
		get
		{
			return _CustomizeToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CustomizeToolStrip1 = value;
		}
	}

	internal virtual LVisionTheme LVisionTheme1
	{
		[CompilerGenerated]
		get
		{
			return _LVisionTheme1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVisionTheme1 = value;
		}
	}

	public override Form ActiveWindow
	{
		get
		{
			return Form.ActiveForm;
		}
		set
		{
			value.Activate();
		}
	}

	protected override object MainStatusInterface => LVStatusStrip;

	protected override object MdiClientWindowInterface => this;

	public frmMainClassic()
	{
		Closed += frmMainClassic_Closed;
		Closing += frmMainClassic_Closing;
		Load += frmMainClassic_Load;
		MdiChildActivate += frmMainClassic_MdiChildActivate;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmMainClassic));
		this._MdiClient1 = new System.Windows.Forms.MdiClient();
		this._LVMDITabManager1 = new LVMain.LVMDITabManager();
		this._LVPanelBar = new Telerik.WinControls.UI.RadPageView();
		this._grpPanelFavorites = new Telerik.WinControls.UI.RadPageViewPage();
		this._lvwFavorites = new LVMain.PanelUserLinks();
		this._grpPanelModules = new Telerik.WinControls.UI.RadPageViewPage();
		this._pnlModules = new LVMain.NewPanelModules();
		this._grpPanelAction = new Telerik.WinControls.UI.RadPageViewPage();
		this._panelAction = new LVMain.UserFavorites();
		this._grpPanelHistory = new Telerik.WinControls.UI.RadPageViewPage();
		this._panelHistory = new LVMain.UserHistory();
		this._LVHideSplitter1 = new Mantis.LVision.Win32.LVHideSplitter();
		this._RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
		this._LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
		this._TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
		this._BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
		this._LVStatusStrip = new System.Windows.Forms.StatusStrip();
		this._LVMainMenu = new Mantis.LVision.Win32.LVMenuStrip();
		this._CustomizeToolStrip1 = new LVMain.CustomizeToolStrip();
		this._LVisionTheme1 = new LVMain.LVisionTheme();
		((System.ComponentModel.ISupportInitialize)this._LVMDITabManager1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._LVPanelBar).BeginInit();
		this._LVPanelBar.SuspendLayout();
		this._grpPanelFavorites.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lvwFavorites).BeginInit();
		this._grpPanelModules.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._pnlModules).BeginInit();
		this._grpPanelAction.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._panelAction).BeginInit();
		this._grpPanelHistory.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._panelHistory).BeginInit();
		this._BottomToolStripPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._MdiClient1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._MdiClient1.Location = new System.Drawing.Point(206, 39);
		this._MdiClient1.Name = "MdiClient1";
		this._MdiClient1.Size = new System.Drawing.Size(555, 434);
		this._MdiClient1.TabIndex = 3;
		this._LVMDITabManager1.AutoDocking = false;
		this._LVMDITabManager1.Dock = System.Windows.Forms.DockStyle.Top;
		this._LVMDITabManager1.Docked = false;
		this._LVMDITabManager1.Location = new System.Drawing.Point(206, 4);
		this._LVMDITabManager1.Name = "LVMDITabManager1";
		this._LVMDITabManager1.Size = new System.Drawing.Size(555, 35);
		this._LVMDITabManager1.TabIndex = 4;
		this._LVMDITabManager1.Text = "LVMDITabManager1";
		this._LVMDITabManager1.Visible = false;
		this._LVPanelBar.Controls.Add(this._grpPanelFavorites);
		this._LVPanelBar.Controls.Add(this._grpPanelModules);
		this._LVPanelBar.Controls.Add(this._grpPanelAction);
		this._LVPanelBar.Controls.Add(this._grpPanelHistory);
		this._LVPanelBar.Dock = System.Windows.Forms.DockStyle.Left;
		this._LVPanelBar.ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.EqualSize;
		this._LVPanelBar.Location = new System.Drawing.Point(0, 4);
		this._LVPanelBar.Name = "LVPanelBar";
		this._LVPanelBar.SelectedPage = this._grpPanelFavorites;
		this._LVPanelBar.Size = new System.Drawing.Size(198, 469);
		this._LVPanelBar.TabIndex = 6;
		this._LVPanelBar.Text = "RadPageView1";
		this._LVPanelBar.ViewMode = Telerik.WinControls.UI.PageViewMode.Outlook;
		this._grpPanelFavorites.Controls.Add(this._lvwFavorites);
		this._grpPanelFavorites.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelFavorites.Location = new System.Drawing.Point(5, 31);
		this._grpPanelFavorites.Name = "grpPanelFavorites";
		this._grpPanelFavorites.Size = new System.Drawing.Size(188, 265);
		this._grpPanelFavorites.Text = "FavoriteLinks";
		this._lvwFavorites.AllowDrop = true;
		this._lvwFavorites.AutoScroll = true;
		this._lvwFavorites.BackColor = System.Drawing.SystemColors.Window;
		this._lvwFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvwFavorites.Location = new System.Drawing.Point(0, 0);
		this._lvwFavorites.Name = "lvwFavorites";
		this._lvwFavorites.Size = new System.Drawing.Size(188, 265);
		this._lvwFavorites.TabIndex = 0;
		this._grpPanelModules.Controls.Add(this._pnlModules);
		this._grpPanelModules.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelModules.Location = new System.Drawing.Point(5, 31);
		this._grpPanelModules.Name = "grpPanelModules";
		this._grpPanelModules.Size = new System.Drawing.Size(188, 342);
		this._grpPanelModules.Text = "Modules";
		this._pnlModules.AutoScroll = true;
		this._pnlModules.BackColor = System.Drawing.Color.White;
		this._pnlModules.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlModules.Location = new System.Drawing.Point(0, 0);
		this._pnlModules.Name = "pnlModules";
		this._pnlModules.Size = new System.Drawing.Size(188, 342);
		this._pnlModules.TabIndex = 0;
		this._grpPanelAction.Controls.Add(this._panelAction);
		this._grpPanelAction.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelAction.Location = new System.Drawing.Point(5, 26);
		this._grpPanelAction.Name = "grpPanelAction";
		this._grpPanelAction.Size = new System.Drawing.Size(188, 232);
		this._grpPanelAction.Text = "Favorites";
		this._panelAction.AllowDrop = true;
		this._panelAction.AutoScroll = true;
		this._panelAction.BackColor = System.Drawing.Color.White;
		this._panelAction.Datasource = null;
		this._panelAction.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelAction.Location = new System.Drawing.Point(0, 0);
		this._panelAction.Name = "panelAction";
		this._panelAction.Size = new System.Drawing.Size(188, 232);
		this._panelAction.TabIndex = 0;
		this._grpPanelHistory.Controls.Add(this._panelHistory);
		this._grpPanelHistory.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelHistory.Location = new System.Drawing.Point(5, 26);
		this._grpPanelHistory.Name = "grpPanelHistory";
		this._grpPanelHistory.Size = new System.Drawing.Size(188, 232);
		this._grpPanelHistory.Text = "History";
		this._panelHistory.AllowDrop = true;
		this._panelHistory.AutoScroll = true;
		this._panelHistory.BackColor = System.Drawing.Color.White;
		this._panelHistory.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelHistory.Location = new System.Drawing.Point(0, 0);
		this._panelHistory.Name = "panelHistory";
		this._panelHistory.Size = new System.Drawing.Size(188, 232);
		this._panelHistory.TabIndex = 0;
		this._LVHideSplitter1.ArrowSize = new System.Drawing.Size(4, 8);
		this._LVHideSplitter1.BackColor = System.Drawing.Color.FromArgb(233, 240, 249);
		this._LVHideSplitter1.BackColor2 = System.Drawing.Color.FromArgb(186, 214, 249);
		this._LVHideSplitter1.Collapsed = false;
		this._LVHideSplitter1.Location = new System.Drawing.Point(198, 4);
		this._LVHideSplitter1.Name = "LVHideSplitter1";
		this._LVHideSplitter1.Opacity = 1.0;
		this._LVHideSplitter1.Size = new System.Drawing.Size(8, 469);
		this._LVHideSplitter1.TabIndex = 7;
		this._LVHideSplitter1.TabStop = false;
		this._RightToolStripPanel.Dock = System.Windows.Forms.DockStyle.Right;
		this._RightToolStripPanel.Location = new System.Drawing.Point(761, 4);
		this._RightToolStripPanel.Name = "RightToolStripPanel";
		this._RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Vertical;
		this._RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding(0, 3, 0, 0);
		this._RightToolStripPanel.Size = new System.Drawing.Size(0, 469);
		this._LeftToolStripPanel.Dock = System.Windows.Forms.DockStyle.Left;
		this._LeftToolStripPanel.Location = new System.Drawing.Point(0, 4);
		this._LeftToolStripPanel.Name = "LeftToolStripPanel";
		this._LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Vertical;
		this._LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding(0, 3, 0, 0);
		this._LeftToolStripPanel.Size = new System.Drawing.Size(0, 491);
		this._TopToolStripPanel.Dock = System.Windows.Forms.DockStyle.Top;
		this._TopToolStripPanel.Location = new System.Drawing.Point(0, 4);
		this._TopToolStripPanel.Name = "TopToolStripPanel";
		this._TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this._TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
		this._TopToolStripPanel.Size = new System.Drawing.Size(761, 0);
		this._BottomToolStripPanel.Controls.Add(this._LVStatusStrip);
		this._BottomToolStripPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._BottomToolStripPanel.Location = new System.Drawing.Point(0, 473);
		this._BottomToolStripPanel.Name = "BottomToolStripPanel";
		this._BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this._BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
		this._BottomToolStripPanel.Size = new System.Drawing.Size(761, 22);
		this._LVStatusStrip.Dock = System.Windows.Forms.DockStyle.None;
		this._LVStatusStrip.Location = new System.Drawing.Point(0, 0);
		this._LVStatusStrip.Name = "LVStatusStrip";
		this._LVStatusStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
		this._LVStatusStrip.Size = new System.Drawing.Size(761, 22);
		this._LVStatusStrip.TabIndex = 9;
		this._LVStatusStrip.Text = "StatusStrip1";
		this._LVMainMenu.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
		this._LVMainMenu.Location = new System.Drawing.Point(0, 0);
		this._LVMainMenu.Name = "LVMainMenu";
		this._LVMainMenu.Size = new System.Drawing.Size(761, 4);
		this._LVMainMenu.TabIndex = 11;
		this._CustomizeToolStrip1.BottomToolStripPanel = this._BottomToolStripPanel;
		this._CustomizeToolStrip1.Form = this;
		this._CustomizeToolStrip1.LeftToolStripPanel = this._LeftToolStripPanel;
		this._CustomizeToolStrip1.LVRadMenu = null;
		this._CustomizeToolStrip1.MainMenuStrip = this._LVMainMenu;
		this._CustomizeToolStrip1.RibbonBar = null;
		this._CustomizeToolStrip1.RightToolStripPanel = this._RightToolStripPanel;
		this._CustomizeToolStrip1.StatusStrip = this._LVStatusStrip;
		this._CustomizeToolStrip1.ToolStripContainer = null;
		this._CustomizeToolStrip1.TopToolStripPanel = this._TopToolStripPanel;
		this._LVisionTheme1.Theme = LVMain.AvailableThemes.ControlDefault;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 15);
		this.AutoScroll = false;
		this.BackColor = System.Drawing.Color.FromArgb(233, 240, 249);
		base.ClientSize = new System.Drawing.Size(761, 495);
		base.Controls.Add(this._LVMDITabManager1);
		base.Controls.Add(this._RightToolStripPanel);
		base.Controls.Add(this._LVHideSplitter1);
		base.Controls.Add(this._LVPanelBar);
		base.Controls.Add(this._BottomToolStripPanel);
		base.Controls.Add(this._TopToolStripPanel);
		base.Controls.Add(this._LeftToolStripPanel);
		base.Controls.Add(this._LVMainMenu);
		base.Controls.Add(this._MdiClient1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.IsMdiContainer = true;
		base.MainMenuStrip = this._LVMainMenu;
		base.Name = "frmMainClassic";
		base.RootElement.ApplyShapeToControl = true;
		this.Text = "frmMainClassic";
		base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this._LVMDITabManager1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._LVPanelBar).EndInit();
		this._LVPanelBar.ResumeLayout(false);
		this._grpPanelFavorites.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._lvwFavorites).EndInit();
		this._grpPanelModules.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._pnlModules).EndInit();
		this._grpPanelAction.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._panelAction).EndInit();
		this._grpPanelHistory.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._panelHistory).EndInit();
		this._BottomToolStripPanel.ResumeLayout(false);
		this._BottomToolStripPanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	protected override void OnSettingChanged(object sender, SettingChangedEventArgs<string> e)
	{
		base.OnSettingChanged(RuntimeHelpers.GetObjectValue(sender), e);
		if (Operators.CompareString(e.SettingName, "TabsOnMaximize", TextCompare: false) == 0)
		{
			LVMDITabManager1.AutoDocking = frmMainBase.Settings.Settings.TabsOnMaximize;
		}
		if (Operators.CompareString(e.SettingName, "MDIToolsMinimized", TextCompare: false) == 0)
		{
			LVHideSplitter1.Collapsed = frmMainBase.Settings.Settings.MDIToolsMinimized;
		}
		if (Operators.CompareString(e.SettingName, "MDIToolsHidden", TextCompare: false) == 0)
		{
			if (!frmMainBase.Settings.Settings.MDIToolsHidden)
			{
				LVHideSplitter1.Show();
				LVPanelBar.Show();
			}
			else
			{
				LVHideSplitter1.Hide();
				LVPanelBar.Hide();
			}
		}
		if (Operators.CompareString(e.SettingName, "DocumentTabBehaviour", TextCompare: false) == 0)
		{
			RadPageViewStripElement radPageViewStripElement = LVMDITabManager1.RootElement.FindDescendant<RadPageViewStripElement>();
			if (radPageViewStripElement != null && radPageViewStripElement.ItemFitMode != (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour)
			{
				radPageViewStripElement.ItemFitMode = (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour;
			}
		}
	}

	public override string GetStatusBarPanelText(string name)
	{
		return LVStatusStrip.Items[name].Text;
	}

	public override void ChangeStatusBarPanel(string name, string text)
	{
		try
		{
			LVStatusStrip.Items[name].Text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public override int AddStatusBarPanel(string name, string text)
	{
		ToolStripStatusLabel toolStripStatusLabel = new ToolStripStatusLabel();
		toolStripStatusLabel.Name = name;
		toolStripStatusLabel.Text = text;
		toolStripStatusLabel.Spring = true;
		return LVStatusStrip.Items.Add(toolStripStatusLabel);
	}

	public override void Init()
	{
		string mainMenu = "WMS";
		List<LVMessage> list = new List<LVMessage>();
		try
		{
			LVisionTheme1.ThemeChange += ChangeLVHideSplitThemeColor;
			base.Init();
			Visible = false;
			InitializeFormMessage(new LVMessage[37]
			{
				new LVMessage("ProductTitle"),
				new LVMessage("Add"),
				new LVMessage("Edit"),
				new LVMessage("Delete"),
				new LVMessage("Print"),
				new LVMessage("Search"),
				new LVMessage("Refresh"),
				new LVMessage("Reset"),
				new LVMessage("DisplayToolCaption"),
				new LVMessage("SelectAll"),
				new LVMessage("Remove"),
				new LVMessage("NewFolder"),
				new LVMessage("NewAction"),
				new LVMessage("Favorites"),
				new LVMessage("FavoriteLinks"),
				new LVMessage("MSG_LockedByTimeout"),
				new LVMessage("Modules"),
				new LVMessage("LockPanel"),
				new LVMessage("SearchCriteria"),
				new LVMessage("MENU_Window"),
				new LVMessage("MENU_CloseAll"),
				new LVMessage("MSG_NoAccessToForm"),
				new LVMessage("User"),
				new LVMessage("MSG_RFNotStarted"),
				new LVMessage("MSG_RFStopped"),
				new LVMessage("MSG_RFConnectionReestablished"),
				new LVMessage("MSG_MaxUsersConnected"),
				new LVMessage("MSG_LicenseExpiredError"),
				new LVMessage("MSG_LicenseWillExpireError"),
				new LVMessage("MSG_NoLicenseKeyError"),
				new LVMessage("LogisticSite"),
				new LVMessage("Language"),
				new LVMessage("ConfirmExit"),
				new LVMessage("DeleteConfirm"),
				new LVMessage("TileHorizontal"),
				new LVMessage("TileVertical"),
				new LVMessage("Cascade")
			});
			string[] messages = MantisLocalizationManager.GetMessages();
			foreach (string code in messages)
			{
				list.Add(new LVMessage(code));
			}
			InitializeFormMessage(list.ToArray());
			NewLateBinding.LateCall(FormParameters, null, "Add", new object[2] { "ToolBarText", "Yes" }, null, null, null, IgnoreReturn: true);
			Messages messages2 = new Messages();
			Messages messages3 = messages2;
			LVMessage[] arrMessages = FormMessages;
			messages3.AssignMessagesToControls(this, ref arrMessages);
			FormMessages = arrMessages;
			messages2 = null;
			if (IsEasy)
			{
				Text = "Mantis Easy Logistics";
			}
			else
			{
				Text = "Mantis Logistics Vision";
			}
			InitPanelBar();
			InitToolStrip();
			LoadParameters();
			if (Operators.CompareString(StartupMenu, "", TextCompare: false) != 0 && (StartupMenu.StartsWith("menu-") || StartupMenu.StartsWith("custom-")) && StartupMenu.EndsWith(".xml"))
			{
				mainMenu = StartupMenu.Split('-')[1].Split('.')[0];
			}
			SetMainMenu(mainMenu);
			LVMDITabManager1.AutoDocking = frmMainBase.Settings.Settings.TabsOnMaximize;
			LVHideSplitter1.Collapsed = frmMainBase.Settings.Settings.MDIToolsMinimized;
			RadPageViewStripElement radPageViewStripElement = LVMDITabManager1.RootElement.FindDescendant<RadPageViewStripElement>();
			if (radPageViewStripElement != null && radPageViewStripElement.ItemFitMode != (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour)
			{
				radPageViewStripElement.ItemFitMode = (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour;
			}
			if (!frmMainBase.Settings.Settings.MDIToolsHidden)
			{
				LVHideSplitter1.Show();
				LVPanelBar.Show();
			}
			else
			{
				LVHideSplitter1.Hide();
				LVPanelBar.Hide();
			}
			try
			{
				if (Operators.CompareString(BackgroundImageFile, string.Empty, TextCompare: false) != 0 && File.Exists(BackgroundImageFile))
				{
					BackgroundImage = Image.FromFile(BackgroundImageFile);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Trace.WriteLine(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception pex = ex3;
			CException.Message(pex, null, this);
			Close();
			ProjectData.ClearProjectError();
		}
	}

	private void InitToolStrip()
	{
		MainToolbars = new MainToolbars(this, useRibbon: false);
		MainToolbars.Load();
		CustomizeToolStrip1.MainToolbars = MainToolbars;
		CustomizeToolStrip1.Load();
	}

	private void InitPanelBar()
	{
		grpPanelAction.Image = Resources.favorites.ToBitmap();
		grpPanelFavorites.Image = Resources.favoriteLinks.ToBitmap();
		grpPanelModules.Image = Resources.modules.ToBitmap();
		grpPanelHistory.Image = Resources.history.ToBitmap();
		grpPanelAction.Text = GetFormMessage("Favorites");
		grpPanelFavorites.Text = GetFormMessage("FavoriteLinks");
		grpPanelModules.Text = GetFormMessage("Modules");
		grpPanelHistory.Text = GetFormMessage("History");
		panelAction.Init(this);
		lvwFavorites.Init(this);
		pnlModules.Init(this);
		panelHistory.Init(this);
	}

	private void ModuleChanged(object sender, EventArgsModule e)
	{
		try
		{
			SetMainMenu(e.ShortName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	public override void RefreshMenu()
	{
		string text = "WMS";
		string text2 = "";
		if (Operators.CompareString(LastKnownMainMenuFile, string.Empty, TextCompare: false) != 0)
		{
			FileInfo fileInfo = new FileInfo(LastKnownMainMenuFile);
			text2 = fileInfo.Name;
			if ((text2.StartsWith("menu-") || text2.StartsWith("custom-")) && text2.EndsWith(".xml"))
			{
				text = text2.Split('-')[1].Split('.')[0];
				SetMainMenu(text);
			}
		}
	}

	private void SetMainMenu(string menuPrefix)
	{
		LVMainMenu.Items.Clear();
		ToolStripItem[] menu = GetMenu(menuPrefix, isMainMenu: true);
		LVMainMenu.Items.AddRange(menu);
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(GetFormMessage("MENU_Window"));
		LVMainMenu.Items.Add(toolStripMenuItem);
		LVMainMenu.MdiWindowListItem = toolStripMenuItem;
		m_MenuItemPanelBar = new ToolStripMenuItem(GetFormMessage("Favorites"));
		if (!LVPanelBar.Visible)
		{
			m_MenuItemPanelBar.Checked = false;
		}
		else
		{
			m_MenuItemPanelBar.Checked = true;
		}
		m_MenuItemPanelBar.Click += MenuFavoritesClick;
		toolStripMenuItem.DropDownItems.Add(m_MenuItemPanelBar);
		toolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
		ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("Options") + "...");
		if (Operators.CompareString(toolStripMenuItem2.Text, "", TextCompare: false) == 0)
		{
			toolStripMenuItem2.Text = "Options...";
		}
		toolStripMenuItem2.Click += MenuOptionsClick;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		if (CheckForNewVersionCallback != null)
		{
			toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("CheckUpdates") + "...");
			if (Operators.CompareString(toolStripMenuItem2.Text, "", TextCompare: false) == 0 || Operators.CompareString(toolStripMenuItem2.Text, "...", TextCompare: false) == 0)
			{
				toolStripMenuItem2.Text = "Check for updates...";
			}
			toolStripMenuItem2.Click += [SpecialName] (object ss, EventArgs ee) =>
			{
				if (CheckForNewVersionCallback != null)
				{
					CheckForNewVersionCallback(this, null, 0);
				}
			};
			toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		}
		toolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
		toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("MENU_LicenceKey"));
		if (Operators.CompareString(toolStripMenuItem2.Text, "", TextCompare: false) == 0)
		{
			toolStripMenuItem2.Text = "Licence Key...";
		}
		toolStripMenuItem2.Click += MenuLicenceClick;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		toolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
		toolStripMenuItem2 = new ToolStripMenuItem("SQL Trace");
		toolStripMenuItem2.Click += MenuTraceClick;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		toolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
		toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("MENU_ABOUT"));
		if (Operators.CompareString(toolStripMenuItem2.Text, "", TextCompare: false) == 0)
		{
			toolStripMenuItem2.Text = "About...";
		}
		toolStripMenuItem2.Click += MenuAboutClick;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("MENU_CLOSEALL"));
		toolStripMenuItem2.Tag = new ActionClass(null, null, null, "MENU_CLOSEALL");
		toolStripMenuItem2.Click += ItemClickEvent;
		if (Operators.CompareString(toolStripMenuItem2.Text, "", TextCompare: false) == 0)
		{
			toolStripMenuItem2.Text = "Close All";
		}
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
	}

	private void MenuOptionsClick(object sender, EventArgs e)
	{
		ShowOptionsForm();
	}

	private void MenuTraceClick(object sender, EventArgs e)
	{
		if ((LicenseModules & -1) != 0)
		{
			ShowTraceForm(this);
		}
	}

	private void MenuAboutClick(object sender, EventArgs e)
	{
		ShowAboutForm();
	}

	private void MenuLicenceClick(object sender, EventArgs e)
	{
		ShowLicenceFrom();
	}

	private void MenuFavoritesClick(object sender, EventArgs e)
	{
		ShowHideTools(RuntimeHelpers.GetObjectValue(sender));
	}

	private void ShowHideTools(object sender)
	{
		if (!LVPanelBar.Visible)
		{
			LVHideSplitter1.Show();
			LVPanelBar.Show();
		}
		else
		{
			LVHideSplitter1.Hide();
			LVPanelBar.Hide();
		}
	}

	private void LVPanelBar_DockStateChanged(object sender, EventArgs e)
	{
		try
		{
			if (m_MenuItemPanelBar != null)
			{
				m_MenuItemPanelBar.Checked = LVPanelBar.Visible;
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

	private ToolStripItem[] GetMenu(string prefix, bool isMainMenu, string custommenufile = null, string header = "")
	{
		string strMainMenuPath = string.Empty;
		string strCustomMenuPath = string.Empty;
		List<ToolStripItem> list = new List<ToolStripItem>();
		List<ToolStripItem> list2 = new List<ToolStripItem>();
		if (Operators.CompareString(header, "", TextCompare: false) != 0)
		{
			ToolStripMenuItem item = new ToolStripMenuItem(header);
			list.Add(item);
		}
		modMain.GetApplicationMenu(this, prefix, custommenufile, ref strMainMenuPath, ref strCustomMenuPath);
		if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0 || !File.Exists(strMainMenuPath))
		{
			if (isMainMenu)
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(GetFormMessage("GRP_Users"));
				ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("Users"));
				toolStripMenuItem2.Tag = new ActionClass("Mantis.LVision.Users", "frmSearchUsers");
				toolStripMenuItem2.Click += ItemClickEvent;
				toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
				toolStripMenuItem2 = new ToolStripMenuItem(GetFormMessage("DefineModuleMenu"));
				toolStripMenuItem2.Tag = new ActionClass("LVMain", "frmDefineMenu");
				toolStripMenuItem2.Click += ItemClickEvent;
				toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
				list.Add(toolStripMenuItem);
			}
		}
		else
		{
			list.AddRange(MenuStripXML.LoadMenu(this, strMainMenuPath, ItemClickEvent));
			if (isMainMenu)
			{
				LastKnownMainMenuFile = Path.GetFullPath(strMainMenuPath);
				NewLateBinding.LateCall(((ILVMainForm)this).FormParameters, null, "Remove", new object[1] { "LastKnownMainMenuFile" }, null, null, null, IgnoreReturn: true);
				object formParameters = ((ILVMainForm)this).FormParameters;
				object[] array = new object[2] { "LastKnownMainMenuFile", LastKnownMainMenuFile };
				object[] array2 = array;
				bool[] array3 = new bool[2] { false, true };
				bool[] array4 = array3;
				NewLateBinding.LateCall(formParameters, null, "Add", array, null, null, array3, IgnoreReturn: true);
				if (array4[1])
				{
					LastKnownMainMenuFile = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(string));
				}
			}
		}
		try
		{
			if (File.Exists(strCustomMenuPath))
			{
				list2.AddRange(MenuStripXML.LoadMenu(this, strCustomMenuPath, ItemClickEvent));
				list.AddRange(list2);
				if (isMainMenu)
				{
					LastKnownCustomMenuFile = Path.GetFullPath(strCustomMenuPath);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		if (list.Count > 0)
		{
			return list.ToArray();
		}
		return null;
	}

	private void ItemClickEvent(object sender, EventArgs e)
	{
		ActionClass actionClass = ((ToolStripItem)sender).Tag as ActionClass;
		ControlRoutines controlRoutines = new ControlRoutines();
		try
		{
			if (actionClass == null)
			{
				return;
			}
			if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_EXIT", TextCompare: false) == 0)
			{
				Close();
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_LOGOFF", TextCompare: false) == 0)
			{
				Logoff = true;
				Close();
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_LICENCEKEY", TextCompare: false) == 0)
			{
				ShowLicenceFrom();
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_ABOUT", TextCompare: false) == 0)
			{
				ShowAboutForm();
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_SQLTRACE", TextCompare: false) == 0)
			{
				ShowTraceForm(this);
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "MENU_CLOSEALL", TextCompare: false) == 0)
			{
				Form[] mdiChildren = MdiChildren;
				for (int i = 0; i < mdiChildren.Length; i = checked(i + 1))
				{
					LVBasicForm lVBasicForm = (LVBasicForm)mdiChildren[i];
					lVBasicForm.Close();
				}
			}
			else if (Operators.CompareString(actionClass.Tag.ToString().ToUpper(), "FAVORITES", TextCompare: false) == 0)
			{
				ShowHideTools(RuntimeHelpers.GetObjectValue(sender));
			}
			else if (!string.IsNullOrEmpty(actionClass.AssemblyName) && !string.IsNullOrEmpty(actionClass.TypeName))
			{
				ValidateLicense();
				LVBasicForm lVBasicForm = controlRoutines.CreateFormFromAssembly(this, actionClass.AssemblyName, actionClass.TypeName, 0, actionClass.AllowMultiple, actionClass.ConstructParam);
				if (lVBasicForm != null)
				{
					controlRoutines.ShowForm(lVBasicForm);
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

	public override void OnMenuClick(object sender, object tag)
	{
		try
		{
			if (tag == null)
			{
				return;
			}
			if (Operators.CompareString(tag.ToString(), "MENU_EXIT", TextCompare: false) == 0)
			{
				Close();
			}
			else if (Operators.CompareString(tag.ToString().ToUpper(), "MENU_LOGOFF", TextCompare: false) == 0)
			{
				Logoff = true;
				Close();
			}
			else
			{
				if (Operators.CompareString(tag.ToString(), "MENU_LicenceKey", TextCompare: false) == 0)
				{
					return;
				}
				if (Operators.CompareString(tag.ToString().ToUpper(), "MENU_SQLTRACE", TextCompare: false) == 0)
				{
					ShowTraceForm(this);
				}
				else if (Operators.CompareString(tag.ToString().ToUpper(), "MENU_ABOUT", TextCompare: false) == 0)
				{
					frmAbout frmAbout2 = new frmAbout();
					frmAbout2.IsEasy = IsEasy;
					if (IsEasy)
					{
						frmAbout2.Text = "Mantis Easy Logistics";
					}
					else
					{
						frmAbout2.Text = "Mantis Logistics Vision";
					}
					if (ConfigurationManager.AppSettings.AllKeys.Contains("SupportMailAddress"))
					{
						string value = ConfigurationManager.AppSettings["SupportMailAddress"];
						if (!string.IsNullOrEmpty(value))
						{
							frmAbout2.linkEmail2Value.Text = value;
						}
					}
					frmAbout2.AppExpireDate = LicExpireDate.ToShortDateString();
					frmAbout2.AppCompany = LicCompany;
					frmAbout2.AppMaxUsers = LicMaxUsers;
					frmAbout2.AppKey = Security.MakeDisplayActivationKeyString(this, LicCompany, null);
					frmAbout2.ShowDialog(this);
					frmAbout2.Close();
					frmAbout2.Dispose();
					frmAbout2 = null;
				}
				else if (Operators.CompareString(tag.ToString(), "MENU_CloseAll", TextCompare: false) == 0)
				{
					Form[] mdiChildren = MdiChildren;
					foreach (Form form in mdiChildren)
					{
						form.Close();
					}
				}
				else if (Operators.CompareString(tag.ToString(), "Favorites", TextCompare: false) != 0)
				{
					if (Operators.CompareString(tag.ToString(), "MENU_TILEHORIZONTALLY", TextCompare: false) == 0)
					{
						LayoutMdi(MdiLayout.TileHorizontal);
					}
					else if (Operators.CompareString(tag.ToString(), "MENU_TILEVERTICALLY", TextCompare: false) == 0)
					{
						LayoutMdi(MdiLayout.TileVertical);
					}
					else if (Operators.CompareString(tag.ToString(), "MENU_CASCADE", TextCompare: false) == 0)
					{
						LayoutMdi(MdiLayout.Cascade);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, null, this);
			ProjectData.ClearProjectError();
		}
	}

	public override void OnDataChanged(string data)
	{
	}

	private void MdiClient1_Paint(object sender, PaintEventArgs e)
	{
		try
		{
			if (BackgroundImage != null)
			{
				float num = (float)((double)MdiClient1.ClientSize.Width / 2.0 - (double)BackgroundImage.Width / 2.0);
				float num2 = (float)((double)MdiClient1.ClientSize.Height / 2.0 - (double)BackgroundImage.Height / 2.0);
				num *= BackgroundImage.HorizontalResolution / e.Graphics.DpiX;
				num2 *= BackgroundImage.VerticalResolution / e.Graphics.DpiY;
				e.Graphics.DrawImage(BackgroundImage, num, num2);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void LoadParameters()
	{
		try
		{
			WsParameters wsParameters = new WsParameters();
			wsParameters.LoadParameters(this, LogisticSiteID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmMainClassic_Closed(object sender, EventArgs e)
	{
		try
		{
			Form[] mdiChildren = MdiChildren;
			foreach (Form form in mdiChildren)
			{
				try
				{
					form.Dispose();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMainClassic_Closing(object sender, CancelEventArgs e)
	{
		try
		{
			if (MdiChildren.Length > 0 && NewLateBinding.LateGet(FormParameters, null, "Item", new object[1] { "ConfirmApplicationExit" }, null, null, null) != null && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(FormParameters, null, "Item", new object[1] { "ConfirmApplicationExit" }, null, null, null), 1, TextCompare: false) && MessageBox.Show(GetFormMessage("ConfirmExit"), Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				e.Cancel = true;
				return;
			}
			int num = MdiChildren.Count();
			while (MdiChildren.Count() > 0)
			{
				Form form = MdiChildren[0];
				form.Close();
				if (!form.IsDisposed)
				{
					e.Cancel = true;
					return;
				}
				if (num == MdiChildren.Count())
				{
					break;
				}
			}
			if (!e.Cancel)
			{
				CustomizeToolStrip1.Save();
				frmMainBase.Settings.Settings.MDIToolsMinimized = LVHideSplitter1.Collapsed;
				frmMainBase.Settings.Settings.MDIToolsHidden = !LVPanelBar.Visible;
				frmMainBase.Settings.Save();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void OnMyTimer(object sender, EventArgs e)
	{
		try
		{
			((Timer)sender).Stop();
			((Timer)sender).Enabled = false;
			Refresh();
			Invalidate();
			Application.DoEvents();
			Visible = true;
			Menu menu = Menu;
			Menu = null;
			Menu = (MainMenu)menu;
			Refresh();
			Invalidate();
			Application.DoEvents();
			Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMainClassic_Load(object sender, EventArgs e)
	{
		try
		{
			ThemeInit();
			MyShowMenu();
			Splasher.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void MyShowMenu()
	{
		Timer timer = new Timer();
		timer.Tick += OnMyTimer;
		timer.Interval = 1;
		timer.Enabled = true;
		timer.Start();
	}

	private void ChangeLVHideSplitThemeColor(object sender, EventArgs e)
	{
		try
		{
			LVCheckBox.OverrideTextColor = null;
			switch (LVisionTheme1.Theme)
			{
			case AvailableThemes.ControlDefault:
				LVHideSplitter1.BackColor = Color.FromArgb(233, 240, 249);
				break;
			case AvailableThemes.Desert:
				LVHideSplitter1.BackColor = Color.FromArgb(255, 255, 255);
				break;
			case AvailableThemes.Office2010:
				LVHideSplitter1.BackColor = Color.FromArgb(225, 228, 232);
				break;
			case AvailableThemes.Windows7:
				LVHideSplitter1.BackColor = Color.FromArgb(255, 255, 255);
				break;
			case AvailableThemes.Office2010Black:
				LVHideSplitter1.BackColor = Color.FromArgb(199, 199, 199);
				break;
			case AvailableThemes.Office2010Blue:
				LVHideSplitter1.BackColor = Color.FromArgb(233, 240, 249);
				break;
			case AvailableThemes.TelerikMetro:
				LVHideSplitter1.BackColor = Color.FromArgb(170, 204, 50);
				break;
			case AvailableThemes.TelerikMetroBlue:
				LVHideSplitter1.BackColor = Color.FromArgb(27, 161, 226);
				break;
			case AvailableThemes.Office2013Dark:
				LVHideSplitter1.BackColor = Color.FromArgb(217, 217, 217);
				break;
			case AvailableThemes.Office2013Light:
				LVHideSplitter1.BackColor = Color.FromArgb(217, 217, 217);
				break;
			case AvailableThemes.VisualStudio2012Dark:
				LVHideSplitter1.BackColor = Color.FromArgb(62, 62, 68);
				break;
			case AvailableThemes.VisualStudio2012Light:
				LVHideSplitter1.BackColor = Color.FromArgb(185, 185, 185);
				break;
			case AvailableThemes.Windows8:
				LVHideSplitter1.BackColor = Color.FromArgb(217, 217, 217);
				break;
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

	private void frmMainClassic_MdiChildActivate(object sender, EventArgs e)
	{
		try
		{
			Form[] mdiChildren = MdiChildren;
			foreach (Form form in mdiChildren)
			{
				form.Padding = new Padding(0);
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

	protected override void OnResize(EventArgs e)
	{
		try
		{
			base.OnResize(e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
