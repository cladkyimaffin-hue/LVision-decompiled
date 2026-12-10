using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
public class frmPassword : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonOk")]
	private Button _ButtonOk;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	internal virtual Label lblPassword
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
			_txtPassword = value;
		}
	}

	internal virtual Button ButtonOk
	{
		[CompilerGenerated]
		get
		{
			return _ButtonOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonOk = value;
		}
	}

	internal virtual Button ButtonCancel
	{
		[CompilerGenerated]
		get
		{
			return _ButtonCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonCancel = value;
		}
	}

	internal virtual Label lblMessage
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

	public frmPassword()
	{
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
		this._lblPassword = new System.Windows.Forms.Label();
		this._txtPassword = new System.Windows.Forms.TextBox();
		this._ButtonOk = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._lblMessage = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this._lblPassword.Location = new System.Drawing.Point(12, 45);
		this._lblPassword.Name = "lblPassword";
		this._lblPassword.Size = new System.Drawing.Size(146, 16);
		this._lblPassword.TabIndex = 0;
		this._lblPassword.Text = "Password";
		this._txtPassword.Location = new System.Drawing.Point(15, 64);
		this._txtPassword.Name = "txtPassword";
		this._txtPassword.PasswordChar = '*';
		this._txtPassword.Size = new System.Drawing.Size(143, 20);
		this._txtPassword.TabIndex = 1;
		this._ButtonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOk.Location = new System.Drawing.Point(178, 62);
		this._ButtonOk.Name = "ButtonOk";
		this._ButtonOk.Size = new System.Drawing.Size(75, 23);
		this._ButtonOk.TabIndex = 2;
		this._ButtonOk.Text = "Ok";
		this._ButtonOk.UseVisualStyleBackColor = true;
		this._ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._ButtonCancel.Location = new System.Drawing.Point(259, 61);
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 3;
		this._ButtonCancel.Text = "Cancel";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		this._lblMessage.Location = new System.Drawing.Point(13, 2);
		this._lblMessage.Name = "lblMessage";
		this._lblMessage.Size = new System.Drawing.Size(321, 31);
		this._lblMessage.TabIndex = 4;
		this._lblMessage.Text = "The maximum inactivity time has been exceeded. Enter your password to unlock the application. ";
		base.AcceptButton = this._ButtonOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._ButtonCancel;
		base.ClientSize = new System.Drawing.Size(348, 90);
		base.ControlBox = false;
		base.Controls.Add(this._lblMessage);
		base.Controls.Add(this._ButtonCancel);
		base.Controls.Add(this._ButtonOk);
		base.Controls.Add(this._txtPassword);
		base.Controls.Add(this._lblPassword);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmPassword";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
