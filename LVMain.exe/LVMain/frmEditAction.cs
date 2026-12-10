using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
public class frmEditAction : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlIcon")]
	private LVPanel _pnlIcon;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel1")]
	private LVLabel _LvLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnBrowse")]
	private LVButton _btnBrowse;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtName")]
	private LVTextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private LVButton _btnCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private LVButton _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel2")]
	private LVLabel _LvLabel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDisplayImage")]
	private LVCheckBox _chkDisplayImage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDisplayText")]
	private LVCheckBox _chkDisplayText;

	private const string BROWSEIMAGE = "iVBORw0KGgoAAAANSUhEUgAAABQAAAAUCAYAAACNiR0NAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAADVJREFUOE9jYBgFoyEwGgLDNgTevFx0Ipsh6f/GlzdOA9mnoewTyGySPE91A0myfVTx4A8BAHiOMbEsImt7AAAAAElFTkSuQmCC";

	private bool m_ActionTextChanged;

	private string m_ActionText;

	private bool m_ImageChanged;

	private Image m_ActionImage;

	private Action m_Action;

	internal virtual LVPanel pnlIcon
	{
		[CompilerGenerated]
		get
		{
			return _pnlIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			PaintEventHandler value2 = pnlIcon_Paint;
			LVPanel lVPanel = _pnlIcon;
			if (lVPanel != null)
			{
				lVPanel.Paint -= value2;
			}
			_pnlIcon = value;
			lVPanel = _pnlIcon;
			if (lVPanel != null)
			{
				lVPanel.Paint += value2;
			}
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

	internal virtual LVButton btnBrowse
	{
		[CompilerGenerated]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			LVButton lVButton = _btnBrowse;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnBrowse = value;
			lVButton = _btnBrowse;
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
			EventHandler value2 = btnOK_Click;
			LVButton lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnOK = value;
			lVButton = _btnOK;
			if (lVButton != null)
			{
				lVButton.Click += value2;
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

	internal virtual LVCheckBox chkDisplayImage
	{
		[CompilerGenerated]
		get
		{
			return _chkDisplayImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkDisplayImage = value;
		}
	}

	internal virtual LVCheckBox chkDisplayText
	{
		[CompilerGenerated]
		get
		{
			return _chkDisplayText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkDisplayText = value;
		}
	}

	public bool DisplayImage
	{
		get
		{
			return chkDisplayImage.Checked;
		}
		set
		{
			chkDisplayImage.Checked = value;
		}
	}

	public bool DisplayText
	{
		get
		{
			return chkDisplayText.Checked;
		}
		set
		{
			chkDisplayText.Checked = value;
		}
	}

	public bool ActionTextChanged => m_ActionTextChanged;

	public string ActionText
	{
		get
		{
			return m_ActionText;
		}
		set
		{
			m_ActionText = value;
			txtName.Text = m_ActionText;
		}
	}

	public bool ImageChanged => m_ImageChanged;

	public Image ActionImage
	{
		get
		{
			return m_ActionImage;
		}
		set
		{
			m_ActionImage = value;
			pnlIcon.Invalidate();
		}
	}

	public Action Action
	{
		get
		{
			return m_Action;
		}
		set
		{
			m_Action = value;
		}
	}

	public frmEditAction()
	{
		m_ActionTextChanged = false;
		m_ActionText = "";
		m_ImageChanged = false;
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
				if (m_ActionImage != null)
				{
					m_ActionImage.Dispose();
				}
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
		this._pnlIcon = new Mantis.LVision.Win32.LVPanel();
		this._txtName = new Mantis.LVision.Win32.LVTextBox();
		this._LvLabel1 = new Mantis.LVision.Win32.LVLabel();
		this._btnBrowse = new Mantis.LVision.Win32.LVButton();
		this._btnCancel = new Mantis.LVision.Win32.LVButton();
		this._btnOK = new Mantis.LVision.Win32.LVButton();
		this._OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this._LvLabel2 = new Mantis.LVision.Win32.LVLabel();
		this._chkDisplayImage = new Mantis.LVision.Win32.LVCheckBox();
		this._chkDisplayText = new Mantis.LVision.Win32.LVCheckBox();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._pnlIcon.BackColor = System.Drawing.SystemColors.Control;
		this._pnlIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._pnlIcon.Color1 = System.Drawing.Color.Empty;
		this._pnlIcon.Color2 = System.Drawing.Color.Empty;
		this._pnlIcon.EnabledForEasy = true;
		this._pnlIcon.ExtraMessageCodes = null;
		this._pnlIcon.ForeColor = System.Drawing.SystemColors.ControlText;
		this._pnlIcon.Location = new System.Drawing.Point(15, 70);
		this._pnlIcon.Mode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
		this._pnlIcon.Name = "pnlIcon";
		this._pnlIcon.Size = new System.Drawing.Size(20, 20);
		this._pnlIcon.TabIndex = 6;
		this._txtName.AllowMultipleUpdate = true;
		this._txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtName.Condition = "";
		this._txtName.Conversion = null;
		this._txtName.DefaultText = null;
		this._txtName.EnabledForEasy = true;
		this._txtName.ExtraMessageCodes = null;
		this._txtName.FieldName = null;
		this._txtName.Identifier = 0;
		this._txtName.IdentifierName = null;
		this._txtName.Location = new System.Drawing.Point(15, 25);
		this._txtName.LVLabelControl = null;
		this._txtName.LVLinkLabelControl = null;
		this._txtName.MessageCode = null;
		this._txtName.Name = "txtName";
		this._txtName.previouscolor = System.Drawing.Color.Empty;
		this._txtName.Required = false;
		this._txtName.ReverseSearch = false;
		this._txtName.SearchUOMCombo = null;
		this._txtName.SearchValue = null;
		this._txtName.SecureAccess = true;
		this._txtName.SelectField = "";
		this._txtName.Size = new System.Drawing.Size(201, 20);
		this._txtName.TabIndex = 7;
		this._txtName.TableName = "";
		this._txtName.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._LvLabel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._LvLabel1.EnabledForEasy = true;
		this._LvLabel1.ExtraMessageCodes = null;
		this._LvLabel1.FieldName = null;
		this._LvLabel1.Location = new System.Drawing.Point(12, 9);
		this._LvLabel1.MessageCode = "Name";
		this._LvLabel1.Name = "LvLabel1";
		this._LvLabel1.Size = new System.Drawing.Size(204, 13);
		this._LvLabel1.TabIndex = 8;
		this._LvLabel1.TableName = "";
		this._LvLabel1.Text = "Action Name";
		this._btnBrowse.AllowMultipleUpdate = true;
		this._btnBrowse.ExtraMessageCodes = null;
		this._btnBrowse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 161);
		this._btnBrowse.Image = null;
		this._btnBrowse.Location = new System.Drawing.Point(41, 70);
		this._btnBrowse.MessageCode = null;
		this._btnBrowse.Name = "btnBrowse";
		this._btnBrowse.SecureAccess = true;
		this._btnBrowse.Size = new System.Drawing.Size(20, 20);
		this._btnBrowse.TabIndex = 9;
		this._btnBrowse.UseVisualStyleBackColor = true;
		this._btnCancel.AllowMultipleUpdate = true;
		this._btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnCancel.ExtraMessageCodes = null;
		this._btnCancel.Image = null;
		this._btnCancel.Location = new System.Drawing.Point(141, 120);
		this._btnCancel.MessageCode = "Cancel";
		this._btnCancel.Name = "btnCancel";
		this._btnCancel.SecureAccess = true;
		this._btnCancel.Size = new System.Drawing.Size(75, 23);
		this._btnCancel.TabIndex = 11;
		this._btnCancel.Text = "&Cancel";
		this._btnCancel.UseVisualStyleBackColor = true;
		this._btnOK.AllowMultipleUpdate = true;
		this._btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btnOK.ExtraMessageCodes = null;
		this._btnOK.Image = null;
		this._btnOK.Location = new System.Drawing.Point(60, 120);
		this._btnOK.MessageCode = "OK";
		this._btnOK.Name = "btnOK";
		this._btnOK.SecureAccess = true;
		this._btnOK.Size = new System.Drawing.Size(75, 23);
		this._btnOK.TabIndex = 10;
		this._btnOK.Text = "&OK";
		this._btnOK.UseVisualStyleBackColor = true;
		this._OpenFileDialog1.Filter = "Image Files(*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png)|*.gif;*.jpg;*.jpeg;*.bmp;*.wmf;*.png|All files (*.*)|*.*";
		this._OpenFileDialog1.RestoreDirectory = true;
		this._OpenFileDialog1.SupportMultiDottedExtensions = true;
		this._LvLabel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._LvLabel2.EnabledForEasy = true;
		this._LvLabel2.ExtraMessageCodes = null;
		this._LvLabel2.FieldName = null;
		this._LvLabel2.Location = new System.Drawing.Point(12, 54);
		this._LvLabel2.MessageCode = "Image";
		this._LvLabel2.Name = "LvLabel2";
		this._LvLabel2.Size = new System.Drawing.Size(204, 13);
		this._LvLabel2.TabIndex = 8;
		this._LvLabel2.TableName = "";
		this._LvLabel2.Text = "Image";
		this._chkDisplayImage.AllowMultipleUpdate = true;
		this._chkDisplayImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkDisplayImage.Condition = "";
		this._chkDisplayImage.EnabledForEasy = true;
		this._chkDisplayImage.ExtraMessageCodes = null;
		this._chkDisplayImage.FieldName = null;
		this._chkDisplayImage.FieldValue = null;
		this._chkDisplayImage.Identifier = 0;
		this._chkDisplayImage.IdentifierName = null;
		this._chkDisplayImage.Location = new System.Drawing.Point(68, 72);
		this._chkDisplayImage.MessageCode = "DisplayImage";
		this._chkDisplayImage.Name = "chkDisplayImage";
		this._chkDisplayImage.SecureAccess = true;
		this._chkDisplayImage.SelectField = "";
		this._chkDisplayImage.Size = new System.Drawing.Size(148, 17);
		this._chkDisplayImage.TabIndex = 12;
		this._chkDisplayImage.TableName = "";
		this._chkDisplayImage.Text = "Display Image";
		this._chkDisplayImage.UseVisualStyleBackColor = true;
		this._chkDisplayText.AllowMultipleUpdate = true;
		this._chkDisplayText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chkDisplayText.Condition = "";
		this._chkDisplayText.EnabledForEasy = true;
		this._chkDisplayText.ExtraMessageCodes = null;
		this._chkDisplayText.FieldName = null;
		this._chkDisplayText.FieldValue = null;
		this._chkDisplayText.Identifier = 0;
		this._chkDisplayText.IdentifierName = null;
		this._chkDisplayText.Location = new System.Drawing.Point(68, 95);
		this._chkDisplayText.MessageCode = "DisplayText";
		this._chkDisplayText.Name = "chkDisplayText";
		this._chkDisplayText.SecureAccess = true;
		this._chkDisplayText.SelectField = "";
		this._chkDisplayText.Size = new System.Drawing.Size(148, 17);
		this._chkDisplayText.TabIndex = 12;
		this._chkDisplayText.TableName = "";
		this._chkDisplayText.Text = "Display Text";
		this._chkDisplayText.UseVisualStyleBackColor = true;
		base.AcceptButton = this._btnOK;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btnCancel;
		base.ClientSize = new System.Drawing.Size(228, 155);
		base.Controls.Add(this._chkDisplayText);
		base.Controls.Add(this._chkDisplayImage);
		base.Controls.Add(this._btnCancel);
		base.Controls.Add(this._btnOK);
		base.Controls.Add(this._btnBrowse);
		base.Controls.Add(this._LvLabel2);
		base.Controls.Add(this._LvLabel1);
		base.Controls.Add(this._txtName);
		base.Controls.Add(this._pnlIcon);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmEditAction";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Edit Action";
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		InitializeFormMessage(new LVMessage[1]
		{
			new LVMessage("EditMenu")
		});
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		btnBrowse.Image = MainToolbars.ImageFromBase64("iVBORw0KGgoAAAANSUhEUgAAABQAAAAUCAYAAACNiR0NAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAADVJREFUOE9jYBgFoyEwGgLDNgTevFx0Ipsh6f/GlzdOA9mnoewTyGySPE91A0myfVTx4A8BAHiOMbEsImt7AAAAAElFTkSuQmCC");
		Text = GetFormMessage("EditMenu");
		return true;
	}

	private void pnlIcon_Paint(object sender, PaintEventArgs e)
	{
		using (SolidBrush brush = new SolidBrush(BackColor))
		{
			e.Graphics.FillRectangle(brush, e.Graphics.ClipBounds);
		}
		if (m_ActionImage != null)
		{
			e.Graphics.DrawImage(ActionImage, 1, 1);
		}
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string fileName = OpenFileDialog1.FileName;
		if (File.Exists(fileName))
		{
			Image image = Image.FromFile(fileName);
			if (image.Size.Width != 16 || image.Size.Height != 16)
			{
				image = ResizeImage(image, 16, 16, disposeOriginalImage: true);
			}
			m_ActionImage = image;
			pnlIcon.Invalidate();
			m_ImageChanged = true;
		}
	}

	public static Bitmap ResizeImage(Image image, int width, int height, bool disposeOriginalImage = false)
	{
		Bitmap bitmap = new Bitmap(width, height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.DrawImage(image, 0, 0, bitmap.Width, bitmap.Height);
		}
		if (disposeOriginalImage)
		{
			image.Dispose();
		}
		return bitmap;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
		if (string.Compare(txtName.Text, m_ActionText) != 0)
		{
			m_ActionTextChanged = true;
		}
		m_ActionText = txtName.Text;
		Close();
	}
}
