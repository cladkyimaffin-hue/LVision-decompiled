namespace Mantis.LVision.Common;

public class Statements
{
	public enum DocumentUpdateQty
	{
		Automatic = 1,
		Expected
	}

	public enum SeriesPrintType
	{
		No = 1,
		Yes,
		Confirm
	}

	public enum AccountUpdateType
	{
		Increase = 1,
		NoEffect,
		Decrease
	}

	public enum AccountTransType
	{
		Independent = 1,
		Initial,
		Consequent
	}

	public enum AttributeLevel
	{
		Header = 1,
		Detail,
		Common
	}

	public class AccountTransTypeCategory
	{
		public static readonly string StartCounting = "10";

		public static readonly string Counting = "100";

		public static readonly string Receiving = "110";

		public static readonly string FromReAssembly = "120";

		public static readonly string FromRelocation = "130";

		public static readonly string OtherInbound = "140";

		public static readonly string FromProduction = "150";

		public static readonly string Shipping = "200";

		public static readonly string ToReAssembly = "210";

		public static readonly string ToRelocation = "220";

		public static readonly string OtherOutbound = "230";

		public static readonly string Invoicing = "240";

		public static readonly string Issue = "250";
	}

	public enum FixedColumn
	{
		LineNumber = 1,
		FromErpStore,
		ToErpStore,
		DepositorShipment,
		DepositorStatement,
		DepositorStatementDate,
		DepositorInitStatement,
		Volume,
		Weight,
		TransactionCode,
		DocumentNumbers,
		DocumentNumbersDate,
		DocumentCode,
		DepositorDocument
	}

	public enum FixedColumnIsUsedIn
	{
		Document,
		Items,
		RelatedStatements
	}
}
