#define TRACE
using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class Splasher
{
	private delegate void SplashStatusChangedHandle(string NewStatusInfo);

	public delegate void SetVisibleCallback(bool value);

	private static Form m_SplashForm = null;

	private static ISplashForm m_SplashInterface = null;

	private static Thread m_SplashThread = null;

	private static string m_TempStatus = string.Empty;

	private static Type m_splashFormType = null;

	private static SplashStatusChangedHandle m_SplashStatusChangedHandle = InvSplashStatusChangedHandle;

	public static bool Disabled { get; set; } = false;

	public static bool TerminalServices { get; set; }

	public static Form SplasherForm => m_SplashForm;

	public static string Status
	{
		set
		{
			if (m_SplashInterface == null || m_SplashForm == null)
			{
				m_TempStatus = value;
				return;
			}
			try
			{
				m_SplashForm.Invoke(m_SplashStatusChangedHandle, value);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Trace.WriteLine(ex2.ToString());
				m_TempStatus = value;
				ProjectData.ClearProjectError();
			}
		}
	}

	public static bool Visible
	{
		get
		{
			if (Disabled)
			{
				return false;
			}
			return m_SplashForm.Visible;
		}
		set
		{
			if (Disabled)
			{
				return;
			}
			while (m_SplashForm == null)
			{
				Thread.Sleep(100);
			}
			if (m_SplashForm.InvokeRequired)
			{
				SetVisibleCallback method = [SpecialName] (bool visible) =>
				{
					m_SplashForm.Visible = visible;
				};
				m_SplashForm.Invoke(method, value);
			}
			else
			{
				m_SplashForm.Visible = value;
			}
		}
	}

	public static void Create(Type splashFormType)
	{
		if (!Disabled && m_SplashThread == null)
		{
			if ((object)splashFormType == null)
			{
				throw new Exception("splashFormType is null");
			}
			m_splashFormType = splashFormType;
			m_SplashThread = new Thread(Start);
			m_SplashThread.IsBackground = true;
			m_SplashThread.SetApartmentState(ApartmentState.MTA);
			m_SplashThread.Start();
		}
	}

	private static void Start()
	{
		if (!Disabled)
		{
			CreateInstance(m_splashFormType, TerminalServices);
			Application.Run(m_SplashForm);
		}
	}

	private static void InvSplashStatusChangedHandle(string NewStatusInfo)
	{
		if (m_SplashInterface != null)
		{
			m_SplashInterface.SetStatusInfo(NewStatusInfo);
		}
	}

	public static void Close()
	{
		if (!Disabled && m_SplashThread != null && m_SplashForm != null)
		{
			try
			{
				m_SplashForm.Invoke(new MethodInvoker(m_SplashForm.Close));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			m_SplashThread = null;
			m_SplashForm = null;
			m_splashFormType = null;
		}
	}

	private static void CreateInstance(Type FormType, bool isTerminalServices)
	{
		if (!Disabled)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(FormType.InvokeMember(null, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null));
			m_SplashForm = (Form)objectValue;
			m_SplashForm.Visible = false;
			m_SplashInterface = (ISplashForm)objectValue;
			m_SplashInterface.TerminalServices = isTerminalServices;
			if (m_SplashForm == null)
			{
				throw new Exception("Splash Screen must inherit from System.Windows.Forms.Form");
			}
			if (m_SplashInterface == null)
			{
				throw new Exception("must implement interface ISplashForm");
			}
			if (!string.IsNullOrEmpty(m_TempStatus))
			{
				m_SplashInterface.SetStatusInfo(m_TempStatus);
			}
		}
	}
}
