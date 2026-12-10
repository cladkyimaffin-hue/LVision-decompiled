using System;
using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class WsDepositors
{
	public DataSet OpenDepositorPack(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.OpenDepositorPack(frm);
	}

	public DataSet OpenDepositorPack(ILVisionForm frm, int Depositorid)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.OpenDepositorPack(frm, Depositorid);
	}

	public DataSet DepositorPack(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.DepositorPack(frm);
	}

	public DataSet DepositorPack(ILVisionForm frm, int Depositorid)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.DepositorPack(frm, Depositorid);
	}

	public int UpdateDepositorPack(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.UpdateDepositorPack(ds, frm);
	}

	public void AppendToArray(object value, ref string[] arr)
	{
		if (arr == null)
		{
			arr = new string[1];
			arr[0] = Conversions.ToString(value);
		}
		else if (Array.IndexOf(arr, Conversions.ToString(value)) < 0)
		{
			arr = (string[])Utils.CopyArray(arr, new string[checked(Microsoft.VisualBasic.Information.UBound(arr) + 1 + 1)]);
			arr[Microsoft.VisualBasic.Information.UBound(arr)] = Conversions.ToString(value);
		}
	}

	public string FixOracleIN(ILVisionForm args, string field, string values, bool UseNOT, bool useParameters, string separator)
	{
		if (Operators.CompareString(separator, string.Empty, TextCompare: false) == 0)
		{
			separator = ",";
		}
		string text;
		string text2;
		if (!UseNOT)
		{
			text = "IN";
			text2 = "OR";
		}
		else
		{
			text = "NOT IN";
			text2 = "AND";
		}
		checked
		{
			if (args.DataBaseType == 2 || args.DataBaseType == 4 || values.Length > 65536)
			{
				int num = 1000;
				string[] arr = null;
				string text3 = string.Empty;
				string[] array = Strings.Split(values, separator);
				if (array == null || array.Length == 0 || array.Length < num)
				{
					return field + " " + text + " (" + values + ")";
				}
				int num2 = array.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					AppendToArray(array[i], ref arr);
					if (arr.Length == num - 1)
					{
						text3 = ((Operators.CompareString(text3, string.Empty, TextCompare: false) != 0) ? (text3 + " " + text2 + " ") : "(");
						text3 = (useParameters ? (text3 + field + " " + text + " (<PARAM_ARRAYNUM>" + Strings.Join(arr, ",") + "</PARAM>)") : (text3 + field + " " + text + " (" + Strings.Join(arr, ",") + ")"));
						arr = null;
					}
				}
				if (arr != null)
				{
					text3 = ((Operators.CompareString(text3, string.Empty, TextCompare: false) != 0) ? (text3 + " " + text2 + " ") : "(");
					text3 = (useParameters ? (text3 + field + " " + text + " (<PARAM_ARRAYNUM>" + Strings.Join(arr, ",") + "</PARAM>)") : (text3 + field + " " + text + " (" + Strings.Join(arr, ",") + ")"));
					arr = null;
				}
				if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
				{
					text3 += ")";
				}
				return text3;
			}
			if (!useParameters)
			{
				return field + " " + text + " (" + values + ")";
			}
			return field + " " + text + " (<PARAM_ARRAYNUM>" + values + "</PARAM>)";
		}
	}

	public DataSet OpenDepositorSSCCBarcode(int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorSSCCBarcode(depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorOrderExecute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorOrderExecute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateDepositors(ref DataSet dsDepositor, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositors(ref dsDepositor, frm) ?? num;
	}

	public bool OpenDepositorDatasets(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasets(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, frm) ?? flag;
	}

	public bool OpenDepositorDatasets(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasets(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, frm) ?? flag;
	}

	public bool OpenDepositorDatasetsEx(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasetsEx(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack) ?? flag;
	}

	public bool OpenDepositorDatasetsEx(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack, ref DataSet dsAgency)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasetsEx(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack, ref dsAgency) ?? flag;
	}

	public bool OpenDepositorDatasetsEx(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack, ref DataSet dsAgency, ref DataSet dsSNPatterns)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasetsEx(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack, ref dsAgency, ref dsSNPatterns) ?? flag;
	}

	public bool OpenDepositorDatasets(int DepositorID, ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsDepPurchOrderRctAttribute, [Optional][DefaultParameterValue(null)] ref DataSet dsDepPurchOrderMasterAttribute, [Optional][DefaultParameterValue(null)] ref DataSet dsDepContainerAttributes, [Optional][DefaultParameterValue(null)] ref DataSet dsDepositorAttributes)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorDatasets(DepositorID, ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes) ?? flag;
	}

	public int UpdateDepositorDatasets(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasets(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, frm) ?? num;
	}

	public int UpdateDepositorDatasets(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasets(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, frm) ?? num;
	}

	public int UpdateDepositorDatasetsEx(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasetsEx(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack) ?? num;
	}

	public int UpdateDepositorDatasetsEx(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack, ref DataSet dsAgency)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasetsEx(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack, ref dsAgency) ?? num;
	}

	public int UpdateDepositorDatasetsEx(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, ref DataSet dsDepPurchOrderRctAttribute, ref DataSet dsDepPurchOrderMasterAttribute, ref DataSet dsDepContainerAttributes, ref DataSet dsDepositorAttributes, ref DataSet dsDepositorPack, ref DataSet dsAgency, ref DataSet dsSNPattern)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasetsEx(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes, ref dsDepositorPack, ref dsAgency, ref dsSNPattern) ?? num;
	}

	public int UpdateDepositorDatasets(ref DataSet dsDepositor, ref DataSet dsDepositorOrderAttribute, ref DataSet dsDepositorReceiptAttribute, ref DataSet dsDepositorReturnAttribute, ref DataSet dsDepositorStockAttribute, ref DataSet dsDepositorOrderExecute, ref DataSet dsDepositorParamLS, ref DataSet dsDepositorOrderOrdAttribute, ref DataSet dsDepositorReceiptRctAttribute, ref DataSet dsDepositorReturnRctAttribute, ref DataSet dsDepositorFSMAttribute, ref DataSet dsDepositorOrderMasterAttribute, ref DataSet dsDepositorReceiptMasterAttribute, ref DataSet dsDepositorReturnMasterAttribute, ref DataSet dsDepositorSSCCBarcode, ref DataSet dsDepositorBarcodeLayout, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsDepPurchOrderRctAttribute, [Optional][DefaultParameterValue(null)] ref DataSet dsDepPurchOrderMasterAttribute, [Optional][DefaultParameterValue(null)] ref DataSet dsDepContainerAttributes, [Optional][DefaultParameterValue(null)] ref DataSet dsDepositorAttributes)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorDatasets(ref dsDepositor, ref dsDepositorOrderAttribute, ref dsDepositorReceiptAttribute, ref dsDepositorReturnAttribute, ref dsDepositorStockAttribute, ref dsDepositorOrderExecute, ref dsDepositorParamLS, ref dsDepositorOrderOrdAttribute, ref dsDepositorReceiptRctAttribute, ref dsDepositorReturnRctAttribute, ref dsDepositorFSMAttribute, ref dsDepositorOrderMasterAttribute, ref dsDepositorReceiptMasterAttribute, ref dsDepositorReturnMasterAttribute, ref dsDepositorSSCCBarcode, ref dsDepositorBarcodeLayout, frm, ref dsDepPurchOrderRctAttribute, ref dsDepPurchOrderMasterAttribute, ref dsDepContainerAttributes, ref dsDepositorAttributes) ?? num;
	}

	public DataSet OpenDepositorByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorByCode(string code, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorByCode(code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositors(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositors(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchDepositors(ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.SearchDepositors(frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenTaxAuthority(ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenTaxAuthority(args);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateTaxAuthority(ref DataSet ChangedDataset, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateTaxAuthority(ref ChangedDataset, args) ?? num;
	}

	public DataSet OpenDepositorStockAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorStockAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorOrderAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorOrderAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorFSMAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorFSMAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReceiptAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReceiptAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReturnAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReturnAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorOrderOrdAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorOrderOrdAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReceiptRctAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReceiptRctAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReturnRctAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReturnRctAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorPurchOrderRctAttribute(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorPurchOrderRctAttribute(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorOrderMasterAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorOrderMasterAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReceiptMasterAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReceiptMasterAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorReturnMasterAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorReturnMasterAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorPurchOrderMasterAttribute(int DepositorID, ILVisionForm args)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorPurchOrderMasterAttribute(DepositorID, args);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateDepositorOrderAttribute(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorOrderAttribute(ref ds, args) ?? num;
	}

	public void GetDBInfo(ILVisionForm frm, ref string databasename, ref string servername)
	{
		object oArgs = null;
		((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.GetDBInfo(frm, ref databasename, ref servername);
	}

	public DataSet GetDepositorParametersLS(ILVisionForm frm, int depositorID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.GetDepositorParametersLS(frm, depositorID, frm.LogisticSiteID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetDepositorParametersLS(ILVisionForm frm, int[] depositorIDs)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.GetDepositorParametersLS(frm, depositorIDs, frm.LogisticSiteID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateAgencyDatasets(ref DataSet dsAgency, ref DataSet dsAgencyDelivery, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.UpdateAgencyDatasets(ref dsAgency, ref dsAgencyDelivery, frm) ?? num;
	}

	public DataSet OpenAgency(ILVisionForm frm)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgency(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchAgency(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.SearchAgency(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAgencyByID(int AgencyID, ILVisionForm frm)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyByID(AgencyID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAgencyDelivery(ILVisionForm frm, int AgencyID)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyDelivery(frm, AgencyID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAgencyDelivery(ILVisionForm frm, int AgencyID, int LogisticSiteID)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyDelivery(frm, AgencyID, LogisticSiteID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAgencyByCode(string AgencyCode, ILVisionForm frm)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyByCode(AgencyCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAgencyByInactiveLed(int Led, ILVisionForm frm)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyByInactiveLed(Led, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateAgency(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.UpdateAgency(ds, args) ?? num;
	}

	public DataSet OpenAgencyZones(ILVisionForm frm, int AgencyID = 0)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyZones(frm, AgencyID);
		}
		DataSet result = default;
		return result;
	}

	public int GetAgencyID(ILVisionForm frm, string AgencyCode)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.GetAgencyID(frm, AgencyCode) ?? num;
	}

	public int GetAgencyZoneID(ILVisionForm frm, string AgencyZoneCode, int AgencyID)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.GetAgencyZoneID(frm, AgencyZoneCode, AgencyID) ?? num;
	}

	public int UpdateAgencyZones(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.UpdateAgencyZones(ds, frm) ?? num;
	}

	public DataSet OpenAgencyZoneCodes(ILVisionForm frm, int AgencyID = 0)
	{
		object oArgs = null;
		IAgency agency = (IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs);
		if (agency != null)
		{
			return agency.OpenAgencyZoneCodes(frm, AgencyID);
		}
		DataSet result = default;
		return result;
	}

	public void OpenAgencyZoneDatasets(int AgencyZoneID, ref DataSet dsAgencyZone, ref DataSet dsAgencyZoneCodes, ILVisionForm frm)
	{
		object oArgs = null;
		((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.OpenAgencyZoneDatasets(AgencyZoneID, ref dsAgencyZone, ref dsAgencyZoneCodes, frm);
	}

	public int UpdateAgencyZoneDatasets(ref DataSet dsAgencyZone, ref DataSet dsAgencyZoneCodes, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IAgency)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_AGENCY, ref oArgs))?.UpdateAgencyZoneDatasets(ref dsAgencyZone, ref dsAgencyZoneCodes, frm) ?? num;
	}

	public DataSet OpenGeoSector(ILVisionForm frm, string extrafields, string extrafrom, string extrawhere, string extraorderby)
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSector(frm, extrafields, extrafrom, extrawhere, extraorderby);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenGeoSector(ILVisionForm frm, string OrderBy = "")
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSector(frm, OrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenGeoSectorByID(int GeoSectorID, ILVisionForm frm)
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSectorByID(GeoSectorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetGeoSectorIDbyCode(string GeoSectorCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs))?.GetGeoSectorIDbyCode(GeoSectorCode, frm) ?? num;
	}

	public int UpdateGeoSector(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IGeoSector)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs))?.UpdateGeoSector(ds, args) ?? num;
	}

	public DataSet OpenGeoSectorCode(ILVisionForm frm)
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSectorCode(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenGeoSectorCodeByID(int GeoSectorID, ILVisionForm frm)
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSectorCodeByID(GeoSectorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateGeoSectorCode(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IGeoSector)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs))?.UpdateGeoSectorCode(ds, args) ?? num;
	}

	public int UpdateGeoSectorDatasets(ref DataSet dsGeoSector, ref DataSet dsGeoSectorCode, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IGeoSector)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs))?.UpdateGeoSectorDatasets(ref dsGeoSector, ref dsGeoSectorCode, args) ?? num;
	}

	public DataSet OpenGeoSectorGroup(ILVisionForm frm)
	{
		object oArgs = null;
		IGeoSector geoSector = (IGeoSector)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs);
		if (geoSector != null)
		{
			return geoSector.OpenGeoSectorGroup(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateGeoSectorGroup(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IGeoSector)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.DEPOSITOR_GEOSECTOR, ref oArgs))?.UpdateGeoSectorGroup(ds, args) ?? num;
	}

	public DataSet OpenExport(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenExport(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenExportByFormID(int FormID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenExportByFormID(FormID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int OpenExportByFormID(int FormID, string exportCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenExportByFormID(FormID, exportCode, frm) ?? num;
	}

	public bool OpenExportDatasets(int ExportID, ref DataSet dsExport, ref DataSet dsExportItems, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenExportDatasets(ExportID, ref dsExport, ref dsExportItems, frm) ?? flag;
	}

	public bool OpenExportDatasets(int ExportID, ref DataSet dsExport, ref DataSet dsExportItems, ref DataSet dsExportPostExpParam, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenExportDatasets(ExportID, ref dsExport, ref dsExportItems, ref dsExportPostExpParam, frm) ?? flag;
	}

	public int UpdateExportDatasets(ref DataSet dsExport, ref DataSet dsExportItems, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateExportDatasets(ref dsExport, ref dsExportItems, frm) ?? num;
	}

	public int UpdateExportDatasets(ref DataSet dsExport, ref DataSet dsExportItems, ref DataSet dsExportPostExpParam, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateExportDatasets(ref dsExport, ref dsExportItems, ref dsExportPostExpParam, frm) ?? num;
	}

	public DataSet ExportRunSQL(string strSQL, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.ExportRunSQL(strSQL, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ExportRunSQL(string strSQL, DataSet dsCriteria, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.ExportRunSQL(strSQL, dsCriteria, frm);
		}
		DataSet result = default;
		return result;
	}

	public int ExportGetCustomNextRow(ILVisionForm frm, string FieldIDName, int count)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportGetCustomNextRow(frm, FieldIDName, count) ?? num;
	}

	public int ExportUpdateTable(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateTable(ds, frm) ?? num;
	}

	public int ExportUpdateTable(DataSet ds, string PrimaryKey, string tableName, bool assignIDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateTable(ds, PrimaryKey, tableName, assignIDs, frm) ?? num;
	}

	public int ExportUpdateCustomTable(DataSet ds, ILVisionForm frm, IDbConnection con, IDbTransaction trans)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateCustomTable(ds, frm, con, trans) ?? num;
	}

	public int ExportUpdateCustomTable(DataSet ds, string PrimaryKey, ILVisionForm frm, IDbConnection con, IDbTransaction trans)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateCustomTable(ds, PrimaryKey, frm, con, trans) ?? num;
	}

	public int ExportUpdateCustomTable(DataSet ds, string PrimaryKey, DataTable dtSchema, ILVisionForm frm, IDbConnection con, IDbTransaction trans)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateCustomTable(ds, PrimaryKey, dtSchema, frm, con, trans) ?? num;
	}

	public int ExportUpdateTable(DataSet ds, string PrimaryKey, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportUpdateTable(ds, PrimaryKey, frm) ?? num;
	}

	public int ExportExecuteSQL(string strSQL, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ExportExecuteSQL(strSQL, frm) ?? num;
	}

	public IDbConnection ExportOpenConnection(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportOpenConnection(frm);
	}

	public void ExportCommitTransaction(IDbTransaction trans, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		depositor.ExportCommitTransaction(trans, frm);
	}

	public void ExportRollbackTranscaction(IDbTransaction trans, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		depositor.ExportRollbackTranscaction(trans, frm);
	}

	public IDbTransaction ExportOpenTransaction(IDbConnection con, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportOpenTransaction(con, frm);
	}

	public IDbTransaction ExportOpenTransaction(ILVisionForm frm, IDbConnection con)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportOpenTransaction(con);
	}

	public IDbTransaction ExportOpenTransaction(ILVisionForm frm, IDbConnection con, IsolationLevel level)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportOpenTransaction(con, level);
	}

	public int ExportExecuteConnection(ILVisionForm frm, IDbConnection con, string SQL)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportExecuteConnection(frm, con, SQL);
	}

	public DataSet ExportSelectConnection(ILVisionForm frm, IDbConnection con, IDbTransaction trans, string SQL)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportSelectConnection(frm, con, trans, SQL);
	}

	public DataSet ExportSelectConnection(ILVisionForm frm, IDbConnection con, string SQL)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		return depositor.ExportSelectConnection(frm, con, SQL);
	}

	public bool OpenFormReportDatasets(string AssemblyName, ref DataSet dsFormReport, ref DataSet dsFormReportLang, ref DataSet dsFormReportAttributes, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenFormReportDatasets(AssemblyName, ref dsFormReport, ref dsFormReportLang, ref dsFormReportAttributes, frm) ?? flag;
	}

	public bool OpenFormReportDatasets(string AssemblyName, ref DataSet dsFormReport, ref DataSet dsFormReportLang, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenFormReportDatasets(AssemblyName, ref dsFormReport, ref dsFormReportLang, frm) ?? flag;
	}

	public DataSet OpenScheduledJobLog(ILVisionForm frm, int id)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		return scheduleJob.OpenScheduledJobLog(frm, id);
	}

	public DataSet OpenScheduledJob(ILVisionForm frm, int ScheduledJobID)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		return scheduleJob.OpenScheduledJob(frm, ScheduledJobID);
	}

	public DataSet LogEventType(ILVisionForm frm)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		return scheduleJob.LogEventType(frm);
	}

	public DataSet SearchScheduledJobLog(ILVisionForm frm, DataSet Criteria, string Identity, Paging pageInfo, string extraFields, string extraFrom, string extraWhere)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.SearchScheduledJobLog(frm, Criteria, Identity, pageInfo, extraFields, extraFrom, extraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateScheduledJobLog(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.UpdateScheduledJobLog(frm, ref ds) ?? num;
	}

	public DataSet SearchScheduledJob(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.SearchScheduledJob(frm, dsCriteria, Identity);
		}
		DataSet result = default;
		return result;
	}

	public DataSet RepeatPeriodType(ILVisionForm frm)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.RepeatPeriodType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ScheduledJobType(ILVisionForm frm)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.ScheduledJobType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ScheduleType(ILVisionForm frm)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.ScheduleType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet PrecedingJob(ILVisionForm frm, int ScheduledJobID)
	{
		object oArgs = null;
		IScheduleJob scheduleJob = (IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs);
		if (scheduleJob != null)
		{
			return scheduleJob.PrecedingJob(frm, ScheduledJobID);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenScheduledJobDatasets(ILVisionForm frm, int ScheduledJobID, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail)
	{
		object oArgs = null;
		bool flag = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.OpenScheduledJobDatasets(frm, ScheduledJobID, ref dsScheduledJob, ref dsScheduledJobDetail) ?? flag;
	}

	public bool OpenScheduledJobDatasets(ILVisionForm frm, int ScheduledJobID, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail, ref DataSet dsScheduledJobWeekly)
	{
		object oArgs = null;
		bool flag = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.OpenScheduledJobDatasets(frm, ScheduledJobID, ref dsScheduledJob, ref dsScheduledJobDetail, ref dsScheduledJobWeekly) ?? flag;
	}

	public bool OpenScheduledJobDatasets(ILVisionForm frm, int ScheduledJobID, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail, ref DataSet dsScheduledJobWeekly, ref DataSet dsScheduledJobParam, ref DataSet dsScheduledJobData)
	{
		object oArgs = null;
		bool flag = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.OpenScheduledJobDatasets(frm, ScheduledJobID, ref dsScheduledJob, ref dsScheduledJobDetail, ref dsScheduledJobWeekly, ref dsScheduledJobParam, ref dsScheduledJobData) ?? flag;
	}

	public int UpdateScheduledJobDatasets(ILVisionForm frm, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail, ref DataSet dsScheduledJobWeekly, ref DataSet dsScheduledJobParam)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.UpdateScheduledJobDatasets(frm, ref dsScheduledJob, ref dsScheduledJobDetail, ref dsScheduledJobWeekly, ref dsScheduledJobParam) ?? num;
	}

	public int UpdateScheduledJobDatasets(ILVisionForm frm, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail, ref DataSet dsScheduledJobWeekly, ref DataSet dsScheduledJobParam, ref DataSet dsScheduledJobData)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.UpdateScheduledJobDatasets(frm, ref dsScheduledJob, ref dsScheduledJobDetail, ref dsScheduledJobWeekly, ref dsScheduledJobParam, ref dsScheduledJobData) ?? num;
	}

	public int UpdateScheduledJobDatasets(ILVisionForm frm, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.UpdateScheduledJobDatasets(frm, ref dsScheduledJob, ref dsScheduledJobDetail) ?? num;
	}

	public int UpdateScheduledJobDatasets(ILVisionForm frm, ref DataSet dsScheduledJob, ref DataSet dsScheduledJobDetail, ref DataSet dsScheduledJobWeekly)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.UpdateScheduledJobDatasets(frm, ref dsScheduledJob, ref dsScheduledJobDetail, ref dsScheduledJobWeekly) ?? num;
	}

	public int ActivateServiceAndRun(ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IScheduleJob)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SCHEDULEJOB, ref oArgs))?.ActivateServiceAndRun(frm) ?? num;
	}

	public DataSet OpenDepositorBarcodeLayoutInfo(int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorBarcodeLayoutInfo(depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorContainerAttribute(int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorContainerAttribute(depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenABCClassification(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenABCClassification(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateABCClassification(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateABCClassification(frm, ref ds) ?? num;
	}

	public DataSet SearchABCClassification(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = null, string ExtraFrom = null, string ExtraWhere = null)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.SearchABCClassification(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public void OpenABCClassificationDatasets(ILVisionForm frm, int id, ref DataSet dsABCClassification, ref DataSet dsABCClass, ref DataSet dsABCMeasure)
	{
		object oArgs = null;
		((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenABCClassificationDatasets(frm, id, ref dsABCClassification, ref dsABCClass, ref dsABCMeasure);
	}

	public int UpdateABCClassificationDatasets(ILVisionForm frm, ref DataSet dsABCClassification, ref DataSet dsABCClass, ref DataSet dsABCMeasure)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateABCClassificationDatasets(frm, ref dsABCClassification, ref dsABCClass, ref dsABCMeasure) ?? num;
	}

	public DataSet OpenABCRawData(ILVisionForm frm, int ProductID, int LogisticSiteID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenABCRawData(frm, ProductID, LogisticSiteID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateABCRawData(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateABCRawData(frm, ref ds) ?? num;
	}

	public DataSet SearchABCRawData(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = null, string ExtraFrom = null, string ExtraWhere = null)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.SearchABCRawData(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateABCChangeLog(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateABCChangeLog(frm, ref ds) ?? num;
	}

	public DataSet SearchABCChangeLog(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = null, string ExtraFrom = null, string ExtraWhere = null)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.SearchABCChangeLog(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenABCClass(ILVisionForm frm, int ABCClassificationID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenABCClass(frm, ABCClassificationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenABCMeasure(ILVisionForm frm, int ABCClassificationID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenABCMeasure(frm, ABCClassificationID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenABCResult(ILVisionForm frm, string strProductIDs, int ABCClassificationID, bool bABCMeasureValues = true)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenABCResult(frm, strProductIDs, ABCClassificationID, bABCMeasureValues);
		}
		DataSet result = default;
		return result;
	}

	public bool ABCExecution(ILVisionForm frm, string strProductIDs, int ABCClassificationID, bool bCalcABCMeasureValues, int iABCCalcAndClassify, int iABCClassify, [Optional][DefaultParameterValue(null)] ref DataSet dsABCResult)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.ABCExecution(frm, strProductIDs, ABCClassificationID, bCalcABCMeasureValues, iABCCalcAndClassify, iABCClassify, ref dsABCResult) ?? flag;
	}

	public int UpdateABCResult(ILVisionForm frm, string strProductIDs, int ABCClassificationID, ref DataSet dsABCResult)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateABCResult(frm, strProductIDs, ABCClassificationID, ref dsABCResult) ?? num;
	}

	public bool IsDepositorAttributeUsed(ILVisionForm frm, int attributeID, string value = null)
	{
		object oArgs = null;
		bool flag = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.IsDepositorAttributeUsed(frm, attributeID, value) ?? flag;
	}

	public DataSet OpenDepositorAttributesValues(ILVisionForm frm, int DepositorID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributesValues(frm, DepositorID);
		}
		DataSet result = default;
		return result;
	}

	public object OpenDepositorAttributeValueByID(ILVisionForm frm, int DepositorID, int AttributeID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributeValueByID(frm, DepositorID, AttributeID);
		}
		object result = default;
		return result;
	}

	public object OpenDepositorAttributeValueByCode(ILVisionForm frm, int DepositorID, string AttributeCode)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributeValueByCode(frm, DepositorID, AttributeCode);
		}
		object result = default;
		return result;
	}

	public DataSet OpenDepositorAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorAttributes(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributes(frm, ID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorAttributeList(ILVisionForm frm, int AttributeID)
	{
		object oArgs = null;
		IDepositor depositor = (IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs);
		if (depositor != null)
		{
			return depositor.OpenDepositorAttributeList(frm, AttributeID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateDepositorAttributes(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorAttributes(ref ds, frm) ?? num;
	}

	public void OpenDepositorAttributesDatasets(int AttributeID, ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.OpenDepositorAttributesDatasets(AttributeID, ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public int UpdateDepositorAttributesDatasets(ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR, ref oArgs))?.UpdateDepositorAttributesDatasets(ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm) ?? num;
	}
}
