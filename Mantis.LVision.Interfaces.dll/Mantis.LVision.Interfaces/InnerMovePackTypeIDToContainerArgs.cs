using System;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class InnerMovePackTypeIDToContainerArgs
{
	public long PackTypeID;

	public double Quantity;

	public double QuantityFree;

	public long TargetContainerID;

	public ILVisionForm Arguments;

	public string TransactionCode;

	public AlternateUnits AlternateUnit;

	public DataSet BondStock;

	public DataSet BonStockPackType;

	public DataSet SerialNumbers;

	public int ToStockPackTypeID;

	public int ToStockID;

	public int Duration;

	public string PackingSSCC;

	public int PackingLocationID;

	public int PackingUnitID;

	public decimal PackingDeadWeight;

	public Action<IDbConnection, IDbTransaction, InnerMovePackTypeIDToContainerArgs> BeforeCommit;
}
