using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class wsUnit
{
	public DataSet OpenMeasureByDimension(ILVisionForm frm)
	{
		object oArgs = null;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenMeasureByDimension(frm);
	}

	public DataSet OpenUnitType(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitType(frm);
	}

	public DataSet OpenUnitDimension(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitDimension(frm);
	}

	public DataSet OpenUnitDimensionByType(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitDimensionByType(frm);
	}

	public DataSet OpenUnitDimensionByType(int code, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitDimensionByType(code, frm);
	}

	public int UpdateUnitDimension(int code, int UnitID, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.UpdateUnitDimension(code, UnitID, frm);
	}

	public DataSet SearchUnits(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.SearchUnits(dsCriteria, Identity, frm);
	}

	public DataSet OpenUnit(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnit(frm);
	}

	public DataSet OpenUnit(int UnitID, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnit(UnitID, frm);
	}

	public DataSet OpenUnit(string UnitIDs, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnit(UnitIDs, frm);
	}

	public DataSet OpenUnitByType(int code, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitByType(code, frm);
	}

	public DataSet OpenUnitByCode(string code, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitByCode(code, frm);
	}

	public DataSet OpenUnitByTypeAndDimension(int utpCode, int dimCode, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitByTypeAndDimension(utpCode, dimCode, frm);
	}

	public DataSet ItemUnitPO(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.ItemUnitPO(frm, ProductID);
	}

	public void OpenUnitDatasets(int UnitID, ref DataSet dsUnit, ref DataSet dsUnitLang, ref DataSet dsUnitConversion, ref DataSet dsStandardPackType, ILVisionForm frm)
	{
		DataSet dsPackProdAttrValue = null;
		OpenUnitDatasets(UnitID, ref dsUnit, ref dsUnitLang, ref dsUnitConversion, ref dsStandardPackType, ref dsPackProdAttrValue, frm);
	}

	public void OpenUnitDatasets(int UnitID, ref DataSet dsUnit, ref DataSet dsUnitLang, ref DataSet dsUnitConversion, ref DataSet dsStandardPackType, ref DataSet dsPackProdAttrValue, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		unit.OpenUnitDatasets(UnitID, ref dsUnit, ref dsUnitLang, ref dsUnitConversion, ref dsStandardPackType, ref dsPackProdAttrValue, frm);
	}

	public int UpdateUnitDatasets(ref DataSet dsUnit, ref DataSet dsUnitLang, ref DataSet dsUnitConversion, ref DataSet dsStandardPackType, ILVisionForm frm)
	{
		DataSet dsPackProdAttrValue = null;
		return UpdateUnitDatasets(ref dsUnit, ref dsUnitLang, ref dsUnitConversion, ref dsStandardPackType, ref dsPackProdAttrValue, frm);
	}

	public int UpdateUnitDatasets(ref DataSet dsUnit, ref DataSet dsUnitLang, ref DataSet dsUnitConversion, ref DataSet dsStandardPackType, ref DataSet dsPackProdAttrValue, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.UpdateUnitDatasets(ref dsUnit, ref dsUnitLang, ref dsUnitConversion, ref dsStandardPackType, ref dsPackProdAttrValue, frm);
	}

	public int UpdateUnit(ref DataSet dsUnit, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.UpdateUnit(ref dsUnit, frm);
	}

	public DataSet OpenStandardPackType(int UnitID, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenStandardPackType(UnitID, frm);
	}

	public DataSet OpenUnitConversion(int UnitID, ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitConversion(UnitID, frm);
	}

	public DataSet OpenUnitPackType(ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderby)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitPackType(frm, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderby);
	}

	public DataSet OpenUnitPackType(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitPackType(frm);
	}

	public DataSet OpenUnitPack(ILVisionForm frm)
	{
		object oArgs = default;
		IUnit unit = (IUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.UNIT, ref oArgs);
		return unit.OpenUnitPack(frm);
	}
}
