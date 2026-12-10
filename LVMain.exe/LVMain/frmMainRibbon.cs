#define TRACE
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
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;
using LVMain.My.Resources;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.Primitives;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Docking;

namespace LVMain;

[DesignerGenerated]
public class frmMainRibbon : frmMainBase
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVRadRibbonBar")]
	private RadRibbonBar _LVRadRibbonBar;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadRibbonFormBehavior1")]
	private RadRibbonFormBehavior _RadRibbonFormBehavior1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVDockManager")]
	private LVDockManager _LVDockManager;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DocumentContainer1")]
	private DocumentContainer _DocumentContainer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CustomizeToolStrip1")]
	private CustomizeToolStrip _CustomizeToolStrip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVStatusStrip")]
	private StatusStrip _LVStatusStrip;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVisionTools")]
	private ToolWindow _LVisionTools;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadPageView1")]
	private RadPageView _RadPageView1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTabStrip1")]
	private ToolTabStrip _ToolTabStrip1;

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
	[AccessedThroughProperty("grpPanelAction")]
	private RadPageViewPage _grpPanelAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpPanelHistory")]
	private RadPageViewPage _grpPanelHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlModules")]
	private NewPanelModules _pnlModules;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelAction")]
	private UserFavorites _panelAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelHistory")]
	private UserHistory _panelHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LVisionTheme1")]
	private LVisionTheme _LVisionTheme1;

	private bool m_DockManagerLoading;

	private Hashtable m_DockManagerLoadForms;

	private string m_LastKnownMainMenuFile;

	private string m_LastKnownCustomMenuFile;

	private Dictionary<string, DataRow> m_AvailableModules;

	private MantisLocalizationManager m_MantisLocalization;

	private RadMenuItem m_LVisionToolsMenuItem;

	private DockTabStrip m_ReUseDockTabStrip;

	private HostWindow m_TempWindow;

	private Rectangle m_FloatBounds;

	private bool m_ReUsePosition;

	internal virtual RadRibbonBar LVRadRibbonBar
	{
		[CompilerGenerated]
		get
		{
			return _LVRadRibbonBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVRadRibbonBar = value;
		}
	}

	internal virtual RadRibbonFormBehavior RadRibbonFormBehavior1
	{
		[CompilerGenerated]
		get
		{
			return _RadRibbonFormBehavior1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadRibbonFormBehavior1 = value;
		}
	}

	internal virtual LVDockManager LVDockManager
	{
		[CompilerGenerated]
		get
		{
			return _LVDockManager;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			DockWindowCancelEventHandler value2 = LVDockManager_DockWindowClosing;
			DockWindowEventHandler value3 = LVDockManager_DockWindowAdded;
			DockWindowEventHandler value4 = LVDockManager_DockStateChanged;
			LVDockManager lVDockManager = _LVDockManager;
			if (lVDockManager != null)
			{
				lVDockManager.DockWindowClosing -= value2;
				lVDockManager.DockWindowAdded -= value3;
				lVDockManager.DockStateChanged -= value4;
			}
			_LVDockManager = value;
			lVDockManager = _LVDockManager;
			if (lVDockManager != null)
			{
				lVDockManager.DockWindowClosing += value2;
				lVDockManager.DockWindowAdded += value3;
				lVDockManager.DockStateChanged += value4;
			}
		}
	}

	internal virtual DocumentContainer DocumentContainer1
	{
		[CompilerGenerated]
		get
		{
			return _DocumentContainer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DocumentContainer1 = value;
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

	internal virtual ToolWindow LVisionTools
	{
		[CompilerGenerated]
		get
		{
			return _LVisionTools;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LVisionTools = value;
		}
	}

	internal virtual RadPageView RadPageView1
	{
		[CompilerGenerated]
		get
		{
			return _RadPageView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadPageView1 = value;
		}
	}

	internal virtual ToolTabStrip ToolTabStrip1
	{
		[CompilerGenerated]
		get
		{
			return _ToolTabStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolTabStrip1 = value;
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
			if (LVDockManager.ActiveWindow is HostWindow hostWindow)
			{
				return (Form)hostWindow.ActiveControl;
			}
			return null;
		}
		set
		{
			LVDockManager.ActivateMdiChild(value);
		}
	}

	protected override object MainStatusInterface => LVStatusStrip;

	protected override object MdiClientWindowInterface => this;

	public override Image BackgroundImage
	{
		get
		{
			return ((ImagePrimitive)(from c in LVDockManager.MainDocumentContainer.SplitPanelElement.Children
				where c is ImagePrimitive
				select (c)).FirstOrDefault())?.Image;
		}
		set
		{
			ImagePrimitive imagePrimitive = (ImagePrimitive)(from c in LVDockManager.MainDocumentContainer.SplitPanelElement.Children
				where c is ImagePrimitive
				select (c)).FirstOrDefault();
			if (imagePrimitive == null)
			{
				imagePrimitive = new ImagePrimitive();
				imagePrimitive.Alignment = ContentAlignment.MiddleCenter;
				imagePrimitive.StretchHorizontally = false;
				imagePrimitive.StretchVertically = false;
				imagePrimitive.Image = value;
				LVDockManager.MainDocumentContainer.SplitPanelElement.Children.Add(imagePrimitive);
			}
			else
			{
				imagePrimitive.Image = value;
			}
		}
	}

	public frmMainRibbon()
	{
		Closed += frmMain_Closed;
		Closing += frmMain_Closing;
		Load += frmMainNew_Load;
		m_DockManagerLoading = false;
		m_DockManagerLoadForms = new Hashtable();
		m_LastKnownMainMenuFile = "";
		m_LastKnownCustomMenuFile = "";
		m_AvailableModules = new Dictionary<string, DataRow>();
		m_FloatBounds = Rectangle.Empty;
		m_ReUsePosition = false;
		InitializeComponent();
		AutoDetectMdiChildren = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmMainRibbon));
		this._LVRadRibbonBar = new Telerik.WinControls.UI.RadRibbonBar();
		this._RadRibbonFormBehavior1 = new Telerik.WinControls.UI.RadRibbonFormBehavior();
		this._LVDockManager = new LVMain.LVDockManager();
		this._LVisionTools = new Telerik.WinControls.UI.Docking.ToolWindow();
		this._RadPageView1 = new Telerik.WinControls.UI.RadPageView();
		this._grpPanelFavorites = new Telerik.WinControls.UI.RadPageViewPage();
		this._lvwFavorites = new LVMain.PanelUserLinks();
		this._grpPanelModules = new Telerik.WinControls.UI.RadPageViewPage();
		this._pnlModules = new LVMain.NewPanelModules();
		this._grpPanelAction = new Telerik.WinControls.UI.RadPageViewPage();
		this._panelAction = new LVMain.UserFavorites();
		this._grpPanelHistory = new Telerik.WinControls.UI.RadPageViewPage();
		this._panelHistory = new LVMain.UserHistory();
		this._ToolTabStrip1 = new Telerik.WinControls.UI.Docking.ToolTabStrip();
		this._DocumentContainer1 = new Telerik.WinControls.UI.Docking.DocumentContainer();
		this._CustomizeToolStrip1 = new LVMain.CustomizeToolStrip();
		this._LVStatusStrip = new System.Windows.Forms.StatusStrip();
		this._LVisionTheme1 = new LVMain.LVisionTheme();
		((System.ComponentModel.ISupportInitialize)this._LVRadRibbonBar).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._LVDockManager).BeginInit();
		this._LVDockManager.SuspendLayout();
		this._LVisionTools.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._RadPageView1).BeginInit();
		this._RadPageView1.SuspendLayout();
		this._grpPanelFavorites.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lvwFavorites).BeginInit();
		this._grpPanelModules.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._pnlModules).BeginInit();
		this._grpPanelAction.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._panelAction).BeginInit();
		this._grpPanelHistory.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._panelHistory).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._ToolTabStrip1).BeginInit();
		this._ToolTabStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DocumentContainer1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._LVRadRibbonBar.ApplicationMenuAnimantionType = Telerik.WinControls.UI.FadeAnimationType.None;
		this._LVRadRibbonBar.Location = new System.Drawing.Point(0, 0);
		this._LVRadRibbonBar.Name = "LVRadRibbonBar";
		this._LVRadRibbonBar.Size = new System.Drawing.Size(767, 148);
		this._LVRadRibbonBar.StartButtonImage = (System.Drawing.Image)resources.GetObject("LVRadRibbonBar.StartButtonImage");
		this._LVRadRibbonBar.TabIndex = 0;
		this._LVRadRibbonBar.Text = "frmMainRibbon";
		((Telerik.WinControls.UI.RadRibbonBarElement)this._LVRadRibbonBar.GetChildAt(0)).Text = "frmMainRibbon";
		((Telerik.WinControls.UI.RadQuickAccessToolBar)this._LVRadRibbonBar.GetChildAt(0).GetChildAt(2)).Visibility = Telerik.WinControls.ElementVisibility.Collapsed;
		this._RadRibbonFormBehavior1.Form = this;
		this._LVDockManager.ActiveWindow = this._LVisionTools;
		this._LVDockManager.AutoHideAnimation = Telerik.WinControls.UI.Docking.AutoHideAnimateMode.None;
		this._LVDockManager.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._LVDockManager.CausesValidation = false;
		this._LVDockManager.Controls.Add(this._ToolTabStrip1);
		this._LVDockManager.Controls.Add(this._DocumentContainer1);
		this._LVDockManager.Dock = System.Windows.Forms.DockStyle.Fill;
		this._LVDockManager.DocumentManager.DocumentCloseActivation = Telerik.WinControls.UI.Docking.DocumentCloseActivation.FirstInZOrder;
		this._LVDockManager.DocumentManager.DocumentInsertOrder = Telerik.WinControls.UI.Docking.DockWindowInsertOrder.ToBack;
		this._LVDockManager.DragDropMode = Telerik.WinControls.UI.Docking.DragDropMode.Preview;
		this._LVDockManager.IsCleanUpTarget = true;
		this._LVDockManager.Location = new System.Drawing.Point(0, 148);
		this._LVDockManager.MainDocumentContainer = this._DocumentContainer1;
		this._LVDockManager.Name = "LVDockManager";
		this._LVDockManager.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._LVDockManager.ShowToolCloseButton = true;
		this._LVDockManager.Size = new System.Drawing.Size(767, 590);
		this._LVDockManager.TabIndex = 1;
		this._LVDockManager.TabStop = false;
		this._LVDockManager.Text = "LVDockManager";
		this._LVisionTools.Caption = null;
		this._LVisionTools.Controls.Add(this._RadPageView1);
		this._LVisionTools.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._LVisionTools.Location = new System.Drawing.Point(1, 24);
		this._LVisionTools.Name = "LVisionTools";
		this._LVisionTools.PreviousDockState = Telerik.WinControls.UI.Docking.DockState.Docked;
		this._LVisionTools.Size = new System.Drawing.Size(198, 554);
		this._LVisionTools.Text = "LVision Tools";
		this._RadPageView1.Controls.Add(this._grpPanelFavorites);
		this._RadPageView1.Controls.Add(this._grpPanelModules);
		this._RadPageView1.Controls.Add(this._grpPanelAction);
		this._RadPageView1.Controls.Add(this._grpPanelHistory);
		this._RadPageView1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._RadPageView1.ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.EqualSize;
		this._RadPageView1.Location = new System.Drawing.Point(0, 0);
		this._RadPageView1.Name = "RadPageView1";
		this._RadPageView1.SelectedPage = this._grpPanelHistory;
		this._RadPageView1.Size = new System.Drawing.Size(198, 554);
		this._RadPageView1.TabIndex = 0;
		this._RadPageView1.Text = "RadPageView1";
		this._RadPageView1.ViewMode = Telerik.WinControls.UI.PageViewMode.Outlook;
		this._grpPanelFavorites.Controls.Add(this._lvwFavorites);
		this._grpPanelFavorites.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelFavorites.Location = new System.Drawing.Point(5, 31);
		this._grpPanelFavorites.Name = "grpPanelFavorites";
		this._grpPanelFavorites.Size = new System.Drawing.Size(188, 156);
		this._grpPanelFavorites.Text = "FavoriteLinks";
		this._lvwFavorites.AllowDrop = true;
		this._lvwFavorites.AutoScroll = true;
		this._lvwFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvwFavorites.Location = new System.Drawing.Point(0, 0);
		this._lvwFavorites.Name = "lvwFavorites";
		this._lvwFavorites.Size = new System.Drawing.Size(188, 156);
		this._lvwFavorites.TabIndex = 0;
		this._lvwFavorites.Text = "PanelUserLinks1";
		this._grpPanelModules.Controls.Add(this._pnlModules);
		this._grpPanelModules.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelModules.Location = new System.Drawing.Point(5, 31);
		this._grpPanelModules.Name = "grpPanelModules";
		this._grpPanelModules.Size = new System.Drawing.Size(188, 156);
		this._grpPanelModules.Text = "Modules";
		this._pnlModules.AutoScroll = true;
		this._pnlModules.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlModules.Location = new System.Drawing.Point(0, 0);
		this._pnlModules.Name = "pnlModules";
		this._pnlModules.Size = new System.Drawing.Size(188, 156);
		this._pnlModules.TabIndex = 0;
		this._pnlModules.Text = "NewPanelModules1";
		this._grpPanelAction.Controls.Add(this._panelAction);
		this._grpPanelAction.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelAction.Location = new System.Drawing.Point(5, 31);
		this._grpPanelAction.Name = "grpPanelAction";
		this._grpPanelAction.Size = new System.Drawing.Size(188, 156);
		this._grpPanelAction.Text = "Favorites";
		this._panelAction.AllowDrop = true;
		this._panelAction.AutoScroll = true;
		this._panelAction.Datasource = null;
		this._panelAction.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelAction.Location = new System.Drawing.Point(0, 0);
		this._panelAction.Name = "panelAction";
		this._panelAction.Size = new System.Drawing.Size(188, 156);
		this._panelAction.TabIndex = 0;
		this._panelAction.Text = "UserFavorites1";
		this._grpPanelHistory.Controls.Add(this._panelHistory);
		this._grpPanelHistory.ItemSize = new System.Drawing.SizeF(200f, 32f);
		this._grpPanelHistory.Location = new System.Drawing.Point(5, 31);
		this._grpPanelHistory.Name = "grpPanelHistory";
		this._grpPanelHistory.Size = new System.Drawing.Size(188, 350);
		this._grpPanelHistory.Text = "History";
		this._panelHistory.AllowDrop = true;
		this._panelHistory.AutoScroll = true;
		this._panelHistory.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelHistory.Location = new System.Drawing.Point(0, 0);
		this._panelHistory.Name = "panelHistory";
		this._panelHistory.Size = new System.Drawing.Size(188, 350);
		this._panelHistory.TabIndex = 0;
		this._panelHistory.Text = "UserHistory1";
		this._ToolTabStrip1.CanUpdateChildIndex = true;
		this._ToolTabStrip1.CausesValidation = false;
		this._ToolTabStrip1.Controls.Add(this._LVisionTools);
		this._ToolTabStrip1.Location = new System.Drawing.Point(5, 5);
		this._ToolTabStrip1.Name = "ToolTabStrip1";
		this._ToolTabStrip1.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._ToolTabStrip1.SelectedIndex = 0;
		this._ToolTabStrip1.ShowItemCloseButton = true;
		this._ToolTabStrip1.Size = new System.Drawing.Size(200, 580);
		this._ToolTabStrip1.TabIndex = 1;
		this._ToolTabStrip1.TabStop = false;
		this._DocumentContainer1.Name = "DocumentContainer1";
		this._DocumentContainer1.RootElement.MinSize = new System.Drawing.Size(25, 25);
		this._DocumentContainer1.SizeInfo.SizeMode = Telerik.WinControls.UI.Docking.SplitPanelSizeMode.Fill;
		this._DocumentContainer1.TabIndex = 2;
		this._CustomizeToolStrip1.BottomToolStripPanel = null;
		this._CustomizeToolStrip1.Form = this;
		this._CustomizeToolStrip1.LeftToolStripPanel = null;
		this._CustomizeToolStrip1.LVRadMenu = null;
		this._CustomizeToolStrip1.MainMenuStrip = null;
		this._CustomizeToolStrip1.RibbonBar = this._LVRadRibbonBar;
		this._CustomizeToolStrip1.RightToolStripPanel = null;
		this._CustomizeToolStrip1.StatusStrip = this._LVStatusStrip;
		this._CustomizeToolStrip1.ToolStripContainer = null;
		this._CustomizeToolStrip1.TopToolStripPanel = null;
		this._LVStatusStrip.Location = new System.Drawing.Point(0, 738);
		this._LVStatusStrip.Name = "LVStatusStrip";
		this._LVStatusStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
		this._LVStatusStrip.Size = new System.Drawing.Size(767, 22);
		this._LVStatusStrip.TabIndex = 2;
		this._LVStatusStrip.Text = "LVStatusStrip";
		this._LVisionTheme1.Theme = LVMain.AvailableThemes.ControlDefault;
		this.AutoScroll = false;
		base.ClientSize = new System.Drawing.Size(767, 760);
		base.Controls.Add(this._LVDockManager);
		base.Controls.Add(this._LVStatusStrip);
		base.Controls.Add(this._LVRadRibbonBar);
		base.FormBehavior = this._RadRibbonFormBehavior1;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.IconScaling = Telerik.WinControls.Enumerations.ImageScaling.None;
		base.IsMdiContainer = true;
		base.Name = "frmMainRibbon";
		base.RootElement.ApplyShapeToControl = true;
		this.Text = "frmMainRibbon";
		base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this._LVRadRibbonBar).EndInit();
		((System.ComponentModel.ISupportInitialize)this._LVDockManager).EndInit();
		this._LVDockManager.ResumeLayout(false);
		this._LVisionTools.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._RadPageView1).EndInit();
		this._RadPageView1.ResumeLayout(false);
		this._grpPanelFavorites.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._lvwFavorites).EndInit();
		this._grpPanelModules.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._pnlModules).EndInit();
		this._grpPanelAction.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._panelAction).EndInit();
		this._grpPanelHistory.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._panelHistory).EndInit();
		((System.ComponentModel.ISupportInitialize)this._ToolTabStrip1).EndInit();
		this._ToolTabStrip1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DocumentContainer1).EndInit();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override void AddControl(Control ctrl)
	{
		try
		{
			HostWindow dockWindow = new HostWindow(ctrl, DockType.ToolWindow);
			LVDockManager.AddDocument(dockWindow, Telerik.WinControls.UI.Docking.DockPosition.Top);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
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

	private void SetMainMenu(string menuPrefix)
	{
		LVRadRibbonBar.StartMenuItems.Clear();
		LVRadRibbonBar.StartMenuRightColumnItems.Clear();
		RadItem[] menu = GetMenu(menuPrefix, isMainMenu: true);
		LVRadRibbonBar.StartMenuItems.AddRange(menu);
		foreach (string key in m_AvailableModules.Keys)
		{
			if (Operators.CompareString(key, menuPrefix, TextCompare: false) != 0)
			{
				if (LVRadRibbonBar.StartMenuRightColumnItems.Count > 0)
				{
					LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
				}
				menu = GetMenu(key, isMainMenu: false, null, GetFormMessage(Conversions.ToString(m_AvailableModules[key]["mod_MessageCode"])));
				if (menu != null)
				{
					LVRadRibbonBar.StartMenuRightColumnItems.AddRange(menu);
				}
			}
		}
		if (LVRadRibbonBar.StartMenuRightColumnItems.Count > 0)
		{
			LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		}
		m_LVisionToolsMenuItem = new RadMenuItem(GetFormMessage("Favorites"));
		m_LVisionToolsMenuItem.IsChecked = true;
		m_LVisionToolsMenuItem.Click += MenuFavoritesClick;
		LVRadRibbonBar.StartMenuRightColumnItems.Add(m_LVisionToolsMenuItem);
		LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		RadMenuItem radMenuItem = new RadMenuItem(GetFormMessage("Options") + "...");
		if (Operators.CompareString(radMenuItem.Text, "", TextCompare: false) == 0)
		{
			radMenuItem.Text = "Options...";
		}
		radMenuItem.Click += MenuOptionsClick;
		LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
		if (CheckForNewVersionCallback != null)
		{
			radMenuItem = new RadMenuItem(GetFormMessage("CheckUpdates") + "...");
			if (Operators.CompareString(radMenuItem.Text, "", TextCompare: false) == 0 || Operators.CompareString(radMenuItem.Text, "...", TextCompare: false) == 0)
			{
				radMenuItem.Text = "Check for updates...";
			}
			radMenuItem.Click += [SpecialName] (object ss, EventArgs ee) =>
			{
				if (CheckForNewVersionCallback != null)
				{
					CheckForNewVersionCallback(this, null, 0);
				}
			};
			LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
		}
		LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		radMenuItem = new RadMenuItem(GetFormMessage("MENU_LicenceKey"));
		if (Operators.CompareString(radMenuItem.Text, "", TextCompare: false) == 0)
		{
			radMenuItem.Text = "Licence Key...";
		}
		radMenuItem.Click += MenuLicenceClick;
		LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
		LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		radMenuItem = new RadMenuItem(GetFormMessage("MENU_ABOUT"));
		if (Operators.CompareString(radMenuItem.Text, "", TextCompare: false) == 0)
		{
			radMenuItem.Text = "About...";
		}
		radMenuItem.Click += MenuAboutClick;
		LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
		LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		radMenuItem = new RadMenuItem("SQL Trace");
		radMenuItem.Click += MenuTraceClick;
		LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
		LVRadRibbonBar.StartMenuRightColumnItems.Add(new RadMenuSeparatorItem());
		radMenuItem = new RadMenuItem(GetFormMessage("MENU_CLOSEALL"));
		radMenuItem.Tag = new ActionClass(null, null, null, "MENU_CLOSEALL");
		radMenuItem.Click += RibbonItemClickEvent;
		if (Operators.CompareString(radMenuItem.Text, "", TextCompare: false) == 0)
		{
			radMenuItem.Text = "Close All";
		}
		LVRadRibbonBar.StartMenuRightColumnItems.Add(radMenuItem);
	}

	private void InitRibbonBar()
	{
		MainToolbars = new MainToolbars(this, useRibbon: true);
		MainToolbars.Load();
		LVRadRibbonBar.LocalizationSettings.MaximizeRibbonItemText = MantisLocalizationManager.GetLocalizedString("MaximizeRibbon");
		LVRadRibbonBar.LocalizationSettings.MinimizeRibbonItemText = MantisLocalizationManager.GetLocalizedString("MinimizeRibbon");
		LVRadRibbonBar.LocalizationSettings.ShowQuickAccessMenuAboveItemText = MantisLocalizationManager.GetLocalizedString("ShowQuickAccessMenuAbove");
		LVRadRibbonBar.LocalizationSettings.ShowQuickAccessMenuBelowItemText = MantisLocalizationManager.GetLocalizedString("ShowQuickAccessMenuBelow");
		LVRadRibbonBar.ExitButton.Click += LvRibbonBar_ExitButton_Click;
		CustomizeToolStrip1.MainToolbars = MainToolbars;
		CustomizeToolStrip1.Load();
		if (LVRadRibbonBar.CommandTabs.Count == 0)
		{
			RibbonTab ribbonTab = new RibbonTab("");
			ribbonTab.Tag = "INVALID";
			LVRadRibbonBar.CommandTabs.Add(ribbonTab);
			LVRadRibbonBar.ExpandButton.PerformClick();
			LVRadRibbonBar.ShowExpandButton = false;
			LVRadRibbonBar.RootElement.InvalidateMeasure();
		}
	}

	private RadItem[] GetMenu(string prefix, bool isMainMenu, string custommenufile = null, string header = "")
	{
		string strMainMenuPath = string.Empty;
		string strCustomMenuPath = string.Empty;
		RadMenu radMenu = new RadMenu();
		RadItemOwnerCollection items;
		if (Operators.CompareString(header, "", TextCompare: false) != 0)
		{
			RadMenuItem radMenuItem = new RadMenuItem(header);
			radMenuItem.PopupDirection = RadDirection.Right;
			radMenuItem.ShowArrow = true;
			radMenu.Items.Add(radMenuItem);
			items = radMenuItem.Items;
		}
		else
		{
			items = radMenu.Items;
		}
		modMain.GetApplicationMenu(this, prefix, custommenufile, ref strMainMenuPath, ref strCustomMenuPath);
		if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0 || !File.Exists(strMainMenuPath))
		{
			if (isMainMenu)
			{
				RadMenuItem radMenuItem2 = new RadMenuItem(GetFormMessage("GRP_Users"));
				RadMenuItem radMenuItem3 = new RadMenuItem(GetFormMessage("Users"), new ActionClass("Mantis.LVision.Users", "frmSearchUsers"));
				radMenuItem3.Click += RibbonItemClickEvent;
				radMenuItem2.Items.Add(radMenuItem3);
				radMenuItem3 = new RadMenuItem(GetFormMessage("DefineModuleMenu"), new ActionClass("LVMain", "frmDefineMenu"));
				radMenuItem3.Click += RibbonItemClickEvent;
				radMenuItem2.Items.Add(radMenuItem3);
				items.Add(radMenuItem2);
			}
		}
		else
		{
			items.AddRange(RadMenuXML.LoadMenu(this, strMainMenuPath, RibbonItemClickEvent));
			if (isMainMenu)
			{
				m_LastKnownMainMenuFile = Path.GetFullPath(strMainMenuPath);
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
				RadMenu radMenu2 = new RadMenu();
				radMenu2.Items.AddRange(RadMenuXML.LoadMenu(this, strCustomMenuPath, RibbonItemClickEvent));
				radMenu.MergeMenu(radMenu2);
				if (isMainMenu)
				{
					m_LastKnownCustomMenuFile = Path.GetFullPath(strCustomMenuPath);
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
		if (items.Count > 0)
		{
			return radMenu.Items.ToArray();
		}
		return null;
	}

	private void ActivateLVForm(object sender, EventArgs e)
	{
		try
		{
			if (sender is LVBasicForm form)
			{
				LVDockManager.ActivateMdiChild(form);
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

	public static void InvokeCode(Control control, System.Action action)
	{
		if (control != null && control.InvokeRequired)
		{
			control.Invoke(action);
		}
		else
		{
			action();
		}
	}

	private void AfterLVInitialize(object sender, EventArgs e)
	{
		InvokeCode(this, [SpecialName] () =>
		{
			Telerik.WinControls.UI.Docking.DockPosition position = Telerik.WinControls.UI.Docking.DockPosition.Fill;
			try
			{
				RadForm radForm = sender as RadForm;
				Form form = sender as Form;
				if (radForm != null)
				{
					radForm.AllowTheming = false;
				}
				HostWindow hostWindow = frmMainBase.FindAncestor<HostWindow>((Control)sender);
				if (form != null)
				{
					if (!m_ReUsePosition)
					{
						if (!m_DockManagerLoading)
						{
							if (hostWindow != null)
							{
								DocumentTabStrip defaultDocumentTabStrip = LVDockManager.GetDefaultDocumentTabStrip(createNew: true);
								if (defaultDocumentTabStrip.TabStripElement.ItemFitMode != (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour)
								{
									defaultDocumentTabStrip.TabStripElement.ItemFitMode = (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour;
								}
								hostWindow.ToolTipText = hostWindow.Text;
								FormTypeAttribute attribute = default;
								if (form != null)
								{
									attribute = ExtendAttribute.GetAttribute<FormTypeAttribute>(form.GetType());
								}
								if (attribute != null)
								{
									position = (Telerik.WinControls.UI.Docking.DockPosition)attribute.FormPosition;
									if (attribute.FormDockState == Mantis.LVision.Win32.DockState.Docked)
									{
										LVDockManager.DockWindow(hostWindow, position);
									}
									else if (attribute.FormDockState == Mantis.LVision.Win32.DockState.Floating)
									{
										LVDockManager.FloatWindow(hostWindow);
									}
									else
									{
										LVDockManager.DockWindow(hostWindow, defaultDocumentTabStrip, position);
									}
								}
								else
								{
									LVDockManager.DockWindow(hostWindow, defaultDocumentTabStrip, position);
								}
								form.VisibleChanged += formShow;
							}
						}
						else if (hostWindow != null)
						{
							form.VisibleChanged += formShow;
						}
					}
					else
					{
						if (m_ReUseDockTabStrip != null)
						{
							LVDockManager.DockWindow(hostWindow, m_ReUseDockTabStrip, Telerik.WinControls.UI.Docking.DockPosition.Fill);
							m_ReUseDockTabStrip = null;
						}
						else if (!m_FloatBounds.IsEmpty)
						{
							LVDockManager.FloatWindow(hostWindow, m_FloatBounds);
						}
						else
						{
							LVDockManager.DockWindow(hostWindow, m_TempWindow, Telerik.WinControls.UI.Docking.DockPosition.Fill);
						}
						if (m_TempWindow != null)
						{
							m_TempWindow.Close();
						}
						m_TempWindow = null;
						m_FloatBounds = Rectangle.Empty;
						m_ReUsePosition = false;
						form.VisibleChanged += formShow;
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
		});
	}

	private void formShow(object sender, EventArgs e)
	{
		try
		{
			if (sender is Form form)
			{
				Control nextControl = form.GetNextControl(null, forward: true);
				if (nextControl != null)
				{
					nextControl.Focus();
				}
				else
				{
					form.Focus();
				}
				form.VisibleChanged -= formShow;
			}
			else if (sender is Form)
			{
				((Form)sender).Focus();
				((Form)sender).VisibleChanged -= formShow;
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

	private void DisposeLVForm(object sender, EventArgs e)
	{
	}

	internal override void MdiControllerFormClose(object sender, FormEventArgs e)
	{
		if (InvokeRequired)
		{
			Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
			{
				MdiControllerFormClose(RuntimeHelpers.GetObjectValue(sender), e);
			}));
			return;
		}
		try
		{
			DockWindow dockWindow = ControlHelper.FindAncestor<DockWindow>(e.Form);
			if (dockWindow != null && dockWindow.DockManager == LVDockManager)
			{
				LVDockManager.CloseWindow(dockWindow);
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

	private void LVFormSwitch(LVBasicForm sender, FormSwitchEventArgs e)
	{
		HostWindow hostWindow = frmMainBase.FindAncestor<HostWindow>(sender);
	}

	internal override void MdiControllerFormRegistered(object sender, FormEventArgs e)
	{
		try
		{
			if (m_DockManagerLoading)
			{
				return;
			}
			Size size = e.Form.Size;
			e.Form.Padding = new Padding(1);
			LVBasicForm lVBasicForm = e.Form as LVBasicForm;
			if (lVBasicForm != null)
			{
				lVBasicForm.ActivatingForm += ActivateLVForm;
				lVBasicForm.AfterInitialize += AfterLVInitialize;
				lVBasicForm.FormSwitch += LVFormSwitch;
			}
			FormTypeAttribute attribute = ExtendAttribute.GetAttribute<FormTypeAttribute>(e.Form.GetType());
			HostWindow hostWindow = default;
			try
			{
				hostWindow = new HostWindow(e.Form, DockType.ToolWindow);
				if (attribute != null && attribute.FormImage != null)
				{
					hostWindow.Image = attribute.FormImage;
				}
				else if (lVBasicForm != null && lVBasicForm.SecurityCode != null && MainToolbars.SecurityCodes.ContainsKey(lVBasicForm.SecurityCode))
				{
					hostWindow.Image = MainToolbars.ImageProvider.get_ImageList(ImageSizeEnum.Small).Images[MainToolbars.SecurityCodes[lVBasicForm.SecurityCode]];
				}
				if (hostWindow.Image == null)
				{
					hostWindow.Image = GetImage(e.Form.Icon, new Size(16, 16));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex);
				if (e.Form != null)
				{
					e.Form.Close();
				}
				ProjectData.ClearProjectError();
			}
			hostWindow.DefaultFloatingSize = size;
			hostWindow.CloseAction = DockWindowCloseAction.CloseAndDispose;
			if (InInsertMdiChildren || lVBasicForm == null)
			{
				AfterLVInitialize(e.Form, EventArgs.Empty);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception pex2 = ex2;
			CException.Message(pex2);
			ProjectData.ClearProjectError();
		}
	}

	internal override void MdiControllerFormTextChanged(object sender, FormEventArgs e)
	{
		try
		{
			DockWindow dockWindow = ControlHelper.FindAncestor<DockWindow>(e.Form);
			if (dockWindow != null)
			{
				dockWindow.Text = e.Form.Text;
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

	private void LVDockManager_DockWindowClosing(object sender, DockWindowCancelEventArgs e)
	{
		try
		{
			if (frmMainBase.FindDescendant<Form>(e.NewWindow) is LVBasicForm lVBasicForm)
			{
				MdiController.OnMdiChildClosing(lVBasicForm, e);
				if (!e.Cancel && Operators.CompareString(e.NewWindow.Name, "LVisionTools", TextCompare: false) != 0)
				{
					lVBasicForm.ActivatingForm -= ActivateLVForm;
					lVBasicForm.AfterInitialize -= AfterLVInitialize;
					lVBasicForm.FormSwitch -= LVFormSwitch;
				}
			}
			else
			{
				Form form = frmMainBase.FindDescendant<Form>(e.NewWindow);
				MdiController.OnMdiChildClosing(form, e);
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

	private void frmMain_Closed(object sender, EventArgs e)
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

	private void frmMain_Closing(object sender, CancelEventArgs e)
	{
		try
		{
			if (MdiChildren.Length > 0 && NewLateBinding.LateGet(FormParameters, null, "Item", new object[1] { "ConfirmApplicationExit" }, null, null, null) != null && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(FormParameters, null, "Item", new object[1] { "ConfirmApplicationExit" }, null, null, null), 1, TextCompare: false) && MessageBox.Show(GetFormMessage("ConfirmExit"), Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				e.Cancel = true;
			}
			else if (!e.Cancel)
			{
				SaveDocking("docking." + UserName + ".bin", e);
				if (!e.Cancel)
				{
					CustomizeToolStrip1.Save();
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

	private void SaveDocking(string filename, CancelEventArgs e)
	{
		string text = "";
		if (!SaveLayout)
		{
			List<DockWindow> list = new List<DockWindow>();
			foreach (DockWindow dockWindow6 in LVDockManager.DockWindows)
			{
				if (string.Compare(dockWindow6.Name, "LVisionTools") != 0)
				{
					list.Add(dockWindow6);
				}
			}
			while (list.Count > 0)
			{
				DockWindow dockWindow2 = list.First();
				list.RemoveAt(0);
				dockWindow2.Close();
				if (!dockWindow2.IsDisposed)
				{
					e.Cancel = true;
					return;
				}
				dockWindow2.Dispose();
			}
		}
		if (!Path.IsPathRooted(filename))
		{
			filename = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + Conversions.ToString(Path.DirectorySeparatorChar) + "LVision" + Conversions.ToString(Path.DirectorySeparatorChar) + filename;
		}
		if (File.Exists(filename))
		{
			File.Delete(filename);
		}
		if (frmMainBase.ResetDockFile)
		{
			return;
		}
		FileStream fileStream = File.Create(filename);
		MemoryStream memoryStream = new MemoryStream();
		LVDockManager.SaveToXml(memoryStream);
		foreach (DockWindow dockWindow7 in LVDockManager.DockWindows)
		{
			if (string.Compare(dockWindow7.Name, "LVisionTools") != 0)
			{
				if (text.Length > 0)
				{
					text += "|";
				}
				if (dockWindow7.Controls[0] is LVBasicForm)
				{
					text = text + dockWindow7.Name + "!" + ((LVBasicForm)dockWindow7.Controls[0]).GetIdentity();
				}
			}
		}
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		string s = Convert.ToBase64String(bytes);
		string s2 = Convert.ToBase64String(memoryStream.ToArray());
		byte[] bytes2 = Encoding.ASCII.GetBytes(s2);
		byte[] bytes3 = Encoding.ASCII.GetBytes(s);
		fileStream.Write(BitConverter.GetBytes(bytes2.Length), 0, 4);
		fileStream.Write(BitConverter.GetBytes(bytes3.Length), 0, 4);
		fileStream.Write(bytes2, 0, bytes2.Length);
		fileStream.Write(bytes3, 0, bytes3.Length);
		fileStream.Close();
		if (!SaveLayout)
		{
			return;
		}
		List<DockWindow> list2 = new List<DockWindow>();
		foreach (DockWindow dockWindow8 in LVDockManager.DockWindows)
		{
			if (string.Compare(dockWindow8.Name, "LVisionTools") != 0)
			{
				list2.Add(dockWindow8);
			}
		}
		while (list2.Count > 0)
		{
			DockWindow dockWindow5 = list2.First();
			list2.RemoveAt(0);
			dockWindow5.Close();
			if (!dockWindow5.IsDisposed)
			{
				e.Cancel = true;
				break;
			}
			dockWindow5.Dispose();
		}
	}

	private void LoadDocking(string filename)
	{
		if (!Path.IsPathRooted(filename))
		{
			filename = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + Conversions.ToString(Path.DirectorySeparatorChar) + "LVision" + Conversions.ToString(Path.DirectorySeparatorChar) + filename;
		}
		if (!File.Exists(filename))
		{
			return;
		}
		MemoryStream memoryStream = new MemoryStream();
		FileStream fileStream = File.OpenRead(filename);
		byte[] array = new byte[4];
		fileStream.Read(array, 0, 4);
		int num = BitConverter.ToInt32(array, 0);
		array = new byte[4];
		fileStream.Read(array, 0, 4);
		int num2 = BitConverter.ToInt32(array, 0);
		checked
		{
			array = new byte[num - 1 + 1];
			fileStream.Read(array, 0, num);
			array = Convert.FromBase64String(Encoding.ASCII.GetString(array));
			memoryStream.Write(array, 0, array.Length);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			array = new byte[num2 - 1 + 1];
			fileStream.Read(array, 0, num2);
			fileStream.Close();
			string text = Encoding.ASCII.GetString(Convert.FromBase64String(Encoding.ASCII.GetString(array)));
			if (text.Length > 0)
			{
				string[] array2 = text.Split('|');
				string[] array3 = array2;
				foreach (string text2 in array3)
				{
					if (!m_DockManagerLoadForms.Contains(text2.Split('!')[0]))
					{
						m_DockManagerLoadForms.Add(text2.Split('!')[0], text2.Split('!')[1]);
					}
				}
			}
			try
			{
				LVDockManager.LoadFromXml(memoryStream);
				memoryStream.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				memoryStream?.Close();
				File.Delete(filename);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmMainNew_Load(object sender, EventArgs e)
	{
		try
		{
			ThemeInit();
			MyShowMenu();
			if (LVDockManager.AutoDetectMdiChildren)
			{
				LVDockManager.AutoDetectMdiChildren = false;
			}
			m_DockManagerLoading = true;
			LoadDocking("docking." + UserName + ".bin");
			if (LVDockManager.AutoDetectMdiChildren)
			{
				LVDockManager.AutoDetectMdiChildren = false;
			}
			if (LVDockManager.MdiChildrenDockType == DockType.ToolWindow)
			{
				LVDockManager.MdiChildrenDockType = DockType.Document;
			}
			if (LVDockManager.DocumentManager.DocumentInsertOrder == DockWindowInsertOrder.InFront)
			{
				LVDockManager.DocumentManager.DocumentInsertOrder = DockWindowInsertOrder.ToBack;
			}
			LVDockManager.ShowDocumentCloseButton = frmMainBase.Settings.Settings.ShowDocumentCloseButton;
			LVDockManager.DragDropMode = DragDropMode.Preview;
			m_DockManagerLoading = false;
			Splasher.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			m_DockManagerLoading = false;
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
			object mainMenuStrip = MainMenuStrip;
			MainMenuStrip = null;
			MainMenuStrip = (MenuStrip)mainMenuStrip;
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

	private void LVDockManager_DockWindowAdded(object sender, DockWindowEventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		if (!m_DockManagerLoading)
		{
			return;
		}
		try
		{
			if (m_DockManagerLoadForms.Contains(e.DockWindow.Name))
			{
				Regex regex = new Regex("{type:(?'type'.*)}{id:(?'id'.*)}{constructparamtype:(?'constructparamtype'.*)}{constructparam:(?'constructparam'.*)}");
				string input = Conversions.ToString(m_DockManagerLoadForms[e.DockWindow.Name]);
				Match match = regex.Match(input);
				if (match.Success)
				{
					string assemblyName = match.Groups["type"].Value.Split('@')[0];
					string typeName = match.Groups["type"].Value.Split('@')[1];
					int id = int.Parse(match.Groups["id"].Value);
					string value = match.Groups["constructparam"].Value;
					string value2 = match.Groups["constructparamtype"].Value;
					object objectValue = default;
					if (!string.IsNullOrEmpty(value))
					{
						MemoryStream memoryStream = new MemoryStream();
						Type type = Type.GetType(value2);
						XmlSerializer xmlSerializer = new XmlSerializer(type);
						byte[] array = Convert.FromBase64String(value);
						memoryStream.Write(array, 0, array.Length);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						objectValue = RuntimeHelpers.GetObjectValue(xmlSerializer.Deserialize(memoryStream));
					}
					LVBasicForm lVBasicForm = controlRoutines.CreateFormFromAssembly(this, assemblyName, typeName, id, AllowMultiple: false, RuntimeHelpers.GetObjectValue(objectValue));
					if (lVBasicForm != null)
					{
						e.DockWindow.Visible = false;
						lVBasicForm.AllowTheming = false;
						((HostWindow)e.DockWindow).LoadContent(lVBasicForm);
						lVBasicForm.ActivatingForm += ActivateLVForm;
						lVBasicForm.AfterInitialize += AfterLVInitialize;
						lVBasicForm.Disposed += DisposeLVForm;
						controlRoutines.InitializeForm(lVBasicForm);
						lVBasicForm.Show();
						e.DockWindow.Visible = true;
					}
				}
			}
			else if (Operators.CompareString(e.DockWindow.Name, "LVisionTools", TextCompare: false) == 0)
			{
				e.DockWindow.Controls.Add(LVRadRibbonBar);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowHideTools(object sender)
	{
		if (LVisionTools.DockState == Telerik.WinControls.UI.Docking.DockState.Hidden)
		{
			LVisionTools.Show();
		}
		else
		{
			LVisionTools.Hide();
		}
	}

	private void LVDockManager_DockStateChanged(object sender, DockWindowEventArgs e)
	{
		if (e.DockWindow == LVisionTools)
		{
			if (e.DockWindow.DockState == Telerik.WinControls.UI.Docking.DockState.Hidden)
			{
				m_LVisionToolsMenuItem.IsChecked = false;
			}
			else
			{
				m_LVisionToolsMenuItem.IsChecked = true;
			}
		}
	}

	private void RibbonItemClickEvent(object sender, EventArgs e)
	{
		ActionClass actionClass = ((RadItem)sender).Tag as ActionClass;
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
				controlRoutines.ShowFormFromAssembly(this, actionClass.AssemblyName, actionClass.TypeName, 0, null, actionClass.AllowMultiple, actionClass.ConstructParam);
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

	private void MenuOptionsClick(object sender, EventArgs e)
	{
		ShowOptionsForm();
	}

	private void LvRibbonBar_ExitButton_Click(object sender, EventArgs e)
	{
		Close();
	}

	protected override void OnSettingChanged(object sender, SettingChangedEventArgs<string> e)
	{
		if (Operators.CompareString(e.SettingName, "DocumentTabBehaviour", TextCompare: false) == 0)
		{
			foreach (object dockWindow in LVDockManager.DockWindows)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(dockWindow);
				if (objectValue is HostWindow hostWindow)
				{
					RadPageViewStripElement radPageViewStripElement = ((DocumentTabStrip)hostWindow.Parent).RootElement.FindDescendant<RadPageViewStripElement>();
					if (radPageViewStripElement != null && radPageViewStripElement.ItemFitMode != (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour)
					{
						radPageViewStripElement.ItemFitMode = (StripViewItemFitMode)frmMainBase.Settings.Settings.DocumentTabBehaviour;
					}
				}
			}
		}
		if (Operators.CompareString(e.SettingName, "ShowDocumentCloseButton", TextCompare: false) == 0)
		{
			LVDockManager.ShowDocumentCloseButton = frmMainBase.Settings.Settings.ShowDocumentCloseButton;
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

	private void OnThemeChange(object sender, EventArgs e)
	{
		if (LVisionTheme1.Theme == AvailableThemes.VisualStudio2012Dark)
		{
			LVCheckBox.OverrideTextColor = Control.DefaultForeColor;
			LVLabel.OverrideTextColor = Control.DefaultForeColor;
			LVGroupBox.OverrideTextColor = Control.DefaultForeColor;
		}
		else
		{
			LVCheckBox.OverrideTextColor = null;
			LVLabel.OverrideTextColor = null;
			LVGroupBox.OverrideTextColor = null;
		}
	}

	public override void Init()
	{
		List<LVMessage> list = new List<LVMessage>();
		string mainMenu = "WMS";
		try
		{
			base.Init();
			LVisionTheme1.ThemeChange += OnThemeChange;
			ContextMenuService service = LVDockManager.GetService<ContextMenuService>();
			service.ContextMenuDisplaying += [SpecialName] (object sender, ContextMenuDisplayingEventArgs e) =>
			{
				if ((e.DockWindow == null || Operators.CompareString(e.DockWindow.Name, "LVisionTools", TextCompare: false) != 0) && e.MenuType == ContextMenuType.DockWindow)
				{
					foreach (RadMenuItemBase menuItem in e.MenuItems)
					{
						if (Operators.CompareString(menuItem.Name, "Hidden", TextCompare: false) == 0)
						{
							menuItem.Visibility = ElementVisibility.Collapsed;
							break;
						}
					}
				}
			};
			WsUsers wsUsers = new WsUsers();
			DataSet dataSet = wsUsers.OpenModule(this);
			DataRow[] array = dataSet.Tables[0].Select("mod_InstalledLED=1");
			foreach (DataRow dataRow in array)
			{
				list.Add(new LVMessage(Conversions.ToString(dataRow["mod_MessageCode"])));
				m_AvailableModules.Add(Conversions.ToString(dataRow["mod_ShortName"]), dataRow);
			}
			Visible = false;
			list.AddRange(new LVMessage[42]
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
				new LVMessage("MENU_LicenceKey"),
				new LVMessage("MENU_ABOUT"),
				new LVMessage("MSG_NoAccessToForm"),
				new LVMessage("User"),
				new LVMessage("Users"),
				new LVMessage("GRP_Users"),
				new LVMessage("DefineModuleMenu"),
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
			InitRibbonBar();
			LoadParameters();
			if (Operators.CompareString(StartupMenu, "", TextCompare: false) != 0 && (StartupMenu.StartsWith("menu-") || StartupMenu.StartsWith("custom-")) && StartupMenu.EndsWith(".xml"))
			{
				mainMenu = StartupMenu.Split('-')[1].Split('.')[0];
			}
			SetMainMenu(mainMenu);
			if (Operators.CompareString(BackgroundImageFile, string.Empty, TextCompare: false) != 0 && File.Exists(BackgroundImageFile))
			{
				BackgroundImage = Image.FromFile(BackgroundImageFile);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			Close();
			ProjectData.ClearProjectError();
		}
	}

	public override void RefreshMenu()
	{
		string text = "WMS";
		string text2 = "";
		if (Operators.CompareString(m_LastKnownMainMenuFile, string.Empty, TextCompare: false) != 0)
		{
			FileInfo fileInfo = new FileInfo(m_LastKnownMainMenuFile);
			text2 = fileInfo.Name;
			if ((text2.StartsWith("menu-") || text2.StartsWith("custom-")) && text2.EndsWith(".xml"))
			{
				text = text2.Split('-')[1].Split('.')[0];
				SetMainMenu(text);
			}
		}
	}
}
