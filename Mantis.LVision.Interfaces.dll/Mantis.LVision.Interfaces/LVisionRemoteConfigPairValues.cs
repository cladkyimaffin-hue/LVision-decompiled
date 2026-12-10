using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LVisionRemoteConfigPairValues : ISerializable
{
	public string Name { get; set; }

	public string Value { get; set; }

	public LVisionRemoteConfigPairValues()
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
			SerializeTools.ValueAdd(info, "Name", Name, typeof(string));
			SerializeTools.ValueAdd(info, "Value", Value, typeof(string));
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

	public LVisionRemoteConfigPairValues(SerializationInfo info, StreamingContext context)
	{
		Name = SerializeTools.ValueGet<string>(info, "Name", null);
		Value = SerializeTools.ValueGet<string>(info, "Value", null);
		Serialize_New(info, context);
	}
}
