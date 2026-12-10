using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class frmNewAction : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMessageCode")]
	private LVTextBox _txtMessageCode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMessageCode")]
	private LVLabel _lblMessageCode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAssemblyName")]
	private LVLabel _lblAssemblyName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtAssemblyName")]
	private LVTextBox _txtAssemblyName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblClassName")]
	private LVLabel _lblClassName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtClassName")]
	private LVTextBox _txtClassName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblParameter")]
	private LVLabel _lblParameter;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtParameter")]
	private LVTextBox _txtParameter;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDescription")]
	private LVLabel _lblDescription;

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
	[AccessedThroughProperty("chkActive")]
	private LVCheckBox _chkActive;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAllowMultiple")]
	private LVCheckBox _chkAllowMultiple;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("shortcutKeyEditor")]
	private ShortcutKeysUI _shortcutKeyEditor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpShortcutKey")]
	private LVGroupBox _grpShortcutKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cbAction")]
	private LVCombobox _cbAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAction")]
	private LVLabel _lblAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtDescription")]
	private LVTextBox _txtDescription;

	private string m_ActionTag;

	internal virtual LVTextBox txtMessageCode
	{
		[CompilerGenerated]
		get
		{
			return _txtMessageCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtMessageCode = value;
		}
	}

	internal virtual LVLabel lblMessageCode
	{
		[CompilerGenerated]
		get
		{
			return _lblMessageCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMessageCode = value;
		}
	}

	internal virtual LVLabel lblAssemblyName
	{
		[CompilerGenerated]
		get
		{
			return _lblAssemblyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAssemblyName = value;
		}
	}

	internal virtual LVTextBox txtAssemblyName
	{
		[CompilerGenerated]
		get
		{
			return _txtAssemblyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtAssemblyName = value;
		}
	}

	internal virtual LVLabel lblClassName
	{
		[CompilerGenerated]
		get
		{
			return _lblClassName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblClassName = value;
		}
	}

	internal virtual LVTextBox txtClassName
	{
		[CompilerGenerated]
		get
		{
			return _txtClassName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtClassName = value;
		}
	}

	internal virtual LVLabel lblParameter
	{
		[CompilerGenerated]
		get
		{
			return _lblParameter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblParameter = value;
		}
	}

	internal virtual LVTextBox txtParameter
	{
		[CompilerGenerated]
		get
		{
			return _txtParameter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtParameter = value;
		}
	}

	internal virtual LVLabel lblDescription
	{
		[CompilerGenerated]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblDescription = value;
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

	internal virtual LVCheckBox chkActive
	{
		[CompilerGenerated]
		get
		{
			return _chkActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkActive = value;
		}
	}

	internal virtual LVCheckBox chkAllowMultiple
	{
		[CompilerGenerated]
		get
		{
			return _chkAllowMultiple;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAllowMultiple = value;
		}
	}

	internal virtual ShortcutKeysUI shortcutKeyEditor
	{
		[CompilerGenerated]
		get
		{
			return _shortcutKeyEditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ShortcutKeysUI.ValueChangeEventHandler obj = ShortcutKeysUI1_ValueChange;
			ShortcutKeysUI shortcutKeysUI = _shortcutKeyEditor;
			if (shortcutKeysUI != null)
			{
				shortcutKeysUI.ValueChange -= obj;
			}
			_shortcutKeyEditor = value;
			shortcutKeysUI = _shortcutKeyEditor;
			if (shortcutKeysUI != null)
			{
				shortcutKeysUI.ValueChange += obj;
			}
		}
	}

	internal virtual LVGroupBox grpShortcutKey
	{
		[CompilerGenerated]
		get
		{
			return _grpShortcutKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_grpShortcutKey = value;
		}
	}

	internal virtual LVCombobox cbAction
	{
		[CompilerGenerated]
		get
		{
			return _cbAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cbAction_SelectedIndexChanged;
			LVCombobox lVCombobox = _cbAction;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cbAction = value;
			lVCombobox = _cbAction;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual LVLabel lblAction
	{
		[CompilerGenerated]
		get
		{
			return _lblAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAction = value;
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

	public string MessageCode
	{
		get
		{
			return txtMessageCode.Text;
		}
		set
		{
			txtMessageCode.Text = value;
		}
	}

	public string Description
	{
		get
		{
			return txtDescription.Text;
		}
		set
		{
			txtDescription.Text = value;
		}
	}

	public string Assembly
	{
		get
		{
			return txtAssemblyName.Text;
		}
		set
		{
			txtAssemblyName.Text = value;
		}
	}

	public string ClassName
	{
		get
		{
			return txtClassName.Text;
		}
		set
		{
			txtClassName.Text = value;
		}
	}

	public string Parameter
	{
		get
		{
			return txtParameter.Text;
		}
		set
		{
			txtParameter.Text = value;
		}
	}

	public Keys ShortcutKey
	{
		get
		{
			return shortcutKeyEditor.Value;
		}
		set
		{
			shortcutKeyEditor.Start(value);
		}
	}

	public bool Active
	{
		get
		{
			return chkActive.Checked;
		}
		set
		{
			chkActive.Checked = value;
		}
	}

	public bool AllowMultiple
	{
		get
		{
			return chkAllowMultiple.Checked;
		}
		set
		{
			chkAllowMultiple.Checked = value;
		}
	}

	public string ActionMessageCode => cbAction.SelectedIndex switch
	{
		0 => "", 
		1 => "Exit", 
		2 => "MENU_LicenceKey", 
		3 => "MENU_ABOUT", 
		4 => "Menu_CloseAll", 
		5 => "Favorites", 
		6 => "TileHorizontal", 
		7 => "TileVertical", 
		8 => "Cascade", 
		9 => "Logout", 
		_ => "", 
	};

	public string ActionMessage
	{
		get
		{
			switch (cbAction.SelectedIndex)
			{
			case 0:
				return "";
			case 1:
				return GetFormMessage("Exit");
			case 2:
				return GetFormMessage("MENU_LicenceKey");
			case 3:
				return GetFormMessage("MENU_ABOUT");
			case 4:
				return GetFormMessage("Menu_CloseAll");
			case 5:
				return GetFormMessage("Favorites");
			case 6:
				return GetFormMessage("TileHorizontal");
			case 7:
				return GetFormMessage("TileVertical");
			case 8:
				return GetFormMessage("Cascade");
			case 9:
			{
				string text = GetFormMessage("Logout");
				if (string.IsNullOrEmpty(text))
				{
					text = "Logout";
				}
				return text;
			}
			default:
				return "";
			}
		}
	}

	public string ActionTag
	{
		get
		{
			return cbAction.SelectedIndex switch
			{
				0 => "", 
				1 => "MENU_EXIT", 
				2 => "MENU_LICENCEKEY", 
				3 => "MENU_ABOUT", 
				4 => "MENU_CLOSEALL", 
				5 => "FAVORITES", 
				6 => "MENU_TILEHORIZONTALLY", 
				7 => "MENU_TILEVERTICALLY", 
				8 => "MENU_CASCADE", 
				9 => "MENU_LOGOFF", 
				_ => "", 
			};
		}
		set
		{
			if (cbAction.Items.Count == 0)
			{
				m_ActionTag = value;
				return;
			}
			switch (value.ToUpper())
			{
			case null:
			case "":
				cbAction.SelectedIndex = 0;
				break;
			case "MENU_EXIT":
				cbAction.SelectedIndex = 1;
				break;
			case "MENU_LICENCEKEY":
				cbAction.SelectedIndex = 2;
				break;
			case "MENU_ABOUT":
				cbAction.SelectedIndex = 3;
				break;
			case "MENU_CLOSEALL":
				cbAction.SelectedIndex = 4;
				break;
			case "FAVORITES":
				cbAction.SelectedIndex = 5;
				break;
			case "MENU_TILEHORIZONTALLY":
				cbAction.SelectedIndex = 6;
				break;
			case "MENU_TILEVERTICALLY":
				cbAction.SelectedIndex = 7;
				break;
			case "MENU_CASCADE":
				cbAction.SelectedIndex = 8;
				break;
			case "MENU_LOGOFF":
				cbAction.SelectedIndex = 9;
				break;
			default:
				cbAction.SelectedIndex = 0;
				break;
			}
		}
	}

	public frmNewAction()
	{
		Validating += frmNewAction_Validating;
		m_ActionTag = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmNewAction));
		this._txtMessageCode = new Mantis.LVision.Win32.LVTextBox();
		this._lblMessageCode = new Mantis.LVision.Win32.LVLabel();
		this._lblAssemblyName = new Mantis.LVision.Win32.LVLabel();
		this._txtAssemblyName = new Mantis.LVision.Win32.LVTextBox();
		this._lblClassName = new Mantis.LVision.Win32.LVLabel();
		this._txtClassName = new Mantis.LVision.Win32.LVTextBox();
		this._lblParameter = new Mantis.LVision.Win32.LVLabel();
		this._txtParameter = new Mantis.LVision.Win32.LVTextBox();
		this._lblDescription = new Mantis.LVision.Win32.LVLabel();
		this._txtDescription = new Mantis.LVision.Win32.LVTextBox();
		this._cmdOK = new Mantis.LVision.Win32.LVButton();
		this._cmdCancel = new Mantis.LVision.Win32.LVButton();
		this._chkActive = new Mantis.LVision.Win32.LVCheckBox();
		this._chkAllowMultiple = new Mantis.LVision.Win32.LVCheckBox();
		this._grpShortcutKey = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._shortcutKeyEditor = new LVMain.ShortcutKeysUI();
		this._cbAction = new Mantis.LVision.Win32.LVCombobox();
		this._lblAction = new Mantis.LVision.Win32.LVLabel();
		this._grpShortcutKey.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._txtMessageCode.AllowMultipleUpdate = true;
		this._txtMessageCode.Condition = "";
		this._txtMessageCode.Conversion = null;
		this._txtMessageCode.DefaultText = null;
		this._txtMessageCode.ExtraMessageCodes = null;
		this._txtMessageCode.FieldName = null;
		this._txtMessageCode.Identifier = 0;
		this._txtMessageCode.IdentifierName = null;
		this._txtMessageCode.Location = new System.Drawing.Point(12, 75);
		this._txtMessageCode.LVLabelControl = null;
		this._txtMessageCode.LVLinkLabelControl = null;
		this._txtMessageCode.MessageCode = null;
		this._txtMessageCode.Name = "txtMessageCode";
		this._txtMessageCode.previouscolor = System.Drawing.Color.Empty;
		this._txtMessageCode.Required = false;
		this._txtMessageCode.ReverseSearch = false;
		this._txtMessageCode.SearchUOMCombo = null;
		this._txtMessageCode.SearchValue = null;
		this._txtMessageCode.SelectField = "";
		this._txtMessageCode.Size = new System.Drawing.Size(184, 20);
		this._txtMessageCode.TabIndex = 1;
		this._txtMessageCode.TableName = "";
		this._txtMessageCode.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblMessageCode.ExtraMessageCodes = null;
		this._lblMessageCode.FieldName = null;
		this._lblMessageCode.Location = new System.Drawing.Point(12, 54);
		this._lblMessageCode.MessageCode = "Code";
		this._lblMessageCode.Name = "lblMessageCode";
		this._lblMessageCode.Size = new System.Drawing.Size(184, 19);
		this._lblMessageCode.TabIndex = 0;
		this._lblMessageCode.TableName = "";
		this._lblMessageCode.Text = "Message Code";
		this._lblAssemblyName.ExtraMessageCodes = null;
		this._lblAssemblyName.FieldName = null;
		this._lblAssemblyName.Location = new System.Drawing.Point(12, 98);
		this._lblAssemblyName.MessageCode = "DLLName";
		this._lblAssemblyName.Name = "lblAssemblyName";
		this._lblAssemblyName.Size = new System.Drawing.Size(392, 19);
		this._lblAssemblyName.TabIndex = 4;
		this._lblAssemblyName.TableName = "";
		this._lblAssemblyName.Text = "DLL Name";
		this._txtAssemblyName.AllowMultipleUpdate = true;
		this._txtAssemblyName.Condition = "";
		this._txtAssemblyName.Conversion = null;
		this._txtAssemblyName.DefaultText = null;
		this._txtAssemblyName.ExtraMessageCodes = null;
		this._txtAssemblyName.FieldName = null;
		this._txtAssemblyName.Identifier = 0;
		this._txtAssemblyName.IdentifierName = null;
		this._txtAssemblyName.Location = new System.Drawing.Point(12, 120);
		this._txtAssemblyName.LVLabelControl = null;
		this._txtAssemblyName.LVLinkLabelControl = null;
		this._txtAssemblyName.MessageCode = null;
		this._txtAssemblyName.Name = "txtAssemblyName";
		this._txtAssemblyName.previouscolor = System.Drawing.Color.Empty;
		this._txtAssemblyName.Required = false;
		this._txtAssemblyName.ReverseSearch = false;
		this._txtAssemblyName.SearchUOMCombo = null;
		this._txtAssemblyName.SearchValue = null;
		this._txtAssemblyName.SelectField = "";
		this._txtAssemblyName.Size = new System.Drawing.Size(392, 20);
		this._txtAssemblyName.TabIndex = 5;
		this._txtAssemblyName.TableName = "";
		this._txtAssemblyName.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblClassName.ExtraMessageCodes = null;
		this._lblClassName.FieldName = null;
		this._lblClassName.Location = new System.Drawing.Point(12, 143);
		this._lblClassName.MessageCode = "TypeName";
		this._lblClassName.Name = "lblClassName";
		this._lblClassName.Size = new System.Drawing.Size(392, 18);
		this._lblClassName.TabIndex = 6;
		this._lblClassName.TableName = "";
		this._lblClassName.Text = "Type Name";
		this._txtClassName.AllowMultipleUpdate = true;
		this._txtClassName.Condition = "";
		this._txtClassName.Conversion = null;
		this._txtClassName.DefaultText = null;
		this._txtClassName.ExtraMessageCodes = null;
		this._txtClassName.FieldName = null;
		this._txtClassName.Identifier = 0;
		this._txtClassName.IdentifierName = null;
		this._txtClassName.Location = new System.Drawing.Point(12, 164);
		this._txtClassName.LVLabelControl = null;
		this._txtClassName.LVLinkLabelControl = null;
		this._txtClassName.MessageCode = null;
		this._txtClassName.Name = "txtClassName";
		this._txtClassName.previouscolor = System.Drawing.Color.Empty;
		this._txtClassName.Required = false;
		this._txtClassName.ReverseSearch = false;
		this._txtClassName.SearchUOMCombo = null;
		this._txtClassName.SearchValue = null;
		this._txtClassName.SelectField = "";
		this._txtClassName.Size = new System.Drawing.Size(392, 20);
		this._txtClassName.TabIndex = 7;
		this._txtClassName.TableName = "";
		this._txtClassName.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblParameter.ExtraMessageCodes = null;
		this._lblParameter.FieldName = null;
		this._lblParameter.Location = new System.Drawing.Point(12, 187);
		this._lblParameter.MessageCode = "Parameter";
		this._lblParameter.Name = "lblParameter";
		this._lblParameter.Size = new System.Drawing.Size(392, 18);
		this._lblParameter.TabIndex = 8;
		this._lblParameter.TableName = "";
		this._lblParameter.Text = "Parameter";
		this._txtParameter.AllowMultipleUpdate = true;
		this._txtParameter.Condition = "";
		this._txtParameter.Conversion = null;
		this._txtParameter.DefaultText = null;
		this._txtParameter.ExtraMessageCodes = null;
		this._txtParameter.FieldName = null;
		this._txtParameter.Identifier = 0;
		this._txtParameter.IdentifierName = null;
		this._txtParameter.Location = new System.Drawing.Point(12, 208);
		this._txtParameter.LVLabelControl = null;
		this._txtParameter.LVLinkLabelControl = null;
		this._txtParameter.MessageCode = null;
		this._txtParameter.Name = "txtParameter";
		this._txtParameter.previouscolor = System.Drawing.Color.Empty;
		this._txtParameter.Required = false;
		this._txtParameter.ReverseSearch = false;
		this._txtParameter.SearchUOMCombo = null;
		this._txtParameter.SearchValue = null;
		this._txtParameter.SelectField = "";
		this._txtParameter.Size = new System.Drawing.Size(392, 20);
		this._txtParameter.TabIndex = 9;
		this._txtParameter.TableName = "";
		this._txtParameter.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._lblDescription.ExtraMessageCodes = null;
		this._lblDescription.FieldName = null;
		this._lblDescription.Location = new System.Drawing.Point(202, 54);
		this._lblDescription.MessageCode = "Description";
		this._lblDescription.Name = "lblDescription";
		this._lblDescription.Size = new System.Drawing.Size(202, 18);
		this._lblDescription.TabIndex = 2;
		this._lblDescription.TableName = "";
		this._lblDescription.Text = "Description";
		this._txtDescription.AllowMultipleUpdate = true;
		this._txtDescription.Condition = "";
		this._txtDescription.Conversion = null;
		this._txtDescription.DefaultText = null;
		this._txtDescription.ExtraMessageCodes = null;
		this._txtDescription.FieldName = null;
		this._txtDescription.Identifier = 0;
		this._txtDescription.IdentifierName = null;
		this._txtDescription.Location = new System.Drawing.Point(202, 75);
		this._txtDescription.LVLabelControl = null;
		this._txtDescription.LVLinkLabelControl = null;
		this._txtDescription.MessageCode = null;
		this._txtDescription.Name = "txtDescription";
		this._txtDescription.previouscolor = System.Drawing.Color.Empty;
		this._txtDescription.Required = false;
		this._txtDescription.ReverseSearch = false;
		this._txtDescription.SearchUOMCombo = null;
		this._txtDescription.SearchValue = null;
		this._txtDescription.SelectField = "";
		this._txtDescription.Size = new System.Drawing.Size(202, 20);
		this._txtDescription.TabIndex = 3;
		this._txtDescription.TableName = "";
		this._txtDescription.TextBoxStyle = Mantis.LVision.Win32.TextBoxInputStyleEnum.Text;
		this._cmdOK.AllowMultipleUpdate = true;
		this._cmdOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._cmdOK.ExtraMessageCodes = null;
		this._cmdOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdOK.Image = null;
		this._cmdOK.Location = new System.Drawing.Point(249, 370);
		this._cmdOK.MessageCode = "OK";
		this._cmdOK.Name = "cmdOK";
		this._cmdOK.Size = new System.Drawing.Size(75, 26);
		this._cmdOK.TabIndex = 10;
		this._cmdOK.Text = "Ok";
		this._cmdCancel.AllowMultipleUpdate = true;
		this._cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._cmdCancel.ExtraMessageCodes = null;
		this._cmdCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._cmdCancel.Image = null;
		this._cmdCancel.Location = new System.Drawing.Point(330, 370);
		this._cmdCancel.MessageCode = "Cancel";
		this._cmdCancel.Name = "cmdCancel";
		this._cmdCancel.Size = new System.Drawing.Size(75, 26);
		this._cmdCancel.TabIndex = 11;
		this._cmdCancel.Text = "Cancel";
		this._chkActive.AllowMultipleUpdate = true;
		this._chkActive.Condition = "";
		this._chkActive.ExtraMessageCodes = null;
		this._chkActive.FieldName = null;
		this._chkActive.FieldValue = null;
		this._chkActive.Identifier = 0;
		this._chkActive.IdentifierName = null;
		this._chkActive.Location = new System.Drawing.Point(202, 8);
		this._chkActive.MessageCode = "Active";
		this._chkActive.Name = "chkActive";
		this._chkActive.SelectField = "";
		this._chkActive.Size = new System.Drawing.Size(202, 17);
		this._chkActive.TabIndex = 12;
		this._chkActive.TableName = "";
		this._chkActive.Text = "Active";
		this._chkActive.UseVisualStyleBackColor = true;
		this._chkAllowMultiple.AllowMultipleUpdate = true;
		this._chkAllowMultiple.Condition = "";
		this._chkAllowMultiple.ExtraMessageCodes = null;
		this._chkAllowMultiple.FieldName = null;
		this._chkAllowMultiple.FieldValue = null;
		this._chkAllowMultiple.Identifier = 0;
		this._chkAllowMultiple.IdentifierName = null;
		this._chkAllowMultiple.Location = new System.Drawing.Point(202, 33);
		this._chkAllowMultiple.MessageCode = "AllowMultiple";
		this._chkAllowMultiple.Name = "chkAllowMultiple";
		this._chkAllowMultiple.SelectField = "";
		this._chkAllowMultiple.Size = new System.Drawing.Size(202, 17);
		this._chkAllowMultiple.TabIndex = 12;
		this._chkAllowMultiple.TableName = "";
		this._chkAllowMultiple.Text = "Allow Multiple";
		this._chkAllowMultiple.UseVisualStyleBackColor = true;
		this._grpShortcutKey.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this._grpShortcutKey.Condition = null;
		this._grpShortcutKey.Controls.Add(this._shortcutKeyEditor);
		this._grpShortcutKey.DifferentSubSelect = false;
		this._grpShortcutKey.ExtraMessageCodes = null;
		this._grpShortcutKey.FieldName = null;
		this._grpShortcutKey.Identity = null;
		this._grpShortcutKey.Location = new System.Drawing.Point(12, 234);
		this._grpShortcutKey.MessageCode = "ShortcutKey";
		this._grpShortcutKey.Name = "grpShortcutKey";
		this._grpShortcutKey.Operant = null;
		this._grpShortcutKey.Selectfield = null;
		this._grpShortcutKey.Size = new System.Drawing.Size(392, 123);
		this._grpShortcutKey.TabIndex = 14;
		this._grpShortcutKey.TableName = "";
		this._grpShortcutKey.TabStop = false;
		this._grpShortcutKey.Text = "Shortcut Key";
		this._shortcutKeyEditor.AccessibleName = "Shortcut Keys Editor";
		this._shortcutKeyEditor.AutoSize = true;
		this._shortcutKeyEditor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this._shortcutKeyEditor.Dock = System.Windows.Forms.DockStyle.Fill;
		this._shortcutKeyEditor.Location = new System.Drawing.Point(3, 18);
		this._shortcutKeyEditor.Name = "shortcutKeyEditor";
		this._shortcutKeyEditor.Padding = new System.Windows.Forms.Padding(4);
		this._shortcutKeyEditor.Size = new System.Drawing.Size(386, 102);
		this._shortcutKeyEditor.StringValue = "None";
		this._shortcutKeyEditor.TabIndex = 13;
		this._cbAction.AllowMultipleUpdate = true;
		this._cbAction.Condition = "";
		this._cbAction.DefaultValue = null;
		this._cbAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbAction.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cbAction.FieldName = null;
		this._cbAction.FieldValue = null;
		this._cbAction.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cbAction.Fill_DataChanged = null;
		this._cbAction.Fill_Form = null;
		this._cbAction.Fill_Method = null;
		this._cbAction.Fill_OnOpenOnly = false;
		this._cbAction.Fill_Parameter = null;
		this._cbAction.Fill_Result = null;
		this._cbAction.Fill_TypeName = "FillCombo";
		this._cbAction.FormattingEnabled = true;
		this._cbAction.Identifier = 0;
		this._cbAction.IdentifierName = null;
		this._cbAction.Loading = false;
		this._cbAction.Location = new System.Drawing.Point(12, 29);
		this._cbAction.LVLabelControl = null;
		this._cbAction.LVLinkLabelControl = null;
		this._cbAction.MessageCode = null;
		this._cbAction.Name = "cbAction";
		this._cbAction.previouscolor = System.Drawing.Color.Empty;
		this._cbAction.PreviousIndex = -1;
		this._cbAction.Required = false;
		this._cbAction.ReverseSearch = false;
		this._cbAction.SearchValue = null;
		this._cbAction.SelectField = "";
		this._cbAction.ShowContnentToolTip = true;
		this._cbAction.Size = new System.Drawing.Size(184, 21);
		this._cbAction.TabIndex = 15;
		this._cbAction.TableName = "";
		this._lblAction.ExtraMessageCodes = null;
		this._lblAction.FieldName = null;
		this._lblAction.Location = new System.Drawing.Point(12, 9);
		this._lblAction.MessageCode = "Action";
		this._lblAction.Name = "lblAction";
		this._lblAction.Size = new System.Drawing.Size(184, 19);
		this._lblAction.TabIndex = 16;
		this._lblAction.TableName = "";
		this._lblAction.Text = "Action";
		base.AcceptButton = this._cmdOK;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 15);
		base.CancelButton = this._cmdCancel;
		base.ClientSize = new System.Drawing.Size(417, 408);
		base.Controls.Add(this._lblAction);
		base.Controls.Add(this._cbAction);
		base.Controls.Add(this._grpShortcutKey);
		base.Controls.Add(this._chkAllowMultiple);
		base.Controls.Add(this._chkActive);
		base.Controls.Add(this._cmdCancel);
		base.Controls.Add(this._cmdOK);
		base.Controls.Add(this._lblDescription);
		base.Controls.Add(this._txtDescription);
		base.Controls.Add(this._lblParameter);
		base.Controls.Add(this._txtParameter);
		base.Controls.Add(this._lblClassName);
		base.Controls.Add(this._txtClassName);
		base.Controls.Add(this._lblAssemblyName);
		base.Controls.Add(this._txtAssemblyName);
		base.Controls.Add(this._lblMessageCode);
		base.Controls.Add(this._txtMessageCode);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmNewAction";
		base.RootElement.ApplyShapeToControl = true;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Mantis";
		this._grpShortcutKey.ResumeLayout(false);
		this._grpShortcutKey.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		InitializeFormMessage(new LVMessage[10]
		{
			new LVMessage("None"),
			new LVMessage("Exit"),
			new LVMessage("MENU_LicenceKey"),
			new LVMessage("MENU_ABOUT"),
			new LVMessage("Menu_CloseAll"),
			new LVMessage("Favorites"),
			new LVMessage("TileHorizontal"),
			new LVMessage("TileVertical"),
			new LVMessage("Cascade"),
			new LVMessage("Logout")
		});
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		if (shortcutKeyEditor.Value == Keys.None)
		{
			grpShortcutKey.Text = GetFormMessage("ShortcutKey") + ": " + GetFormMessage("None");
		}
		else
		{
			grpShortcutKey.Text = GetFormMessage("ShortcutKey") + ": " + shortcutKeyEditor.StringValue;
		}
		FillActionCombo();
		ActionTag = m_ActionTag;
		return true;
	}

	private void FillActionCombo()
	{
		cbAction.Items.Add(GetFormMessage("None"));
		cbAction.Items.Add(GetFormMessage("Exit"));
		cbAction.Items.Add(GetFormMessage("MENU_LicenceKey"));
		cbAction.Items.Add(GetFormMessage("MENU_ABOUT"));
		cbAction.Items.Add(GetFormMessage("Menu_CloseAll"));
		cbAction.Items.Add(GetFormMessage("Favorites"));
		cbAction.Items.Add(GetFormMessage("TileHorizontal"));
		cbAction.Items.Add(GetFormMessage("TileVertical"));
		cbAction.Items.Add(GetFormMessage("Cascade"));
		string text = GetFormMessage("Logout");
		if (string.IsNullOrEmpty(text))
		{
			text = "Logout";
		}
		cbAction.Items.Add(text);
		cbAction.SelectedIndex = 0;
	}

	private void frmNewAction_Validating(object sender, CancelEventArgs e)
	{
		if (Operators.CompareString(txtDescription.Text, string.Empty, TextCompare: false) == 0 && Operators.CompareString(txtMessageCode.Text, string.Empty, TextCompare: false) == 0)
		{
			txtDescription.Focus();
			e.Cancel = true;
		}
		else
		{
			e.Cancel = false;
		}
	}

	private void ShortcutKeysUI1_ValueChange()
	{
		if (shortcutKeyEditor.Value == Keys.None)
		{
			grpShortcutKey.Text = GetFormMessage("ShortcutKey") + ": " + GetFormMessage("None");
		}
		else
		{
			grpShortcutKey.Text = GetFormMessage("ShortcutKey") + ": " + shortcutKeyEditor.StringValue;
		}
	}

	private void cbAction_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtMessageCode.Enabled = cbAction.SelectedIndex == 0 || cbAction.SelectedIndex == 9;
		txtDescription.Enabled = cbAction.SelectedIndex == 0 || cbAction.SelectedIndex == 9;
		txtAssemblyName.Enabled = cbAction.SelectedIndex == 0;
		txtClassName.Enabled = cbAction.SelectedIndex == 0;
		txtParameter.Enabled = cbAction.SelectedIndex == 0;
		chkAllowMultiple.Enabled = cbAction.SelectedIndex == 0;
		MessageCode = ActionMessageCode;
		Description = ActionMessage;
	}
}
