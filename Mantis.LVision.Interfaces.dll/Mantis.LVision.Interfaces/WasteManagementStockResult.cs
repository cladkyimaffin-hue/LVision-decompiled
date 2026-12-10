using System.Data;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class WasteManagementStockResult
{
	public string TransactionCode { get; set; }

	public DataSet dsStockContainer { get; set; }

	public DataSet dsStock { get; set; }

	public DataSet dsStockPackType { get; set; }

	public DataSet dsStockAttributes { get; set; }

	public DataSet dsStockAttributesEx { get; set; }

	public object Reserved
	{
		get;
		[CompilerGenerated]
		set
		{
			field = RuntimeHelpers.GetObjectValue(value);
		}
	}
}
