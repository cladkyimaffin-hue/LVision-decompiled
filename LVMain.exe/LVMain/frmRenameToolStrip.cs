using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
public class frmRenameToolStrip : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtToolStripName")]
	private TextBox _txtToolStripName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblToolStripName")]
	private Label _lblToolStripName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	internal virtual TextBox txtToolStripName
	{
		[CompilerGenerated]
		get
		{
			return _txtToolStripName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtToolStripName = value;
		}
	}

	internal virtual Label lblToolStripName
	{
		[CompilerGenerated]
		get
		{
			return _lblToolStripName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblToolStripName = value;
		}
	}

	internal virtual Button btnOK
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
			Button button = _btnOK;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnOK = value;
			button = _btnOK;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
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
			Button button = _btnCancel;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCancel = value;
			button = _btnCancel;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public string TitleText
	{
		set
		{
			Text = value;
		}
	}

	public string ButtonOKText
	{
		set
		{
			btnOK.Text = value;
		}
	}

	public string ButtonCancelText
	{
		set
		{
			btnCancel.Text = value;
		}
	}

	public string LabelText
	{
		set
		{
			lblToolStripName.Text = value;
		}
	}

	public string ToolStripName
	{
		get
		{
			return txtToolStripName.Text;
		}
		set
		{
			txtToolStripName.Text = value;
		}
	}

	public frmRenameToolStrip()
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
		this._txtToolStripName = new System.Windows.Forms.TextBox();
		this._lblToolStripName = new System.Windows.Forms.Label();
		this._btnOK = new System.Windows.Forms.Button();
		this._btnCancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this._txtToolStripName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtToolStripName.Location = new System.Drawing.Point(12, 25);
		this._txtToolStripName.Name = "txtToolStripName";
		this._txtToolStripName.Size = new System.Drawing.Size(214, 20);
		this._txtToolStripName.TabIndex = 0;
		this._lblToolStripName.Location = new System.Drawing.Point(9, 9);
		this._lblToolStripName.Name = "lblToolStripName";
		this._lblToolStripName.Size = new System.Drawing.Size(75, 13);
		this._lblToolStripName.TabIndex = 3;
		this._lblToolStripName.Text = "Toolbar name:";
		this._btnOK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnOK.Location = new System.Drawing.Point(70, 51);
		this._btnOK.Name = "btnOK";
		this._btnOK.Size = new System.Drawing.Size(75, 23);
		this._btnOK.TabIndex = 1;
		this._btnOK.Text = "OK";
		this._btnOK.UseVisualStyleBackColor = true;
		this._btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnCancel.Location = new System.Drawing.Point(151, 51);
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.Size = new System.Drawing.Size(75, 23);
		this._btnCancel.TabIndex = 2;
		this._btnCancel.Text = "Cancel";
		this._btnCancel.UseVisualStyleBackColor = true;
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btnCancel;
		base.ClientSize = new System.Drawing.Size(238, 86);
		base.ControlBox = false;
		base.Controls.Add(this._btnCancel);
		base.Controls.Add(this._btnOK);
		base.Controls.Add(this._lblToolStripName);
		base.Controls.Add(this._txtToolStripName);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Name = "frmRenameToolStrip";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Rename / Name Toolbar";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}
}
