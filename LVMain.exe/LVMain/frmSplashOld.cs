using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace LVMain;

public class frmSplashOld : Form, ISplashForm
{
	private static string m_title;

	private const int AW_HIDE = 65536;

	private const int AW_ACTIVATE = 131072;

	private const int AW_HOR_POSITIVE = 1;

	private const int AW_HOR_NEGATIVE = 2;

	private const int AW_SLIDE = 262144;

	private const int AW_BLEND = 524288;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblVersion")]
	private RadLabel _lblVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LogoPanel")]
	private Panel _LogoPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("MainSplashPanel")]
	private Panel _MainSplashPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("StatusPanel")]
	private Panel _StatusPanel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStatusInfo")]
	private Label _lblStatusInfo;

	private IContainer components;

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
			_lblVersion = value;
		}
	}

	internal virtual Panel LogoPanel
	{
		[CompilerGenerated]
		get
		{
			return _LogoPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LogoPanel = value;
		}
	}

	internal virtual Panel MainSplashPanel
	{
		[CompilerGenerated]
		get
		{
			return _MainSplashPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_MainSplashPanel = value;
		}
	}

	internal virtual Panel StatusPanel
	{
		[CompilerGenerated]
		get
		{
			return _StatusPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_StatusPanel = value;
		}
	}

	internal virtual Label lblStatusInfo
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
			_lblStatusInfo = value;
		}
	}

	public bool TerminalServices { get; set; }

	public static bool IsEasy
	{
		set
		{
			if (!value)
			{
				m_title = "Mantis Logistics Vision";
			}
			else
			{
				m_title = "Mantis Easy Logistics";
			}
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern int AnimateWindow(IntPtr hwand, int dwTime, int dwFlags);

	static frmSplashOld()
	{
		m_title = "";
		Control.CheckForIllegalCrossThreadCalls = false;
	}

	public frmSplashOld()
	{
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

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			if (LogoPanel != null)
			{
				LogoPanel.BackgroundImage.Dispose();
				LogoPanel.BackgroundImage = null;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmSplashOld));
		this._lblStatusInfo = new System.Windows.Forms.Label();
		this._MainSplashPanel = new System.Windows.Forms.Panel();
		this._LogoPanel = new System.Windows.Forms.Panel();
		this._StatusPanel = new System.Windows.Forms.Panel();
		this._lblVersion = new Telerik.WinControls.UI.RadLabel();
		this._MainSplashPanel.SuspendLayout();
		this._StatusPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._lblVersion).BeginInit();
		base.SuspendLayout();
		this._lblStatusInfo.BackColor = System.Drawing.Color.White;
		this._lblStatusInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._lblStatusInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._lblStatusInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 161);
		this._lblStatusInfo.ForeColor = System.Drawing.Color.Black;
		this._lblStatusInfo.Location = new System.Drawing.Point(0, 0);
		this._lblStatusInfo.Name = "lblStatusInfo";
		this._lblStatusInfo.Size = new System.Drawing.Size(488, 25);
		this._lblStatusInfo.TabIndex = 0;
		this._lblStatusInfo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this._lblStatusInfo.UseCompatibleTextRendering = true;
		this._MainSplashPanel.BackColor = System.Drawing.Color.White;
		this._MainSplashPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._MainSplashPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._MainSplashPanel.Controls.Add(this._LogoPanel);
		this._MainSplashPanel.Controls.Add(this._StatusPanel);
		this._MainSplashPanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this._MainSplashPanel.Location = new System.Drawing.Point(0, 0);
		this._MainSplashPanel.Name = "MainSplashPanel";
		this._MainSplashPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
		this._MainSplashPanel.Size = new System.Drawing.Size(490, 350);
		this._MainSplashPanel.TabIndex = 1;
		this._LogoPanel.BackgroundImage = (System.Drawing.Image)resources.GetObject("LogoPanel.BackgroundImage");
		this._LogoPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		this._LogoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this._LogoPanel.Location = new System.Drawing.Point(0, 0);
		this._LogoPanel.Name = "LogoPanel";
		this._LogoPanel.Size = new System.Drawing.Size(488, 318);
		this._LogoPanel.TabIndex = 3;
		this._StatusPanel.Controls.Add(this._lblVersion);
		this._StatusPanel.Controls.Add(this._lblStatusInfo);
		this._StatusPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._StatusPanel.Location = new System.Drawing.Point(0, 318);
		this._StatusPanel.Name = "StatusPanel";
		this._StatusPanel.Size = new System.Drawing.Size(488, 25);
		this._StatusPanel.TabIndex = 4;
		this._lblVersion.AutoSize = false;
		this._lblVersion.BackColor = System.Drawing.Color.White;
		this._lblVersion.Dock = System.Windows.Forms.DockStyle.Top;
		this._lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._lblVersion.ForeColor = System.Drawing.Color.Black;
		this._lblVersion.Location = new System.Drawing.Point(0, 0);
		this._lblVersion.Name = "lblVersion";
		this._lblVersion.RootElement.ForeColor = System.Drawing.Color.Black;
		this._lblVersion.Size = new System.Drawing.Size(488, 13);
		this._lblVersion.TabIndex = 2;
		this._lblVersion.Text = "<html><span style=\"color: #808080\"><span style=\"color: #000000\">Version 3+ :</span> {ver} ({bdate})</span></html>";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		base.ClientSize = new System.Drawing.Size(490, 350);
		base.Controls.Add(this._MainSplashPanel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "frmSplashOld";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmSplashOld";
		this._MainSplashPanel.ResumeLayout(false);
		this._StatusPanel.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._lblVersion).EndInit();
		base.ResumeLayout(false);
	}

	public void SetStatusInfo(string NewStatusInfo)
	{
		lblStatusInfo.Text = "\r\n" + NewStatusInfo;
	}

	void ISplashForm.SetStatusInfo(string NewStatusInfo)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetStatusInfo
		this.SetStatusInfo(NewStatusInfo);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!TerminalServices)
		{
			AnimateWindow(Handle, 200, 655360);
		}
		Refresh();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		base.OnClosing(e);
		if (!e.Cancel && !TerminalServices)
		{
			AnimateWindow(Handle, 200, 589824);
		}
	}
}
