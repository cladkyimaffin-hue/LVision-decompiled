using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ShortcutKeysUI : UserControl
{
	public delegate void ValueChangeEventHandler();

	private Keys m_originalValue;

	private Keys m_currentValue;

	private TypeConverter m_keysConverter;

	private Keys m_unknownKeyCode;

	private bool m_updateCurrentValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tlpOuter")]
	private TableLayoutPanel _tlpOuter;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tlpInner")]
	private TableLayoutPanel _tlpInner;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblModifiers")]
	private LVLabel _lblModifiers;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblKey")]
	private LVLabel _lblKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCtrl")]
	private LVCheckBox _chkCtrl;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAlt")]
	private LVCheckBox _chkAlt;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkShift")]
	private LVCheckBox _chkShift;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmbKey")]
	private LVCombobox _cmbKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReset")]
	private LVButton _btnReset;

	private static Keys[] validKeys = new Keys[94]
	{
		Keys.A,
		Keys.B,
		Keys.C,
		Keys.D,
		Keys.D0,
		Keys.D1,
		Keys.D2,
		Keys.D3,
		Keys.D4,
		Keys.D5,
		Keys.D6,
		Keys.D7,
		Keys.D8,
		Keys.D9,
		Keys.Delete,
		Keys.Down,
		Keys.E,
		Keys.End,
		Keys.F,
		Keys.F1,
		Keys.F10,
		Keys.F11,
		Keys.F12,
		Keys.F13,
		Keys.F14,
		Keys.F15,
		Keys.F16,
		Keys.F17,
		Keys.F18,
		Keys.F19,
		Keys.F2,
		Keys.F20,
		Keys.F21,
		Keys.F22,
		Keys.F23,
		Keys.F24,
		Keys.F3,
		Keys.F4,
		Keys.F5,
		Keys.F6,
		Keys.F7,
		Keys.F8,
		Keys.F9,
		Keys.G,
		Keys.H,
		Keys.I,
		Keys.Insert,
		Keys.J,
		Keys.K,
		Keys.L,
		Keys.Left,
		Keys.M,
		Keys.N,
		Keys.NumLock,
		Keys.NumPad0,
		Keys.NumPad1,
		Keys.NumPad2,
		Keys.NumPad3,
		Keys.NumPad4,
		Keys.NumPad5,
		Keys.NumPad6,
		Keys.NumPad7,
		Keys.NumPad8,
		Keys.NumPad9,
		Keys.O,
		Keys.OemBackslash,
		Keys.OemClear,
		Keys.OemCloseBrackets,
		Keys.Oemcomma,
		Keys.OemMinus,
		Keys.OemOpenBrackets,
		Keys.OemPeriod,
		Keys.OemPipe,
		Keys.Oemplus,
		Keys.OemQuestion,
		Keys.OemQuotes,
		Keys.OemSemicolon,
		Keys.Oemtilde,
		Keys.P,
		Keys.Pause,
		Keys.Q,
		Keys.R,
		Keys.Right,
		Keys.S,
		Keys.Space,
		Keys.T,
		Keys.Tab,
		Keys.U,
		Keys.Up,
		Keys.V,
		Keys.W,
		Keys.X,
		Keys.Y,
		Keys.Z
	};

	protected virtual TableLayoutPanel tlpOuter
	{
		[CompilerGenerated]
		get
		{
			return _tlpOuter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tlpOuter = value;
		}
	}

	protected virtual TableLayoutPanel tlpInner
	{
		[CompilerGenerated]
		get
		{
			return _tlpInner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tlpInner = value;
		}
	}

	protected virtual LVLabel lblModifiers
	{
		[CompilerGenerated]
		get
		{
			return _lblModifiers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblModifiers = value;
		}
	}

	protected virtual LVLabel lblKey
	{
		[CompilerGenerated]
		get
		{
			return _lblKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblKey = value;
		}
	}

	protected virtual LVCheckBox chkCtrl
	{
		[CompilerGenerated]
		get
		{
			return _chkCtrl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkModifier_CheckedChanged;
			LVCheckBox lVCheckBox = _chkCtrl;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			_chkCtrl = value;
			lVCheckBox = _chkCtrl;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	protected virtual LVCheckBox chkAlt
	{
		[CompilerGenerated]
		get
		{
			return _chkAlt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkModifier_CheckedChanged;
			LVCheckBox lVCheckBox = _chkAlt;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			_chkAlt = value;
			lVCheckBox = _chkAlt;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	protected virtual LVCheckBox chkShift
	{
		[CompilerGenerated]
		get
		{
			return _chkShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkModifier_CheckedChanged;
			LVCheckBox lVCheckBox = _chkShift;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged -= value2;
			}
			_chkShift = value;
			lVCheckBox = _chkShift;
			if (lVCheckBox != null)
			{
				lVCheckBox.CheckedChanged += value2;
			}
		}
	}

	protected virtual LVCombobox cmbKey
	{
		[CompilerGenerated]
		get
		{
			return _cmbKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = cmbKey_SelectedIndexChanged;
			LVCombobox lVCombobox = _cmbKey;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_cmbKey = value;
			lVCombobox = _cmbKey;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	protected virtual LVButton btnReset
	{
		[CompilerGenerated]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReset_Click;
			LVButton lVButton = _btnReset;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_btnReset = value;
			lVButton = _btnReset;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	private TypeConverter KeysConverter
	{
		get
		{
			if (m_keysConverter == null)
			{
				m_keysConverter = TypeDescriptor.GetConverter(typeof(Keys));
			}
			return m_keysConverter;
		}
	}

	public string StringValue
	{
		get
		{
			return KeysConverter.ConvertToInvariantString(Value);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				Start(Keys.None);
				return;
			}
			try
			{
				Start((Keys)Conversions.ToInteger(KeysConverter.ConvertFromInvariantString(value)));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Start(Keys.None);
				ProjectData.ClearProjectError();
			}
		}
	}

	public Keys Value
	{
		get
		{
			if ((m_currentValue & Keys.None) != 0)
			{
				return Keys.None;
			}
			return m_currentValue;
		}
	}

	public event ValueChangeEventHandler ValueChange;

	public void End()
	{
		m_originalValue = Keys.None;
		m_currentValue = Keys.None;
		m_updateCurrentValue = false;
		if (m_unknownKeyCode != Keys.None)
		{
			cmbKey.Items.RemoveAt(0);
			m_unknownKeyCode = Keys.None;
		}
	}

	protected override void OnGotFocus(EventArgs e)
	{
		base.OnGotFocus(e);
		chkCtrl.Focus();
	}

	protected override bool ProcessDialogKey(Keys keyData)
	{
		Keys keys = keyData & Keys.KeyCode;
		Keys keys2 = keyData & Keys.Modifiers;
		switch (keys)
		{
		case Keys.Left:
			if (((uint)(keys2 & Keys.Control) | (uint)(-0)) != 0)
			{
				btnReset.Focus();
				return true;
			}
			break;
		case Keys.Right:
			if (((keys2 & Keys.Control) | Keys.None) != Keys.None)
			{
				if (chkShift.Focused)
				{
					cmbKey.Focus();
					return true;
				}
				if (btnReset.Focused)
				{
					chkCtrl.Focus();
					return true;
				}
			}
			break;
		case Keys.Escape:
			if ((((!cmbKey.Focused || (keys2 & Keys.Control) != 0) ? 1u : 0u) | 1u) != 0 || !cmbKey.DroppedDown)
			{
				m_currentValue = m_originalValue;
			}
			break;
		case Keys.Tab:
			if (keys2 == Keys.Shift && chkCtrl.Focused)
			{
				btnReset.Focus();
				return true;
			}
			break;
		}
		return base.ProcessDialogKey(keyData);
	}

	public void Start(Keys value)
	{
		m_currentValue = value;
		m_originalValue = value;
		chkCtrl.Checked = (value & Keys.Control) != 0;
		chkAlt.Checked = (value & Keys.Alt) != 0;
		chkShift.Checked = (value & Keys.Shift) != 0;
		Keys keys = value & Keys.KeyCode;
		if (keys == Keys.None)
		{
			cmbKey.SelectedIndex = -1;
		}
		else if (IsValidKey(keys))
		{
			cmbKey.SelectedItem = KeysConverter.ConvertToString(keys);
		}
		else
		{
			cmbKey.Items.Insert(0, "InvalidKey");
			cmbKey.SelectedIndex = 0;
			m_unknownKeyCode = keys;
		}
		m_updateCurrentValue = true;
		ValueChange?.Invoke();
	}

	public ShortcutKeysUI()
	{
		End();
		InitializeComponent();
		Keys[] array = validKeys;
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				Keys keys = array[i];
				cmbKey.Items.Add(KeysConverter.ConvertToString(keys));
			}
			AdjustSize();
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		chkCtrl.Checked = false;
		chkAlt.Checked = false;
		chkShift.Checked = false;
		cmbKey.SelectedIndex = -1;
		ValueChange?.Invoke();
	}

	private void chkModifier_CheckedChanged(object sender, EventArgs e)
	{
		UpdateCurrentValue();
	}

	private void cmbKey_SelectedIndexChanged(object sender, EventArgs e)
	{
		UpdateCurrentValue();
	}

	private void InitializeComponent()
	{
		this._tlpOuter = new System.Windows.Forms.TableLayoutPanel();
		this._lblModifiers = new Mantis.LVision.Win32.LVLabel();
		this._chkCtrl = new Mantis.LVision.Win32.LVCheckBox();
		this._chkShift = new Mantis.LVision.Win32.LVCheckBox();
		this._chkAlt = new Mantis.LVision.Win32.LVCheckBox();
		this._tlpInner = new System.Windows.Forms.TableLayoutPanel();
		this._lblKey = new Mantis.LVision.Win32.LVLabel();
		this._cmbKey = new Mantis.LVision.Win32.LVCombobox();
		this._btnReset = new Mantis.LVision.Win32.LVButton();
		this._tlpOuter.SuspendLayout();
		this._tlpInner.SuspendLayout();
		base.SuspendLayout();
		this._tlpOuter.AutoSize = true;
		this._tlpOuter.ColumnCount = 3;
		this._tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this._tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this._tlpOuter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this._tlpOuter.Controls.Add(this._lblModifiers, 0, 0);
		this._tlpOuter.Controls.Add(this._chkCtrl, 0, 1);
		this._tlpOuter.Controls.Add(this._chkShift, 1, 1);
		this._tlpOuter.Controls.Add(this._chkAlt, 2, 1);
		this._tlpOuter.Dock = System.Windows.Forms.DockStyle.Top;
		this._tlpOuter.Location = new System.Drawing.Point(4, 4);
		this._tlpOuter.Name = "tlpOuter";
		this._tlpOuter.RowCount = 2;
		this._tlpOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this._tlpOuter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24f));
		this._tlpOuter.Size = new System.Drawing.Size(188, 44);
		this._tlpOuter.TabIndex = 0;
		this._tlpOuter.SetColumnSpan(this._lblModifiers, 3);
		this._lblModifiers.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblModifiers.ExtraMessageCodes = null;
		this._lblModifiers.FieldName = null;
		this._lblModifiers.Location = new System.Drawing.Point(3, 0);
		this._lblModifiers.MessageCode = "Modifiers";
		this._lblModifiers.Name = "lblModifiers";
		this._lblModifiers.Size = new System.Drawing.Size(182, 20);
		this._lblModifiers.TabIndex = 1;
		this._lblModifiers.TableName = "";
		this._lblModifiers.Text = "Modifiers:";
		this._chkCtrl.AccessibleName = "Control key";
		this._chkCtrl.AllowMultipleUpdate = true;
		this._chkCtrl.AutoSize = true;
		this._chkCtrl.Condition = "";
		this._chkCtrl.Dock = System.Windows.Forms.DockStyle.Fill;
		this._chkCtrl.ExtraMessageCodes = null;
		this._chkCtrl.FieldName = null;
		this._chkCtrl.FieldValue = null;
		this._chkCtrl.Identifier = 0;
		this._chkCtrl.IdentifierName = null;
		this._chkCtrl.Location = new System.Drawing.Point(12, 23);
		this._chkCtrl.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
		this._chkCtrl.MessageCode = null;
		this._chkCtrl.Name = "chkCtrl";
		this._chkCtrl.SelectField = "";
		this._chkCtrl.Size = new System.Drawing.Size(41, 18);
		this._chkCtrl.TabIndex = 2;
		this._chkCtrl.TableName = "";
		this._chkCtrl.Text = "&Ctrl";
		this._chkShift.AccessibleName = "Shift key";
		this._chkShift.AllowMultipleUpdate = true;
		this._chkShift.AutoSize = true;
		this._chkShift.Condition = "";
		this._chkShift.Dock = System.Windows.Forms.DockStyle.Fill;
		this._chkShift.ExtraMessageCodes = null;
		this._chkShift.FieldName = null;
		this._chkShift.FieldValue = null;
		this._chkShift.Identifier = 0;
		this._chkShift.IdentifierName = null;
		this._chkShift.Location = new System.Drawing.Point(59, 23);
		this._chkShift.MessageCode = null;
		this._chkShift.Name = "chkShift";
		this._chkShift.SelectField = "";
		this._chkShift.Size = new System.Drawing.Size(47, 18);
		this._chkShift.TabIndex = 3;
		this._chkShift.TableName = "";
		this._chkShift.Text = "&Shift";
		this._chkAlt.AccessibleName = "Alt key";
		this._chkAlt.AllowMultipleUpdate = true;
		this._chkAlt.AutoSize = true;
		this._chkAlt.Condition = "";
		this._chkAlt.Dock = System.Windows.Forms.DockStyle.Fill;
		this._chkAlt.ExtraMessageCodes = null;
		this._chkAlt.FieldName = null;
		this._chkAlt.FieldValue = null;
		this._chkAlt.Identifier = 0;
		this._chkAlt.IdentifierName = null;
		this._chkAlt.Location = new System.Drawing.Point(112, 23);
		this._chkAlt.MessageCode = null;
		this._chkAlt.Name = "chkAlt";
		this._chkAlt.SelectField = "";
		this._chkAlt.Size = new System.Drawing.Size(73, 18);
		this._chkAlt.TabIndex = 4;
		this._chkAlt.TableName = "";
		this._chkAlt.Text = "&Alt";
		this._tlpInner.AutoSize = true;
		this._tlpInner.ColumnCount = 2;
		this._tlpInner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this._tlpInner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this._tlpInner.Controls.Add(this._lblKey, 0, 0);
		this._tlpInner.Controls.Add(this._cmbKey, 0, 1);
		this._tlpInner.Controls.Add(this._btnReset, 1, 1);
		this._tlpInner.Dock = System.Windows.Forms.DockStyle.Fill;
		this._tlpInner.Location = new System.Drawing.Point(4, 48);
		this._tlpInner.Name = "tlpInner";
		this._tlpInner.RowCount = 2;
		this._tlpInner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this._tlpInner.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this._tlpInner.Size = new System.Drawing.Size(188, 49);
		this._tlpInner.TabIndex = 5;
		this._tlpInner.SetColumnSpan(this._lblKey, 2);
		this._lblKey.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblKey.ExtraMessageCodes = null;
		this._lblKey.FieldName = null;
		this._lblKey.Location = new System.Drawing.Point(3, 0);
		this._lblKey.MessageCode = "Key";
		this._lblKey.Name = "lblKey";
		this._lblKey.Size = new System.Drawing.Size(182, 20);
		this._lblKey.TabIndex = 1;
		this._lblKey.TableName = "";
		this._lblKey.Text = "&Key:";
		this._cmbKey.AccessibleName = "Shortcut key";
		this._cmbKey.AllowMultipleUpdate = true;
		this._cmbKey.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._cmbKey.Condition = "";
		this._cmbKey.DefaultValue = null;
		this._cmbKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cmbKey.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._cmbKey.FieldName = null;
		this._cmbKey.FieldValue = null;
		this._cmbKey.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._cmbKey.Fill_DataChanged = null;
		this._cmbKey.Fill_Form = null;
		this._cmbKey.Fill_Method = null;
		this._cmbKey.Fill_OnOpenOnly = false;
		this._cmbKey.Fill_Parameter = null;
		this._cmbKey.Fill_Result = null;
		this._cmbKey.Fill_TypeName = "FillCombo";
		this._cmbKey.Identifier = 0;
		this._cmbKey.IdentifierName = null;
		this._cmbKey.Loading = false;
		this._cmbKey.Location = new System.Drawing.Point(9, 24);
		this._cmbKey.LVLabelControl = null;
		this._cmbKey.LVLinkLabelControl = null;
		this._cmbKey.Margin = new System.Windows.Forms.Padding(9, 4, 3, 3);
		this._cmbKey.MessageCode = null;
		this._cmbKey.Name = "cmbKey";
		this._cmbKey.previouscolor = System.Drawing.Color.Empty;
		this._cmbKey.PreviousIndex = -1;
		this._cmbKey.Required = false;
		this._cmbKey.ReverseSearch = false;
		this._cmbKey.SearchValue = null;
		this._cmbKey.SelectField = "";
		this._cmbKey.ShowContnentToolTip = true;
		this._cmbKey.Size = new System.Drawing.Size(121, 21);
		this._cmbKey.TabIndex = 2;
		this._cmbKey.TableName = "";
		this._btnReset.AccessibleName = "Reset";
		this._btnReset.AllowMultipleUpdate = true;
		this._btnReset.AutoSize = true;
		this._btnReset.ExtraMessageCodes = null;
		this._btnReset.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this._btnReset.Image = null;
		this._btnReset.Location = new System.Drawing.Point(136, 23);
		this._btnReset.MessageCode = "Reset";
		this._btnReset.Name = "btnReset";
		this._btnReset.Size = new System.Drawing.Size(49, 23);
		this._btnReset.TabIndex = 3;
		this._btnReset.Text = "&Reset";
		base.AccessibleName = "Shortcut Keys Editor";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		base.Controls.Add(this._tlpInner);
		base.Controls.Add(this._tlpOuter);
		base.Name = "ShortcutKeysUI";
		base.Padding = new System.Windows.Forms.Padding(4);
		base.Size = new System.Drawing.Size(196, 101);
		this._tlpOuter.ResumeLayout(false);
		this._tlpOuter.PerformLayout();
		this._tlpInner.ResumeLayout(false);
		this._tlpInner.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void AdjustSize()
	{
		Size = new Size(checked(Size.Width + btnReset.Size.Width - Size.Width), Size.Height);
	}

	private static bool IsValidKey(Keys keyCode)
	{
		Keys[] array = validKeys;
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				Keys keys = array[i];
				if (keys == keyCode)
				{
					return true;
				}
			}
			return false;
		}
	}

	private void UpdateCurrentValue()
	{
		if (m_updateCurrentValue)
		{
			int selectedIndex = cmbKey.SelectedIndex;
			Keys keys = Keys.None;
			if (chkCtrl.Checked)
			{
				keys |= Keys.Control;
			}
			if (chkAlt.Checked)
			{
				keys |= Keys.Alt;
			}
			if (chkShift.Checked)
			{
				keys |= Keys.Shift;
			}
			if (m_unknownKeyCode != Keys.None && selectedIndex == 0)
			{
				keys |= m_unknownKeyCode;
			}
			else if (selectedIndex != -1)
			{
				keys |= validKeys[(m_unknownKeyCode == Keys.None) ? selectedIndex : checked(selectedIndex - 1)];
			}
			m_currentValue = keys;
			ValueChange?.Invoke();
		}
	}
}
