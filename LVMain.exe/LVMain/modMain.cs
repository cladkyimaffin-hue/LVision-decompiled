#define TRACE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.AccountManagement;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Mantis.LVision.Common;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Login;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Telerik.WinControls;

namespace LVMain;

[StandardModule]
internal sealed class modMain
{
	private enum WTSInfoClass
	{
		WTSInitialProgram,
		WTSApplicationName,
		WTSWorkingDirectory,
		WTSOEMID,
		WTSSessionId,
		WTSUserName,
		WTSWinStationName,
		WTSDomainName,
		WTSConnectState,
		WTSClientBuilderNumber,
		WTSClientName,
		WTSClientDirectory,
		WTSClientProductId,
		WTSClientHardwareId,
		WTSClientAddress,
		WTSClientDisplay,
		WTSClientProtocolType
	}

	private enum Panels
	{
		UserPanel,
		CompanyLSPanel,
		Hostname
	}

	public class ConnectionRFTimeout : Exception
	{
		public ConnectionRFTimeout(string msg)
			: base(msg)
		{
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D0
	{
		public frmMainBase _0024VB_0024Local_ofrmMain;

		public string _0024VB_0024Local_sMachineName;

		public CException.LogErrorEventHandler _0024I0;

		public _Closure_0024__44_002D0(_Closure_0024__44_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_ofrmMain = arg0._0024VB_0024Local_ofrmMain;
				_0024VB_0024Local_sMachineName = arg0._0024VB_0024Local_sMachineName;
			}
		}

		[SpecialName]
		internal void _Lambda_0024__0(string message, string trace, ILVisionForm client)
		{
			try
			{
				if (_Scheduler != null)
				{
					_Scheduler.SubmitError(message, trace, _0024VB_0024Local_ofrmMain);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D1
	{
		public TimeSpan _0024VB_0024Local_TimeElapsed;

		public _Closure_0024__44_002D2 _0024VB_0024NonLocal__0024VB_0024Closure_4;

		public _Closure_0024__44_002D1(_Closure_0024__44_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_TimeElapsed = arg0._0024VB_0024Local_TimeElapsed;
			}
		}

		[SpecialName]
		internal void _Lambda_0024__1(object ss, EventArgs ee)
		{
			try
			{
				_Closure_0024__44_002D5 obj = new _Closure_0024__44_002D5(obj);
				obj._0024VB_0024Local_dt = new TimeSpan(DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
				TimeSpan timeSpan = obj._0024VB_0024Local_dt - _0024VB_0024Local_TimeElapsed;
				if (timeSpan.TotalMinutes > (double)_IdleTimeout)
				{
					if (_IdleMode == 0)
					{
						Application.RemoveMessageFilter(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle);
						_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Stop();
						while (true)
						{
							using frmPassword frmPassword2 = new frmPassword();
							frmPassword2.lblMessage.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("MSG_LockedByTimeout", "The maximum inactivity time has been exceeded. Enter your password to unlock the application. ");
							frmPassword2.lblPassword.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Password", "Password");
							frmPassword2.ButtonCancel.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Cancel", "Cancel");
							frmPassword2.ButtonOk.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Ok", "Ok");
							if (frmPassword2.ShowDialog(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain) != DialogResult.OK)
							{
								_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle = null;
								Application.ExitThread();
								return;
							}
							try
							{
								if (ValidateUser(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, frmPassword2.txtPassword.Text, _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset))
								{
									break;
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								MessageBox.Show(ex2.Message, "Mantis Logistics Vision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								ProjectData.ClearProjectError();
							}
						}
						_0024VB_0024Local_TimeElapsed = new TimeSpan(DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
						_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Start();
						Application.AddMessageFilter(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle);
					}
					else if (_IdleMode == 1)
					{
						_Closure_0024__44_002D7 obj2 = new _Closure_0024__44_002D7(obj2);
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_5 = obj;
						Application.RemoveMessageFilter(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle);
						_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Stop();
						obj2._0024VB_0024Local_msg = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("MSG_LockedByTimeout", "The maximum inactivity time has been exceeded. Enter your password to unlock the application. ");
						_Closure_0024__44_002D8 obj3 = default;
						_Closure_0024__44_002D4 obj4 = default;
						_Closure_0024__44_002D6 obj5 = default;
						while (true)
						{
							obj3 = new _Closure_0024__44_002D8(obj3);
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_6 = obj2;
							obj3._0024VB_0024Local_tempTimer = new System.Windows.Forms.Timer();
							try
							{
								obj4 = new _Closure_0024__44_002D4(obj4);
								obj4._0024VB_0024NonLocal__0024VB_0024Closure_7 = obj3;
								obj4._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024Local_tempTimer.Interval = 1000;
								TimeSpan timeSpan2 = new TimeSpan(0, 0, 0, 0, 30000);
								obj4._0024VB_0024Local_totalSeconds = 0;
								obj5 = new _Closure_0024__44_002D6(obj5);
								obj5._0024VB_0024NonLocal__0024VB_0024Closure_8 = obj4;
								obj5._0024VB_0024Local_frm = new frmPassword();
								try
								{
									obj5._0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024Local_tempTimer.Tick += obj5._Lambda_0024__2;
									obj5._0024VB_0024Local_frm.lblMessage.Text = obj5._0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024NonLocal__0024VB_0024Closure_6._0024VB_0024Local_msg;
									obj5._0024VB_0024Local_frm.lblPassword.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Password", "Password");
									obj5._0024VB_0024Local_frm.ButtonCancel.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Cancel", "Cancel");
									obj5._0024VB_0024Local_frm.ButtonOk.Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.GetFormMessage("Ok", "Ok");
									obj5._0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024Local_tempTimer.Start();
									if (obj5._0024VB_0024Local_frm.ShowDialog(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain) != DialogResult.OK)
									{
										_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle = null;
										Application.ExitThread();
										return;
									}
									try
									{
										if (ValidateUser(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, obj5._0024VB_0024Local_frm.txtPassword.Text, _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset))
										{
											_0024VB_0024Local_TimeElapsed = new TimeSpan(DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
											_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Start();
											Application.AddMessageFilter(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle);
											break;
										}
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										MessageBox.Show(ex4.Message, "Mantis Logistics Vision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
										ProjectData.ClearProjectError();
									}
								}
								finally
								{
									if (obj5._0024VB_0024Local_frm != null)
									{
										((IDisposable)obj5._0024VB_0024Local_frm).Dispose();
									}
								}
							}
							finally
							{
								if (obj3._0024VB_0024Local_tempTimer != null)
								{
									((IDisposable)obj3._0024VB_0024Local_tempTimer).Dispose();
								}
							}
						}
					}
				}
				if (_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainStatus == null || !typeof(StatusStrip).IsInstanceOfType(RuntimeHelpers.GetObjectValue(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainStatus)))
				{
					return;
				}
				StatusStrip statusStrip = (StatusStrip)_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainStatus;
				if (statusStrip.Items["Hostname"] == null)
				{
					return;
				}
				obj._0024VB_0024Local_dt = new TimeSpan(0, _IdleTimeout, 0);
				TimeSpan timeSpan3 = obj._0024VB_0024Local_dt - new TimeSpan(0, 0, checked((int)Math.Round(timeSpan.TotalSeconds)));
				if (timeSpan3.TotalMinutes <= 2.0)
				{
					if (_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Interval != 1000)
					{
						_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Interval = 1000;
					}
					statusStrip.Items["Hostname"].Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName + " (" + timeSpan3.ToString() + ")";
				}
				else if (!statusStrip.Items["Hostname"].Text.Equals(_0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName))
				{
					statusStrip.Items["Hostname"].Text = _0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}

		[SpecialName]
		internal void _Lambda_0024__3(object ee, ApplicationIdle.ActivityEventArgs sss)
		{
			try
			{
				if (ApplicationIsActivated())
				{
					_0024VB_0024Local_TimeElapsed = new TimeSpan(DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D2
	{
		public ApplicationIdle _0024VB_0024Local_applicationIdle;

		public System.Windows.Forms.Timer _0024VB_0024Local_timer;

		public _Closure_0024__44_002D3 _0024VB_0024NonLocal__0024VB_0024Closure_3;

		public _Closure_0024__44_002D2(_Closure_0024__44_002D2 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_applicationIdle = arg0._0024VB_0024Local_applicationIdle;
				_0024VB_0024Local_timer = arg0._0024VB_0024Local_timer;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D3
	{
		public DataSet _0024VB_0024Local_UserInfoDataset;

		public _Closure_0024__44_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		public _Closure_0024__44_002D3(_Closure_0024__44_002D3 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_UserInfoDataset = arg0._0024VB_0024Local_UserInfoDataset;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D4
	{
		public int _0024VB_0024Local_totalSeconds;

		public _Closure_0024__44_002D8 _0024VB_0024NonLocal__0024VB_0024Closure_7;

		public _Closure_0024__44_002D4(_Closure_0024__44_002D4 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_totalSeconds = arg0._0024VB_0024Local_totalSeconds;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D5
	{
		public TimeSpan _0024VB_0024Local_dt;

		public _Closure_0024__44_002D5(_Closure_0024__44_002D5 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_dt = arg0._0024VB_0024Local_dt;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D6
	{
		public frmPassword _0024VB_0024Local_frm;

		public _Closure_0024__44_002D4 _0024VB_0024NonLocal__0024VB_0024Closure_8;

		public _Closure_0024__44_002D6(_Closure_0024__44_002D6 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_frm = arg0._0024VB_0024Local_frm;
			}
		}

		[SpecialName]
		internal void _Lambda_0024__2(object sss, EventArgs eee)
		{
			try
			{
				_0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024Local_totalSeconds = checked(_0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024Local_totalSeconds + 1);
				_0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024NonLocal__0024VB_0024Closure_6._0024VB_0024NonLocal__0024VB_0024Closure_5._0024VB_0024Local_dt = new TimeSpan(0, 0, 0, 0, 30000);
				TimeSpan timeSpan = _0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024NonLocal__0024VB_0024Closure_6._0024VB_0024NonLocal__0024VB_0024Closure_5._0024VB_0024Local_dt - new TimeSpan(0, 0, _0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024Local_totalSeconds);
				_0024VB_0024Local_frm.lblMessage.Text = _0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024NonLocal__0024VB_0024Closure_6._0024VB_0024Local_msg + " " + timeSpan.ToString();
				if (_0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024Local_totalSeconds > 30)
				{
					_0024VB_0024NonLocal__0024VB_0024Closure_8._0024VB_0024NonLocal__0024VB_0024Closure_7._0024VB_0024Local_tempTimer.Stop();
					_0024VB_0024Local_frm.Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D7
	{
		public string _0024VB_0024Local_msg;

		public _Closure_0024__44_002D5 _0024VB_0024NonLocal__0024VB_0024Closure_5;

		public _Closure_0024__44_002D7(_Closure_0024__44_002D7 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_msg = arg0._0024VB_0024Local_msg;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__44_002D8
	{
		public System.Windows.Forms.Timer _0024VB_0024Local_tempTimer;

		public _Closure_0024__44_002D7 _0024VB_0024NonLocal__0024VB_0024Closure_6;

		public _Closure_0024__44_002D8(_Closure_0024__44_002D8 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_tempTimer = arg0._0024VB_0024Local_tempTimer;
			}
		}
	}

	private const int WTS_CURRENT_SERVER_HANDLE = 0;

	private const long WTS_CURRENT_SESSION = -1L;

	private const int SM_REMOTESESSION = 4096;

	private static bool m_IsEasy = false;

	private static string m_ConfigurationFile;

	private static int _BroadcastPort = 9999;

	private static string m_LiveUpdatePath;

	private static DateTime m_LicExpireDate = new DateTime(2010, 12, 31);

	private static string m_LicKey;

	private static string m_ActivationKey;

	private static int m_LicMaxUsers = 0;

	private static string m_LicCompany;

	private static int m_LicDaysLeft;

	private static string m_LicModules;

	private static bool m_LogSQL = false;

	private static string m_StartupMenu;

	private static string[] m_StartupAssembly;

	private static string[] m_StartupTypeName;

	private static string[] m_StartupParam;

	private static TcpChannel chan = null;

	private static int localTcpPort;

	private static bool m_IsRemote = false;

	private static bool m_Test = false;

	private static bool m_IsTerminalServices = false;

	private static string m_ts_userName;

	private static string m_ts_MachineName;

	private static string m_ts_ip;

	private static Mutex m_mutex;

	private static string m_OriginalConnectionString;

	private static string[] _SchedulerLogTables = null;

	private static string _SchedulerName;

	private static string _SchedulerPort;

	private static Scheduler _Scheduler;

	private static bool _CheckOrderShipItemStock;

	private static int _IdleTimeout = 0;

	private static int _IdleMode = -1;

	private static bool _RfConfig = false;

	private static bool m_FromClosed = false;

	private static RealTimeRefresh m_Remote;

	private static frmMainBase m_MainForm;

	private static string m_serverName = string.Empty;

	private static int m_serverPort = 0;

	[DllImport("User32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long GetSystemMetrics(int metric);

	[DllImport("kernel32")]
	private static extern int ProcessIdToSessionId(int dwProcessId, ref int pSessionId);

	[DllImport("wtsapi32.dll", SetLastError = true)]
	private static extern int WTSQuerySessionInformation(int hServer, int SessionId, WTSInfoClass WTS_INFO_CLASS, ref IntPtr QSBuffer, ref int pCount);

	[DllImport("kernel32")]
	private static extern int GetCurrentProcessId();

	[DllImport("wtsapi32.dll")]
	private static extern void WTSFreeMemory(IntPtr pMemory);

	[STAThread]
	public static void Main()
	{
		_Closure_0024__44_002D0 obj = new _Closure_0024__44_002D0(obj);
		Application.EnableVisualStyles();
		AppDomain.CurrentDomain.UnhandledException += HandleUnhandledException;
		Application.ApplicationExit += OnApplicationExit;
		RadTypeResolver.Instance.TypeResolverAssemblyName = "Mantis.LVision.WinControls";
		bool flag = true;
		bool disabled = false;
		ThemeResolutionService.AllowAnimations = false;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		checked
		{
			if (commandLineArgs != null)
			{
				int num = commandLineArgs.Length - 1;
				for (int i = 1; i <= num; i++)
				{
					if (Operators.CompareString(commandLineArgs[i].ToLowerInvariant(), "-debug", TextCompare: false) == 0)
					{
						m_Test = true;
					}
				}
			}
			if (m_Test)
			{
				MessageBox.Show("STEP 1");
			}
			Taskbar.Initialize();
			AppDomain currentDomain = AppDomain.CurrentDomain;
			AppDomain.CurrentDomain.AssemblyResolve += DllResolveService.DllResolveHandler;
			if (m_Test)
			{
				MessageBox.Show("STEP 2");
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				xmlDocument.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
				XmlNode xmlNode;
				for (xmlNode = xmlDocument.SelectSingleNode("/configuration/startup"); xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					if (xmlNode.Attributes != null && xmlNode.Attributes["useLegacyV2RuntimeActivationPolicy"] != null && xmlNode.Attributes["useLegacyV2RuntimeActivationPolicy"].Value != null)
					{
						string left = xmlNode.Attributes["useLegacyV2RuntimeActivationPolicy"].Value.ToLower();
						if (Operators.CompareString(left, "True".ToLower(), TextCompare: false) == 0)
						{
							flag2 = true;
						}
						else if (Operators.CompareString(left, "False".ToLower(), TextCompare: false) == 0)
						{
							flag2 = true;
							xmlNode.Attributes["useLegacyV2RuntimeActivationPolicy"].Value = "True";
						}
					}
				}
				if (!flag2)
				{
					xmlNode = xmlDocument.SelectSingleNode("/configuration").AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "startup", ""));
					XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("useLegacyV2RuntimeActivationPolicy");
					xmlAttribute.Value = "True";
					xmlNode.Attributes.Append(xmlAttribute);
					flag3 = true;
				}
				xmlNode = xmlDocument.SelectSingleNode("/configuration/startup/supportedRuntime");
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode("/configuration/startup").AppendChild(xmlDocument.CreateNode(XmlNodeType.Element, "supportedRuntime", ""));
					XmlAttribute xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute("version");
					xmlAttribute2.Value = "v4.0";
					xmlNode.Attributes.Append(xmlAttribute2);
					xmlAttribute2 = xmlNode.OwnerDocument.CreateAttribute("sku");
					xmlAttribute2.Value = ".NETFramework,Version=v4.0";
					xmlNode.Attributes.Append(xmlAttribute2);
					flag3 = true;
				}
				if (flag3)
				{
					try
					{
						File.SetAttributes(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile, FileAttributes.Normal);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					try
					{
						xmlDocument.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
						MessageBox.Show("configuration file has been modified, the application must be restarted", "Logistics Vision 3+", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						MessageBox.Show($"Cannot modifiy configuration file {AppDomain.CurrentDomain.SetupInformation.ConfigurationFile}", "Logistics Vision 3+", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			if (m_Test)
			{
				MessageBox.Show("STEP 3");
			}
			m_mutex = new Mutex(initiallyOwned: true, "LVisionRunning");
			m_IsEasy = false;
			if (m_Test)
			{
				MessageBox.Show("STEP 4");
			}
			try
			{
				TS tS = new TS();
				m_IsTerminalServices = tS.IsTS(ref m_ts_userName, ref m_ts_MachineName, ref m_ts_ip);
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				Trace.WriteLine(ex8.Message);
				ProjectData.ClearProjectError();
			}
			if (m_Test)
			{
				MessageBox.Show("STEP 5");
			}
			if (!CheckDemo())
			{
				MessageBox.Show("Version expired. Please upgrade your application", "Mantis LVision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			m_ConfigurationFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			if (!File.Exists(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile) && !File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config"))
			{
				InitializeRemoteConfig(wait: true, null);
			}
			if (m_Test)
			{
				MessageBox.Show("STEP 6");
			}
			try
			{
				try
				{
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision");
					}
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision");
					}
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					ProjectData.ClearProjectError();
				}
				try
				{
					if (m_IsTerminalServices && Operators.CompareString(m_ts_MachineName, string.Empty, TextCompare: false) != 0)
					{
						if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".old.txt"))
						{
							File.Delete(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".old.txt");
						}
						if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".txt"))
						{
							File.Copy(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".txt", Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".old.txt");
						}
					}
					else
					{
						if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.old.txt"))
						{
							File.Delete(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.old.txt");
						}
						if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.txt"))
						{
							File.Copy(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.txt", Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.old.txt");
						}
					}
				}
				catch (Exception ex11)
				{
					ProjectData.SetProjectError(ex11);
					Exception ex12 = ex11;
					ProjectData.ClearProjectError();
				}
				try
				{
					if (!File.Exists(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile) && File.Exists(Application.StartupPath + "\\Default.config"))
					{
						File.Copy(Application.StartupPath + "\\Default.config", AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
					}
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					ProjectData.ClearProjectError();
				}
				bool flag6 = true;
				try
				{
					commandLineArgs = Environment.GetCommandLineArgs();
					if (commandLineArgs != null)
					{
						int num2 = commandLineArgs.Length - 1;
						for (int i = 1; i <= num2; i++)
						{
							if (Operators.CompareString(commandLineArgs[i].ToLower(CultureInfo.InvariantCulture), "-nopolicy".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
							{
								flag6 = false;
							}
						}
					}
				}
				catch (Exception ex15)
				{
					ProjectData.SetProjectError(ex15);
					Exception ex16 = ex15;
					ProjectData.ClearProjectError();
				}
				WindowsPrincipal windowsPrincipal = default;
				string text = default;
				if (flag6)
				{
					try
					{
						AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
						if (Thread.CurrentPrincipal is WindowsPrincipal)
						{
							windowsPrincipal = (WindowsPrincipal)Thread.CurrentPrincipal;
							if (windowsPrincipal != null)
							{
								text = windowsPrincipal.Identity.Name;
								if (text.IndexOf("\\") >= 0)
								{
									text = text.Substring(text.IndexOf("\\") + 1);
								}
							}
						}
						else if (!(Thread.CurrentPrincipal is GenericPrincipal))
						{
						}
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ProjectData.ClearProjectError();
					}
				}
				if (m_Test)
				{
					MessageBox.Show("STEP 7");
				}
				_Closure_0024__44_002D3 obj2 = default;
				string text2 = default;
				string text3 = default;
				string text4 = default;
				string text5 = default;
				string text8 = default;
				string value = default;
				int num7 = default;
				bool aLLDepositorLed = default;
				bool aLLLSLed = default;
				string text11 = default;
				string text12 = default;
				string text13 = default;
				string text14 = default;
				string text15 = default;
				int HostID = default;
				bool bIsNew = default;
				_Closure_0024__44_002D2 obj3 = default;
				_Closure_0024__44_002D1 obj4 = default;
				while (true)
				{
					obj2 = new _Closure_0024__44_002D3(obj2);
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2 = obj;
					_BroadcastPort = 9999;
					m_LiveUpdatePath = null;
					m_LicExpireDate = new DateTime(2010, 12, 31);
					m_LicKey = null;
					m_ActivationKey = null;
					m_LicMaxUsers = 0;
					m_LicCompany = null;
					m_LicDaysLeft = 0;
					m_LicModules = null;
					m_LogSQL = false;
					m_StartupMenu = null;
					m_StartupAssembly = null;
					m_StartupTypeName = null;
					m_StartupParam = null;
					chan = null;
					localTcpPort = 0;
					m_IsRemote = false;
					m_OriginalConnectionString = null;
					_SchedulerLogTables = null;
					_SchedulerName = null;
					_SchedulerPort = null;
					_Scheduler = null;
					_CheckOrderShipItemStock = false;
					_IdleTimeout = 0;
					_IdleMode = -1;
					frmNewLogin frmNewLogin2 = new frmNewLogin();
					frmNewLogin2.Local = true;
					localTcpPort = 0;
					commandLineArgs = Environment.GetCommandLineArgs();
					if (commandLineArgs != null)
					{
						int num3 = commandLineArgs.Length - 1;
						for (int i = 1; i <= num3; i++)
						{
							if (Operators.CompareString(commandLineArgs[i].ToLowerInvariant(), "-machine", TextCompare: false) == 0 && i != commandLineArgs.Length - 1)
							{
								frmNewLogin2.RemoteMachine = commandLineArgs[i + 1];
							}
							else if (Operators.CompareString(commandLineArgs[i].ToLowerInvariant(), "-port", TextCompare: false) == 0 && i != commandLineArgs.Length - 1)
							{
								frmNewLogin2.RemoteTcpPort = commandLineArgs[i + 1];
							}
							else if (Operators.CompareString(commandLineArgs[i].ToLowerInvariant(), "-localport", TextCompare: false) == 0 && i != commandLineArgs.Length - 1)
							{
								localTcpPort = (int)Math.Round(Conversion.Val(commandLineArgs[i + 1]));
							}
							else if (Operators.CompareString(commandLineArgs[i].ToLowerInvariant(), "-test", TextCompare: false) == 0)
							{
								frmNewLogin2.Test = true;
							}
						}
						if ((Operators.CompareString(frmNewLogin2.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frmNewLogin2.RemoteTcpPort, string.Empty, TextCompare: false) == 0))
						{
							frmNewLogin2.RemoteMachine = string.Empty;
							frmNewLogin2.RemoteTcpPort = string.Empty;
						}
						else if ((Operators.CompareString(frmNewLogin2.RemoteMachine, string.Empty, TextCompare: false) == 0) & (Operators.CompareString(frmNewLogin2.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
						{
							frmNewLogin2.RemoteMachine = string.Empty;
							frmNewLogin2.RemoteTcpPort = string.Empty;
						}
					}
					if (m_Test)
					{
						frmNewLogin2.Test = true;
					}
					if (Operators.CompareString(frmNewLogin2.RemoteMachine, string.Empty, TextCompare: false) == 0 && Operators.CompareString(frmNewLogin2.RemoteTcpPort, string.Empty, TextCompare: false) == 0)
					{
						ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
						exeConfigurationFileMap.ExeConfigFilename = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
						Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
						AppSettingsSection appSettingsSection = (AppSettingsSection)configuration.GetSection("appSettings");
						KeyValueConfigurationCollection keyValueConfigurationCollection = appSettingsSection.Settings;
						KeyValueConfigurationCollection[] array = new KeyValueConfigurationCollection[1] { appSettingsSection.Settings };
						if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config"))
						{
							exeConfigurationFileMap = new ExeConfigurationFileMap();
							exeConfigurationFileMap.ExeConfigFilename = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config";
							configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
							AppSettingsSection appSettingsSection2 = (AppSettingsSection)configuration.GetSection("appSettings");
							array = new KeyValueConfigurationCollection[2] { keyValueConfigurationCollection, appSettingsSection2.Settings };
							m_ConfigurationFile = exeConfigurationFileMap.ExeConfigFilename;
						}
						try
						{
							IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("DateTimePickerFormat_" + Thread.CurrentThread.CurrentCulture.Name);
							if (dictionary != null)
							{
								if (dictionary["DateTime"] != null)
								{
									text2 = Conversions.ToString(dictionary["DateTime"]);
								}
								if (dictionary["HourMin"] != null)
								{
									text3 = Conversions.ToString(dictionary["HourMin"]);
								}
								if (dictionary["Date"] != null)
								{
									text4 = Conversions.ToString(dictionary["Date"]);
								}
								if (dictionary["Time"] != null)
								{
									text5 = Conversions.ToString(dictionary["Time"]);
								}
							}
						}
						catch (Exception ex19)
						{
							ProjectData.SetProjectError(ex19);
							Exception ex20 = ex19;
							ProjectData.ClearProjectError();
						}
						string text6 = null;
						string text7 = null;
						KeyValueConfigurationCollection[] array2 = array;
						for (int j = 0; j < array2.Length; j++)
						{
							keyValueConfigurationCollection = array2[j];
							if (keyValueConfigurationCollection == null)
							{
								continue;
							}
							int num4 = keyValueConfigurationCollection.Count - 1;
							for (int i = 0; i <= num4; i++)
							{
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLowerInvariant(), "Culture".ToLowerInvariant(), TextCompare: false) == 0)
								{
									text6 = ConfigurationManager.AppSettings["Culture"];
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLowerInvariant(), "UICulture".ToLowerInvariant(), TextCompare: false) == 0)
								{
									text7 = ConfigurationManager.AppSettings["UICulture"];
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "AllowAnimations".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									if (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0 || string.Compare(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "true", ignoreCase: true) == 0)
									{
										ThemeResolutionService.AllowAnimations = true;
									}
									else if (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "0", TextCompare: false) == 0 || string.Compare(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "false", ignoreCase: true) == 0)
									{
										ThemeResolutionService.AllowAnimations = false;
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "LVCommandsAssembly".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									MainToolbars.AddAssemblyFiles(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "RightToLeftLayout".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									if (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0 || string.Compare(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "true", ignoreCase: true) == 0)
									{
										flag = true;
									}
									else if (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "0", TextCompare: false) == 0 || string.Compare(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "false", ignoreCase: true) == 0)
									{
										flag = false;
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "HelpFile".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									text8 = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "SchedulerLogTables".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									_SchedulerLogTables = Strings.Split(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, ",");
									if (_SchedulerLogTables != null)
									{
										int num5 = _SchedulerLogTables.Length - 1;
										for (int k = 0; k <= num5; k++)
										{
											_SchedulerLogTables[k] = _SchedulerLogTables[k].Trim();
										}
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "SchedulerServer".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									_SchedulerName = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "SchedulerPort".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									_SchedulerPort = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "BroadcastPort".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									if (int.TryParse(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, out var result))
									{
										_BroadcastPort = result;
									}
									else
									{
										_BroadcastPort = 0;
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "BackgroundImage".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									value = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "ConnectionString".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.ConnectionString = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
									m_OriginalConnectionString = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "LogSQL".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, string.Empty, TextCompare: false) != 0 && (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value.ToLower(), "true".ToLower(), TextCompare: false) == 0 || Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0))
								{
									m_LogSQL = true;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DisableSplasher".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, string.Empty, TextCompare: false) != 0 && (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value.ToLower(), "true".ToLower(), TextCompare: false) == 0 || Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0))
								{
									disabled = true;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "WebService".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.WebServiceConnectUrl = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DebugLevel".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									frmNewLogin2.DebugLevel = (int)Conversions.ToLong(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "Local".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									if (Conversions.ToLong(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value) == 1)
									{
										frmNewLogin2.Local = true;
									}
									else
									{
										frmNewLogin2.Local = false;
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "RemoteMachine".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.RemoteMachine = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "RemoteTcpPort".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									frmNewLogin2.RemoteTcpPort = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "LocalTcpPort".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									localTcpPort = Convert.ToInt32(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(), "CheckOrderShipItemStock".ToLower(), TextCompare: false) == 0 && (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value.ToLower(), "true", TextCompare: false) == 0 || Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0))
								{
									_CheckOrderShipItemStock = true;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "Startupmenu".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									m_StartupMenu = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "StartupAssembly".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, string.Empty, TextCompare: false) != 0)
								{
									try
									{
										string[] array3 = Strings.Split(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, ";");
										if (array3 != null && array3.Length > 0)
										{
											int num6 = array3.Length - 1;
											for (int l = 0; l <= num6; l++)
											{
												string[] array4 = Strings.Split(array3[l], ",");
												if (array4 == null || array4.Length < 2 || Operators.CompareString(array4[0], string.Empty, TextCompare: false) == 0 || Operators.CompareString(array4[1], string.Empty, TextCompare: false) == 0)
												{
													continue;
												}
												m_StartupAssembly = (string[])Utils.CopyArray(m_StartupAssembly, new string[num7 + 1]);
												m_StartupTypeName = (string[])Utils.CopyArray(m_StartupTypeName, new string[num7 + 1]);
												m_StartupParam = (string[])Utils.CopyArray(m_StartupParam, new string[num7 + 1]);
												m_StartupAssembly[num7] = array4[0];
												m_StartupTypeName[num7] = array4[1];
												if (array4.Length >= 3)
												{
													int num8 = array4.Length - 1;
													for (int m = 2; m <= num8; m++)
													{
														if (Operators.CompareString(m_StartupParam[num7], string.Empty, TextCompare: false) != 0)
														{
															m_StartupParam[num7] += ",";
														}
														m_StartupParam[num7] += array4[m];
													}
												}
												else
												{
													m_StartupParam[num7] = null;
												}
												num7++;
											}
										}
									}
									catch (Exception ex21)
									{
										ProjectData.SetProjectError(ex21);
										Exception ex22 = ex21;
										m_StartupAssembly = null;
										m_StartupTypeName = null;
										m_StartupParam = null;
										ProjectData.ClearProjectError();
									}
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "ExecutablePath".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.ExecutablePath = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "MetricSystem".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.MetricSystemID = Conversions.ToInteger(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DatabaseType".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									frmNewLogin2.DataBaseType = (int)Conversions.ToLong(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DatabaseVersionMajor".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									frmNewLogin2.DataBaseVersionMajor = (int)Conversions.ToLong(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if ((Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DatabaseVersionMinor".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & Versioned.IsNumeric(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value))
								{
									frmNewLogin2.DataBaseVersionMinor = (int)Conversions.ToLong(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value);
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "DatasetPath".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									frmNewLogin2.DatasetPath = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "LiveUpdatePath".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									m_LiveUpdatePath = keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value;
								}
								if (Operators.CompareString(keyValueConfigurationCollection.AllKeys[i].ToLower(CultureInfo.InvariantCulture), "ShowMaximized".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
								{
									if (Operators.CompareString(keyValueConfigurationCollection[keyValueConfigurationCollection.AllKeys[i]].Value, "1", TextCompare: false) == 0)
									{
										frmNewLogin2.ShowMaximized = true;
									}
									else
									{
										frmNewLogin2.ShowMaximized = false;
									}
								}
							}
						}
						if (!string.IsNullOrEmpty(keyValueConfigurationCollection["ShortDatePattern"]?.Value) || !string.IsNullOrEmpty(keyValueConfigurationCollection["TwoDigitYearMax"]?.Value))
						{
							if (string.IsNullOrEmpty(text6))
							{
								text6 = CultureInfo.CurrentCulture.CompareInfo.Name;
							}
							if (string.IsNullOrEmpty(text7))
							{
								text7 = CultureInfo.CurrentUICulture.CompareInfo.Name;
							}
						}
						if (!string.IsNullOrEmpty(text6))
						{
							CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
							try
							{
								CultureInfo cultureInfo = new CultureInfo(text6);
								if (!string.IsNullOrEmpty(keyValueConfigurationCollection["ShortDatePattern"]?.Value))
								{
									cultureInfo.DateTimeFormat.ShortDatePattern = keyValueConfigurationCollection["ShortDatePattern"].Value;
								}
								if (!string.IsNullOrEmpty(keyValueConfigurationCollection["TwoDigitYearMax"]?.Value) && int.TryParse(keyValueConfigurationCollection["TwoDigitYearMax"].Value, out var result2))
								{
									cultureInfo.Calendar.TwoDigitYearMax = result2;
								}
								Thread.CurrentThread.CurrentCulture = cultureInfo;
							}
							catch (Exception ex23)
							{
								ProjectData.SetProjectError(ex23);
								Exception ex24 = ex23;
								MessageBox.Show($"Invalid Culture {text6} in configuration file {AppDomain.CurrentDomain.SetupInformation.ConfigurationFile}", "Logistics Vision 3+", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								Thread.CurrentThread.CurrentCulture = currentCulture;
								ProjectData.ClearProjectError();
							}
						}
						if (!string.IsNullOrEmpty(text7))
						{
							CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
							try
							{
								CultureInfo cultureInfo2 = new CultureInfo(text7);
								if (!string.IsNullOrEmpty(keyValueConfigurationCollection["ShortDatePattern"]?.Value))
								{
									cultureInfo2.DateTimeFormat.ShortDatePattern = keyValueConfigurationCollection["ShortDatePattern"].Value;
								}
								if (!string.IsNullOrEmpty(keyValueConfigurationCollection["TwoDigitYearMax"]?.Value) && int.TryParse(keyValueConfigurationCollection["TwoDigitYearMax"].Value, out var result3))
								{
									cultureInfo2.Calendar.TwoDigitYearMax = result3;
								}
								Thread.CurrentThread.CurrentUICulture = cultureInfo2;
							}
							catch (Exception ex25)
							{
								ProjectData.SetProjectError(ex25);
								Exception ex26 = ex25;
								MessageBox.Show($"Invalid UICulture {text7} in configuration file {AppDomain.CurrentDomain.SetupInformation.ConfigurationFile}", "Logistics Vision 3+", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								Thread.CurrentThread.CurrentUICulture = currentUICulture;
								ProjectData.ClearProjectError();
							}
						}
					}
					if (m_Test)
					{
						MessageBox.Show("STEP 8");
					}
					try
					{
						if (m_LogSQL)
						{
							if (m_IsTerminalServices && Operators.CompareString(m_ts_MachineName, string.Empty, TextCompare: false) != 0)
							{
								Trace.Listeners.Add(new TextWriterTraceListener(File.Create(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output-" + m_ts_MachineName + ".txt")));
							}
							else
							{
								Trace.Listeners.Add(new TextWriterTraceListener(File.Create(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\output.txt")));
							}
						}
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ProjectData.ClearProjectError();
					}
					if (Operators.CompareString(frmNewLogin2.ExecutablePath, string.Empty, TextCompare: false) == 0)
					{
						frmNewLogin2.ExecutablePath = ".";
					}
					if (Operators.CompareString(frmNewLogin2.DatasetPath, string.Empty, TextCompare: false) == 0 || Operators.CompareString(frmNewLogin2.DatasetPath, ".", TextCompare: false) == 0)
					{
						frmNewLogin2.DatasetPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
					}
					if (frmNewLogin2.DataBaseType == 2 && frmNewLogin2.DataBaseVersionMajor == 0 && frmNewLogin2.DataBaseVersionMinor == 0)
					{
						frmNewLogin2.DataBaseVersionMajor = 9;
						frmNewLogin2.DataBaseVersionMinor = 2;
					}
					if (m_Test)
					{
						MessageBox.Show("STEP 9");
					}
					InitializePath(frmNewLogin2);
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName = Dns.GetHostName();
					try
					{
						if (m_IsTerminalServices)
						{
							if (Operators.CompareString(m_ts_userName, string.Empty, TextCompare: false) != 0)
							{
								text = m_ts_userName;
							}
							if (Operators.CompareString(m_ts_MachineName, string.Empty, TextCompare: false) != 0)
							{
								obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName = m_ts_MachineName;
							}
						}
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						Trace.WriteLine(ex30.Message);
						ProjectData.ClearProjectError();
					}
					if (m_Test)
					{
						MessageBox.Show("STEP 10");
					}
					Trace.WriteLine(" =================================================================");
					Trace.WriteLine("Start Time: " + Conversions.ToString(DateTime.Now));
					if (windowsPrincipal != null && windowsPrincipal.Identity != null)
					{
						Trace.WriteLine("DOMAIN User: " + windowsPrincipal.Identity.Name);
					}
					Trace.WriteLine("Machine name: " + obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName);
					try
					{
						Trace.WriteLine("Terminal Services: " + m_IsTerminalServices);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ProjectData.ClearProjectError();
					}
					if (m_LogSQL)
					{
						Trace.WriteLine("Site Connection String: " + ((ILVisionForm)frmNewLogin2).ConnectionString);
					}
					Trace.WriteLine("Site Database type: " + Conversions.ToString(((ILVisionForm)frmNewLogin2).DataBaseType));
					Trace.Flush();
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						frmNewLogin2.txtUser.Text = text;
						frmNewLogin2.LogOnUsername = text;
					}
					try
					{
						string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision\\Login.ind";
						if (File.Exists(path))
						{
							StreamReader streamReader = new StreamReader(path);
							string text9 = streamReader.ReadLine();
							if (Operators.CompareString(text9, string.Empty, TextCompare: false) != 0)
							{
								frmNewLogin2.DomainID = Convert.ToInt32(text9);
							}
							streamReader.Close();
						}
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ProjectData.ClearProjectError();
					}
					if (m_Test)
					{
						MessageBox.Show("STEP 11");
					}
					frmNewLogin2.LogisticSiteChanged += LogisticSiteChanged_frmLogin;
					frmNewLogin2.ConnectionError += ConnectionError_frmLogin;
					frmNewLogin2.LiveUpdate += LiveUpdate_frmLogin;
					frmNewLogin2.IsEasy = m_IsEasy;
					if (m_IsEasy)
					{
						frmNewLogin2.Text = "Mantis Logistics Vision™ Easy";
					}
					else
					{
						frmNewLogin2.Text = "Mantis Logistics Vision™ Suite";
					}
					if (m_Test)
					{
						MessageBox.Show("STEP 12");
					}
					frmNewLogin2.ShowDialog();
					if (frmNewLogin2.UserInfo == null)
					{
						frmNewLogin2.Close();
						frmNewLogin2 = null;
						Trace.Close();
						return;
					}
					Splasher.Disabled = disabled;
					frmSplash.IsEasy = m_IsEasy;
					Splasher.TerminalServices = m_IsTerminalServices;
					Splasher.Create(typeof(frmSplash));
					ShowLoadedAssemblies(currentDomain);
					currentDomain.AssemblyLoad += OnAssemblyLoad;
					try
					{
						string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision\\Login.ind";
						StreamWriter streamWriter = new StreamWriter(path);
						streamWriter.WriteLine(frmNewLogin2.SelectedDC);
						streamWriter.Close();
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ProjectData.ClearProjectError();
					}
					if (!frmNewLogin2.UserInfo.Tables[0].Rows[0].IsNull("usr_AllDepositorsLED") && Operators.ConditionalCompareObjectEqual(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_AllDepositorsLED"], 1, TextCompare: false))
					{
						aLLDepositorLed = true;
					}
					if (!frmNewLogin2.UserInfo.Tables[0].Rows[0].IsNull("usr_AllLSLED") && Operators.ConditionalCompareObjectEqual(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_AllLSLED"], 1, TextCompare: false))
					{
						aLLLSLed = true;
					}
					if (frmNewLogin2.UserInfo.Tables[0].Columns.Contains("usr_AllowFormModificationLED"))
					{
						if (!frmNewLogin2.UserInfo.Tables[0].Rows[0].IsNull("usr_AllowFormModificationLED"))
						{
							frmNewLogin2.Parameters.Add("usr_AllowFormModificationLED", RuntimeHelpers.GetObjectValue(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_AllowFormModificationLED"]));
						}
						else
						{
							frmNewLogin2.Parameters.Add("usr_AllowFormModificationLED", 0);
						}
					}
					else
					{
						frmNewLogin2.Parameters.Add("usr_AllowFormModificationLED", 0);
					}
					if (frmNewLogin2.UserInfo.Tables[0].Columns.Contains("usr_FormFolder"))
					{
						string text10 = (frmNewLogin2.UserInfo.Tables[0].Rows[0].IsNull("usr_FormFolder") ? string.Empty : Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_FormFolder"]));
						if (Operators.CompareString(text10, string.Empty, TextCompare: false) == 0 || !Directory.Exists(text10))
						{
							text10 = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + Conversions.ToString(Path.AltDirectorySeparatorChar) + "My LVision Forms";
							if (!Directory.Exists(text10))
							{
								Directory.CreateDirectory(text10);
							}
						}
						frmNewLogin2.Parameters.Add("usr_FormFolder", text10);
					}
					Splasher.Status = "Initializing environment";
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain = frmMainBase.GetMainForm(frmNewLogin2);
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostName = obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName;
					if (m_IsTerminalServices && Operators.CompareString(m_ts_ip, string.Empty, TextCompare: false) != 0)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP = m_ts_ip;
					}
					else
					{
						try
						{
							List<IPAddress> iPAddress = GetIPAddress();
							if (iPAddress != null && iPAddress.Count > 0)
							{
								obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP = iPAddress[0].ToString();
							}
							else
							{
								bool flag7 = false;
								IPAddress[] addressList = Dns.GetHostEntry(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName).AddressList;
								foreach (IPAddress iPAddress2 in addressList)
								{
									if (!iPAddress2.IsIPv6LinkLocal && !iPAddress2.IsIPv6Multicast && !iPAddress2.IsIPv6SiteLocal && !iPAddress2.IsIPv6Teredo)
									{
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP = iPAddress2.ToString();
										flag7 = true;
										break;
									}
								}
								if (!flag7)
								{
									obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP = Dns.GetHostEntry(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName).AddressList[0].ToString();
								}
							}
						}
						catch (Exception ex37)
						{
							ProjectData.SetProjectError(ex37);
							Exception ex38 = ex37;
							obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP = Dns.GetHostEntry(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName).AddressList[0].ToString();
							ProjectData.ClearProjectError();
						}
					}
					if (frmNewLogin2.Right2Left == 1)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.RightToLeft = RightToLeft.Yes;
						if (flag)
						{
							LVBasicForm.RightToLeftRendering = true;
						}
					}
					frmNewLogin2.AssignPropertiesToForm(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, frmNewLogin2);
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainForm = obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.BackgroundImageFile = value;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainList = null;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainMenu = obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainMenuStrip;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainTree = null;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.CategoryIDs = frmNewLogin2.UserCategories;
					obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.IsEasy = m_IsEasy;
					try
					{
						text11 = Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_Name"]);
						text12 = Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_Login"]);
						text13 = Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["los_Description"]);
						text14 = Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["cmp_FullName"]);
						if (frmNewLogin2.UserInfo.Tables[0].Columns.Contains("lan_Description"))
						{
							text15 = Conversions.ToString(frmNewLogin2.UserInfo.Tables[0].Rows[0]["lan_Description"]);
						}
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ProjectData.ClearProjectError();
					}
					if (frmNewLogin2.UserInfo.Tables[0].Rows[0].IsNull("usr_LogisticSiteID") || Operators.ConditionalCompareObjectNotEqual(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LogisticSiteID, frmNewLogin2.UserInfo.Tables[0].Rows[0]["usr_LogisticSiteID"], TextCompare: false))
					{
						WsLogisticSite wsLogisticSite = new WsLogisticSite();
						DataSet dataSet = wsLogisticSite.OpenLogisticSite(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LogisticSiteID, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
						if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && !dataSet.Tables[0].Rows[0].IsNull("los_Description"))
						{
							text13 = Conversions.ToString(dataSet.Tables[0].Rows[0]["los_Description"]);
						}
					}
					if (!DatasetExtensions.IsEmpty(frmNewLogin2.UserInfo))
					{
						obj2._0024VB_0024Local_UserInfoDataset = frmNewLogin2.UserInfo.Copy();
					}
					else
					{
						obj2._0024VB_0024Local_UserInfoDataset = null;
					}
					frmNewLogin2.Close();
					frmNewLogin2 = null;
					try
					{
						UploadData(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
					}
					catch (Exception ex41)
					{
						ProjectData.SetProjectError(ex41);
						Exception ex42 = ex41;
						Trace.WriteLine(ex42.Message + "\r\n" + ex42.StackTrace + "\r\nUploadData");
						ProjectData.ClearProjectError();
					}
					try
					{
						Splasher.Status = "Loading " + text12 + " rights...";
						WsUsers wsUsers = new WsUsers();
						wsUsers.InitializeUserRights(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, aLLDepositorLed, aLLLSLed);
						wsUsers = null;
					}
					catch (Exception ex43)
					{
						ProjectData.SetProjectError(ex43);
						Exception ex44 = ex43;
						ProjectData.ClearProjectError();
					}
					try
					{
						Splasher.Status = "Starting new session...";
						WsUsers wsUsers = new WsUsers();
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.SessionID = wsUsers.StartSession(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName, "", "1", ref HostID, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
						wsUsers = null;
					}
					catch (Exception ex45)
					{
						ProjectData.SetProjectError(ex45);
						Exception ex46 = ex45;
						ProjectData.ClearProjectError();
					}
					if (Operators.CompareString(text4, string.Empty, TextCompare: false) != 0)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("DTPDateFormat", text4);
					}
					if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("DTPDateTimeFormat", text2);
					}
					if (Operators.CompareString(text5, string.Empty, TextCompare: false) != 0)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("DTPTimeFormat", text5);
					}
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("DTPHourMinFormat", text3);
					}
					try
					{
						Splasher.Status = "Starting application...";
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LogSQL = m_LogSQL;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.StartupMenu = m_StartupMenu;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.StartupAssembly = m_StartupAssembly;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.StartupTypeName = m_StartupTypeName;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.StartupParam = m_StartupParam;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Init();
						try
						{
							if (obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.MainStatus != null)
							{
								obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.AddStatusBarPanel("UserPanel", text11 + " (" + text12 + ")");
								obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.AddStatusBarPanel("CompanyLSPanel", text14 + " - " + text13);
								obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.AddStatusBarPanel("Hostname", obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_sMachineName);
							}
						}
						catch (Exception ex47)
						{
							ProjectData.SetProjectError(ex47);
							Exception ex48 = ex47;
							ProjectData.ClearProjectError();
						}
						if (Operators.CompareString(m_LiveUpdatePath, string.Empty, TextCompare: false) != 0 && Directory.Exists(m_LiveUpdatePath) && (Operators.CompareString(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ExecutablePath, ".", TextCompare: false) == 0 || Operators.CompareString(Path.GetDirectoryName(Application.ExecutablePath).ToLower(CultureInfo.InvariantCulture), obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ExecutablePath.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0))
						{
							try
							{
								string text16 = "1.1";
								if (File.Exists(m_LiveUpdatePath + "\\LVUpdates\\" + text16 + "\\Client\\FileInfo.txt"))
								{
									bool flag8 = false;
									Splasher.Status = "Checking live update...";
									DateTime lastWriteTime = File.GetLastWriteTime(m_LiveUpdatePath + "\\LVUpdates\\" + text16 + "\\Client\\FileInfo.txt");
									string path2 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision\\LiveUpdateFileInfo.ind";
									if (File.Exists(path2))
									{
										DateTime lastWriteTime2 = File.GetLastWriteTime(path2);
										if (DateTime.Compare(lastWriteTime2, lastWriteTime) < 0)
										{
											flag8 = true;
										}
									}
									else
									{
										flag8 = true;
									}
									if (flag8)
									{
										Splasher.Status = "Perform live update.";
										LiveUpdate();
										Application.Exit();
										return;
									}
									Splasher.Status = "Checking live update... OK";
								}
							}
							catch (Exception ex49)
							{
								ProjectData.SetProjectError(ex49);
								Exception ex50 = ex49;
								try
								{
									Splasher.Visible = false;
									MessageBox.Show(ex50.Message);
								}
								finally
								{
									Splasher.Visible = true;
								}
								ProjectData.ClearProjectError();
							}
						}
						bool flag9 = true;
						flag9 = true;
						if (flag9)
						{
							m_serverName = Conversions.ToString(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_RFServerName"]);
							if (obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_RFServerWFSPort"] != null && Operators.CompareString(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_RFServerWFSPort"].ToString(), string.Empty, TextCompare: false) != 0)
							{
								int result4 = 0;
								if (int.TryParse(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_RFServerWFSPort"].ToString(), out result4) && result4 > 0)
								{
									m_serverPort = result4;
								}
							}
							while (true)
							{
								try
								{
									Splasher.Status = "Connecting to " + m_serverName + "...";
									try
									{
										frmMainBase args = obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain;
										bool bIsPartner = false;
										Security.ReadKey(args, ref m_LicKey, ref m_LicMaxUsers, ref m_LicCompany, ref m_LicExpireDate, ref m_LicDaysLeft, ref m_ActivationKey, ref m_LicModules, ref bIsNew, ref bIsPartner);
									}
									catch (Exception ex51)
									{
										ProjectData.SetProjectError(ex51);
										Exception ex52 = ex51;
										ProjectData.ClearProjectError();
									}
									flag9 = RFCommConnect(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
									if (!flag9)
									{
										break;
									}
									obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Remote = m_Remote;
									bool bIsPartner2 = false;
									Splasher.Status = "License validation...";
									flag9 = CLicense.ValidateLicense(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, ref m_LicKey, ref m_LicExpireDate, ref m_LicMaxUsers, ref m_LicCompany, ref m_LicDaysLeft, ref m_LicModules, ref bIsNew, ref m_ActivationKey, ref bIsPartner2);
									if (bIsPartner2)
									{
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.IsLicValid = true;
									}
									if (m_IsEasy)
									{
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text = "ant LVision Easy";
									}
									else
									{
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text = "ant LVision";
									}
									if (Operators.CompareString(m_LicModules, string.Empty, TextCompare: false) == 0 || Operators.CompareString(m_LicModules, "8000", TextCompare: false) == 0 || Operators.CompareString(m_LicModules, "0000", TextCompare: false) == 0)
									{
										m_IsEasy = true;
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.IsEasy = true;
										m_LicModules = "A001";
									}
									try
									{
										int num9 = int.Parse(m_LicModules, NumberStyles.AllowHexSpecifier);
										if ((num9 & 1) != 1)
										{
											num9 = num9 | 1 | 0x2000;
											m_LicModules = Conversion.Hex(num9);
											m_IsEasy = true;
											obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.IsEasy = true;
										}
									}
									catch (Exception ex53)
									{
										ProjectData.SetProjectError(ex53);
										Exception ex54 = ex53;
										ProjectData.ClearProjectError();
									}
									Splasher.Status = "License validation... OK";
								}
								catch (SocketException ex55)
								{
									ProjectData.SetProjectError(ex55);
									SocketException ex56 = ex55;
									try
									{
										Splasher.Visible = false;
										if (ex56.ErrorCode == 10061)
										{
											string formMessage = ((LVBasicForm)obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).GetFormMessage("MSG_RFNotStarted");
											formMessage = ((Operators.CompareString(formMessage, string.Empty, TextCompare: false) != 0) ? string.Format(formMessage, m_serverName) : $"RFComm on {m_serverName} not started");
											switch (MessageBox.Show(formMessage, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text, MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
											{
											case DialogResult.Ignore:
												m_serverName = string.Empty;
												break;
											default:
												flag9 = false;
												ProjectData.ClearProjectError();
												goto end_IL_34cc;
											case DialogResult.Retry:
												break;
											}
										}
										else if (ex56.ErrorCode == 11001)
										{
											string formMessage = ex56.Message;
											formMessage = ((Operators.CompareString(formMessage, string.Empty, TextCompare: false) != 0) ? (formMessage + ": [" + m_serverName + "]") : $"RFComm on {m_serverName} no such host");
											switch (MessageBox.Show(formMessage, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text, MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
											{
											case DialogResult.Ignore:
												m_serverName = string.Empty;
												break;
											default:
												flag9 = false;
												ProjectData.ClearProjectError();
												goto end_IL_34cc;
											case DialogResult.Retry:
												break;
											}
										}
										else
										{
											string formMessage = ex56.Message;
											formMessage += "\r\n";
											formMessage += m_serverName;
											switch (MessageBox.Show(formMessage, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text, MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Hand))
											{
											case DialogResult.Ignore:
												m_serverName = string.Empty;
												break;
											default:
												flag9 = false;
												ProjectData.ClearProjectError();
												goto end_IL_34cc;
											case DialogResult.Retry:
												break;
											}
										}
									}
									finally
									{
										Splasher.Visible = true;
									}
									ProjectData.ClearProjectError();
									continue;
									end_IL_34cc:;
								}
								break;
							}
						}
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LicCompany = m_LicCompany;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LicExpireDate = m_LicExpireDate;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LicMaxUsers = m_LicMaxUsers;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LicKey = m_LicKey;
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LicModules = m_LicModules;
						if (flag9)
						{
							Splasher.Status = "Connecting to " + m_serverName + "... OK";
						}
						else
						{
							Splasher.Status = "Connecting to " + m_serverName + "... Failed";
						}
						if (flag9 && Operators.CompareString(m_LicCompany, string.Empty, TextCompare: false) != 0 && m_LicDaysLeft <= 15)
						{
							try
							{
								Splasher.Visible = false;
								string formMessage = ((LVBasicForm)obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).GetFormMessage("MSG_LicenseWillExpireError");
								if (Operators.CompareString(formMessage, string.Empty, TextCompare: false) != 0)
								{
									formMessage = string.Format(formMessage, m_LicDaysLeft);
								}
								if (Operators.CompareString(formMessage, string.Empty, TextCompare: false) == 0)
								{
									formMessage = $"License will expire in {m_LicDaysLeft} days. Please acquire a new license key.";
								}
								MessageBox.Show(formMessage, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
							finally
							{
								Splasher.Visible = true;
							}
						}
						if (flag9)
						{
							obj3 = new _Closure_0024__44_002D2(obj3);
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_3 = obj2;
							if (m_Remote != null)
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Remote = m_Remote;
								RfWorkstation_3 myWorkstationInfo_ = m_Remote.GetMyWorkstationInfo_3();
								if (myWorkstationInfo_ != null)
								{
									myWorkstationInfo_.LogonDate = Conversions.ToString(DateAndTime.Now);
									myWorkstationInfo_.LogisticSiteID = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LogisticSiteID;
									myWorkstationInfo_.LogisticUnitID = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LogisticUnitID;
									myWorkstationInfo_.Username = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.UserName;
									myWorkstationInfo_.LanguageID = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LanguageID;
									myWorkstationInfo_.RightToLeft = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.RightToLeft != RightToLeft.No;
									myWorkstationInfo_.BuildDate = BuildInfoNew.BuildDate;
									myWorkstationInfo_.BuildVersion = BuildInfoNew.BuildVersion;
									myWorkstationInfo_.ConnectionString = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ConnectionString;
									try
									{
										myWorkstationInfo_.ClientIP = obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HostIP;
									}
									catch (Exception ex57)
									{
										ProjectData.SetProjectError(ex57);
										Exception ex58 = ex57;
										ProjectData.ClearProjectError();
									}
									m_Remote.SetMyWorkstationInfo_3(myWorkstationInfo_);
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.RemoteEnabled = false;
								}
								else
								{
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.RemoteEnabled = false;
								}
								if (bIsNew)
								{
									try
									{
										if (Operators.CompareString(m_ActivationKey, string.Empty, TextCompare: false) != 0)
										{
											m_Remote.ChangeLicense(m_LicKey, CLicense.CryptActivationKey(m_ActivationKey).Replace("'", "''"));
										}
										else
										{
											m_Remote.ChangeLicense(m_LicKey, "");
										}
									}
									catch (Exception ex59)
									{
										ProjectData.SetProjectError(ex59);
										Exception ex60 = ex59;
										ProjectData.ClearProjectError();
									}
								}
							}
							else
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.RemoteEnabled = false;
							}
							if (Operators.CompareString(text8, string.Empty, TextCompare: false) == 0)
							{
								text8 = "lvision.chm";
							}
							if (text8.ToLower().StartsWith("http"))
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LVHelpFile = text8;
							}
							else if (Operators.CompareString(text8.ToLower(), "debughelp", TextCompare: false) != 0 && !File.Exists(text8))
							{
								if (File.Exists(Path.GetFileNameWithoutExtension(text8) + "-" + Conversions.ToString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LanguageID) + Path.GetExtension(text8)))
								{
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LVHelpFile = Path.GetFileNameWithoutExtension(text8) + "-" + Conversions.ToString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LanguageID) + Path.GetExtension(text8);
								}
								else
								{
									if (Operators.CompareString(text15, string.Empty, TextCompare: false) == 0)
									{
										Splasher.Status = "Loading language files...";
										WsLanguages wsLanguages = new WsLanguages();
										DataSet dataSet2 = wsLanguages.Open(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, "");
										if (dataSet2 != null && dataSet2.Tables.Count > 0)
										{
											if (dataSet2.Tables[0].Select("lan_ID = " + Conversions.ToString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LanguageID)).Length > 0)
											{
												text15 = Conversions.ToString(dataSet2.Tables[0].Select("lan_ID = " + Conversions.ToString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LanguageID))[0]["lan_Description"]);
											}
											dataSet2.Dispose();
										}
										Splasher.Status = "Loading language files... OK";
									}
									if (File.Exists(Path.GetFileNameWithoutExtension(text8) + "-" + text15 + Path.GetExtension(text8)))
									{
										obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LVHelpFile = Path.GetFileNameWithoutExtension(text8) + "-" + text15 + Path.GetExtension(text8);
									}
								}
							}
							else
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.LVHelpFile = text8;
							}
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.HelpInit();
							if (m_LogSQL)
							{
								if (obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["Debug_ShowSQL"] != null)
								{
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Remove("Debug_ShowSQL");
								}
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("Debug_ShowSQL", 1);
							}
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Closed += frmMain_Closed;
							if (m_IsEasy)
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("_IsEasy_", "1");
							}
							else
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters.Add("_IsEasy_", "0");
							}
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ShowFirstForms();
							currentDomain.AssemblyLoad -= OnAssemblyLoad;
							_Scheduler = new Scheduler();
							bool throwerror = ((string.IsNullOrEmpty(_SchedulerName) || string.IsNullOrEmpty(_SchedulerPort)) ? true : false);
							if (_Scheduler.OpenScheduler(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, ref _SchedulerName, ref _SchedulerPort, _CheckOrderShipItemStock) != 0 && Operators.CompareString(_SchedulerName, string.Empty, TextCompare: false) != 0)
							{
								Splasher.Status = "Connecting to event server " + _SchedulerName + "...";
								string[] logTables = _Scheduler.GetLogTables(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain, throwerror);
								if (logTables != null)
								{
									if (_SchedulerLogTables == null)
									{
										_SchedulerLogTables = logTables;
									}
									else
									{
										string[] array5 = logTables;
										foreach (string text17 in array5)
										{
											bool flag10 = false;
											string[] schedulerLogTables = _SchedulerLogTables;
											foreach (string text18 in schedulerLogTables)
											{
												if (text18.Equals(text17, StringComparison.InvariantCultureIgnoreCase))
												{
													flag10 = true;
													break;
												}
											}
											if (!flag10)
											{
												_SchedulerLogTables = (string[])Utils.CopyArray(_SchedulerLogTables, new string[Microsoft.VisualBasic.Information.UBound(_SchedulerLogTables) + 1 + 1]);
												_SchedulerLogTables[Microsoft.VisualBasic.Information.UBound(_SchedulerLogTables)] = text17;
											}
										}
									}
								}
								if (_SchedulerLogTables != null)
								{
									if (((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info == null)
									{
										((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info = new LVisionInfo();
									}
									((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables = _SchedulerLogTables;
									((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Program = "LVMAIN";
								}
							}
							_Scheduler.BeforeCommit += OnBeforeCommit;
							if (_CheckOrderShipItemStock)
							{
								if (((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info == null)
								{
									((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info = new LVisionInfo();
								}
								if (((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables == null)
								{
									((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables = new string[2] { "LV_OrderShipItemStock", "LV_StockPackType" };
								}
								else
								{
									if (!((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Contains("LV_OrderShipItemStock"))
									{
										Array.Resize(ref ((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables, ((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Length + 1);
										((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables[((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Length - 1] = "LV_OrderShipItemStock";
									}
									if (!((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Contains("LV_StockPackType"))
									{
										Array.Resize(ref ((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables, ((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Length + 1);
										((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables[((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Tables.Length - 1] = "LV_StockPackType";
									}
								}
								((ILVisionForm)obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain).Info.Program = "LVMAIN";
							}
							if (_Scheduler != null && Operators.CompareString(_SchedulerName, string.Empty, TextCompare: false) != 0 && Operators.CompareString(_SchedulerPort, string.Empty, TextCompare: false) != 0 && ((!DatasetExtensions.IsEmpty(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset) && obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Columns.Contains("usr_LogErrorsLED") && !obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0].IsNull("usr_LogErrorsLED") && Operators.CompareString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0]["usr_LogErrorsLED"].ToString(), "1", TextCompare: false) == 0) || (obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_LogErrorsLED"] != null && Operators.CompareString(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_LogErrorsLED"].ToString(), "1", TextCompare: false) == 0)))
							{
								CException.LogError = [SpecialName] (string message, string trace, ILVisionForm client) =>
								{
									try
									{
										if (_Scheduler != null)
										{
											_Scheduler.SubmitError(message, trace, obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
										}
									}
									catch (Exception ex79)
									{
										ProjectData.SetProjectError(ex79);
										Exception ex80 = ex79;
										ProjectData.ClearProjectError();
									}
								};
							}
							obj3._0024VB_0024Local_timer = null;
							try
							{
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ThemeInit();
								while (frmMainBase.NewMainForm != null)
								{
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Closed -= frmMain_Closed;
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain = frmMainBase.NewMainForm;
									frmMainBase.NewMainForm = null;
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Closed += frmMain_Closed;
									obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ShowDialog();
								}
								if ((DatasetExtensions.IsEmpty(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset) || !obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Columns.Contains("usr_IdleTimeLimit") || obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0].IsNull("usr_IdleTimeLimit") || !int.TryParse(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0]["usr_IdleTimeLimit"].ToString(), out _IdleTimeout) || _IdleTimeout <= 0) && (obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_IdleTimeLimit"] == null || !int.TryParse(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_IdleTimeLimit"].ToString(), out _IdleTimeout) || _IdleTimeout <= 0))
								{
									_IdleTimeout = 0;
								}
								if ((DatasetExtensions.IsEmpty(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset) || !obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Columns.Contains("usr_IdleTimeoutAction") || obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0].IsNull("usr_IdleTimeoutAction") || !int.TryParse(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_UserInfoDataset.Tables[0].Rows[0]["usr_IdleTimeoutAction"].ToString(), out _IdleMode) || (_IdleMode != 0 && _IdleMode != 1)) && (obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_IdleTimeoutAction"] == null || !int.TryParse(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Parameters["sys_IdleTimeoutAction"].ToString(), out _IdleMode) || (_IdleMode != 0 && _IdleMode != 1)))
								{
									_IdleMode = -1;
								}
								if (_IdleTimeout > 0 && (_IdleMode == 0 || _IdleMode == 1))
								{
									obj4 = new _Closure_0024__44_002D1(obj4);
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4 = obj3;
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle = new ApplicationIdle();
									Application.AddMessageFilter(obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle);
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer = new System.Windows.Forms.Timer();
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Interval = 60000;
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Start();
									obj4._0024VB_0024Local_TimeElapsed = new TimeSpan(DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_timer.Tick += obj4._Lambda_0024__1;
									obj4._0024VB_0024NonLocal__0024VB_0024Closure_4._0024VB_0024Local_applicationIdle.Activity += obj4._Lambda_0024__3;
								}
								if (_Scheduler != null && Operators.CompareString(_SchedulerName, string.Empty, TextCompare: false) != 0 && Operators.CompareString(_SchedulerPort, string.Empty, TextCompare: false) != 0)
								{
									_Scheduler.UserLogon(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
								}
								obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.ShowDialog();
							}
							catch (ObjectDisposedException ex61)
							{
								ProjectData.SetProjectError(ex61);
								ObjectDisposedException ex62 = ex61;
								ProjectData.ClearProjectError();
							}
							finally
							{
								try
								{
									if (obj3._0024VB_0024Local_timer != null)
									{
										obj3._0024VB_0024Local_timer.Stop();
										obj3._0024VB_0024Local_timer.Dispose();
										if (obj3._0024VB_0024Local_applicationIdle != null)
										{
											Application.RemoveMessageFilter(obj3._0024VB_0024Local_applicationIdle);
											obj3._0024VB_0024Local_applicationIdle = null;
										}
									}
								}
								catch (Exception ex63)
								{
									ProjectData.SetProjectError(ex63);
									Exception ex64 = ex63;
									ProjectData.ClearProjectError();
								}
								try
								{
									if (_Scheduler != null && Operators.CompareString(_SchedulerName, string.Empty, TextCompare: false) != 0 && Operators.CompareString(_SchedulerPort, string.Empty, TextCompare: false) != 0)
									{
										_Scheduler.UserLogout(obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
									}
								}
								catch (Exception ex65)
								{
									ProjectData.SetProjectError(ex65);
									Exception ex66 = ex65;
									ProjectData.ClearProjectError();
								}
							}
							obj3._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Closed -= frmMain_Closed;
						}
						CException.LogError = null;
						if (_Scheduler != null)
						{
							_Scheduler.BeforeCommit -= OnBeforeCommit;
							_Scheduler.Close(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
							_Scheduler = null;
						}
						try
						{
							WsUsers wsUsers = new WsUsers();
							wsUsers.EndSession(obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.SessionID, obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain);
							wsUsers = null;
						}
						catch (Exception ex67)
						{
							ProjectData.SetProjectError(ex67);
							Exception ex68 = ex67;
							ProjectData.ClearProjectError();
						}
						if (obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain != null && obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Restart)
						{
							obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain = null;
							Application.Restart();
						}
					}
					catch (Exception ex69)
					{
						ProjectData.SetProjectError(ex69);
						Exception ex70 = ex69;
						try
						{
							string path3 = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMainErrors.txt";
							if (File.Exists(path3))
							{
								List<string> list = new List<string>();
								list.Add("----------------------");
								list.Add(DateTime.Now.ToString());
								list.Add(ex70.Message);
								for (Exception innerException = ex70.InnerException; innerException != null; innerException = innerException.InnerException)
								{
									list.Add(innerException.Message);
								}
								list.Add(ex70.StackTrace);
								list.Add("----------------------");
								list.Add("");
								string[] contents = list.ToArray();
								File.AppendAllLines(path3, contents);
							}
						}
						catch (Exception ex71)
						{
							ProjectData.SetProjectError(ex71);
							Exception ex72 = ex71;
							ProjectData.ClearProjectError();
						}
						CException.Message(ex70);
						ProjectData.ClearProjectError();
					}
					finally
					{
						Trace.WriteLine("Logoff time: " + Conversions.ToString(DateTime.Now));
						Trace.WriteLine(" ==================================================================");
						Trace.Close();
						try
						{
							RFCommDisConnect();
						}
						catch (Exception ex73)
						{
							ProjectData.SetProjectError(ex73);
							Exception ex74 = ex73;
							ProjectData.ClearProjectError();
						}
						Application.ApplicationExit -= OnApplicationExit;
					}
					if (obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain != null && obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Logoff)
					{
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain.Dispose();
						obj2._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_ofrmMain = null;
						continue;
					}
					break;
				}
			}
			catch (Exception ex75)
			{
				ProjectData.SetProjectError(ex75);
				Exception ex76 = ex75;
				Trace.WriteLine(ex76.Message + "\r\n" + ex76.StackTrace);
				Trace.Flush();
				CException.Message(ex76);
				ProjectData.ClearProjectError();
			}
			try
			{
				if (chan != null)
				{
					ChannelServices.UnregisterChannel(chan);
					chan = null;
				}
			}
			catch (Exception ex77)
			{
				ProjectData.SetProjectError(ex77);
				Exception ex78 = ex77;
				ProjectData.ClearProjectError();
			}
		}
	}

	private static List<IPAddress> GetIPAddress()
	{
		List<IPAddress> list = new List<IPAddress>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (!networkInterface.GetIPProperties().MulticastAddresses.Any() || !networkInterface.SupportsMulticast)
			{
				continue;
			}
			IPv4InterfaceProperties iPv4Properties = networkInterface.GetIPProperties().GetIPv4Properties();
			if (iPv4Properties == null || networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.GetIPProperties().GatewayAddresses.Count == 0)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(unicastAddress.Address);
				}
			}
		}
		return list;
	}

	private static bool InitializeRemoteConfig(bool wait, Form frmmain)
	{
		bool result = false;
		try
		{
			if (_BroadcastPort <= 0)
			{
				return true;
			}
			List<LVisionRemoteConfig> availableRFServers;
			try
			{
				if (frmmain != null)
				{
					frmmain.Cursor = Cursors.WaitCursor;
				}
				availableRFServers = GetAvailableRFServers();
			}
			finally
			{
				if (frmmain != null)
				{
					frmmain.Cursor = Cursors.Default;
				}
			}
			if (availableRFServers.Count > 0)
			{
				Form form = new Form();
				try
				{
					form.StartPosition = FormStartPosition.CenterScreen;
					form.ControlBox = false;
					form.Size = new Size(350, 300);
					form.Text = "Select RF Server";
					Panel panel = new Panel();
					panel.Dock = DockStyle.Fill;
					panel.Size = new Size(284, 226);
					ListView listView = new ListView();
					listView.View = View.Details;
					listView.HoverSelection = false;
					listView.Columns.Add("Server", 200);
					listView.Columns.Add("Version", 80);
					listView.FullRowSelect = true;
					listView.Dock = DockStyle.Fill;
					panel.Controls.Add(listView);
					Panel panel2 = new Panel();
					panel2.Dock = DockStyle.Bottom;
					panel2.Size = new Size(284, 35);
					Button button = new Button();
					button.Text = "OK";
					button.Size = new Size(75, 23);
					button.Location = new Point(5, 6);
					Button button2 = new Button();
					button2.Text = "Cancel";
					button2.Size = new Size(75, 23);
					button2.Location = new Point(155, 6);
					Button button3 = new Button();
					button3.Text = "Refresh";
					button3.Size = new Size(75, 23);
					button3.Location = new Point(245, 6);
					panel2.Controls.AddRange(new Control[3] { button, button2, button3 });
					foreach (LVisionRemoteConfig item in availableRFServers)
					{
						ListViewItem listViewItem = new ListViewItem();
						listViewItem.Text = item.Name;
						listViewItem.SubItems.Add(item.BuildVersion);
						listViewItem.Tag = item;
						listView.Items.Add(listViewItem);
					}
					button3.Click += [SpecialName] (object s, EventArgs e) =>
					{
						try
						{
							availableRFServers = GetAvailableRFServers();
							listView.Items.Clear();
							if (availableRFServers != null)
							{
								foreach (LVisionRemoteConfig item2 in availableRFServers)
								{
									ListViewItem value = new ListViewItem
									{
										Text = item2.Name,
										SubItems = { item2.BuildVersion },
										Tag = item2
									};
									listView.Items.Add(value);
								}
								return;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							MessageBox.Show(ex4.Message, "LVision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							ProjectData.ClearProjectError();
						}
					};
					button2.Click += [SpecialName] (object s, EventArgs e) =>
					{
						result = false;
						form.Close();
					};
					listView.ItemActivate += [SpecialName] (object s, EventArgs e) =>
					{
						button.PerformClick();
					};
					button.Click += [SpecialName] (object s, EventArgs e) =>
					{
						if (listView.SelectedItems.Count == 0)
						{
							return;
						}
						ListViewItem listViewItem2 = listView.SelectedItems[0];
						try
						{
							LVisionRemoteConfig lVisionRemoteConfig = (LVisionRemoteConfig)listViewItem2.Tag;
							ManualResetEvent manualResetEvent = null;
							manualResetEvent = new ManualResetEvent(initialState: false);
							GetConfigFromRemote(lVisionRemoteConfig.Name, lVisionRemoteConfig.WorkForceServerPort, manualResetEvent);
							if (manualResetEvent != null && !manualResetEvent.WaitOne(20000))
							{
								result = false;
								form.Close();
							}
							else
							{
								result = true;
								form.Close();
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							MessageBox.Show(ex4.Message, "LVision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							ProjectData.ClearProjectError();
						}
					};
					form.Controls.AddRange(new Control[2] { panel, panel2 });
					form.ShowDialog();
				}
				finally
				{
					if (form != null)
					{
						((IDisposable)form).Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void UpdateConfigFromRemote(LVisionRemoteConfig confg)
	{
		if (confg == null)
		{
			return;
		}
		if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision"))
		{
			Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision");
		}
		string text = m_ConfigurationFile;
		ConfigXmlDocument configXmlDocument = new ConfigXmlDocument();
		if (!File.Exists(text))
		{
			try
			{
				using StreamWriter streamWriter = new StreamWriter(text);
				streamWriter.WriteLine("<configuration>");
				streamWriter.WriteLine(" <appSettings>");
				streamWriter.WriteLine(" <add key=\"ConnectionString\" value=\"\" />");
				streamWriter.WriteLine(" <add key=\"DatabaseType\" value=\"\" />");
				streamWriter.WriteLine(" <add key=\"ExecutablePath\" value=\".\" />");
				streamWriter.WriteLine(" <add key=\"DatasetPath\" value=\".\" />");
				streamWriter.WriteLine(" <add key=\"StartupMenu\" value=\"\" />");
				streamWriter.WriteLine(" <add key=\"CheckOrderShipItemStock\" value=\"False\" />");
				streamWriter.WriteLine(" <add key=\"LogSQL\" value=\"False\" />");
				streamWriter.WriteLine(" <add key=\"ShowMaximized\" value=\"0\" />");
				streamWriter.WriteLine(" </appSettings>");
				streamWriter.WriteLine(" <startup useLegacyV2RuntimeActivationPolicy=\"true\">");
				streamWriter.WriteLine("  <supportedRuntime version=\"v4.0\" sku=\".NETFramework,Version=v4.0\" />");
				streamWriter.WriteLine(" </startup>");
				streamWriter.WriteLine("</configuration>");
				streamWriter.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config";
				using (StreamWriter streamWriter2 = new StreamWriter(text))
				{
					streamWriter2.WriteLine("<configuration>");
					streamWriter2.WriteLine(" <appSettings>");
					streamWriter2.WriteLine(" <add key=\"ConnectionString\" value=\"\" />");
					streamWriter2.WriteLine(" <add key=\"DatabaseType\" value=\"\" />");
					streamWriter2.WriteLine(" <add key=\"ExecutablePath\" value=\".\" />");
					streamWriter2.WriteLine(" <add key=\"DatasetPath\" value=\".\" />");
					streamWriter2.WriteLine(" <add key=\"StartupMenu\" value=\"\" />");
					streamWriter2.WriteLine(" <add key=\"CheckOrderShipItemStock\" value=\"False\" />");
					streamWriter2.WriteLine(" <add key=\"LogSQL\" value=\"False\" />");
					streamWriter2.WriteLine(" <add key=\"ShowMaximized\" value=\"0\" />");
					streamWriter2.WriteLine(" </appSettings>");
					streamWriter2.WriteLine(" <startup useLegacyV2RuntimeActivationPolicy=\"true\">");
					streamWriter2.WriteLine("  <supportedRuntime version=\"v4.0\" sku=\".NETFramework,Version=v4.0\" />");
					streamWriter2.WriteLine(" </startup>");
					streamWriter2.WriteLine("</configuration>");
					streamWriter2.Close();
				}
				ProjectData.ClearProjectError();
			}
		}
		configXmlDocument.Load(text);
		for (XmlNode xmlNode = configXmlDocument.SelectSingleNode("/configuration/appSettings/add"); xmlNode != null; xmlNode = xmlNode.NextSibling)
		{
			if (xmlNode.Attributes != null && xmlNode.Attributes["key"] != null && xmlNode.Attributes["key"].Value != null)
			{
				string left = xmlNode.Attributes["key"].Value.ToLower();
				if (Operators.CompareString(left, "ConnectionString".ToLower(), TextCompare: false) == 0)
				{
					xmlNode.Attributes["value"].Value = confg.ConnectionString;
				}
				else if (Operators.CompareString(left, "DatabaseType".ToLower(), TextCompare: false) == 0)
				{
					xmlNode.Attributes["value"].Value = Conversions.ToString(confg.DatabaseType);
				}
			}
		}
		try
		{
			configXmlDocument.Save(text);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config";
			configXmlDocument.Save(text);
			ProjectData.ClearProjectError();
		}
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		exeConfigurationFileMap.ExeConfigFilename = text;
		Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
		AppSettingsSection appSettingsSection = (AppSettingsSection)configuration.GetSection("appSettings");
		if (appSettingsSection.Settings["ConnectionString"] == null)
		{
			appSettingsSection.Settings.Add("ConnectionString", confg.ConnectionString);
		}
		if (appSettingsSection.Settings["DatabaseType"] == null)
		{
			appSettingsSection.Settings.Add("DatabaseType", Conversions.ToString(confg.DatabaseType));
		}
		if (confg.Parameters != null)
		{
			foreach (LVisionRemoteConfigPairValues parameter in confg.Parameters)
			{
				if (!parameter.Name.Equals("ExecutablePath", StringComparison.InvariantCultureIgnoreCase) && !parameter.Name.Equals("DatasetPath", StringComparison.InvariantCultureIgnoreCase))
				{
					if (appSettingsSection.Settings[parameter.Name] == null)
					{
						appSettingsSection.Settings.Add(parameter.Name, parameter.Value);
					}
					else
					{
						appSettingsSection.Settings[parameter.Name].Value = parameter.Value;
					}
				}
			}
		}
		configuration.Save(ConfigurationSaveMode.Modified);
	}

	private static void GetConfigFromRemote(string server, int port, ManualResetEvent finish)
	{
		if (m_Remote != null)
		{
			RealTimeRefresh remote = m_Remote;
			LVisionRemoteConfig data = new LVisionRemoteConfig();
			remote.RemoteConfig(ref data, [SpecialName] (LVisionRemoteConfig ee) =>
			{
				try
				{
					UpdateConfigFromRemote(ee);
					if (finish != null)
					{
						finish.Set();
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					finish.Set();
					ProjectData.ClearProjectError();
				}
			});
			return;
		}
		bool useBinarySerializer = false;
		TcpClient tcpClient = new TcpClient();
		byte[] array = new byte[0];
		LVisionRemoteConfig lVisionRemoteConfig = null;
		checked
		{
			try
			{
				IAsyncResult asyncResult = tcpClient.BeginConnect(server, port, null, null);
				if (!asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(10.0)))
				{
					throw new ConnectionRFTimeout($"RF Communication Server {server} connection timed out");
				}
				tcpClient.EndConnect(asyncResult);
				tcpClient.SendTimeout = 5000;
				int num = 10;
				int num2 = 0;
				array = new byte[0];
				using (MemoryStream memoryStream = new MemoryStream())
				{
					RealTimeRefresh.Serialize(memoryStream, new LVisionRemoteConfig(), ref useBinarySerializer);
					tcpClient.GetStream().Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
					memoryStream.Close();
				}
				tcpClient.GetStream().ReadTimeout = 10000;
				tcpClient.ReceiveBufferSize = 8096;
				num2 = 0;
				while (true)
				{
					byte[] array2 = new byte[tcpClient.ReceiveBufferSize - 1 + 1];
					asyncResult = tcpClient.GetStream().BeginRead(array2, 0, array2.Length, null, null);
					if (!asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(num)))
					{
						throw new ConnectionRFTimeout($"RF Communication Server {server} connection timed out");
					}
					Array.Resize(ref array, array.Length + array2.Length);
					Array.Copy(array2, 0, array, num2, tcpClient.ReceiveBufferSize);
					num2 += tcpClient.ReceiveBufferSize;
					if (!tcpClient.GetStream().DataAvailable)
					{
						break;
					}
					num = 5;
				}
			}
			finally
			{
				try
				{
					tcpClient.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			if (array != null && array.Length > 0)
			{
				using MemoryStream stream = new MemoryStream(array);
				object objectValue = RuntimeHelpers.GetObjectValue(RealTimeRefresh.Deserialize(stream, ref useBinarySerializer));
				if (objectValue != null && objectValue is LVisionRemoteConfig)
				{
					lVisionRemoteConfig = (LVisionRemoteConfig)objectValue;
					UpdateConfigFromRemote(lVisionRemoteConfig);
					if (finish != null)
					{
						finish.Set();
						return;
					}
				}
			}
			throw new ConnectionRFTimeout($"RF Communication Server {server} connection timed out");
		}
	}

	private static List<UdpClient> CreateUdpClients(int port)
	{
		List<UdpClient> list = new List<UdpClient>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (!networkInterface.GetIPProperties().MulticastAddresses.Any() || !networkInterface.SupportsMulticast)
			{
				continue;
			}
			IPv4InterfaceProperties iPv4Properties = networkInterface.GetIPProperties().GetIPv4Properties();
			if (iPv4Properties == null || networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.GetIPProperties().GatewayAddresses.Count == 0)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(new UdpClient(new IPEndPoint(unicastAddress.Address, port)));
				}
			}
		}
		return list;
	}

	private static List<LVisionRemoteConfig> GetAvailableRFServers()
	{
		List<LVisionRemoteConfig> list = new List<LVisionRemoteConfig>();
		List<UdpClient> list2 = CreateUdpClients(0);
		foreach (UdpClient item in list2)
		{
			byte[] bytes = Encoding.ASCII.GetBytes("LVMain");
			IPEndPoint iPEndPoint = null;
			item.EnableBroadcast = true;
			try
			{
				int num = item.Send(bytes, bytes.Length, new IPEndPoint(IPAddress.Broadcast, _BroadcastPort));
			}
			catch (SocketException ex)
			{
				ProjectData.SetProjectError(ex);
				SocketException ex2 = ex;
				ProjectData.ClearProjectError();
				continue;
			}
			try
			{
				while (true)
				{
					TimeSpan timeout = TimeSpan.FromSeconds(10.0);
					IAsyncResult asyncResult = item.BeginReceive(null, null);
					asyncResult.AsyncWaitHandle.WaitOne(timeout);
					if (!asyncResult.IsCompleted)
					{
						break;
					}
					iPEndPoint = null;
					byte[] buffer = item.EndReceive(asyncResult, ref iPEndPoint);
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(LVisionRemoteConfig));
					using (MemoryStream stream = new MemoryStream(buffer))
					{
						LVisionRemoteConfig lVisionRemoteConfig = (LVisionRemoteConfig)xmlSerializer.Deserialize(stream);
						bool flag = false;
						foreach (LVisionRemoteConfig item2 in list)
						{
							if (item2.Name.Equals(lVisionRemoteConfig.Name, StringComparison.InvariantCultureIgnoreCase))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list.Add(lVisionRemoteConfig);
						}
					}
					if (item.Available == 0)
					{
						Thread.Sleep(1000);
						if (item.Available == 0)
						{
							break;
						}
					}
				}
			}
			catch (SocketException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SocketException ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
		foreach (UdpClient item3 in list2)
		{
			item3.Close();
		}
		return list;
	}

	private static bool ValidateUser(frmMainBase frm, string password, DataSet UserInfo)
	{
		bool result;
		try
		{
			int num = 0;
			int num2 = 0;
			string name = ((frm.Parameters["sys_UserValidationDomain"] == null || Operators.CompareString(frm.Parameters["sys_UserValidationDomain"].ToString(), "", TextCompare: false) == 0) ? null : frm.Parameters["sys_UserValidationDomain"].ToString());
			if (frm.Parameters["sys_UserValidationType"] != null)
			{
				if (Operators.CompareString(frm.Parameters["sys_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
				{
					num = 1;
				}
				else if (Operators.CompareString(frm.Parameters["sys_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
				{
					num = 2;
				}
			}
			num2 = 0;
			if (!DatasetExtensions.IsEmpty(UserInfo) && UserInfo.Tables[0].Columns.Contains("usr_UserValidationType") && !UserInfo.Tables[0].Rows[0].IsNull("usr_UserValidationType"))
			{
				if (Operators.CompareString(UserInfo.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
				{
					num2 = 1;
				}
				else if (Operators.CompareString(UserInfo.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
				{
					num2 = 2;
				}
			}
			if (num2 == 1 || num == 1)
			{
				using PrincipalContext principalContext = new PrincipalContext(ContextType.Domain, name);
				result = (principalContext.ValidateCredentials(frm.UserName, password) ? true : false);
			}
			else
			{
				WsUsers wsUsers = new WsUsers();
				result = !DatasetExtensions.IsEmpty(wsUsers.GetUserInfo(frm.UserName, password, frm));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool ApplicationIsActivated()
	{
		IntPtr foregroundWindow = GetForegroundWindow();
		if (foregroundWindow == IntPtr.Zero)
		{
			return false;
		}
		int id = Process.GetCurrentProcess().Id;
		int processId = default;
		GetWindowThreadProcessId(foregroundWindow, ref processId);
		return processId == id;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetWindowThreadProcessId(IntPtr handle, ref int processId);

	private static void OnBeforeCommit(object sender, Scheduler.BeforeCommitEventArgs e)
	{
		if (m_MainForm != null && _CheckOrderShipItemStock)
		{
			CheckOSS.Check(e.args, e.Transaction);
		}
	}

	private static void OnApplicationExit(object sender, EventArgs e)
	{
		if (m_MainForm != null)
		{
			m_MainForm.CloseLV();
		}
	}

	private static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs args)
	{
		string text = "";
		if (args.ExceptionObject != null)
		{
			Exception ex = (Exception)args.ExceptionObject;
			text += PrintException(ex);
			while (ex.InnerException != null)
			{
				ex = ex.InnerException;
				text += PrintException(ex);
			}
			MessageBox.Show(text);
		}
	}

	private static string PrintException(Exception e)
	{
		string text = e.Message + "\r\n" + e.StackTrace + "\r\n";
		Trace.WriteLine(text);
		return text;
	}

	private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
	{
		if (!(args.LoadedAssembly is AssemblyBuilder) && Operators.CompareString(args.LoadedAssembly.GetType().FullName, "System.Reflection.Emit.InternalAssemblyBuilder", TextCompare: false) != 0 && !string.IsNullOrEmpty(args.LoadedAssembly.Location))
		{
			Splasher.Status = "Loaded Assembly: " + args.LoadedAssembly.GetName().Name;
		}
	}

	private static void ShowLoadedAssemblies(AppDomain domain)
	{
		IEnumerable<Assembly> enumerable = from assembly in AppDomain.CurrentDomain.GetAssemblies()
			where !(assembly is AssemblyBuilder) && Operators.CompareString(assembly.GetType().FullName, "System.Reflection.Emit.InternalAssemblyBuilder", TextCompare: false) != 0
			select (assembly);
		foreach (Assembly item in enumerable)
		{
			if (!string.IsNullOrEmpty(item.Location))
			{
				Splasher.Status = "Loaded Assembly: " + item.GetName().Name;
			}
		}
		Console.WriteLine();
	}

	private static void InitializePath(ILVisionForm frm)
	{
		string folderPath;
		if (m_IsRemote)
		{
			folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			folderPath += "\\LVision";
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			if (!Directory.Exists(folderPath + "\\Datasets"))
			{
				Directory.CreateDirectory(folderPath + "\\Dataset");
			}
			if (!Directory.Exists(folderPath + "\\Icons"))
			{
				Directory.CreateDirectory(folderPath + "\\Icons");
			}
			if (!Directory.Exists(folderPath + "\\ReportDocuments"))
			{
				Directory.CreateDirectory(folderPath + "\\ReportDocuments");
			}
			WsIO wsIO = new WsIO();
			wsIO.CopyRemoteFile(frm, "menu-WMS.xml", folderPath + "\\menu-WMS.xml", CopyAlways: false, IgnoreError: true);
			wsIO.CopyRemoteFile(frm, "menu-PRD.xml", folderPath + "\\menu-PRD.xml", CopyAlways: false, IgnoreError: true);
			wsIO.CopyRemoteFile(frm, "menu-FSM.xml", folderPath + "\\menu-FSM.xml", CopyAlways: false, IgnoreError: true);
		}
		else
		{
			folderPath = Application.StartupPath;
		}
		frm.Parameters.Remove("DataPath");
		frm.Parameters.Add("DataPath", folderPath);
	}

	private static void LiveUpdate_frmLogin(object sender, frmLogin.LiveUpdateEventArgs e)
	{
		try
		{
			frmNewLogin frmNewLogin2 = (frmNewLogin)sender;
			if (Operators.CompareString(frmNewLogin2.ExecutablePath, ".", TextCompare: false) == 0 || Operators.CompareString(Path.GetDirectoryName(Application.ExecutablePath).ToLower(CultureInfo.InvariantCulture), ((frmLogin)sender).ExecutablePath.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
			{
				LiveUpdate();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Mantis Logistics Vision", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private static bool LiveUpdate()
	{
		checked
		{
			if (Directory.Exists(AppDomain.CurrentDomain.BaseDirectory + "LVLiveUpdate"))
			{
				string text = AppDomain.CurrentDomain.BaseDirectory;
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text.Substring(text.Length - 1, 1), "\\", TextCompare: false) == 0)
				{
					text = text.Substring(0, text.Length - 1);
				}
				Process process = new Process();
				if (Operators.CompareString(m_LiveUpdatePath, string.Empty, TextCompare: false) != 0)
				{
					string text2 = " -auto \"" + text + "\"";
					text2 = text2 + " \"" + m_LiveUpdatePath + "\"";
					process.StartInfo.Arguments = text2;
					string arg = ((!ConfigurationManager.AppSettings.AllKeys.Contains("LVUpdateSimple") || Operators.CompareString(ConfigurationManager.AppSettings["LVUpdateSimple"], "1", TextCompare: false) != 0) ? "LVLiveUpdate.exe" : "LVLiveUpdateSimple.exe");
					process.StartInfo.FileName = $"{text}\\LVLiveUpdate\\{arg}";
					process.StartInfo.WorkingDirectory = text;
					process.Start();
					Application.Exit();
				}
				else
				{
					string text2 = " -local \"" + text + "\"";
					process.StartInfo.Arguments = text2;
					string arg2 = ((!ConfigurationManager.AppSettings.AllKeys.Contains("LVUpdateSimple") || Operators.CompareString(ConfigurationManager.AppSettings["LVUpdateSimple"], "1", TextCompare: false) != 0) ? "LVLiveUpdate.exe" : "LVLiveUpdateSimple.exe");
					process.StartInfo.FileName = $"{text}\\LVLiveUpdate\\{arg2}";
					process.StartInfo.WorkingDirectory = text;
					process.Start();
					Application.Exit();
				}
			}
			return true;
		}
	}

	private static void ConnectionError_frmLogin(object sender, frmLogin.ConnectionErrorEventArgs e)
	{
		checked
		{
			try
			{
				if (e.ex != null)
				{
					CException.Message(e.ex);
				}
				frmNewLogin frmNewLogin2 = (frmNewLogin)sender;
				if ((e.ex == null || !_RfConfig) && InitializeRemoteConfig(wait: true, frmNewLogin2))
				{
					ConfigurationManager.RefreshSection("appSettings");
					if (ConfigurationManager.AppSettings.AllKeys.Contains("ConnectionString"))
					{
						frmNewLogin2.ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
					}
					if (ConfigurationManager.AppSettings.AllKeys.Contains("DatabaseType"))
					{
						frmNewLogin2.DataBaseType = Conversions.ToInteger(ConfigurationManager.AppSettings["DatabaseType"]);
					}
					frmNewLogin2.Refresh();
					e.Cancel = false;
					return;
				}
				_RfConfig = true;
				if (!ConfigurationManager.AppSettings.AllKeys.Contains("ShowConnectionSettingsOnFailure"))
				{
					return;
				}
				string text = ConfigurationManager.AppSettings["ShowConnectionSettingsOnFailure"];
				if (text.ToString().Equals("false", StringComparison.InvariantCultureIgnoreCase) || Operators.CompareString(text, "0", TextCompare: false) == 0)
				{
					return;
				}
				frmSettings frmSettings2 = new frmSettings();
				frmSettings2.txtConnectionString.Text = m_OriginalConnectionString;
				frmSettings2.cboDatabaseType.SelectedIndex = frmNewLogin2.DataBaseType;
				if (frmSettings2.cboDatabaseType.SelectedIndex <= 0)
				{
					frmSettings2.cboDatabaseType.SelectedIndex = 1;
				}
				string[] array = null;
				if (Operators.CompareString(e.ConnectionString, string.Empty, TextCompare: false) != 0)
				{
					array = Strings.Split(e.ConnectionString, ";");
				}
				else if (Operators.CompareString(m_OriginalConnectionString, string.Empty, TextCompare: false) != 0)
				{
					array = Strings.Split(m_OriginalConnectionString, ";");
				}
				if (array != null)
				{
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						try
						{
							if (array[i].ToLower().StartsWith("Initial Catalog".ToLower()))
							{
								frmSettings2.txtDatabase.Text = Strings.Split(array[i], "=")[1].Trim();
							}
							else if (array[i].ToLower().StartsWith("User Id".ToLower()))
							{
								frmSettings2.txtUserName.Text = Strings.Split(array[i], "=")[1].Trim();
							}
							else if (array[i].ToLower().StartsWith("Password".ToLower()))
							{
								frmSettings2.txtPassword.Text = Strings.Split(array[i], "=")[1].Trim();
							}
							else if (array[i].ToLower().StartsWith("Data source".ToLower()))
							{
								frmSettings2.txtServer.Text = Strings.Split(array[i], "=")[1].Trim();
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
				try
				{
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Microsoft SQL Server\\Instance Names");
					if (registryKey != null)
					{
						frmSettings2.txtServer.Text = Dns.GetHostName();
						string[] subKeyNames = registryKey.GetSubKeyNames();
						foreach (string name in subKeyNames)
						{
							RegistryKey registryKey2 = registryKey.OpenSubKey(name);
							string[] valueNames = registryKey2.GetValueNames();
							int num2 = 0;
							if (num2 < valueNames.Length)
							{
								string text2 = valueNames[num2];
								TextBox txtServer;
								(txtServer = frmSettings2.txtServer).Text = txtServer.Text + "\\" + text2;
							}
						}
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				if (Operators.CompareString(frmSettings2.txtDatabase.Text, string.Empty, TextCompare: false) == 0)
				{
					frmSettings2.txtDatabase.Text = "lvision";
				}
				if (Operators.CompareString(frmSettings2.txtServer.Text, string.Empty, TextCompare: false) == 0)
				{
					frmSettings2.txtServer.Text = "localhost";
				}
				if (frmSettings2.ShowDialog() == DialogResult.OK)
				{
					frmNewLogin2.ConnectionString = frmSettings2.txtConnectionString.Text;
					m_OriginalConnectionString = frmSettings2.txtConnectionString.Text;
					frmNewLogin2.DataBaseType = frmSettings2.cboDatabaseType.SelectedIndex;
					if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision"))
					{
						Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision");
					}
					string text3 = m_ConfigurationFile;
					ConfigXmlDocument configXmlDocument = new ConfigXmlDocument();
					if (!File.Exists(text3))
					{
						try
						{
							if (File.Exists(Application.StartupPath + "\\Default.config"))
							{
								File.Copy(Application.StartupPath + "\\Default.config", text3);
							}
							else
							{
								StreamWriter streamWriter = new StreamWriter(text3);
								streamWriter.WriteLine("<configuration>");
								streamWriter.WriteLine(" <appSettings>");
								streamWriter.WriteLine(" <add key=\"ConnectionString\" value=\"\" />");
								streamWriter.WriteLine(" <add key=\"DatabaseType\" value=\"\" />");
								streamWriter.WriteLine(" </appSettings>");
								streamWriter.WriteLine("</configuration>");
								streamWriter.Close();
							}
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							text3 = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config";
							if (File.Exists(Application.StartupPath + "\\Default.config"))
							{
								File.Copy(Application.StartupPath + "\\Default.config", text3);
							}
							else
							{
								StreamWriter streamWriter = new StreamWriter(text3);
								streamWriter.WriteLine("<configuration>");
								streamWriter.WriteLine(" <appSettings>");
								streamWriter.WriteLine(" <add key=\"ConnectionString\" value=\"\" />");
								streamWriter.WriteLine(" <add key=\"DatabaseType\" value=\"\" />");
								streamWriter.WriteLine(" </appSettings>");
								streamWriter.WriteLine("</configuration>");
								streamWriter.Close();
							}
							ProjectData.ClearProjectError();
						}
					}
					configXmlDocument.Load(text3);
					for (XmlNode xmlNode = configXmlDocument.SelectSingleNode("/configuration/appSettings/add"); xmlNode != null; xmlNode = xmlNode.NextSibling)
					{
						if (xmlNode.Attributes != null && xmlNode.Attributes["key"] != null && xmlNode.Attributes["key"].Value != null)
						{
							string left = xmlNode.Attributes["key"].Value.ToLower();
							if (Operators.CompareString(left, "ConnectionString".ToLower(), TextCompare: false) == 0)
							{
								xmlNode.Attributes["value"].Value = frmNewLogin2.ConnectionString;
							}
							else if (Operators.CompareString(left, "DatabaseType".ToLower(), TextCompare: false) == 0)
							{
								xmlNode.Attributes["value"].Value = Conversions.ToString(frmNewLogin2.DataBaseType);
							}
						}
					}
					try
					{
						configXmlDocument.Save(text3);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						text3 = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\LVMain.exe.config";
						configXmlDocument.Save(text3);
						ProjectData.ClearProjectError();
					}
					frmNewLogin2.Refresh();
					e.Cancel = false;
				}
				else
				{
					e.ExitApplication = true;
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception pex = ex9;
				CException.Message(pex);
				ProjectData.ClearProjectError();
			}
		}
	}

	private static void LogisticSiteChanged_frmLogin(object sender, EventArgs e)
	{
	}

	private static void UploadData(LVBasicForm frm)
	{
		WsMessages wsMessages = new WsMessages();
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\\\messages_" + Conversions.ToString(frm.LanguageID) + ".xml";
		Splasher.Status = "Loading language messages...";
		if (File.Exists(text))
		{
			try
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(text, XmlReadMode.ReadSchema);
				object objectValue = RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Compute("MAX(ID)", ""));
				if (objectValue != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) && !wsMessages.CheckForNewMessages(Conversions.ToString(objectValue), frm))
				{
					frm.Parameters.Add("Message File", text);
					Splasher.Status = "";
					return;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
		DataSet resourceString = wsMessages.GetResourceString("all", frm);
		if (resourceString != null && resourceString.Tables.Count > 0 && resourceString.Tables[0].Rows.Count > 0)
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			resourceString.WriteXml(text, XmlWriteMode.WriteSchema);
			frm.Parameters.Add("Message File", text);
		}
		Splasher.Status = "";
	}

	private static bool CheckDemo()
	{
		return true;
	}

	private static int GetLastError(bool IgnoreUsual = true)
	{
		int result = Marshal.GetLastWin32Error();
		if (IgnoreUsual)
		{
			int lastError = GetLastError();
			if ((uint)(lastError - 126) <= 1u)
			{
				result = 0;
			}
		}
		return result;
	}

	private static bool CheckLastError()
	{
		if (GetLastError() == 0)
		{
			return false;
		}
		return true;
	}

	private static bool RFCommConnect(frmMainBase frm)
	{
		bool flag = false;
		RFCommDisConnect();
		m_MainForm = frm;
		string text = default;
		string text2 = default;
		if (Operators.CompareString(m_serverName, string.Empty, TextCompare: false) == 0)
		{
			if (Splasher.SplasherForm != null)
			{
				Splasher.Visible = false;
			}
			try
			{
				int maxUsers = default;
				string sCompany = default;
				DateTime sExpireDate = default;
				int daysLeft = default;
				string sModules = default;
				WsDepositors wsDepositors;
				while (true)
				{
					try
					{
						frmLicense frmLicense2 = new frmLicense();
						frmLicense2.txtRFServer.Visible = true;
						frmLicense2.lblRFServer.Visible = true;
						frmLicense2.txtActivation.Text = Security.MakeDisplayActivationKeyString(frm, m_LicCompany, null);
						if (Operators.CompareString(m_LicKey, string.Empty, TextCompare: false) != 0 && m_LicKey.Length == 32)
						{
							frmLicense2.txtKey1.Text = m_LicKey.Substring(0, 4);
							frmLicense2.txtKey2.Text = m_LicKey.Substring(4, 4);
							frmLicense2.txtKey3.Text = m_LicKey.Substring(8, 4);
							frmLicense2.txtKey4.Text = m_LicKey.Substring(12, 4);
							frmLicense2.txtKey5.Text = m_LicKey.Substring(16, 4);
							frmLicense2.txtKey6.Text = m_LicKey.Substring(20, 4);
							frmLicense2.txtKey7.Text = m_LicKey.Substring(24, 4);
							frmLicense2.txtKey8.Text = m_LicKey.Substring(28, 4);
							frmLicense2.GroupBox1.Visible = true;
							frmLicense2.GroupBoxWebKey.Visible = false;
						}
						else
						{
							frmLicense2.GroupBox1.Visible = false;
							frmLicense2.GroupBoxWebKey.Visible = true;
							frmLicense2.TextBoxWebKey.Text = m_LicKey;
						}
						while (true)
						{
							switch (frmLicense2.ShowDialog())
							{
							case DialogResult.OK:
								text = ((Operators.CompareString(frmLicense2.TextBoxWebKey.Text, string.Empty, TextCompare: false) == 0) ? (frmLicense2.txtKey1.Text + frmLicense2.txtKey2.Text + frmLicense2.txtKey3.Text + frmLicense2.txtKey4.Text + frmLicense2.txtKey5.Text + frmLicense2.txtKey6.Text + frmLicense2.txtKey7.Text + frmLicense2.txtKey8.Text) : frmLicense2.TextBoxWebKey.Text);
								break;
							case DialogResult.Yes:
								goto IL_02b2;
							default:
								text = string.Empty;
								break;
							}
							break;
							IL_02b2:
							LogUsers logUsers = new LogUsers();
							logUsers.XX(frm, frmLicense2.txtActivation.Text, m_LicKey);
						}
						m_serverName = frmLicense2.txtRFServer.Text;
						if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || text.Length >= 255 || (Operators.CompareString(m_LicKey, string.Empty, TextCompare: false) != 0 && Operators.CompareString(m_LicKey, text, TextCompare: false) == 0))
						{
							break;
						}
						text2 = CLicense.DecryptActivationKey(Security.GetUserDefaultLinks(frm));
						bool bIsPartner = false;
						bool flag2 = Security.ValidateKey(frm, text, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, text2, ref sModules, null, ref bIsPartner);
						if (flag2 && bIsPartner)
						{
							m_LicKey = text;
							m_LicMaxUsers = maxUsers;
							m_LicCompany = sCompany;
							m_LicExpireDate = sExpireDate;
							m_LicDaysLeft = daysLeft;
							m_LicModules = sModules;
						}
						else if (flag2)
						{
							if (Operators.CompareString(m_LicCompany, string.Empty, TextCompare: false) == 0 || Operators.CompareString(sCompany, string.Empty, TextCompare: false) == 0 || Operators.CompareString(m_LicCompany, sCompany, TextCompare: false) != 0)
							{
							}
							wsDepositors = new WsDepositors();
							if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
							{
								Security.Reset(text, Security.GetUserDefaultLinks(frm), frm);
							}
							else
							{
								Security.Reset(text, null, frm);
							}
							flag = true;
							m_LicKey = text;
							m_LicMaxUsers = maxUsers;
							m_LicCompany = sCompany;
							m_LicExpireDate = sExpireDate;
							m_LicDaysLeft = daysLeft;
							m_LicModules = sModules;
						}
					}
					catch (SecurityExceptions.ExpiredKeyException ex)
					{
						ProjectData.SetProjectError(ex);
						SecurityExceptions.ExpiredKeyException ex2 = ex;
						string text3 = frm.GetFormMessage("MSG_LicenseExpiredError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "Licence Key has Expired";
						}
						MessageBox.Show(text3, frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.LicenceViolationException ex3)
					{
						ProjectData.SetProjectError(ex3);
						SecurityExceptions.LicenceViolationException ex4 = ex3;
						MessageBox.Show(frm.GetFormMessage("MSG_MaxUsersConnected"), frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.InvalidKeyException ex5)
					{
						ProjectData.SetProjectError(ex5);
						SecurityExceptions.InvalidKeyException ex6 = ex5;
						string text3 = frm.GetFormMessage("MSG_InvalidKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "The license key is invalid. Please enter a valid license key.";
						}
						MessageBox.Show(text3, frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (SecurityExceptions.MissingKeyException ex7)
					{
						ProjectData.SetProjectError(ex7);
						SecurityExceptions.MissingKeyException ex8 = ex7;
						string text3 = frm.GetFormMessage("MSG_NoLicenseKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "No license key found. Please enter a license key.";
						}
						MessageBox.Show(text3, frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						string text3 = frm.GetFormMessage("MSG_InvalidKeyError");
						if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
						{
							text3 = "The license key is invalid. Please enter a valid license key.";
						}
						MessageBox.Show(text3, frm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						ProjectData.ClearProjectError();
						continue;
					}
					break;
				}
				if (m_LicMaxUsers == 0 && Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					return true;
				}
				if (Operators.CompareString(m_serverName, string.Empty, TextCompare: false) == 0)
				{
					return false;
				}
				wsDepositors = new WsDepositors();
				wsDepositors.ExportExecuteSQL("update LV_SystemParameters set sys_RFServerName = '" + m_serverName.Replace("'", "''") + "'", frm);
				frm.Parameters.Remove("sys_RFServerName");
				frm.Parameters.Add("sys_RFServerName", m_serverName);
			}
			finally
			{
				if (Splasher.SplasherForm != null)
				{
					Splasher.Visible = true;
				}
			}
		}
		m_Remote = new RealTimeRefresh(m_serverPort);
		m_Remote.EnableEvents = false;
		m_Remote.Program = "LVMain";
		m_Remote.UserName = frm.UserName;
		m_Remote.Maxusers = m_LicMaxUsers;
		m_Remote.ClientName = frm.HostName;
		m_Remote.ClientIP = frm.HostIP;
		m_Remote.RfServerName = m_serverName;
		try
		{
			WsDepositors wsDepositors2 = new WsDepositors();
			RealTimeRefresh remote;
			string databasename = (remote = m_Remote).DBName;
			RealTimeRefresh remote2;
			string servername = (remote2 = m_Remote).DBServer;
			wsDepositors2.GetDBInfo(frm, ref databasename, ref servername);
			remote2.DBServer = servername;
			remote.DBName = databasename;
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			ProjectData.ClearProjectError();
		}
		try
		{
			m_Remote.RFCommStopped += RFCommStopped;
			m_Remote.RFCommInvalid += RFCommInvalid;
			m_Remote.ServerInfo += RFCommServerInfo;
			m_Remote.Alert += RFCommAlert;
			m_Remote.Open(frm, m_serverName);
		}
		catch (Exception ex13)
		{
			ProjectData.SetProjectError(ex13);
			Exception ex14 = ex13;
			m_Remote.RFCommStopped -= RFCommStopped;
			m_Remote.RFCommInvalid -= RFCommInvalid;
			m_Remote.ServerInfo -= RFCommServerInfo;
			m_Remote.Alert -= RFCommAlert;
			throw;
		}
		try
		{
			if (flag)
			{
				if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
				{
					m_Remote.ChangeLicense(text, CLicense.CryptActivationKey(text2).Replace("'", "''"));
				}
				else
				{
					m_Remote.ChangeLicense(text, "");
				}
			}
		}
		catch (Exception ex15)
		{
			ProjectData.SetProjectError(ex15);
			Exception ex16 = ex15;
			ProjectData.ClearProjectError();
		}
		return true;
	}

	public static void RFCommInvalid(object sender, EventArgs e)
	{
		RFCommDisConnect();
		if (Operators.CompareString(m_serverName, string.Empty, TextCompare: false) != 0 && m_MainForm != null)
		{
			if (Operators.CompareString(m_serverName, string.Empty, TextCompare: false) != 0 && m_MainForm != null)
			{
				string formMessage = m_MainForm.GetFormMessage("MSG_RFInvalidVersion");
				MessageBox.Show(text: (Operators.CompareString(formMessage, string.Empty, TextCompare: false) != 0) ? string.Format(formMessage, m_serverName, 2) : string.Format("The RF Communication Server on {0} is not supported.", m_serverName, 2), owner: m_MainForm, caption: m_MainForm.Text, buttons: MessageBoxButtons.OK, icon: MessageBoxIcon.Hand);
			}
			Application.Exit();
		}
	}

	public static void RFCommStopped(object sender, EventArgs e)
	{
		RFCommDisConnect();
		if (Operators.CompareString(m_serverName, string.Empty, TextCompare: false) != 0 && m_MainForm != null)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				if (m_FromClosed)
				{
					return;
				}
				int millisecondsTimeout = 5000;
				try
				{
					if (RFCommConnect(m_MainForm))
					{
						if (m_Remote != null)
						{
							m_MainForm.Remote = m_Remote;
							RfWorkstation_3 myWorkstationInfo_ = m_Remote.GetMyWorkstationInfo_3();
							if (myWorkstationInfo_ != null)
							{
								myWorkstationInfo_.LogonDate = Conversions.ToString(DateAndTime.Now);
								myWorkstationInfo_.LogisticSiteID = m_MainForm.LogisticSiteID;
								myWorkstationInfo_.LogisticUnitID = m_MainForm.LogisticUnitID;
								myWorkstationInfo_.Username = m_MainForm.UserName;
								myWorkstationInfo_.LanguageID = m_MainForm.LanguageID;
								myWorkstationInfo_.RightToLeft = m_MainForm.RightToLeft != RightToLeft.No;
								myWorkstationInfo_.BuildDate = BuildInfoNew.BuildDate;
								myWorkstationInfo_.BuildVersion = BuildInfoNew.BuildVersion;
								myWorkstationInfo_.ConnectionString = m_MainForm.ConnectionString;
								try
								{
									myWorkstationInfo_.ClientIP = m_MainForm.HostIP;
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ProjectData.ClearProjectError();
								}
								m_Remote.SetMyWorkstationInfo_3(myWorkstationInfo_);
								m_MainForm.RemoteEnabled = false;
							}
							else
							{
								m_MainForm.RemoteEnabled = false;
							}
						}
						else
						{
							m_MainForm.RemoteEnabled = false;
						}
						if (num > 3 && !m_FromClosed)
						{
							MessageBox.Show(m_MainForm, text, m_MainForm.Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						return;
					}
				}
				catch (SocketException ex3)
				{
					ProjectData.SetProjectError(ex3);
					SocketException ex4 = ex3;
					if (ex4.ErrorCode != 10061)
					{
						ProjectData.ClearProjectError();
						break;
					}
					ProjectData.ClearProjectError();
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					if (ex6.Message.IndexOf("connection timed out") >= 0)
					{
						millisecondsTimeout = 1;
					}
					ProjectData.ClearProjectError();
				}
				if (num == 24)
				{
					break;
				}
				Thread.Sleep(millisecondsTimeout);
				if (num == 3)
				{
					string formMessage = m_MainForm.GetFormMessage("MSG_RFStopped");
					formMessage = ((Operators.CompareString(formMessage, string.Empty, TextCompare: false) != 0) ? string.Format(formMessage, m_serverName, 2) : $"The RF Communication Server on {m_serverName} has stopped. The application will terminate in {2} minutes.");
					text = m_MainForm.GetFormMessage("MSG_RFConnectionReestablished");
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? string.Format(text, m_serverName) : $"Connection with the RF Communications Server on {m_serverName} has been re-established.");
					MessageBox.Show(m_MainForm, formMessage, m_MainForm.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				num = checked(num + 1);
			}
		}
		else
		{
			Thread.Sleep(120000);
		}
		Application.Exit();
	}

	public static void RFCommServerInfo(object sender, MethodArgsServerInfo e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private static void RFCommAlert(object sender, EventArgsAlert e)
	{
		if (e == null || e.Message == null)
		{
			return;
		}
		if (Operators.CompareString(e.Message, "@@#$%%^&***)!@#*KAS_781#$%", TextCompare: false) == 0)
		{
			try
			{
				string text = m_MainForm.GetFormMessage("MSG_MaxUsersConnected");
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					text = "Login failed: The maximum number of users allowed are already logged in.";
				}
				m_MainForm.GetType().InvokeMember("ShowErrorMessage", BindingFlags.InvokeMethod, null, m_MainForm, new object[1] { text });
				m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				try
				{
					m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (Operators.CompareString(e.Message, "@@#$%%^&***)!@#*UKLPAS_591#$%", TextCompare: false) == 0)
		{
			try
			{
				string text = m_MainForm.GetFormMessage("MSG_UserAlreadyLoggedIn");
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					text = "Login failed: The user is already logged in";
				}
				m_MainForm.GetType().InvokeMember("ShowErrorMessage", BindingFlags.InvokeMethod, null, m_MainForm, new object[1] { text });
				m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				return;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				try
				{
					m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (Operators.CompareString(e.Message, string.Empty, TextCompare: false) != 0 && e.Message.StartsWith("KILL(0aN_9)_=!@$$FSUOFCOESSS@#$%%^&***)!@#*KAS_781#$%"))
		{
			m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
			return;
		}
		if (Operators.CompareString(e.Message, string.Empty, TextCompare: false) != 0 && e.Message.StartsWith("KN_9)_=!@$$FSUOFCOESSS@#$%%^&***)!@#*KAS_781#$%"))
		{
			m_MainForm.IsLicValid = true;
			return;
		}
		if (Operators.CompareString(e.Message, string.Empty, TextCompare: false) != 0 && e.Message.StartsWith("KN_9)_=!@$$FOFO@@#$%%^&***)!@#*KAS_781#$%"))
		{
			m_MainForm.IsLicValid = Security.SetInvalidKey(m_MainForm);
			return;
		}
		if (Operators.CompareString(e.Message, string.Empty, TextCompare: false) != 0 && e.Message.StartsWith("KN_9)_=!@$$ASR&*N@#$%%^&***)!@#*KAS_781#$%"))
		{
			try
			{
				string text = m_MainForm.GetFormMessage("MSG_LicenseExpiredError");
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					text = "Licence Key has Expired";
				}
				m_MainForm.GetType().InvokeMember("ShowErrorMessage", BindingFlags.InvokeMethod, null, m_MainForm, new object[1] { text });
				return;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
				return;
			}
		}
		if (Operators.CompareString(e.Message, string.Empty, TextCompare: false) != 0 && e.Message.StartsWith(")_=!@$$FOFO@@#$%%^&***)!@#*KAS_781#$%"))
		{
			try
			{
				string text = m_MainForm.GetFormMessage("MSG_LicenseExpiredError");
				if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					text = "Licence Key has Expired";
				}
				m_MainForm.GetType().InvokeMember("ShowErrorMessage", BindingFlags.InvokeMethod, null, m_MainForm, new object[1] { text });
				object objectValue = RuntimeHelpers.GetObjectValue(m_MainForm.GetType().InvokeMember("ShowLicenceFrom", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]));
				if (objectValue == null || !Conversions.ToBoolean(objectValue))
				{
					m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				}
				else
				{
					Thread.Sleep(10000);
					if (!m_FromClosed && Operators.CompareString(m_LicCompany, "0959", TextCompare: false) != 0)
					{
						if (m_Remote != null)
						{
							object userDefaultLinks = Security.GetUserDefaultLinks(m_MainForm);
							if (Operators.ConditionalCompareObjectNotEqual(userDefaultLinks, string.Empty, TextCompare: false))
							{
								m_Remote.ValidateLicense(m_LicKey, Conversions.ToString(NewLateBinding.LateGet(userDefaultLinks, null, "Replace", new object[2] { "'", "''" }, null, null, null)));
							}
							else
							{
								m_Remote.ValidateLicense(m_LicKey, "");
							}
						}
						else
						{
							m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
						}
					}
				}
				return;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				try
				{
					m_MainForm.GetType().InvokeMember("CloseLV", BindingFlags.InvokeMethod, null, m_MainForm, new object[0]);
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
				return;
			}
		}
		try
		{
			m_MainForm.GetType().InvokeMember("ShowErrorMessage", BindingFlags.InvokeMethod, null, m_MainForm, new object[1] { e.Message });
		}
		catch (Exception ex15)
		{
			ProjectData.SetProjectError(ex15);
			Exception ex16 = ex15;
			ProjectData.ClearProjectError();
		}
	}

	private static void RFCommDisConnect(bool bClose = true)
	{
		if (m_Remote != null)
		{
			m_Remote.RFCommStopped -= RFCommStopped;
			m_Remote.RFCommInvalid -= RFCommInvalid;
			m_Remote.ServerInfo -= RFCommServerInfo;
			m_Remote.Alert -= RFCommAlert;
			m_Remote.Close();
			m_Remote = null;
			if (m_MainForm != null)
			{
				m_MainForm.Remote = null;
			}
		}
	}

	private static void frmMain_Closed(object sender, EventArgs e)
	{
		if (frmMainBase.NewMainForm == null)
		{
			m_FromClosed = true;
		}
	}

	public static void GetApplicationMenu(LVBasicForm frm, string prefix, string custommenufile, ref string strMainMenuPath, ref string strCustomMenuPath)
	{
		strMainMenuPath = string.Empty;
		strCustomMenuPath = string.Empty;
		string text = "menu-" + prefix + ".xml";
		string text2 = ((Operators.CompareString(custommenufile, string.Empty, TextCompare: false) != 0) ? custommenufile : ("custom-" + prefix + ".xml"));
		WsUsers wsUsers = new WsUsers();
		DataSet userByID = wsUsers.GetUserByID(frm.UserID, frm);
		if (userByID != null && userByID.Tables.Count > 0 && userByID.Tables[0].Rows.Count > 0)
		{
			if (userByID.Tables[0].Columns.Contains("usr_Folder") && !userByID.Tables[0].Rows[0].IsNull("usr_Folder"))
			{
				string text3 = Conversions.ToString(userByID.Tables[0].Rows[0]["usr_Folder"]);
				if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
				{
					text3 = text3.Replace("$[APPPATH]", Application.StartupPath);
					if (Directory.Exists(text3))
					{
						if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(text3 + Conversions.ToString(Path.DirectorySeparatorChar) + text))
						{
							strMainMenuPath = text3 + Conversions.ToString(Path.DirectorySeparatorChar) + text;
						}
						if (Operators.CompareString(strCustomMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(text3 + Conversions.ToString(Path.DirectorySeparatorChar) + text2))
						{
							strCustomMenuPath = text3 + Conversions.ToString(Path.DirectorySeparatorChar) + text2;
						}
					}
				}
			}
			userByID.Dispose();
		}
		if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text))
		{
			strMainMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text;
		}
		if (Operators.CompareString(strCustomMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text2))
		{
			strCustomMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text2;
		}
		if (frm.Parameters["DataPath"] != null && Directory.Exists(Conversions.ToString(frm.Parameters["DataPath"])))
		{
			if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(frm.Parameters["DataPath"], "\\"), text))))
			{
				strMainMenuPath = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(frm.Parameters["DataPath"], "\\"), text));
			}
			if (Operators.CompareString(strCustomMenuPath, string.Empty, TextCompare: false) == 0 && File.Exists(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(frm.Parameters["DataPath"], "\\"), text2))))
			{
				strCustomMenuPath = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(frm.Parameters["DataPath"], "\\"), text2));
			}
		}
		if (Operators.CompareString(strMainMenuPath, string.Empty, TextCompare: false) == 0)
		{
			strMainMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text;
		}
		if (Operators.CompareString(strCustomMenuPath, string.Empty, TextCompare: false) == 0)
		{
			strCustomMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\" + text2;
		}
	}

	public static void CheckForTerminalServices()
	{
		if (m_IsTerminalServices)
		{
			TS tS = new TS();
			string username = default;
			string hostname = default;
			string ip = default;
			if (tS.IsTS(ref username, ref hostname, ref ip) && Operators.CompareString(hostname, string.Empty, TextCompare: false) != 0 && Operators.CompareString(m_ts_MachineName, string.Empty, TextCompare: false) != 0 && !hostname.Equals(m_ts_MachineName, StringComparison.InvariantCultureIgnoreCase))
			{
				throw new Exception("Invalid Terminal Service Host, please restart application");
			}
		}
	}
}
