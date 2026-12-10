using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfStatistics : ISerializable
{
	public int Dafa;

	public int Relocate;

	public int Receipt;

	public int Picking;

	public int Replenishment;

	public int Put;

	public int Loading;

	public int ProductionTransfer;

	public int ReceiptProduced;

	public int TransLUTransfer;

	public int Returns;

	public int Sorting;

	public int Counting;

	public int Packing;

	public int Unloading;

	public double charsIn;

	public double charsOut;

	public RfStatistics()
	{
	}

	public virtual void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void Serialize_New(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		try
		{
			SerializeTools.ValueAdd(info, "Dafa", Dafa, typeof(int));
			SerializeTools.ValueAdd(info, "Relocate", Relocate, typeof(int));
			SerializeTools.ValueAdd(info, "Receipt", Receipt, typeof(int));
			SerializeTools.ValueAdd(info, "Picking", Picking, typeof(int));
			SerializeTools.ValueAdd(info, "Replenishment", Replenishment, typeof(int));
			SerializeTools.ValueAdd(info, "Put", Put, typeof(int));
			SerializeTools.ValueAdd(info, "Loading", Loading, typeof(int));
			SerializeTools.ValueAdd(info, "ProductionTransfer", ProductionTransfer, typeof(int));
			SerializeTools.ValueAdd(info, "ReceiptProduced", ReceiptProduced, typeof(int));
			SerializeTools.ValueAdd(info, "TransLUTransfer", TransLUTransfer, typeof(int));
			SerializeTools.ValueAdd(info, "Returns", Returns, typeof(int));
			SerializeTools.ValueAdd(info, "Sorting", Sorting, typeof(int));
			SerializeTools.ValueAdd(info, "Counting", Counting, typeof(int));
			SerializeTools.ValueAdd(info, "Packing", Packing, typeof(int));
			SerializeTools.ValueAdd(info, "Unloading", Unloading, typeof(int));
			SerializeTools.ValueAdd(info, "charsIn", charsIn, typeof(double));
			SerializeTools.ValueAdd(info, "charsOut", charsOut, typeof(double));
			Serialize_GetObjectData(info, context);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetObjectData
		this.GetObjectData(info, context);
	}

	public RfStatistics(SerializationInfo info, StreamingContext context)
	{
		Dafa = SerializeTools.ValueGet(info, "Dafa", 0);
		Relocate = SerializeTools.ValueGet(info, "Relocate", 0);
		Receipt = SerializeTools.ValueGet(info, "Receipt", 0);
		Picking = SerializeTools.ValueGet(info, "Picking", 0);
		Replenishment = SerializeTools.ValueGet(info, "Replenishment", 0);
		Put = SerializeTools.ValueGet(info, "Put", 0);
		Loading = SerializeTools.ValueGet(info, "Loading", 0);
		ProductionTransfer = SerializeTools.ValueGet(info, "ProductionTransfer", 0);
		ReceiptProduced = SerializeTools.ValueGet(info, "ReceiptProduced", 0);
		TransLUTransfer = SerializeTools.ValueGet(info, "TransLUTransfer", 0);
		Returns = SerializeTools.ValueGet(info, "Returns", 0);
		Sorting = SerializeTools.ValueGet(info, "Sorting", 0);
		Counting = SerializeTools.ValueGet(info, "Counting", 0);
		Packing = SerializeTools.ValueGet(info, "Packing", 0);
		Unloading = SerializeTools.ValueGet(info, "Unloading", 0);
		charsIn = SerializeTools.ValueGet(info, "charsIn", 0.0);
		charsOut = SerializeTools.ValueGet(info, "charsOut", 0.0);
		Serialize_New(info, context);
	}
}
