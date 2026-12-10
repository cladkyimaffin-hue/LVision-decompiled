using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ScenarioCode : ScenarioFlow
{
	public string Where;

	public string OrderBy;

	public ScenarioFlow NextCode;

	public bool WholeParentQuantity;

	public bool WholeTopQuantity;

	public string ReplenishmentTaskFilter;

	public bool DisableReplenishment;

	public string DisableReplenishmentSQL;

	public string AssemblyName;

	public string TypeName;

	public string Tag;

	public int ForceTaskStock;

	public WholeQuantityRoundType WholeQuantityRound;

	public bool ForceReplenishment { get; set; }

	public string ForceReplenishmentSQL { get; set; }

	public ScenarioCode()
	{
	}

	public ScenarioCode(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializeTools.ValueAdd(info, "Where", Where, typeof(string));
		SerializeTools.ValueAdd(info, "OrderBy", OrderBy, typeof(string));
		SerializeTools.ValueAdd(info, "WholeParentQuantity", WholeParentQuantity, typeof(bool));
		SerializeTools.ValueAdd(info, "DisableReplenishmentSQL", DisableReplenishmentSQL, typeof(string));
		SerializeTools.ValueAdd(info, "DisableReplenishment", DisableReplenishment, typeof(bool));
		SerializeTools.ValueAdd(info, "NextCode", NextCode, typeof(ScenarioFlow));
		SerializeTools.ValueAdd(info, "WholeTopQuantity", WholeTopQuantity, typeof(bool));
		SerializeTools.ValueAdd(info, "ReplenishmentTaskFilter", ReplenishmentTaskFilter, typeof(string));
		SerializeTools.ValueAdd(info, "AssemblyName", AssemblyName, typeof(string));
		SerializeTools.ValueAdd(info, "TypeName", TypeName, typeof(string));
		SerializeTools.ValueAdd(info, "Tag", Tag, typeof(string));
		SerializeTools.ValueAdd(info, "ForceTaskStock", ForceTaskStock, typeof(int));
		SerializeTools.ValueAdd(info, "WholeQuantityRound", WholeQuantityRound, typeof(int));
		SerializeTools.ValueAdd(info, "ForceReplenishmentSQL", ForceReplenishmentSQL, typeof(string));
		SerializeTools.ValueAdd(info, "ForceReplenishment", ForceReplenishment, typeof(bool));
	}

	public override void Serialize_New(SerializationInfo info, StreamingContext context)
	{
		Where = SerializeTools.ValueGet(info, "Where");
		OrderBy = SerializeTools.ValueGet(info, "OrderBy");
		WholeParentQuantity = SerializeTools.ValueGet(info, "WholeParentQuantity", defaultValue: false);
		NextCode = SerializeTools.ValueGet<ScenarioFlow>(info, "NextCode", null);
		WholeTopQuantity = SerializeTools.ValueGet(info, "WholeTopQuantity", defaultValue: false);
		ReplenishmentTaskFilter = SerializeTools.ValueGet(info, "ReplenishmentTaskFilter");
		DisableReplenishment = SerializeTools.ValueGet(info, "DisableReplenishment", defaultValue: false);
		DisableReplenishmentSQL = SerializeTools.ValueGet(info, "DisableReplenishmentSQL");
		AssemblyName = SerializeTools.ValueGet(info, "AssemblyName");
		TypeName = SerializeTools.ValueGet(info, "TypeName");
		Tag = SerializeTools.ValueGet(info, "Tag", Tag);
		ForceTaskStock = SerializeTools.ValueGet(info, "ForceTaskStock", 0);
		WholeQuantityRound = SerializeTools.ValueGet(info, "WholeQuantityRound", WholeQuantityRoundType.DOWN);
		ForceReplenishment = SerializeTools.ValueGet(info, "ForceReplenishment", defaultValue: false);
		ForceReplenishmentSQL = SerializeTools.ValueGet(info, "ForceReplenishmentSQL");
	}
}
