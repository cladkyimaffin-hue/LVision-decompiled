using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Mantis.LVision.Interfaces;

public class SchedulerCode
{
	public class SuccessEventArgs : EventArgs
	{
		public string Job;

		public string subject;

		public int ID;

		public string emailAddress;

		public string Description;

		public string Message;

		public string Attachement;

		public bool MailOnly;

		public bool LogToTable;

		public bool LogSuccess;

		public bool LogToFile;

		[DebuggerStepThrough]
		public SuccessEventArgs()
		{
		}
	}

	public class FailureEventArgs : EventArgs
	{
		public string Job;

		public string subject;

		public int ID;

		public string Description;

		public string emailAddress;

		public string Message;

		public string Attachement;

		public bool LogToTable;

		public bool LogSuccess;

		public bool LogToFile;

		[DebuggerStepThrough]
		public FailureEventArgs()
		{
		}
	}

	public class StoppedEventArgs : EventArgs
	{
		public int ID;

		public string Description;

		public string Job;

		[DebuggerStepThrough]
		public StoppedEventArgs()
		{
		}
	}

	public class SendMailEventArgs : EventArgs
	{
		public string subject;

		public string emailAddress;

		public string Message;

		public string Attachement;

		public string DisplayNameSender;

		public string MailSender;
	}

	public interface ISchedulerCode
	{
		void OnSuccess(SuccessEventArgs e);

		void OnFailure(FailureEventArgs e);

		void LoadParam(int LogisticSiteID, int LogisticUnitID);

		void OnSendMail(SendMailEventArgs e);
	}

	public interface ISchedulerCustom
	{
		int ScheduledJobID { get; set; }

		string EmailOnSuccess { get; set; }

		string EmailOnFailure { get; set; }

		ISchedulerCode Parent { get; set; }

		string ScheduledJobCode { get; set; }

		string ScheduledJobDescription { get; set; }

		bool ConsoleMode { get; set; }

		ManualResetEvent WakeUpChangedEvent { get; set; }

		int SleepSeconds { get; set; }

		void Run(ILVisionForm args, ManualResetEvent ServiceEvent);
	}

	public interface ISchedulerCustom_3
	{
		int ScheduledJobID { get; set; }

		string EmailOnSuccess { get; set; }

		string EmailOnFailure { get; set; }

		ISchedulerCode Parent { get; set; }

		string ScheduledJobCode { get; set; }

		string ScheduledJobDescription { get; set; }

		bool ConsoleMode { get; set; }

		ManualResetEvent WakeUpChangedEvent { get; set; }

		int SleepSeconds { get; set; }

		List<string> Tables { get; set; }

		int HostID { get; set; }

		void JobChanged();

		void TableChanged(ILVisionForm args, SchedulerTableChangedInfo e);

		void Run(ILVisionForm args, ManualResetEvent ServiceEvent);
	}

	public interface ISchedulerCustom_4
	{
		int ScheduledJobID { get; set; }

		string EmailOnSuccess { get; set; }

		string EmailOnFailure { get; set; }

		ISchedulerCode Parent { get; set; }

		string ScheduledJobCode { get; set; }

		string ScheduledJobDescription { get; set; }

		bool ConsoleMode { get; set; }

		ManualResetEvent WakeUpChangedEvent { get; set; }

		int SleepSeconds { get; set; }

		List<string> Tables { get; set; }

		int HostID { get; set; }

		DateTime GetNextRunDate();

		void StartNow();

		void StopJob();

		void RestartJob();

		void JobChanged();

		void TableChanged(ILVisionForm args, SchedulerTableChangedInfo e);

		void Run(ILVisionForm args, ManualResetEvent ServiceEvent);
	}

	public class WeeklySchedule
	{
		public DayOfWeek dayOfWeek;

		public TimeSpan startTime;

		public TimeSpan endTime;
	}

	public interface ISchedulerJobSettings
	{
		object Parameters { get; set; }

		bool HasParameters { get; }

		object Empty(ILVisionForm args);

		object Deserialize(ILVisionForm args, string data);

		string Serialize(ILVisionForm args, object code);
	}

	public class LVisionExport
	{
		public IDbConnection Connection { get; set; }

		public IDbTransaction Transaction { get; set; }

		public DataSet DataSource { get; set; }

		public string FieldID { get; set; }

		public string SelectedIDs { get; set; }

		public bool Silent { get; set; }

		public bool ShowFileDialog { get; set; }

		public object Window
		{
			get;
			[CompilerGenerated]
			set
			{
				field = RuntimeHelpers.GetObjectValue(value);
			}
		}

		public List<string> GeneratedFiles { get; set; }

		public LVisionExport()
		{
			DataSource = null;
			FieldID = null;
			SelectedIDs = null;
			Silent = true;
			ShowFileDialog = false;
			Window = null;
		}

		public virtual bool Export(ILVisionForm args, int exportID)
		{
			return false;
		}

		public virtual bool Export(ILVisionForm frm, DataSet dsExport, DataSet dsExportItems)
		{
			return false;
		}

		public virtual bool Export(ILVisionForm frm, DataSet dsExport, DataSet dsExportItems, DataSet dsExportPostExpParam)
		{
			return false;
		}
	}

	public interface ISchedulerCustom_5
	{
		int ScheduledJobID { get; set; }

		string EmailOnSuccess { get; set; }

		string EmailOnFailure { get; set; }

		ISchedulerCode Parent { get; set; }

		string ScheduledJobCode { get; set; }

		string ScheduledJobDescription { get; set; }

		bool ConsoleMode { get; set; }

		ManualResetEvent WakeUpChangedEvent { get; set; }

		int SleepSeconds { get; set; }

		List<string> Tables { get; set; }

		int HostID { get; set; }

		List<WeeklySchedule> TimeRanges { get; set; }

		DateTime GetNextRunDate();

		void StartNow();

		void StopJob();

		void RestartJob();

		void JobChanged();

		void TableChanged(ILVisionForm args, SchedulerTableChangedInfo e);

		void Run(ILVisionForm args, ManualResetEvent ServiceEvent);

		void ServiceStopped();
	}

	public interface ISchedulerCustomUI
	{
		void JobCommand(string options);

		string JobCommandOptions();
	}

	public class SchedulerTableChangedInfo
	{
		public DataSet Datasource { get; set; }

		public DataTable Schema { get; set; }

		public TimeSpan ExecutionTime { get; set; }

		public int UserID { get; set; }

		public string UserName { get; set; }

		public int LanguageID { get; set; }

		public string ConnectionString { get; set; }

		public string TableName { get; set; }

		public string Program { get; set; }

		public int Affected { get; set; }

		public string Values { get; set; }

		public string Where { get; set; }

		public string SqlText { get; set; }

		public int EmployeeID { get; set; }

		public int LogisticSiteID { get; set; }

		public int LogisticUnitID { get; set; }

		public int SessionID { get; set; }
	}

	public interface ISchedulerCustom_2
	{
		int ScheduledJobID { get; set; }

		string EmailOnSuccess { get; set; }

		string EmailOnFailure { get; set; }

		ISchedulerCode Parent { get; set; }

		string ScheduledJobCode { get; set; }

		string ScheduledJobDescription { get; set; }

		bool ConsoleMode { get; set; }

		int SleepSeconds { get; set; }

		List<string> Tables { get; set; }

		void TableChanged(ILVisionForm args, SchedulerTableChangedInfo e);
	}
}
