using System;
using System.Data;
using System.Text;
using System.Xml.Serialization;

namespace Mantis.LVision.Interfaces;

public class Reports
{
	public class PrintInfoEventArgs
	{
		public int Pages;

		public bool Cancel;
	}

	public delegate void PrintInfoEventHandler(object sender, PrintInfoEventArgs e);

	public class RFPrint : MarshalByRefObject
	{
		public StringBuilder Errors;

		public bool Validated { get; set; }

		public event PrintInfoEventHandler PrintInfo;

		public RFPrint()
		{
			Errors = new StringBuilder();
		}

		public virtual bool Print(object repParam)
		{
			return false;
		}
	}

	[Serializable]
	public class ReportInfoParameters
	{
		public ILVisionForm frm;

		public int[] SelectedItemIDs;

		public DataSet ReportDataSource;

		public ReportInfo ReportDocument;
	}

	[Serializable]
	public class ReportInfoParameters2
	{
		public string ConnectionString;

		public int[] SelectedItemIDs;

		public DataSet ReportDataSource;

		public ReportInfo ReportDocument;

		public string[] ExecuteSuccessSQL;

		public string[] ExecuteFailedSQL;

		public int DataBaseType { get; set; }

		public int EmployeeID { get; set; }

		public int LogisticSiteID { get; set; }

		public int LogisticUnitID { get; set; }

		public int SessionID { get; set; }

		public int UserID { get; set; }

		public string UserName { get; set; }

		public int LanguageID { get; set; }

		public int[] DepositorAccess { get; set; }

		public int[] LogisticSiteAccess { get; set; }

		public string ExecutablePath { get; set; }

		public string DatasetPath { get; set; }
	}

	public delegate object SelectReportInfoHandler(object frm, int ReportType, object ConstructParam, DataSet dsReportSource);

	[Serializable]
	[XmlRoot("ReportInfoAttributes", Namespace = "", IsNullable = false)]
	public class ReportInfoAttributes
	{
		public string TableName;

		public bool bSetInSubReport;

		public string AttributeField;

		public string textATTR;

		public string labelATTR;

		public string SubReportName;

		public string[] CustomAttributesNames;

		[XmlIgnore]
		public Type[] CustomAttributesTypes;

		public ReportInfoAttributes()
		{
			bSetInSubReport = false;
			AttributeField = "ATTR";
			textATTR = "txtATTR";
			labelATTR = "lblATTR";
			SubReportName = null;
		}

		public ReportInfoAttributes(string _tableName, bool _SetInSubReport = false, string _AttributeField = "ATTR", string _textATTR = "txtATTR", string _labelATTR = "lblATTR", string _SubReportName = null)
		{
			bSetInSubReport = false;
			AttributeField = "ATTR";
			textATTR = "txtATTR";
			labelATTR = "lblATTR";
			SubReportName = null;
			TableName = _tableName;
			AttributeField = _AttributeField;
			textATTR = _textATTR;
			labelATTR = _labelATTR;
			SubReportName = _SubReportName;
			bSetInSubReport = _SetInSubReport;
		}
	}

	[Serializable]
	[XmlRoot("ReportInfo", Namespace = "", IsNullable = false)]
	public struct ReportInfo
	{
		public string ReportName;

		public string ReportMessage;

		public int ReportType;

		public string AssemblyName;

		public string TypeName;

		public string NotFoundError;

		[XmlIgnore]
		public object ConstructParam;

		public bool IsDefault;

		public bool PrintToPrinter;

		public int PrinterTypeID;

		public string PrintType;

		public int PrinterID;

		public string PrinterTypeIDSQL;

		public string PrintTypeSQL;

		public string PrinterIDSQL;

		public bool ExportToPDF;

		public bool ExportToPDFLocked;

		public string ExportFileName;

		public int StartPageNumber;

		public int TotalPageCount;

		public bool GetTotalPageCount;

		[XmlIgnore]
		public SelectReportInfoHandler SelectHandler;

		[XmlElement("Attributes")]
		public ReportInfoAttributes[] Attributes;

		[XmlElement("ProductAttributes")]
		public ReportInfoAttributes[] ProductAttributes;

		[XmlElement("CustomAttributesInfo")]
		public ReportInfoAttributes[] CustomAttributesInfo;

		public int Copies;

		public string CopiesSQL;
	}

	public delegate object Win32SelectReportInfoHandler(object frm, int ReportType, object ConstructParam, DataSet dsReportSource);

	[XmlRoot("ReportInfoAttributes", Namespace = "", IsNullable = false)]
	public class Win32ReportInfoAttributes
	{
		public string TableName;

		public bool bSetInSubReport;

		public string AttributeField;

		public string textATTR;

		public string labelATTR;

		public string SubReportName;

		public string[] CustomAttributesNames;

		public Type[] CustomAttributesTypes;

		public Win32ReportInfoAttributes()
		{
			bSetInSubReport = false;
			AttributeField = "ATTR";
			textATTR = "txtATTR";
			labelATTR = "lblATTR";
			SubReportName = null;
		}

		public Win32ReportInfoAttributes(string _tableName, bool _SetInSubReport = false, string _AttributeField = "ATTR", string _textATTR = "txtATTR", string _labelATTR = "lblATTR", string _SubReportName = null)
		{
			bSetInSubReport = false;
			AttributeField = "ATTR";
			textATTR = "txtATTR";
			labelATTR = "lblATTR";
			SubReportName = null;
			TableName = _tableName;
			AttributeField = _AttributeField;
			textATTR = _textATTR;
			labelATTR = _labelATTR;
			SubReportName = _SubReportName;
			bSetInSubReport = _SetInSubReport;
		}
	}

	[XmlRoot("ReportInfo", Namespace = "", IsNullable = false)]
	public struct Win32ReportInfo
	{
		public string ReportName;

		public string ReportMessage;

		public int ReportType;

		public string AssemblyName;

		public string TypeName;

		public object ConstructParam;

		public bool IsDefault;

		public bool PrintToPrinter;

		public int PrinterTypeID;

		public string PrintType;

		public int PrinterID;

		public bool ExportToPDF;

		public bool ExportToPDFLocked;

		public string ExportFileName;

		public int StartPageNumber;

		public int TotalPageCount;

		public bool GetTotalPageCount;

		[XmlIgnore]
		public Win32SelectReportInfoHandler SelectHandler;

		public Win32ReportInfoAttributes[] Attributes;

		public Win32ReportInfoAttributes[] ProductAttributes;

		public Win32ReportInfoAttributes[] CustomAttributesInfo;

		public int ID;
	}
}
