using System;
using System.Data;

namespace Mantis.LVision.Common;

public class LoadPlanParamObject
{
	public int ShipmentID;

	public int TruckID;

	public DateTime RoutingDateFrom;

	public DateTime RoutingDateTo;

	public int GeoSectorID;

	public int LoadPlanID;

	public DataSet dsShipment;

	public DataSet dsShipItems;

	public string ShipmentCode;

	public int WeightID;

	public double WeightValue;

	public int VolumeID;

	public double VolumeValue;

	public double ChargeValue;
}
