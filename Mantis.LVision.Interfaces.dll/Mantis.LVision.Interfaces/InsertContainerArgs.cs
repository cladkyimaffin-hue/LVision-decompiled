using System;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class InsertContainerArgs
{
	public int receiptID;

	public int[] receiptItemID;

	public int returnID;

	public int[] returnItemID;

	public int PileID;

	public double[] ItemQuantity;

	public int Duration;

	public string TransactionCode;

	public int ShipContainerID;

	public Action<IDbConnection, IDbTransaction, ILVisionForm, int, InsertContainerBeforeCommitArgs> BeforeCommit;
}
