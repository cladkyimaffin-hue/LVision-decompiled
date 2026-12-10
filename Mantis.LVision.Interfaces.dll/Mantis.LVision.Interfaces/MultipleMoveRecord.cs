using System.Data;

namespace Mantis.LVision.Interfaces;

public class MultipleMoveRecord
{
	public double Quantity;

	public double StockQuantity;

	public double StockQuantityFree;

	public int StockPackTypeID;

	public AlternateUnits pAlternateUnit;

	public int ContainerID;

	public string Product;

	public string PackType;

	public DataSet dsStockBond;

	public DataSet dsStockPackTypeBond;

	public DataSet dsSerialNumber;
}
