using System;
using System.Collections.Generic;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class AddPackageAfterPackingSettings
{
	public ILVisionForm Args;

	public List<int> OrderShipmentIDs;

	public DataSet dsOrderShipItems;

	public int ShipContainerID;

	public int StockContainerID;

	public double NetWeight;

	public double GrossWeight;

	public double Volume;

	public int WeightUnitID;

	public int VolumeUnitID;

	public int LengthUnitID;

	public double Width;

	public double Height;

	public double Length;

	public string SSCC;

	public bool UOMProvided;

	public bool SkipDuringPacking;

	public Func<string, bool> Progress;
}
