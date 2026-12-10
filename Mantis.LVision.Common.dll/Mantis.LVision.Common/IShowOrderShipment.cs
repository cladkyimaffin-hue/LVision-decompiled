using System.Data;

namespace Mantis.LVision.Common;

public interface IShowOrderShipment
{
	int DepositorID { get; set; }

	string QuantityMessageCode { get; set; }

	bool AllowChangeQuantity { get; set; }

	DataSet OrderShiItemStockDataset { get; set; }

	int[] StockPackTypeIDs { get; set; }
}
