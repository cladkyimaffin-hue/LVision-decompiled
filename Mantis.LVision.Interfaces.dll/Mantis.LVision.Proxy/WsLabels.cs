using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Serialization;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLabels
{
	[XmlRoot("SQLLabel", Namespace = "", IsNullable = false)]
	public class LabelSQL : List<LabelSQLParameters>
	{
	}

	public class LabelSQLParameters
	{
		[XmlElement]
		public string Name { get; set; }

		[XmlElement]
		public string Label { get; set; }

		[XmlElement]
		public string LabelShort { get; set; }

		[XmlElement]
		public string NullValue { get; set; }

		[XmlElement]
		public string List { get; set; }

		[XmlElement]
		public string Validation { get; set; }

		[XmlElement]
		public bool PerRecord { get; set; }

		[XmlElement]
		public string Required { get; set; }

		[XmlElement]
		public string DefaultValue { get; set; }

		[XmlElement]
		public bool ReadOnly { get; set; }

		[XmlElement]
		public string RequiredFinal { get; set; }

		[XmlElement]
		public string DefaultValueFinal { get; set; }

		[XmlIgnore]
		public string ToReplace { get; set; }

		[XmlIgnore]
		public string Value { get; set; }

		[XmlIgnore]
		public DataSet ListValues { get; set; }
	}

	public class LabelCustomInfo
	{
		public string ToReplace { get; set; }

		public string Text { get; set; }

		public DataSet Values { get; set; }

		public bool PerLabel { get; set; }

		public string Value { get; set; }

		public LabelCustomInfo(string text, DataSet ds, bool perlabel, string toreplace)
		{
			Text = text;
			Values = ds;
			PerLabel = perlabel;
			ToReplace = toreplace;
		}
	}

	public class LVisionReportsResult
	{
		public byte[] Content { get; set; }

		public string Extension { get; set; }
	}

	public class ReplaceDataAndPrintArgs
	{
		public Func<List<LabelCustomInfo>, bool> UI { get; set; }

		public Dictionary<string, string> LabelContent { get; set; }

		public Dictionary<string, string> LabelSelect { get; set; }

		public List<LVisionReportsResult> Output { get; set; }

		public bool ResultToFile { get; set; }
	}

	public DataSet OpenPrinterType(ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenPrinterType(frm);
	}

	public int UpdatePrinterType(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.UpdatePrinterType(ref ds, frm);
	}

	public DataSet OpenLabelType(ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenLabelType(frm);
	}

	public DataSet SearchPrintLabel(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.SearchPrintLabel(dsCriteria, Identity, frm);
	}

	public DataSet OpenPrintLabels(ILVisionForm frm, string LabelTypeCode = null)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenPrintLabels(frm, LabelTypeCode);
	}

	public DataSet OpenPrintLabelByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenPrintLabelByID(ID, frm);
	}

	public int UpdatePrintLabel(DataSet dsData, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.UpdatePrintLabel(dsData, frm);
	}

	public bool OpenPrintLabelDatasets(int ID, ref DataSet dsPrintLabel, ref DataSet dsPrintLabelImage, ref DataSet dsCustomLabel, ref DataSet dsCustomLabelForm, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenPrintLabelDatasets(ID, ref dsPrintLabel, ref dsPrintLabelImage, ref dsCustomLabel, ref dsCustomLabelForm, frm);
	}

	public DataSet OpenCustomLabelForm(int FormID, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenCustomLabelForm(FormID, frm);
	}

	public int UpdatePrintLabelDataset(ref DataSet dsPrintLabel, ref DataSet dsPrintLabelImage, ref DataSet dsCustomLabel, ref DataSet dsCustomLabelForm, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.UpdatePrintLabelDataset(ref dsPrintLabel, ref dsPrintLabelImage, ref dsCustomLabel, ref dsCustomLabelForm, frm);
	}

	public DataSet GetCustomLabelInfo(int labelID, string labelCode, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetCustomLabelInfo(labelID, labelCode, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelSKUInfo(int productID, int depositorID, int unitID, int labelTypeID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelSKUInfo(productID, depositorID, unitID, labelTypeID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelLocationInfo(int productID, int depositorID, int labelTypeID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelLocationInfo(productID, depositorID, labelTypeID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelStockInfo(int StockPackTypeID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelStockInfo(StockPackTypeID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelExpStockInfo(int StockPackTypeID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelExpStockInfo(StockPackTypeID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelContainerInfo(int containerID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelContainerInfo(containerID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet GetPrintLabelExpContainerInfo(int containerID, ref DataSet dsReturnPrinter, ref DataSet dsReturnLanguage, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetPrintLabelExpContainerInfo(containerID, ref dsReturnPrinter, ref dsReturnLanguage, frm);
	}

	public DataSet SearchProductLabels(DataSet dsCriteria, int DepositorID, ref string[] AttrColumns, int StockPackTypeID, int ExpStockPackTypeID, int ReceiptID, bool ItemCodesOnly, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere, int OrderID)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.SearchProductLabels(dsCriteria, DepositorID, ref AttrColumns, StockPackTypeID, ExpStockPackTypeID, ReceiptID, ItemCodesOnly, frm, ExtraFrom, ExtraFields, ExtraWhere, OrderID);
	}

	public DataSet SearchProductLabels(DataSet dsCriteria, int DepositorID, ref string[] AttrColumns, int StockPackTypeID, int ExpStockPackTypeID, int ReceiptID, bool ItemCodesOnly, ILVisionForm frm, string ExtraFrom, string ExtraFields, string ExtraWhere)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.SearchProductLabels(dsCriteria, DepositorID, ref AttrColumns, StockPackTypeID, ExpStockPackTypeID, ReceiptID, ItemCodesOnly, frm, ExtraFrom, ExtraFields, ExtraWhere);
	}

	public DataSet SearchProductLabels(int[] DepositorID, int[] StockPackTypeID, int[] ExpStockPackTypeID, int[] ProductID, ref string[] AttrColumns, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.SearchProductLabels(DepositorID, StockPackTypeID, ExpStockPackTypeID, ProductID, ref AttrColumns, frm);
	}

	public DataSet OpenPrinterTypeClass(ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenPrinterTypeClass(frm);
	}

	public int WritePrintLabelLog(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.WritePrintLabelLog(ds, frm);
	}

	public DataSet OpenLocationPrinter(ILVisionForm frm, string LabelTypeCode, int LocationID)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenLocationPrinter(frm, LabelTypeCode, LocationID);
	}

	public string GetLocationPrinter(ILVisionForm frm, string LabelTypeCode, int LocationID, ref int defaultLabelID)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetLocationPrinter(frm, LabelTypeCode, LocationID, ref defaultLabelID);
	}

	public string GetLocationPrinter(ILVisionForm frm, string LabelTypeCode, int LocationID)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.GetLocationPrinter(frm, LabelTypeCode, LocationID);
	}

	public DataSet OpenLabelType(ILVisionForm frm, bool bRFOnly)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenLabelType(frm, bRFOnly);
	}

	public DataSet OpenLocationPrinter(ILVisionForm frm)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.OpenLocationPrinter(frm);
	}

	public int UpdateLocationPrinter(ILVisionForm frm, DataSet ds)
	{
		object oArgs = null;
		ILabels labels = (ILabels)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LABELS, ref oArgs);
		return labels.UpdateLocationPrinter(frm, ds);
	}
}
