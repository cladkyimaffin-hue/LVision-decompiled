using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class MultiLineStringEditorForm : Form
{
	private UserControl _OrtherControl;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxEntry")]
	private TextBox _TextBoxEntry;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonOk")]
	private Button _ButtonOk;

	private static MultiLineStringEditorForm frmEdit = new MultiLineStringEditorForm();

	internal virtual TextBox TextBoxEntry
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxEntry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxEntry = value;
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

	public string MultiLineString
	{
		get
		{
			if (_OrtherControl != null)
			{
				return _OrtherControl.Text;
			}
			return TextBoxEntry.Text;
		}
		set
		{
			if (_OrtherControl != null)
			{
				_OrtherControl.Text = value;
			}
			else
			{
				TextBoxEntry.Text = value;
			}
		}
	}

	public MultiLineStringEditorForm()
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
		this._TextBoxEntry = new System.Windows.Forms.TextBox();
		this._ButtonCancel = new System.Windows.Forms.Button();
		this._ButtonOk = new System.Windows.Forms.Button();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._Panel1.SuspendLayout();
		base.SuspendLayout();
		this._TextBoxEntry.AcceptsReturn = true;
		this._TextBoxEntry.AcceptsTab = true;
		this._TextBoxEntry.Dock = System.Windows.Forms.DockStyle.Fill;
		this._TextBoxEntry.Location = new System.Drawing.Point(0, 0);
		this._TextBoxEntry.Multiline = true;
		this._TextBoxEntry.Name = "txtEntry";
		this._TextBoxEntry.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this._TextBoxEntry.Size = new System.Drawing.Size(690, 297);
		this._TextBoxEntry.TabIndex = 0;
		this._TextBoxEntry.Text = "Input";
		this._TextBoxEntry.WordWrap = false;
		this._ButtonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._ButtonCancel.Location = new System.Drawing.Point(610, 9);
		this._ButtonCancel.Name = "btnCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(72, 24);
		this._ButtonCancel.TabIndex = 4;
		this._ButtonCancel.Text = "&Cancel";
		this._ButtonOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOk.Location = new System.Drawing.Point(530, 9);
		this._ButtonOk.Name = "btnOk";
		this._ButtonOk.Size = new System.Drawing.Size(72, 24);
		this._ButtonOk.TabIndex = 3;
		this._ButtonOk.Text = "&Ok";
		this._Panel1.Controls.Add(this._ButtonOk);
		this._Panel1.Controls.Add(this._ButtonCancel);
		this._Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._Panel1.Location = new System.Drawing.Point(0, 297);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(690, 42);
		this._Panel1.TabIndex = 5;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.ClientSize = new System.Drawing.Size(690, 339);
		base.Controls.Add(this._TextBoxEntry);
		base.Controls.Add(this._Panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
		base.Name = "MultiLineStringEditorForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this._Panel1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void SetFormat(string format)
	{
		try
		{
			if (string.IsNullOrEmpty(format))
			{
				return;
			}
			object obj = Activator.CreateInstance("Mantis.LVision.TextEditor", "Mantis.LVision.TextEditor.TextEditorControl");
			if (obj != null && obj is ObjectHandle)
			{
				_OrtherControl = (UserControl)((ObjectHandle)obj).Unwrap();
				if (Controls.Contains(TextBoxEntry))
				{
					Controls.Remove(TextBoxEntry);
				}
				else if (Controls.Contains(_OrtherControl))
				{
					Controls.Remove(_OrtherControl);
				}
				_OrtherControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
				_OrtherControl.Name = "txtEntry";
				_OrtherControl.Size = new Size(690, 297);
				_OrtherControl.TabIndex = 0;
				_OrtherControl.Text = "Input";
				_OrtherControl.Dock = DockStyle.Fill;
				Controls.Add(_OrtherControl);
				_OrtherControl.BringToFront();
				_OrtherControl.GetType().GetMethod("SetHighlighting")?.Invoke(_OrtherControl, new object[1] { format });
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static bool Edit(ref string InputValue, string format)
	{
		frmEdit.SetFormat(format);
		frmEdit.MultiLineString = InputValue;
		if (frmEdit.ShowDialog() == DialogResult.OK)
		{
			InputValue = frmEdit.MultiLineString;
			return true;
		}
		return false;
	}

	public static bool Edit(ref string InputValue, string Title, string format)
	{
		frmEdit.Text = Title;
		return Edit(ref InputValue, format);
	}
}
