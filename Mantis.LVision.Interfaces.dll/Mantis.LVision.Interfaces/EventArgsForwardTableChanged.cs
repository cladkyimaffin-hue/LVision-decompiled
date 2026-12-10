using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class EventArgsForwardTableChanged : EventArgs, ISerializable
{
	public int Id;

	public string Table;

	public EventArgsForwardTableChanged()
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
			SerializeTools.ValueAdd(info, "Id", Id, typeof(int));
			SerializeTools.ValueAdd(info, "Table", Table, typeof(string));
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

	public EventArgsForwardTableChanged(SerializationInfo info, StreamingContext context)
	{
		Id = SerializeTools.ValueGet(info, "Id", 0);
		Table = SerializeTools.ValueGet(info, "Table");
		Serialize_New(info, context);
	}
}
