using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class MethodArgsSendMessage : ISerializable
{
	public int Id;

	public string Message;

	public string From;

	public MethodArgsSendMessage()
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
			SerializeTools.ValueAdd(info, "Message", Message, typeof(string));
			SerializeTools.ValueAdd(info, "From", From, typeof(string));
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

	public MethodArgsSendMessage(SerializationInfo info, StreamingContext context)
	{
		Id = SerializeTools.ValueGet(info, "Id", 0);
		Message = SerializeTools.ValueGet(info, "Message");
		From = SerializeTools.ValueGet(info, "From");
		Serialize_New(info, context);
	}
}
