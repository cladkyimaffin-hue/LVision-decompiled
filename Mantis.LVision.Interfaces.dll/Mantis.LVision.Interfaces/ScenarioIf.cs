using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ScenarioIf : ScenarioFlow
{
	public string Script;

	public ScenarioFlow Yes;

	public ScenarioFlow No;

	public ScenarioIf()
	{
	}

	public ScenarioIf(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "Script", Script, typeof(string));
		SerializeTools.ValueAdd(info, "Yes", Yes, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "No", No, typeof(ScenarioFlow));
	}

	public override void Serialize_New(SerializationInfo info, StreamingContext context)
	{
		Script = SerializeTools.ValueGet(info, "Script");
		Yes = SerializeTools.ValueGet<ScenarioFlow>(info, "Yes", null);
		No = SerializeTools.ValueGet<ScenarioFlow>(info, "No", null);
	}
}
