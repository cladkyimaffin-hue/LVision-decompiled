using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsAttributes
{
	public void Dispose()
	{
	}

	public int UpdateStockAttributeValues(ref DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateStockAttributesValues(ref dsAttr, frm) ?? num;
	}

	public int UpdateProductAttributes(ref DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateProductAttributes(ref dsAttr, frm) ?? num;
	}

	public int UpdateStockAttributeList(ref DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateStockAttributeList(ref dsAttr, frm) ?? num;
	}

	public int UpdateStockAttributes(ref DataSet dsAttr, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateStockAttributes(ref dsAttr, frm) ?? num;
	}

	public DataSet OpenStockAttributesByID(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributesByID(id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributesByDepositor(int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttributesByDepositor(depositorID, frm);
	}

	public DataSet OpenStockAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributes(ILVisionForm frm, string attributeIDs)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributes(frm, attributeIDs);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributeListByProduct(int AttributeID, int ProductID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributeListByProduct(AttributeID, ProductID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributeListByProduct(int AttributeID, int ProductID, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributeListByProduct(AttributeID, ProductID, LogisticSiteID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributeList(int attributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributeList(attributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenStockAttributeList(int AttributeID, string AttributeCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenStockAttributeList(AttributeID, AttributeCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributesByID(int id, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributesByID(id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributeTypeOf(string Code, int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributeTypeOf(Code, AttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributeList(int AttributeID, string parentCode, string parentValue, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.SearchProductAttributeList(AttributeID, parentCode, parentValue, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchProductAttributeList(int AttributeID, string parentCode, string parentValue, ILVisionForm frm, string SearchValue)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.SearchProductAttributeList(AttributeID, parentCode, parentValue, frm, SearchValue);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAutoValueOverride(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenAutoValueOverride(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAttributeTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenAttributeTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributeList(int attributeID, ILVisionForm frm)
	{
		return InternalOpenProductAttributeList(attributeID, frm);
	}

	public DataSet OpenProductAttributeList(int attributeID, int ParentID, ILVisionForm frm)
	{
		return InternalOpenProductAttributeList(attributeID, frm, ParentID);
	}

	private DataSet InternalOpenProductAttributeList(int attributeID, ILVisionForm frm, int ParentID = -1)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributeList(attributeID, ParentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenProductAttributeList(int parentID, string parentCode, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributeList(parentID, parentCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool IsProductAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		bool flag = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.IsProductAttributeUsed(frm, attributeID, value) ?? flag;
	}

	public DataSet OpenProductAttributeDepositors(ILVisionForm frm, int DepositorID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenProductAttributeDepositors(frm, DepositorID);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenProductAttributesDatasets(int prodAttrID, ref DataSet dsProdAttr, ref DataSet dsProdAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsAttrDepositors)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenProductAttributesDatasets(prodAttrID, ref dsProdAttr, ref dsProdAttrList, ref dsAttrListValue, ref dsAttrLabel, frm, ref dsAttrDepositors);
	}

	public int UpdateProductAttributesDatasets(ref DataSet dsProdAttr, ref DataSet dsProdAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm, [Optional][DefaultParameterValue(null)] ref DataSet dsAttrDepositors)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateProductAttributesDatasets(ref dsProdAttr, ref dsProdAttrList, ref dsAttrListValue, ref dsAttrLabel, frm, ref dsAttrDepositors);
	}

	public bool OpenStockAttributesDatasets(int stockAttrID, ref DataSet dsStockAttr, ref DataSet dsStockAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttributesDatasets(stockAttrID, ref dsStockAttr, ref dsStockAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public int UpdateStockAttributesDatasets(ref DataSet dsStockAttr, ref DataSet dsStockAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateStockAttributesDatasets(ref dsStockAttr, ref dsStockAttrList, ref dsAttrListValue, ref dsAttrLabel, frm);
	}

	public bool IsStockAttributeValueUsed(ILVisionForm frm, int attributeID, string value, int productID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.IsStockAttributeValueUsed(frm, attributeID, value, productID) ?? flag;
	}

	public bool IsStockAttributeValueUsed(ILVisionForm frm, int stockid, int attributeID, string value, int productID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.IsStockAttributeValueUsed(frm, stockid, attributeID, value, productID);
	}

	public bool IsStockAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.IsStockAttributeUsed(frm, attributeID, value);
	}

	public DataSet OpenStockAttributesRelation(long productAttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttributesRelation(productAttributeID, frm);
	}

	public DataSet OpenStockAttrListFilter(string StockAttrListIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttrListFilter(StockAttrListIDs, frm);
	}

	public DataSet OpenStockAttrListFilter(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttrListFilter(ID, frm);
	}

	public DataSet OpenStockAttrListFilterByProductAttributeID(int ProductAttributeID, int productAttributeListID, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenStockAttrListFilterByProductAttributeID(ProductAttributeID, productAttributeListID, frm);
	}

	public int UpdateStockAttrListFilter(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateStockAttrListFilter(ds, frm);
	}

	public DataSet OpenAttributeGroup(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenAttributeGroup(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateAttributeGroup(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.UpdateAttributeGroup(ref ds, frm) ?? num;
	}

	public DataSet OpenOutBoundPolicy(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenOutBoundPolicy(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenItemType(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenItemType(frm);
		}
		DataSet result = default;
		return result;
	}

	~WsAttributes()
	{
		base.Finalize();
	}

	public DataSet OpenDynamicAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenDynamicAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDynamicAttributes(ILVisionForm frm, int attributeID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		if (productAttributes != null)
		{
			return productAttributes.OpenDynamicAttributes(frm, attributeID);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenDynamicAttributesDatasets(int attributeID, ref DataSet dsDynAttr, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs))?.OpenDynamicAttributesDatasets(attributeID, ref dsDynAttr, ref dsAttrLabel, frm) ?? flag;
	}

	public int UpdateDynamicAttributes(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateDynamicAttributes(ref ds, frm);
	}

	public int UpdateDynamicAttributesDatasets(ref DataSet dsDynAttr, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateDynamicAttributesDatasets(ref dsDynAttr, ref dsAttrLabel, frm);
	}

	public DataSet OpenFormAttributesValues(ILVisionForm frm, int RecordID, int FormID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenFormAttributesValues(frm, RecordID, FormID);
	}

	public bool IsFormAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.IsFormAttributeUsed(frm, attributeID, value);
	}

	public DataSet OpenFormAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenFormAttributes(frm);
	}

	public DataSet OpenFormAttributes(ILVisionForm frm, int ID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenFormAttributes(frm, ID);
	}

	public DataSet OpenFormAttributes(ILVisionForm frm, int[] IDs)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenFormAttributes(frm, IDs);
	}

	public DataSet OpenFormAttributeList(ILVisionForm frm, int AttributeID)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.OpenFormAttributeList(frm, AttributeID);
	}

	public void OpenFormAttributesDatasets(int AttributeID, ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ref DataSet dsAttrForm, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		productAttributes.OpenFormAttributesDatasets(AttributeID, ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, ref dsAttrForm, frm);
	}

	public int DeleteFormAttributesValues(ILVisionForm frm, int FormActionID, int[] IDs)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.DeleteFormAttributesValues(frm, FormActionID, IDs);
	}

	public int UpdateFormAttributesValues(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateFormAttributesValues(ref ds, frm);
	}

	public int UpdateFormAttributes(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateFormAttributes(ref ds, frm);
	}

	public int UpdateFormAttributeList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateFormAttributeList(ref ds, frm);
	}

	public int UpdateFormAttributesDatasets(ref DataSet dsAttr, ref DataSet dsAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ref DataSet dsAttrForm, ILVisionForm frm)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.UpdateFormAttributesDatasets(ref dsAttr, ref dsAttrList, ref dsAttrListValue, ref dsAttrLabel, ref dsAttrForm, frm);
	}

	public DataSet ReadSearchFormAttributeForm(ILVisionForm frm, string AssemblyName, string className, string parameter)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.ReadSearchFormAttributeForm(frm, AssemblyName, className, parameter);
	}

	public DataSet ReadManageFormAttributeForm(ILVisionForm frm, string AssemblyName, string className, string parameter)
	{
		object oArgs = null;
		IProductAttributes productAttributes = (IProductAttributes)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.PRODUCT_ATTRIBUTE, ref oArgs);
		return productAttributes.ReadManageFormAttributeForm(frm, AssemblyName, className, parameter);
	}
}
