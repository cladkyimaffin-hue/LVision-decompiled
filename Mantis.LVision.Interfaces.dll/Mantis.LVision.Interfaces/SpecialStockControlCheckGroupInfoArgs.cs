using System.Data;

namespace Mantis.LVision.Interfaces;

public class SpecialStockControlCheckGroupInfoArgs
{
	public DataRow rowItem;

	public DataSet dsItems;

	public DataRow[] rowsItem;

	public string[] AttrColumns;

	public string DataValue;

	public string TypeName;

	public string AssemblyName;

	public DataSet dsExternalData;
}
