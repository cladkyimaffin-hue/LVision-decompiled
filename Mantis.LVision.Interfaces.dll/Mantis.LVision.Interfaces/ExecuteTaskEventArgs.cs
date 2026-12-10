using System.Collections.Generic;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class ExecuteTaskEventArgs
{
	public List<int> Tasks { get; set; }

	public DataSet TasksDataSets { get; set; }

	public IDbConnection Connection { get; set; }

	public IDbTransaction Transaction { get; set; }

	public ILVisionForm Args { get; set; }
}
