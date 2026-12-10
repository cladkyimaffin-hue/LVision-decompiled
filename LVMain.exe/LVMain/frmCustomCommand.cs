using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
public class frmCustomCommand : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private LVButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private LVButton _btnCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlIcon")]
	private LVPanel _pnlIcon;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtName")]
	private LVTextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblName")]
	private LVLabel _lblName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStartUpPath")]
	private LVLabel _lblStartUpPath;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvlArguments")]
	private LVLabel _lvlArguments;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCustomCommand")]
	private LVLabel _lblCustomCommand;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnFolderBrowse")]
	private LVButton _btnFolderBrowse;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnBrowse")]
	private LVButton _btnBrowse;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtArguments")]
	private LVTextBox _txtArguments;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtStartupPath")]
	private LVTextBox _txtStartupPath;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtCustomCommand")]
	private LVTextBox _txtCustomCommand;

	private static string BROWSEIMAGE;

	private static Image ButtonImage;

	private Image[] m_Images;

	private Action m_CustomAction;

	private bool m_IsExecutable;

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[CompilerGenerated]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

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

	internal virtual LVButton btnCancel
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
			_btnCancel = value;
		}
	}

	internal virtual LVPanel pnlIcon
	{
		[CompilerGenerated]
		get
		{
			return _pnlIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			PaintEventHandler value2 = pnlIcon_Paint;
			LVPanel lVPanel = _pnlIcon;
			if (lVPanel != null)
			{
				lVPanel.Paint -= value2;
			}
			_pnlIcon = value;
			lVPanel = _pnlIcon;
			if (lVPanel != null)
			{
				lVPanel.Paint += value2;
			}
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[CompilerGenerated]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	internal virtual LVTextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtName = value;
		}
	}

	internal virtual LVLabel lblName
	{
		[CompilerGenerated]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblName = value;
		}
	}

	internal virtual LVLabel lblStartUpPath
	{
		[CompilerGenerated]
		get
		{
			return _lblStartUpPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStartUpPath = value;
		}
	}

	internal virtual LVLabel lvlArguments
	{
		[CompilerGenerated]
		get
		{
			return _lvlArguments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lvlArguments = value;
		}
	}

	internal virtual LVLabel lblCustomCommand
	{
		[CompilerGenerated]
		get
		{
			return _lblCustomCommand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblCustomCommand = value;
		}
	}

	internal virtual LVButton btnFolderBrowse
	{
		[CompilerGenerated]
		get
		{
			return _btnFolderBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnFolderBrowse_Click;
			LVButton lVButton = _btnFolderBrowse;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnFolderBrowse = value;
			lVButton = _btnFolderBrowse;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVButton btnBrowse
	{
		[CompilerGenerated]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			LVButton lVButton = _btnBrowse;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnBrowse = value;
			lVButton = _btnBrowse;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVTextBox txtArguments
	{
		[CompilerGenerated]
		get
		{
			return _txtArguments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtArguments = value;
		}
	}

	internal virtual LVTextBox txtStartupPath
	{
		[CompilerGenerated]
		get
		{
			return _txtStartupPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtStartupPath = value;
		}
	}

	internal virtual LVTextBox txtCustomCommand
	{
		[CompilerGenerated]
		get
		{
			return _txtCustomCommand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCustomCommand = value;
		}
	}

	public Action CustomAction
	{
		get
		{
			return m_CustomAction;
		}
		set
		{
			m_CustomAction = value;
			if (m_CustomAction == null)
			{
				txtName.Text = "";
				txtCustomCommand.Text = "";
				txtArguments.Text = "";
				txtStartupPath.Text = "";
				m_Images = new Image[2];
				SetupArguments(enable: false);
				pnlIcon.Invalidate();
			}
			else
			{
				btnBrowse.Enabled = false;
				txtArguments.Enabled = false;
				txtCustomCommand.Enabled = false;
				txtName.Text = m_CustomAction.Name;
				txtCustomCommand.Text = m_CustomAction.Command;
				txtArguments.Text = m_CustomAction.Arguments;
				txtStartupPath.Text = m_CustomAction.StartUpPath;
				m_Images = m_CustomAction.Images;
				SetupArguments(m_CustomAction.IsExecutable);
				pnlIcon.Invalidate();
			}
		}
	}

	public frmCustomCommand()
	{
		m_Images = new Image[2];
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
		this._OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._btnCancel = new Mantis.LVision.Win32.LVButton();
		this._pnlIcon = new Mantis.LVision.Win32.LVPanel();
		this._FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this._txtName = new Mantis.LVision.Win32.LVTextBox();
		this._lblName = new Mantis.LVision.Win32.LVLabel();
		this._lblStartUpPath = new Mantis.LVision.Win32.LVLabel();
		this._lvlArguments = new Mantis.LVision.Win32.LVLabel();
		this._lblCustomCommand = new Mantis.LVision.Win32.LVLabel();
		this._btnFolderBrowse = new Mantis.LVision.Win32.LVButton();
		this._btnBrowse = new Mantis.LVision.Win32.LVButton();
		this._txtArguments = new Mantis.LVision.Win32.LVTextBox();
		this._txtStartupPath = new Mantis.LVision.Win32.LVTextBox();
		this._txtCustomCommand = new Mantis.LVision.Win32.LVTextBox();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._OpenFileDialog1.Filter = "All files|*.*";
		this._OpenFileDialog1.RestoreDirectory = true;
		this._OpenFileDialog1.SupportMultiDottedExtensions = true;
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.Image = null;
		this._btnOK.Location = new System.Drawing.Point(141, 184);
		this._btnOK.MessageCode = "OK";
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(75, 23);
		this._btnOK.TabIndex = 6;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = true;
		this._btnCancel.AllowMultipleUpdate = true;
		this._btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnCancel.ExtraMessageCodes = null;
		this._btnCancel.Image = null;
		this._btnCancel.Location = new System.Drawing.Point(222, 184);
		this._btnCancel.MessageCode = "Cancel";
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.Size = new System.Drawing.Size(75, 23);
		this._btnCancel.TabIndex = 7;
		this._btnCancel.Text = "&Cancel";
		this._btnCancel.UseVisualStyleBackColor = true;
		this._pnlIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._pnlIcon.BackColor = System.Drawing.SystemColors.Control;
		this._pnlIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlIcon.Color1 = System.Drawing.Color.Empty;
		this._pnlIcon.Color2 = System.Drawing.Color.Empty;
		this._pnlIcon.ExtraMessageCodes = null;
		this._pnlIcon.ForeColor = System.Drawing.SystemColors.ControlText;
		this._pnlIcon.Location = new System.Drawing.Point(255, 69);
		this._pnlIcon.Mode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this._pnlIcon.Name = "pnlIcon";
		this._pnlIcon.Size = new System.Drawing.Size(20, 20);
		this._pnlIcon.TabIndex = 5;
		this._txtName.AllowMultipleUpdate = true;
		this._txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtName.Condition = "";
		this._txtName.Conversion = null;
		this._txtName.DefaultText = null;
		this._txtName.ExtraMessageCodes = null;
		this._txtName.FieldName = null;
		this._txtName.Identifier = 0;
		this._txtName.IdentifierName = null;
		this._txtName.Location = new System.Drawing.Point(15, 30);
		this._txtName.LVLabelControl = null;
		this._txtName.LVLinkLabelControl = null;
		this._txtName.MessageCode = null;
		this._txtName.Name = "txtName";
		this._txtName.previouscolor = System.Drawing.Color.Empty;
		this._txtName.Required = false;
		this._txtName.ReverseSearch = false;
		this._txtName.SearchUOMCombo = null;
		this._txtName.SearchValue = null;
		this._txtName.SelectField = "";
		this._txtName.Size = new System.Drawing.Size(282, 20);
		this._txtName.TabIndex = 0;
		this._txtName.TableName = "";
		this._txtName.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblName.AutoSize = true;
		this._lblName.ExtraMessageCodes = null;
		this._lblName.FieldName = null;
		this._lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this._lblName.Location = new System.Drawing.Point(12, 14);
		this._lblName.MessageCode = "Name";
		this._lblName.Name = "lblName";
		this._lblName.Size = new System.Drawing.Size(35, 13);
		this._lblName.TabIndex = 2;
		this._lblName.TableName = "";
		this._lblName.Text = "Name";
		this._lblStartUpPath.AutoSize = true;
		this._lblStartUpPath.ExtraMessageCodes = null;
		this._lblStartUpPath.FieldName = null;
		this._lblStartUpPath.Location = new System.Drawing.Point(12, 133);
		this._lblStartUpPath.MessageCode = "StartUpPath";
		this._lblStartUpPath.Name = "lblStartUpPath";
		this._lblStartUpPath.Size = new System.Drawing.Size(75, 13);
		this._lblStartUpPath.TabIndex = 11;
		this._lblStartUpPath.TableName = "";
		this._lblStartUpPath.Text = "Start up path";
		this._lvlArguments.AutoSize = true;
		this._lvlArguments.ExtraMessageCodes = null;
		this._lvlArguments.FieldName = null;
		this._lvlArguments.Location = new System.Drawing.Point(12, 93);
		this._lvlArguments.MessageCode = "Arguments";
		this._lvlArguments.Name = "lvlArguments";
		this._lvlArguments.Size = new System.Drawing.Size(63, 13);
		this._lvlArguments.TabIndex = 12;
		this._lvlArguments.TableName = "";
		this._lvlArguments.Text = "Arguments";
		this._lblCustomCommand.AutoSize = true;
		this._lblCustomCommand.ExtraMessageCodes = null;
		this._lblCustomCommand.FieldName = null;
		this._lblCustomCommand.Location = new System.Drawing.Point(12, 53);
		this._lblCustomCommand.MessageCode = "Command";
		this._lblCustomCommand.Name = "lblCustomCommand";
		this._lblCustomCommand.Size = new System.Drawing.Size(59, 13);
		this._lblCustomCommand.TabIndex = 13;
		this._lblCustomCommand.TableName = "";
		this._lblCustomCommand.Text = "Command";
		this._btnFolderBrowse.AllowMultipleUpdate = true;
		this._btnFolderBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnFolderBrowse.Enabled = false;
		this._btnFolderBrowse.ExtraMessageCodes = null;
		this._btnFolderBrowse.Image = null;
		this._btnFolderBrowse.Location = new System.Drawing.Point(277, 149);
		this._btnFolderBrowse.MessageCode = null;
		this._btnFolderBrowse.Name = "btnFolderBrowse";
		this._btnFolderBrowse.Size = new System.Drawing.Size(20, 20);
		this._btnFolderBrowse.TabIndex = 5;
		this._btnFolderBrowse.UseVisualStyleBackColor = true;
		this._btnBrowse.AllowMultipleUpdate = true;
		this._btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnBrowse.ExtraMessageCodes = null;
		this._btnBrowse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._btnBrowse.Image = null;
		this._btnBrowse.Location = new System.Drawing.Point(277, 69);
		this._btnBrowse.MessageCode = null;
		this._btnBrowse.Name = "btnBrowse";
		this._btnBrowse.Size = new System.Drawing.Size(20, 20);
		this._btnBrowse.TabIndex = 2;
		this._btnBrowse.UseVisualStyleBackColor = true;
		this._txtArguments.AllowMultipleUpdate = true;
		this._txtArguments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtArguments.Condition = "";
		this._txtArguments.Conversion = null;
		this._txtArguments.DefaultText = null;
		this._txtArguments.Enabled = false;
		this._txtArguments.ExtraMessageCodes = null;
		this._txtArguments.FieldName = null;
		this._txtArguments.Identifier = 0;
		this._txtArguments.IdentifierName = null;
		this._txtArguments.Location = new System.Drawing.Point(15, 109);
		this._txtArguments.LVLabelControl = null;
		this._txtArguments.LVLinkLabelControl = null;
		this._txtArguments.MessageCode = null;
		this._txtArguments.Name = "txtArguments";
		this._txtArguments.previouscolor = System.Drawing.Color.Empty;
		this._txtArguments.Required = false;
		this._txtArguments.ReverseSearch = false;
		this._txtArguments.SearchUOMCombo = null;
		this._txtArguments.SearchValue = null;
		this._txtArguments.SelectField = "";
		this._txtArguments.Size = new System.Drawing.Size(282, 20);
		this._txtArguments.TabIndex = 3;
		this._txtArguments.TableName = "";
		this._txtArguments.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtStartupPath.AllowMultipleUpdate = true;
		this._txtStartupPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtStartupPath.Condition = "";
		this._txtStartupPath.Conversion = null;
		this._txtStartupPath.DefaultText = null;
		this._txtStartupPath.Enabled = false;
		this._txtStartupPath.ExtraMessageCodes = null;
		this._txtStartupPath.FieldName = null;
		this._txtStartupPath.Identifier = 0;
		this._txtStartupPath.IdentifierName = null;
		this._txtStartupPath.Location = new System.Drawing.Point(15, 149);
		this._txtStartupPath.LVLabelControl = null;
		this._txtStartupPath.LVLinkLabelControl = null;
		this._txtStartupPath.MessageCode = null;
		this._txtStartupPath.Name = "txtStartupPath";
		this._txtStartupPath.previouscolor = System.Drawing.Color.Empty;
		this._txtStartupPath.Required = false;
		this._txtStartupPath.ReverseSearch = false;
		this._txtStartupPath.SearchUOMCombo = null;
		this._txtStartupPath.SearchValue = null;
		this._txtStartupPath.SelectField = "";
		this._txtStartupPath.Size = new System.Drawing.Size(248, 20);
		this._txtStartupPath.TabIndex = 4;
		this._txtStartupPath.TableName = "";
		this._txtStartupPath.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtCustomCommand.AllowMultipleUpdate = true;
		this._txtCustomCommand.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtCustomCommand.Condition = "";
		this._txtCustomCommand.Conversion = null;
		this._txtCustomCommand.DefaultText = null;
		this._txtCustomCommand.ExtraMessageCodes = null;
		this._txtCustomCommand.FieldName = null;
		this._txtCustomCommand.Identifier = 0;
		this._txtCustomCommand.IdentifierName = null;
		this._txtCustomCommand.Location = new System.Drawing.Point(15, 69);
		this._txtCustomCommand.LVLabelControl = null;
		this._txtCustomCommand.LVLinkLabelControl = null;
		this._txtCustomCommand.MessageCode = null;
		this._txtCustomCommand.Name = "txtCustomCommand";
		this._txtCustomCommand.previouscolor = System.Drawing.Color.Empty;
		this._txtCustomCommand.Required = false;
		this._txtCustomCommand.ReverseSearch = false;
		this._txtCustomCommand.SearchUOMCombo = null;
		this._txtCustomCommand.SearchValue = null;
		this._txtCustomCommand.SelectField = "";
		this._txtCustomCommand.Size = new System.Drawing.Size(240, 20);
		this._txtCustomCommand.TabIndex = 1;
		this._txtCustomCommand.TableName = "";
		this._txtCustomCommand.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btnCancel;
		base.ClientSize = new System.Drawing.Size(309, 219);
		base.Controls.Add(this._btnFolderBrowse);
		base.Controls.Add(this._btnBrowse);
		base.Controls.Add(this._txtArguments);
		base.Controls.Add(this._txtStartupPath);
		base.Controls.Add(this._txtCustomCommand);
		base.Controls.Add(this._pnlIcon);
		base.Controls.Add(this._btnCancel);
		base.Controls.Add(this._btnOK);
		base.Controls.Add(this._txtName);
		base.Controls.Add(this._lblStartUpPath);
		base.Controls.Add(this._lvlArguments);
		base.Controls.Add(this._lblCustomCommand);
		base.Controls.Add(this._lblName);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(317, 253);
		base.Name = "frmCustomCommand";
		base.RootElement.ApplyShapeToControl = true;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Custom command";
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	static frmCustomCommand()
	{
		BROWSEIMAGE = "iVBORw0KGgoAAAANSUhEUgAAABQAAAAUCAYAAACNiR0NAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAADVJREFUOE9jYBgFoyEwGgLDNgTevFx0Ipsh6f/GlzdOA9mnoewTyGySPE91A0myfVTx4A8BAHiOMbEsImt7AAAAAElFTkSuQmCC";
		ButtonImage = MainToolbars.ImageFromBase64(BROWSEIMAGE);
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		InitializeFormMessage(new LVMessage[1]
		{
			new LVMessage("CustomTool")
		});
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		btnBrowse.Image = ButtonImage;
		btnFolderBrowse.Image = ButtonImage;
		Text = GetFormMessage("CustomTool");
		return true;
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		string text = "";
		Icon icon = default;
		Icon largeIcon = default;
		if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
		{
			text = OpenFileDialog1.FileName;
			if (File.Exists(text))
			{
				FileInfo fileInfo = new FileInfo(text);
				icon = ShellIcon.GetSmallIcon(text);
				largeIcon = ShellIcon.GetLargeIcon(text);
				SetupArguments(Operators.CompareString(fileInfo.Extension, ".exe", TextCompare: false) == 0 || Operators.CompareString(fileInfo.Extension, ".com", TextCompare: false) == 0 || Operators.CompareString(fileInfo.Extension, ".bat", TextCompare: false) == 0 || Operators.CompareString(fileInfo.Extension, ".cmd", TextCompare: false) == 0);
				txtCustomCommand.Text = text;
			}
			else
			{
				Icon = null;
				SetupArguments(enable: false);
			}
		}
		else
		{
			Icon = null;
			SetupArguments(enable: false);
		}
		m_Images = new Image[2];
		if (icon != null)
		{
			m_Images[0] = icon.ToBitmap();
		}
		if (largeIcon != null)
		{
			m_Images[1] = largeIcon.ToBitmap();
		}
		else if (icon != null)
		{
			m_Images[1] = icon.ToBitmap();
		}
		pnlIcon.Invalidate();
	}

	private void SetupArguments(bool enable)
	{
		txtArguments.Enabled = enable;
		txtStartupPath.Enabled = enable;
		btnFolderBrowse.Enabled = enable;
		m_IsExecutable = enable;
		if (!enable)
		{
			txtStartupPath.Text = "";
			txtArguments.Text = "";
		}
	}

	private void pnlIcon_Paint(object sender, PaintEventArgs e)
	{
		if (m_Images[0] != null)
		{
			e.Graphics.DrawImage(m_Images[0], new Rectangle(0, 0, 20, 20));
		}
		else if (m_Images[1] != null)
		{
			e.Graphics.DrawImage(m_Images[1], new Rectangle(0, 0, 20, 20));
		}
	}

	private void btnFolderBrowse_Click(object sender, EventArgs e)
	{
		if (FolderBrowserDialog1.ShowDialog() == DialogResult.OK)
		{
			txtStartupPath.Text = FolderBrowserDialog1.SelectedPath;
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(txtCustomCommand.Text))
		{
			DialogResult = DialogResult.OK;
			m_CustomAction = new Action(txtName.Text, txtCustomCommand.Text, txtCustomCommand.Text, txtArguments.Text, txtStartupPath.Text, m_Images);
			if (m_IsExecutable)
			{
				m_CustomAction.IsExecutable = true;
				m_CustomAction.Identity = m_CustomAction.Command + "." + m_CustomAction.Arguments;
			}
			Close();
		}
	}
}
