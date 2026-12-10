using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsProduct
{
	public void BonusStrategyOpen(int id, ref DataSet dsBonusStrategy, ref DataSet dsBonusStrategyPolicy, ILVisionForm frm)
	{
		object oArgs = null;
		((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusStrategyOpen(id, ref dsBonusStrategy, ref dsBonusStrategyPolicy, frm);
	}

	public void BonusPolicyOpen(int id, ref DataSet dsBonusPoliycy, ref DataSet dsBonusPolicyItem, ILVisionForm frm)
	{
		object oArgs = null;
		((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusPolicyOpen(id, ref dsBonusPoliycy, ref dsBonusPolicyItem, frm);
	}

	public int BonusPolicyUpdate(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusPolicyUpdate(ref ds, frm);
	}

	public int BonusPolicyUpdate(ref DataSet dsBonusPolicy, ref DataSet dsBonusPolicyItem, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusPolicyUpdate(ref dsBonusPolicy, ref dsBonusPolicyItem, frm);
	}

	public int BonusStrategyUpdate(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusStrategyUpdate(ref ds, frm);
	}

	public int BonusStrategyUpdate(ref DataSet dsBonusStrategy, ref DataSet dsBonusStrategyPolicy, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusStrategyUpdate(ref dsBonusStrategy, ref dsBonusStrategyPolicy, frm);
	}

	public DataSet BonusPolicySearch(DataSet ds, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusPolicySearch(ds, Identity, frm);
	}

	public DataSet BonusStrategySearch(string code, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusStrategySearch(code, frm);
	}

	public DataSet BonusStrategySearch(DataSet ds, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs)).BonusStrategySearch(ds, Identity, frm);
	}

	public DataSet OpenGeometry(ILVisionForm frm)
	{
		object oArgs = null;
		IGeometry geometry = (IGeometry)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_GEOMETRY, ref oArgs);
		if (geometry != null)
		{
			return geometry.OpenGeometry(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductTemplate(ILVisionForm frm)
	{
		object oArgs = null;
		IProductTemplate productTemplate = (IProductTemplate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TEMPLATES, ref oArgs);
		if (productTemplate != null)
		{
			return productTemplate.OpenProductTemplate(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductTemplateByProductID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductTemplate productTemplate = (IProductTemplate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TEMPLATES, ref oArgs);
		if (productTemplate != null)
		{
			return productTemplate.OpenProductTemplateByProductID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductTemplateByTemplateID(int TemplateID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductTemplate productTemplate = (IProductTemplate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TEMPLATES, ref oArgs);
		if (productTemplate != null)
		{
			return productTemplate.OpenProductTemplateByTemplateID(TemplateID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProductTemplate(ref DataSet DsTemplate, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductTemplate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TEMPLATES, ref oArgs))?.UpdateProductTemplate(ref DsTemplate, frm) ?? num;
	}

	public DataSet OpenBasePackType(ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenBasePackType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAllPackTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenAllPackTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypesByID(int PackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypesByID(PackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypesExcludingIDs(string PackTypeIDs, bool NotIN, string BasePackTypeIDs, bool Mixed, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypesExcludingIDs(PackTypeIDs, NotIN, BasePackTypeIDs, Mixed, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypesContainer(ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypesContainer(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypesByBasePackTypeCodes(string BasePackTypeCode, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypesbyBasePackCodes(BasePackTypeCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPackTypesStandardByBasePackTypeCode(string BasePackTypeCode, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenPackTypesStandardbyBasePackCode(BasePackTypeCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductPackTypesByBaseType(int ProductID, string BasePackTypeCodes, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenProductPackTypesByBaseType(ProductID, BasePackTypeCodes, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductPackTypesExcludingIDs(string PackTypeIDs, bool NotIN, string BasePackTypeCodes, string ProductIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenProductPackTypesExcludingIDs(PackTypeIDs, NotIN, BasePackTypeCodes, ProductIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitHierarchyInfo(int ProductPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenItemUnitHierarchyInfo(ProductPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitInfo(int ProductPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenItemUnitInfo(ProductPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitInfoByProductID(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenItemUnitInfoByProductID(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductPackType(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenProductPackType(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductPackTypeByID(int ProductPackTypeID, ILVisionForm frm)
	{
		object oArgs = null;
		IPackTypes packTypes = (IPackTypes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_PACKTYPE, ref oArgs);
		if (packTypes != null)
		{
			return packTypes.OpenProductPackTypeByID(ProductPackTypeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductHierarchy(int ProductPackTypeParentID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductHierarchy productHierarchy = (IProductHierarchy)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_HIERARCHY, ref oArgs);
		if (productHierarchy != null)
		{
			return productHierarchy.OpenProductHierarchy(ProductPackTypeParentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemPackTypeHierarchyInfo(int ProductID, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductHierarchy productHierarchy = (IProductHierarchy)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_HIERARCHY, ref oArgs);
		if (productHierarchy != null)
		{
			return productHierarchy.OpenItemPackTypeHierarchyInfo(ProductID, DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductDepositorByProductID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenProductDepositorByProductID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductDepositorByDepositorID(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenProductDepositorByDepositorID(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProductDepositor(ref DataSet DsProdDep, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs))?.UpdateProductDepositor(ref DsProdDep, frm) ?? num;
	}

	public DataSet OpenProductAttributesValuesByID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributesValuesByID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributesValuesByID(int ProductID, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributesValuesByID(ProductID, LogisticSiteID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProductAttributeValues(ref DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateProductAttributeValues(ref dsAttr, frm) ?? num;
	}

	public DataSet OpenUnionProductStockAttributes(int[] productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenUnionProductStockAttributes(productIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductStockAttributesByIDs(int[] stockAttributeIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductStockAttributesByIDs(stockAttributeIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductStockAttributes(long ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductStockAttributes(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductStockAttributes(string ProductIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductStockAttributes(ProductIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProductStockAttributes(ref DataSet dsProdStockAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateProductStockAttributes(ref dsProdStockAttr, frm) ?? num;
	}

	public DataSet OpenProductBarcode(ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenProductBarcode(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeType(ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeType(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductBarcodeByProductID(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenProductBarcodeByProductID(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductBarcodeByBarcodeID(int BarcodeID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenProductBarcodeByBarCodeID(BarcodeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProductBarcode(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs))?.UpdateProductBarcode(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenBarcodeAttributeValues(ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeAttributeValues(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeAttributeValuesByProductBarcodeID(int ProductBarcodeID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeAttributeValuesByProductBarcodeID(ProductBarcodeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeAttributeValuesByProductID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeAttributeValuesByProductID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetProductInfoByBarcode(string barcode, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.GetProductinfoByBarcode(barcode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateBarcodeAttributeValues(ref DataSet ChangedDatasetIN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs))?.UpdateBarcodeAttributeValues(ref ChangedDatasetIN, frm) ?? num;
	}

	public DataSet OpenApplicationIdentifier(ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenApplicationIdentifier(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenApplicationIdentifierByID(int IdentifierID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenApplicationIdentifierByID(IdentifierID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenApplicationIdentifierByCode(string IdentifierCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenApplicationIdentifierByCode(IdentifierCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeField(ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeField(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeFieldListBarcode(int LayoutItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeFieldListBarcode(LayoutItemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeFieldList(int LayoutItemID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeFieldList(LayoutItemID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateBarcodeFieldList(ref DataSet ChangedDataset, ILVisionForm args)
	{
		object oArgs = null;
		int num = default;
		return ((IProductBarcode)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs))?.UpdateBarcodeFieldList(ref ChangedDataset, args) ?? num;
	}

	public DataSet SearchProductCU(DataSet dsCriteria, string Identity, bool CalcCUQuantityFree, bool CalcStockPercentage, int Percentage, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductCU(dsCriteria, Identity, CalcCUQuantityFree, CalcStockPercentage, Percentage, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductVariantsByReceiptIDs(string ProductIDs, string ReceiptIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductVariantsByReceiptIDs(ProductIDs, ReceiptIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductVariants(string ProductIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductVariants(ProductIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductByCode(string ProductCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductByCode(ProductCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool CheckProductStockAttributes(int ProductID, int StockAttibuteID, int ProductStockAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.CheckProductStockAttributes(ProductID, StockAttibuteID, ProductStockAttributeID, frm) ?? flag;
	}

	public bool CheckProductInStock(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.CheckProductInStock(ProductID, frm) ?? flag;
	}

	public bool CheckProductInStock(int ProductID, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.CheckProductInStock(ProductID, DepositorID, frm) ?? flag;
	}

	public DataSet OpenProductSubstitute(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductSubstitute(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProdStockAttrValRetain(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProdStockAttrValRetain(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProdStockAttrValRetain(ref DataSet dsProdStockAttrValRetain, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateProdStockAttrValRetain(ref dsProdStockAttrValRetain, frm) ?? num;
	}

	public DataSet OpenProduct(ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProduct(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductLSByID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductLSByID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductLS(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductLS(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductLSInfoByCodes(string ProductCodes, ILVisionForm frm, int DepositorID = 0, int ToDepositorID = 0)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductLSInfoByCodes(ProductCodes, frm, DepositorID, ToDepositorID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductInfoByCode(string ProductCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductInfoByCode(ProductCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductInfoByCodeLS(string ProductCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductInfoByCodeLS(ProductCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductByID(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductByID(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetProductIDByCode(string ProductCode, int depositorID, ILVisionForm frm, int ToDepositorID = 0)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.GetProductIDByCode(ProductCode, depositorID, frm, ToDepositorID) ?? num;
	}

	public DataSet SearchProductByCode(string codeLike, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductByCode(codeLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProduct(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProduct(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProduct(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProduct(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateProduct(ref DataSet DsProduct, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateProduct(ref DsProduct, frm) ?? num;
	}

	public bool OpenProductDatasets(int ProductID, ref DataSet dsProduct, ref DataSet dsProductTemplate, ref DataSet dsProductDepositor, ref DataSet dsProductAttributesValues, ref DataSet dsProductBarcode, ref DataSet dsBarcodeAttributeValues, ref DataSet dsProductStockAttributes, ref DataSet dsProductStoreSys, ref DataSet dsProductBond, ref DataSet dsProdStockAttrValRetain, ref DataSet dsProductSubstitute, ref DataSet dsProductLang, ref DataSet dsItemUnit, ref DataSet dsItemUnitConversion, ref DataSet dsItemPackType, ref DataSet dsItemPackTypeHierarchy, ref DataSet dsProductLS, ref DataSet dsProductSuppliers, ref DataSet dsItemUnitPacking, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.OpenProductDatasets(ProductID, ref dsProduct, ref dsProductTemplate, ref dsProductDepositor, ref dsProductAttributesValues, ref dsProductBarcode, ref dsBarcodeAttributeValues, ref dsProductStockAttributes, ref dsProductStoreSys, ref dsProductBond, ref dsProdStockAttrValRetain, ref dsProductSubstitute, ref dsProductLang, ref dsItemUnit, ref dsItemUnitConversion, ref dsItemPackType, ref dsItemPackTypeHierarchy, ref dsProductLS, ref dsProductSuppliers, ref dsItemUnitPacking, frm) ?? flag;
	}

	public int UpdateAllProductDatasets(ref DataSet dsProduct, ref DataSet dsProductTemplate, ref DataSet dsProductDepositor, ref DataSet dsProductAttributeValues, ref DataSet dsProductBarcode, ref DataSet dsProductStockAttributes, ref DataSet dsBarcodeAttributeValues, ref DataSet dsProductStoreSys, ref DataSet dsProductBond, ref DataSet dsProdStockAttrValueRetain, ref DataSet dsProductSubstitute, ref DataSet dsProductLang, ref DataSet dsItemUnit, ref DataSet dsItemUnitConversion, ref DataSet dsItemPackType, ref DataSet dsItemPackTypeHierarchy, ref DataSet dsProductLS, ref DataSet dsProductSuppliers, ref DataSet dsItemUnitPacking, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateAllProductDatasets(ref dsProduct, ref dsProductTemplate, ref dsProductDepositor, ref dsProductAttributeValues, ref dsProductBarcode, ref dsProductStockAttributes, ref dsBarcodeAttributeValues, ref dsProductStoreSys, ref dsProductBond, ref dsProdStockAttrValueRetain, ref dsProductSubstitute, ref dsProductLang, ref dsItemUnit, ref dsItemUnitConversion, ref dsItemPackType, ref dsItemPackTypeHierarchy, ref dsProductLS, ref dsProductSuppliers, ref dsItemUnitPacking, frm) ?? num;
	}

	public DataSet OpenSNLog(string SN, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenSNLog(SN, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSNLog(string SN, int depositorID, int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenSNLog(SN, depositorID, productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSNByID(int SNID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenSNByID(SNID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool SerialNumberExists(int ProductID, string sn, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.SerialNumberExists(ProductID, sn, frm) ?? flag;
	}

	public bool SerialNumberExists(int ProductID, string[] sn, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.SerialNumberExists(ProductID, sn, frm) ?? flag;
	}

	public DataSet OpenSerialNumber(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenSerialNumber(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenLogSerialNumber(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenLogSerialNumber(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateSerialNumberDatasets(ref DataSet dsSn, ref DataSet dsSnLog, int receiptID, int orderID, int ReturnID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateSerialNumberDatasets(ref dsSn, ref dsSnLog, receiptID, orderID, ReturnID, frm) ?? num;
	}

	public int UpdateSerialNumberDataset(DataSet dsSN, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateSerialNumberDataset(dsSN, frm) ?? num;
	}

	public int UpdateSerialNumberDataset(DataSet dsSN, ILVisionForm frm, int fromContainerID)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateSerialNumberDataset(dsSN, frm, fromContainerID) ?? num;
	}

	public DataSet SearchSN(string sn, int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSN(sn, productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSN(string sn, int productID, ILVisionForm frm, int DepositorID, int LogisticSiteID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSN(sn, productID, frm, DepositorID, LogisticSiteID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSN(DataSet ds, string Identity, ILVisionForm frm, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSN(ds, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSN(DataSet ds, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSN(ds, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSNLog(DataSet ds, string Identity, ILVisionForm frm, Paging pageInfo, string extraFields, string extraFrom, string extraWhere)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSNLog(ds, Identity, frm, pageInfo, extraFields, extraFrom, extraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSNLog(DataSet ds, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSNLog(ds, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchSNLog(DataSet ds, string Identity, ILVisionForm frm, Paging pageInfo)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchSNLog(ds, Identity, frm, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductStoreSys(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductStoreSys(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenContainerBond(int unitID, int ContainerID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenContainerBond(unitID, ContainerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductBondEx(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductBondEx(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductBond(int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductBond(ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductByID(int DepositorID, int SupplierID, int ProductID, bool ShowInactive, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductByID(DepositorID, SupplierID, ProductID, ShowInactive, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductByID(int DepositorID, int SupplierID, int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductByID(DepositorID, SupplierID, ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProduct(int DepositorID, string strProduct, int ToDepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProduct(DepositorID, strProduct, ToDepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProduct(int DepositorID, string strProduct, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProduct(DepositorID, strProduct, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProduct(int DepositorID, int SupplierID, string strProduct, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProduct(DepositorID, SupplierID, strProduct, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductByDepositorIDs(string DepositorIDs, string strProduct, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductByDepositorIDs(DepositorIDs, strProduct, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductBySN(int DepositorID, string strProduct, int SNLed, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductBySN(DepositorID, strProduct, SNLed, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductByProductBond(string DepositorIDs, string strProduct, int BondLed, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductByProductBond(DepositorIDs, strProduct, BondLed, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchDepositorProductPackType(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.SearchDepositorProductPackType(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductPacktype(int ProductID, int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductPacktype(ProductID, DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductPackTypeByPackTypeID(int ProductID, int DepositorID, string PackTypeIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductDepositor productDepositor = (IProductDepositor)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_DEPOSITOR, ref oArgs);
		if (productDepositor != null)
		{
			return productDepositor.OpenDepositorProductPackTypeByPackTypeID(ProductID, DepositorID, PackTypeIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductLabelsByID(ILVisionForm args, int BarCodeID, string ExtraFields, string ExtraFrom, string ExtraWhere, string ExtraOrderBy)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductLabelsByID(args, BarCodeID, ExtraFields, ExtraFrom, ExtraWhere, ExtraOrderBy);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitUseLevel(ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitUseLevel(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitUnit(int[] productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitUnit(productIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitUnit(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitUnit(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnit(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnit(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnit(int[] productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnit(productIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnit(string itemUnitIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnit(itemUnitIDs, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetItemUnitIdByCode(int productID, string itemUnitCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs))?.GetItemUnitIdByCode(productID, itemUnitCode, frm) ?? num;
	}

	public int GetItemUnitIdByCode(int productID, string itemUnitCode, ILVisionForm frm, bool bAltUnit)
	{
		object oArgs = null;
		int num = default;
		return ((IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs))?.GetItemUnitIdByCode(productID, itemUnitCode, frm, bAltUnit) ?? num;
	}

	public DataSet OpenItemUnitByCode(int productID, string itemUnitCode, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitByCode(productID, itemUnitCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitByID(int itemUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitByID(itemUnitID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitPacking(int itemUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitPacking(itemUnitID, frm);
		}
		DataSet result = default;
		return result;
	}

	public double OpenItemUnitPackingLevelQty(ILVisionForm frm, int itemUnitID, int packUnitID)
	{
		object oArgs = null;
		double num = default;
		return ((IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs))?.OpenItemUnitPackingLevelQty(frm, itemUnitID, packUnitID) ?? num;
	}

	public DataSet OpenItemUnit(int productID, string fieldLED, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnit(productID, fieldLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemUnitConversion(int productID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemUnitConversion(productID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemPackType(int itemUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.OpenItemPackType(itemUnitID, frm);
		}
		DataSet result = default;
		return result;
	}

	public void OpenItemUnitDatasets(int productID, ref DataSet dsItemUnit, ref DataSet dsItemUnitConversion, ref DataSet dsItemPackType, ref DataSet dsItemPackTypeHierarchy, ref DataSet dsItemUnitPacking, ILVisionForm frm)
	{
		object oArgs = null;
		((IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs))?.OpenItemUnitDatasets(productID, ref dsItemUnit, ref dsItemUnitConversion, ref dsItemPackType, ref dsItemPackTypeHierarchy, ref dsItemUnitPacking, frm);
	}

	public int[] CheckForAlternateStockUnitLED(ILVisionForm frm, int[] productIDs, int AlternateStockUnitLED)
	{
		object oArgs = null;
		IItemUnit itemUnit = (IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs);
		if (itemUnit != null)
		{
			return itemUnit.CheckForAlternateStockUnitLED(frm, productIDs, AlternateStockUnitLED);
		}
		int[] result = default;
		return result;
	}

	public int UpdateItemUnitDatasets(ref DataSet dsItemUnit, ref DataSet dsItemUnitConversion, ref DataSet dsItemPackType, ref DataSet dsItemPackTypeHierarchy, ref DataSet dsItemUnitPacking, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IItemUnit)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ITEM_UNIT, ref oArgs))?.UpdateItemUnitDatasets(ref dsItemUnit, ref dsItemUnitConversion, ref dsItemPackType, ref dsItemPackTypeHierarchy, ref dsItemUnitPacking, frm) ?? num;
	}

	public DataSet OpenProductCombo(ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductCombo(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductByAttributeValue(int DepositorID, int attributeID, string attributeValue, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductByAttributeValue(DepositorID, attributeID, attributeValue, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductByAttributeValue(int DepositorID, int attributeID, string attributeValue, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductByAttributeValue(DepositorID, attributeID, attributeValue, LogisticSiteID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductByAttributeValue(int DepositorID, int attributeID, string attributeValue, int LogisticSiteID, ILVisionForm frm, string extrawhere, Paging pageInfo)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductByAttributeValue(DepositorID, attributeID, attributeValue, LogisticSiteID, frm, extrawhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepositorProductCombo(int DepositorID, string strProduct, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenDepositorProductCombo(DepositorID, strProduct, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductCombo(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductCombo(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductComboByCode(string codeLike, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.SearchProductComboByCode(codeLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet Search(ILVisionForm frm, int depositorid, string code, string extrawhere, Paging pageInfo)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.Search(frm, depositorid, code, extrawhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenVariantProductCombo(int DepositorID, string strProduct, ILVisionForm frm, bool LotControledProducts = false, bool VariantControledProducts = false)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenVariantProductCombo(DepositorID, strProduct, frm, LotControledProducts, VariantControledProducts);
		}
		DataSet result = default;
		return result;
	}

	public void isProductExistsInInventory(int ProductID, ref bool ExistsInInventory, ref bool ExistsInInventoryExt, ILVisionForm frm)
	{
		object oArgs = null;
		((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.isProductExistsInInventory(ProductID, ref ExistsInInventory, ref ExistsInInventoryExt, frm);
	}

	public DataSet OpenProductAttributeLabel(int productAttributeID, int languageId, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductAttributeLabel(productAttributeID, languageId, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributeListValue(int productAttributeID, int languageId, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenProductAttributeListValue(productAttributeID, languageId, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemQuota(ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenItemQuota(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemQuota(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenItemQuota(frm, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemQuota(ILVisionForm frm, int[] ProductIDs)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenItemQuota(frm, ProductIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemQuota(ILVisionForm frm, int ProductID, int OrderTypeID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenItemQuota(frm, ProductID, OrderTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemQuota(ILVisionForm frm, int[] ProductIDs, int OrderTypeID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenItemQuota(frm, ProductIDs, OrderTypeID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerQuota(ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenCustomerQuota(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerQuota(ILVisionForm frm, int ProductID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenCustomerQuota(frm, ProductID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerQuota(ILVisionForm frm, int[] ProductIDs)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenCustomerQuota(frm, ProductIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerQuota(ILVisionForm frm, int ProductID, int CustomerID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenCustomerQuota(frm, ProductID, CustomerID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerQuota(ILVisionForm frm, int[] ProductIDs, int CustomerID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.OpenCustomerQuota(frm, ProductIDs, CustomerID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateItemQuota(ILVisionForm frm, ref DataSet dsItemQuota)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateItemQuota(frm, ref dsItemQuota) ?? num;
	}

	public int UpdateCustomerQuota(ILVisionForm frm, ref DataSet dsCustomerQuota)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateCustomerQuota(frm, ref dsCustomerQuota) ?? num;
	}

	public int UpdateProductSupplier(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateProductSupplier(ds, frm) ?? num;
	}

	public int UpdateProductSupplierBarcode(int ProductID, int supplierID, string Barcode, int ItemUnitID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.UpdateProductSupplierBarcode(ProductID, supplierID, Barcode, ItemUnitID, frm) ?? num;
	}

	public bool CheckProductSupplier(ILVisionForm frm, int productID, int SupplierID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.CheckProductSupplier(frm, productID, SupplierID) ?? flag;
	}

	public double ConvertToCU(ILVisionForm frm, int productID, int itemUnitID, double itemUnitQty, ref int CUnitID, ref string CUnitCode, ref string CUnitDescription, ref string CUnitShortDescription)
	{
		object oArgs = null;
		double num = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.ConvertToCU(frm, productID, itemUnitID, itemUnitQty, ref CUnitID, ref CUnitCode, ref CUnitDescription, ref CUnitShortDescription) ?? num;
	}

	public DataSet GetProductsByBarCodeAndDepositor(ILVisionForm frm, string strBarcode, int DepositorID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.GetProductsByBarCodeAndDepositor(frm, strBarcode, DepositorID);
		}
		DataSet result = default;
		return result;
	}

	public bool CheckForSerialNumber(int[] productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs))?.CheckForSerialNumber(productIDs, frm) ?? flag;
	}

	public string CheckForProductBond(string productIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.CheckForProductBond(productIDs, frm);
		}
		string result = default;
		return result;
	}

	public DataSet GetPackingMaterialProducts(ILVisionForm frm, int OrderShipmentID)
	{
		object oArgs = null;
		IProduct product = (IProduct)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_TOOLS, ref oArgs);
		if (product != null)
		{
			return product.GetPackingMaterialProducts(frm, OrderShipmentID);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeLayoutItem(int BarcodeLayoutID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeLayoutItem(BarcodeLayoutID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenBarcodeLayoutItemByIDs(string BarcodeLayoutIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductBarcode productBarcode = (IProductBarcode)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_BARCODE, ref oArgs);
		if (productBarcode != null)
		{
			return productBarcode.OpenBarcodeLayoutItemByIDs(BarcodeLayoutIDs, frm);
		}
		DataSet result = default;
		return result;
	}
}
