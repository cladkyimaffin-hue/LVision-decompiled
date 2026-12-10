using System.Data;

namespace Mantis.LVision.Interfaces;

public class SpecialStockControlInitializeGroupArgs
{
	public DataSet dsItems;

	public string[] AttrColumns;

	public string DataValue;

	public string TypeName;

	public string AssemblyName;

	public DataSet dsData;

	public bool Group;

	public bool ForbidGroup;

	public bool IsAutomatic;
}
