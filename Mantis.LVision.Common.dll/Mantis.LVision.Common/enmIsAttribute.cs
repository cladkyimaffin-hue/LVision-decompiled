namespace Mantis.LVision.Common;

public enum enmIsAttribute
{
	PurchaseOrder = 1,
	Receipt = 2,
	Returns = 4,
	Order = 8,
	Customer = 0x10,
	Supplier = 0x20,
	Shipment = 0x40,
	CustomerBranch = 0x80,
	DispatchList = 0x100,
	Document = 0x200,
	Stock = 0x400,
	UNKNOWN = 0x800,
	Container = 0x1000,
	Form = 0x2000
}
