using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmFolder : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private LVPanelControl _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel2")]
	private LVPanelControl _Panel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel1")]
	private LVLabel _LvLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel2")]
	private LVLabel _LvLabel2;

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
	[AccessedThroughProperty("txtName")]
	private LVTextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtDescription")]
	private LVTextBox _txtDescription;

	public string FolderName;

	public string FolderDescription;

	internal virtual LVPanelControl Panel1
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

	internal virtual LVPanelControl Panel2
	{
		[CompilerGenerated]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual LVLabel LvLabel1
	{
		[CompilerGenerated]
		get
		{
			return _LvLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvLabel1 = value;
		}
	}

	internal virtual LVLabel LvLabel2
	{
		[CompilerGenerated]
		get
		{
			return _LvLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvLabel2 = value;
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
			EventHandler value2 = cmdOK_Click;
			LVButton lVButton = _cmdOK;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_cmdOK = value;
			lVButton = _cmdOK;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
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
			EventHandler value2 = cmdCancel_Click;
			LVButton lVButton = _cmdCancel;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_cmdCancel = value;
			lVButton = _cmdCancel;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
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

	internal virtual LVTextBox txtDescription
	{
		[CompilerGenerated]
		get
		{
			return _txtDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDescription = value;
		}
	}

	public frmFolder()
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
		System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager(typeof(Mantis.LVision.Users.frmFolder));
		this._Panel1 = new Mantis.LVision.Win32.LVPanelControl();
		this._LvLabel2 = new Mantis.LVision.Win32.LVLabel();
		this._LvLabel1 = new Mantis.LVision.Win32.LVLabel();
		this._txtDescription = new Mantis.LVision.Win32.LVTextBox();
		this._txtName = new Mantis.LVision.Win32.LVTextBox();
		this._Panel2 = new Mantis.LVision.Win32.LVPanelControl();
		this._cmdCancel = new Mantis.LVision.Win32.LVButton();
		this._cmdOK = new Mantis.LVision.Win32.LVButton();
		this._Panel1.SuspendLayout();
		this._Panel2.SuspendLayout();
		base.SuspendLayout();
		this._Panel1.Controls.AddRange(new System.Windows.Forms.Control[4] { this._LvLabel2, this._LvLabel1, this._txtDescription, this._txtName });
		this._Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(392, 112);
		this._Panel1.TabIndex = 0;
		this._LvLabel2.FieldName = null;
		this._LvLabel2.Location = new System.Drawing.Point(16, 64);
		this._LvLabel2.MessageCode = null;
		this._LvLabel2.Name = "LvLabel2";
		this._LvLabel2.Size = new System.Drawing.Size(100, 16);
		this._LvLabel2.TabIndex = 3;
		this._LvLabel2.TableName = "";
		this._LvLabel2.Text = "Description";
		this._LvLabel1.FieldName = null;
		this._LvLabel1.Location = new System.Drawing.Point(16, 32);
		this._LvLabel1.MessageCode = null;
		this._LvLabel1.Name = "LvLabel1";
		this._LvLabel1.Size = new System.Drawing.Size(100, 16);
		this._LvLabel1.TabIndex = 2;
		this._LvLabel1.TableName = "";
		this._LvLabel1.Text = "Name";
		this._txtDescription.AllowMultipleUpdate = true;
		this._txtDescription.Condition = "";
		this._txtDescription.Conversion = null;
		this._txtDescription.DefaultText = null;
		this._txtDescription.FieldName = null;
		this._txtDescription.Identifier = 0;
		this._txtDescription.Location = new System.Drawing.Point(128, 62);
		this._txtDescription.LVLabelControl = null;
		this._txtDescription.LVLinkLabelControl = null;
		this._txtDescription.MessageCode = null;
		this._txtDescription.Name = "txtDescription";
		this._txtDescription.Required = false;
		this._txtDescription.SearchUOMCombo = null;
		this._txtDescription.SearchValue = null;
		this._txtDescription.SelectField = "";
		this._txtDescription.Size = new System.Drawing.Size(248, 20);
		this._txtDescription.TabIndex = 1;
		this._txtDescription.TableName = "";
		this._txtDescription.Text = "";
		this._txtName.AllowMultipleUpdate = true;
		this._txtName.Condition = "";
		this._txtName.Conversion = null;
		this._txtName.DefaultText = null;
		this._txtName.FieldName = null;
		this._txtName.Identifier = 0;
		this._txtName.Location = new System.Drawing.Point(128, 30);
		this._txtName.LVLabelControl = null;
		this._txtName.LVLinkLabelControl = null;
		this._txtName.MessageCode = null;
		this._txtName.Name = "txtName";
		this._txtName.Required = false;
		this._txtName.SearchUOMCombo = null;
		this._txtName.SearchValue = null;
		this._txtName.SelectField = "";
		this._txtName.Size = new System.Drawing.Size(128, 20);
		this._txtName.TabIndex = 0;
		this._txtName.TableName = "";
		this._txtName.Text = "";
		this._Panel2.Controls.AddRange(new System.Windows.Forms.Control[2] { this._cmdCancel, this._cmdOK });
		this._Panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._Panel2.Location = new System.Drawing.Point(0, 112);
		this._Panel2.Name = "Panel2";
		this._Panel2.Size = new System.Drawing.Size(392, 56);
		this._Panel2.TabIndex = 1;
		this._cmdCancel.AllowMultipleUpdate = true;
		this._cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdCancel.Location = new System.Drawing.Point(296, 16);
		this._cmdCancel.MessageCode = null;
		this._cmdCancel.Name = "cmdCancel";
		this._cmdCancel.TabIndex = 1;
		this._cmdCancel.Text = "Cancel";
		this._cmdOK.AllowMultipleUpdate = true;
		this._cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._cmdOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdOK.Location = new System.Drawing.Point(208, 16);
		this._cmdOK.MessageCode = null;
		this._cmdOK.Name = "cmdOK";
		this._cmdOK.TabIndex = 0;
		this._cmdOK.Text = "OK";
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.ClientSize = new System.Drawing.Size(392, 168);
		base.Controls.AddRange(new System.Windows.Forms.Control[2] { this._Panel1, this._Panel2 });
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmFolder";
		this._Panel1.ResumeLayout(false);
		this._Panel2.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public override bool LVInitialize()
	{
		bool result;
		try
		{
			base.LVInitialize();
			Messages messages = new Messages();
			Messages messages2 = messages;
			LVMessage[] arrMessages = new LVMessage[1]
			{
				new LVMessage("NewAction")
			};
			messages2.AssignMessagesToControls(this, ref arrMessages);
			messages = null;
			txtDescription.Text = FolderDescription;
			txtName.Text = FolderName;
			Text = GetFormMessage("NewAction");
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtName.Text, string.Empty, TextCompare: false) != 0)
		{
			FolderDescription = txtDescription.Text;
			FolderName = txtName.Text;
			Close();
		}
	}

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		FolderName = string.Empty;
		Close();
	}
}
