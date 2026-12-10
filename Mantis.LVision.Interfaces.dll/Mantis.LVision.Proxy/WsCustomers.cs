using System;
using System.Collections.Generic;
using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsCustomers
{
	public DataSet OpenCustomerBranchDelivery(ILVisionForm frm, int[] CustomerBranchID)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchDelivery(frm, CustomerBranchID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCustomerDeliveryLocation(ILVisionForm frm, Dictionary<int, Tuple<string, string>> locations)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerDeliveryLocation(frm, locations) ?? num;
	}

	public int UpdateCustomerBranchDeliveryLocation(ILVisionForm frm, Dictionary<int, Tuple<string, string>> locations)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerBranchDeliveryLocation(frm, locations) ?? num;
	}

	public DataSet OpenCustomerDeliveryTime(int CustomerID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerDeliveryTime(CustomerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustBranchDeliveryTime(int CustomerBranchID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustBranchDeliveryTime(CustomerBranchID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustBranchOrderExecute(int CustomerBranchID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustBranchOrderExecute(CustomerBranchID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerOrderExecute(int CustomerID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerOrderExecute(CustomerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerCategory(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerCategory(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCustomerCategory(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerCategory(ref ds, frm) ?? num;
	}

	public DataSet OpenCustomer(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomer(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerByID(int CustomerID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerByID(CustomerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerByCode(string code, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerByCode(code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerByShortNameORCode(string NameOrCode, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerByShortNameORCode(NameOrCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomersByDepositorID(int DepositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomersByDepositorID(DepositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenCustomerDatasets(int CustomerID, ref DataSet dsCustomer, ref DataSet dsCustomerBranch, ref DataSet dsCustomerDelivery, ref DataSet dsCustBranchDelivery, ref DataSet dsCustBranchDeliveryTime, ref DataSet dsCustBranchOrderExecute, ref DataSet dsCustomerDeliveryTime, ref DataSet dsCustomerOrderExecute, ref DataSet dsCustomerLS, ref DataSet dsCustomerBranchLS, ref DataSet dsCustomerAttributeValues, ref DataSet dsCustomerBranchAttributeValues, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.OpenCustomerDatasets(CustomerID, ref dsCustomer, ref dsCustomerBranch, ref dsCustomerDelivery, ref dsCustBranchDelivery, ref dsCustBranchDeliveryTime, ref dsCustBranchOrderExecute, ref dsCustomerDeliveryTime, ref dsCustomerOrderExecute, ref dsCustomerLS, ref dsCustomerBranchLS, ref dsCustomerAttributeValues, ref dsCustomerBranchAttributeValues, frm) ?? flag;
	}

	public int UpdateCustomers(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomers(ref ds, frm) ?? num;
	}

	public int UpdateCustomerDatasets(ref DataSet dsCustomer, ref DataSet dsCustomerBranch, ref DataSet dsCustomerDelivery, ref DataSet dsCustBranchDelivery, ref DataSet dsCustBranchDeliveryTime, ref DataSet dsCustBranchOrderExecute, ref DataSet dsCustomerDeliveryTime, ref DataSet dsCustomerOrderExecute, ref DataSet dsCustomerLS, ref DataSet dsCustomerBranchLS, ref DataSet dsCustomerAttributeValues, ref DataSet dsCustomerBranchAttributeValues, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerDatasets(ref dsCustomer, ref dsCustomerBranch, ref dsCustomerDelivery, ref dsCustBranchDelivery, ref dsCustBranchDeliveryTime, ref dsCustBranchOrderExecute, ref dsCustomerDeliveryTime, ref dsCustomerOrderExecute, ref dsCustomerLS, ref dsCustomerBranchLS, ref dsCustomerAttributeValues, ref dsCustomerBranchAttributeValues, frm) ?? num;
	}

	public DataSet OpenCustomerBranchByCode(int customerID, string branchCode, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchByCode(customerID, branchCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranch(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranch(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranchByShortNameORCode(int CustomerID, string CodeORName, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchByShortNameORCode(CustomerID, CodeORName, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranchByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranchLS(int ID, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchLS(ID, LogisticSiteID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerLS(int ID, int LogisticSiteID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerLS(ID, LogisticSiteID, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool CustomerCompanyExists(int CompanyID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.CustomerCompanyExists(CompanyID, frm) ?? flag;
	}

	public DataSet OpenCountry(ILVisionForm frm)
	{
		object oArgs = null;
		ICountry country = (ICountry)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS_COUNTRY, ref oArgs);
		if (country != null)
		{
			return country.OpenCountry(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCountry(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICountry)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS_COUNTRY, ref oArgs))?.UpdateCountry(ref ds, frm) ?? num;
	}

	public DataSet OpenWeekDay(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenWeekDay(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenABCCategory(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenABCCategory(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateABCCategory(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateABCCategory(ref ds, frm) ?? num;
	}

	public DataSet SearchCustomer(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.SearchCustomer(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCustomer(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.SearchCustomer(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCustomer(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere, Paging pageInfo)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.SearchCustomer(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere, pageInfo);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCustomerBranch(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.SearchCustomerBranch(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchCustomerBranch(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.SearchCustomerBranch(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetCustomerInfo(string code, int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.GetCustomerInfo(code, depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerInfo(int customerID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerInfo(customerID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerInfo(string code, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerInfo(code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerInfo(string code, int depositorID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerInfo(code, depositorID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranchInfo(int custBranchID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchInfo(custBranchID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerBranchInfo(int customerID, string code, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerBranchInfo(customerID, code, frm);
		}
		DataSet result = default;
		return result;
	}

	public bool IsCustomerAttributeUsed(ILVisionForm frm, int attributeID, string value = "")
	{
		object oArgs = null;
		bool flag = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.IsCustomerAttributeUsed(frm, attributeID, value) ?? flag;
	}

	public DataSet OpenCustomerAttributeValue(ILVisionForm frm, int attributeID, string customerIDs = "")
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerAttributeValue(frm, attributeID, customerIDs);
		}
		DataSet result = default;
		return result;
	}

	public bool OpenCustomerAttributesDatasets(int CustomerAttrID, ref DataSet dsCustomerAttr, ref DataSet dsCustomerAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.OpenCustomerAttributesDatasets(CustomerAttrID, ref dsCustomerAttr, ref dsCustomerAttrList, ref dsAttrListValue, ref dsAttrLabel, frm) ?? flag;
	}

	public DataSet OpenCustomerAttributes(ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerAttributes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerAttributesByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerAttributesByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCustomerAttributeList(int AttributeID, ILVisionForm frm)
	{
		object oArgs = null;
		ICustomers customers = (ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs);
		if (customers != null)
		{
			return customers.OpenCustomerAttributeList(AttributeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCustomerAttributes(ref DataSet Ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerAttributes(ref Ds, frm) ?? num;
	}

	public int UpdateCustomerAttributeList(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerAttributeList(ref ds, frm) ?? num;
	}

	public int UpdateCustomerAttributesDatasets(ref DataSet dsCustomerAttr, ref DataSet dsCustomerAttrList, ref DataSet dsAttrListValue, ref DataSet dsAttrLabel, ILVisionForm frm)
	{
		object oArgs = null;
		return ((ICustomers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.CUSTOMERS, ref oArgs))?.UpdateCustomerAttributesDatasets(ref dsCustomerAttr, ref dsCustomerAttrList, ref dsAttrListValue, ref dsAttrLabel, frm) ?? 0;
	}
}
