using System.Data;

namespace Mantis.LVision.Interfaces;

public interface IPutawayPickingScenario
{
	int OrderShipGroupItemID { get; set; }

	int OrderShipItemID { get; set; }

	int OrderShipmentGroupID { get; set; }

	int OrderShipmentID { get; set; }

	bool PutAway(DataSet dsContainer, DataSet dsStock, DataSet dsStockPackType, DataSet dsStockAttrValues, DataSet dsStockAttrValuesEx, object Quantity, bool bSplit, IDbConnection Con, IDbTransaction trans, ILVisionForm Args, ref int LocationID, ref string LocationCode, ref DataSet dsPackTypePut, bool isMixedPallete, ref int LocationBuildingID, ref string NewLocationCapacity, bool bFindFinalPickingLocation);
}
