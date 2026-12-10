using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ScenarioReplenishmentStart : ScenarioFlow
{
	public bool FillLocation;

	public int MaxSteps;

	public ScenarioFlow NextCode;

	public bool CheckAllSteps;

	public bool IgnoreCoexistance;

	public ScenarioReplenishmentStart()
	{
	}

	public ScenarioReplenishmentStart(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "MaxSteps", MaxSteps, typeof(int));
		SerializeTools.ValueAdd(info, "FillLocation", FillLocation, typeof(bool));
		SerializeTools.ValueAdd(info, "NextCode", NextCode, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "CheckAllSteps", CheckAllSteps, typeof(bool));
		SerializeTools.ValueAdd(info, "IgnoreCoexistance", IgnoreCoexistance, typeof(bool));
	}

	public override void Serialize_New(SerializationInfo info, StreamingContext context)
	{
		MaxSteps = SerializeTools.ValueGet(info, "MaxSteps", 0);
		FillLocation = SerializeTools.ValueGet(info, "FillLocation", defaultValue: false);
		NextCode = SerializeTools.ValueGet<ScenarioFlow>(info, "NextCode", null);
		CheckAllSteps = SerializeTools.ValueGet(info, "CheckAllSteps", defaultValue: false);
		IgnoreCoexistance = SerializeTools.ValueGet(info, "IgnoreCoexistance", defaultValue: false);
	}
}
