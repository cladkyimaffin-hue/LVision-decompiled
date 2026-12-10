using System;

namespace Mantis.LVision.Interfaces;

public class POSuggestionParameters
{
	public string ExtraProductsGroupby { get; set; }

	public string ExtraOrderHistoryFrom { get; set; }

	public string ExtraOrderHistoryWhere { get; set; }

	public string ExtraOrderHistoryGroupBy { get; set; }

	public string ExtraOrdersPendingFrom { get; set; }

	public string ExtraOrdersPendingWhere { get; set; }

	public string ExtraOrdersPendingGroupBy { get; set; }

	public string ExtraPOPendingFrom { get; set; }

	public string ExtraPOPendingWhere { get; set; }

	public string ExtraPOPendingGroupBy { get; set; }

	public string ExtraStockFreeFrom { get; set; }

	public string ExtraStockFreeWhere { get; set; }

	public string ExtraStockFreeGroupBy { get; set; }

	public string ExtraReceiptPendingFrom { get; set; }

	public string ExtraReceiptPendingWhere { get; set; }

	public string ExtraReceiptPendingGroupBy { get; set; }

	public int ReorderReviewPeriod { get; set; }

	public int DemandHistoryDepth { get; set; }

	public int LeadTime { get; set; }

	public DateTime? DemandPeriodEnd { get; set; }

	public int SiteID { get; set; }

	public bool PendingPurchaseOrder { get; set; }

	public bool WithoutSupplier { get; set; }

	public int PageSize { get; set; }
}
