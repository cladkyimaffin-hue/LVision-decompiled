using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

[StandardModule]
internal sealed class modDebug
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
		STOCKKITTING,
		DBTOOLS,
		FILEATTACHMENTS,
		SEMINARS,
		COMPLAINT,
		ORDERTRUCKROUTER,
		COUNT,
		LOADINGPLAN,
		DEPOSITOR_SCHEDULEJOB,
		CUSTOM_REPORTS,
		SYSTEM,
		GATE,
		CONTAINERYARD,
		INVENTORY,
		RECEIPTPLANEXECUTE,
		RECEIPT_STEP,
		RECEIPTRECEIPT,
		RECEIPTPOLINK,
		STOCKSHIPCONTAINERCHECK
	}

	public static object ExecuteDebug(ILVisionForm frm, enmExecDLL execDLL, [Optional][DefaultParameterValue(null)] ref object oArgs)
	{
		string text3 = default;
		string text4 = default;
		string text5 = default;
		string text6 = default;
		try
		{
			string text = "Mantis.Lvision.DBAccess.StockInDev";
			string text2 = "Mantis.Lvision.DBAccess.StockInDev.Dll";
			if (Strings.Len(frm.ExecutablePath) != 0)
			{
				text3 = ((Operators.CompareString(frm.ExecutablePath, ".", TextCompare: false) != 0) ? (frm.ExecutablePath + Conversions.ToString(Path.DirectorySeparatorChar)) : (Path.GetDirectoryName(Tools.StartupPath()) + Conversions.ToString(Path.DirectorySeparatorChar)));
			}
			object obj = null;
			switch (execDLL)
			{
			case enmExecDLL.CONNECTINFO:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IConnectInfo)Activator.GetObject(typeof(IConnectInfo), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ConnectInfo");
				}
				text4 = "Mantis.LVision.DBAccess.ConnectInfo";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.ConnectInfo.dll";
				break;
			case enmExecDLL.LANGUAGES:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILanguage)Activator.GetObject(typeof(ILanguage), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Languages");
				}
				text4 = "Mantis.LVision.DBAccess.Languages";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Languages.dll";
				break;
			case enmExecDLL.WEBSERVICES:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IWebServices)Activator.GetObject(typeof(IWebServices), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/WebServices");
				}
				text4 = "Mantis.LVision.DBAccess.WebServices";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.WebServices.dll";
				break;
			case enmExecDLL.SCHEMA:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ISchema)Activator.GetObject(typeof(ISchema), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Schemas");
				}
				text4 = "Mantis.Lvision.DBAccess.Schemas";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Schemas.dll";
				break;
			case enmExecDLL.DEPOSITOR:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IDepositor)Activator.GetObject(typeof(IDepositor), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Depositor");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.MESSAGE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IMessages)Activator.GetObject(typeof(IMessages), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Messages");
				}
				text4 = "Mantis.Lvision.DBAccess.Messages";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Messages.dll";
				break;
			case enmExecDLL.COMPANY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ICompany)Activator.GetObject(typeof(ICompany), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Company");
				}
				text4 = "Mantis.Lvision.DBAccess.Company";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Company.dll";
				break;
			case enmExecDLL.UOM:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IUOM)Activator.GetObject(typeof(IUOM), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/UOM");
				}
				text4 = "Mantis.Lvision.DBAccess.UOM";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.UOM.dll";
				break;
			case enmExecDLL.USERS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IUsers)Activator.GetObject(typeof(IUsers), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Users");
				}
				text4 = "Mantis.Lvision.DBAccess.Users";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Users.dll";
				break;
			case enmExecDLL.ACTIONS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IActions)Activator.GetObject(typeof(IUsers), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Users");
				}
				text4 = "Mantis.Lvision.DBAccess.Users";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Users.dll";
				break;
			case enmExecDLL.PRODUCT_ATTRIBUTE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProductAttributes)Activator.GetObject(typeof(IProductAttributes), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductAttributes");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Attributes";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_BARCODE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProductBarcode)Activator.GetObject(typeof(IProductBarcode), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductBarcodes");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Barcodes";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_DEPOSITOR:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProductDepositor)Activator.GetObject(typeof(IProductDepositor), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductDepositor");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Depositor";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_GEOMETRY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IGeometry)Activator.GetObject(typeof(IGeometry), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductGeometry");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Geometry";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_HIERARCHY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProductHierarchy)Activator.GetObject(typeof(IProductHierarchy), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductHierarchy");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Hierarchy";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_PACKTYPE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IPackTypes)Activator.GetObject(typeof(IPackTypes), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductPackTypes");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "PackTypes";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_TEMPLATES:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProductTemplate)Activator.GetObject(typeof(IProductTemplate), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ProductTemplates");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Templates";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.PRODUCT_TOOLS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IProduct)Activator.GetObject(typeof(IProduct), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Product");
				}
				text4 = "Mantis.Lvision.DBAccess.Product";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.LOCATION:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILocation)Activator.GetObject(typeof(ILocation), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Location");
				}
				text4 = "Mantis.Lvision.DBAccess.Location";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Location.dll";
				break;
			case enmExecDLL.LOCATION_INFO:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILocationInfo)Activator.GetObject(typeof(ILocationInfo), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/LocationInfo");
				}
				text4 = "Mantis.Lvision.DBAccess.Location";
				text5 = "Info";
				text6 = "Mantis.LVision.DBAccess.Location.dll";
				break;
			case enmExecDLL.LOCATION_STORAGESYSTEMS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStorageSystem)Activator.GetObject(typeof(IStorageSystem), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StorageSystem");
				}
				text4 = "Mantis.Lvision.DBAccess.Location";
				text5 = "StorageSystem";
				text6 = "Mantis.LVision.DBAccess.Location.dll";
				break;
			case enmExecDLL.DEPOSITOR_SUPPLIER:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ISupplier)Activator.GetObject(typeof(ISupplier), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Supplier");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "Supplier";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.PURCHASEORDER:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IPurchaseOrder)Activator.GetObject(typeof(IPurchaseOrder), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/PurchaseOrder");
				}
				text4 = "Mantis.Lvision.DBAccess.PurchaseOrder";
				text5 = "Tools";
				text6 = "Mantis.Lvision.DBAccess.PurchaseOrder.dll";
				break;
			case enmExecDLL.RECEIPT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReceipt)Activator.GetObject(typeof(IReceipt), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Receipt");
				}
				text4 = "Mantis.Lvision.DBAccess.Receipt";
				text5 = "Tools";
				text6 = "Mantis.Lvision.DBAccess.Receipt.dll";
				break;
			case enmExecDLL.PARAMETERS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IParameters)Activator.GetObject(typeof(IParameters), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Parameters");
				}
				text4 = "Mantis.Lvision.DBAccess.Parameters";
				text5 = "Tools";
				text6 = "Mantis.Lvision.DBAccess.Parameters.dll";
				break;
			case enmExecDLL.DEPOSITOR_AGENCY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IAgency)Activator.GetObject(typeof(IAgency), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Agency");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "Agency";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.DEPOSITOR_GEOSECTOR:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IGeoSector)Activator.GetObject(typeof(IGeoSector), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/GeoSector");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "GeoSector";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.COUNT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ICount)Activator.GetObject(typeof(ICount), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Count");
				}
				text4 = "Mantis.Lvision.DBAccess.Count";
				text5 = "tools";
				text6 = "Mantis.LVision.DBAccess.Count.dll";
				break;
			case enmExecDLL.RESOURCES:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IResources)Activator.GetObject(typeof(IResources), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Resources");
				}
				text4 = "Mantis.Lvision.DBAccess.Resources";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Resources.dll";
				break;
			case enmExecDLL.ORDER:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IOrder)Activator.GetObject(typeof(IOrder), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Order");
				}
				text4 = "Mantis.Lvision.DBAccess.Order";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Order.dll";
				break;
			case enmExecDLL.CUSTOMERS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ICustomers)Activator.GetObject(typeof(ICustomers), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Customers");
				}
				text4 = "Mantis.Lvision.DBAccess.Customers";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Customers.dll";
				break;
			case enmExecDLL.STOCK:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStock)Activator.GetObject(typeof(IStock), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Stock");
				}
				text4 = text;
				text5 = "Tools";
				text6 = text2;
				break;
			case enmExecDLL.ORDER_ROUTING:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IOrderRouting)Activator.GetObject(typeof(IOrderRouting), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/OrderRouting");
				}
				text4 = "Mantis.Lvision.DBAccess.Order";
				text5 = "Routing";
				text6 = "Mantis.LVision.DBAccess.Order.dll";
				break;
			case enmExecDLL.STOCK_LOG:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILogStock)Activator.GetObject(typeof(ILogStock), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockLog");
				}
				text4 = text;
				text5 = "CLog";
				text6 = text2;
				break;
			case enmExecDLL.CUSTOMERS_COUNTRY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ICountry)Activator.GetObject(typeof(ICountry), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Country");
				}
				text4 = "Mantis.Lvision.DBAccess.Customers";
				text5 = "Country";
				text6 = "Mantis.LVision.DBAccess.Customers.dll";
				break;
			case enmExecDLL.LINKS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILinkManager)Activator.GetObject(typeof(ILinkManager), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/LinkManager");
				}
				text4 = "Mantis.Lvision.DBAccess.LinkManager";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.LinkManager.dll";
				break;
			case enmExecDLL.LABELS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILabels)Activator.GetObject(typeof(ILabels), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Labels");
				}
				text4 = "Mantis.LVision.DBAccess.Labels";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Labels.dll";
				break;
			case enmExecDLL.UNIT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IUnit)Activator.GetObject(typeof(IUnit), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Units");
				}
				text4 = "Mantis.LVision.DBAccess.Unit";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Unit.dll";
				break;
			case enmExecDLL.ITEM_UNIT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IItemUnit)Activator.GetObject(typeof(IItemUnit), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ItemUnits");
				}
				text4 = "Mantis.LVision.DBAccess.Product";
				text5 = "ItemUnit";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.VARIANTLOT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IVariantLot)Activator.GetObject(typeof(IVariantLot), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/VariantLot");
				}
				text4 = "Mantis.LVision.DBAccess.Product";
				text5 = "VariantLot";
				text6 = "Mantis.LVision.DBAccess.Product.dll";
				break;
			case enmExecDLL.TASKRECEIVE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ITaskReceive)Activator.GetObject(typeof(ITaskReceive), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/TaskReceive");
				}
				text4 = text;
				text5 = "TaskReceive";
				text6 = text2;
				break;
			case enmExecDLL.EXPSTOCK:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IExpStock)Activator.GetObject(typeof(IExpStock), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ExpStock");
				}
				text4 = text;
				text5 = "ExpStock";
				text6 = text2;
				break;
			case enmExecDLL.STOCKREASON:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockReason)Activator.GetObject(typeof(IStockReason), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockReason");
				}
				text4 = text;
				text5 = "StockReason";
				text6 = text2;
				break;
			case enmExecDLL.STOCKOPEN:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockOpen)Activator.GetObject(typeof(IStockOpen), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockOpen");
				}
				text4 = text;
				text5 = "StockOpen";
				text6 = text2;
				break;
			case enmExecDLL.STOCKINNERMOVE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockInnerMove)Activator.GetObject(typeof(IStockInnerMove), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockInnerMove");
				}
				text4 = text;
				text5 = "StockInnerMove";
				text6 = text2;
				break;
			case enmExecDLL.STOCKTASK:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockTask)Activator.GetObject(typeof(IStockTask), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockTask");
				}
				text4 = text;
				text5 = "StockTask";
				text6 = text2;
				break;
			case enmExecDLL.STOCKPICKING:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockPicking)Activator.GetObject(typeof(IStockPicking), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockPicking");
				}
				text4 = text;
				text5 = "StockPicking";
				text6 = text2;
				break;
			case enmExecDLL.STOCKPUTTING:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockPutting)Activator.GetObject(typeof(IStockPutting), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockPutting");
				}
				text4 = text;
				text5 = "StockPutting";
				text6 = text2;
				break;
			case enmExecDLL.STOCKLOCATION:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockLocation)Activator.GetObject(typeof(IStockLocation), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockLocation");
				}
				text4 = text;
				text5 = "StockLocation";
				text6 = text2;
				break;
			case enmExecDLL.STOCKCONTROL:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockControl)Activator.GetObject(typeof(IStockLocation), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockControl");
				}
				text4 = text;
				text5 = "StockControl";
				text6 = text2;
				break;
			case enmExecDLL.STOCKPILE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockPile)Activator.GetObject(typeof(IStockLocation), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/StockPile");
				}
				text4 = text;
				text5 = "StockPile";
				text6 = text2;
				break;
			case enmExecDLL.DBTOOLS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IDbTools)Activator.GetObject(typeof(IDbTools), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/DbTools");
				}
				text4 = text;
				text5 = "dbTools";
				text6 = text2;
				break;
			case enmExecDLL.FILEATTACHMENTS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IFileAttachments)Activator.GetObject(typeof(IFileAttachments), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/FileAttachments");
				}
				text4 = "Mantis.LVision.DBAccess.depositor";
				text5 = "FileAttachments";
				text6 = "Mantis.LVision.DBAccess.depositor.dll";
				break;
			case enmExecDLL.SEMINARS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ISeminars)Activator.GetObject(typeof(ISeminars), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Seminars");
				}
				text4 = "Mantis.LVision.DBAccess.seminars";
				text5 = "Seminars";
				text6 = "Mantis.LVision.DBAccess.Seminars.dll";
				break;
			case enmExecDLL.COMPLAINT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IComplaint)Activator.GetObject(typeof(IComplaint), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Complaint");
				}
				text4 = "Mantis.LVision.DBAccess.Complaint";
				text5 = "Complaint";
				text6 = "Mantis.LVision.DBAccess.Complaint.dll";
				break;
			case enmExecDLL.ORDERTRUCKROUTER:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IOrderTruckRouter)Activator.GetObject(typeof(IOrderTruckRouter), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/OrderTruckRouter");
				}
				text4 = "Mantis.LVision.DBAccess.Order";
				text5 = "OrderTruckRouter";
				text6 = "Mantis.LVision.DBAccess.Order.dll";
				break;
			case enmExecDLL.LOADINGPLAN:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ILoadingPlan)Activator.GetObject(typeof(ILoadingPlan), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/LoadingPlan");
				}
				text4 = "Mantis.LVision.DBAccess.Order";
				text5 = "LoadingPlan";
				text6 = "Mantis.LVision.DBAccess.Order.dll";
				break;
			case enmExecDLL.DEPOSITOR_SCHEDULEJOB:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IScheduleJob)Activator.GetObject(typeof(IScheduleJob), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ScheduleJob");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "ScheduleJob";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.STOCKKITTING:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IStockKitting)Activator.GetObject(typeof(IScheduleJob), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ScheduleJob");
				}
				text4 = text;
				text5 = "StockKitting";
				text6 = text2;
				break;
			case enmExecDLL.CUSTOM_REPORTS:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReports)Activator.GetObject(typeof(IReports), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Reports");
				}
				text4 = "Mantis.LVision.DBAccess.Reports";
				text5 = "tools";
				text6 = "Mantis.LVision.DBAccess.Reports.dll";
				break;
			case enmExecDLL.SYSTEM:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (ISystem)Activator.GetObject(typeof(ISystem), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Depositor");
				}
				text4 = "Mantis.Lvision.DBAccess.Depositor";
				text5 = "LVSystem";
				text6 = "Mantis.LVision.DBAccess.Depositor.dll";
				break;
			case enmExecDLL.GATE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IGate)Activator.GetObject(typeof(IGate), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/Gate");
				}
				text4 = "Mantis.Lvision.DBAccess.Gate";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.Gate.dll";
				break;
			case enmExecDLL.CONTAINERYARD:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IContainerYard)Activator.GetObject(typeof(IContainerYard), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ContainerYard");
				}
				text4 = "Mantis.Lvision.DBAccess.ContainerYard";
				text5 = "Tools";
				text6 = "Mantis.LVision.DBAccess.ContainerYard.dll";
				break;
			case enmExecDLL.INVENTORY:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IInventory)Activator.GetObject(typeof(IInventory), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/InventoryTools");
				}
				text4 = text;
				text5 = "InventoryTools";
				text6 = text2;
				break;
			case enmExecDLL.RECEIPTPLANEXECUTE:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReceiptPlanExecute)Activator.GetObject(typeof(IReceiptPlanExecute), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/IReceiptPlanExecute");
				}
				text4 = text;
				text5 = "ReceiptPlanExecute";
				text6 = text2;
				break;
			case enmExecDLL.RECEIPT_STEP:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReceiptStep)Activator.GetObject(typeof(IReceiptStep), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/IReceiptPlanExecute");
				}
				text4 = "Mantis.Lvision.DBAccess.Receipt";
				text5 = "ReceiptStepTools";
				text6 = "Mantis.Lvision.DBAccess.Receipt.dll";
				break;
			case enmExecDLL.RECEIPTRECEIPT:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReceiptReceipt)Activator.GetObject(typeof(IReceiptReceipt), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/IReceiptPlanExecute");
				}
				text4 = "Mantis.Lvision.DBAccess.Receipt";
				text5 = "ReceiptReceipt";
				text6 = "Mantis.Lvision.DBAccess.Receipt.dll";
				break;
			case enmExecDLL.RECEIPTPOLINK:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IReceiptPOLink)Activator.GetObject(typeof(IReceiptPOLink), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ReceiptPOLink");
				}
				text4 = text;
				text5 = "ReceiptPOLink";
				text6 = text2;
				break;
			case enmExecDLL.STOCKSHIPCONTAINERCHECK:
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					obj = (IShipContainerCheck)Activator.GetObject(typeof(IShipContainerCheck), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/ShipContainerCheck");
				}
				text4 = text;
				text5 = "ShipContainerCheck";
				text6 = text2;
				break;
			default:
				throw new Exception("Unknown Assembly name");
			}
			if (obj != null)
			{
				frm.Progress = null;
				return obj;
			}
			bool checkfileloc = false;
			bool bSuccess = default;
			obj = RuntimeHelpers.GetObjectValue(CreateObject(frm, text4, text5, text3 + text6, ref bSuccess, checkfileloc));
			if ((frm != null) & (obj != null))
			{
				return obj;
			}
			throw new Exception("Assembly name or type name not found AssemblyName : " + text4 + "\r\nAssemblyFile : " + text6 + "\r\nPath         : " + text3 + "\r\ntypeName     : " + text5 + "\r\nRemoteMachine: " + frm.RemoteMachine + "\r\nRemoteTcpPort: " + frm.RemoteTcpPort + "\r\n");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception(ex2.Message + "\r\nAssemblyName: " + text4 + "\r\nAssemblyFile: " + text6 + "\r\nPath        : " + text3 + "\r\ntypeName    : " + text5 + "\r\nRemoteMachine: " + frm.RemoteMachine + "\r\nRemoteTcpPort: " + frm.RemoteTcpPort + "\r\nCommand      : " + execDLL.ToString() + "\r\n", ex2);
		}
		finally
		{
		}
	}

	private static object CreateObject(ILVisionForm args, string assemblyName, string typeName, string fileName, ref bool bSuccess, bool checkfileloc)
	{
		return Tools.CreateObject(args, assemblyName, typeName, fileName);
	}
}
