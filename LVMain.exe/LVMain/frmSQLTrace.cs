using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[DesignerGenerated]
[FormType(FormDockState = DockState.Docked, FormPosition = DockPosition.Bottom)]
public class frmSQLTrace : LVBasicForm
{
	public class EasyRights
	{
		private class FieldRight
		{
			public int FormID;

			public string FieldName;

			public string TableName;

			public int AccessRight;

			public FieldRight(int id, string field, string table, int access)
			{
				FormID = id;
				FieldName = field;
				TableName = table;
				AccessRight = access;
			}
		}

		private class FieldRights : List<FieldRight>
		{
		}

		private class FormRight
		{
			public string SecurityCode;

			public int FormID;

			public int AccessRight;

			public FormRight(string sec, int id, int access)
			{
				SecurityCode = sec;
				FormID = id;
				AccessRight = access;
			}
		}

		private class FormRights : List<FormRight>
		{
		}

		private FormRights _FormRights;

		private FieldRights _FieldRights;

		public EasyRights()
		{
			_FormRights = new FormRights();
			_FieldRights = new FieldRights();
		}

		public void AppendFieldRights(DataSet ds, int frmID)
		{
			if (ds == null || ds.Tables.Count == 0)
			{
				return;
			}
			Init();
			int num = -1;
			foreach (FieldRight fieldRight in _FieldRights)
			{
				if (frmID == fieldRight.FormID)
				{
					DataRow[] array = ds.Tables[0].Select("FormID = " + Conversions.ToString(fieldRight.FormID) + " AND ufr_FieldName = '" + fieldRight.FieldName + "' AND ufr_TableName = '" + fieldRight.TableName + "'");
					if (array.Length > 0)
					{
						array[0]["ufr_AccessRight"] = fieldRight.AccessRight;
						continue;
					}
					DataRow dataRow = ds.Tables[0].NewRow();
					dataRow["ufr_ID"] = num;
					dataRow["FormID"] = fieldRight.FormID;
					dataRow["ufr_FieldName"] = fieldRight.FieldName;
					dataRow["ufr_TableName"] = fieldRight.TableName;
					dataRow["ufr_AccessRight"] = fieldRight.AccessRight;
					ds.Tables[0].Rows.Add(dataRow);
					num = checked(num - 1);
				}
			}
		}

		public void AppendFormRights(DataSet ds, string secCode)
		{
			if (ds == null || ds.Tables.Count == 0)
			{
				return;
			}
			Init();
			int num = -1;
			foreach (FormRight formRight in _FormRights)
			{
				if (Operators.CompareString(secCode.ToLower(CultureInfo.InvariantCulture), formRight.SecurityCode.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					DataRow[] array = ds.Tables[0].Select("ucr_FormID = " + Conversions.ToString(formRight.FormID) + " AND frm_SecurityCode = '" + formRight.SecurityCode + "'");
					if (array.Length > 0)
					{
						array[0]["ucr_AccessRight"] = formRight.AccessRight;
						continue;
					}
					DataRow dataRow = ds.Tables[0].NewRow();
					dataRow["ucr_ID"] = num;
					dataRow["ucr_FormID"] = formRight.FormID;
					dataRow["frm_SecurityCode"] = formRight.SecurityCode;
					dataRow["ucr_AccessRight"] = formRight.AccessRight;
					ds.Tables[0].Rows.Add(dataRow);
					num = checked(num - 1);
				}
			}
		}

		private void Init()
		{
			_FieldRights.Add(new FieldRight(73, "sat_MISIndex", "v_StockAttributes", 0));
			_FieldRights.Add(new FieldRight(100, "per_CraftID", "V_Person", 0));
			_FieldRights.Add(new FieldRight(100, "per_SecurityCardID", "V_Person", 0));
			_FieldRights.Add(new FieldRight(101, "skl_Name", "V_SkillsByEmployee", 0));
			_FieldRights.Add(new FieldRight(101, "cra_Name", "V_Employee", 0));
			_FieldRights.Add(new FieldRight(101, "emp_WorkTimeModelID", "V_Employee", 0));
			_FieldRights.Add(new FieldRight(72, "usr_VoicePassword", "V_Users", 0));
			_FieldRights.Add(new FieldRight(72, "VoiceProfile", "V_UserVoiceProfiles", 0));
			_FieldRights.Add(new FieldRight(72, "usr_AllVProfilesLED", "V_Users", 0));
			_FieldRights.Add(new FieldRight(72, "usr_VoiceProfileVersionID", "V_Users", 0));
			_FieldRights.Add(new FieldRight(101, "ske_AbilityToExecute", "V_SkillsByEmployee", 0));
			_FieldRights.Add(new FieldRight(47, "dep_CreatePutAwayTaskLED", "v_Depositor", 0));
			_FieldRights.Add(new FieldRight(47, "dep_FindPutLocOnCreationLED", "v_Depositor", 0));
			_FieldRights.Add(new FieldRight(47, "dep_ConfirmBackOrderLED", "v_Depositor", 0));
			_FieldRights.Add(new FieldRight(47, "PutawayScenario", "V_DepositorParameterLS", 0));
			_FieldRights.Add(new FieldRight(47, "dpl_LeavePickingPriorityLED", "V_DepositorParameterLS", 0));
			_FieldRights.Add(new FieldRight(47, "dpm_RequiredLED", "V_DepPOMasterAttr", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_BondLocationID", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_PutawayScenarioID", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_ReplThreshold", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_UnlinkedReserveReasonID", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_TaskLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_POCodeGenerateLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_SplitStockItemsLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_PuttingOverrideLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_ChangeStockWithTasksLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_WarnForStockTasksLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_DelFreeReplTaskLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_NoAutoERDetailLinkLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_IgnoreCapacityOnReplLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(47, "ContainerAttribute", "V_DepContainerAttribute", 0));
			_FieldRights.Add(new FieldRight(47, "ReceiptAttribute", "V_DepPOMasterAttr", 0));
			_FieldRights.Add(new FieldRight(47, "ratCodeName", "V_DepPORctAttr", 0));
			_FieldRights.Add(new FieldRight(47, "dep_LoadPlanItemLine2", "v_Depositor", 0));
			_FieldRights.Add(new FieldRight(47, "dep_LoadPlanItemLine2", "v_Depositor", 0));
			_FieldRights.Add(new FieldRight(47, "patCodeName", "v_DepositorFSAttribute", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_CheckTopPTInMustReplLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_DefaultDeliveryDuration", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_MapTypename", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_MapAssembly", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_MapServerPort", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_MapServerName", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_CheckUnroutedOrdersLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_ListNoAgencyOrdersByGSLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_PickCountPlanCodeFormat", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_PickCountPlanDescription", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_NoMixedSectorShipmentsLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(41, "lpm_NoUseOtherSectorTruckLED", "V_LSParameters", 0));
			_FieldRights.Add(new FieldRight(98, "ust_DirectIssueLED", "V_ResourceDataByLU", 0));
			_FieldRights.Add(new FieldRight(98, "ust_DirectReceiptLED", "V_ResourceDataByLU", 0));
			_FieldRights.Add(new FieldRight(98, "ust_ProductionReceiptLocID", "V_ResourceDataByLU", 0));
			_FieldRights.Add(new FieldRight(40, "cmp_DOYID", "", 0));
			_FieldRights.Add(new FieldRight(1, "loc_CheckDigits", "V_Location", 0));
			_FieldRights.Add(new FieldRight(1, "loc_ERPStoreID", "V_Location", 0));
			_FieldRights.Add(new FieldRight(1, "SourceLocationCode", "V_LocReplLoc", 0));
			_FieldRights.Add(new FieldRight(1, "lpc_ReplThreshold", "V_LocProdConstraint", 0));
			_FieldRights.Add(new FieldRight(1, "loc_ReplWholeContainerLED", "v_location", 0));
			_FieldRights.Add(new FieldRight(1, "loc_ReplenishSourceLED", "v_location", 0));
			_FieldRights.Add(new FieldRight(1, "loc_ReplenishTargetLED", "v_location", 0));
			_FieldRights.Add(new FieldRight(24, "prd_PhantomLED", "V_Product", 0));
			_FieldRights.Add(new FieldRight(24, "prd_KeepKitInvLED", "V_Product", 0));
			_FieldRights.Add(new FieldRight(24, "prd_KeepPickTasksInSULED", "V_Product", 0));
			_FieldRights.Add(new FieldRight(24, "prd_PutByFIFOLED", "V_Product", 0));
			_FieldRights.Add(new FieldRight(24, "prd_TryPutInPickingSectorLED", "V_Product", 0));
			_FieldRights.Add(new FieldRight(24, "pls_MinReplQty", "V_ProductLS", 0));
			_FieldRights.Add(new FieldRight(24, "psa_UseInInvLED", "V_ProductStockAttributes", 0));
			_FieldRights.Add(new FieldRight(24, "psa_UseInInvExtLED", "V_ProductStockAttributes", 0));
			_FieldRights.Add(new FieldRight(24, "BondDescription", "V_Productbond", 0));
			_FieldRights.Add(new FieldRight(24, "pbd_Quantity", "V_Productbond", 0));
			_FieldRights.Add(new FieldRight(24, "pbd_UnitDescription", "V_Productbond", 0));
			_FieldRights.Add(new FieldRight(51, "rct_PurchaseOrderID", "v_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "ChargeType", "V_ReceiptCharge", 0));
			_FieldRights.Add(new FieldRight(51, "cht_Charge", "V_ReceiptCharge", 0));
			_FieldRights.Add(new FieldRight(51, "rct_BilledLED", "V_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "rct_WorkOrderID", "V_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "rct_TrailerID", "V_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "rct_AgencyID", "V_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "rct_DriverID", "v_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "rct_TruckID", "v_Receipt", 0));
			_FieldRights.Add(new FieldRight(51, "Clark", "V_ReceiptClark", 0));
			_FieldRights.Add(new FieldRight(48, "sud_GeoSectorID", "V_SupplierDelivery", 0));
			_FieldRights.Add(new FieldRight(55, "rts_GeoSectorID", "v_ReturnSender", 0));
			_FieldRights.Add(new FieldRight(55, "ret_TrailerID", "v_Return", 0));
			_FieldRights.Add(new FieldRight(55, "ret_AgencyID", "v_Return", 0));
			_FieldRights.Add(new FieldRight(55, "ret_TruckID", "v_Return", 0));
			_FieldRights.Add(new FieldRight(55, "ret_DriverID", "v_Return", 0));
			_FieldRights.Add(new FieldRight(55, "Clark", "V_ReturnClark", 0));
			_FieldRights.Add(new FieldRight(12, "odv_GeoSectorID", "V_OrderDelivery", 0));
			_FieldRights.Add(new FieldRight(12, "ost_AgencyZoneID", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(12, "ost_AgencyID", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(12, "ost_RoutedLED", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(12, "ost_NonDeliveryActionID", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(12, "ost_DelayReasonID", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(12, "ord_DepositorDocument", "V_OrderInfo", 0));
			_FieldRights.Add(new FieldRight(12, "ChargeType", "V_OrderCharge", 0));
			_FieldRights.Add(new FieldRight(12, "cht_Charge", "V_OrderCharge", 0));
			_FieldRights.Add(new FieldRight(12, "ord_BilledLED", "V_OrderInfo", 0));
			_FieldRights.Add(new FieldRight(12, "ord_WorkOrderID", "V_OrderInfo", 0));
			_FieldRights.Add(new FieldRight(12, "ocd_ServiceLevelID", "V_OrderContactDetails", 0));
			_FieldRights.Add(new FieldRight(12, "ost_ShipmentID", "V_OrderShipment", 0));
			_FieldRights.Add(new FieldRight(21, "ort_SupplyProductionLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_DepositorTransferLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_SplitOrderShipLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CreateBackOrderLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CreateProdOrderLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ReleaseProdOrderLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_PickFromAnyLULED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_TryPickSingleLULED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_NoMergeLinesInPickTaskLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_KeepShortagesPendingLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CancelNoStockOrderLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_FinalTypeName", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_FinalAssemblyName", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_AlgorithmID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ReplAlgorithmID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_NoStockActionID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ShortageSpreadMethod", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_PutawayScenarioID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_BackOrderTypeID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "Ort_CustomListRptName", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ForbidStockSwapLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_WarnOnPolicyBreachLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ForbidPolicyBreachLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_FreePartialPickRestLed", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ItemCancelOnLoadDel", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ItemCancelOnPickDelLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_AutoAllocateLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ManualSortingLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CheckPickingLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_KeepRoutingOnDeallocLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CreateLoadTasksLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_CreateOffTimeReplLED", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_PrePackingAlgorithmID", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(21, "ort_ProcessMethod", "V_OrderType", 0));
			_FieldRights.Add(new FieldRight(43, "cud_GeoSectorID", "V_CustomerDelivery", 0));
			_FieldRights.Add(new FieldRight(43, "cus_FlexibilityIndicator", "V_Customer", 0));
			_FieldRights.Add(new FieldRight(43, "cus_DeliveryDuration", "V_Customer", 0));
			_FieldRights.Add(new FieldRight(43, "cus_RampLED", "V_Customer", 0));
			_FieldRights.Add(new FieldRight(43, "cus_BatchShipLED", "V_Customer", 0));
			_FieldRights.Add(new FieldRight(43, "cul_ShipmentDuration", "V_CustomerLS", 0));
			_FieldRights.Add(new FieldRight(43, "cul_DeliveryZone", "V_CustomerLS", 0));
			_FieldRights.Add(new FieldRight(43, "cul_TrafficIndicator", "V_CustomerLS", 0));
			_FieldRights.Add(new FieldRight(43, "cul_SelfServiceLED", "V_CustomerLS", 0));
			_FieldRights.Add(new FieldRight(43, "MessageName", "V_CustomerLS", 0));
			_FieldRights.Add(new FieldRight(43, "Agency", "V_CustomerLS", 0));
		}
	}

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvTrace")]
	private LVListView _lvTrace;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader1")]
	private ColumnHeader _ColumnHeader1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader2")]
	private ColumnHeader _ColumnHeader2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader3")]
	private ColumnHeader _ColumnHeader3;

	private int[] m_arrFormRights;

	public const int RIGHT_NOACCESS = 0;

	public const int RIGHT_READ = 1;

	public const int RIGHT_ADD = 2;

	public const int RIGHT_EDIT = 4;

	public const int RIGHT_DELETE = 8;

	public const int RIGHT_PRINT = 16;

	public const int RIGHT_EXPORT = 32;

	public const int RIGHT_EXPORTMANAGE = 64;

	public virtual LVListView lvTrace
	{
		[CompilerGenerated]
		get
		{
			return _lvTrace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lvTrace_ItemActivate;
			LVListView.GetMenuOptionsEventHandler obj = lvTrace_GetMenuOptions;
			LVListView lVListView = _lvTrace;
			if (lVListView != null)
			{
				lVListView.ItemActivate -= value2;
				lVListView.GetMenuOptions -= obj;
			}
			_lvTrace = value;
			lVListView = _lvTrace;
			if (lVListView != null)
			{
				lVListView.ItemActivate += value2;
				lVListView.GetMenuOptions += obj;
			}
		}
	}

	internal virtual ColumnHeader ColumnHeader1
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader1 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader2
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader2 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader3
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader3 = value;
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmSQLTrace));
		this._lvTrace = new Mantis.LVision.Win32.LVListView();
		this._ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader3 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._lvTrace.AllowEdit = true;
		this._lvTrace.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this._ColumnHeader1, this._ColumnHeader3, this._ColumnHeader2 });
		this._lvTrace.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvTrace.ExtraMessageCodes = new string[12]
		{
			"Search", "OK", "Cancel", "Field", "Edit", "Delete", "reset", "Refresh", "Add", "Value",
			"SelectAll", "GroupBy"
		};
		this._lvTrace.FullRowSelect = true;
		this._lvTrace.ItemInit = null;
		this._lvTrace.Location = new System.Drawing.Point(0, 0);
		this._lvTrace.ManualSorting = false;
		this._lvTrace.Name = "lvTrace";
		this._lvTrace.ParentForm = null;
		this._lvTrace.SelectionInProgress = false;
		this._lvTrace.ShowAdd = true;
		this._lvTrace.ShowCustomizeListView = true;
		this._lvTrace.ShowDelete = true;
		this._lvTrace.ShowEdit = true;
		this._lvTrace.ShowReset = true;
		this._lvTrace.ShowSearch = true;
		this._lvTrace.ShowSelectAll = true;
		this._lvTrace.Size = new System.Drawing.Size(832, 208);
		this._lvTrace.TabIndex = 0;
		this._lvTrace.UseCompatibleStateImageBehavior = false;
		this._lvTrace.View = System.Windows.Forms.View.Details;
		this._ColumnHeader1.Text = "Time";
		this._ColumnHeader1.Width = 100;
		this._ColumnHeader3.Text = "Duration";
		this._ColumnHeader3.Width = 150;
		this._ColumnHeader2.Text = "SQL";
		this._ColumnHeader2.Width = 700;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(832, 208);
		base.Controls.Add(this._lvTrace);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmSQLTrace";
		base.RootElement.ApplyShapeToControl = true;
		base.SecurityCode = "SQLTrace";
		this.Text = "SQL Trace";
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	public frmSQLTrace()
	{
		InitializeComponent();
		LVModule = LogisticVisionModules.AdaptabilityPartner;
	}

	private void lvTrace_ItemActivate(object sender, EventArgs e)
	{
		try
		{
			Interaction.MsgBox(lvTrace.SelectedItems[0].SubItems[2].Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lvTrace_GetMenuOptions(object sender, ListViewMenuEventArgs e)
	{
		if (e.ContextMenuStrip == null)
		{
			e.ContextMenuStrip = new ContextMenuStrip();
		}
		e.ContextMenuStrip.Items.Add("Clear", null, [SpecialName] (object o, EventArgs ee) =>
		{
			lvTrace.Items.Clear();
		});
		e.ContextMenuStrip.Items.Add("Copy", null, [SpecialName] (object o, EventArgs ee) =>
		{
			if (lvTrace.SelectedItems.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ListViewItem selectedItem in lvTrace.SelectedItems)
				{
					stringBuilder.AppendLine(selectedItem.SubItems[2].Text);
				}
				Clipboard.SetText(stringBuilder.ToString());
			}
		});
	}

	public override bool LVInitialize()
	{
		m_arrFormRights = FormRightsByCategories(this, ((ILVMainControls)MainForm).CategoryIDs);
		if (Array.IndexOf(m_arrFormRights, 1) < 0)
		{
			MessageBox.Show(MainForm.GetFormMessage("MSG_NoAccessToForm"), MainForm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		lvTrace.ShowItemToolTips = true;
		return true;
	}

	public static bool IsEasy(LVBasicForm frm)
	{
		if (frm == null)
		{
			return false;
		}
		if (frm is ILVMainForm)
		{
			return ((ILVMainForm)frm).IsEasy;
		}
		if (frm.MainForm != null && frm.MainForm is ILVMainForm)
		{
			return ((ILVMainForm)frm.MainForm).IsEasy;
		}
		return false;
	}

	public static int[] FormRightsByCategories(LVBasicForm frm, string strCategories, string SecurityCode = null)
	{
		int num = 0;
		int[] array = new int[7] { 1, 2, 4, 8, 16, 32, 64 };
		checked
		{
			int[] array2 = new int[Information.UBound(array) + 1];
			if (SecurityCode == null)
			{
				SecurityCode = frm.SecurityCode;
			}
			WsUsers wsUsers = new WsUsers();
			if (Operators.CompareString(SecurityCode, string.Empty, TextCompare: false) == 0)
			{
				return array;
			}
			DataSet dataSet = wsUsers.OpenFormsBySecurityCode(SecurityCode, frm);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				frm.FormID = Conversions.ToInteger(dataSet.Tables[0].Rows[0]["frm_ID"]);
			}
			if (dataSet.Tables[0].Rows.Count == 0)
			{
				return array;
			}
			dataSet = wsUsers.FormRightsByCategories(strCategories, SecurityCode, frm);
			if (IsEasy(frm))
			{
				EasyRights easyRights = new EasyRights();
				easyRights.AppendFormRights(dataSet, SecurityCode);
			}
			if (Strings.Split(strCategories, ",").Length != dataSet.Tables[0].Rows.Count)
			{
				int num2 = array.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					array2[i] = 0;
				}
			}
			else
			{
				int num3 = 0;
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					num = ((num3 != 0) ? Conversions.ToInteger(Operators.AndObject(num, row["ucr_AccessRight"])) : Conversions.ToInteger(row["ucr_AccessRight"]));
					num3++;
				}
				int num4 = array.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					if ((num & array[i]) == array[i])
					{
						array2[i] = array[i];
					}
					else
					{
						array2[i] = 0;
					}
				}
			}
			return array2;
		}
	}
}
