using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsVariantLot
{
	public bool CheckVariantAttributes(int productID, string variantCode, int[] attributesIds, string[] values, ILVisionForm frm)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.CheckVariantAttributes(productID, variantCode, attributesIds, values, frm);
	}

	public DataSet LotProductTable(int productID, int[] ids, string[] values, ILVisionForm frm)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.LotProductTable(productID, ids, values, frm);
	}

	public DataSet LotProductTable(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.LotProductTable(productID, frm);
	}

	public DataSet LotStockAttrValuesTable(int lotID, ILVisionForm frm)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.LotStockAttrValuesTable(lotID, frm);
	}

	public int UpdateVariantOrLot(ILVisionForm args, DataSet dsVariant, DataSet dsAttr, string NewCounterValue, int ProductID, bool bUpdatingLot = false)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.UpdateVariantOrLot(args, dsVariant, dsAttr, NewCounterValue, ProductID, bUpdatingLot);
	}

	public bool CheckIfUniqueCode(ILVisionForm args, int pProductID, int pVariantID, string pCode, bool bCheckLot = false)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.CheckIfUniqueCode(args, pProductID, pVariantID, pCode, bCheckLot);
	}

	public DataSet OpenVariantAttributes(ILVisionForm args, int pProductID, int pVariantID, string pVariantCode)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantAttributes(args, pProductID, pVariantID, pVariantCode);
	}

	public DataSet VariantAttributes(ILVisionForm args, int pProductID, int pVariantID, ref string[] pStrAttributes, string pProductVariantCode = "")
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.VariantAttributes(args, pProductID, pVariantID, ref pStrAttributes, pProductVariantCode);
	}

	public DataSet[] OpenVariantByItemID(ILVisionForm args, int pProductID)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantByItemID(args, pProductID);
	}

	public DataSet[] OpenVariantByItemIDAndCode(ILVisionForm args, int productID, string Code)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantByItemIDAndCode(args, productID, Code);
	}

	public DataSet OpenVariantByCode(ILVisionForm args, int productID, string Code)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantByCode(args, productID, Code);
	}

	public DataSet[] OpenVariantByID(ILVisionForm args, int variantID)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantByID(args, variantID);
	}

	public DataSet[] OpenLotByID(ILVisionForm args, int lotID)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenLotByID(args, lotID);
	}

	public DataSet OpenVariantStockAttributeList(ILVisionForm args, int variantID)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariantStockAttributeList(args, variantID);
	}

	public DataSet LotAttributes(ILVisionForm args, int pProductID, int pLotID, int pVariantID, ref string[] pStrAttributes, string pLotCode = "")
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.LotAttributes(args, pProductID, pLotID, pVariantID, ref pStrAttributes, pLotCode);
	}

	public DataSet[] SearchLot(DataSet dsCriteria, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.SearchLot(args, dsCriteria);
	}

	public DataSet[] SearchLotEx(DataSet dsCriteria, ILVisionForm args, string extraFrom, string extraFields, string extraWhere)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.SearchLotEx(args, dsCriteria, extraFrom, extraFields, extraWhere);
	}

	public DataSet[] SearchVariant(DataSet dsCriteria, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.SearchVariant(args, dsCriteria);
	}

	public bool CheckLotDependencies(int lotID, ref string reason, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.CheckLotDependencies(lotID, ref reason, args);
	}

	public bool CheckVariantDependencies(int varID, ref string reason, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.CheckVariantDependencies(varID, ref reason, args);
	}

	public DataSet OpenVariants(int prdID, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenVariants(prdID, args);
	}

	public DataSet OpenLots(int prdID, int varID, ILVisionForm args)
	{
		object oArgs = null;
		IVariantLot variantLot = (IVariantLot)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.VARIANTLOT, ref oArgs);
		return variantLot.OpenLots(prdID, varID, args);
	}
}
