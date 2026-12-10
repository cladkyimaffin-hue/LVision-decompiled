using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;

namespace LVMain;

public class frmLicense : Form
{
	public class MyTextBox : LVTextBox
	{
		public delegate void ProcessPasteEventHandler(object sender, string s);

		public delegate void MaxReachedEventHandler(object sender, EventArgs e);

		public event ProcessPasteEventHandler ProcessPaste;

		public event MaxReachedEventHandler MaxReached;

		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			if (Text.Length >= 3)
			{
				base.OnKeyPress(e);
				MaxReached?.Invoke(this, new EventArgs());
			}
			else
			{
				base.OnKeyPress(e);
			}
		}

		protected override void OnTextChanged(EventArgs e)
		{
			if (Text.Length > 4)
			{
				string s = Text.Substring(4);
				Text = Text.Substring(0, 4);
				ProcessPaste?.Invoke(this, s);
			}
			else
			{
				base.OnTextChanged(e);
			}
		}
	}

	private IContainer components;

	internal MyTextBox txtKey7;

	internal MyTextBox txtKey6;

	internal MyTextBox txtKey5;

	internal MyTextBox txtKey4;

	internal MyTextBox txtKey3;

	internal MyTextBox txtKey2;

	internal MyTextBox txtKey1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdOK")]
	private LVButton _cmdOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdCancel")]
	private LVButton _cmdCancel;

	internal MyTextBox txtKey8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private LVGroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblRFServer")]
	private LVLabel _lblRFServer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtRFServer")]
	private LVTextBox _txtRFServer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox2")]
	private LVGroupBox _GroupBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdMail")]
	private LVButton _cmdMail;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBoxWebKey")]
	private LVGroupBox _GroupBoxWebKey;

	public LVTextBox TextBoxWebKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtActivation")]
	private LVTextBox _txtActivation;

	internal virtual LVButton cmdOK
	{
		[CompilerGenerated]
		get
		{
			return _cmdOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdOK = value;
		}
	}

	internal virtual LVButton cmdCancel
	{
		[CompilerGenerated]
		get
		{
			return _cmdCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdCancel = value;
		}
	}

	internal virtual LVGroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual LVLabel lblRFServer
	{
		[CompilerGenerated]
		get
		{
			return _lblRFServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblRFServer = value;
		}
	}

	internal virtual LVTextBox txtRFServer
	{
		[CompilerGenerated]
		get
		{
			return _txtRFServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtRFServer = value;
		}
	}

	internal virtual LVGroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual LVButton cmdMail
	{
		[CompilerGenerated]
		get
		{
			return _cmdMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmdMail = value;
		}
	}

	internal virtual Panel Panel1
	{
		[CompilerGenerated]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual LVGroupBox GroupBoxWebKey
	{
		[CompilerGenerated]
		get
		{
			return _GroupBoxWebKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBoxWebKey = value;
		}
	}

	internal virtual LVTextBox txtActivation
	{
		[CompilerGenerated]
		get
		{
			return _txtActivation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtActivation = value;
		}
	}

	public frmLicense()
	{
		InitializeComponent();
		txtKey1.MaxReached += txtKey1_MaxReached;
		txtKey1.ProcessPaste += txtKey1_ProcessPaste;
		txtKey2.MaxReached += txtKey2_MaxReached;
		txtKey2.ProcessPaste += txtKey2_ProcessPaste;
		txtKey3.MaxReached += txtKey3_MaxReached;
		txtKey3.ProcessPaste += txtKey3_ProcessPaste;
		txtKey4.MaxReached += txtKey4_MaxReached;
		txtKey4.ProcessPaste += txtKey4_ProcessPaste;
		txtKey5.MaxReached += txtKey5_MaxReached;
		txtKey5.ProcessPaste += txtKey5_ProcessPaste;
		txtKey6.MaxReached += txtKey6_MaxReached;
		txtKey6.ProcessPaste += txtKey6_ProcessPaste;
		txtKey7.MaxReached += txtKey7_MaxReached;
		txtKey7.ProcessPaste += txtKey7_ProcessPaste;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		txtKey1.MaxReached -= txtKey1_MaxReached;
		txtKey1.ProcessPaste -= txtKey1_ProcessPaste;
		txtKey2.MaxReached -= txtKey2_MaxReached;
		txtKey2.ProcessPaste -= txtKey2_ProcessPaste;
		txtKey3.MaxReached -= txtKey3_MaxReached;
		txtKey3.ProcessPaste -= txtKey3_ProcessPaste;
		txtKey4.MaxReached -= txtKey4_MaxReached;
		txtKey4.ProcessPaste -= txtKey4_ProcessPaste;
		txtKey5.MaxReached -= txtKey5_MaxReached;
		txtKey5.ProcessPaste -= txtKey5_ProcessPaste;
		txtKey6.MaxReached -= txtKey6_MaxReached;
		txtKey6.ProcessPaste -= txtKey6_ProcessPaste;
		txtKey7.MaxReached -= txtKey7_MaxReached;
		txtKey7.ProcessPaste -= txtKey7_ProcessPaste;
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmLicense));
		this.txtKey7 = new LVMain.frmLicense.MyTextBox();
		this.txtKey6 = new LVMain.frmLicense.MyTextBox();
		this.txtKey5 = new LVMain.frmLicense.MyTextBox();
		this.txtKey4 = new LVMain.frmLicense.MyTextBox();
		this.txtKey3 = new LVMain.frmLicense.MyTextBox();
		this.txtKey2 = new LVMain.frmLicense.MyTextBox();
		this.txtKey1 = new LVMain.frmLicense.MyTextBox();
		this._cmdOK = new Mantis.LVision.Win32.LVButton();
		this._cmdCancel = new Mantis.LVision.Win32.LVButton();
		this.txtKey8 = new LVMain.frmLicense.MyTextBox();
		this._GroupBox1 = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._lblRFServer = new Mantis.LVision.Win32.LVLabel();
		this._txtRFServer = new Mantis.LVision.Win32.LVTextBox();
		this._txtActivation = new Mantis.LVision.Win32.LVTextBox();
		this._GroupBox2 = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._cmdMail = new Mantis.LVision.Win32.LVButton();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._GroupBoxWebKey = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this.TextBoxWebKey = new Mantis.LVision.Win32.LVTextBox();
		this._GroupBox1.SuspendLayout();
		this._GroupBox2.SuspendLayout();
		this._Panel1.SuspendLayout();
		this._GroupBoxWebKey.SuspendLayout();
		base.SuspendLayout();
		this.txtKey7.AllowMultipleUpdate = true;
		this.txtKey7.Condition = "";
		this.txtKey7.Conversion = null;
		this.txtKey7.Country = null;
		this.txtKey7.CountryText = null;
		this.txtKey7.DefaultText = null;
		this.txtKey7.ExtraMessageCodes = null;
		this.txtKey7.FieldName = null;
		this.txtKey7.Identifier = 0;
		this.txtKey7.IdentifierName = null;
		this.txtKey7.Location = new System.Drawing.Point(344, 24);
		this.txtKey7.LVLabelControl = null;
		this.txtKey7.LVLinkLabelControl = null;
		this.txtKey7.MaxLength = 4;
		this.txtKey7.MessageCode = null;
		this.txtKey7.Name = "txtKey7";
		this.txtKey7.previouscolor = System.Drawing.Color.Empty;
		this.txtKey7.Required = false;
		this.txtKey7.ReverseSearch = false;
		this.txtKey7.SearchUOMCombo = null;
		this.txtKey7.SearchValue = null;
		this.txtKey7.SelectField = "";
		this.txtKey7.Size = new System.Drawing.Size(48, 20);
		this.txtKey7.TabIndex = 6;
		this.txtKey7.TableName = "";
		this.txtKey7.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey6.AllowMultipleUpdate = true;
		this.txtKey6.Condition = "";
		this.txtKey6.Conversion = null;
		this.txtKey6.Country = null;
		this.txtKey6.CountryText = null;
		this.txtKey6.DefaultText = null;
		this.txtKey6.ExtraMessageCodes = null;
		this.txtKey6.FieldName = null;
		this.txtKey6.Identifier = 0;
		this.txtKey6.IdentifierName = null;
		this.txtKey6.Location = new System.Drawing.Point(288, 24);
		this.txtKey6.LVLabelControl = null;
		this.txtKey6.LVLinkLabelControl = null;
		this.txtKey6.MaxLength = 99;
		this.txtKey6.MessageCode = null;
		this.txtKey6.Name = "txtKey6";
		this.txtKey6.previouscolor = System.Drawing.Color.Empty;
		this.txtKey6.Required = false;
		this.txtKey6.ReverseSearch = false;
		this.txtKey6.SearchUOMCombo = null;
		this.txtKey6.SearchValue = null;
		this.txtKey6.SelectField = "";
		this.txtKey6.Size = new System.Drawing.Size(48, 20);
		this.txtKey6.TabIndex = 5;
		this.txtKey6.TableName = "";
		this.txtKey6.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey5.AllowMultipleUpdate = true;
		this.txtKey5.Condition = "";
		this.txtKey5.Conversion = null;
		this.txtKey5.Country = null;
		this.txtKey5.CountryText = null;
		this.txtKey5.DefaultText = null;
		this.txtKey5.ExtraMessageCodes = null;
		this.txtKey5.FieldName = null;
		this.txtKey5.Identifier = 0;
		this.txtKey5.IdentifierName = null;
		this.txtKey5.Location = new System.Drawing.Point(232, 24);
		this.txtKey5.LVLabelControl = null;
		this.txtKey5.LVLinkLabelControl = null;
		this.txtKey5.MaxLength = 99;
		this.txtKey5.MessageCode = null;
		this.txtKey5.Name = "txtKey5";
		this.txtKey5.previouscolor = System.Drawing.Color.Empty;
		this.txtKey5.Required = false;
		this.txtKey5.ReverseSearch = false;
		this.txtKey5.SearchUOMCombo = null;
		this.txtKey5.SearchValue = null;
		this.txtKey5.SelectField = "";
		this.txtKey5.Size = new System.Drawing.Size(48, 20);
		this.txtKey5.TabIndex = 4;
		this.txtKey5.TableName = "";
		this.txtKey5.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey4.AllowMultipleUpdate = true;
		this.txtKey4.Condition = "";
		this.txtKey4.Conversion = null;
		this.txtKey4.Country = null;
		this.txtKey4.CountryText = null;
		this.txtKey4.DefaultText = null;
		this.txtKey4.ExtraMessageCodes = null;
		this.txtKey4.FieldName = null;
		this.txtKey4.Identifier = 0;
		this.txtKey4.IdentifierName = null;
		this.txtKey4.Location = new System.Drawing.Point(176, 24);
		this.txtKey4.LVLabelControl = null;
		this.txtKey4.LVLinkLabelControl = null;
		this.txtKey4.MaxLength = 99;
		this.txtKey4.MessageCode = null;
		this.txtKey4.Name = "txtKey4";
		this.txtKey4.previouscolor = System.Drawing.Color.Empty;
		this.txtKey4.Required = false;
		this.txtKey4.ReverseSearch = false;
		this.txtKey4.SearchUOMCombo = null;
		this.txtKey4.SearchValue = null;
		this.txtKey4.SelectField = "";
		this.txtKey4.Size = new System.Drawing.Size(48, 20);
		this.txtKey4.TabIndex = 3;
		this.txtKey4.TableName = "";
		this.txtKey4.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey3.AllowMultipleUpdate = true;
		this.txtKey3.Condition = "";
		this.txtKey3.Conversion = null;
		this.txtKey3.Country = null;
		this.txtKey3.CountryText = null;
		this.txtKey3.DefaultText = null;
		this.txtKey3.ExtraMessageCodes = null;
		this.txtKey3.FieldName = null;
		this.txtKey3.Identifier = 0;
		this.txtKey3.IdentifierName = null;
		this.txtKey3.Location = new System.Drawing.Point(120, 24);
		this.txtKey3.LVLabelControl = null;
		this.txtKey3.LVLinkLabelControl = null;
		this.txtKey3.MaxLength = 99;
		this.txtKey3.MessageCode = null;
		this.txtKey3.Name = "txtKey3";
		this.txtKey3.previouscolor = System.Drawing.Color.Empty;
		this.txtKey3.Required = false;
		this.txtKey3.ReverseSearch = false;
		this.txtKey3.SearchUOMCombo = null;
		this.txtKey3.SearchValue = null;
		this.txtKey3.SelectField = "";
		this.txtKey3.Size = new System.Drawing.Size(48, 20);
		this.txtKey3.TabIndex = 2;
		this.txtKey3.TableName = "";
		this.txtKey3.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey2.AllowMultipleUpdate = true;
		this.txtKey2.Condition = "";
		this.txtKey2.Conversion = null;
		this.txtKey2.Country = null;
		this.txtKey2.CountryText = null;
		this.txtKey2.DefaultText = null;
		this.txtKey2.ExtraMessageCodes = null;
		this.txtKey2.FieldName = null;
		this.txtKey2.Identifier = 0;
		this.txtKey2.IdentifierName = null;
		this.txtKey2.Location = new System.Drawing.Point(64, 24);
		this.txtKey2.LVLabelControl = null;
		this.txtKey2.LVLinkLabelControl = null;
		this.txtKey2.MaxLength = 99;
		this.txtKey2.MessageCode = null;
		this.txtKey2.Name = "txtKey2";
		this.txtKey2.previouscolor = System.Drawing.Color.Empty;
		this.txtKey2.Required = false;
		this.txtKey2.ReverseSearch = false;
		this.txtKey2.SearchUOMCombo = null;
		this.txtKey2.SearchValue = null;
		this.txtKey2.SelectField = "";
		this.txtKey2.Size = new System.Drawing.Size(48, 20);
		this.txtKey2.TabIndex = 1;
		this.txtKey2.TableName = "";
		this.txtKey2.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.txtKey1.AllowMultipleUpdate = true;
		this.txtKey1.Condition = "";
		this.txtKey1.Conversion = null;
		this.txtKey1.Country = null;
		this.txtKey1.CountryText = null;
		this.txtKey1.DefaultText = null;
		this.txtKey1.ExtraMessageCodes = null;
		this.txtKey1.FieldName = null;
		this.txtKey1.Identifier = 0;
		this.txtKey1.IdentifierName = null;
		this.txtKey1.Location = new System.Drawing.Point(8, 24);
		this.txtKey1.LVLabelControl = null;
		this.txtKey1.LVLinkLabelControl = null;
		this.txtKey1.MaxLength = 99;
		this.txtKey1.MessageCode = null;
		this.txtKey1.Name = "txtKey1";
		this.txtKey1.previouscolor = System.Drawing.Color.Empty;
		this.txtKey1.Required = false;
		this.txtKey1.ReverseSearch = false;
		this.txtKey1.SearchUOMCombo = null;
		this.txtKey1.SearchValue = null;
		this.txtKey1.SelectField = "";
		this.txtKey1.Size = new System.Drawing.Size(48, 20);
		this.txtKey1.TabIndex = 0;
		this.txtKey1.TableName = "";
		this.txtKey1.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._cmdOK.AllowMultipleUpdate = true;
		this._cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._cmdOK.ExtraMessageCodes = null;
		this._cmdOK.Image = null;
		this._cmdOK.Location = new System.Drawing.Point(232, 17);
		this._cmdOK.MessageCode = null;
		this._cmdOK.Name = "cmdOK";
		this._cmdOK.Size = new System.Drawing.Size(75, 23);
		this._cmdOK.TabIndex = 3;
		this._cmdOK.Text = "Ok";
		this._cmdCancel.AllowMultipleUpdate = true;
		this._cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._cmdCancel.ExtraMessageCodes = null;
		this._cmdCancel.Image = null;
		this._cmdCancel.Location = new System.Drawing.Point(313, 17);
		this._cmdCancel.MessageCode = null;
		this._cmdCancel.Name = "cmdCancel";
		this._cmdCancel.Size = new System.Drawing.Size(75, 23);
		this._cmdCancel.TabIndex = 4;
		this._cmdCancel.Text = "Cancel";
		this.txtKey8.AllowMultipleUpdate = true;
		this.txtKey8.Condition = "";
		this.txtKey8.Conversion = null;
		this.txtKey8.Country = null;
		this.txtKey8.CountryText = null;
		this.txtKey8.DefaultText = null;
		this.txtKey8.ExtraMessageCodes = null;
		this.txtKey8.FieldName = null;
		this.txtKey8.Identifier = 0;
		this.txtKey8.IdentifierName = null;
		this.txtKey8.Location = new System.Drawing.Point(400, 24);
		this.txtKey8.LVLabelControl = null;
		this.txtKey8.LVLinkLabelControl = null;
		this.txtKey8.MaxLength = 4;
		this.txtKey8.MessageCode = null;
		this.txtKey8.Name = "txtKey8";
		this.txtKey8.previouscolor = System.Drawing.Color.Empty;
		this.txtKey8.Required = false;
		this.txtKey8.ReverseSearch = false;
		this.txtKey8.SearchUOMCombo = null;
		this.txtKey8.SearchValue = null;
		this.txtKey8.SelectField = "";
		this.txtKey8.Size = new System.Drawing.Size(48, 20);
		this.txtKey8.TabIndex = 7;
		this.txtKey8.TableName = "";
		this.txtKey8.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._GroupBox1.Condition = null;
		this._GroupBox1.Controls.Add(this.txtKey2);
		this._GroupBox1.Controls.Add(this.txtKey5);
		this._GroupBox1.Controls.Add(this.txtKey7);
		this._GroupBox1.Controls.Add(this.txtKey6);
		this._GroupBox1.Controls.Add(this.txtKey3);
		this._GroupBox1.Controls.Add(this.txtKey4);
		this._GroupBox1.Controls.Add(this.txtKey8);
		this._GroupBox1.Controls.Add(this.txtKey1);
		this._GroupBox1.DifferentSubSelect = false;
		this._GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
		this._GroupBox1.ExtraMessageCodes = null;
		this._GroupBox1.FieldName = null;
		this._GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._GroupBox1.Identity = null;
		this._GroupBox1.Location = new System.Drawing.Point(5, 49);
		this._GroupBox1.MessageCode = null;
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Operant = null;
		this._GroupBox1.Selectfield = null;
		this._GroupBox1.Size = new System.Drawing.Size(472, 56);
		this._GroupBox1.TabIndex = 0;
		this._GroupBox1.TableName = "";
		this._GroupBox1.TabStop = false;
		this._GroupBox1.Text = "Key";
		this._lblRFServer.ExtraMessageCodes = null;
		this._lblRFServer.FieldName = null;
		this._lblRFServer.Location = new System.Drawing.Point(3, 19);
		this._lblRFServer.MessageCode = null;
		this._lblRFServer.Name = "lblRFServer";
		this._lblRFServer.Size = new System.Drawing.Size(66, 16);
		this._lblRFServer.TabIndex = 1;
		this._lblRFServer.TableName = "";
		this._lblRFServer.Text = "RF Server:";
		this._lblRFServer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._lblRFServer.Visible = false;
		this._txtRFServer.AllowMultipleUpdate = true;
		this._txtRFServer.Condition = "";
		this._txtRFServer.Conversion = null;
		this._txtRFServer.Country = null;
		this._txtRFServer.CountryText = null;
		this._txtRFServer.DefaultText = null;
		this._txtRFServer.ExtraMessageCodes = null;
		this._txtRFServer.FieldName = null;
		this._txtRFServer.Identifier = 0;
		this._txtRFServer.IdentifierName = null;
		this._txtRFServer.Location = new System.Drawing.Point(73, 19);
		this._txtRFServer.LVLabelControl = null;
		this._txtRFServer.LVLinkLabelControl = null;
		this._txtRFServer.MessageCode = null;
		this._txtRFServer.Name = "txtRFServer";
		this._txtRFServer.previouscolor = System.Drawing.Color.Empty;
		this._txtRFServer.Required = false;
		this._txtRFServer.ReverseSearch = false;
		this._txtRFServer.SearchUOMCombo = null;
		this._txtRFServer.SearchValue = null;
		this._txtRFServer.SelectField = "";
		this._txtRFServer.Size = new System.Drawing.Size(151, 20);
		this._txtRFServer.TabIndex = 2;
		this._txtRFServer.TableName = "";
		this._txtRFServer.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._txtRFServer.Visible = false;
		this._txtActivation.AllowMultipleUpdate = true;
		this._txtActivation.BackColor = System.Drawing.SystemColors.Control;
		this._txtActivation.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._txtActivation.Condition = "";
		this._txtActivation.Conversion = null;
		this._txtActivation.Country = null;
		this._txtActivation.CountryText = null;
		this._txtActivation.DefaultText = null;
		this._txtActivation.ExtraMessageCodes = null;
		this._txtActivation.FieldName = null;
		this._txtActivation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 161);
		this._txtActivation.ForeColor = System.Drawing.Color.Red;
		this._txtActivation.Identifier = 0;
		this._txtActivation.IdentifierName = null;
		this._txtActivation.Location = new System.Drawing.Point(8, 23);
		this._txtActivation.LVLabelControl = null;
		this._txtActivation.LVLinkLabelControl = null;
		this._txtActivation.MessageCode = null;
		this._txtActivation.Name = "txtActivation";
		this._txtActivation.previouscolor = System.Drawing.Color.Empty;
		this._txtActivation.ReadOnly = true;
		this._txtActivation.Required = false;
		this._txtActivation.ReverseSearch = false;
		this._txtActivation.SearchUOMCombo = null;
		this._txtActivation.SearchValue = null;
		this._txtActivation.SelectField = "";
		this._txtActivation.Size = new System.Drawing.Size(448, 13);
		this._txtActivation.TabIndex = 5;
		this._txtActivation.TableName = "";
		this._txtActivation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._txtActivation.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._GroupBox2.Condition = null;
		this._GroupBox2.Controls.Add(this._txtActivation);
		this._GroupBox2.DifferentSubSelect = false;
		this._GroupBox2.Dock = System.Windows.Forms.DockStyle.Top;
		this._GroupBox2.ExtraMessageCodes = null;
		this._GroupBox2.FieldName = null;
		this._GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._GroupBox2.Identity = null;
		this._GroupBox2.Location = new System.Drawing.Point(5, 2);
		this._GroupBox2.MessageCode = null;
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Operant = null;
		this._GroupBox2.Selectfield = null;
		this._GroupBox2.Size = new System.Drawing.Size(472, 47);
		this._GroupBox2.TabIndex = 6;
		this._GroupBox2.TableName = "";
		this._GroupBox2.TabStop = false;
		this._GroupBox2.Text = "Activation Key";
		this._cmdMail.AllowMultipleUpdate = true;
		this._cmdMail.DialogResult = System.Windows.Forms.DialogResult.Yes;
		this._cmdMail.ExtraMessageCodes = null;
		this._cmdMail.Image = null;
		this._cmdMail.Location = new System.Drawing.Point(393, 17);
		this._cmdMail.MessageCode = null;
		this._cmdMail.Name = "cmdMail";
		this._cmdMail.Size = new System.Drawing.Size(75, 23);
		this._cmdMail.TabIndex = 7;
		this._cmdMail.Text = "Mail";
		this._Panel1.Controls.Add(this._txtRFServer);
		this._Panel1.Controls.Add(this._cmdMail);
		this._Panel1.Controls.Add(this._cmdOK);
		this._Panel1.Controls.Add(this._cmdCancel);
		this._Panel1.Controls.Add(this._lblRFServer);
		this._Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._Panel1.Location = new System.Drawing.Point(5, 205);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(472, 51);
		this._Panel1.TabIndex = 8;
		this._GroupBoxWebKey.Condition = null;
		this._GroupBoxWebKey.Controls.Add(this.TextBoxWebKey);
		this._GroupBoxWebKey.DifferentSubSelect = false;
		this._GroupBoxWebKey.Dock = System.Windows.Forms.DockStyle.Top;
		this._GroupBoxWebKey.ExtraMessageCodes = null;
		this._GroupBoxWebKey.FieldName = null;
		this._GroupBoxWebKey.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._GroupBoxWebKey.Identity = null;
		this._GroupBoxWebKey.Location = new System.Drawing.Point(5, 105);
		this._GroupBoxWebKey.MessageCode = null;
		this._GroupBoxWebKey.Name = "GroupBoxWebKey";
		this._GroupBoxWebKey.Operant = null;
		this._GroupBoxWebKey.Selectfield = null;
		this._GroupBoxWebKey.Size = new System.Drawing.Size(472, 91);
		this._GroupBoxWebKey.TabIndex = 9;
		this._GroupBoxWebKey.TableName = "";
		this._GroupBoxWebKey.TabStop = false;
		this._GroupBoxWebKey.Text = "Web Key";
		this.TextBoxWebKey.AllowMultipleUpdate = true;
		this.TextBoxWebKey.Condition = "";
		this.TextBoxWebKey.Conversion = null;
		this.TextBoxWebKey.Country = null;
		this.TextBoxWebKey.CountryText = null;
		this.TextBoxWebKey.DefaultText = null;
		this.TextBoxWebKey.ExtraMessageCodes = null;
		this.TextBoxWebKey.FieldName = null;
		this.TextBoxWebKey.Identifier = 0;
		this.TextBoxWebKey.IdentifierName = null;
		this.TextBoxWebKey.Location = new System.Drawing.Point(8, 19);
		this.TextBoxWebKey.LVLabelControl = null;
		this.TextBoxWebKey.LVLinkLabelControl = null;
		this.TextBoxWebKey.MessageCode = null;
		this.TextBoxWebKey.Multiline = true;
		this.TextBoxWebKey.Name = "TextBoxWebKey";
		this.TextBoxWebKey.previouscolor = System.Drawing.Color.Empty;
		this.TextBoxWebKey.Required = false;
		this.TextBoxWebKey.ReverseSearch = false;
		this.TextBoxWebKey.SearchUOMCombo = null;
		this.TextBoxWebKey.SearchValue = null;
		this.TextBoxWebKey.SelectField = "";
		this.TextBoxWebKey.Size = new System.Drawing.Size(448, 66);
		this.TextBoxWebKey.TabIndex = 1;
		this.TextBoxWebKey.TableName = "";
		this.TextBoxWebKey.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		base.AcceptButton = this._cmdOK;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.CancelButton = this._cmdCancel;
		base.ClientSize = new System.Drawing.Size(482, 258);
		base.ControlBox = false;
		base.Controls.Add(this._GroupBoxWebKey);
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._GroupBox2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmLicense";
		base.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "License Key";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		this._GroupBox2.ResumeLayout(false);
		this._GroupBox2.PerformLayout();
		this._Panel1.ResumeLayout(false);
		this._Panel1.PerformLayout();
		this._GroupBoxWebKey.ResumeLayout(false);
		this._GroupBoxWebKey.PerformLayout();
		base.ResumeLayout(false);
	}

	private void txtKey1_MaxReached(object sender, EventArgs e)
	{
		txtKey2.Focus();
	}

	private void txtKey2_MaxReached(object sender, EventArgs e)
	{
		txtKey3.Focus();
	}

	private void txtKey3_MaxReached(object sender, EventArgs e)
	{
		txtKey4.Focus();
	}

	private void txtKey4_MaxReached(object sender, EventArgs e)
	{
		txtKey5.Focus();
	}

	private void txtKey5_MaxReached(object sender, EventArgs e)
	{
		txtKey6.Focus();
	}

	private void txtKey6_MaxReached(object sender, EventArgs e)
	{
		txtKey7.Focus();
	}

	private void txtKey7_MaxReached(object sender, EventArgs e)
	{
		txtKey8.Focus();
	}

	private void txtKey1_ProcessPaste(object sender, string s)
	{
		txtKey2.Text = s;
	}

	private void txtKey2_ProcessPaste(object sender, string s)
	{
		txtKey3.Text = s;
	}

	private void txtKey3_ProcessPaste(object sender, string s)
	{
		txtKey4.Text = s;
	}

	private void txtKey4_ProcessPaste(object sender, string s)
	{
		txtKey5.Text = s;
	}

	private void txtKey5_ProcessPaste(object sender, string s)
	{
		txtKey6.Text = s;
	}

	private void txtKey6_ProcessPaste(object sender, string s)
	{
		txtKey7.Text = s;
	}

	private void txtKey7_ProcessPaste(object sender, string s)
	{
		txtKey8.Text = s;
	}
}
