using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsStockPile
{
	public DataSet GetPileByCodeOrSSCC(string strSearch, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPile stockPile = (IStockPile)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPILE, ref oArgs);
		return stockPile.GetPileByCodeOrSSCC(strSearch, frm);
	}

	public DataSet OpenStockPileByPileID(int PileID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPile stockPile = (IStockPile)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPILE, ref oArgs);
		return stockPile.OpenStockPileByPileID(PileID, frm);
	}

	public int GetNextPileCode(int LastPileCode, ref int NewPileID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPile stockPile = (IStockPile)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPILE, ref oArgs);
		return stockPile.GetNextPileCode(LastPileCode, ref NewPileID, frm);
	}

	public int BindContainerByID(int ContainerID, ref int PileID, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPile stockPile = (IStockPile)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPILE, ref oArgs);
		return stockPile.BindSSCCToPile(ContainerID, PileID, frm);
	}

	public int DeleteEmptyPiles(int[] PileIDs, ILVisionForm frm)
	{
		object oArgs = null;
		IStockPile stockPile = (IStockPile)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.STOCKPILE, ref oArgs);
		return stockPile.DeleteEmptyPiles(PileIDs, frm);
	}
}
