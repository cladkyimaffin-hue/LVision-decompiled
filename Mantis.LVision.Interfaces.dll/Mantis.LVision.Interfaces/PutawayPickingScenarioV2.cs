using System;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class PutawayPickingScenarioV2 : IPutawayPickingScenarioV2
{
	public virtual bool PutAway(PutawayPickingScenarioParameters e, ref int LocationID, ref string LocationCode, ref DataSet dsPackTypePut, ref int LocationBuildingID, ref string NewLocationCapacity)
	{
		throw new NotImplementedException();
	}

	bool IPutawayPickingScenarioV2.PutAway(PutawayPickingScenarioParameters e, ref int LocationID, ref string LocationCode, ref DataSet dsPackTypePut, ref int LocationBuildingID, ref string NewLocationCapacity)
	{
		//ILSpy generated this explicit interface implementation from .override directive in PutAway
		return this.PutAway(e, ref LocationID, ref LocationCode, ref dsPackTypePut, ref LocationBuildingID, ref NewLocationCapacity);
	}
}
