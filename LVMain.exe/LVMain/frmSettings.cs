using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class frmSettings : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDatabaseType")]
	private LVLabel _lblDatabaseType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboDatabaseType")]
	private LVCombobox _cboDatabaseType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblConnectionString")]
	private LVLabel _lblConnectionString;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtConnectionString")]
	private LVTextBox _txtConnectionString;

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
	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUsername")]
	private LVLabel _lblUsername;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblPassword")]
	private LVLabel _lblPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDatabase")]
	private LVLabel _lblDatabase;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtDatabase")]
	private TextBox _txtDatabase;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblServer")]
	private LVLabel _lblServer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtServer")]
	private TextBox _txtServer;

	internal virtual LVLabel lblDatabaseType
	{
		[CompilerGenerated]
		get
		{
			return _lblDatabaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDatabaseType = value;
		}
	}

	internal virtual LVCombobox cboDatabaseType
	{
		[CompilerGenerated]
		get
		{
			return _cboDatabaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cboDatabaseType_SelectedIndexChanged;
			LVCombobox lVCombobox = _cboDatabaseType;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cboDatabaseType = value;
			lVCombobox = _cboDatabaseType;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual LVLabel lblConnectionString
	{
		[CompilerGenerated]
		get
		{
			return _lblConnectionString;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblConnectionString = value;
		}
	}

	internal virtual LVTextBox txtConnectionString
	{
		[CompilerGenerated]
		get
		{
			return _txtConnectionString;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtConnectionString = value;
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
			_btnOK = value;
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

	internal virtual TextBox txtUserName
	{
		[CompilerGenerated]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtDatabase_TextChanged;
			TextBox textBox = _txtUserName;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			_txtUserName = value;
			textBox = _txtUserName;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	internal virtual LVLabel lblUsername
	{
		[CompilerGenerated]
		get
		{
			return _lblUsername;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUsername = value;
		}
	}

	internal virtual LVLabel lblPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual TextBox txtPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtDatabase_TextChanged;
			EventHandler value3 = txtDatabase_TextChanged;
			TextBox textBox = _txtPassword;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
				textBox.TextChanged -= value3;
			}
			_txtPassword = value;
			textBox = _txtPassword;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
				textBox.TextChanged += value3;
			}
		}
	}

	internal virtual LVLabel lblDatabase
	{
		[CompilerGenerated]
		get
		{
			return _lblDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDatabase = value;
		}
	}

	internal virtual TextBox txtDatabase
	{
		[CompilerGenerated]
		get
		{
			return _txtDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtDatabase_TextChanged;
			TextBox textBox = _txtDatabase;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			_txtDatabase = value;
			textBox = _txtDatabase;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	internal virtual LVLabel lblServer
	{
		[CompilerGenerated]
		get
		{
			return _lblServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblServer = value;
		}
	}

	internal virtual TextBox txtServer
	{
		[CompilerGenerated]
		get
		{
			return _txtServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtDatabase_TextChanged;
			TextBox textBox = _txtServer;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			_txtServer = value;
			textBox = _txtServer;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	public frmSettings()
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmSettings));
		this._lblDatabaseType = new Mantis.LVision.Win32.LVLabel();
		this._cboDatabaseType = new Mantis.LVision.Win32.LVCombobox();
		this._lblConnectionString = new Mantis.LVision.Win32.LVLabel();
		this._txtConnectionString = new Mantis.LVision.Win32.LVTextBox();
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._btnCancel = new Mantis.LVision.Win32.LVButton();
		this._txtUserName = new System.Windows.Forms.TextBox();
		this._lblUsername = new Mantis.LVision.Win32.LVLabel();
		this._lblPassword = new Mantis.LVision.Win32.LVLabel();
		this._txtPassword = new System.Windows.Forms.TextBox();
		this._lblDatabase = new Mantis.LVision.Win32.LVLabel();
		this._txtDatabase = new System.Windows.Forms.TextBox();
		this._lblServer = new Mantis.LVision.Win32.LVLabel();
		this._txtServer = new System.Windows.Forms.TextBox();
		base.SuspendLayout();
		this._lblDatabaseType.ExtraMessageCodes = null;
		this._lblDatabaseType.FieldName = null;
		this._lblDatabaseType.Location = new System.Drawing.Point(8, 16);
		this._lblDatabaseType.MessageCode = null;
		this._lblDatabaseType.Name = "lblDatabaseType";
		this._lblDatabaseType.Size = new System.Drawing.Size(100, 16);
		this._lblDatabaseType.TabIndex = 0;
		this._lblDatabaseType.TableName = "";
		this._lblDatabaseType.Text = "Database Type:";
		this._cboDatabaseType.AllowMultipleUpdate = true;
		this._cboDatabaseType.Condition = "";
		this._cboDatabaseType.DefaultValue = null;
		this._cboDatabaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboDatabaseType.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboDatabaseType.FieldName = null;
		this._cboDatabaseType.FieldValue = null;
		this._cboDatabaseType.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboDatabaseType.Fill_DataChanged = null;
		this._cboDatabaseType.Fill_Form = null;
		this._cboDatabaseType.Fill_Method = null;
		this._cboDatabaseType.Fill_OnOpenOnly = false;
		this._cboDatabaseType.Fill_Parameter = null;
		this._cboDatabaseType.Fill_Result = null;
		this._cboDatabaseType.Fill_TypeName = "FillCombo";
		this._cboDatabaseType.Identifier = 0;
		this._cboDatabaseType.IdentifierName = null;
		this._cboDatabaseType.Items.AddRange(new object[3] { "Generic", "Sql Server", "Oracle" });
		this._cboDatabaseType.Loading = false;
		this._cboDatabaseType.Location = new System.Drawing.Point(112, 14);
		this._cboDatabaseType.LVLabelControl = this._lblDatabaseType;
		this._cboDatabaseType.LVLinkLabelControl = null;
		this._cboDatabaseType.MessageCode = null;
		this._cboDatabaseType.Name = "cboDatabaseType";
		this._cboDatabaseType.previouscolor = System.Drawing.Color.Empty;
		this._cboDatabaseType.PreviousIndex = -1;
		this._cboDatabaseType.Required = false;
		this._cboDatabaseType.ReverseSearch = false;
		this._cboDatabaseType.SearchValue = null;
		this._cboDatabaseType.SelectField = "";
		this._cboDatabaseType.ShowContnentToolTip = true;
		this._cboDatabaseType.Size = new System.Drawing.Size(283, 21);
		this._cboDatabaseType.TabIndex = 1;
		this._cboDatabaseType.TableName = "";
		this._lblConnectionString.ExtraMessageCodes = null;
		this._lblConnectionString.FieldName = null;
		this._lblConnectionString.Location = new System.Drawing.Point(3, 211);
		this._lblConnectionString.MessageCode = null;
		this._lblConnectionString.Name = "lblConnectionString";
		this._lblConnectionString.Size = new System.Drawing.Size(100, 16);
		this._lblConnectionString.TabIndex = 10;
		this._lblConnectionString.TableName = "";
		this._lblConnectionString.Text = "Connection String:";
		this._txtConnectionString.AllowMultipleUpdate = true;
		this._txtConnectionString.Condition = "";
		this._txtConnectionString.Conversion = null;
		this._txtConnectionString.DefaultText = null;
		this._txtConnectionString.ExtraMessageCodes = null;
		this._txtConnectionString.FieldName = null;
		this._txtConnectionString.Identifier = 0;
		this._txtConnectionString.IdentifierName = null;
		this._txtConnectionString.Location = new System.Drawing.Point(107, 209);
		this._txtConnectionString.LVLabelControl = this._lblConnectionString;
		this._txtConnectionString.LVLinkLabelControl = null;
		this._txtConnectionString.MessageCode = null;
		this._txtConnectionString.Multiline = true;
		this._txtConnectionString.Name = "txtConnectionString";
		this._txtConnectionString.previouscolor = System.Drawing.Color.Empty;
		this._txtConnectionString.Required = false;
		this._txtConnectionString.ReverseSearch = false;
		this._txtConnectionString.SearchUOMCombo = null;
		this._txtConnectionString.SearchValue = null;
		this._txtConnectionString.SelectField = "";
		this._txtConnectionString.Size = new System.Drawing.Size(288, 58);
		this._txtConnectionString.TabIndex = 11;
		this._txtConnectionString.TableName = "";
		this._txtConnectionString.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnOK.Image = null;
		this._btnOK.Location = new System.Drawing.Point(232, 288);
		this._btnOK.MessageCode = null;
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(75, 23);
		this._btnOK.TabIndex = 13;
		this._btnOK.Text = "Ok";
		this._btnCancel.AllowMultipleUpdate = true;
		this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnCancel.ExtraMessageCodes = null;
		this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnCancel.Image = null;
		this._btnCancel.Location = new System.Drawing.Point(320, 288);
		this._btnCancel.MessageCode = null;
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.Size = new System.Drawing.Size(75, 23);
		this._btnCancel.TabIndex = 14;
		this._btnCancel.Text = "Cancel";
		this._txtUserName.Location = new System.Drawing.Point(112, 52);
		this._txtUserName.Name = "txtUserName";
		this._txtUserName.Size = new System.Drawing.Size(283, 20);
		this._txtUserName.TabIndex = 3;
		this._lblUsername.ExtraMessageCodes = null;
		this._lblUsername.FieldName = null;
		this._lblUsername.Location = new System.Drawing.Point(6, 52);
		this._lblUsername.MessageCode = null;
		this._lblUsername.Name = "lblUsername";
		this._lblUsername.Size = new System.Drawing.Size(100, 16);
		this._lblUsername.TabIndex = 2;
		this._lblUsername.TableName = "";
		this._lblUsername.Text = "User Name:";
		this._lblPassword.ExtraMessageCodes = null;
		this._lblPassword.FieldName = null;
		this._lblPassword.Location = new System.Drawing.Point(6, 89);
		this._lblPassword.MessageCode = null;
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(100, 16);
		this._lblPassword.TabIndex = 4;
		this._lblPassword.TableName = "";
		this._lblPassword.Text = "Password:";
		this._txtPassword.Location = new System.Drawing.Point(112, 89);
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.Size = new System.Drawing.Size(283, 20);
		this._txtPassword.TabIndex = 5;
		this._lblDatabase.ExtraMessageCodes = null;
		this._lblDatabase.FieldName = null;
		this._lblDatabase.Location = new System.Drawing.Point(6, 167);
		this._lblDatabase.MessageCode = null;
		this._lblDatabase.Name = "lblDatabase";
		this._lblDatabase.Size = new System.Drawing.Size(100, 16);
		this._lblDatabase.TabIndex = 8;
		this._lblDatabase.TableName = "";
		this._lblDatabase.Text = "Database:";
		this._txtDatabase.Location = new System.Drawing.Point(112, 167);
		this._txtDatabase.Name = "txtDatabase";
		this._txtDatabase.Size = new System.Drawing.Size(283, 20);
		this._txtDatabase.TabIndex = 9;
		this._lblServer.ExtraMessageCodes = null;
		this._lblServer.FieldName = null;
		this._lblServer.Location = new System.Drawing.Point(6, 126);
		this._lblServer.MessageCode = null;
		this._lblServer.Name = "lblServer";
		this._lblServer.Size = new System.Drawing.Size(100, 16);
		this._lblServer.TabIndex = 6;
		this._lblServer.TableName = "";
		this._lblServer.Text = "Server:";
		this._txtServer.Location = new System.Drawing.Point(112, 126);
		this._txtServer.Name = "txtServer";
		this._txtServer.Size = new System.Drawing.Size(283, 20);
		this._txtServer.TabIndex = 7;
		base.AcceptButton = this._btnOK;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.CancelButton = this._btnCancel;
		base.ClientSize = new System.Drawing.Size(410, 320);
		base.Controls.Add(this._lblServer);
		base.Controls.Add(this._txtServer);
		base.Controls.Add(this._lblDatabase);
		base.Controls.Add(this._txtDatabase);
		base.Controls.Add(this._lblPassword);
		base.Controls.Add(this._txtPassword);
		base.Controls.Add(this._lblUsername);
		base.Controls.Add(this._txtUserName);
		base.Controls.Add(this._btnCancel);
		base.Controls.Add(this._btnOK);
		base.Controls.Add(this._txtConnectionString);
		base.Controls.Add(this._lblConnectionString);
		base.Controls.Add(this._cboDatabaseType);
		base.Controls.Add(this._lblDatabaseType);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmSettings";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Settings";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void SetConfig()
	{
		if (cboDatabaseType.SelectedIndex == 0)
		{
			txtConnectionString.Text = "Provider=SQLOLEDB;Initial Catalog=" + txtDatabase.Text + ";User Id=" + txtUserName.Text + ";Password=" + txtPassword.Text + ";Data source=" + txtServer.Text + ";";
		}
		else if (cboDatabaseType.SelectedIndex == 1)
		{
			if (Operators.CompareString(txtUserName.Text, string.Empty, TextCompare: false) == 0 && Operators.CompareString(txtPassword.Text, string.Empty, TextCompare: false) == 0)
			{
				txtConnectionString.Text = "Data Source=" + txtServer.Text + ";Initial catalog=" + txtDatabase.Text + ";Integrated Security=True;";
			}
			else
			{
				txtConnectionString.Text = "Data Source=" + txtServer.Text + ";Initial catalog=" + txtDatabase.Text + ";User ID=" + txtUserName.Text + ";Password=" + txtPassword.Text + ";";
			}
		}
		else if (cboDatabaseType.SelectedIndex == 2)
		{
			txtConnectionString.Text = "Data source=" + txtServer.Text + ";User Id=" + txtUserName.Text + ";Password=" + txtPassword.Text + ";";
		}
	}

	private void cboDatabaseType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cboDatabaseType.SelectedIndex == 0)
		{
			txtDatabase.Enabled = true;
			lblDatabase.Enabled = true;
			txtPassword.Enabled = true;
			lblPassword.Enabled = true;
			txtServer.Enabled = true;
			lblServer.Enabled = true;
			lblServer.Text = "Server:";
			txtUserName.Enabled = true;
			lblUsername.Enabled = true;
		}
		else if (cboDatabaseType.SelectedIndex == 1)
		{
			txtDatabase.Enabled = true;
			lblDatabase.Enabled = true;
			txtPassword.Enabled = true;
			lblPassword.Enabled = true;
			txtServer.Enabled = true;
			lblServer.Enabled = true;
			lblServer.Text = "Server:";
			txtUserName.Enabled = true;
			lblUsername.Enabled = true;
		}
		else if (cboDatabaseType.SelectedIndex == 2)
		{
			txtDatabase.Enabled = false;
			lblDatabase.Enabled = false;
			txtPassword.Enabled = true;
			lblPassword.Enabled = true;
			txtServer.Enabled = true;
			lblServer.Enabled = true;
			lblServer.Text = "Service:";
			txtUserName.Enabled = true;
			lblUsername.Enabled = true;
		}
		SetConfig();
	}

	private void txtDatabase_TextChanged(object sender, EventArgs e)
	{
		SetConfig();
	}
}
