using System.Data;
using System.IO;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsLinks
{
	public DataSet SearchImpModRights(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchImpModRights(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLink(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLink(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLinkRecord(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLinkRecord(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogFile(DataSet dsCriteria, string Identity, ILVisionForm frm, Paging pageInfo)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLogFile(dsCriteria, Identity, frm, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogDetail(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLogDetail(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogFile(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLogFile(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchLogRecord(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.SearchLogRecord(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public int OpenImpModRights(int ImpModRightsID, ref DataSet dsRecord, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenImpModRights(ImpModRightsID, ref dsRecord, frm) ?? num;
	}

	public int OpenCodeDataTable(string strSQL, string tblName, ref DataTable CodeDataTable, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenCodeDataTable(strSQL, tblName, ref CodeDataTable, frm) ?? num;
	}

	public int OpenLink(int LinkID, ref DataSet[] dsLink, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLink(LinkID, ref dsLink, frm) ?? num;
	}

	public int OpenIntItems(int LinkRecordID, ref DataSet dsInt, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenIntItems(LinkRecordID, ref dsInt, frm) ?? num;
	}

	public int OpenLinkRecords(int LinkRecordID, ref DataSet dsLinkRecord, ref DataSet dsExt, ref DataSet dsInt, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLinkRecords(LinkRecordID, ref dsLinkRecord, ref dsExt, ref dsInt, frm) ?? num;
	}

	public int OpenLinkRecordsDisplay(int LinkRecordID, ref DataSet dsLinkRecord, ref DataSet dsExt, ref DataSet dsInt, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLinkRecordsDisplay(LinkRecordID, ref dsLinkRecord, ref dsExt, ref dsInt, frm) ?? num;
	}

	public int OpenLinkRecord(ref DataSet dsRecord, ILVisionForm frm, int RecordID = -1, int inputFileTypeID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLinkRecord(ref dsRecord, frm, RecordID, inputFileTypeID) ?? num;
	}

	public int OpenLog(int LogID, ref DataSet dsLogFile, ref DataSet dsLogRecord, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLog(LogID, ref dsLogFile, ref dsLogRecord, frm) ?? num;
	}

	public int OpenLogRecord(ref DataSet dsRecord, ILVisionForm frm, int RecordID = -1, int DepositorID = -1)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLogRecord(ref dsRecord, frm, RecordID, DepositorID) ?? num;
	}

	public int OpenLogRecordDetail(int LogRecordID, ref DataSet dsLogDetail, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenLogRecordDetail(LogRecordID, ref dsLogDetail, frm) ?? num;
	}

	public int OpenFileRecord(int RecordID, ref DataSet dsFileRecord, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenFileRecord(RecordID, ref dsFileRecord, frm) ?? num;
	}

	public DataSet OpenFileType(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenFileType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenConvType(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenConvType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenIntSchema(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenIntSchema(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenIntSchemaNew(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenIntSchemaNew(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenIntSchemaByID(int IntSchemaID, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenIntSchemaByID(IntSchemaID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenRecordType(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenRecordType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenExtItem(ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.OpenExtItem(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenReplyItems(int LinkID, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
		}
		DataSet result = default;
		return result;
	}

	public int OpenImportStatus(ref DataSet dsStatus, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenImportStatus(ref dsStatus, frm) ?? num;
	}

	public int OpenItemUnitsByProductCode(string ProductCode, ref DataSet dsItemUnits, ILVisionForm frm, int DepositorID = 0)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenItemUnitsByProductCode(ProductCode, ref dsItemUnits, frm, DepositorID) ?? num;
	}

	public int SearchSupplierItems(ref DataSet ds, int supplID, int depID, string itemCode, string suppItemCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.SearchSupplierItems(ref ds, supplID, depID, itemCode, suppItemCode, frm) ?? num;
	}

	public int OpenIPHByProductCode(string ProductCode, ref DataSet dsItemUnits, ref DataSet dsIPH, ILVisionForm frm, int DepositorID = 0)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.Open_IPH_ByProductCode(ProductCode, ref dsItemUnits, ref dsIPH, frm, DepositorID) ?? num;
	}

	public int OpenHierarchyByItuIDs(string ituIDs, ref DataSet dsIPH, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.OpenHierarchyByItuIDs(ituIDs, ref dsIPH, frm) ?? num;
	}

	public int GetSqlSourceDatasets(string[] SourceSql, string[] UpdateStatusSql, DataSet[] ds, string sqlLock, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.GetSqlSourceDatasets(SourceSql, UpdateStatusSql, ds, sqlLock, frm) ?? num;
	}

	public int UpdateImpModRights(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateImpModRights(ref ds, args) ?? num;
	}

	public int UpdateImport(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateImport(ref ds, args) ?? num;
	}

	public int UpdateInternalSchema(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateInternalSchema(ref ds, args) ?? num;
	}

	public int UpdateInternalItems(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateInternalItems(ref ds, args) ?? num;
	}

	public int UpdateImportRecord(ref DataSet ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateImportRecord(ref ds, args) ?? num;
	}

	public int UpdateMasterLink(ref DataSet dsLinkFile, ref DataSet dsLinkFileRecord, ref DataSet dsLinkFileReply, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateMasterLink(ref dsLinkFile, ref dsLinkFileRecord, ref dsLinkFileReply, args) ?? num;
	}

	public int UpdateLink(ref DataSet[] ds, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateLink(ref ds, args) ?? num;
	}

	public int ExecSQL(string spName, string OutParamName, ref object ReturnValue, string[] InParamNames, string[] InParamValues, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.ExecSQL(spName, OutParamName, ref ReturnValue, InParamNames, InParamValues, args) ?? num;
	}

	public int UpdateImportLog(ref int logID, ref DataSet dsLogFile, ref DataSet dsLogRecord, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.LINKS, ref oArgs))?.UpdateImportLog(ref logID, ref dsLogFile, ref dsLogRecord, args) ?? num;
	}

	public object GetLookUpSingleValue(string sql, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.GetLookUpSingleValue(sql, frm);
		}
		object result = default;
		return result;
	}

	public DataSet GetLookUpValue(string sql, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.GetLookUpValue(sql, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertProducts(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertProducts(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertProductsAttributes(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertProductAttributes(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertAttributes(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertAttributes(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertUsers(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertUsers(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertSpecifications(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertSpecifications(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertSuppliers(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertSuppliers(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertCustomers(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertCustomers(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertStock(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertStock(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertAgencies(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertAgencies(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertConsignment(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertConsignment(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertShipment(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertShipment(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertLocations(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertLocations(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertReplenishmentAdvice(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertReplenishmentAdvice(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertUnits(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertUnits(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertPassageNotes(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertPassageNotes(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertSN(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertSN(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertTasks(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertTasks(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertTasksEx(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertTasksEx(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CancelOrderLines(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.CancelOrderLines(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertABCRawdata(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertABCRawData(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertDetailCount(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertDetailCount(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertContainerCount(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertContainerCount(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertTruck(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertTruck(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public DataSet CustomImport(int TargetSchemaID, ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb, ref int Affected)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.CustomImport(TargetSchemaID, ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb, ref Affected);
		}
		DataSet result = default;
		return result;
	}

	public string GetSequence(string SequencesFieldName, ILVisionForm frm)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.GetSequence(SequencesFieldName, frm);
		}
		string result = default;
		return result;
	}

	public DataSet InsertOrder(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertOrder(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb);
		}
		DataSet result = default;
		return result;
	}

	public DataSet InsertReceipt(ref DataSet ds, ref DataSet[] dsTemplates, StreamWriter sw, ILVisionForm frm, ref int FailedRowsNumb)
	{
		object oArgs = null;
		ILinkManager linkManager = (ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs);
		if (linkManager != null)
		{
			return linkManager.InsertReceipt(ds, ref dsTemplates, ref sw, frm, ref FailedRowsNumb);
		}
		DataSet result = default;
		return result;
	}

	public int updateImportTableLog(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.updateImportTableLog(ds, frm) ?? num;
	}

	public int validateRecordReferences(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ILinkManager)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.LINKS, ref oArgs))?.validateRecordReferences(ds, frm) ?? num;
	}
}
