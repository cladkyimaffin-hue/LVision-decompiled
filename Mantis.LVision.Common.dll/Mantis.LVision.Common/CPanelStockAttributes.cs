using System;
using System.Data;
using System.Runtime.CompilerServices;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPanelStockAttributes : LVPanelControl
{
	private CStockAttributesItem[] m_StockAttributes;

	public CStockAttributesItem[] Attributes => m_StockAttributes;

	public void DisplayAttribute(ILVisionForm frm, int index, string code, string value)
	{
		string attrtibutesSeparator = "<><??!@%^&*";
		m_StockAttributes[index].DisplayStockAttribute((LVBasicForm)frm, ref code, ref value, attrtibutesSeparator, null, null, null, null, null, null, null);
	}

	public bool GetData(ILVisionForm frm, int stockID, DataSet dsValues, DataSet dsValuesEx)
	{
		return CStockAttributesDisplay.SetAttributesToDataset(frm, stockID, m_StockAttributes, dsValues, dsValuesEx);
	}

	public bool GetDataCount(ILVisionForm frm, int stockID, DataSet dsValues, DataSet dsValuesEx)
	{
		return CStockAttributesDisplay.SetAttributesToDataset(frm, stockID, m_StockAttributes, dsValues, dsValuesEx, new CStockFieldNames(4));
	}

	public bool GetDataDetailCount(ILVisionForm frm, int stockID, DataSet dsValues, DataSet dsValuesEx)
	{
		return CStockAttributesDisplay.SetAttributesToDataset(frm, stockID, m_StockAttributes, dsValues, dsValuesEx, new CStockFieldNames(9), new CStockFieldNamesEx(4));
	}

	public bool GetDataCustomer(ILVisionForm frm, int stockID, DataSet dsValues)
	{
		return CStockAttributesDisplay.SetAttributesToDataset(frm, stockID, m_StockAttributes, dsValues, null, new CStockFieldNames(5));
	}

	public bool GetDataCustomerBranch(ILVisionForm frm, int stockID, DataSet dsValues)
	{
		return CStockAttributesDisplay.SetAttributesToDataset(frm, stockID, m_StockAttributes, dsValues, null, new CStockFieldNames(6));
	}

	public void Lock()
	{
		checked
		{
			try
			{
				if (m_StockAttributes != null)
				{
					int num = m_StockAttributes.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						m_StockAttributes[i].ctrl.Enabled = false;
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

	public void Manage(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false);
	}

	public void Manage(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx, DataSet StockAttributesDataset)
	{
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false, -1, null, null, null, null, null, StockAttributesDataset);
	}

	public void Labels(ILVisionForm frm, int[] productIDS, DataSet dsValues, DataSet dsValuesEx, EventHandler AttributesTextChanged = null, LVCombobox.SelectedIndexChangedEventHandler SelectedIndexChanged = null)
	{
		if (productIDS.Length == 1)
		{
			_Init(frm, productIDS[0], dsValues, dsValuesEx, bSearch: false, -1, null, null, null, AttributesTextChanged, SelectedIndexChanged, null, enableAll: true);
		}
		else
		{
			_Init(frm, -1, dsValues, dsValuesEx, bSearch: false, -1, null, null, productIDS, AttributesTextChanged, SelectedIndexChanged, null, enableAll: true);
		}
	}

	public void ManageTask(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(1);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(1);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false, -1, pFields, pFieldsEx);
	}

	public void ManageCustomer(ILVisionForm frm, int customerID, DataSet dsValues)
	{
		CStockFieldNames pFields = new CStockFieldNames(5);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(5);
		_Init(frm, customerID, dsValues, null, bSearch: false, -1, pFields, pFieldsEx);
	}

	public void ManageCustomerBranch(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(6);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(6);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false, -1, pFields, pFieldsEx);
	}

	public void SearchCustomer(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(5);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(5);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: true, -1, pFields, pFieldsEx);
	}

	public void SearchCustomerBranch(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(6);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(6);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: true, -1, pFields, pFieldsEx);
	}

	public void ManageCount(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(4);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(1);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false, -1, pFields, pFieldsEx);
	}

	public void ManageDetailCount(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(9);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(4);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: false, -1, pFields, pFieldsEx);
	}

	public void Search(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: true);
	}

	public void Search(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx, int depositorID)
	{
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: true, depositorID);
	}

	public void SearchTask(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx, int depositorID = -1)
	{
		CStockFieldNames pFields = new CStockFieldNames(1);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(1);
		_Init(frm, productID, dsValues, dsValuesEx, bSearch: true, depositorID, pFields, pFieldsEx);
	}

	public void SearchLot(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(2);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(2);
		_Init(frm, productID, dsValues, null, bSearch: true, -1, pFields, pFieldsEx);
	}

	public void SearchVariant(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx)
	{
		CStockFieldNames pFields = new CStockFieldNames(7);
		CStockFieldNamesEx pFieldsEx = new CStockFieldNamesEx(7);
		_Init(frm, productID, dsValues, null, bSearch: true, -1, pFields, pFieldsEx);
	}

	public void SearchLog(ILVisionForm frm, int productID, DataSet dsValues)
	{
		CStockFieldNames pFields = new CStockFieldNames(3);
		_Init(frm, productID, dsValues, null, bSearch: true, -1, pFields);
	}

	public void SearchInventory(ILVisionForm frm, int productID, DataSet dsValues, int depositorID)
	{
		CStockFieldNames pFields = new CStockFieldNames(10);
		_Init(frm, productID, dsValues, null, bSearch: true, depositorID, pFields);
	}

	private void _Init(ILVisionForm frm, int productID, DataSet dsValues, DataSet dsValuesEx, bool bSearch, int depositorID = -1, CStockFieldNames pFields = null, CStockFieldNamesEx pFieldsEx = null, int[] productIDS = null, EventHandler AttributesTextChanged = null, LVCombobox.SelectedIndexChangedEventHandler SelectedIndexChanged = null, DataSet StockAttributesDataset = null, bool enableAll = false)
	{
		string text = "<><??!@%^&*";
		if (frm.Parameters["sys_VariantAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_VariantAttributeID"])))
		{
			int num = Conversions.ToInteger(frm.Parameters["sys_VariantAttributeID"]);
		}
		if (frm.Parameters["sys_LotAttributeID"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(frm.Parameters["sys_LotAttributeID"])))
		{
			int num2 = Conversions.ToInteger(frm.Parameters["sys_LotAttributeID"]);
		}
		CStockFieldNames cStockFieldNames = ((pFields != null) ? pFields : new CStockFieldNames());
		CStockFieldNamesEx cStockFieldNamesEx = ((pFieldsEx != null) ? pFieldsEx : new CStockFieldNamesEx());
		if (StockAttributesDataset != null)
		{
			m_StockAttributes = CStockAttributesDisplay.FillAttributesEx(frm, StockAttributesDataset);
		}
		else if (productID == -1)
		{
			if (productIDS != null)
			{
				m_StockAttributes = CStockAttributesDisplay.FillAttributesProductsAndDepositor(frm, productIDS, bReceipt: false, depositorID);
			}
			else if (depositorID == -1)
			{
				m_StockAttributes = CStockAttributesDisplay.FillAttributes(frm);
			}
			else
			{
				m_StockAttributes = CStockAttributesDisplay.FillDepositorAttributes(frm, depositorID);
			}
		}
		else
		{
			m_StockAttributes = CStockAttributesDisplay.FillAttributesProductAndDepositor(frm, productID, bReceipt: true, depositorID);
		}
		if (m_StockAttributes != null && enableAll)
		{
			CStockAttributesItem[] stockAttributes = m_StockAttributes;
			foreach (CStockAttributesItem cStockAttributesItem in stockAttributes)
			{
				cStockAttributesItem.AutoValueOverrideCode = 0;
			}
		}
		CStockAttributesDisplay.CreateStockAttributesControls((LVBasicForm)frm, m_StockAttributes, this, AttributesTextChanged, null, null, null, SelectedIndexChanged, bSearch, cStockFieldNames, cStockFieldNamesEx, productID);
		if (m_StockAttributes == null)
		{
			return;
		}
		checked
		{
			int num3 = m_StockAttributes.Length - 1;
			for (int j = 0; j <= num3; j++)
			{
				if (dsValues == null)
				{
					continue;
				}
				foreach (DataRow row in dsValues.Tables[0].Rows)
				{
					if (Operators.ConditionalCompareObjectEqual(row[cStockFieldNames.AttributeID], m_StockAttributes[j].ID, TextCompare: false))
					{
						CStockAttributesItem obj = m_StockAttributes[j];
						LVBasicForm frm2 = (LVBasicForm)frm;
						string AttributeCode = null;
						string AttributeValue = Conversions.ToString(Operators.ConcatenateObject(row[cStockFieldNames.Value], ""));
						obj.DisplayStockAttribute(frm2, ref AttributeCode, ref AttributeValue, "", null, null, null, cStockFieldNamesEx.ID, cStockFieldNamesEx.AttributeID, cStockFieldNamesEx.RelationID, cStockFieldNamesEx.Value);
						break;
					}
				}
			}
			int num4 = m_StockAttributes.Length - 1;
			for (int j = 0; j <= num4; j++)
			{
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				if (dsValuesEx == null)
				{
					continue;
				}
				foreach (DataRow row2 in dsValuesEx.Tables[0].Rows)
				{
					if (Operators.ConditionalCompareObjectEqual(row2[cStockFieldNamesEx.AttributeID], m_StockAttributes[j].ID, TextCompare: false))
					{
						if (Operators.CompareString(text4, "", TextCompare: false) != 0)
						{
							text4 += text;
						}
						text4 = Conversions.ToString(Operators.ConcatenateObject(text4, row2[cStockFieldNamesEx.ID]));
						if (Operators.CompareString(text3, "", TextCompare: false) != 0)
						{
							text3 += text;
						}
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							text2 += text;
						}
						if (row2.Table.Columns.Contains("att_Code") && Operators.CompareString(row2["att_Code"].ToString(), Constants.ATTR_LIST, TextCompare: false) != 0)
						{
							text3 = Conversions.ToString(Operators.ConcatenateObject(text3, row2[cStockFieldNamesEx.Value]));
						}
						else
						{
							text3 = Conversions.ToString(Operators.ConcatenateObject(text3, row2["ListValue"]));
							text2 = Conversions.ToString(Operators.ConcatenateObject(text2, row2[cStockFieldNamesEx.Value]));
						}
						if (Operators.CompareString(text5, "", TextCompare: false) != 0)
						{
							text5 += text;
						}
						text5 = Conversions.ToString(Operators.ConcatenateObject(text5, row2[cStockFieldNamesEx.AttributeID]));
						if (Operators.CompareString(text6, "", TextCompare: false) != 0)
						{
							text6 += text;
						}
						text6 = Conversions.ToString(Operators.ConcatenateObject(text6, row2[cStockFieldNamesEx.RelationID]));
					}
				}
				if ((Operators.CompareString(text2, "", TextCompare: false) != 0) | (Operators.CompareString(text3, "", TextCompare: false) != 0))
				{
					CStockAttributesItem obj2 = m_StockAttributes[j];
					LVBasicForm frm3 = (LVBasicForm)frm;
					string AttributeValue = text2 ?? "";
					string AttributeCode = text3 ?? "";
					obj2.DisplayStockAttribute(frm3, ref AttributeValue, ref AttributeCode, text, text4, text5, text6, cStockFieldNamesEx.ID, cStockFieldNamesEx.AttributeID, cStockFieldNamesEx.RelationID, cStockFieldNamesEx.Value);
					if (m_StockAttributes[j].ctrl is LVDataGrid)
					{
						((DataSet)((LVDataGrid)m_StockAttributes[j].ctrl).DataSource).AcceptChanges();
					}
				}
			}
		}
	}
}
