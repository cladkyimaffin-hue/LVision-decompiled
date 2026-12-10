namespace Mantis.LVision.Common;

public class CSchedule
{
	public class ScheduleType
	{
		public static readonly string Once = "1";

		public static readonly string Repeat = "2";

		public static readonly string Sequential = "3";
	}

	public class RepeatPeriodType
	{
		public static readonly string Minute = "1";

		public static readonly string Hour = "2";

		public static readonly string Day = "3";

		public static readonly string Weekly = "4";

		public static readonly string Monthly = "5";
	}
}
