using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LVMain.My.Resources;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

[DesignerGenerated]
public class frmSplash : Form, ISplashForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblVersion")]
	private RadLabel _lblVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCopyright")]
	private RadLabel _lblCopyright;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStatusInfo")]
	private RadLabel _lblStatusInfo;

	protected virtual RadLabel lblVersion
	{
		[CompilerGenerated]
		get
		{
			return _lblVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			RadLabel radLabel = _lblVersion;
			if (radLabel != null)
			{
				radLabel.MouseMove -= value2;
			}
			_lblVersion = value;
			radLabel = _lblVersion;
			if (radLabel != null)
			{
				radLabel.MouseMove += value2;
			}
		}
	}

	protected virtual RadLabel lblCopyright
	{
		[CompilerGenerated]
		get
		{
			return _lblCopyright;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			RadLabel radLabel = _lblCopyright;
			if (radLabel != null)
			{
				radLabel.MouseMove -= value2;
			}
			_lblCopyright = value;
			radLabel = _lblCopyright;
			if (radLabel != null)
			{
				radLabel.MouseMove += value2;
			}
		}
	}

	protected virtual RadLabel lblStatusInfo
	{
		[CompilerGenerated]
		get
		{
			return _lblStatusInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = FormOnMouseMove;
			RadLabel radLabel = _lblStatusInfo;
			if (radLabel != null)
			{
				radLabel.MouseMove -= value2;
			}
			_lblStatusInfo = value;
			radLabel = _lblStatusInfo;
			if (radLabel != null)
			{
				radLabel.MouseMove += value2;
			}
		}
	}

	public override Image BackgroundImage
	{
		get
		{
			return base.BackgroundImage;
		}
		set
		{
			base.BackgroundImage = value;
			if (value != null)
			{
				Size = BackgroundImage.Size;
			}
		}
	}

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			CreateParams createParams2 = createParams;
			createParams.ExStyle &= -262145;
			return createParams;
		}
	}

	public bool TerminalServices { get; set; }

	public static bool IsEasy
	{
		set
		{
		}
	}

	[DebuggerNonUserCode]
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
		this._lblVersion = new Telerik.WinControls.UI.RadLabel();
		this._lblCopyright = new Telerik.WinControls.UI.RadLabel();
		this._lblStatusInfo = new Telerik.WinControls.UI.RadLabel();
		((System.ComponentModel.ISupportInitialize)this._lblVersion).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._lblCopyright).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._lblStatusInfo).BeginInit();
		base.SuspendLayout();
		this._lblVersion.AutoSize = false;
		this._lblVersion.BackColor = System.Drawing.Color.Transparent;
		this._lblVersion.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._lblVersion.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._lblVersion.ForeColor = System.Drawing.Color.White;
		this._lblVersion.Location = new System.Drawing.Point(0, 240);
		this._lblVersion.Name = "lblVersion";
		this._lblVersion.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
		this._lblVersion.Size = new System.Drawing.Size(488, 19);
		this._lblVersion.TabIndex = 3;
		this._lblVersion.Text = "<html><span style=\"font-size: 10pt; color: #ffffff\">Version 3+ : </span><span style=\"color: #cccccc; font-size: 10pt\">{ver} ({bdate})</span></html>";
		this._lblCopyright.BackColor = System.Drawing.Color.Transparent;
		this._lblCopyright.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._lblCopyright.ForeColor = System.Drawing.Color.White;
		this._lblCopyright.Location = new System.Drawing.Point(198, 165);
		this._lblCopyright.Name = "lblCopyright";
		this._lblCopyright.Size = new System.Drawing.Size(178, 14);
		this._lblCopyright.TabIndex = 4;
		this._lblCopyright.Text = "<html><span style=\"font-size: 7pt; color: #ffffff\">© ANT Technologies. All rights reserved</span></html>";
		this._lblStatusInfo.AutoSize = false;
		this._lblStatusInfo.BackColor = System.Drawing.Color.Transparent;
		this._lblStatusInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._lblStatusInfo.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._lblStatusInfo.ForeColor = System.Drawing.Color.White;
		this._lblStatusInfo.Location = new System.Drawing.Point(0, 259);
		this._lblStatusInfo.Name = "lblStatusInfo";
		this._lblStatusInfo.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
		this._lblStatusInfo.Size = new System.Drawing.Size(488, 19);
		this._lblStatusInfo.TabIndex = 5;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = LVMain.My.Resources.Resources.Logo;
		base.ClientSize = new System.Drawing.Size(488, 278);
		base.Controls.Add(this._lblVersion);
		base.Controls.Add(this._lblStatusInfo);
		base.Controls.Add(this._lblCopyright);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "frmSplash";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SplashForm";
		((System.ComponentModel.ISupportInitialize)this._lblVersion).EndInit();
		((System.ComponentModel.ISupportInitialize)this._lblCopyright).EndInit();
		((System.ComponentModel.ISupportInitialize)this._lblStatusInfo).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	static frmSplash()
	{
		Control.CheckForIllegalCrossThreadCalls = false;
	}

	private void FormOnMouseMove(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			NativeMethods.ReleaseCapture();
			NativeMethods.SendMessage(Handle, 161, 2, 0);
		}
	}

	public frmSplash()
	{
		MouseMove += FormOnMouseMove;
		InitializeComponent();
		if (BuildInfoNew.BuildVersion != null && BuildInfoNew.BuildVersion.Length > 0)
		{
			lblVersion.Text = lblVersion.Text.Replace("{ver}", BuildInfoNew.BuildVersion).Replace("{bdate}", BuildInfoNew.BuildDate);
		}
		else
		{
			lblVersion.Text = lblVersion.Text.Replace("{ver}", "").Replace("{bdate}", BuildInfoNew.BuildDate);
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 70)
		{
			object obj = Marshal.PtrToStructure(m.LParam, typeof(NativeMethods.WINDOWPOS));
			NativeMethods.WINDOWPOS structure = ((obj != null) ? ((NativeMethods.WINDOWPOS)obj) : default(NativeMethods.WINDOWPOS));
			if ((structure.flags & -1) != 0)
			{
				structure.flags |= 4;
			}
			Marshal.StructureToPtr(structure, m.LParam, fDeleteOld: true);
		}
		base.WndProc(ref m);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!TerminalServices)
		{
			NativeMethods.AnimateWindow(Handle, 200, NativeMethods.AnimateWindowFlags.AW_ACTIVATE | NativeMethods.AnimateWindowFlags.AW_BLEND);
		}
		Refresh();
	}

	public void SetStatusInfo(string NewStatusInfo)
	{
		if (InvokeRequired)
		{
			Invoke((VB_0024AnonymousDelegate_0)([SpecialName] () =>
			{
				SetStatusInfo(NewStatusInfo);
			}));
		}
		else
		{
			string text = "<html><span style=\"font-size: 10pt; color: #ffffff\">{text}</span></html>";
			lblStatusInfo.Text = text.Replace("{text}", NewStatusInfo);
		}
	}

	void ISplashForm.SetStatusInfo(string NewStatusInfo)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetStatusInfo
		this.SetStatusInfo(NewStatusInfo);
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
		if (!e.Cancel && !TerminalServices)
		{
			NativeMethods.AnimateWindow(Handle, 200, NativeMethods.AnimateWindowFlags.AW_HIDE | NativeMethods.AnimateWindowFlags.AW_BLEND);
		}
	}
}
