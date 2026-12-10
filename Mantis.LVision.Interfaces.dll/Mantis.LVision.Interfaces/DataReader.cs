using System.Data;

namespace Mantis.LVision.Interfaces;

public class DataReader
{
	public IDbConnection Connection;

	public string SQL;

	public IDataReader Result;

	public int BufferLength;

	public DataReader()
	{
		BufferLength = 50;
	}
}
