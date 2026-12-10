using System.Data;

namespace Mantis.LVision.Interfaces;

public class InsertContainerBeforeCommitArgs
{
	public DataSet ParentStockContainer;

	public DataSet StockContainer;

	public DataSet Stock;

	public DataSet StockPackType;

	public DataSet StockAttributesValues;

	public DataSet StockAttributesValuesEX;

	public DataSet SerialNumber;

	public int receiptID;

	public int[] receiptItemID;

	public int returnID;

	public int[] returnItemID;

	public int PileID;

	public double[] ItemQuantity;

	public int Duration;

	public string TransactionCode;

	public int ShipContainerID;
}
