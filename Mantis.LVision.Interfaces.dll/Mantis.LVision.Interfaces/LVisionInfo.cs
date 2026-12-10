using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class LVisionInfo
{
	public class InfoLogTables
	{
		public DataSet log { get; set; }

		public DataSet logstock { get; set; }

		public DataSet logstockpacktype { get; set; }

		public DataSet logstockcontainer { get; set; }

		public DataSet logstockattributes { get; set; }

		public void Init()
		{
			if (log == null)
			{
				log = new DataSet();
			}
			if (logstock == null)
			{
				logstock = new DataSet();
			}
			if (logstockpacktype == null)
			{
				logstockpacktype = new DataSet();
			}
			if (logstockcontainer == null)
			{
				logstockcontainer = new DataSet();
			}
			if (logstockattributes == null)
			{
				logstockattributes = new DataSet();
			}
		}

		public bool IsEmpty()
		{
			if ((log == null || log.Tables.Count == 0) && (logstock == null || logstock.Tables.Count == 0) && (logstockpacktype == null || logstockpacktype.Tables.Count == 0) && (logstockcontainer == null || logstockcontainer.Tables.Count == 0) && (logstockattributes == null || logstockattributes.Tables.Count == 0))
			{
				return true;
			}
			return false;
		}
	}

	private DBVersion _Version;

	private List<DateAttributesType> _DateAttributes;

	public string[] Tables;

	public string[] DefaultTables;

	public string Program;

	private string _Job;

	private string _LastJob;

	public AffectedTablesType AffectedTables;

	public UpdatedTablesType UpdatedTables;

	public DeletedTablesType DeletedTables;

	public InsertedTablesType InsertedTables;

	public AfterCommitEventHandler OnAfterCommit;

	public BeforeCommitEventHandler OnBeforeCommit;

	public AffectedTableEventHandler OnAffectedTable;

	public object CustomData;

	public int CommitCounter;

	public CountInfo CountInfo;

	public ConnectionState State;

	public TraceInfoListType TraceInfo { get; set; }

	public LVisionStatistics Stats { get; set; }

	public bool Repack { get; set; }

	public string DBChangesVersion { get; set; }

	public int DBChangesBuild { get; set; }

	public int DBChangesRevision { get; set; }

	public EventManagerAddOn EventManager { get; set; }

	public WasteManagementInfo WasteManagement { get; set; }

	public List<WasteManagementStockResult> Waste { get; set; }

	public CancellationTokenSource CancellationToken { get; set; }

	public IDbCommand Command { get; set; }

	public bool ShowSQL { get; set; }

	public SQLExecutedEventHandler SQLExecuted { get; set; }

	public DBVersion Version => _Version;

	public List<DateAttributesType> DateAttributes
	{
		get
		{
			return _DateAttributes;
		}
		set
		{
			_DateAttributes = value;
		}
	}

	public bool IsMultipleCalendar
	{
		get
		{
			string name = CultureInfo.CurrentCulture.Name;
			return name.Equals("th-TH", StringComparison.InvariantCultureIgnoreCase) || name.Equals("fa-IR", StringComparison.InvariantCultureIgnoreCase) || name.Equals("ar-SA", StringComparison.InvariantCultureIgnoreCase);
		}
	}

	public InfoLogTables LogDatasets { get; set; }

	public string GetJob => _Job;

	public string GetLastJob => _LastJob;

	public ItemsTableAffectedType ItemsTableAffected { get; }

	public TraceInformation Trace { get; }

	public event AfterCommitEventHandler AfterSingleCommit;

	public event BeforeCommitEventHandler BeforeSingleCommit;

	[DebuggerStepThrough]
	public void Clear()
	{
		AffectedTables = new AffectedTablesType();
		UpdatedTables = new UpdatedTablesType();
		InsertedTables = new InsertedTablesType();
		DeletedTables = new DeletedTablesType();
		ItemsTableAffected.Clear();
	}

	public LVisionInfo Copy()
	{
		LVisionInfo lVisionInfo = new LVisionInfo();
		if (Tables != null)
		{
			Array.Resize(ref lVisionInfo.Tables, Tables.Length);
			Array.Copy(Tables, lVisionInfo.Tables, Tables.Length);
		}
		if (DefaultTables != null)
		{
			Array.Resize(ref lVisionInfo.DefaultTables, DefaultTables.Length);
			Array.Copy(DefaultTables, lVisionInfo.DefaultTables, DefaultTables.Length);
		}
		if (TraceInfo != null)
		{
			if (lVisionInfo.TraceInfo != null && lVisionInfo.TraceInfo.Count == TraceInfo.Count)
			{
				lVisionInfo.TraceInfo.Clear();
				lVisionInfo.TraceInfo.AddRange(TraceInfo);
			}
			else
			{
				TraceInfoType[] array = null;
				Array.Resize(ref array, TraceInfo.Count);
				Array.Copy(TraceInfo.ToArray(), array, TraceInfo.Count);
				lVisionInfo.TraceInfo = new TraceInfoListType();
				lVisionInfo.TraceInfo.AddRange(array);
			}
		}
		lVisionInfo.DateAttributes = DateAttributes;
		lVisionInfo.Version.Major = Version.Major;
		lVisionInfo.Version.Minor = Version.Minor;
		lVisionInfo.Version.Revision = Version.Revision;
		lVisionInfo.Waste = Waste;
		lVisionInfo.WasteManagement = WasteManagement;
		lVisionInfo.EventManager = EventManager;
		lVisionInfo.CancellationToken = CancellationToken;
		lVisionInfo.State = State;
		lVisionInfo.OnAffectedTable = OnAffectedTable;
		lVisionInfo.OnAfterCommit = OnAfterCommit;
		lVisionInfo.OnBeforeCommit = OnBeforeCommit;
		lVisionInfo.Program = Program;
		lVisionInfo.Stats = Stats;
		lVisionInfo.DBChangesBuild = DBChangesBuild;
		lVisionInfo.DBChangesRevision = DBChangesRevision;
		lVisionInfo.DBChangesVersion = DBChangesVersion;
		lVisionInfo.ShowSQL = ShowSQL;
		lVisionInfo.SQLExecuted = SQLExecuted;
		return lVisionInfo;
	}

	[DebuggerStepThrough]
	public bool IsEnable()
	{
		return OnAfterCommit != null || OnAffectedTable != null || OnBeforeCommit != null;
	}

	[DebuggerStepThrough]
	public LVisionInfo()
	{
		TraceInfo = new TraceInfoListType
		{
			new TraceInfoType
			{
				Key = "LV_Receipt",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_ReceiptHEventLog \r\n                    (Rem_EventDate, \r\n                    Rem_EventTypeID,\r\n                    Rem_ReceiptID,\r\n                    Rem_FieldName,\r\n                    Rem_OriginalValue,\r\n                    Rem_NewValue,\r\n                    Rem_UserID,\r\n                    Rem_SessionID, \r\n                    Rem_DomainID) \r\n                    values\r\n                    ($[SERVERDATE], \r\n                    3,\r\n                    <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                    NULL,\r\n                    NULL,\r\n                    NULL,\r\n                    <PARAM_NUM>$[userid]</PARAM>,\r\n                    <PARAM_NUM>$[sessionid]</PARAM>,\r\n                    <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_ReceiptHEventLog \r\n                    (Rem_EventDate, \r\n                    Rem_EventTypeID,\r\n                    Rem_ReceiptID,\r\n                    Rem_FieldName,\r\n                    Rem_OriginalValue,\r\n                    Rem_NewValue,\r\n                    Rem_UserID,\r\n                    Rem_SessionID, \r\n                    Rem_DomainID) \r\n                    values\r\n                    ($[SERVERDATE], \r\n                    1,\r\n                    <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                    '$[FIELDNAME]',\r\n                    NULL,\r\n                    $[FINALVALUE],\r\n                    <PARAM_NUM>$[userid]</PARAM>,\r\n                    <PARAM_NUM>$[sessionid]</PARAM>,\r\n                    <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_ReceiptHEventLog \r\n                    (Rem_EventDate, \r\n                    Rem_EventTypeID,\r\n                    Rem_ReceiptID,\r\n                    Rem_FieldName,\r\n                    Rem_OriginalValue,\r\n                    Rem_NewValue,\r\n                    Rem_UserID,\r\n                    Rem_SessionID, \r\n                    Rem_DomainID) \r\n                    values\r\n                    ($[SERVERDATE], \r\n                    2,\r\n                    <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                    '$[FIELDNAME]',\r\n                    $[ORIGINALVALUE],\r\n                    $[FINALVALUE],\r\n                    <PARAM_NUM>$[userid]</PARAM>,\r\n                    <PARAM_NUM>$[sessionid]</PARAM>,\r\n                    <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "rct_ID",
					InsertFields = new string[1] { "rct_ProgressID" },
					UpdateFields = new string[5] { "rct_ProgressID", "rct_TypeID", "rct_DepositorID", "rct_LogisticSiteID", "rct_ExpectedDate" },
					DomainField = "rct_DomainID",
					IsMaster = true
				}
			},
			new TraceInfoType
			{
				Key = "LV_ReceiptItem",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_ReceiptDEventLog \r\n                        (Rem_EventDate, \r\n                        Rem_EventTypeID,\r\n                        Rem_ReceiptID,\r\n                        Rem_ReceiptItemID,\r\n                        Rem_FieldName,\r\n                        Rem_OriginalValue,\r\n                        Rem_NewValue,\r\n                        Rem_UserID,\r\n                        Rem_SessionID, \r\n                        Rem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_ReceiptDEventLog \r\n                        (Rem_EventDate, \r\n                        Rem_EventTypeID,\r\n                        Rem_ReceiptID,\r\n                        Rem_ReceiptItemID,\r\n                        Rem_FieldName,\r\n                        Rem_OriginalValue,\r\n                        Rem_NewValue,\r\n                        Rem_UserID,\r\n                        Rem_SessionID, \r\n                        Rem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_ReceiptDEventLog \r\n                        (Rem_EventDate, \r\n                        Rem_EventTypeID,\r\n                        Rem_ReceiptID,\r\n                        Rem_ReceiptItemID,\r\n                        Rem_FieldName,\r\n                        Rem_OriginalValue,\r\n                        Rem_NewValue,\r\n                        Rem_UserID,\r\n                        Rem_SessionID, \r\n                        Rem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "rci_ID",
					UpdateFields = new string[3] { "rci_ProductID", "rci_InputItemUnitID", "rci_ExpQuantity" },
					InsertFields = new string[3] { "rci_ProductID", "rci_InputItemUnitID", "rci_ExpQuantity" },
					DomainField = "rci_DomainID",
					ForeignKey = "rci_ReceiptID",
					IsMaster = false
				}
			},
			new TraceInfoType
			{
				Key = "LV_Return",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_ReturnHEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_ReturnHEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_ReturnHEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "ret_ID",
					InsertFields = new string[1] { "ret_ProgressID" },
					UpdateFields = new string[5] { "ret_ProgressID", "ret_ReturnReasonID", "ret_DepositorID", "ret_LogisticSiteID", "ret_OrderID" },
					DomainField = "ret_DomainID",
					IsMaster = true
				}
			},
			new TraceInfoType
			{
				Key = "LV_ReturnItem",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_ReturnDEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_ReturnItemID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_ReturnDEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_ReturnItemID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_ReturnDEventLog \r\n                        (Rtm_EventDate, \r\n                        Rtm_EventTypeID,\r\n                        Rtm_ReturnID,\r\n                        Rtm_ReturnItemID,\r\n                        Rtm_FieldName,\r\n                        Rtm_OriginalValue,\r\n                        Rtm_NewValue,\r\n                        Rtm_UserID,\r\n                        Rtm_SessionID, \r\n                        Rtm_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "rei_ID",
					UpdateFields = new string[3] { "rei_ProductID", "rei_ItemUnitID", "rei_Quantity" },
					InsertFields = new string[3] { "rei_ProductID", "rei_ItemUnitID", "rei_Quantity" },
					DomainField = "rei_DomainID",
					ForeignKey = "rei_ReturnID",
					IsMaster = false
				}
			},
			new TraceInfoType
			{
				Key = "LV_Order",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_OrderHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_OrderHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_OrderHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "ord_ID",
					InsertFields = new string[1] { "ord_StatusID" },
					UpdateFields = new string[5] { "ord_StatusID", "ord_TypeID", "ord_DepositorID", "ord_LogisticSiteID", "ord_ExpShipDate" },
					DomainField = "ord_DomainID",
					IsMaster = true
				}
			},
			new TraceInfoType
			{
				Key = "LV_OrderItem",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_OrderDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_OrderDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_OrderDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "ori_ID",
					UpdateFields = new string[3] { "ori_ProductID", "ori_SUItemUnitID", "ori_QuantitySU" },
					InsertFields = new string[3] { "ori_ProductID", "ori_SUItemUnitID", "ori_QuantitySU" },
					DomainField = "ori_DomainID",
					ForeignKey = "ori_OrderID",
					IsMaster = false
				}
			},
			new TraceInfoType
			{
				Key = "LV_OrderShipment",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_OrderShipHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_OrderShipHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_OrderShipHEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "ost_ID",
					ForeignKey = "ost_OrderID",
					InsertFields = new string[1] { "ost_StatusID" },
					UpdateFields = new string[3] { "ost_StatusID", "ost_GroupID", "ost_DispatchMethodID" },
					DomainField = "ost_DomainID",
					IsMaster = true
				}
			},
			new TraceInfoType
			{
				Key = "LV_OrderShipItem",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_OrderShipDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_OrderShipItemID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[osi_OrderItemID]</PARAM>,\r\n                        NULL,\r\n                        NULL,\r\n                        NULL,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_OrderShipDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_OrderShipItemID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[osi_OrderItemID]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        NULL,\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					UpdateCommand = "INSERT INTO RTD_OrderShipDEventLog \r\n                        (Oem_EventDate, \r\n                        Oem_EventTypeID,\r\n                        Oem_OrderShipmentID,\r\n                        Oem_OrderShipItemID,\r\n                        Oem_OrderItemID,\r\n                        Oem_FieldName,\r\n                        Oem_OriginalValue,\r\n                        Oem_NewValue,\r\n                        Oem_UserID,\r\n                        Oem_SessionID, \r\n                        Oem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        2,\r\n                        <PARAM_NUM>$[ForeignKey]</PARAM>,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[osi_OrderItemID]</PARAM>,\r\n                        '$[FIELDNAME]',\r\n                        $[ORIGINALVALUE],\r\n                        $[FINALVALUE],\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "osi_ID",
					UpdateFields = new string[3] { "osi_QuantitySU", "osi_StatusID", "osi_OrderShipmentID" },
					InsertFields = new string[3] { "osi_QuantitySU", "osi_StatusID", "osi_OrderShipmentID" },
					DomainField = "osi_DomainID",
					ForeignKey = "osi_OrderShipmentID",
					IsMaster = false
				}
			},
			new TraceInfoType
			{
				Key = "LV_TaskList",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_TaskLEventLog \r\n                        (tem_EventDate, \r\n                        tem_EventTypeID,\r\n                        tem_TaskListID,\r\n                        tem_UserID,\r\n                        tem_SessionID, \r\n                        tem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_TaskLEventLog \r\n                        (tem_EventDate, \r\n                        tem_EventTypeID,\r\n                        tem_TaskListID,\r\n                        tem_UserID,\r\n                        tem_SessionID, \r\n                        tem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "tkl_ID",
					InsertFields = new string[1] { "tkl_ID" },
					DomainField = "tkl_DomainID"
				}
			},
			new TraceInfoType
			{
				Key = "LV_Task",
				Commands = new TraceDataTable
				{
					DeleteCommand = "INSERT INTO RTD_TaskEventLog \r\n                        (tem_EventDate, \r\n                        tem_EventTypeID,\r\n                        tem_TaskID,\r\n                        tem_UserID,\r\n                        tem_SessionID, \r\n                        tem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        3,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					InsertCommand = "INSERT INTO RTD_TaskEventLog \r\n                        (tem_EventDate, \r\n                        tem_EventTypeID,\r\n                        tem_TaskID,\r\n                        tem_UserID,\r\n                        tem_SessionID, \r\n                        tem_DomainID) \r\n                        values\r\n                        ($[SERVERDATE], \r\n                        1,\r\n                        <PARAM_NUM>$[PrimaryKey]</PARAM>,\r\n                        <PARAM_NUM>$[userid]</PARAM>,\r\n                        <PARAM_NUM>$[sessionid]</PARAM>,\r\n                        <PARAM_NUM>$[DomainField]</PARAM>)",
					PrimaryKey = "tsk_ID",
					InsertFields = new string[1] { "tsk_ID" },
					DomainField = "tsk_DomainID"
				}
			}
		};
		Stats = new LVisionStatistics();
		_Version = new DBVersion();
		_DateAttributes = new List<DateAttributesType>();
		ItemsTableAffected = new ItemsTableAffectedType();
		State = new ConnectionState();
		Trace = new TraceInformation();
	}

	public void StartJob()
	{
		_Job = Guid.NewGuid().ToString();
	}

	public void StartJob(string identity)
	{
		_Job = identity;
	}

	public void ClearLastJob()
	{
		_LastJob = string.Empty;
	}

	public void ClearJob()
	{
		try
		{
			if (Operators.CompareString(_Job, string.Empty, TextCompare: false) != 0)
			{
				_LastJob = _Job;
				_Job = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void OnBeforeSingleCommit(object sender, BeforeCommitEventArgs e)
	{
		BeforeSingleCommit?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnAfterSingleCommit(object sender, AfterCommitEventArgs e)
	{
		AfterSingleCommit?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}
}
