using System.Data;

namespace Mantis.LVision.Interfaces;

public class CreateTaskInfo
{
	public int TransactionID;

	public string ToLocationCode;

	public int ToBuildingID;

	public SequencesInfo SequencesInfo;

	public object DefaultPriorityID;

	public int OrderTypeID;

	public bool bSplitOrderShipment;

	public bool bCreateBackOrder;

	public bool bCancelOrderShipItems;

	public bool bAttrPickPolicy;

	public int AlgorithmID;

	public bool bProposePickTargetLocLED;

	public int PutawayScenarioID;

	public bool bDepositorTransferLED;

	public int BackOrderTypeID;

	public int ReplAlgorithmID;

	public string FinalAssemblyName;

	public string FinalTypeName;

	public int SpecialStockControlID;

	public int AllowReservedLED;

	public int AllowUnsuitableLED;

	public string SpecialStockControlData;

	public string SpecialStockControlCode;

	public string SpecialStockControlAssembly;

	public string SpecialStockControlTypename;

	public ScenarioFlow sFlow;

	public int locPickingTypeID;

	public int locStockTypeID;

	public int locStockOnlyTypeID;

	public int StatusExecutingID;

	public int StatusPendingID;

	public int StatusDoneID;

	public int StatusIDToPick;

	public int StatusIDSuspended;

	public int OrderStatusIDDone;

	public int CompleteStatusID;

	public int statusIDTaskSuspended;

	public int ReplenishmentTypeID;

	public bool bStockLocationFound;

	public bool bUseRules;

	public string RoundingCode;

	public ScenarioReplenishmentIf[] sReplenishmentFlow;

	public ScenarioReplenishmentStart sReplenishmentStart;

	public DataSet dsOrderTypeSCRuleWOAttributes;

	public bool bAttributeChange;

	public int AttributeID;

	public string AttributeValue;

	public bool AllowPartialHardAllocLED;

	public DataSet dsOtherProduct;

	public DataSet dsOtherOrderShipment;

	public DataSet dsOtherSubstItems;

	public DataSet dsOtherSubstOrderShipment;

	public bool ReserveUnsuitChange;

	public string ReserveUnsuitReasonValue;

	public bool ReplenishmentOnly { get; set; }

	public int AllowRetain { get; set; }

	public CreateTaskInfo()
	{
		SpecialStockControlData = string.Empty;
		SpecialStockControlCode = string.Empty;
		ReplenishmentTypeID = -1;
	}
}
