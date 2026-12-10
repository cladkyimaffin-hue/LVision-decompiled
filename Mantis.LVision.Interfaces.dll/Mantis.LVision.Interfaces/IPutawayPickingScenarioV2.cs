using System.Data;

namespace Mantis.LVision.Interfaces;

public interface IPutawayPickingScenarioV2
{
	bool PutAway(PutawayPickingScenarioParameters e, ref int LocationID, ref string LocationCode, ref DataSet dsPackTypePut, ref int LocationBuildingID, ref string NewLocationCapacity);
}
