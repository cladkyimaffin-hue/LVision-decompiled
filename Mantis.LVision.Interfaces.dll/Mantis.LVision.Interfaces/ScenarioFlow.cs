using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public abstract class ScenarioFlow : ISerializable
{
	public string Text;

	public string Identifier;

	public ScenarioFlow()
	{
	}

	public ScenarioFlow(SerializationInfo info, StreamingContext context)
	{
		Text = SerializeTools.ValueGet(info, "Text");
		Identifier = SerializeTools.ValueGet(info, "Identifier");
		Serialize_New(info, context);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "Text", Text, typeof(string));
		SerializeTools.ValueAdd(info, "Identifier", Identifier, typeof(string));
		Serialize_GetObjectData(info, context);
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetObjectData
		this.GetObjectData(info, context);
	}

	public abstract void Serialize_GetObjectData(SerializationInfo info, StreamingContext context);

	public abstract void Serialize_New(SerializationInfo info, StreamingContext context);
}
