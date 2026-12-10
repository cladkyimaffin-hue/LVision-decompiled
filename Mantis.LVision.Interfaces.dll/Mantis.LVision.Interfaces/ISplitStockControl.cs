using System.Data;

namespace Mantis.LVision.Interfaces;

public interface ISplitStockControl
{
	ILVisionForm args { get; set; }

	IDbConnection con { get; set; }

	IDbTransaction trans { get; set; }

	void SplitQuantities(DataSet dsProducts, DataSet dsOrderShipments, string FulfilledMessage, string PartialfullifiedMessage, bool bCancelNoFreeRows, string IDs, string CancelMessage);

	void SplitMaximumDispersion(DataSet dsProducts, DataSet dsOrderShipments, string FulfilledMessage, string PartialfullifiedMessage, bool bCancelNoFreeRows, string IDs, string CancelMessage);

	void SplitPerCentQuantities(DataSet dsProducts, DataSet dsOrderShipments, string FulfilledMessage, string PartialfullifiedMessage, bool bCancelNoFreeRows, string IDs, string CancelMessage);
}
