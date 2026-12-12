using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;

namespace Mantis.LVision.Login;

public class frmChangePassword_Design : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblOldPassword")]
	private LVLabel _lblOldPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtOldPassword")]
	private LVTextBox _txtOldPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdOK")]
	private LVButton _cmdOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmdCancel")]
	private LVButton _cmdCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvGroupBox1")]
	private LVGroupBox _LvGroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblNewPassword")]
	private LVLabel _lblNewPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtNewPasssword")]
	private LVTextBox _txtNewPasssword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblConfirm")]
	private LVLabel _lblConfirm;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtConfirm")]
	private LVTextBox _txtConfirm;

	internal virtual LVLabel lblOldPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblOldPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOldPassword = value;
		}
	}

	internal virtual LVTextBox txtOldPassword
	{
		[CompilerGenerated]
		get
		{
			return _txtOldPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtOldPassword = value;
		}
	}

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

	internal virtual LVGroupBox LvGroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _LvGroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvGroupBox1 = value;
		}
	}

	internal virtual LVLabel lblNewPassword
	{
		[CompilerGenerated]
		get
		{
			return _lblNewPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblNewPassword = value;
		}
	}

	internal virtual LVTextBox txtNewPasssword
	{
		[CompilerGenerated]
		get
		{
			return _txtNewPasssword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNewPasssword = value;
		}
	}

	internal virtual LVLabel lblConfirm
	{
		[CompilerGenerated]
		get
		{
			return _lblConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblConfirm = value;
		}
	}

	internal virtual LVTextBox txtConfirm
	{
		[CompilerGenerated]
		get
		{
			return _txtConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtConfirm = value;
		}
	}

	public frmChangePassword_Design()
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

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mantis.LVision.Login.frmChangePassword_Design));
		this._lblOldPassword = new Mantis.LVision.Win32.LVLabel();
		this._txtOldPassword = new Mantis.LVision.Win32.LVTextBox();
		this._cmdOK = new Mantis.LVision.Win32.LVButton();
		this._cmdCancel = new Mantis.LVision.Win32.LVButton();
		this._LvGroupBox1 = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._lblConfirm = new Mantis.LVision.Win32.LVLabel();
		this._txtConfirm = new Mantis.LVision.Win32.LVTextBox();
		this._lblNewPassword = new Mantis.LVision.Win32.LVLabel();
		this._txtNewPasssword = new Mantis.LVision.Win32.LVTextBox();
		this._LvGroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._lblOldPassword.EnabledForEasy = true;
		this._lblOldPassword.ExtraMessageCodes = null;
		this._lblOldPassword.FieldName = null;
		this._lblOldPassword.Location = new System.Drawing.Point(8, 28);
		this._lblOldPassword.MessageCode = "OldPassword";
		this._lblOldPassword.Name = "lblOldPassword";
		this._lblOldPassword.Size = new System.Drawing.Size(208, 18);
		this._lblOldPassword.TabIndex = 0;
		this._lblOldPassword.TableName = "";
		this._lblOldPassword.Text = "OldPassword";
		this._lblOldPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtOldPassword.AllowMultipleUpdate = true;
		this._txtOldPassword.Condition = "";
		this._txtOldPassword.Conversion = null;
		this._txtOldPassword.DefaultText = null;
		this._txtOldPassword.EnabledForEasy = true;
		this._txtOldPassword.ExtraMessageCodes = null;
		this._txtOldPassword.FieldName = null;
		this._txtOldPassword.Identifier = 0;
		this._txtOldPassword.IdentifierName = null;
		this._txtOldPassword.Location = new System.Drawing.Point(8, 46);
		this._txtOldPassword.LVLabelControl = null;
		this._txtOldPassword.LVLinkLabelControl = null;
		this._txtOldPassword.MessageCode = null;
		this._txtOldPassword.Name = "txtOldPassword";
		this._txtOldPassword.PasswordChar = '*';
		this._txtOldPassword.previouscolor = System.Drawing.Color.Empty;
		this._txtOldPassword.Required = false;
		this._txtOldPassword.ReverseSearch = false;
		this._txtOldPassword.SearchUOMCombo = null;
		this._txtOldPassword.SearchValue = null;
		this._txtOldPassword.SecureAccess = true;
		this._txtOldPassword.SelectField = "";
		this._txtOldPassword.Size = new System.Drawing.Size(208, 20);
		this._txtOldPassword.TabIndex = 1;
		this._txtOldPassword.TableName = "";
		this._txtOldPassword.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._cmdOK.AllowMultipleUpdate = true;
		this._cmdOK.ExtraMessageCodes = null;
		this._cmdOK.Image = null;
		this._cmdOK.Location = new System.Drawing.Point(336, 111);
		this._cmdOK.MessageCode = null;
		this._cmdOK.Name = "cmdOK";
		this._cmdOK.SecureAccess = true;
		this._cmdOK.Size = new System.Drawing.Size(75, 26);
		this._cmdOK.TabIndex = 6;
		this._cmdOK.Text = "Ok";
		this._cmdCancel.AllowMultipleUpdate = true;
		this._cmdCancel.ExtraMessageCodes = null;
		this._cmdCancel.Image = null;
		this._cmdCancel.Location = new System.Drawing.Point(336, 148);
		this._cmdCancel.MessageCode = null;
		this._cmdCancel.Name = "cmdCancel";
		this._cmdCancel.SecureAccess = true;
		this._cmdCancel.Size = new System.Drawing.Size(75, 26);
		this._cmdCancel.TabIndex = 7;
		this._cmdCancel.Text = "Cancel";
		this._LvGroupBox1.Condition = null;
		this._LvGroupBox1.Controls.Add(this._lblConfirm);
		this._LvGroupBox1.Controls.Add(this._txtConfirm);
		this._LvGroupBox1.Controls.Add(this._lblNewPassword);
		this._LvGroupBox1.Controls.Add(this._txtNewPasssword);
		this._LvGroupBox1.Controls.Add(this._lblOldPassword);
		this._LvGroupBox1.Controls.Add(this._txtOldPassword);
		this._LvGroupBox1.Controls.Add(this._cmdOK);
		this._LvGroupBox1.Controls.Add(this._cmdCancel);
		this._LvGroupBox1.DifferentSubSelect = false;
		this._LvGroupBox1.EnabledForEasy = true;
		this._LvGroupBox1.ExtraMessageCodes = null;
		this._LvGroupBox1.FieldName = null;
		this._LvGroupBox1.Identity = null;
		this._LvGroupBox1.Location = new System.Drawing.Point(16, 9);
		this._LvGroupBox1.MessageCode = null;
		this._LvGroupBox1.Name = "LvGroupBox1";
		this._LvGroupBox1.Operant = null;
		this._LvGroupBox1.Selectfield = null;
		this._LvGroupBox1.Size = new System.Drawing.Size(440, 194);
		this._LvGroupBox1.TabIndex = 8;
		this._LvGroupBox1.TableName = "";
		this._LvGroupBox1.TabStop = false;
		this._lblConfirm.EnabledForEasy = true;
		this._lblConfirm.ExtraMessageCodes = null;
		this._lblConfirm.FieldName = null;
		this._lblConfirm.Location = new System.Drawing.Point(8, 120);
		this._lblConfirm.MessageCode = "Confirm";
		this._lblConfirm.Name = "lblConfirm";
		this._lblConfirm.Size = new System.Drawing.Size(208, 18);
		this._lblConfirm.TabIndex = 4;
		this._lblConfirm.TableName = "";
		this._lblConfirm.Text = "Confirm";
		this._lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtConfirm.AllowMultipleUpdate = true;
		this._txtConfirm.Condition = "";
		this._txtConfirm.Conversion = null;
		this._txtConfirm.DefaultText = null;
		this._txtConfirm.EnabledForEasy = true;
		this._txtConfirm.ExtraMessageCodes = null;
		this._txtConfirm.FieldName = null;
		this._txtConfirm.Identifier = 0;
		this._txtConfirm.IdentifierName = null;
		this._txtConfirm.Location = new System.Drawing.Point(8, 138);
		this._txtConfirm.LVLabelControl = null;
		this._txtConfirm.LVLinkLabelControl = null;
		this._txtConfirm.MessageCode = null;
		this._txtConfirm.Name = "txtConfirm";
		this._txtConfirm.PasswordChar = '*';
		this._txtConfirm.previouscolor = System.Drawing.Color.Empty;
		this._txtConfirm.Required = false;
		this._txtConfirm.ReverseSearch = false;
		this._txtConfirm.SearchUOMCombo = null;
		this._txtConfirm.SearchValue = null;
		this._txtConfirm.SecureAccess = true;
		this._txtConfirm.SelectField = "";
		this._txtConfirm.Size = new System.Drawing.Size(208, 20);
		this._txtConfirm.TabIndex = 5;
		this._txtConfirm.TableName = "";
		this._txtConfirm.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblNewPassword.EnabledForEasy = true;
		this._lblNewPassword.ExtraMessageCodes = null;
		this._lblNewPassword.FieldName = null;
		this._lblNewPassword.Location = new System.Drawing.Point(8, 74);
		this._lblNewPassword.MessageCode = "NewPassword";
		this._lblNewPassword.Name = "lblNewPassword";
		this._lblNewPassword.Size = new System.Drawing.Size(200, 18);
		this._lblNewPassword.TabIndex = 2;
		this._lblNewPassword.TableName = "";
		this._lblNewPassword.Text = "NewPassword";
		this._lblNewPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtNewPasssword.AllowMultipleUpdate = true;
		this._txtNewPasssword.Condition = "";
		this._txtNewPasssword.Conversion = null;
		this._txtNewPasssword.DefaultText = null;
		this._txtNewPasssword.EnabledForEasy = true;
		this._txtNewPasssword.ExtraMessageCodes = null;
		this._txtNewPasssword.FieldName = null;
		this._txtNewPasssword.Identifier = 0;
		this._txtNewPasssword.IdentifierName = null;
		this._txtNewPasssword.Location = new System.Drawing.Point(8, 92);
		this._txtNewPasssword.LVLabelControl = null;
		this._txtNewPasssword.LVLinkLabelControl = null;
		this._txtNewPasssword.MessageCode = null;
		this._txtNewPasssword.Name = "txtNewPasssword";
		this._txtNewPasssword.PasswordChar = '*';
		this._txtNewPasssword.previouscolor = System.Drawing.Color.Empty;
		this._txtNewPasssword.Required = false;
		this._txtNewPasssword.ReverseSearch = false;
		this._txtNewPasssword.SearchUOMCombo = null;
		this._txtNewPasssword.SearchValue = null;
		this._txtNewPasssword.SecureAccess = true;
		this._txtNewPasssword.SelectField = "";
		this._txtNewPasssword.Size = new System.Drawing.Size(208, 20);
		this._txtNewPasssword.TabIndex = 3;
		this._txtNewPasssword.TableName = "";
		this._txtNewPasssword.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 15);
		base.ClientSize = new System.Drawing.Size(475, 210);
		base.Controls.Add(this._LvGroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmChangePassword_Design";
		base.RootElement.ApplyShapeToControl = true;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "";
		this._LvGroupBox1.ResumeLayout(false);
		this._LvGroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}
}
