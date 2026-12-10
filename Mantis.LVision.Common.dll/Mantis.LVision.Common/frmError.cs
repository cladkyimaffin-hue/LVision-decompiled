using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Telerik.WinControls.UI;

namespace Mantis.LVision.Common;

public class frmError : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private LVButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMore")]
	private LVTextBox _txtMore;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMessage")]
	private LVLabel _lblMessage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("picIcon")]
	private PictureBox _picIcon;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSendMail")]
	private LVButton _btnSendMail;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelCommand")]
	private LVPanelControl _panelCommand;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ErrorCollapsiblePanel")]
	private RadCollapsiblePanel _ErrorCollapsiblePanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PanelButtons")]
	private LVPanelControl _PanelButtons;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelFill")]
	private LVPanelControl _panelFill;

	private string m_ExtraMessage;

	internal virtual LVButton btnOK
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
			LVButton lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnOK = value;
			lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVTextBox txtMore
	{
		[CompilerGenerated]
		get
		{
			return _txtMore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMore = value;
		}
	}

	internal virtual LVLabel lblMessage
	{
		[CompilerGenerated]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMessage = value;
		}
	}

	internal virtual PictureBox picIcon
	{
		[CompilerGenerated]
		get
		{
			return _picIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_picIcon = value;
		}
	}

	internal virtual LVButton btnSendMail
	{
		[CompilerGenerated]
		get
		{
			return _btnSendMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSendMail_Click;
			LVButton lVButton = _btnSendMail;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnSendMail = value;
			lVButton = _btnSendMail;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVPanelControl panelCommand
	{
		[CompilerGenerated]
		get
		{
			return _panelCommand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelCommand = value;
		}
	}

	internal virtual RadCollapsiblePanel ErrorCollapsiblePanel
	{
		[CompilerGenerated]
		get
		{
			return _ErrorCollapsiblePanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			CancelEventHandler value2 = RadCollapsiblePanel1_Expanding;
			CancelEventHandler value3 = RadCollapsiblePanel1_Collapsing;
			RadCollapsiblePanel radCollapsiblePanel = _ErrorCollapsiblePanel;
			if (radCollapsiblePanel != null)
			{
				radCollapsiblePanel.Expanding -= value2;
				radCollapsiblePanel.Collapsing -= value3;
			}
			_ErrorCollapsiblePanel = value;
			radCollapsiblePanel = _ErrorCollapsiblePanel;
			if (radCollapsiblePanel != null)
			{
				radCollapsiblePanel.Expanding += value2;
				radCollapsiblePanel.Collapsing += value3;
			}
		}
	}

	internal virtual LVPanelControl PanelButtons
	{
		[CompilerGenerated]
		get
		{
			return _PanelButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PanelButtons = value;
		}
	}

	internal virtual LVPanelControl panelFill
	{
		[CompilerGenerated]
		get
		{
			return _panelFill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelFill = value;
		}
	}

	public string ExtraMessage
	{
		get
		{
			return m_ExtraMessage;
		}
		set
		{
			m_ExtraMessage = value;
			ErrorCollapsiblePanel.Enabled = !string.IsNullOrEmpty(m_ExtraMessage);
		}
	}

	public string Message { get; set; }

	public bool SendMail { get; set; }

	public frmError()
	{
		Load += frmError_Load;
		KeyDown += frmError_KeyDown;
		SendMail = false;
		InitializeComponent();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mantis.LVision.Common.frmError));
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._panelCommand = new Mantis.LVision.Win32.LVPanelControl();
		this._btnSendMail = new Mantis.LVision.Win32.LVButton();
		this._panelFill = new Mantis.LVision.Win32.LVPanelControl();
		this._ErrorCollapsiblePanel = new Telerik.WinControls.UI.RadCollapsiblePanel();
		this._txtMore = new Mantis.LVision.Win32.LVTextBox();
		this._PanelButtons = new Mantis.LVision.Win32.LVPanelControl();
		this._lblMessage = new Mantis.LVision.Win32.LVLabel();
		this._picIcon = new System.Windows.Forms.PictureBox();
		this._panelCommand.SuspendLayout();
		this._panelFill.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._ErrorCollapsiblePanel).BeginInit();
		this._ErrorCollapsiblePanel.PanelContainer.SuspendLayout();
		this._ErrorCollapsiblePanel.SuspendLayout();
		this._PanelButtons.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._picIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnOK.Image = null;
		this._btnOK.Location = new System.Drawing.Point(2, 3);
		this._btnOK.MessageCode = null;
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(75, 27);
		this._btnOK.TabIndex = 1;
		this._btnOK.Text = "OK";
		this._panelCommand.Controls.Add(this._btnSendMail);
		this._panelCommand.Controls.Add(this._btnOK);
		this._panelCommand.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._panelCommand.ExtraMessageCodes = null;
		this._panelCommand.Location = new System.Drawing.Point(5, 106);
		this._panelCommand.Name = "panelCommand";
		this._panelCommand.Size = new System.Drawing.Size(502, 33);
		this._panelCommand.TabIndex = 3;
		this._btnSendMail.AllowMultipleUpdate = true;
		this._btnSendMail.ExtraMessageCodes = null;
		this._btnSendMail.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnSendMail.Image = null;
		this._btnSendMail.Location = new System.Drawing.Point(416, 3);
		this._btnSendMail.MessageCode = null;
		this._btnSendMail.Name = "btnSendMail";
		this._btnSendMail.Size = new System.Drawing.Size(75, 27);
		this._btnSendMail.TabIndex = 8;
		this._btnSendMail.Text = "Create Mail";
		this._btnSendMail.Visible = false;
		this._panelFill.AutoScroll = true;
		this._panelFill.Controls.Add(this._ErrorCollapsiblePanel);
		this._panelFill.Controls.Add(this._PanelButtons);
		this._panelFill.Controls.Add(this._panelCommand);
		this._panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
		this._panelFill.ExtraMessageCodes = null;
		this._panelFill.Location = new System.Drawing.Point(0, 0);
		this._panelFill.Name = "panelFill";
		this._panelFill.Padding = new System.Windows.Forms.Padding(5);
		this._panelFill.Size = new System.Drawing.Size(512, 144);
		this._panelFill.TabIndex = 5;
		this._ErrorCollapsiblePanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this._ErrorCollapsiblePanel.Enabled = false;
		this._ErrorCollapsiblePanel.HorizontalHeaderAlignment = Telerik.WinControls.UI.RadHorizontalAlignment.Right;
		this._ErrorCollapsiblePanel.IsExpanded = false;
		this._ErrorCollapsiblePanel.Location = new System.Drawing.Point(5, 81);
		this._ErrorCollapsiblePanel.Name = "ErrorCollapsiblePanel";
		this._ErrorCollapsiblePanel.OwnerBoundsCache = new System.Drawing.Rectangle(5, 81, 502, 24);
		this._ErrorCollapsiblePanel.PanelContainer.Controls.Add(this._txtMore);
		this._ErrorCollapsiblePanel.PanelContainer.Size = new System.Drawing.Size(0, 0);
		this._ErrorCollapsiblePanel.Size = new System.Drawing.Size(502, 25);
		this._ErrorCollapsiblePanel.TabIndex = 9;
		this._ErrorCollapsiblePanel.Text = "RadCollapsiblePanel1";
		this._txtMore.AllowMultipleUpdate = true;
		this._txtMore.Condition = "";
		this._txtMore.Conversion = null;
		this._txtMore.Country = null;
		this._txtMore.CountryText = null;
		this._txtMore.DefaultText = null;
		this._txtMore.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtMore.ExtraMessageCodes = null;
		this._txtMore.FieldName = null;
		this._txtMore.Identifier = 0;
		this._txtMore.IdentifierName = null;
		this._txtMore.Location = new System.Drawing.Point(0, 0);
		this._txtMore.LVLabelControl = null;
		this._txtMore.LVLinkLabelControl = null;
		this._txtMore.MessageCode = null;
		this._txtMore.Multiline = true;
		this._txtMore.Name = "txtMore";
		this._txtMore.previouscolor = System.Drawing.Color.Empty;
		this._txtMore.ReadOnly = true;
		this._txtMore.Required = false;
		this._txtMore.ReverseSearch = false;
		this._txtMore.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this._txtMore.SearchUOMCombo = null;
		this._txtMore.SearchValue = null;
		this._txtMore.SelectField = "";
		this._txtMore.Size = new System.Drawing.Size(0, 0);
		this._txtMore.TabIndex = 5;
		this._txtMore.TableName = "";
		this._txtMore.Text = "..";
		this._txtMore.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtMore.Visible = false;
		this._txtMore.WordWrap = false;
		this._PanelButtons.Controls.Add(this._lblMessage);
		this._PanelButtons.Controls.Add(this._picIcon);
		this._PanelButtons.Dock = System.Windows.Forms.DockStyle.Top;
		this._PanelButtons.ExtraMessageCodes = null;
		this._PanelButtons.Location = new System.Drawing.Point(5, 5);
		this._PanelButtons.Name = "PanelButtons";
		this._PanelButtons.Size = new System.Drawing.Size(502, 76);
		this._PanelButtons.TabIndex = 10;
		this._lblMessage.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblMessage.ExtraMessageCodes = null;
		this._lblMessage.FieldName = null;
		this._lblMessage.Location = new System.Drawing.Point(56, 0);
		this._lblMessage.MessageCode = null;
		this._lblMessage.Name = "lblMessage";
		this._lblMessage.Size = new System.Drawing.Size(446, 76);
		this._lblMessage.TabIndex = 6;
		this._lblMessage.TableName = "";
		this._lblMessage.Text = "Label1";
		this._lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._picIcon.Dock = System.Windows.Forms.DockStyle.Left;
		this._picIcon.Image = (System.Drawing.Image)resources.GetObject("picIcon.Image");
		this._picIcon.Location = new System.Drawing.Point(0, 0);
		this._picIcon.Name = "picIcon";
		this._picIcon.Size = new System.Drawing.Size(56, 76);
		this._picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this._picIcon.TabIndex = 7;
		this._picIcon.TabStop = false;
		base.AcceptButton = this._btnOK;
		base.CancelButton = this._btnOK;
		base.ClientSize = new System.Drawing.Size(512, 144);
		base.Controls.Add(this._panelFill);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(520, 174);
		base.Name = "frmError";
		base.RootElement.ApplyShapeToControl = true;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Mantis LVision";
		this._panelCommand.ResumeLayout(false);
		this._panelFill.ResumeLayout(false);
		this._ErrorCollapsiblePanel.PanelContainer.ResumeLayout(false);
		this._ErrorCollapsiblePanel.PanelContainer.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._ErrorCollapsiblePanel).EndInit();
		this._ErrorCollapsiblePanel.ResumeLayout(false);
		this._PanelButtons.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._picIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	private void frmError_Load(object sender, EventArgs e)
	{
		Size = new Size(Size.Width, 168);
	}

	private void btnSendMail_Click(object sender, EventArgs e)
	{
		SendMail = true;
		btnOK.PerformClick();
	}

	private void RadCollapsiblePanel1_Expanding(object sender, CancelEventArgs e)
	{
		txtMore.Text = ExtraMessage;
		txtMore.Visible = true;
		btnSendMail.Visible = true;
		Size = new Size(Size.Width, 400);
	}

	private void RadCollapsiblePanel1_Collapsing(object sender, CancelEventArgs e)
	{
		txtMore.Visible = false;
		btnSendMail.Visible = false;
		Size = new Size(Size.Width, 174);
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
	}

	private void frmError_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.C && e.Modifiers == Keys.Control)
		{
			if (!string.IsNullOrEmpty(ExtraMessage))
			{
				Clipboard.SetDataObject(ExtraMessage, copy: true);
			}
			else
			{
				Clipboard.SetDataObject(Message, copy: true);
			}
		}
	}
}
