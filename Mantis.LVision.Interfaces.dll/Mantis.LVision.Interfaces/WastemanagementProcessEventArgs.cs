using System.Data;

namespace Mantis.LVision.Interfaces;

public class WastemanagementProcessEventArgs
{
	public bool Cancel;

	public ILVisionForm args { get; set; }

	public string transactionCode { get; set; }

	public int stockPackTypeID { get; set; }

	public DataSet dsContainer { get; set; }

	public DataSet dsStock { get; set; }

	public DataSet dsStockPackType { get; set; }

	public DataSet dsStockAttributesValues { get; set; }

	public DataSet dsStockAttributesValuesEx { get; set; }

	public IDbConnection Con { get; set; }

	public IDbTransaction Trans { get; set; }

	public WasteAction Action { get; set; }
}
