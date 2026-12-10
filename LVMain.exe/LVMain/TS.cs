using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class TS
{
	private enum WTS_CONNECTSTATE_CLASS
	{
		WTSActive,
		WTSConnected,
		WTSConnectQuery,
		WTSShadow,
		WTSDisconnected,
		WTSIdle,
		WTSListen,
		WTSReset,
		WTSDown,
		WTSInit
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct WTS_SESSION_INFO
	{
		public int SessionID;

		public string pWinStationName;

		public WTS_CONNECTSTATE_CLASS State;
	}

	internal struct strSessionsInfo
	{
		public int SessionID;

		public string StationName;

		public string ConnectionState;
	}

	private enum WTS_INFO_CLASS
	{
		WTSInitialProgram,
		WTSApplicationName,
		WTSWorkingDirectory,
		WTSOEMId,
		WTSSessionId,
		WTSUserName,
		WTSWinStationName,
		WTSDomainName,
		WTSConnectState,
		WTSClientBuildNumber,
		WTSClientName,
		WTSClientDirectory,
		WTSClientProductId,
		WTSClientHardwareId,
		WTSClientAddress,
		WTSClientDisplay,
		WTSClientProtocolType,
		WTSIdleTime,
		WTSLogonTime,
		WTSIncomingBytes,
		WTSOutgoingBytes,
		WTSIncomingFrames,
		WTSOutgoingFrames
	}

	private struct _WTS_CLIENT_ADDRESS
	{
		public int AddressFamily;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
		public byte[] Address;
	}

	internal struct WTS_CLIENT_INFO
	{
		public bool WTSStatus;

		public string WTSUserName;

		public string WTSStationName;

		public string WTSDomainName;

		public string WTSClientName;

		public int AddressFamily;

		public byte[] Address;
	}

	[DllImport("WtsApi32.dll", CharSet = CharSet.Ansi, EntryPoint = "WTSQuerySessionInformationW", ExactSpelling = true, SetLastError = true)]
	private static extern bool WTSQuerySessionInformation(IntPtr hServer, int SessionId, int WTSInfoClass, [MarshalAs(UnmanagedType.LPWStr)] ref string ppBuffer, ref int pCount);

	[DllImport("WtsApi32.dll", CharSet = CharSet.Ansi, EntryPoint = "WTSQuerySessionInformationW", ExactSpelling = true, SetLastError = true)]
	private static extern bool WTSQuerySessionInformation2(IntPtr hServer, int SessionId, int WTSInfoClass, ref IntPtr ppBuffer, ref int pCount);

	[DllImport("Kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int GetCurrentProcessId();

	[DllImport("Kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern bool ProcessIdToSessionId(int processID, ref int sessionID);

	[DllImport("Kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int WTSGetActiveConsoleSessionId();

	[DllImport("wtsapi32.dll", BestFitMapping = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	private static extern int WTSEnumerateSessions(IntPtr hServer, [MarshalAs(UnmanagedType.U4)] int Reserved, [MarshalAs(UnmanagedType.U4)] int Vesrion, ref IntPtr ppSessionInfo, [MarshalAs(UnmanagedType.U4)] ref int pCount);

	[DllImport("wtsapi32.dll")]
	private static extern void WTSFreeMemory(IntPtr pMemory);

	[DllImport("wtsapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr WTSOpenServer(string pServerName);

	[DllImport("wtsapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern void WTSCloseServer(IntPtr hServer);

	internal bool GetSessions(string ServerName, ref WTS_CLIENT_INFO ClientInfo)
	{
		IntPtr intPtr = IntPtr.Zero;
		checked
		{
			try
			{
				intPtr = WTSOpenServer(ServerName);
				if (intPtr == (IntPtr)1)
				{
					return false;
				}
				IntPtr ppSessionInfo = IntPtr.Zero;
				int pCount = 0;
				try
				{
					if (WTSEnumerateSessions(intPtr, 0, 1, ref ppSessionInfo, ref pCount) == 0)
					{
						throw new ApplicationException("No data returned");
					}
					WTS_SESSION_INFO[] array = new WTS_SESSION_INFO[pCount + 1];
					int num = pCount - 1;
					for (int i = 0; i <= num; i++)
					{
						IntPtr ptr = ((!Environment.Is64BitProcess) ? ((IntPtr)(ppSessionInfo.ToInt32() + i * Marshal.SizeOf(array[i]))) : ((IntPtr)(ppSessionInfo.ToInt64() + i * Marshal.SizeOf(array[i]))));
						WTS_SESSION_INFO[] array2 = array;
						int num2 = i;
						object obj = Marshal.PtrToStructure(ptr, typeof(WTS_SESSION_INFO));
						array2[num2] = ((obj != null) ? ((WTS_SESSION_INFO)obj) : default(WTS_SESSION_INFO));
					}
					WTSFreeMemory(ppSessionInfo);
					strSessionsInfo[] array3 = new strSessionsInfo[array.GetUpperBound(0) + 1];
					int upperBound = array3.GetUpperBound(0);
					for (int i = 0; i <= upperBound; i++)
					{
						array3[i].SessionID = array[i].SessionID;
						array3[i].StationName = array[i].pWinStationName;
						array3[i].ConnectionState = GetConnectionState(array[i].State);
					}
					array = new WTS_SESSION_INFO[0];
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception(ex2.Message + "\r\n" + Conversions.ToString(Marshal.GetLastWin32Error()));
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (intPtr != (IntPtr)1)
				{
					WTSCloseServer(intPtr);
				}
				throw new Exception(ex4.Message);
			}
			finally
			{
			}
			int currentProcessId = GetCurrentProcessId();
			int sessionID = 0;
			if (!ProcessIdToSessionId(currentProcessId, ref sessionID))
			{
			}
			string ppBuffer = "";
			bool flag = false;
			ClientInfo.WTSStationName = "";
			ClientInfo.WTSClientName = "";
			ClientInfo.Address[2] = 0;
			ClientInfo.Address[3] = 0;
			ClientInfo.Address[4] = 0;
			ClientInfo.Address[5] = 0;
			int pCount2 = default;
			if (WTSQuerySessionInformation(intPtr, sessionID, 5, ref ppBuffer, ref pCount2))
			{
				ClientInfo.WTSUserName = ppBuffer;
			}
			if (WTSQuerySessionInformation(intPtr, sessionID, 6, ref ppBuffer, ref pCount2))
			{
				ClientInfo.WTSStationName = ppBuffer;
			}
			if (WTSQuerySessionInformation(intPtr, sessionID, 7, ref ppBuffer, ref pCount2))
			{
				ClientInfo.WTSDomainName = ppBuffer;
			}
			if (Operators.CompareString(ClientInfo.WTSStationName, "Console", TextCompare: false) != 0)
			{
				if (WTSQuerySessionInformation(intPtr, sessionID, 10, ref ppBuffer, ref pCount2))
				{
					ClientInfo.WTSClientName = ppBuffer;
				}
				IntPtr ppBuffer2 = default;
				if (WTSQuerySessionInformation2(intPtr, sessionID, 14, ref ppBuffer2, ref pCount2))
				{
					object obj2 = Marshal.PtrToStructure(ppBuffer2, default(_WTS_CLIENT_ADDRESS).GetType());
					_WTS_CLIENT_ADDRESS wTS_CLIENT_ADDRESS = ((obj2 != null) ? ((_WTS_CLIENT_ADDRESS)obj2) : default(_WTS_CLIENT_ADDRESS));
					ClientInfo.Address[2] = wTS_CLIENT_ADDRESS.Address[2];
					ClientInfo.Address[3] = wTS_CLIENT_ADDRESS.Address[3];
					ClientInfo.Address[4] = wTS_CLIENT_ADDRESS.Address[4];
					ClientInfo.Address[5] = wTS_CLIENT_ADDRESS.Address[5];
				}
			}
			WTSCloseServer(intPtr);
			return true;
		}
	}

	private string GetConnectionState(WTS_CONNECTSTATE_CLASS State)
	{
		return State switch
		{
			WTS_CONNECTSTATE_CLASS.WTSActive => "Active", 
			WTS_CONNECTSTATE_CLASS.WTSConnected => "Connected", 
			WTS_CONNECTSTATE_CLASS.WTSConnectQuery => "Query", 
			WTS_CONNECTSTATE_CLASS.WTSDisconnected => "Disconnected", 
			WTS_CONNECTSTATE_CLASS.WTSDown => "Down", 
			WTS_CONNECTSTATE_CLASS.WTSIdle => "Idle", 
			WTS_CONNECTSTATE_CLASS.WTSInit => "Initializing.", 
			WTS_CONNECTSTATE_CLASS.WTSListen => "Listen", 
			WTS_CONNECTSTATE_CLASS.WTSReset => "reset", 
			WTS_CONNECTSTATE_CLASS.WTSShadow => "Shadowing", 
			_ => "Unknown connect state", 
		};
	}

	public bool IsTS(ref string username, ref string hostname, ref string ip)
	{
		WTS_CLIENT_INFO ClientInfo = new WTS_CLIENT_INFO
		{
			Address = new byte[21]
		};
		string serverName = "";
		if (GetSessions(serverName, ref ClientInfo) && Operators.CompareString(ClientInfo.WTSStationName, "Console", TextCompare: false) != 0)
		{
			username = ClientInfo.WTSUserName;
			hostname = ClientInfo.WTSClientName;
			ip = Conversions.ToString(ClientInfo.Address[2]) + "." + Conversions.ToString(ClientInfo.Address[3]) + "." + Conversions.ToString(ClientInfo.Address[4]) + "." + Conversions.ToString(ClientInfo.Address[5]);
			return true;
		}
		return false;
	}
}
