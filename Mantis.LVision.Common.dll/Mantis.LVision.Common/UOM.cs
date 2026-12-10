using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class UOM
{
	public bool LoadInProgress;

	private bool m_CalculateVolume;

	private LVBasicForm m_frm;

	private DataSet m_dsGeometry;

	private DataSet m_dsDimension;

	private DataSet m_dsWeight;

	private DataSet m_dsVolume;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("m_cboGeometry")]
	private LVCombobox _m_cboGeometry;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("m_cboDimension")]
	private LVCombobox _m_cboDimension;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("m_cboVolume")]
	private LVCombobox _m_cboVolume;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("m_cboWeight")]
	private LVCombobox _m_cboWeight;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("m_cboWeightExtra")]
	private LVCombobox _m_cboWeightExtra;

	private LVTextBox[] m_arr_txtWeightExtra;

	private LVTextBox[] m_arr_txtNetWeight;

	private LVTextBox[] m_arr_txtGrossWeight;

	private LVTextBox[] m_arr_txtVolume;

	private LVTextBox[] m_arr_txtHeight;

	private LVTextBox[] m_arr_txtLength;

	private LVTextBox[] m_arr_txtWidth;

	private Label m_lblWidth;

	[SpecialName]
	private bool _0024STATIC_0024_TextsChanged_002420311C1281612_0024bIn;

	public bool CalculateVolume
	{
		get
		{
			return m_CalculateVolume;
		}
		set
		{
			m_CalculateVolume = value;
		}
	}

	public LVBasicForm UOM_Form
	{
		get
		{
			return m_frm;
		}
		set
		{
			m_frm = value;
			try
			{
				m_dsGeometry = null;
				if (m_frm != null)
				{
					WsProduct wsProduct = new WsProduct();
					m_dsGeometry = wsProduct.OpenGeometry(m_frm);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				m_dsGeometry = null;
				ProjectData.ClearProjectError();
			}
			finally
			{
				WsProduct wsProduct = null;
			}
		}
	}

	public object UOM_DimensionDataset
	{
		get
		{
			return m_dsDimension;
		}
		set
		{
			m_dsDimension = (DataSet)value;
		}
	}

	public object UOM_WeightDataset
	{
		get
		{
			return m_dsWeight;
		}
		set
		{
			m_dsWeight = (DataSet)value;
		}
	}

	public object UOM_VolumeDataset
	{
		get
		{
			return m_dsVolume;
		}
		set
		{
			m_dsVolume = (DataSet)value;
		}
	}

	protected virtual LVCombobox m_cboGeometry
	{
		[CompilerGenerated]
		get
		{
			return _m_cboGeometry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = m_cboGeometry_SelectedIndexChanged;
			LVCombobox lVCombobox = _m_cboGeometry;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_m_cboGeometry = value;
			lVCombobox = _m_cboGeometry;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	protected virtual LVCombobox m_cboDimension
	{
		[CompilerGenerated]
		get
		{
			return _m_cboDimension;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = CalcUOMs;
			LVCombobox lVCombobox = _m_cboDimension;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_m_cboDimension = value;
			lVCombobox = _m_cboDimension;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	protected virtual LVCombobox m_cboVolume
	{
		[CompilerGenerated]
		get
		{
			return _m_cboVolume;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = CalcUOMs;
			LVCombobox lVCombobox = _m_cboVolume;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_m_cboVolume = value;
			lVCombobox = _m_cboVolume;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	protected virtual LVCombobox m_cboWeight
	{
		[CompilerGenerated]
		get
		{
			return _m_cboWeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = CalcUOMs;
			LVCombobox lVCombobox = _m_cboWeight;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_m_cboWeight = value;
			lVCombobox = _m_cboWeight;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	protected virtual LVCombobox m_cboWeightExtra
	{
		[CompilerGenerated]
		get
		{
			return _m_cboWeightExtra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LVCombobox.SelectedIndexChangedEventHandler obj = CalcUOMs;
			LVCombobox lVCombobox = _m_cboWeightExtra;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged -= obj;
			}
			_m_cboWeightExtra = value;
			lVCombobox = _m_cboWeightExtra;
			if (lVCombobox != null)
			{
				lVCombobox.SelectedIndexChanged += obj;
			}
		}
	}

	public LVCombobox UOM_cboGeometry
	{
		get
		{
			return m_cboGeometry;
		}
		set
		{
			m_cboGeometry = value;
		}
	}

	public LVCombobox UOM_comboDimension
	{
		get
		{
			return m_cboDimension;
		}
		set
		{
			m_cboDimension = value;
			try
			{
				LVCombobox combo = m_cboDimension;
				InitComboTag(ref combo, m_dsDimension, "umd_LengthConversion");
				m_cboDimension = combo;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public LVCombobox UOM_comboVolume
	{
		get
		{
			return m_cboVolume;
		}
		set
		{
			m_cboVolume = value;
			try
			{
				LVCombobox combo = m_cboVolume;
				InitComboTag(ref combo, m_dsVolume, "umv_VolumeConversion");
				m_cboVolume = combo;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public LVCombobox UOM_comboWeight
	{
		get
		{
			return m_cboWeight;
		}
		set
		{
			m_cboWeight = value;
			try
			{
				LVCombobox combo = m_cboWeight;
				InitComboTag(ref combo, m_dsWeight, "umw_WeightConversion");
				m_cboWeight = combo;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public LVCombobox UOM_comboWeightExtra
	{
		get
		{
			return m_cboWeightExtra;
		}
		set
		{
			m_cboWeightExtra = value;
			try
			{
				LVCombobox combo = m_cboWeightExtra;
				InitComboTag(ref combo, m_dsWeight, "umw_WeightConversion");
				m_cboWeightExtra = combo;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}

	public object UOM_TextWeightExtra
	{
		get
		{
			return m_arr_txtWeightExtra;
		}
		set
		{
			m_arr_txtWeightExtra = null;
			checked
			{
				if (value != null)
				{
					if (Information.IsArray(RuntimeHelpers.GetObjectValue(value)))
					{
						m_arr_txtWeightExtra = (LVTextBox[])value;
					}
					else
					{
						m_arr_txtWeightExtra = new LVTextBox[1];
						m_arr_txtWeightExtra[0] = (LVTextBox)value;
					}
					int num = m_arr_txtWeightExtra.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtWeightExtra[i].Tag = "WeightExtra";
						m_arr_txtWeightExtra[i].KeyPress += WeightExtraTextsKeyPress;
						m_arr_txtWeightExtra[i].TextChanged += WeightExtraTextsChanged;
					}
				}
			}
		}
	}

	public LVTextBox[] UOM_TextNetWeight
	{
		get
		{
			return m_arr_txtNetWeight;
		}
		set
		{
			m_arr_txtNetWeight = value;
			checked
			{
				if (value != null)
				{
					int num = m_arr_txtNetWeight.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtNetWeight[i].Tag = "Weight";
						m_arr_txtNetWeight[i].KeyPress += WeightTextsKeyPress;
						m_arr_txtNetWeight[i].TextChanged += WeightTextsChanged;
					}
				}
			}
		}
	}

	public LVTextBox[] UOM_TextGrossWeight
	{
		get
		{
			return m_arr_txtGrossWeight;
		}
		set
		{
			m_arr_txtGrossWeight = value;
			checked
			{
				if (value != null)
				{
					int num = m_arr_txtGrossWeight.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtGrossWeight[i].Tag = "Weight";
						m_arr_txtGrossWeight[i].KeyPress += WeightTextsKeyPress;
						m_arr_txtGrossWeight[i].TextChanged += WeightTextsChanged;
					}
				}
			}
		}
	}

	public LVTextBox[] UOM_TextVolume
	{
		get
		{
			return m_arr_txtVolume;
		}
		set
		{
			m_arr_txtVolume = value;
			checked
			{
				if (value != null)
				{
					int num = m_arr_txtVolume.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtVolume[i].Tag = "Volume";
						m_arr_txtVolume[i].KeyPress += VolumeTextsKeyPress;
						m_arr_txtVolume[i].TextChanged += VolumeTextsChanged;
					}
				}
			}
		}
	}

	public object UOM_TextHeight
	{
		get
		{
			return m_arr_txtHeight;
		}
		set
		{
			m_arr_txtHeight = null;
			checked
			{
				if (value != null)
				{
					if (Information.IsArray(RuntimeHelpers.GetObjectValue(value)))
					{
						m_arr_txtHeight = (LVTextBox[])value;
					}
					else
					{
						m_arr_txtHeight = new LVTextBox[1];
						m_arr_txtHeight[0] = (LVTextBox)value;
					}
					int num = m_arr_txtHeight.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtHeight[i].Tag = "Dimension";
						m_arr_txtHeight[i].KeyPress += DimensionTextsKeyPress;
						m_arr_txtHeight[i].TextChanged += DimensionTextsChanged;
					}
				}
			}
		}
	}

	public object UOM_TextLength
	{
		get
		{
			return m_arr_txtLength;
		}
		set
		{
			m_arr_txtLength = null;
			checked
			{
				if (value != null)
				{
					if (Information.IsArray(RuntimeHelpers.GetObjectValue(value)))
					{
						m_arr_txtLength = (LVTextBox[])value;
					}
					else
					{
						m_arr_txtLength = new LVTextBox[1];
						m_arr_txtLength[0] = (LVTextBox)value;
					}
					int num = m_arr_txtLength.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtLength[i].Tag = "Dimension";
						m_arr_txtLength[i].KeyPress += DimensionTextsKeyPress;
						m_arr_txtLength[i].TextChanged += DimensionTextsChanged;
					}
				}
			}
		}
	}

	public object UOM_TextWidth
	{
		get
		{
			return m_arr_txtWidth;
		}
		set
		{
			m_arr_txtWidth = null;
			checked
			{
				if (value != null)
				{
					if (Information.IsArray(RuntimeHelpers.GetObjectValue(value)))
					{
						m_arr_txtWidth = (LVTextBox[])value;
					}
					else
					{
						m_arr_txtWidth = new LVTextBox[1];
						m_arr_txtWidth[0] = (LVTextBox)value;
					}
					int num = m_arr_txtWidth.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_arr_txtWidth[i].Tag = "Dimension";
						m_arr_txtWidth[i].KeyPress += DimensionTextsKeyPress;
						m_arr_txtWidth[i].TextChanged += DimensionTextsChanged;
					}
				}
			}
		}
	}

	public object UOM_LabelWidth
	{
		get
		{
			return m_lblWidth;
		}
		set
		{
			m_lblWidth = (Label)value;
		}
	}

	public UOM()
	{
		LoadInProgress = false;
		m_CalculateVolume = false;
	}

	private void DimensionTextsKeyPress(object sender, KeyPressEventArgs e)
	{
		_TextsKeyPress(RuntimeHelpers.GetObjectValue(sender), e, m_cboDimension, m_dsDimension);
	}

	private void WeightTextsKeyPress(object sender, KeyPressEventArgs e)
	{
		_TextsKeyPress(RuntimeHelpers.GetObjectValue(sender), e, m_cboWeight, m_dsWeight);
	}

	private void WeightExtraTextsKeyPress(object sender, KeyPressEventArgs e)
	{
		_TextsKeyPress(RuntimeHelpers.GetObjectValue(sender), e, m_cboWeightExtra, m_dsWeight);
	}

	private void VolumeTextsKeyPress(object sender, KeyPressEventArgs e)
	{
		_TextsKeyPress(RuntimeHelpers.GetObjectValue(sender), e, m_cboVolume, m_dsVolume);
	}

	private void _TextsKeyPress(object sender, KeyPressEventArgs e, LVCombobox cboUnits, DataSet dsUnits)
	{
		bool flag = false;
		if (cboUnits != null && dsUnits != null && dsUnits.Tables[0].Rows.Count > 0)
		{
			flag = char.IsNumber(e.KeyChar) | (Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Operators.CompareString(Conversions.ToString(e.KeyChar), ",", TextCompare: false) == 0) | (Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0);
		}
		if (!flag)
		{
			Interaction.Beep();
			e.Handled = true;
		}
	}

	private void DimensionTextsChanged(object sender, EventArgs e)
	{
		_TextsChanged(RuntimeHelpers.GetObjectValue(sender), e, m_CalculateVolume);
	}

	private void WeightTextsChanged(object sender, EventArgs e)
	{
		_TextsChanged(RuntimeHelpers.GetObjectValue(sender), e, bCalcVolume: false);
	}

	private void WeightExtraTextsChanged(object sender, EventArgs e)
	{
		_TextsChanged(RuntimeHelpers.GetObjectValue(sender), e, bCalcVolume: false);
	}

	private void VolumeTextsChanged(object sender, EventArgs e)
	{
		_TextsChanged(RuntimeHelpers.GetObjectValue(sender), e, bCalcVolume: false);
	}

	private void _TextsChanged(object sender, EventArgs e, bool bCalcVolume)
	{
		if (LoadInProgress || _0024STATIC_0024_TextsChanged_002420311C1281612_0024bIn)
		{
			return;
		}
		try
		{
			LVTextBox lVTextBox = (LVTextBox)sender;
			if (Operators.CompareString(lVTextBox.Text, string.Empty, TextCompare: false) != 0)
			{
				if (lVTextBox.Text.Length > 16)
				{
					lVTextBox.Text = string.Empty;
				}
				else if (Conversions.ToDouble(lVTextBox.Text) > 0.0)
				{
					int num = 0;
					if (lVTextBox.Tag != null && lVTextBox.Tag is string)
					{
						string left = Conversions.ToString(lVTextBox.Tag).ToLower(CultureInfo.InvariantCulture);
						if (Operators.CompareString(left, "Dimension".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
						{
							if (m_cboDimension.SelectedValue != null && m_dsDimension != null)
							{
								num = Conversions.ToInteger(m_dsDimension.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboDimension.SelectedValue))["umd_Rounding"]);
							}
						}
						else if (Operators.CompareString(left, "Weight".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
						{
							if (m_cboWeight.SelectedValue != null && m_dsWeight != null)
							{
								num = Conversions.ToInteger(m_dsWeight.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboWeight.SelectedValue))["umw_Rounding"]);
							}
						}
						else if (Operators.CompareString(left, "WeightExtra".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
						{
							if (m_cboWeightExtra.SelectedValue != null && m_dsWeight != null)
							{
								num = Conversions.ToInteger(m_dsWeight.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboWeightExtra.SelectedValue))["umw_Rounding"]);
							}
						}
						else if (Operators.CompareString(left, "Volume".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && m_cboVolume.SelectedValue != null && m_dsVolume != null)
						{
							num = Conversions.ToInteger(m_dsVolume.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboVolume.SelectedValue))["umv_Rounding"]);
						}
					}
					_0024STATIC_0024_TextsChanged_002420311C1281612_0024bIn = true;
					int num2 = lVTextBox.Text.IndexOf(NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);
					if (num2 >= 0 && lVTextBox.Text.Substring(checked(num2 + 1)).Length > num)
					{
						int num3 = lVTextBox.SelectionStart;
						lVTextBox.Text = Conversions.ToString(Math.Round(Conversions.ToDouble(lVTextBox.Text), num));
						if (num3 > lVTextBox.Text.Length)
						{
							num3 = lVTextBox.Text.Length;
						}
						if (num3 >= 0)
						{
							lVTextBox.SelectionStart = num3;
						}
					}
					_0024STATIC_0024_TextsChanged_002420311C1281612_0024bIn = false;
				}
			}
			if (bCalcVolume)
			{
				CalcVolume();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "_TextsChanged", m_frm);
			ProjectData.ClearProjectError();
		}
		finally
		{
			_0024STATIC_0024_TextsChanged_002420311C1281612_0024bIn = false;
		}
	}

	private void m_cboGeometry_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (LoadInProgress)
		{
			return;
		}
		int num = -1;
		try
		{
			num = GetGeometryCode();
			EnableToGeometry(num);
			CalcVolume(num);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "m_cboGeometry_SelectedIndexChanged", m_frm);
			ProjectData.ClearProjectError();
		}
	}

	private void CalcUOMs(object sender, EventArgs e)
	{
		if (LoadInProgress)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		try
		{
			if (!(sender is LVCombobox))
			{
				return;
			}
			LVCombobox lVCombobox = (LVCombobox)sender;
			int num4;
			if ((lVCombobox.SelectedIndex == -1) | (lVCombobox.SelectedValue == null))
			{
				num4 = 0;
				lVCombobox.Tag = null;
			}
			else
			{
				num4 = Conversions.ToInteger(lVCombobox.SelectedValue);
			}
			num = ((lVCombobox.Tag != null) ? Conversions.ToDouble(lVCombobox.Tag) : 0.0);
			DataSet dataSet;
			string columnName;
			string columnName2;
			if (lVCombobox == m_cboDimension)
			{
				dataSet = m_dsDimension;
				columnName = "umd_LengthConversion";
				columnName2 = "umd_Rounding";
			}
			else if (lVCombobox == m_cboWeight || lVCombobox == m_cboWeightExtra)
			{
				dataSet = m_dsWeight;
				columnName = "umw_WeightConversion";
				columnName2 = "umw_Rounding";
			}
			else
			{
				if (lVCombobox != m_cboVolume)
				{
					return;
				}
				dataSet = m_dsVolume;
				columnName = "umv_VolumeConversion";
				columnName2 = "umv_Rounding";
			}
			DataRow dataRow = dataSet.Tables[0].Rows.Find(num4);
			if (dataRow == null)
			{
				num2 = 0.0;
				num3 = 0;
			}
			else
			{
				num2 = Conversions.ToDouble(dataRow[columnName]);
				num3 = Conversions.ToInteger(dataRow[columnName2]);
			}
			if (lVCombobox == m_cboDimension)
			{
				SetTexts(m_arr_txtWidth, num, num2, num3);
				SetTexts(m_arr_txtLength, num, num2, num3);
				SetTexts(m_arr_txtHeight, num, num2, num3);
			}
			else if (lVCombobox == m_cboWeight)
			{
				SetTexts(m_arr_txtNetWeight, num, num2, num3);
				SetTexts(m_arr_txtGrossWeight, num, num2, num3);
			}
			else if (lVCombobox == m_cboWeightExtra)
			{
				SetTexts(m_arr_txtWeightExtra, num, num2, num3);
			}
			else if (lVCombobox == m_cboVolume)
			{
				SetTexts(m_arr_txtVolume, num, num2, num3);
			}
			if (num2 == 0.0)
			{
				lVCombobox.Tag = null;
			}
			else
			{
				lVCombobox.Tag = num2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "CalcUOMs", m_frm);
			ProjectData.ClearProjectError();
		}
	}

	private void CalcVolume(int gmtCode = -1)
	{
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		checked
		{
			try
			{
				if (m_arr_txtVolume == null)
				{
					return;
				}
				int num4 = m_arr_txtVolume.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					m_arr_txtVolume[i].Text = "";
				}
				if (m_cboVolume == null || ((m_dsVolume == null) | (m_dsVolume.Tables[0].Rows.Count == 0)))
				{
					return;
				}
				DataRow dataRow = ((!((m_cboVolume.SelectedIndex == -1) | (m_cboVolume.SelectedValue == null))) ? m_dsVolume.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboVolume.SelectedValue)) : Tools.FindRow(m_dsVolume, "umv_DefaultLED", 1));
				num = Conversions.ToDouble(dataRow["umv_VolumeConversion"]);
				num3 = Conversions.ToInteger(dataRow["umv_Rounding"]);
				if (m_arr_txtLength == null || m_arr_txtWidth == null || m_arr_txtHeight == null || m_cboDimension == null || m_dsDimension == null || m_dsDimension.Tables[0].Rows.Count == 0)
				{
					return;
				}
				dataRow = ((m_cboDimension.SelectedIndex != -1 && m_cboDimension.SelectedValue != null) ? m_dsDimension.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(m_cboDimension.SelectedValue)) : Tools.FindRow(m_dsDimension, "umd_DefaultLED", 1));
				num2 = Conversions.ToDouble(dataRow["umd_LengthConversion"]);
				if (gmtCode == -1)
				{
					gmtCode = GetGeometryCode();
				}
				double num5 = default;
				try
				{
					num5 = Conversions.ToDouble(m_frm.Parameters["sys_VolumeToLengthRatio"]);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				finally
				{
					if (num5 <= 0.0)
					{
						num5 = 1.0;
					}
				}
				double[] array = new double[m_arr_txtHeight.Length - 1 + 1];
				int num6 = m_arr_txtHeight.Length - 1;
				decimal value = default;
				decimal value2 = default;
				decimal value3 = default;
				decimal value4 = default;
				decimal value5 = default;
				for (int i = 0; i <= num6; i++)
				{
					array[i] = 0.0;
					if (gmtCode == Constants.GEO_CYLINDER)
					{
						if (m_arr_txtWidth.Length == 1 && Operators.CompareString(m_arr_txtWidth[0].Text, string.Empty, TextCompare: false) != 0 && SharedTools.GetNumeric(m_arr_txtWidth[0].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value) && SharedTools.GetNumeric(m_arr_txtHeight[i].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value2))
						{
							array[i] = Math.PI * Math.Pow(Convert.ToDouble(value) * num2 / 2.0, 2.0) * (Convert.ToDouble(value2) * num2);
						}
					}
					else if (m_arr_txtLength.Length == 1 && SharedTools.GetNumeric(m_arr_txtLength[0].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value3) && m_arr_txtWidth.Length == 1 && SharedTools.GetNumeric(m_arr_txtWidth[0].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value4) && SharedTools.GetNumeric(m_arr_txtHeight[i].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value5))
					{
						array[i] = Convert.ToDouble(value3) * num2 * (Convert.ToDouble(value4) * num2) * (Convert.ToDouble(value5) * num2);
					}
					if (array[i] > 0.0)
					{
						array[i] /= num5;
					}
				}
				int num7 = m_arr_txtVolume.Length - 1;
				for (int i = 0; i <= num7; i++)
				{
					if (array[i] > 0.0)
					{
						m_arr_txtVolume[i].Text = Math.Round(array[i] / num, num3).ToString("0.######");
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception pex = ex3;
				CException.Message(pex, "CalcVolume", m_frm);
				ProjectData.ClearProjectError();
			}
		}
	}

	private int GetGeometryCode()
	{
		int result;
		try
		{
			if (m_cboGeometry == null || m_dsGeometry == null || m_dsGeometry.Tables[0].Rows.Count <= 0 || m_cboGeometry.SelectedIndex == -1)
			{
				goto IL_00a4;
			}
			DataRow dataRow = Tools.FindRow(m_dsGeometry, "ID", RuntimeHelpers.GetObjectValue(m_cboGeometry.SelectedValue));
			if (dataRow == null)
			{
				goto IL_00a4;
			}
			result = Conversions.ToInteger(dataRow["Code"]);
			goto end_IL_0001;
			IL_00a4:
			result = -1;
			end_IL_0001:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = -1;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void EnableToGeometry(int gmtCode = -1)
	{
		try
		{
			if (m_lblWidth != null)
			{
				if (gmtCode == Constants.GEO_CYLINDER)
				{
					m_lblWidth.Text = m_frm.GetFormMessage("Diameter");
				}
				else
				{
					m_lblWidth.Text = m_frm.GetFormMessage("Width");
				}
			}
			if (m_arr_txtLength != null && m_arr_txtLength.Length == 1)
			{
				if (gmtCode == Constants.GEO_CYLINDER)
				{
					m_arr_txtLength[0].Enabled = false;
				}
				else
				{
					m_arr_txtLength[0].Enabled = true;
				}
				if (!m_arr_txtLength[0].Enabled)
				{
					m_arr_txtLength[0].Text = "";
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void InitComboTag(ref LVCombobox combo, DataSet dsUnit, string fldConversion)
	{
		try
		{
			if (combo == null)
			{
				return;
			}
			combo.Tag = null;
			if (combo.SelectedIndex != -1 && combo.SelectedValue != null && dsUnit != null)
			{
				DataRow dataRow = dsUnit.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(combo.SelectedValue));
				if (dataRow != null)
				{
					combo.Tag = RuntimeHelpers.GetObjectValue(dataRow[fldConversion]);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private void SetTexts(object texts, double prevConversion, double newConversion, int rounding)
	{
		checked
		{
			try
			{
				if (texts == null)
				{
					return;
				}
				LVTextBox[] array = (Information.IsArray(RuntimeHelpers.GetObjectValue(texts)) ? ((LVTextBox[])texts) : new LVTextBox[1] { (LVTextBox)texts });
				int num = array.Length - 1;
				decimal value = default;
				for (int i = 0; i <= num; i++)
				{
					if (SharedTools.GetNumeric(array[i].Text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, ref value))
					{
						if (newConversion == 0.0)
						{
							array[i].Text = string.Empty;
						}
						else
						{
							array[i].Text = Math.Round(Convert.ToDouble(value) * (prevConversion / newConversion), rounding).ToString("0.######");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw;
			}
		}
	}
}
