using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Data;

namespace LVMain;

internal class frmUIOptions : LVBasicForm
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlBottom")]
	private RadPanel _pnlBottom;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private RadButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private RadButton _btnCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pageUserInterfaceOptions")]
	private RadPageViewPage _pageUserInterfaceOptions;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUIType")]
	private RadLabel _lblUIType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cbUIType")]
	private RadDropDownList _cbUIType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkUseRibbon")]
	private RadCheckBox _chkUseRibbon;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkSaveLayout")]
	private RadCheckBox _chkSaveLayout;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkTabsMax")]
	private RadCheckBox _chkTabsMax;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pageViewOptions")]
	private RadPageView _pageViewOptions;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAvailableThemes")]
	private RadLabel _lblAvailableThemes;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("themeCombo")]
	private RadDropDownList _themeCombo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMaximumHistory")]
	private RadLabel _lblMaximumHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("seMaximumHistory")]
	private RadSpinEditor _seMaximumHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAeroMode")]
	private RadCheckBox _chkAeroMode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReset")]
	private RadButton _btnReset;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDocumentTabBehaviour")]
	private RadLabel _lblDocumentTabBehaviour;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cbDocumentTabBehaviour")]
	private RadDropDownList _cbDocumentTabBehaviour;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCloseButton")]
	private RadCheckBox _chkCloseButton;

	private AvailableThemes m_InitialTheme;

	private StringKeyValuePairSettingsManager<LVInterfaceSettingClass> m_Settings;

	private bool m_InitDone;

	private Dictionary<int, AvailableThemes> m_Themes;

	internal virtual RadPanel pnlBottom
	{
		[CompilerGenerated]
		get
		{
			return _pnlBottom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlBottom = value;
		}
	}

	internal virtual RadButton btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnOK_Click;
			RadButton radButton = _btnOK;
			if (radButton != null)
			{
				radButton.Click -= value2;
			}
			_btnOK = value;
			radButton = _btnOK;
			if (radButton != null)
			{
				radButton.Click += value2;
			}
		}
	}

	internal virtual RadButton btnCancel
	{
		[CompilerGenerated]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCancel_Click;
			RadButton radButton = _btnCancel;
			if (radButton != null)
			{
				radButton.Click -= value2;
			}
			_btnCancel = value;
			radButton = _btnCancel;
			if (radButton != null)
			{
				radButton.Click += value2;
			}
		}
	}

	internal virtual RadPageViewPage pageUserInterfaceOptions
	{
		[CompilerGenerated]
		get
		{
			return _pageUserInterfaceOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pageUserInterfaceOptions = value;
		}
	}

	internal virtual RadLabel lblUIType
	{
		[CompilerGenerated]
		get
		{
			return _lblUIType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUIType = value;
		}
	}

	internal virtual RadDropDownList cbUIType
	{
		[CompilerGenerated]
		get
		{
			return _cbUIType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Telerik.WinControls.UI.Data.PositionChangedEventHandler value2 = cbUIType_SelectedIndexChanged;
			RadDropDownList radDropDownList = _cbUIType;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedIndexChanged -= value2;
			}
			_cbUIType = value;
			radDropDownList = _cbUIType;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual RadCheckBox chkUseRibbon
	{
		[CompilerGenerated]
		get
		{
			return _chkUseRibbon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			StateChangedEventHandler value2 = chkUseRibbon_ToggleStateChanged;
			RadCheckBox radCheckBox = _chkUseRibbon;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged -= value2;
			}
			_chkUseRibbon = value;
			radCheckBox = _chkUseRibbon;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged += value2;
			}
		}
	}

	internal virtual RadCheckBox chkSaveLayout
	{
		[CompilerGenerated]
		get
		{
			return _chkSaveLayout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			StateChangedEventHandler value2 = chkSaveLayout_ToggleStateChanged;
			RadCheckBox radCheckBox = _chkSaveLayout;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged -= value2;
			}
			_chkSaveLayout = value;
			radCheckBox = _chkSaveLayout;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged += value2;
			}
		}
	}

	internal virtual RadCheckBox chkTabsMax
	{
		[CompilerGenerated]
		get
		{
			return _chkTabsMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			StateChangedEventHandler value2 = chkTabsMax_ToggleStateChanged;
			RadCheckBox radCheckBox = _chkTabsMax;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged -= value2;
			}
			_chkTabsMax = value;
			radCheckBox = _chkTabsMax;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged += value2;
			}
		}
	}

	internal virtual RadPageView pageViewOptions
	{
		[CompilerGenerated]
		get
		{
			return _pageViewOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pageViewOptions = value;
		}
	}

	internal virtual RadLabel lblAvailableThemes
	{
		[CompilerGenerated]
		get
		{
			return _lblAvailableThemes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAvailableThemes = value;
		}
	}

	internal virtual RadDropDownList themeCombo
	{
		[CompilerGenerated]
		get
		{
			return _themeCombo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Telerik.WinControls.UI.Data.PositionChangedEventHandler value2 = themeCombo_SelectedIndexChanged;
			RadDropDownList radDropDownList = _themeCombo;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedIndexChanged -= value2;
			}
			_themeCombo = value;
			radDropDownList = _themeCombo;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual RadLabel lblMaximumHistory
	{
		[CompilerGenerated]
		get
		{
			return _lblMaximumHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMaximumHistory = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[CompilerGenerated]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual RadSpinEditor seMaximumHistory
	{
		[CompilerGenerated]
		get
		{
			return _seMaximumHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_seMaximumHistory = value;
		}
	}

	internal virtual RadCheckBox chkAeroMode
	{
		[CompilerGenerated]
		get
		{
			return _chkAeroMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			StateChangedEventHandler value2 = chkAeroMode_ToggleStateChanged;
			RadCheckBox radCheckBox = _chkAeroMode;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged -= value2;
			}
			_chkAeroMode = value;
			radCheckBox = _chkAeroMode;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged += value2;
			}
		}
	}

	internal virtual RadButton btnReset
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
			RadButton radButton = _btnReset;
			if (radButton != null)
			{
				radButton.Click -= value2;
			}
			_btnReset = value;
			radButton = _btnReset;
			if (radButton != null)
			{
				radButton.Click += value2;
			}
		}
	}

	internal virtual RadLabel lblDocumentTabBehaviour
	{
		[CompilerGenerated]
		get
		{
			return _lblDocumentTabBehaviour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDocumentTabBehaviour = value;
		}
	}

	internal virtual RadDropDownList cbDocumentTabBehaviour
	{
		[CompilerGenerated]
		get
		{
			return _cbDocumentTabBehaviour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cbDocumentTabBehaviour_SelectedValueChanged;
			RadDropDownList radDropDownList = _cbDocumentTabBehaviour;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedValueChanged -= value2;
			}
			_cbDocumentTabBehaviour = value;
			radDropDownList = _cbDocumentTabBehaviour;
			if (radDropDownList != null)
			{
				radDropDownList.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual RadCheckBox chkCloseButton
	{
		[CompilerGenerated]
		get
		{
			return _chkCloseButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			StateChangedEventHandler value2 = chkTabsMax_ToggleStateChanged;
			StateChangedEventHandler value3 = chkCloseButton_ToggleStateChanged;
			RadCheckBox radCheckBox = _chkCloseButton;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged -= value2;
				radCheckBox.ToggleStateChanged -= value3;
			}
			_chkCloseButton = value;
			radCheckBox = _chkCloseButton;
			if (radCheckBox != null)
			{
				radCheckBox.ToggleStateChanged += value2;
				radCheckBox.ToggleStateChanged += value3;
			}
		}
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmUIOptions));
		this._pageViewOptions = new Telerik.WinControls.UI.RadPageView();
		this._pageUserInterfaceOptions = new Telerik.WinControls.UI.RadPageViewPage();
		this._lblDocumentTabBehaviour = new Telerik.WinControls.UI.RadLabel();
		this._cbDocumentTabBehaviour = new Telerik.WinControls.UI.RadDropDownList();
		this._seMaximumHistory = new Telerik.WinControls.UI.RadSpinEditor();
		this._TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this._lblUIType = new Telerik.WinControls.UI.RadLabel();
		this._lblAvailableThemes = new Telerik.WinControls.UI.RadLabel();
		this._cbUIType = new Telerik.WinControls.UI.RadDropDownList();
		this._themeCombo = new Telerik.WinControls.UI.RadDropDownList();
		this._lblMaximumHistory = new Telerik.WinControls.UI.RadLabel();
		this._chkAeroMode = new Telerik.WinControls.UI.RadCheckBox();
		this._chkCloseButton = new Telerik.WinControls.UI.RadCheckBox();
		this._chkTabsMax = new Telerik.WinControls.UI.RadCheckBox();
		this._chkSaveLayout = new Telerik.WinControls.UI.RadCheckBox();
		this._chkUseRibbon = new Telerik.WinControls.UI.RadCheckBox();
		this._pnlBottom = new Telerik.WinControls.UI.RadPanel();
		this._btnReset = new Telerik.WinControls.UI.RadButton();
		this._btnOK = new Telerik.WinControls.UI.RadButton();
		this._btnCancel = new Telerik.WinControls.UI.RadButton();
		((System.ComponentModel.ISupportInitialize)this._pageViewOptions).BeginInit();
		this._pageViewOptions.SuspendLayout();
		this._pageUserInterfaceOptions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lblDocumentTabBehaviour).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._cbDocumentTabBehaviour).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._seMaximumHistory).BeginInit();
		this._TableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lblUIType).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._lblAvailableThemes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._cbUIType).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._themeCombo).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._lblMaximumHistory).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._chkAeroMode).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._chkCloseButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._chkTabsMax).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._chkSaveLayout).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._chkUseRibbon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._pnlBottom).BeginInit();
		this._pnlBottom.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._btnReset).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._btnOK).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._btnCancel).BeginInit();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._pageViewOptions.Controls.Add(this._pageUserInterfaceOptions);
		this._pageViewOptions.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pageViewOptions.Location = new System.Drawing.Point(5, 5);
		this._pageViewOptions.Name = "pageViewOptions";
		this._pageViewOptions.Padding = new System.Windows.Forms.Padding(5);
		this._pageViewOptions.RootElement.Padding = new System.Windows.Forms.Padding(5);
		this._pageViewOptions.SelectedPage = this._pageUserInterfaceOptions;
		this._pageViewOptions.Size = new System.Drawing.Size(482, 295);
		this._pageViewOptions.TabIndex = 0;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._pageViewOptions.GetChildAt(0)).StripButtons = Telerik.WinControls.UI.StripViewButtons.None;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._pageViewOptions.GetChildAt(0)).StripAlignment = Telerik.WinControls.UI.StripViewAlignment.Left;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._pageViewOptions.GetChildAt(0)).ItemContentOrientation = Telerik.WinControls.UI.PageViewContentOrientation.Horizontal;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._pageViewOptions.GetChildAt(0)).Padding = new System.Windows.Forms.Padding(5);
		this._pageUserInterfaceOptions.Controls.Add(this._lblDocumentTabBehaviour);
		this._pageUserInterfaceOptions.Controls.Add(this._cbDocumentTabBehaviour);
		this._pageUserInterfaceOptions.Controls.Add(this._seMaximumHistory);
		this._pageUserInterfaceOptions.Controls.Add(this._TableLayoutPanel1);
		this._pageUserInterfaceOptions.Controls.Add(this._lblMaximumHistory);
		this._pageUserInterfaceOptions.Controls.Add(this._chkAeroMode);
		this._pageUserInterfaceOptions.Controls.Add(this._chkCloseButton);
		this._pageUserInterfaceOptions.Controls.Add(this._chkTabsMax);
		this._pageUserInterfaceOptions.Controls.Add(this._chkSaveLayout);
		this._pageUserInterfaceOptions.Controls.Add(this._chkUseRibbon);
		this._pageUserInterfaceOptions.Description = "";
		this._pageUserInterfaceOptions.Location = new System.Drawing.Point(94, 10);
		this._pageUserInterfaceOptions.Name = "pageUserInterfaceOptions";
		this._pageUserInterfaceOptions.Size = new System.Drawing.Size(378, 275);
		this._pageUserInterfaceOptions.Text = "User Interface";
		this._pageUserInterfaceOptions.Title = "User interface";
		this._lblDocumentTabBehaviour.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lblDocumentTabBehaviour.Location = new System.Drawing.Point(3, 179);
		this._lblDocumentTabBehaviour.Name = "lblDocumentTabBehaviour";
		this._lblDocumentTabBehaviour.Size = new System.Drawing.Size(126, 18);
		this._lblDocumentTabBehaviour.TabIndex = 17;
		this._lblDocumentTabBehaviour.Text = "DocumentTabBehaviour";
		this._cbDocumentTabBehaviour.DropDownAnimationEnabled = true;
		this._cbDocumentTabBehaviour.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
		this._cbDocumentTabBehaviour.Location = new System.Drawing.Point(3, 203);
		this._cbDocumentTabBehaviour.MaxDropDownItems = 0;
		this._cbDocumentTabBehaviour.Name = "cbDocumentTabBehaviour";
		this._cbDocumentTabBehaviour.ShowImageInEditorArea = true;
		this._cbDocumentTabBehaviour.Size = new System.Drawing.Size(183, 20);
		this._cbDocumentTabBehaviour.TabIndex = 16;
		this._seMaximumHistory.Location = new System.Drawing.Point(3, 253);
		this._seMaximumHistory.Name = "seMaximumHistory";
		this._seMaximumHistory.RightMouseButtonReset = true;
		this._seMaximumHistory.RootElement.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
		this._seMaximumHistory.ShowBorder = true;
		this._seMaximumHistory.Size = new System.Drawing.Size(88, 20);
		this._seMaximumHistory.TabIndex = 15;
		this._seMaximumHistory.TabStop = false;
		this._TableLayoutPanel1.ColumnCount = 2;
		this._TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this._TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this._TableLayoutPanel1.Controls.Add(this._lblUIType, 0, 0);
		this._TableLayoutPanel1.Controls.Add(this._lblAvailableThemes, 1, 0);
		this._TableLayoutPanel1.Controls.Add(this._cbUIType, 0, 1);
		this._TableLayoutPanel1.Controls.Add(this._themeCombo, 1, 1);
		this._TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
		this._TableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this._TableLayoutPanel1.Name = "TableLayoutPanel1";
		this._TableLayoutPanel1.RowCount = 2;
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.08333f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.91667f));
		this._TableLayoutPanel1.Size = new System.Drawing.Size(378, 53);
		this._TableLayoutPanel1.TabIndex = 14;
		this._lblUIType.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblUIType.Location = new System.Drawing.Point(3, 3);
		this._lblUIType.Name = "lblUIType";
		this._lblUIType.Size = new System.Drawing.Size(183, 21);
		this._lblUIType.TabIndex = 1;
		this._lblUIType.Text = "User interface type";
		this._lblAvailableThemes.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblAvailableThemes.Location = new System.Drawing.Point(192, 3);
		this._lblAvailableThemes.Name = "lblAvailableThemes";
		this._lblAvailableThemes.Size = new System.Drawing.Size(183, 21);
		this._lblAvailableThemes.TabIndex = 11;
		this._lblAvailableThemes.Text = "AvailableThemes";
		this._cbUIType.Dock = System.Windows.Forms.DockStyle.Fill;
		this._cbUIType.DropDownAnimationEnabled = true;
		this._cbUIType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
		this._cbUIType.Location = new System.Drawing.Point(3, 30);
		this._cbUIType.MaxDropDownItems = 0;
		this._cbUIType.Name = "cbUIType";
		this._cbUIType.ShowImageInEditorArea = true;
		this._cbUIType.Size = new System.Drawing.Size(183, 20);
		this._cbUIType.TabIndex = 0;
		this._themeCombo.Dock = System.Windows.Forms.DockStyle.Fill;
		this._themeCombo.DropDownAnimationEnabled = true;
		this._themeCombo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
		this._themeCombo.Location = new System.Drawing.Point(192, 30);
		this._themeCombo.MaxDropDownItems = 0;
		this._themeCombo.Name = "themeCombo";
		this._themeCombo.ShowImageInEditorArea = true;
		this._themeCombo.Size = new System.Drawing.Size(183, 20);
		this._themeCombo.TabIndex = 10;
		this._lblMaximumHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._lblMaximumHistory.Location = new System.Drawing.Point(3, 229);
		this._lblMaximumHistory.Name = "lblMaximumHistory";
		this._lblMaximumHistory.Size = new System.Drawing.Size(91, 18);
		this._lblMaximumHistory.TabIndex = 13;
		this._lblMaximumHistory.Text = "MaximumHistory";
		this._chkAeroMode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkAeroMode.Location = new System.Drawing.Point(3, 59);
		this._chkAeroMode.Name = "chkAeroMode";
		this._chkAeroMode.Size = new System.Drawing.Size(76, 18);
		this._chkAeroMode.TabIndex = 2;
		this._chkAeroMode.Text = "Aero mode";
		this._chkCloseButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkCloseButton.Enabled = false;
		this._chkCloseButton.Location = new System.Drawing.Point(3, 155);
		this._chkCloseButton.Name = "chkCloseButton";
		this._chkCloseButton.Size = new System.Drawing.Size(167, 18);
		this._chkCloseButton.TabIndex = 2;
		this._chkCloseButton.Text = "Show document close button";
		this._chkTabsMax.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkTabsMax.Enabled = false;
		this._chkTabsMax.Location = new System.Drawing.Point(3, 131);
		this._chkTabsMax.Name = "chkTabsMax";
		this._chkTabsMax.Size = new System.Drawing.Size(110, 18);
		this._chkTabsMax.TabIndex = 2;
		this._chkTabsMax.Text = "Tabs on maximize";
		this._chkSaveLayout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkSaveLayout.Location = new System.Drawing.Point(3, 107);
		this._chkSaveLayout.Name = "chkSaveLayout";
		this._chkSaveLayout.Size = new System.Drawing.Size(122, 18);
		this._chkSaveLayout.TabIndex = 2;
		this._chkSaveLayout.Text = "Keep forms on close";
		this._chkUseRibbon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkUseRibbon.Location = new System.Drawing.Point(3, 83);
		this._chkUseRibbon.Name = "chkUseRibbon";
		this._chkUseRibbon.Size = new System.Drawing.Size(90, 18);
		this._chkUseRibbon.TabIndex = 2;
		this._chkUseRibbon.Text = "Enable ribbon";
		this._pnlBottom.Controls.Add(this._btnReset);
		this._pnlBottom.Controls.Add(this._btnOK);
		this._pnlBottom.Controls.Add(this._btnCancel);
		this._pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._pnlBottom.Location = new System.Drawing.Point(5, 300);
		this._pnlBottom.Name = "pnlBottom";
		this._pnlBottom.Size = new System.Drawing.Size(482, 37);
		this._pnlBottom.TabIndex = 1;
		this._btnReset.AutoSize = true;
		this._btnReset.Location = new System.Drawing.Point(5, 7);
		this._btnReset.MinimumSize = new System.Drawing.Size(50, 24);
		this._btnReset.Name = "btnReset";
		this._btnReset.RootElement.MinSize = new System.Drawing.Size(50, 24);
		this._btnReset.Size = new System.Drawing.Size(50, 24);
		this._btnReset.TabIndex = 1;
		this._btnReset.Text = "Reset";
		this._btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnOK.Location = new System.Drawing.Point(330, 7);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(62, 24);
		this._btnOK.TabIndex = 0;
		this._btnOK.Text = "OK";
		this._btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnCancel.Location = new System.Drawing.Point(398, 7);
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.Size = new System.Drawing.Size(79, 24);
		this._btnCancel.TabIndex = 0;
		this._btnCancel.Text = "Cancel";
		base.ClientSize = new System.Drawing.Size(492, 342);
		base.Controls.Add(this._pageViewOptions);
		base.Controls.Add(this._pnlBottom);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(500, 300);
		base.Name = "frmUIOptions";
		base.Padding = new System.Windows.Forms.Padding(5);
		base.RootElement.ApplyShapeToControl = true;
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.Text = "Settings";
		((System.ComponentModel.ISupportInitialize)this._pageViewOptions).EndInit();
		this._pageViewOptions.ResumeLayout(false);
		this._pageUserInterfaceOptions.ResumeLayout(false);
		this._pageUserInterfaceOptions.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._lblDocumentTabBehaviour).EndInit();
		((System.ComponentModel.ISupportInitialize)this._cbDocumentTabBehaviour).EndInit();
		((System.ComponentModel.ISupportInitialize)this._seMaximumHistory).EndInit();
		this._TableLayoutPanel1.ResumeLayout(false);
		this._TableLayoutPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._lblUIType).EndInit();
		((System.ComponentModel.ISupportInitialize)this._lblAvailableThemes).EndInit();
		((System.ComponentModel.ISupportInitialize)this._cbUIType).EndInit();
		((System.ComponentModel.ISupportInitialize)this._themeCombo).EndInit();
		((System.ComponentModel.ISupportInitialize)this._lblMaximumHistory).EndInit();
		((System.ComponentModel.ISupportInitialize)this._chkAeroMode).EndInit();
		((System.ComponentModel.ISupportInitialize)this._chkCloseButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this._chkTabsMax).EndInit();
		((System.ComponentModel.ISupportInitialize)this._chkSaveLayout).EndInit();
		((System.ComponentModel.ISupportInitialize)this._chkUseRibbon).EndInit();
		((System.ComponentModel.ISupportInitialize)this._pnlBottom).EndInit();
		this._pnlBottom.ResumeLayout(false);
		this._pnlBottom.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._btnReset).EndInit();
		((System.ComponentModel.ISupportInitialize)this._btnOK).EndInit();
		((System.ComponentModel.ISupportInitialize)this._btnCancel).EndInit();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	public frmUIOptions()
	{
		m_InitDone = false;
		m_Themes = new Dictionary<int, AvailableThemes>();
		InitializeComponent();
	}

	public override bool LVInitialize()
	{
		Messages messages = new Messages();
		base.LVInitialize();
		CenterToParent();
		InitializeFormMessage(new LVMessage[20]
		{
			new LVMessage("Options"),
			new LVMessage("UserInterface"),
			new LVMessage("ThemeOptions"),
			new LVMessage("MDIType"),
			new LVMessage("TDIType"),
			new LVMessage("UserInterfaceType"),
			new LVMessage("Ok"),
			new LVMessage("Cancel"),
			new LVMessage("TabsOnMax"),
			new LVMessage("KeepFormsOnclose"),
			new LVMessage("EnableRibbon"),
			new LVMessage("AvailableThemes"),
			new LVMessage("MaximumHistory"),
			new LVMessage("AeroMode"),
			new LVMessage("Reset"),
			new LVMessage("ShowDocumentCloseButton"),
			new LVMessage("DocumentTabBehaviour"),
			new LVMessage("DocumentTabBehaviourNone"),
			new LVMessage("DocumentTabBehaviourShrink"),
			new LVMessage("DocumentTabBehaviourShrinkAndFill")
		});
		messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		Text = GetFormMessage("Options");
		pageUserInterfaceOptions.Text = GetFormMessage("UserInterface");
		m_InitDone = true;
		return true;
	}

	private void cbDocumentTabBehaviour_SelectedValueChanged(object sender, EventArgs e)
	{
		m_Settings.Settings.DocumentTabBehaviour = Conversions.ToInteger(cbDocumentTabBehaviour.SelectedValue);
	}

	private void cbUIType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (m_Settings != null)
		{
			if (cbUIType.SelectedIndex == -1)
			{
				cbUIType.SelectedIndex = 0;
			}
			else if (cbUIType.SelectedIndex == 0)
			{
				chkSaveLayout.Enabled = true;
				chkTabsMax.Enabled = false;
				chkUseRibbon.Enabled = true;
				chkCloseButton.Enabled = true;
				m_Settings.Settings.UserInterfaceType = 0;
			}
			else
			{
				chkSaveLayout.Enabled = false;
				chkTabsMax.Enabled = true;
				chkUseRibbon.Enabled = false;
				chkCloseButton.Enabled = false;
				m_Settings.Settings.UserInterfaceType = 1;
			}
		}
	}

	internal void Init(StringKeyValuePairSettingsManager<LVInterfaceSettingClass> settings)
	{
		lblUIType.Text = GetFormMessage("UserInterfaceType");
		btnOK.Text = GetFormMessage("Ok");
		btnCancel.Text = GetFormMessage("Cancel");
		chkTabsMax.Text = GetFormMessage("TabsOnMax");
		chkSaveLayout.Text = GetFormMessage("KeepFormsOnclose");
		chkUseRibbon.Text = GetFormMessage("EnableRibbon");
		chkAeroMode.Text = GetFormMessage("AeroMode");
		if (string.IsNullOrEmpty(chkAeroMode.Text))
		{
			chkAeroMode.Text = "Aero style";
		}
		chkCloseButton.Text = GetFormMessage("ShowDocumentCloseButton");
		if (string.IsNullOrEmpty(chkCloseButton.Text))
		{
			chkCloseButton.Text = "Close button on each document";
		}
		lblAvailableThemes.Text = GetFormMessage("AvailableThemes");
		lblMaximumHistory.Text = GetFormMessage("MaximumHistory");
		lblDocumentTabBehaviour.Text = GetFormMessage("DocumentTabBehaviour");
		if (string.IsNullOrEmpty(lblDocumentTabBehaviour.Text))
		{
			lblDocumentTabBehaviour.Text = "Document tab behaviour";
		}
		if (string.IsNullOrEmpty(GetFormMessage("DocumentTabBehaviourNone")))
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem("None", 0));
		}
		else
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem(GetFormMessage("DocumentTabBehaviourNone"), 0));
		}
		if (string.IsNullOrEmpty(GetFormMessage("DocumentTabBehaviourShrink")))
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem("Shrink", 1));
		}
		else
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem(GetFormMessage("DocumentTabBehaviourShrink"), 1));
		}
		if (string.IsNullOrEmpty(GetFormMessage("DocumentTabBehaviourShrinkAndFill")))
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem("ShrinkAndFill", 3));
		}
		else
		{
			cbDocumentTabBehaviour.Items.Add(new RadListDataItem(GetFormMessage("DocumentTabBehaviourShrinkAndFill"), 3));
		}
		cbUIType.Items.Add(GetFormMessage("TDIType"));
		cbUIType.Items.Add(GetFormMessage("MDIType"));
		btnReset.Text = GetFormMessage("Reset");
		if (LVisionTheme.Instance != null)
		{
			foreach (object value in Enum.GetValues(typeof(AvailableThemes)))
			{
				AvailableThemes availableThemes = (AvailableThemes)Conversions.ToInteger(value);
				themeCombo.Items.Add(LVisionTheme.Instance.get_ThemeName(availableThemes));
				int num = themeCombo.Items.IndexOf(LVisionTheme.Instance.get_ThemeName(availableThemes));
				m_Themes.Add(num, availableThemes);
				if (LVisionTheme.Instance.Theme == availableThemes)
				{
					themeCombo.SelectedIndex = num;
				}
			}
		}
		m_Settings = settings;
		cbUIType.SelectedIndex = m_Settings.Settings.UserInterfaceType;
		cbDocumentTabBehaviour.SelectedValue = m_Settings.Settings.DocumentTabBehaviour;
		chkUseRibbon.Checked = m_Settings.Settings.UseRibbon;
		chkTabsMax.Checked = m_Settings.Settings.TabsOnMaximize;
		chkSaveLayout.Checked = m_Settings.Settings.KeepFormsOnClose;
		chkAeroMode.Checked = m_Settings.Settings.AeroMode;
		chkCloseButton.Checked = m_Settings.Settings.ShowDocumentCloseButton;
		m_InitialTheme = LVisionTheme.Instance.Theme;
		seMaximumHistory.Value = new decimal(UserHistory.History.MaximumHistory);
	}

	private void chkUseRibbon_ToggleStateChanged(object sender, StateChangedEventArgs e)
	{
		m_Settings.Settings.UseRibbon = e.ToggleState == ToggleState.On;
	}

	private void chkAeroMode_ToggleStateChanged(object sender, StateChangedEventArgs e)
	{
		m_Settings.Settings.AeroMode = e.ToggleState == ToggleState.On;
	}

	private void chkTabsMax_ToggleStateChanged(object sender, StateChangedEventArgs e)
	{
		m_Settings.Settings.TabsOnMaximize = e.ToggleState == ToggleState.On;
	}

	private void chkSaveLayout_ToggleStateChanged(object sender, StateChangedEventArgs e)
	{
		m_Settings.Settings.KeepFormsOnClose = e.ToggleState == ToggleState.On;
	}

	private void chkCloseButton_ToggleStateChanged(object sender, StateChangedEventArgs e)
	{
		m_Settings.Settings.ShowDocumentCloseButton = e.ToggleState == ToggleState.On;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		AvailableThemes theme = LVisionTheme.Instance.Theme;
		if (theme != m_InitialTheme)
		{
			theme = m_InitialTheme;
		}
		Close();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		m_Settings.Settings.Theme = Enum.GetName(typeof(AvailableThemes), LVisionTheme.Instance.Theme);
		m_Settings.Save();
		UserHistory.History.MaximumHistory = decimal.ToInt32(seMaximumHistory.Value);
		UserHistory.Save();
		Close();
	}

	private void themeCombo_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (LVisionTheme.Instance.Theme != m_Themes[themeCombo.SelectedIndex])
		{
			LVisionTheme.Instance.Theme = m_Themes[themeCombo.SelectedIndex];
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		cbUIType.SelectedIndex = 0;
		cbDocumentTabBehaviour.SelectedValue = 0;
		chkUseRibbon.Checked = false;
		themeCombo.SelectedIndex = 0;
		chkUseRibbon.Checked = false;
		chkTabsMax.Checked = false;
		chkSaveLayout.Checked = false;
		chkAeroMode.Checked = false;
		seMaximumHistory.Value = 10m;
		frmMainBase.ResetDockFile = true;
		m_Settings.Settings.Theme = Enum.GetName(typeof(AvailableThemes), LVisionTheme.Instance.Theme);
		m_Settings.Save();
		UserHistory.History.MaximumHistory = decimal.ToInt32(seMaximumHistory.Value);
		UserHistory.History.History.Clear();
		UserHistory.Save();
		Close();
	}
}
