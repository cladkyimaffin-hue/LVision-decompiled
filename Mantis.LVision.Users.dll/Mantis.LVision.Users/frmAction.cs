using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class frmAction : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tvActions")]
	private LVTreeView _tvActions;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlActions")]
	private LVPanelControl _pnlActions;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlCommands")]
	private LVPanelControl _pnlCommands;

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
	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private LVPanelControl _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblImage")]
	private LVLinklabel _lblImage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cndRemove")]
	private LVButton _cndRemove;

	private string m_Filename;

	private byte[] m_ActionImage;

	private DataRow m_Row;

	private object m_TagExtra;

	internal virtual LVTreeView tvActions
	{
		[CompilerGenerated]
		get
		{
			return _tvActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			TreeViewEventHandler value2 = tvActions_AfterSelect;
			EventHandler value3 = tvActions_DoubleClick;
			ItemDragEventHandler value4 = tvActions_ItemDrag;
			LVTreeView lVTreeView = _tvActions;
			if (lVTreeView != null)
			{
				lVTreeView.AfterSelect -= value2;
				lVTreeView.DoubleClick -= value3;
				lVTreeView.ItemDrag -= value4;
			}
			_tvActions = value;
			lVTreeView = _tvActions;
			if (lVTreeView != null)
			{
				lVTreeView.AfterSelect += value2;
				lVTreeView.DoubleClick += value3;
				lVTreeView.ItemDrag += value4;
			}
		}
	}

	internal virtual LVPanelControl pnlActions
	{
		[CompilerGenerated]
		get
		{
			return _pnlActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlActions = value;
		}
	}

	internal virtual LVPanelControl pnlCommands
	{
		[CompilerGenerated]
		get
		{
			return _pnlCommands;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlCommands = value;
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

	internal virtual ImageList ImageList1
	{
		[CompilerGenerated]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ImageList1 = value;
		}
	}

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

	internal virtual PictureBox PictureBox1
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual LVLinklabel lblImage
	{
		[CompilerGenerated]
		get
		{
			return _lblImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblImage_LinkClicked;
			LVLinklabel lVLinklabel = _lblImage;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked -= value2;
			}
			_lblImage = value;
			lVLinklabel = _lblImage;
			if (lVLinklabel != null)
			{
				lVLinklabel.LinkClicked += value2;
			}
		}
	}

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

	internal virtual LVButton cndRemove
	{
		[CompilerGenerated]
		get
		{
			return _cndRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cndRemove_Click;
			LVButton lVButton = _cndRemove;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_cndRemove = value;
			lVButton = _cndRemove;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	public byte[] ActionImage
	{
		get
		{
			return m_ActionImage;
		}
		set
		{
			m_ActionImage = value;
		}
	}

	public DataRow Datarow
	{
		get
		{
			return m_Row;
		}
		set
		{
			m_Row = value;
		}
	}

	public object TagExtra
	{
		get
		{
			return m_TagExtra;
		}
		set
		{
			m_TagExtra = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public frmAction()
	{
		m_Row = null;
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
		this.components = new System.ComponentModel.Container();
		System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager(typeof(Mantis.LVision.Users.frmAction));
		this._tvActions = new Mantis.LVision.Win32.LVTreeView();
		this._ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this._pnlActions = new Mantis.LVision.Win32.LVPanelControl();
		this._Panel1 = new Mantis.LVision.Win32.LVPanelControl();
		this._cndRemove = new Mantis.LVision.Win32.LVButton();
		this._PictureBox1 = new System.Windows.Forms.PictureBox();
		this._lblImage = new Mantis.LVision.Win32.LVLinklabel();
		this._pnlCommands = new Mantis.LVision.Win32.LVPanelControl();
		this._cmdCancel = new Mantis.LVision.Win32.LVButton();
		this._cmdOK = new Mantis.LVision.Win32.LVButton();
		this._OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this._pnlActions.SuspendLayout();
		this._Panel1.SuspendLayout();
		this._pnlCommands.SuspendLayout();
		base.SuspendLayout();
		this._tvActions.BackColor = System.Drawing.SystemColors.Window;
		this._tvActions.Dock = System.Windows.Forms.DockStyle.Fill;
		this._tvActions.HideSelection = false;
		this._tvActions.ImageList = this._ImageList1;
		this._tvActions.Location = new System.Drawing.Point(0, 48);
		this._tvActions.Name = "tvActions";
		this._tvActions.Size = new System.Drawing.Size(414, 180);
		this._tvActions.TabIndex = 0;
		this._ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this._ImageList1.ImageSize = new System.Drawing.Size(16, 16);
		this._ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resourceManager.GetObject("ImageList1.ImageStream");
		this._ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this._pnlActions.Controls.AddRange(new System.Windows.Forms.Control[2] { this._tvActions, this._Panel1 });
		this._pnlActions.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlActions.Location = new System.Drawing.Point(5, 5);
		this._pnlActions.Name = "pnlActions";
		this._pnlActions.Size = new System.Drawing.Size(414, 228);
		this._pnlActions.TabIndex = 1;
		this._Panel1.Controls.AddRange(new System.Windows.Forms.Control[3] { this._cndRemove, this._PictureBox1, this._lblImage });
		this._Panel1.Dock = System.Windows.Forms.DockStyle.Top;
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(414, 48);
		this._Panel1.TabIndex = 1;
		this._cndRemove.AllowMultipleUpdate = true;
		this._cndRemove.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cndRemove.Location = new System.Drawing.Point(168, 13);
		this._cndRemove.MessageCode = "Remove";
		this._cndRemove.Name = "cndRemove";
		this._cndRemove.TabIndex = 8;
		this._cndRemove.Text = "Remove";
		this._PictureBox1.Image = (System.Drawing.Bitmap)resourceManager.GetObject("PictureBox1.Image");
		this._PictureBox1.Location = new System.Drawing.Point(136, 16);
		this._PictureBox1.Name = "PictureBox1";
		this._PictureBox1.Size = new System.Drawing.Size(16, 16);
		this._PictureBox1.TabIndex = 7;
		this._PictureBox1.TabStop = false;
		this._lblImage.FieldName = null;
		this._lblImage.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._lblImage.Info_AssemblyName = null;
		this._lblImage.Info_ConstructParam = null;
		this._lblImage.Info_DataCombo = null;
		this._lblImage.Info_FormName = null;
		this._lblImage.Info_FormNameSearch = null;
		this._lblImage.Info_MainForm = null;
		this._lblImage.LinkColor = System.Drawing.Color.FromArgb(0, 0, 192);
		this._lblImage.Location = new System.Drawing.Point(8, 16);
		this._lblImage.MessageCode = "Image";
		this._lblImage.Name = "lblImage";
		this._lblImage.Size = new System.Drawing.Size(112, 16);
		this._lblImage.TabIndex = 6;
		this._lblImage.TableName = "";
		this._lblImage.TabStop = true;
		this._lblImage.Text = "Image";
		this._lblImage.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this._pnlCommands.Controls.AddRange(new System.Windows.Forms.Control[2] { this._cmdCancel, this._cmdOK });
		this._pnlCommands.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._pnlCommands.Location = new System.Drawing.Point(5, 233);
		this._pnlCommands.Name = "pnlCommands";
		this._pnlCommands.Size = new System.Drawing.Size(414, 48);
		this._pnlCommands.TabIndex = 2;
		this._cmdCancel.AllowMultipleUpdate = true;
		this._cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdCancel.Location = new System.Drawing.Point(328, 16);
		this._cmdCancel.MessageCode = "Cancel";
		this._cmdCancel.Name = "cmdCancel";
		this._cmdCancel.TabIndex = 1;
		this._cmdCancel.Text = "Cancel";
		this._cmdOK.AllowMultipleUpdate = true;
		this._cmdOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdOK.Location = new System.Drawing.Point(24, 16);
		this._cmdOK.MessageCode = "OK";
		this._cmdOK.Name = "cmdOK";
		this._cmdOK.TabIndex = 0;
		this._cmdOK.Text = "OK";
		this._OpenFileDialog1.Filter = "Bitmap files|*.bmp|Icon Files|*.ico|All files|*.*";
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.ClientSize = new System.Drawing.Size(424, 286);
		base.Controls.AddRange(new System.Windows.Forms.Control[2] { this._pnlActions, this._pnlCommands });
		base.DockPadding.All = 5;
		base.Icon = (System.Drawing.Icon)resourceManager.GetObject("$this.Icon");
		base.Name = "frmAction";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "";
		this._pnlActions.ResumeLayout(false);
		this._Panel1.ResumeLayout(false);
		this._pnlCommands.ResumeLayout(false);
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
				new LVMessage("Favorites")
			};
			messages2.AssignMessagesToControls(this, ref arrMessages);
			messages = null;
			if (Operators.CompareString(lblImage.Text, string.Empty, TextCompare: false) == 0)
			{
				lblImage.Text = "Image:";
			}
			CActions.FillActions(this, tvActions);
			Text = GetFormMessage("Favorites");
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

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		Datarow = null;
		ActionImage = null;
		m_Filename = string.Empty;
		Close();
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		OK();
	}

	private void OK()
	{
		try
		{
			if (tvActions.SelectedNode != null)
			{
				if (tvActions.SelectedNode.Tag is DataRow)
				{
					Datarow = (DataRow)tvActions.SelectedNode.Tag;
				}
				else
				{
					Datarow = null;
				}
				if ((Datarow != null) & (PictureBox1.Image != null))
				{
					ActionImage = CImage.SerializeImage(PictureBox1.Image);
				}
				if (Datarow != null)
				{
					Close();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void tvActions_AfterSelect(object sender, TreeViewEventArgs e)
	{
		if (tvActions.SelectedNode == null)
		{
			cmdOK.Enabled = false;
		}
		else
		{
			cmdOK.Enabled = true;
		}
	}

	private void tvActions_DoubleClick(object sender, EventArgs e)
	{
		if (tvActions.SelectedNode != null)
		{
			OK();
		}
	}

	private void lblImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			OpenFileDialog1.Filter = "Bitmap files|*.bmp|Icon Files|*.ico|Image files|*.bmp;*.ico|All files|*.*";
			OpenFileDialog1.CheckFileExists = true;
			OpenFileDialog1.CheckPathExists = true;
			OpenFileDialog1.Multiselect = false;
			OpenFileDialog1.ShowDialog(this);
			if (Operators.CompareString(OpenFileDialog1.FileName, string.Empty, TextCompare: false) != 0)
			{
				m_Filename = OpenFileDialog1.FileName;
				PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void cndRemove_Click(object sender, EventArgs e)
	{
		PictureBox1.Image = null;
		ActionImage = null;
		m_Filename = string.Empty;
	}

	private void tvActions_ItemDrag(object sender, ItemDragEventArgs e)
	{
		try
		{
			if (e.Item != null)
			{
				if (((TreeNode)e.Item).Tag is DataRow)
				{
					Datarow = (DataRow)((TreeNode)e.Item).Tag;
				}
				else
				{
					Datarow = null;
				}
				if ((Datarow != null) & (PictureBox1.Image != null))
				{
					ActionImage = CImage.SerializeImage(PictureBox1.Image);
				}
				if (Datarow != null)
				{
					DataObject data = new DataObject("NewRowAction", this);
					DoDragDrop(data, DragDropEffects.All);
				}
				else
				{
					DataObject data = new DataObject("NewRowAction", ((TreeNode)e.Item).Text);
					DoDragDrop(data, DragDropEffects.All);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
