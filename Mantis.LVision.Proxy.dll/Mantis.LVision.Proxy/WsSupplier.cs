using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsSupplier
{
	public DataSet OpenSNPatterns(ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSNPatterns(frm);
	}

	public int UpdateSNPatterns(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSNPatterns(ref ds, frm);
	}

	public DataSet SearchSupplier(DataSet ds, string Identity, string ExtraFields, string ExtraFrom, string ExtraWhere, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.SearchSupplier(ds, Identity, ExtraFields, ExtraFrom, ExtraWhere, frm);
	}

	public DataSet SearchSupplier(DataSet ds, string Identity, string ExtraFields, string ExtraFrom, string ExtraWhere, ILVisionForm frm, Paging pageInfo)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.SearchSupplier(ds, Identity, ExtraFields, ExtraFrom, ExtraWhere, frm, pageInfo);
	}

	public DataSet SearchSupplier(DataSet ds, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.SearchSupplier(ds, Identity, frm);
	}

	public DataSet OpenSupplier(ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplier(frm);
	}

	public DataSet OpenSupplierByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierByID(ID, frm);
	}

	public DataSet OpenSupplierByCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierByCode(Code, frm);
	}

	public DataSet OpenSupplierByCodeLike(string Code, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierByCodeLike(Code, DepositorID, frm);
	}

	public DataSet OpenSupplierByDepositors(string Code, int[] DepositorIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierByDepositors(Code, DepositorIDs, frm);
	}

	public DataSet OpenSupplierByName(string Name, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierByName(Name, frm);
	}

	public int UpdateSupplier(ref DataSet dsSupplier, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplier(ref dsSupplier, frm);
	}

	public DataSet OpenSupplierLayoutItemBySupplierID(int SupplierID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierLayoutItemBySupplierID(SupplierID, frm);
	}

	public int UpdateSupplierLayoutItem(ref DataSet dsSupplierLayoutItem, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierLayoutItem(ref dsSupplierLayoutItem, frm);
	}

	public DataSet OpenSupplierDepositorBySupplierID(int SupplierID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorBySupplierID(SupplierID, frm);
	}

	public int UpdateSupplierDepositor(ref DataSet dsSupplierDepositor, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierDepositor(ref dsSupplierDepositor, frm);
	}

	public DataSet OpenSupplierDepositorByDepositorID(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorByDepositorID(DepositorID, frm);
	}

	public DataSet OpenSupplierDepositorByDepositorID(int DepositorID, ILVisionForm frm, string code)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorByDepositorID(DepositorID, frm, code);
	}

	public DataSet OpenSupplierDepositorByCode(string Code, string strDepositorIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorByCode(Code, strDepositorIDs, frm);
	}

	public DataSet OpenSupplierDepositorCombo(string Code, string strDepositorIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorCombo(Code, strDepositorIDs, frm);
	}

	public DataSet OpenSupplierDepositorByDepositorIDs(string strDepositorIDs, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDepositorByDepositorIDs(strDepositorIDs, frm);
	}

	public void OpenSupplierDatasets(int supplierID, ref DataSet dsSupplier, ref DataSet dsSupplierLayoutItem, ref DataSet dsSupplierDepositor, ref DataSet dsSupplierDelivery, ref DataSet dsAttrValues, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		supplier.OpenSupplierDatasets(supplierID, ref dsSupplier, ref dsSupplierLayoutItem, ref dsSupplierDepositor, ref dsSupplierDelivery, ref dsAttrValues, frm);
	}

	public int UpdateSupplierDatasets(ref DataSet dsSupplier, ref DataSet dsSupplierLayoutItem, ref DataSet dsSupplierDepositor, ref DataSet dsBarcodeFieldList, ref DataSet dsSupplierDelivery, ref DataSet dsAttrValues, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierDatasets(ref dsSupplier, ref dsSupplierLayoutItem, ref dsSupplierDepositor, ref dsBarcodeFieldList, ref dsSupplierDelivery, ref dsAttrValues, frm);
	}

	public int UpdateLayoutDatasets(ref DataSet dsSupplierLayoutItem, ref DataSet dsBarcodeFieldList, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateLayoutDatasets(ref dsSupplierLayoutItem, ref dsBarcodeFieldList, frm);
	}

	public DataSet OpenSupplierDelivery(int SupplierID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierDelivery(SupplierID, frm);
	}

	public DataSet OpenSupplierInfo(int supplierID, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierInfo(supplierID, frm);
	}

	public DataSet OpenSupplierInfo(string code, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierInfo(code, frm);
	}

	public DataSet OpenSupplierInfoByCode(string SupplierCode, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierInfoByCode(SupplierCode, frm);
	}

	public DataSet OpenBarcodeLayout(ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenBarcodeLayout(frm);
	}

	public int UpdateBarcodeLayout(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateBarcodeLayout(ref ds, frm);
	}

	public void OpenBarcodeLayoutDatasets(int id, ref DataSet dsBarcodeLayout, ref DataSet dsBarcodeLayoutItems, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		supplier.OpenBarcodeLayoutDatasets(id, ref dsBarcodeLayout, ref dsBarcodeLayoutItems, frm);
	}

	public int UpdateBarcodeLayoutDatasets(ref DataSet dsBarcodeLayout, ref DataSet dsBarcodeLayoutItems, ref DataSet dsBarcodeFieldList, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateBarcodeLayoutDatasets(ref dsBarcodeLayout, ref dsBarcodeLayoutItems, ref dsBarcodeFieldList, frm);
	}

	public bool IsSupplierAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.IsSupplierAttributeUsed(frm, attributeID, value);
	}

	public DataSet OpenSupplierAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierAttributes(frm);
	}

	public DataSet OpenSupplierAttributes(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierAttributes(frm, ID);
	}

	public DataSet OpenSupplierAttributeList(ILVisionForm frm, int AttributeID)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.OpenSupplierAttributeList(frm, AttributeID);
	}

	public void OpenSupplierAttributesDatasets(int AttributeID, ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		supplier.OpenSupplierAttributesDatasets(AttributeID, ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public int UpdateSupplierAttributes(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierAttributes(ref ds, frm);
	}

	public int UpdateSupplierAttributeList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierAttributeList(ref ds, frm);
	}

	public int UpdateSupplierAttributesDatasets(ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		ISupplier supplier = (ISupplier)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.DEPOSITOR_SUPPLIER, ref oArgs);
		return supplier.UpdateSupplierAttributesDatasets(ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}
}
