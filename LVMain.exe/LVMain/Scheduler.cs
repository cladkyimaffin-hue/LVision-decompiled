#define TRACE
using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class Scheduler
{
	public class BeforeCommitEventArgs
	{
		public ILVisionForm args;

		public IDbTransaction Transaction;
	}

	public delegate void BeforeCommitEventHandler(object sender, BeforeCommitEventArgs e);

	public class AfterCommitEventArgs
	{
		public ILVisionForm args;

		public IDbConnection Connection;
	}

	public delegate void AfterCommitEventHandler(object sender, AfterCommitEventArgs e);

	private string _SchedulerName;

	private string _SchedulerPort;

	private EventManagerAddOn _EventManagerAddOn;

	public event BeforeCommitEventHandler BeforeCommit;

	public event AfterCommitEventHandler AfterCommit;

	public void SetInfo(string schedulername, string schedulerport)
	{
		_SchedulerName = schedulername;
		_SchedulerPort = schedulerport;
	}

	public void Close(ILVisionForm args)
	{
		_EventManagerAddOn?.OnClose(args);
		if (args != null && args.Info != null)
		{
			args.Info.OnAfterCommit = null;
			args.Info.Tables = null;
		}
	}

	public string[] GetLogTables(ILVisionForm args)
	{
		return GetLogTables(args, throwerror: false);
	}

	public void JobChanged(ILVisionForm args, int id)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			fire.JobChanged(id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public void JobRestart(ILVisionForm args, int id)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			fire.JobRestart(id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public void JobStartNow(ILVisionForm args, int id)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			fire.JobStartNow(id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public string JobCommandOptions(ILVisionForm args, int id)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			return fire.JobCommandOptions(id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public void JobCommand(ILVisionForm args, int id, string options)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			fire.JobCommand(id, options);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public void JobStop(ILVisionForm args, int id)
	{
		try
		{
			Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
			fire.JobStop(id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			throw;
		}
	}

	public string[] GetLogTables(ILVisionForm args, bool throwerror)
	{
		string[] array = null;
		checked
		{
			try
			{
				Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
				string logTables = fire.GetLogTables(throwerror);
				if (Operators.CompareString(logTables, string.Empty, TextCompare: false) != 0)
				{
					array = Strings.Split(logTables, ",");
					if (array != null)
					{
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							array[i] = array[i].Trim();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Trace.WriteLine(ex2.Message);
				if (throwerror)
				{
					throw;
				}
				ProjectData.ClearProjectError();
			}
			return array;
		}
	}

	public int OpenScheduler(ILVisionForm args, ref string SchedulerName, ref string SchedulerPort)
	{
		return OpenScheduler(args, ref SchedulerName, ref SchedulerPort, CheckOrderShipItemStock: false);
	}

	public int OpenScheduler(ILVisionForm args, ref string SchedulerName, ref string SchedulerPort, bool CheckOrderShipItemStock)
	{
		int result;
		try
		{
			if (Operators.CompareString(SchedulerName, string.Empty, TextCompare: false) == 0 && args.Parameters["sys_EventServerURL"] != null && Operators.CompareString(args.Parameters["sys_EventServerURL"].ToString(), string.Empty, TextCompare: false) != 0)
			{
				SchedulerName = args.Parameters["sys_EventServerURL"].ToString();
				SchedulerPort = "0";
			}
			if (Operators.CompareString(SchedulerName, string.Empty, TextCompare: false) == 0 && args.Parameters["sys_EventServerName"] != null && Operators.CompareString(args.Parameters["sys_EventServerName"].ToString(), string.Empty, TextCompare: false) != 0)
			{
				SchedulerName = args.Parameters["sys_EventServerName"].ToString();
				string[] array = Strings.Split(SchedulerName, ":");
				if (array != null && array.Length > 1)
				{
					SchedulerName = array[0];
					SchedulerPort = array[1];
				}
				else if (Operators.CompareString(SchedulerPort, string.Empty, TextCompare: false) == 0)
				{
					SchedulerPort = "8081";
				}
			}
			_SchedulerName = SchedulerName;
			_SchedulerPort = SchedulerPort;
			if (CheckOrderShipItemStock)
			{
				args.Info.OnBeforeCommit = OnBeforeCommit;
			}
			int num;
			if (Operators.CompareString(SchedulerName, string.Empty, TextCompare: false) != 0 && Operators.CompareString(SchedulerPort, string.Empty, TextCompare: false) != 0)
			{
				args.Info.OnAfterCommit = OnCommit;
				num = 1;
			}
			else if (CheckOrderShipItemStock)
			{
				args.Info.Tables = new string[2] { "LV_OrderShipItemStock", "LV_StockPackType" };
				num = 0;
			}
			else
			{
				num = 0;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(args.Parameters["sys_EventAddOnAssembly"]);
			if (objectValue != null)
			{
				_EventManagerAddOn = GetEventManagerObject<EventManagerAddOn>(args, objectValue.ToString(), null);
			}
			if (_EventManagerAddOn != null)
			{
				args.Info.EventManager = _EventManagerAddOn;
				_EventManagerAddOn.OnInitialize(args);
				if (args.Info.OnBeforeCommit == null)
				{
					args.Info.OnBeforeCommit = [SpecialName] (object sender, Mantis.LVision.Interfaces.BeforeCommitEventArgs e) =>
					{
						ILVisionForm iLVisionForm = (ILVisionForm)sender;
						_EventManagerAddOn.OnBeforeCommit((ILVisionForm)sender, e.Transaction);
					};
				}
				if (args.Info.OnAfterCommit == null)
				{
					args.Info.OnAfterCommit = [SpecialName] (object sender, Mantis.LVision.Interfaces.AfterCommitEventArgs e) =>
					{
						ILVisionForm iLVisionForm = (ILVisionForm)sender;
						_EventManagerAddOn.OnAfterCommit((ILVisionForm)sender, e.Connection);
					};
				}
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Trace.WriteLine(ex2.Message);
			result = 0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void OnBeforeCommit(object sender, Mantis.LVision.Interfaces.BeforeCommitEventArgs e)
	{
		BeforeCommitEventArgs e2 = new BeforeCommitEventArgs();
		e2.args = (ILVisionForm)sender;
		e2.Transaction = e.Transaction;
		BeforeCommitEventArgs e3 = e2;
		BeforeCommit?.Invoke(this, e3);
		_EventManagerAddOn?.OnBeforeCommit((ILVisionForm)sender, e.Transaction);
	}

	private void OnCommit(object sender, Mantis.LVision.Interfaces.AfterCommitEventArgs e)
	{
		try
		{
			ILVisionForm iLVisionForm = (ILVisionForm)sender;
			AfterCommitEventArgs e2 = new AfterCommitEventArgs();
			e2.args = (ILVisionForm)sender;
			e2.Connection = e.Connection;
			AfterCommitEventArgs e3 = e2;
			AfterCommit?.Invoke(RuntimeHelpers.GetObjectValue(sender), e3);
			_EventManagerAddOn?.OnAfterCommit((ILVisionForm)sender, e.Connection);
			if (iLVisionForm.Info == null)
			{
				return;
			}
			if (iLVisionForm.Info.DeletedTables != null)
			{
				foreach (DeletedTableType deletedTable in iLVisionForm.Info.DeletedTables)
				{
					if (ContainsTable(iLVisionForm, deletedTable.Name))
					{
						Events.Fire fire = new Events.Fire(iLVisionForm, _SchedulerName, _SchedulerPort);
						fire.Info.UserID = iLVisionForm.UserID;
						fire.Info.ConnectionString = iLVisionForm.ConnectionString;
						fire.Info.TableName = deletedTable.Name;
						if (iLVisionForm.Info != null)
						{
							fire.Info.Program = iLVisionForm.Info.Program;
						}
						fire.Info.Affected = deletedTable.AffectedRecords;
						fire.Info.Datasource = null;
						fire.Info.Schema = null;
						fire.Info.Values = string.Empty;
						fire.Info.Where = deletedTable.Where;
						fire.Info.EmployeeID = iLVisionForm.EmployeeID;
						fire.Info.LanguageID = iLVisionForm.LanguageID;
						fire.Info.LogisticSiteID = iLVisionForm.LogisticSiteID;
						fire.Info.LogisticUnitID = iLVisionForm.LogisticUnitID;
						fire.Info.SessionID = iLVisionForm.SessionID;
						fire.Info.UserName = iLVisionForm.UserName;
						Thread thread = new Thread(fire.TableChanged)
						{
							Name = "LVisionEvents"
						};
						thread.Start();
					}
				}
			}
			if (iLVisionForm.Info.UpdatedTables != null)
			{
				foreach (UpdatedTableType updatedTable in iLVisionForm.Info.UpdatedTables)
				{
					if (ContainsTable(iLVisionForm, updatedTable.Name))
					{
						Events.Fire fire2 = new Events.Fire(iLVisionForm, _SchedulerName, _SchedulerPort);
						fire2.Info.UserID = iLVisionForm.UserID;
						fire2.Info.ConnectionString = iLVisionForm.ConnectionString;
						fire2.Info.TableName = updatedTable.Name;
						if (iLVisionForm.Info != null)
						{
							fire2.Info.Program = iLVisionForm.Info.Program;
						}
						fire2.Info.Affected = updatedTable.AffectedRecords;
						fire2.Info.Datasource = null;
						fire2.Info.Schema = null;
						fire2.Info.Values = updatedTable.Values;
						fire2.Info.Where = updatedTable.Where;
						fire2.Info.EmployeeID = iLVisionForm.EmployeeID;
						fire2.Info.LanguageID = iLVisionForm.LanguageID;
						fire2.Info.LogisticSiteID = iLVisionForm.LogisticSiteID;
						fire2.Info.LogisticUnitID = iLVisionForm.LogisticUnitID;
						fire2.Info.SessionID = iLVisionForm.SessionID;
						fire2.Info.UserName = iLVisionForm.UserName;
						Thread thread = new Thread(fire2.TableChanged)
						{
							Name = "LVisionEvents"
						};
						thread.Start();
					}
				}
			}
			if (iLVisionForm.Info.AffectedTables == null)
			{
				return;
			}
			foreach (AffectedTableType affectedTable in iLVisionForm.Info.AffectedTables)
			{
				if (Operators.CompareString(affectedTable.Name, string.Empty, TextCompare: false) != 0 && !DatasetExtensions.IsEmpty(affectedTable.Datasource) && ContainsTable(iLVisionForm, affectedTable.Name))
				{
					Events.Fire fire3 = new Events.Fire(iLVisionForm, _SchedulerName, _SchedulerPort);
					fire3.Info.UserID = iLVisionForm.UserID;
					fire3.Info.ConnectionString = iLVisionForm.ConnectionString;
					fire3.Info.TableName = affectedTable.Name;
					if (iLVisionForm.Info != null)
					{
						fire3.Info.Program = iLVisionForm.Info.Program;
					}
					fire3.Info.Affected = affectedTable.AffectedRecords;
					fire3.Info.Datasource = affectedTable.Datasource;
					fire3.Info.Schema = affectedTable.Schema;
					fire3.Info.Values = "";
					fire3.Info.Where = "";
					fire3.Info.SqlText = affectedTable.SqlText;
					fire3.Info.EmployeeID = iLVisionForm.EmployeeID;
					fire3.Info.LanguageID = iLVisionForm.LanguageID;
					fire3.Info.LogisticSiteID = iLVisionForm.LogisticSiteID;
					fire3.Info.LogisticUnitID = iLVisionForm.LogisticUnitID;
					fire3.Info.SessionID = iLVisionForm.SessionID;
					fire3.Info.UserName = iLVisionForm.UserName;
					Thread thread = new Thread(fire3.TableChanged)
					{
						Name = "LVisionEvents"
					};
					thread.Start();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception value = ex;
			Trace.WriteLine(value);
			ProjectData.ClearProjectError();
		}
	}

	public bool ContainsTable(ILVisionForm args, string tablename)
	{
		if (args == null || args.Info == null || args.Info.Tables == null)
		{
			return false;
		}
		string[] tables = args.Info.Tables;
		foreach (string text in tables)
		{
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && text.Equals(tablename, StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public void SubmitError(string message, string trace, ILVisionForm args)
	{
		Events.Fire fire = new Events.Fire(args, _SchedulerName, _SchedulerPort);
		fire.Info.UserID = args.UserID;
		fire.Info.ConnectionString = args.ConnectionString;
		fire.Info.TableName = "UserError";
		if (args.Info != null)
		{
			fire.Info.Program = args.Info.Program;
		}
		fire.Info.Affected = 1;
		fire.Info.Datasource = null;
		fire.Info.Schema = null;
		fire.Info.Values = message;
		fire.Info.Where = trace;
		fire.Info.EmployeeID = args.EmployeeID;
		fire.Info.LanguageID = args.LanguageID;
		fire.Info.LogisticSiteID = args.LogisticSiteID;
		fire.Info.LogisticUnitID = args.LogisticUnitID;
		fire.Info.SessionID = args.SessionID;
		fire.Info.UserName = args.UserName;
		Thread thread = new Thread(fire.TableChanged)
		{
			Name = "LVisionEvents"
		};
		thread.Start();
	}

	public void UserLogout(ILVisionForm args)
	{
	}

	public void UserLogon(ILVisionForm args)
	{
	}

	private T GetEventManagerObject<T>(ILVisionForm args, string sAssemblyName, object[] arguments) where T : class
	{
		Assembly assembly = null;
		T result = null;
		if (File.Exists(sAssemblyName))
		{
			assembly = Assembly.LoadFrom(sAssemblyName);
		}
		else if (File.Exists(sAssemblyName + ".dll"))
		{
			assembly = Assembly.LoadFrom(sAssemblyName + ".dll");
		}
		else if (File.Exists(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + Conversions.ToString(Path.DirectorySeparatorChar) + sAssemblyName))
		{
			assembly = Assembly.LoadFrom(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + Conversions.ToString(Path.DirectorySeparatorChar) + sAssemblyName);
		}
		else
		{
			assembly = ((!File.Exists(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + Conversions.ToString(Path.DirectorySeparatorChar) + sAssemblyName + ".dll")) ? null : Assembly.LoadFrom(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + Conversions.ToString(Path.DirectorySeparatorChar) + sAssemblyName + ".dll"));
		}
		if ((object)assembly != null)
		{
			Type type = (from i in assembly.GetTypes().AsParallel()
				let attributes = i.GetCustomAttributes(typeof(EventManagerAddOnAttribute), inherit: false)
				where attributes != null && attributes.Length > 0 && i.IsSubclassOf(typeof(T))
				select i).FirstOrDefault();
			if ((object)type != null)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(assembly.CreateInstance(type.FullName, ignoreCase: true, BindingFlags.CreateInstance, null, arguments, CultureInfo.CurrentCulture, null));
				return objectValue as T;
			}
		}
		return result;
	}
}
