using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ScenarioStart : ScenarioFlow
{
	public string Where;

	public string OrderBy;

	public string Script;

	public int MaxSteps;

	public ScenarioFlow NextCode;

	public string From;

	public string SelectField;

	public string ReplenishmentTargetWhere;

	public string ReplenishmentTaskFilter;

	public ScenarioStart()
	{
	}

	public ScenarioStart(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "MaxSteps", MaxSteps, typeof(int));
		SerializeTools.ValueAdd(info, "Where", Where, typeof(string));
		SerializeTools.ValueAdd(info, "OrderBy", OrderBy, typeof(string));
		SerializeTools.ValueAdd(info, "Script", Script, typeof(string));
		SerializeTools.ValueAdd(info, "NextCode", NextCode, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "From", From, typeof(string));
		SerializeTools.ValueAdd(info, "SelectField", SelectField, typeof(string));
		SerializeTools.ValueAdd(info, "ReplenishmentTargetWhere", ReplenishmentTargetWhere, typeof(string));
		SerializeTools.ValueAdd(info, "ReplenishmentTaskFilter", ReplenishmentTaskFilter, typeof(string));
	}

	public override void Serialize_New(SerializationInfo info, StreamingContext context)
	{
		MaxSteps = SerializeTools.ValueGet(info, "MaxSteps", 0);
		Where = SerializeTools.ValueGet(info, "Where");
		OrderBy = SerializeTools.ValueGet(info, "OrderBy");
		Script = SerializeTools.ValueGet(info, "Script");
		NextCode = SerializeTools.ValueGet<ScenarioFlow>(info, "NextCode", null);
		From = SerializeTools.ValueGet(info, "From");
		SelectField = SerializeTools.ValueGet(info, "SelectField");
		ReplenishmentTargetWhere = SerializeTools.ValueGet(info, "ReplenishmentTargetWhere");
		ReplenishmentTaskFilter = SerializeTools.ValueGet(info, "ReplenishmentTaskFilter");
	}
}
