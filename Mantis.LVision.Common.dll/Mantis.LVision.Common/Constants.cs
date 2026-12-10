namespace Mantis.LVision.Common;

public class Constants
{
	public static readonly int UNIT_TYPE_BASIC = 1;

	public static readonly int UNIT_TYPE_GENERIC = 2;

	public static readonly int DIM_LENGTH = 11;

	public static readonly int DIM_AREA = 12;

	public static readonly int DIM_VOLUME = 13;

	public static readonly int DIM_WEIGHT = 14;

	public static readonly int DIM_TIME = 15;

	public static readonly int DIM_DISCRETE = 16;

	public static readonly int DIM_OTHER = 98;

	public static readonly int UNIT_USE_OnStock_PackType = 0;

	public static readonly int UNIT_USE_OnStock_Computed = 1;

	public static readonly int UNIT_USE_OnStock_Specified = 2;

	public static readonly int UNIT_USE_OnStock_PerCU = 3;

	public static readonly string ATTR_NUMERIC = "01";

	public static readonly string ATTR_TEXT = "02";

	public static readonly string ATTR_DATE = "03";

	public static readonly string ATTR_BOOLEAN = "04";

	public static readonly string ATTR_LIST = "05";

	public static readonly string ATTR_DATETIME = "06";

	public static readonly string ATTR_TIME = "07";

	public static readonly string BASE_TYPE_MA = "1";

	public static readonly string BASE_TYPE_ES = "2";

	public static readonly string BASE_TYPE_KM = "3";

	public static readonly string STATUS_PENDING = "0";

	public static readonly string STATUS_EXECUTING = "10";

	public static readonly string STATUS_TO_PICK = "30";

	public static readonly string STATUS_IN_PICK = "35";

	public static readonly string STATUS_PICKED = "40";

	public static readonly string STATUS_IN_SORT = "45";

	public static readonly string STATUS_SORTED = "50";

	public static readonly string STATUS_INCHECKING = "52";

	public static readonly string STATUS_CHECKED = "53";

	public static readonly string STATUS_IN_PACK = "55";

	public static readonly string STATUS_PACKED = "60";

	public static readonly string STATUS_IN_LOAD = "65";

	public static readonly string STATUS_INCOMPLETE = "80";

	public static readonly string STATUS_COMPLETED = "90";

	public static readonly string STATUS_CANCELED = "99";

	public static readonly string STATUS_SUSPENDED = "05";

	public static readonly string STATUS_SOFTALLOCATION = "10";

	public static readonly string STATUS_HARDALLOCATION = "20";

	public static readonly string TOW_TRACTOR_ONLY = "1";

	public static readonly string TOW_TRAILER_ONLY = "2";

	public static readonly string TOW_TRACTOR = "3";

	public static readonly string TOW_PLAIN_TRUCK = "4";

	public static readonly string TRANS_TYPE_RECEIPT = "1";

	public static readonly string TRANS_TYPE_PUTTING = "2";

	public static readonly string TRANS_TYPE_PICKING = "3";

	public static readonly string TRANS_TYPE_RELOCATE = "4";

	public static readonly string TRANS_TYPE_DAFA = "5";

	public static readonly string TRANS_TYPE_REMOVAL = "6";

	public static readonly string TRANS_TYPE_RETURN = "7";

	public static readonly string TRANS_TYPE_LOADING = "8";

	public static readonly string TRANS_TYPE_ISSUE = "9";

	public static readonly string TRANS_TYPE_PRODUCTION = "10";

	public static readonly string TRANS_TYPE_TRANSLU_TRANSFER = "11";

	public static readonly string TRANS_TYPE_REPLENISHMENT = "12";

	public static readonly string TRANS_TYPE_PRODUCTION_TRANSFER = "13";

	public static readonly string TRANS_TYPE_RECEIPTPRODUCED = "14";

	public static readonly string TRANS_TYPE_SORTING = "15";

	public static readonly string TRANS_TYPE_CHECKING = "17";

	public static readonly string TRANS_TYPE_CHANGE_RECEIPT = "19";

	public static readonly string TRANS_TYPE_ALLOCATION = "20";

	public static readonly string TRANS_TYPE_UNLOADING = "89";

	public static readonly string TRANS_TYPE_CHANGE_STOCK = "90";

	public static readonly string TRANS_TYPE_DELETE_STOCK = "91";

	public static readonly string TRANS_TYPE_REPACK = "92";

	public static readonly string TRANS_TYPE_RETENTION_CHANGE = "93";

	public static readonly string TRANS_TYPE_COUNTING = "94";

	public static readonly string TRANS_TYPE_PACKING = "95";

	public static readonly string TRANS_TYPE_DEPOSITOR_TRANSFER = "97";

	public static readonly string TRANS_TYPE_DAFA_Virtual = "9999999";

	public static readonly string TRANS_TYPE_Inner_Virtual = "8888888";

	public static readonly string TRANS_TYPE_RebuiltInventory = "-1";

	public static readonly int GEO_RECTANGLE = 0;

	public static readonly int GEO_CYLINDER = 1;

	public static readonly string LOC_PICK_TYPE_PICKING = "1";

	public static readonly string LOC_PICK_TYPE_PRO_PICKING = "2";

	public static readonly string LOC_PICK_TYPE_STOCK = "3";

	public static readonly string ITEM_TYPE_PURCHASED = "1";

	public static readonly string ITEM_TYPE_PRODUCED = "2";

	public static readonly string ITEM_TYPE_INTERMEDIATE = "3";

	public static readonly string ITEM_TYPE_COST = "4";

	public static readonly string ITEM_TYPE_KIT = "5";

	public static readonly string DISPATCH_CUSTOMER = "1";

	public static readonly string DISPATCH_TRUCK = "2";

	public static readonly string DISPATCH_AGENCY = "3";

	public static readonly string DISPATCH_TRUCKTOAGENCY = "4";

	public static readonly string COMPLAINT_ACTIVITY_STATUS_OPEN = "1";

	public static readonly string COMPLAINT_ACTIVITY_STATUS_ASSIGNED = "2";

	public static readonly string COMPLAINT_ACTIVITY_STATUS_CLOSED = "3";

	public const string COMPLAINT_STATUS_OPEN = "1";

	public const string COMPLAINT_STATUS_CLOSED = "2";

	public static readonly string COMPLAINT_VALIDATION_FREE = "1";

	public static readonly string COMPLAINT_VALIDATION_CONFIRMED = "2";

	public static readonly string COMPLAINT_VALIDATION_NOTCONFIRMED = "3";

	public static readonly string ACTION_REQUEST_SOURCE_OBSERVATION = "1";

	public static readonly string ACTION_REQUEST_SOURCE_COMPLAINT = "2";

	public static readonly string ACTION_REQUEST_SOURCE_QUALITYCONTROL = "3";

	public static readonly string ACTION_REQUEST_SOURCE_HACCP = "4";

	public static readonly string ACTION_REQUEST_SOURCE_DOCUMENTCONTROL = "5";

	public static readonly string ACTION_REQUEST_SOURCE_AUDIT = "6";

	public static readonly string COUNT_TYPE_LOCATION = "1";

	public static readonly string COUNT_TYPE_PRODUCT = "2";

	public static readonly string COUNT_LOCK_TYPE_ONACTIVATE = "1";

	public static readonly string COUNT_LOCK_TYPE_ONCOUNT = "2";

	public static readonly string COUNT_LOCK_TYPE_ONCOUNTONLY = "3";

	public static readonly string COUNT_ATTR_SET_ALLATTRIBUTES = "1";

	public static readonly string COUNT_ATTR_SET_INVATTRIBUTES = "2";

	public static readonly string COUNT_ATTR_SET_NOATTRIBUTES = "3";

	public static readonly string COUNT_STATUS_TOCOUNT = "1";

	public static readonly string COUNT_STATUS_COUNTED = "2";

	public static readonly string COUNT_STATUS_COMPARED = "3";

	public static readonly string COUNT_SOURCE_TYPE_MANUAL = "1";

	public static readonly string COUNT_SOURCE_TYPE_STOCK = "2";

	public static readonly string SHIPMENT_STATUS_PENDING = "0";

	public static readonly string SHIPMENT_STATUS_PREPARING = "1";

	public static readonly string SHIPMENT_STATUS_LOADING = "2";

	public static readonly string SHIPMENT_STATUS_READY = "3";

	public static readonly string SHIPMENT_STATUS_SHIPPED = "4";

	public static readonly string SHIPMENT_STATUS_CANCELLED = "10";

	public static readonly string SHIPMENT_STATUS_RETURNED = "11";

	public static readonly string P2L_FUNCTION_LOCATIONSTOCK = "01";

	public static readonly string P2L_FUNCTION_REALTIMEPICKING = "02";

	public static readonly string P2L_FUNCTION_SORTING = "03";

	public static readonly string P2L_FUNCTION_MAINTENANCE = "91";

	public static readonly string P2L_FUNCTION_ADDRESSSETUP = "90";

	public static readonly string P2L_FUNCTION_CART = "04";

	public static readonly string P2L_FUNCTION_RETURNSORTING = "05";

	public static readonly string P2L_FUNCTION_CONVEYORCONTROL = "06";

	public static readonly string P2L_INTERFACE_ETHERNET = "1";

	public static readonly string P2L_INTERFACE_RS232 = "2";

	public static readonly string P2L_INTERFACE_PCI = "3";

	public static readonly string P2L_MODULE_LIGHTDISPLAY = "1";

	public static readonly string P2L_MODULE_BATCHDISPLAY = "2";

	public static readonly string P2L_MODULE_BARCODEREADER = "3";

	public static readonly string P2L_MODULE_LIGHTSIGNAL = "4";

	public static readonly string P2L_MODULE_ONEPOINTIO = "5";

	public static readonly string P2L_MODULE_DIGITALIO = "6";

	public static readonly string P2L_SETUP_LOCATIONLIGHTDISPLAY = "1";

	public static readonly string P2L_SETUP_GROUPLIGHTDISPLAY = "2";

	public static readonly string P2L_SETUP_BATCHDISPLAY = "3";

	public static readonly string P2L_SETUP_SIGNALLIGHT = "4";

	public static readonly string P2L_SETUP_BARCODEREADER = "5";

	public static readonly string P2L_SETUP_LOCATIONLIGHTDISPLAYALERT = "6";

	public static readonly string P2L_SETUP_GROUPLIGHTDISPLAYINFO = "7";

	public static readonly string P2L_SETUP_GROUPLIGHTDISPLAYALERT = "8";

	public static readonly string P2L_SETUP_BATCHDISPLAYALERT = "9";

	public static readonly string P2L_SETUP_DIGITALIO = "10";

	public static readonly string P2L_STATUS_OPERATIONAL = "1";

	public static readonly string P2L_STATUS_MAINTENANCE = "2";

	public static readonly string P2L_STATUS_MULFUNCTION = "3";

	public static readonly string P2L_PARAMETER_ALLOWORDERINTERUPTION = "1";

	public static readonly string P2L_PARAMETER_PICKBATCHDISPLAYCONTENT = "2";

	public static readonly string P2L_PARAMETER_PRINTPACKLABEL = "3";

	public static readonly string P2L_PARAMETER_NOPICKLOCBDERROR = "4";

	public static readonly string P2L_PARAMETER_PACKINGPACKTYPE = "5";

	public static readonly string P2L_PARAMETER_PRINTCUSTOMPACKINGREPORT = "6";

	public static readonly string P2L_PARAMETER_FORBIDSORTINTERRUPTION = "7";

	public static readonly string P2L_PARAMETER_REJECTSHORTAGES = "8";

	public static readonly string P2L_PARAMETER_USEBARCODESTRIP = "9";

	public static readonly string P2L_PARAMETER_RETURNBATCHDISPLAYCONTNET = "10";

	public static readonly string P2L_PARAMETER_LOCATIONEMPTYINGCODE = "11";

	public static readonly string P2L_PARAMETER_PACKBASEDONORDERTYPE = "12";

	public static readonly string P2L_PARAMETER_SPECIALBARCODESTRING = "13";

	public static readonly string P2L_PARAMETER_AUTOTASKLISTSELECTION = "14";

	public static readonly string P2L_PARAMETER_AUTOTASKLISTJOINS = "15";

	public static readonly string P2L_PARAMETER_AUTOTASKLISTWHERE = "16";

	public static readonly string P2L_PARAMETER_AUTOTASKLISTORDER = "17";

	public static readonly string P2L_PARAMETER_LOGCONTAINERWEIGHTCHANGE = "18";

	public static readonly string P2L_PARAMETER_TASKQTYREPLDISPLAY = "19";

	public static readonly string P2L_PARAMETER_RETURNSORTINGPACKINGPACKTYPE = "20";

	public static readonly string P2L_GROUPPARAMETER_FUNCTIONCONTROLMODULE = "1";

	public static readonly string P2L_GROUPPARAMETER_SORTWEIGHTCONTROLMODULE = "2";

	public static readonly string P2L_GROUPPARAMETER_SORTWEIGHINGDEVICE = "3";

	public static readonly string P2L_GROUPPARAMETER_PACKINGLOCATION = "4";

	public static readonly string P2L_GROUPPARAMETER_REJECTEDLOCATION = "5";

	public static readonly string P2L_GROUPPARAMETER_REDOPERATORGROUPLIGHT = "6";

	public static readonly string P2L_GROUPPARAMETER_REDOPERATORBARCODE = "7";

	public static readonly string P2L_GROUPPARAMETER_GREENOPERATORGROUPLIGHT = "8";

	public static readonly string P2L_GROUPPARAMETER_GREENOPERATORBARCODE = "9";

	public static readonly string P2L_GROUPPARAMETER_TASKPICKINGLED = "10";

	public static readonly string P2L_GROUPPARAMETER_CARTCONTROLLER = "11";

	public static readonly string P2L_GROUPPARAMETER_CARTAREASELECTION = "12";

	public static readonly string P2L_GROUPPARAMETER_BELTINPUTPROCESSPROC = "13";

	public static readonly string P2L_GROUPPARAMETER_BELTPOSTPROCESSPROC = "14";

	public static readonly string P2L_GROUPPARAMETER_CARTLOCATIONPARTS = "15";

	public static readonly string P2L_GROUPPARAMETER_NOPREPACKING = "16";

	public static readonly string P2L_GROUPPARAMETER_PICKWEIGHINGDEVICE = "17";

	public static readonly string P2L_GROUPPARAMETER_PICKWEIGHTCONTROLMODULE = "18";

	public static readonly string P2L_GROUPPARAMETER_LABELCONTAINER = "19";

	public static readonly string P2L_GROUPPARAMETER_KEEPTASKSONSHORTLED = "20";

	public static readonly string P2L_GROUPPARAMETER_PICKREDOPERATORGROUPLIGHT = "21";

	public static readonly string P2L_GROUPPARAMETER_PICKREDOPERATORBARCODE = "22";

	public static readonly string P2L_GROUPPARAMETER_PICKGREENOPERATORGROUPLIGHT = "23";

	public static readonly string P2L_GROUPPARAMETER_PICKGREENOPERATORBARCODE = "24";

	public static readonly string P2L_GROUPPARAMETER_PICKDECLAREUNSUITABILITY = "25";

	public static readonly string P2L_GROUPPARAMETER_PICKUNSUITABILITYREASON = "26";

	public static readonly string P2L_GROUPPARAMETER_PICKUNSUITABILITYLOCATION = "27";

	public static readonly string P2L_GROUPPARAMETER_PICKNOPACKING = "28";

	public static readonly string P2L_GROUPPARAMETER_RETURNSORTLOGINPREFIX = "29";

	public static readonly string P2L_GROUPPARAMETER_CARTLOGINPREFIX = "30";

	public static readonly string P2L_GROUPPARAMETER_SORTLOGINPREFIX = "31";

	public static readonly string P2L_GROUPPARAMETER_PICKLOGINPREFIX = "32";

	public static readonly string P2L_GROUPPARAMETER_REPLENISHPARTIALPICKREST = "33";

	public static readonly string P2L_GROUPPARAMETER_DELETEPARTIALPICKREST = "34";

	public static readonly string P2L_GROUPPARAMETER_RESERVEREASONPARTIALPICKREST = "35";

	public static readonly string P2L_GROUPPARAMETER_PICKLABELSKU = "36";

	public static readonly string P2L_GROUPPARAMETER_PICKCLEARSIGNLECOLOR = "37";

	public static readonly string P2L_GROUPPARAMETER_PICKPACKTYPELEVELS = "38";

	public static readonly string P2L_GROUPPARAMETER_CARTPACKTYPELEVELS = "39";

	public static readonly string TMT_RoadVehicle = "1";

	public static readonly string TMT_Watercraft = "2";

	public static readonly string TMT_Aircraft = "3";

	public static readonly string TMT_Train = "4";
}
