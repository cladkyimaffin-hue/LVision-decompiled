namespace Mantis.LVision.Interfaces;

public class Production
{
	public enum ProductionScheduleLevel
	{
		ScheduleItems = 1,
		CoProducts,
		SemiFinished,
		Materials
	}

	public enum ProductionScheduleStatus
	{
		Scenario = 1,
		Active,
		Expired
	}

	public enum RequirementGroup
	{
		Independent = 1,
		Dependent,
		Mixed
	}

	public enum YesNo
	{
		NO,
		YES
	}

	public enum RelationsTable
	{
		MasterTable,
		MasterField,
		SlaveTable,
		ForeignKey
	}

	public enum ContentsTable
	{
		ViewName,
		TableName,
		Index,
		IsMasterTable,
		ForeignKey,
		DoSave,
		TableChanged,
		WhereClause,
		OpenTable,
		OrderBy,
		UseLanguage
	}

	public enum ItemType
	{
		Purchased = 1,
		Produced,
		Intermediate,
		Cost
	}

	public enum ProductionType
	{
		Discrete = 1,
		SemiProcess,
		Rework,
		Kitting
	}

	public enum PhaseType
	{
		Discrete = 1,
		Continuous
	}

	public enum ProductionOrderStatus
	{
		Planned = 1,
		Scheduled,
		Released,
		ProductionDocumentsPrinted,
		Active,
		Completed,
		Closed,
		Canceled,
		Archived
	}

	public enum QuantityDepType
	{
		Proportional = 1,
		PercentageFactor,
		Fixed,
		NormTable
	}

	public enum ProdSpecStatus
	{
		NotApproved = 1,
		Approved,
		Expired
	}

	public enum LotGenealogyType
	{
		No = 1,
		WithReference,
		WithoutReference
	}

	public enum InvActivityType
	{
		Issue = 1,
		Receipt
	}

	public enum FrequencyType
	{
		TimeBased = 1,
		TimesUsed,
		CounterBased
	}

	public enum RFOperations
	{
		Issue = 1,
		Receipt
	}

	public enum SupportiveMeasureSts
	{
		xNew = 1,
		Active,
		Inactive,
		Expired
	}

	public enum SupportiveJobSts
	{
		Free = 1,
		Planned,
		Started,
		Completed
	}

	public enum LotSelection
	{
		Any = 1,
		Same,
		Specific
	}

	public enum SampleType
	{
		OneHundred = 1,
		SingleSample,
		MultipleSamples,
		ProcessSampling
	}

	public enum IntervalType
	{
		Once = 1,
		Fixed
	}

	public enum ControlCharacteristicType
	{
		Quality = 1,
		Safety
	}

	public enum TriggerOrigin
	{
		OnReceipt = 1
	}

	public enum FoodSubstanceType
	{
		Nutrient = 1,
		Ingredient,
		Other
	}

	public enum TestStatus
	{
		Planned = 1,
		Released,
		Active,
		Completed,
		Processed,
		Closed,
		Cancelled
	}

	public enum BOMExplosionType
	{
		SingleLevel = 1,
		MultiLevel,
		MultiLevelAggregate
	}

	public enum PRP_Scope
	{
		Equipment = 1,
		Topography,
		Workforce,
		Item
	}

	public const int YES = 1;

	public const int NO = 0;
}
