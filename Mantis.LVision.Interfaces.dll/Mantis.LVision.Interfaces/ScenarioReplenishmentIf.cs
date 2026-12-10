using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ScenarioReplenishmentIf : ScenarioFlow
{
	public bool IgnoreLocationContent;

	public bool UseFixDynamicRepl;

	public string Script;

	public ScenarioFlow Yes;

	public ScenarioFlow No;

	public int RoundDown;

	public ScenarioReplenishmentIf()
	{
	}

	public ScenarioReplenishmentIf(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "UseFixDynamicRepl", UseFixDynamicRepl, typeof(bool));
		SerializeTools.ValueAdd(info, "IgnoreLocationContent", IgnoreLocationContent, typeof(bool));
		SerializeTools.ValueAdd(info, "Script", Script, typeof(string));
		SerializeTools.ValueAdd(info, "Yes", Yes, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "No", No, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "RoundDown", RoundDown, typeof(int));
	}

	public override void Serialize_New(SerializationInfo info, StreamingContext context)
	{
		UseFixDynamicRepl = SerializeTools.ValueGet(info, "UseFixDynamicRepl", defaultValue: false);
		IgnoreLocationContent = SerializeTools.ValueGet(info, "IgnoreLocationContent", defaultValue: false);
		Script = SerializeTools.ValueGet(info, "Script", Script);
		Yes = SerializeTools.ValueGet<ScenarioFlow>(info, "Yes", null);
		No = SerializeTools.ValueGet<ScenarioFlow>(info, "No", null);
		RoundDown = SerializeTools.ValueGet(info, "RoundDown", 0);
	}
}
