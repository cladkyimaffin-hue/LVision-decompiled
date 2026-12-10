using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
public class frmChangeLogisticSite : LVBasicForm
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonOk")]
	private LVButton _ButtonOk;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonCancel")]
	private LVButton _ButtonCancel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelLogisticSite")]
	private LVLabel _LabelLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboboxLogisticSite")]
	private LVCombobox _ComboboxLogisticSite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvGroupBox1")]
	private LVGroupBox _LvGroupBox1;

	internal virtual LVButton ButtonOk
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
			EventHandler value2 = ButtonOk_Click;
			LVButton lVButton = _ButtonOk;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_ButtonOk = value;
			lVButton = _ButtonOk;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVButton ButtonCancel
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
			EventHandler value2 = ButtonCancel_Click;
			LVButton lVButton = _ButtonCancel;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			_ButtonCancel = value;
			lVButton = _ButtonCancel;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal virtual LVLabel LabelLogisticSite
	{
		[CompilerGenerated]
		get
		{
			return _LabelLogisticSite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelLogisticSite = value;
		}
	}

	internal virtual LVCombobox ComboboxLogisticSite
	{
		[CompilerGenerated]
		get
		{
			return _ComboboxLogisticSite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = ComboboxLogisticSite_SelectedIndexChanged;
			LVCombobox lVCombobox = _ComboboxLogisticSite;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_ComboboxLogisticSite = value;
			lVCombobox = _ComboboxLogisticSite;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	internal virtual LVGroupBox LvGroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _LvGroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvGroupBox1 = value;
		}
	}

	public frmChangeLogisticSite()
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmChangeLogisticSite));
		this._ButtonOk = new Mantis.LVision.Win32.LVButton();
		this._ButtonCancel = new Mantis.LVision.Win32.LVButton();
		this._LabelLogisticSite = new Mantis.LVision.Win32.LVLabel();
		this._ComboboxLogisticSite = new Mantis.LVision.Win32.LVCombobox();
		this._LvGroupBox1 = new Mantis.LVision.Win32.LVGroupBox(this.components);
		this._LvGroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._ButtonOk.AllowMultipleUpdate = true;
		this._ButtonOk.ExtraMessageCodes = null;
		this._ButtonOk.Image = null;
		this._ButtonOk.Location = new System.Drawing.Point(11, 132);
		this._ButtonOk.MessageCode = null;
		this._ButtonOk.Name = "ButtonOk";
		this._ButtonOk.Size = new System.Drawing.Size(75, 23);
		this._ButtonOk.TabIndex = 0;
		this._ButtonOk.Text = "OK";
		this._ButtonOk.UseVisualStyleBackColor = true;
		this._ButtonCancel.AllowMultipleUpdate = true;
		this._ButtonCancel.ExtraMessageCodes = null;
		this._ButtonCancel.Image = null;
		this._ButtonCancel.Location = new System.Drawing.Point(281, 132);
		this._ButtonCancel.MessageCode = "Cancel";
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 1;
		this._ButtonCancel.Text = "Cancel";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		this._LabelLogisticSite.ExtraMessageCodes = null;
		this._LabelLogisticSite.FieldName = null;
		this._LabelLogisticSite.Location = new System.Drawing.Point(8, 18);
		this._LabelLogisticSite.MessageCode = "LogisticSites";
		this._LabelLogisticSite.Name = "LabelLogisticSite";
		this._LabelLogisticSite.Size = new System.Drawing.Size(348, 23);
		this._LabelLogisticSite.TabIndex = 2;
		this._LabelLogisticSite.TableName = "";
		this._LabelLogisticSite.Text = "Logistic Sites";
		this._ComboboxLogisticSite.AllowMultipleUpdate = true;
		this._ComboboxLogisticSite.Condition = "";
		this._ComboboxLogisticSite.DefaultValue = null;
		this._ComboboxLogisticSite.ExtraMessageCodes = new string[1] { "ReverseSearch" };
		this._ComboboxLogisticSite.FieldName = null;
		this._ComboboxLogisticSite.FieldValue = null;
		this._ComboboxLogisticSite.Fill_AssemblyName = "Mantis.LVision.Combo";
		this._ComboboxLogisticSite.Fill_DataChanged = null;
		this._ComboboxLogisticSite.Fill_Form = null;
		this._ComboboxLogisticSite.Fill_Method = null;
		this._ComboboxLogisticSite.Fill_OnOpenOnly = false;
		this._ComboboxLogisticSite.Fill_Parameter = null;
		this._ComboboxLogisticSite.Fill_Result = null;
		this._ComboboxLogisticSite.Fill_TypeName = "FillCombo";
		this._ComboboxLogisticSite.FormattingEnabled = true;
		this._ComboboxLogisticSite.Identifier = 0;
		this._ComboboxLogisticSite.IdentifierName = null;
		this._ComboboxLogisticSite.Loading = false;
		this._ComboboxLogisticSite.Location = new System.Drawing.Point(11, 44);
		this._ComboboxLogisticSite.LVLabelControl = null;
		this._ComboboxLogisticSite.LVLinkLabelControl = null;
		this._ComboboxLogisticSite.MessageCode = null;
		this._ComboboxLogisticSite.Name = "ComboboxLogisticSite";
		this._ComboboxLogisticSite.previouscolor = System.Drawing.Color.Empty;
		this._ComboboxLogisticSite.PreviousIndex = -1;
		this._ComboboxLogisticSite.Required = false;
		this._ComboboxLogisticSite.ReverseSearch = false;
		this._ComboboxLogisticSite.SearchValue = null;
		this._ComboboxLogisticSite.SelectField = "";
		this._ComboboxLogisticSite.ShowContnentToolTip = true;
		this._ComboboxLogisticSite.Size = new System.Drawing.Size(345, 21);
		this._ComboboxLogisticSite.TabIndex = 3;
		this._ComboboxLogisticSite.TableName = "";
		this._LvGroupBox1.Condition = null;
		this._LvGroupBox1.Controls.Add(this._LabelLogisticSite);
		this._LvGroupBox1.Controls.Add(this._ComboboxLogisticSite);
		this._LvGroupBox1.Controls.Add(this._ButtonOk);
		this._LvGroupBox1.Controls.Add(this._ButtonCancel);
		this._LvGroupBox1.DifferentSubSelect = false;
		this._LvGroupBox1.ExtraMessageCodes = null;
		this._LvGroupBox1.FieldName = null;
		this._LvGroupBox1.Identity = null;
		this._LvGroupBox1.Location = new System.Drawing.Point(12, 12);
		this._LvGroupBox1.MessageCode = null;
		this._LvGroupBox1.Name = "LvGroupBox1";
		this._LvGroupBox1.Operant = null;
		this._LvGroupBox1.Selectfield = null;
		this._LvGroupBox1.Size = new System.Drawing.Size(370, 169);
		this._LvGroupBox1.TabIndex = 4;
		this._LvGroupBox1.TableName = "";
		this._LvGroupBox1.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(386, 188);
		base.ControlBox = false;
		base.Controls.Add(this._LvGroupBox1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmChangeLogisticSite";
		base.RootElement.ApplyShapeToControl = true;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Site";
		this._LvGroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	public override bool LVInitialize()
	{
		base.LVInitialize();
		InitializeFormMessage(new LVMessage[1]
		{
			new LVMessage("LogisticSite")
		});
		Messages messages = new Messages();
		Messages messages2 = messages;
		LVMessage[] arrMessages = FormMessages;
		messages2.AssignMessagesToControls(this, ref arrMessages);
		FormMessages = arrMessages;
		messages = null;
		Text = GetFormMessage("LogisticSite");
		WsLogisticSite wsLogisticSite = new WsLogisticSite();
		DataSet dsFill = wsLogisticSite.OpenLogisticSite(this);
		ControlRoutines controlRoutines = new ControlRoutines();
		controlRoutines.FillCombo(ComboboxLogisticSite, dsFill, "los_Code", "los_ID", "los_Description", addEmpty: false, clearItems: true, "los_Code");
		return true;
	}

	private void ComboboxLogisticSite_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void ButtonOk_Click(object sender, EventArgs e)
	{
		try
		{
			if (ComboboxLogisticSite.SelectedValue == null || Conversions.ToInteger(ComboboxLogisticSite.SelectedValue) == MainForm.LogisticSiteID)
			{
				return;
			}
			WsLogisticSite wsLogisticSite = new WsLogisticSite();
			DataSet dataSet = wsLogisticSite.OpenLogisticSite(Conversions.ToInteger(ComboboxLogisticSite.SelectedValue), this);
			if (DatasetExtensions.IsEmpty(dataSet) || dataSet.Tables[0].Rows[0].IsNull("los_WMSLogisticUnitID"))
			{
				Interaction.Beep();
				ComboboxLogisticSite.SelectedIndex = -1;
			}
			else
			{
				if (DatasetExtensions.IsEmpty(dataSet))
				{
					return;
				}
				MainForm.LogisticSiteID = Conversions.ToInteger(ComboboxLogisticSite.SelectedValue);
				MainForm.LogisticUnitID = Conversions.ToInteger(dataSet.Tables[0].Rows[0]["los_WMSLogisticUnitID"]);
				WsParameters wsParameters = new WsParameters();
				wsParameters.LoadParameters(this, MainForm.LogisticSiteID);
				string text = "";
				WsLogisticSite wsLogisticSite2 = new WsLogisticSite();
				DataSet dataSet2 = wsLogisticSite2.OpenLogisticSite(MainForm.LogisticSiteID, this);
				if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0 && !dataSet2.Tables[0].Rows[0].IsNull("los_Description"))
				{
					text = Conversions.ToString(dataSet2.Tables[0].Rows[0]["los_Description"]);
					try
					{
						if (MainForm is frmMainBase { MainStatus: not null } frmMainBase2)
						{
							string statusBarPanelText = frmMainBase2.GetStatusBarPanelText("CompanyLSPanel");
							if (!string.IsNullOrEmpty(statusBarPanelText))
							{
								int num = statusBarPanelText.IndexOf(" - ");
								if (num >= 0)
								{
									statusBarPanelText = statusBarPanelText.Substring(0, checked(num + 3));
									text = statusBarPanelText + text;
								}
							}
							frmMainBase2.ChangeStatusBarPanel("CompanyLSPanel", text);
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				Close();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception pex = ex3;
			CException.Message(pex, null, this);
			ProjectData.ClearProjectError();
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		Close();
	}
}
