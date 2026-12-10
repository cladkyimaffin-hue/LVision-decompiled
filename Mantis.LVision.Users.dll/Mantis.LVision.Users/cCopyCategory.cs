using System.Data;

namespace Mantis.LVision.Users;

public class cCopyCategory
{
	public int SourceID;

	public DataSet[] Datasource;

	public int NewID;

	public cCopyCategory(int xSourceID)
	{
		Datasource = new DataSet[5];
		SourceID = xSourceID;
	}

	~cCopyCategory()
	{
		base.Finalize();
		Datasource = null;
	}
}
