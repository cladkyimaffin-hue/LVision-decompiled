using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class frmDefineMenu : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tbrMain")]
	private LVToolbarControl _tbrMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvLabel1")]
	private LVLabel _LvLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboModule")]
	private LVCombobox _cboModule;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panelModules")]
	private LVPanelControl _panelModules;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pnlDefineMenuNew")]
	private ctrlDefineMenu _pnlDefineMenuNew;

	private enmDefineMenuType m_type;

	internal virtual LVToolbarControl tbrMain
	{
		[CompilerGenerated]
		get
		{
			return _tbrMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tbrMain = value;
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

	internal virtual LVCombobox cboModule
	{
		[CompilerGenerated]
		get
		{
			return _cboModule;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cboModule_SelectedIndexChanged;
			LVCombobox lVCombobox = _cboModule;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cboModule = value;
			lVCombobox = _cboModule;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual LVPanelControl panelModules
	{
		[CompilerGenerated]
		get
		{
			return _panelModules;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panelModules = value;
		}
	}

	internal virtual ctrlDefineMenu pnlDefineMenuNew
	{
		[CompilerGenerated]
		get
		{
			return _pnlDefineMenuNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pnlDefineMenuNew = value;
		}
	}

	public enmDefineMenuType MenuType
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public frmDefineMenu()
	{
		m_type = enmDefineMenuType.MODULES;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmDefineMenu));
		this._tbrMain = new Mantis.LVision.Win32.LVToolbarControl();
		this._panelModules = new Mantis.LVision.Win32.LVPanelControl();
		this._cboModule = new Mantis.LVision.Win32.LVCombobox();
		this._LvLabel1 = new Mantis.LVision.Win32.LVLabel();
		this._pnlDefineMenuNew = new LVMain.ctrlDefineMenu();
		this._panelModules.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._tbrMain.BackColor = System.Drawing.Color.Transparent;
		this._tbrMain.ExtraMessageCodes = null;
		this._tbrMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this._tbrMain.Location = new System.Drawing.Point(0, 0);
		this._tbrMain.Name = "tbrMain";
		this._tbrMain.Size = new System.Drawing.Size(729, 25);
		this._tbrMain.TabIndex = 4;
		this._panelModules.Controls.Add(this._cboModule);
		this._panelModules.Controls.Add(this._LvLabel1);
		this._panelModules.Dock = System.Windows.Forms.DockStyle.Top;
		this._panelModules.ExtraMessageCodes = null;
		this._panelModules.Location = new System.Drawing.Point(0, 25);
		this._panelModules.Name = "panelModules";
		this._panelModules.Size = new System.Drawing.Size(729, 27);
		this._panelModules.TabIndex = 2;
		this._cboModule.AllowMultipleUpdate = true;
		this._cboModule.Condition = "";
		this._cboModule.DefaultValue = null;
		this._cboModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cboModule.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cboModule.FieldName = null;
		this._cboModule.FieldValue = null;
		this._cboModule.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cboModule.Fill_DataChanged = null;
		this._cboModule.Fill_Form = this;
		this._cboModule.Fill_Method = "ModulesCode";
		this._cboModule.Fill_OnOpenOnly = false;
		this._cboModule.Fill_Parameter = null;
		this._cboModule.Fill_Result = null;
		this._cboModule.Fill_TypeName = "FillCombo";
		this._cboModule.Identifier = 0;
		this._cboModule.IdentifierName = null;
		this._cboModule.Loading = false;
		this._cboModule.Location = new System.Drawing.Point(147, 3);
		this._cboModule.LVLabelControl = null;
		this._cboModule.LVLinkLabelControl = null;
		this._cboModule.MessageCode = null;
		this._cboModule.Name = "cboModule";
		this._cboModule.previouscolor = System.Drawing.Color.Empty;
		this._cboModule.PreviousIndex = -1;
		this._cboModule.Required = false;
		this._cboModule.ReverseSearch = false;
		this._cboModule.SearchValue = null;
		this._cboModule.SelectField = "";
		this._cboModule.ShowContnentToolTip = true;
		this._cboModule.Size = new System.Drawing.Size(392, 21);
		this._cboModule.TabIndex = 1;
		this._cboModule.TableName = "";
		this._LvLabel1.ExtraMessageCodes = null;
		this._LvLabel1.FieldName = null;
		this._LvLabel1.Location = new System.Drawing.Point(3, 3);
		this._LvLabel1.MessageCode = "Module";
		this._LvLabel1.Name = "LvLabel1";
		this._LvLabel1.Size = new System.Drawing.Size(138, 21);
		this._LvLabel1.TabIndex = 0;
		this._LvLabel1.TableName = "";
		this._LvLabel1.Text = "Module:";
		this._LvLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._pnlDefineMenuNew.Dock = System.Windows.Forms.DockStyle.Fill;
		this._pnlDefineMenuNew.Location = new System.Drawing.Point(0, 52);
		this._pnlDefineMenuNew.MenuFile = null;
		this._pnlDefineMenuNew.MenuType = LVMain.enmDefineMenuType.MODULES;
		this._pnlDefineMenuNew.Name = "pnlDefineMenuNew";
		this._pnlDefineMenuNew.Size = new System.Drawing.Size(729, 386);
		this._pnlDefineMenuNew.TabIndex = 5;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 15);
		base.ClientSize = new System.Drawing.Size(729, 438);
		base.Controls.Add(this._pnlDefineMenuNew);
		base.Controls.Add(this._panelModules);
		base.Controls.Add(this._tbrMain);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmDefineMenu";
		base.RootElement.ApplyShapeToControl = true;
		base.SecurityCode = "DefineMenu";
		this.Text = "";
		this._panelModules.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		LVToolbar lVToolbar = new LVToolbar();
		lVToolbar.InitToolbar(tbrMain, enmLVImage.lvSave, enmLVImage.lvExport, enmLVImage.lvEdit, enmLVImage.lvExit);
		InitializeFormMessage(new LVMessage[11]
		{
			new LVMessage("NewFolder"),
			new LVMessage("DefineModuleMenu"),
			new LVMessage("Separator"),
			new LVMessage("New"),
			new LVMessage("Edit"),
			new LVMessage("ProductTitle"),
			new LVMessage("ExitNotSaved"),
			new LVMessage("ResetNotSaved"),
			new LVMessage("UpdateDone"),
			new LVMessage("UpdateError"),
			new LVMessage("Remove")
		});
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		Text = GetFormMessage("DefineModuleMenu");
		if ((ConstructParam is string) | (ConstructParam is int))
		{
			if (Operators.CompareString(Conversions.ToString(ConstructParam), "0", TextCompare: false) == 0)
			{
				m_type = enmDefineMenuType.MODULES;
			}
			else
			{
				m_type = enmDefineMenuType.USER;
			}
		}
		pnlDefineMenuNew.MenuType = m_type;
		pnlDefineMenuNew.Initialize(this);
		return true;
	}

	public override void OnMenuClick(object sender, object tag)
	{
		try
		{
			if (!(tag is string))
			{
				return;
			}
			if (Operators.CompareString(Conversions.ToString(tag).ToLowerInvariant(), "save", TextCompare: false) == 0)
			{
				if (pnlDefineMenuNew.SaveMenu())
				{
					MessageBox.Show(GetFormMessage("UpdateDone"), Text, MessageBoxButtons.OK);
					if (!(MainForm is IMainForm))
					{
						return;
					}
					if (string.IsNullOrEmpty(((IMainForm)MainForm).LastKnownMainMenuFile))
					{
						string prefix = Conversions.ToString(cboModule.SelectedValue);
						string strCustomMenuPath = null;
						string strMainMenuPath = default;
						modMain.GetApplicationMenu(this, prefix, null, ref strMainMenuPath, ref strCustomMenuPath);
						if (!string.IsNullOrEmpty(pnlDefineMenuNew.MenuFile) && Operators.CompareString(strMainMenuPath.ToLowerInvariant(), pnlDefineMenuNew.MenuFile.ToLowerInvariant(), TextCompare: false) == 0)
						{
							((IMainForm)MainForm).LastKnownMainMenuFile = pnlDefineMenuNew.MenuFile;
						}
					}
					if (Operators.CompareString(((IMainForm)MainForm).LastKnownMainMenuFile.ToLowerInvariant(), pnlDefineMenuNew.MenuFile.ToLowerInvariant(), TextCompare: false) == 0)
					{
						((IMainForm)MainForm).RefreshMenu();
					}
					else if (Operators.CompareString(((IMainForm)MainForm).LastKnownCustomMenuFile.ToLowerInvariant(), pnlDefineMenuNew.MenuFile.ToLowerInvariant(), TextCompare: false) == 0)
					{
						((IMainForm)MainForm).RefreshMenu();
					}
				}
				else
				{
					MessageBox.Show(GetFormMessage("UpdateError"), Text, MessageBoxButtons.OK);
				}
			}
			else if (Operators.CompareString(Conversions.ToString(tag).ToLowerInvariant(), "edit".ToLowerInvariant(), TextCompare: false) == 0)
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.DefaultExt = "xml";
				openFileDialog.Filter = "Menu Files (*.xml)|*.xml";
				if (openFileDialog.ShowDialog(this) == DialogResult.OK)
				{
					pnlDefineMenuNew.MenuFile = openFileDialog.FileName;
					pnlDefineMenuNew.LoadMenu();
					pnlDefineMenuNew.Enabled = true;
				}
			}
			else if (Operators.CompareString(Conversions.ToString(tag).ToLowerInvariant(), "export", TextCompare: false) == 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.FileName = pnlDefineMenuNew.MenuFile;
				saveFileDialog.DefaultExt = "xml";
				if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
				{
					if (pnlDefineMenuNew.SaveAsMenu(saveFileDialog.FileName))
					{
						MessageBox.Show(GetFormMessage("UpdateDone"), Text, MessageBoxButtons.OK);
					}
					else
					{
						MessageBox.Show(GetFormMessage("UpdateError"), Text, MessageBoxButtons.OK);
					}
				}
			}
			else if (Operators.CompareString(Conversions.ToString(tag).ToLowerInvariant(), "exit", TextCompare: false) == 0)
			{
				if (CheckChanges("exit") == DialogResult.Yes)
				{
					Close();
				}
			}
			else
			{
				pnlDefineMenuNew.OnMenuClick(RuntimeHelpers.GetObjectValue(sender), RuntimeHelpers.GetObjectValue(tag));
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

	private void cboModule_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (CheckChanges("reset") != DialogResult.No)
			{
				pnlDefineMenuNew.Clear();
				if (cboModule.SelectedValue == null)
				{
					pnlDefineMenuNew.Enabled = false;
					return;
				}
				pnlDefineMenuNew.Enabled = true;
				string prefix = Conversions.ToString(cboModule.SelectedValue);
				ctrlDefineMenu ctrlDefineMenu2;
				string strMainMenuPath = (ctrlDefineMenu2 = pnlDefineMenuNew).MenuFile;
				string strCustomMenuPath = null;
				modMain.GetApplicationMenu(this, prefix, null, ref strMainMenuPath, ref strCustomMenuPath);
				ctrlDefineMenu2.MenuFile = strMainMenuPath;
				pnlDefineMenuNew.MenuFile = pnlDefineMenuNew.MenuFile;
				pnlDefineMenuNew.LoadMenu();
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

	private DialogResult CheckChanges(string strCall)
	{
		string text = ((Operators.CompareString(strCall.ToLowerInvariant(), "exit", TextCompare: false) != 0) ? GetFormMessage("ResetNotSaved") : GetFormMessage("ExitNotSaved"));
		if (!pnlDefineMenuNew.Saved)
		{
			return MessageBox.Show(text, GetFormMessage("ProductTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
		}
		return DialogResult.Yes;
	}

	private void pnlDefineMenu_CloseForm(object sender, EventArgs e)
	{
		Close();
	}
}
