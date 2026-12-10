using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class wsDirect
{
	public enum enmExecDLL
	{
		LOCATION,
		PRODUCT_TOOLS,
		PRODUCT_TEMPLATES,
		PRODUCT_PACKTYPE,
		PRODUCT_HIERARCHY,
		PRODUCT_GEOMETRY,
		PRODUCT_DEPOSITOR,
		PRODUCT_BARCODE,
		PRODUCT_ATTRIBUTE,
		DEPOSITOR,
		MESSAGE,
		COMPANY,
		UOM,
		USERS,
		SCHEMA,
		LOCATION_INFO,
		WEBSERVICES,
		LANGUAGES,
		CONNECTINFO,
		LOCATION_STORAGESYSTEMS,
		DEPOSITOR_SUPPLIER,
		PURCHASEORDER,
		RECEIPT,
		PARAMETERS,
		DEPOSITOR_AGENCY,
		DEPOSITOR_GEOSECTOR,
		RESOURCES,
		ORDER,
		CUSTOMERS,
		STOCK,
		ORDER_ROUTING,
		STOCK_LOG,
		CUSTOMERS_COUNTRY,
		LINKS,
		LABELS,
		ACTIONS,
		UNIT,
		ITEM_UNIT,
		VARIANTLOT,
		EXPSTOCK,
		TASKRECEIVE,
		STOCKREASON,
		STOCKOPEN,
		STOCKINNERMOVE,
		STOCKTASK,
		STOCKPICKING,
		STOCKPUTTING,
		STOCKLOCATION,
		STOCKCONTROL,
		STOCKPILE,
		DBTOOLS,
		FILEATTACHMENTS,
		SEMINARS,
		COMPLAINT,
		ORDERTRUCKROUTER,
		COUNT,
		LOADINGPLAN,
		DEPOSITOR_SCHEDULEJOB
	}

	public object Execute(ILVisionForm frm, enmExecDLL execDLL, string methodName, ref Array parameters)
	{
		object oArgs = null;
		object objectValue = RuntimeHelpers.GetObjectValue(modDebug.ExecuteDebug(frm, (modDebug.enmExecDLL)execDLL, ref oArgs));
		if (objectValue != null)
		{
			MethodInfo[] methods = objectValue.GetType().GetMethods();
			MethodInfo methodInfo;
			for (int i = 0; i < methods.Length; i = checked(i + 1))
			{
				methodInfo = methods[i];
				if (Operators.CompareString(methodInfo.Name.ToLower(), methodName.ToLower(), TextCompare: false) == 0 && methodInfo.GetParameters().Length == parameters.Length)
				{
					return methodInfo.Invoke(RuntimeHelpers.GetObjectValue(objectValue), (object[])parameters);
				}
			}
			methodInfo = objectValue.GetType().GetMethod(methodName);
			return methodInfo.Invoke(RuntimeHelpers.GetObjectValue(objectValue), (object[])parameters);
		}
		object result = default;
		return result;
	}
}
