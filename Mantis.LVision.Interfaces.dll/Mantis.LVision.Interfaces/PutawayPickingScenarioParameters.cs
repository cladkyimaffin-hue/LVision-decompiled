using System.Data;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class PutawayPickingScenarioParameters
{
	public int OrderShipGroupItemID { get; set; }

	public int OrderShipItemID { get; set; }

	public int OrderShipmentGroupID { get; set; }

	public int OrderShipmentID { get; set; }

	public DataSet Container { get; set; }

	public DataSet Stock { get; set; }

	public DataSet StockPackType { get; set; }

	public DataSet StockAttrValues { get; set; }

	public DataSet StockAttrValuesEx { get; set; }

	public object Quantity
	{
		get;
		[CompilerGenerated]
		set
		{
			field = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public bool Split { get; set; }

	public IDbConnection Connection { get; set; }

	public IDbTransaction Transaction { get; set; }

	public ILVisionForm Args { get; set; }

	public bool IsMixedPallete { get; set; }

	public bool FindFinalPickingLocation { get; set; }

	public int ReplenishmentTaskID { get; set; }
}
