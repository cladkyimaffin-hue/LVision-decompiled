using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class EventArgsAlert : EventArgs, ISerializable
{
	public int Id;

	public string Host;

	public string User;

	public string Message;

	[OptionalField]
	public int MessageId;

	public EventArgsAlert()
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
			SerializeTools.ValueAdd(info, "Host", Host, typeof(string));
			SerializeTools.ValueAdd(info, "User", User, typeof(string));
			SerializeTools.ValueAdd(info, "Message", Message, typeof(string));
			SerializeTools.ValueAdd(info, "MessageId", MessageId, typeof(int));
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

	public EventArgsAlert(SerializationInfo info, StreamingContext context)
	{
		Id = SerializeTools.ValueGet(info, "Id", 0);
		Host = SerializeTools.ValueGet(info, "Host");
		User = SerializeTools.ValueGet(info, "User");
		Message = SerializeTools.ValueGet(info, "Message");
		MessageId = SerializeTools.ValueGet(info, "MessageId", 0);
		Serialize_New(info, context);
	}
}
