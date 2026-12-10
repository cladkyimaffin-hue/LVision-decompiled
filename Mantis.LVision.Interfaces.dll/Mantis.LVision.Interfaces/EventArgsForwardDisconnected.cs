using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class EventArgsForwardDisconnected : EventArgs, ISerializable
{
	public int Id;

	public EventArgsForwardDisconnected()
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

	public EventArgsForwardDisconnected(SerializationInfo info, StreamingContext context)
	{
		Id = SerializeTools.ValueGet(info, "Id", 0);
		Serialize_New(info, context);
	}
}
