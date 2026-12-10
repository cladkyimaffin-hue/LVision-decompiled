using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class RealTimeRefresh : IDisposable
{
	public delegate void ServerInfoEventHandler(object sender, MethodArgsServerInfo e);

	public delegate void WorkstationInfoEventHandler(object sender, MethodArgsWorkstationsInfo e);

	public delegate void WorkstationInfo_2EventHandler(object sender, MethodArgsWorkstationsInfo_2 e);

	public delegate void WorkstationInfo_3EventHandler(object sender, MethodArgsWorkstationsInfo_3 e);

	private class SendInfo2
	{
		public TcpClient tcpClient;

		public object e;

		private bool _UseBinarySerializer;

		private bool UsePackets;

		public bool Verbose { get; set; }

		public SendInfo2(bool useBinarySerializer, bool UsePackets)
		{
			_UseBinarySerializer = useBinarySerializer;
			this.UsePackets = UsePackets;
		}

		public void SendCallback()
		{
			try
			{
				if (tcpClient == null)
				{
					return;
				}
				using MemoryStream memoryStream = new MemoryStream();
				Serialize(memoryStream, RuntimeHelpers.GetObjectValue(e), ref _UseBinarySerializer);
				if (Verbose)
				{
					ProcessResponse.LogError($"Sending ({memoryStream.Length} bytes): {e.GetType().Name}", null);
				}
				ProcessResponse.WriteNetwork(tcpClient.Client, memoryStream.GetBuffer(), checked((int)memoryStream.Length), UsePackets);
				memoryStream.Close();
			}
			catch (ThreadAbortException ex)
			{
				ProjectData.SetProjectError(ex);
				ThreadAbortException ex2 = ex;
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProcessResponse.LogError("SendCallback", ex4);
				ProjectData.ClearProjectError();
			}
		}
	}

	public delegate void RemoteFilesEventHandler(object sender, LVisionRemoteFiles e);

	public delegate void RemoteConfigEventHandler(object sender, LVisionRemoteConfig e);

	private ManualResetEvent m_GetInfo;

	private Exception m_Exception;

	private RfWorkstation_2 m_WorkstationInfo;

	private ManualResetEvent m_WorkstationInfo_Event;

	private OpenFileArgs m_OpenFileInfo;

	private ManualResetEvent m_OpenFile_Event;

	private LVisionRemoteFiles m_RemoteFilesInfo;

	private ManualResetEvent m_RemoteFiles_Event;

	private LVisionRemoteConfig m_RemoteConfigInfo;

	private ManualResetEvent m_RemoteConfig_Event;

	private RfWorkstation_2[] m_WorkstationsInfo;

	private RfWorkstation_3 m_WorkstationInfo_3;

	private ManualResetEvent m_WorkstationInfo_3_Event;

	private RfWorkstation_3[] m_WorkstationsInfo_3;

	private ManualResetEvent m_WorkstationsInfo_3_Event;

	private TcpClient m_tcpClient;

	private Thread m_Thread;

	private RfInfo[] m_Infos;

	private AutoResetEvent m_AutoEvent;

	private ProcessResponse m_Process;

	private readonly int m_RemoteTcpPort;

	public bool Details;

	private string m_ClientIP;

	private string m_ClientName;

	private string m_RemoteName;

	private string m_RfServerName;

	private RfConfiguration.eClientType m_ClientType;

	private bool m_EnableEvents;

	private string m_Program;

	private int m_MaxUsers;

	private string m_DBName;

	private string m_DBServer;

	private bool disposedValue;

	public string ClientIP
	{
		get
		{
			return m_ClientIP;
		}
		set
		{
			m_ClientIP = value;
		}
	}

	public string UserName { get; set; }

	public string ClientName
	{
		get
		{
			return m_ClientName;
		}
		set
		{
			m_ClientName = value;
		}
	}

	public string RemoteName
	{
		get
		{
			return m_RemoteName;
		}
		set
		{
			m_RemoteName = value;
		}
	}

	public string RfServerName
	{
		get
		{
			return m_RfServerName;
		}
		set
		{
			m_RfServerName = value;
		}
	}

	public RfConfiguration.eClientType ClientType
	{
		get
		{
			return m_ClientType;
		}
		set
		{
			m_ClientType = value;
		}
	}

	public TcpClient Client => m_tcpClient;

	public RfInfo[] Information
	{
		get
		{
			return m_Infos;
		}
		set
		{
			m_Infos = value;
		}
	}

	public bool EnableEvents
	{
		get
		{
			return m_EnableEvents;
		}
		set
		{
			m_EnableEvents = value;
		}
	}

	public string Program
	{
		get
		{
			return m_Program;
		}
		set
		{
			m_Program = value;
		}
	}

	public int Maxusers
	{
		get
		{
			return m_MaxUsers;
		}
		set
		{
			m_MaxUsers = value;
		}
	}

	public string DBName
	{
		get
		{
			return m_DBName;
		}
		set
		{
			m_DBName = value;
		}
	}

	public bool Verbose { get; set; }

	public string DBServer
	{
		get
		{
			return m_DBServer;
		}
		set
		{
			m_DBServer = value;
		}
	}

	public event LocationTransactionChangedEventHandler LocationTransactionChanged;

	public event LocationChangedEventHandler LocationChanged;

	public event LogChangedEventHandler LogChanged;

	public event TableChangedEventHandler TableChanged;

	public event ServerInfoEventHandler ServerInfo;

	public event WorkstationInfoEventHandler WorkstationInfo;

	public event WorkstationInfo_2EventHandler WorkstationInfo_2;

	public event WorkstationInfo_3EventHandler WorkstationInfo_3;

	public event RefreshEventHandler Refresh;

	public event AlertEventHandler Alert;

	public event DisconnectedEventHandler Disconnected;

	public event ConnectedEventHandler Connected;

	public event RFCommStoppedEventHandler RFCommStopped;

	public event RFCommInvalidEventHandler RFCommInvalid;

	public RealTimeRefresh()
	{
		m_RemoteTcpPort = 11001;
		Details = true;
		m_ClientType = RfConfiguration.eClientType.PC;
		m_EnableEvents = true;
		m_Program = "WORKFORCE";
		m_AutoEvent = new AutoResetEvent(initialState: false);
	}

	public RealTimeRefresh(int port)
	{
		m_RemoteTcpPort = 11001;
		Details = true;
		m_ClientType = RfConfiguration.eClientType.PC;
		m_EnableEvents = true;
		m_Program = "WORKFORCE";
		m_AutoEvent = new AutoResetEvent(initialState: false);
		if (port > 0)
		{
			m_RemoteTcpPort = port;
		}
	}

	public void OnRemoteError(object sender, EventArgsRemoteError e)
	{
		if (e != null && e.InnerException != null)
		{
			m_Exception = e.InnerException;
		}
		if (!(m_GetInfo?.SafeWaitHandle?.IsClosed) == true)
		{
			m_GetInfo?.Set();
		}
		if (!(m_WorkstationsInfo_3_Event?.SafeWaitHandle?.IsClosed) == true)
		{
			m_WorkstationsInfo_3_Event?.Set();
		}
		if (!(m_WorkstationInfo_Event?.SafeWaitHandle?.IsClosed) == true)
		{
			m_WorkstationInfo_Event?.Set();
		}
		if (!(m_WorkstationInfo_3_Event?.SafeWaitHandle?.IsClosed) == true)
		{
			m_WorkstationInfo_3_Event?.Set();
		}
		if (!(m_RemoteFiles_Event?.SafeWaitHandle?.IsClosed) == true)
		{
			m_RemoteFiles_Event?.Set();
		}
		if (!(m_RemoteConfig_Event?.SafeWaitHandle?.IsClosed) == true)
		{
			m_RemoteConfig_Event?.Set();
		}
	}

	public void OnRFCommStopped(EventArgs e)
	{
		RFCommStopped?.Invoke(this, e);
	}

	public void OnRFCommInvalid(EventArgs e)
	{
		RFCommInvalid?.Invoke(this, e);
	}

	public void OnLocationTransactionChanged(object sender, EventArgsLocationTransactionChanged e)
	{
		LocationTransactionChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnLocationChanged(object sender, EventArgsLocationChanged e)
	{
		LocationChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnServerInfo(object sender, MethodArgsServerInfo e)
	{
		ServerInfo?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnWorkstationInfo(object sender, MethodArgsWorkstationsInfo e)
	{
		WorkstationInfo?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnSetWorkstationInfo(object sender, MethodArgsSetWorkstationsInfo e)
	{
	}

	public void OnSetWorkstationInfo_3(object sender, MethodArgsSetWorkstationsInfo_3 e)
	{
	}

	public void OnGetWorkstationInfo(object sender, MethodArgsGetWorkstationsInfo e)
	{
		if (e.Info != null)
		{
			m_WorkstationInfo = e.Info;
		}
		m_WorkstationInfo_Event?.Set();
	}

	public void OnGetWorkstationInfo_3(object sender, MethodArgsGetWorkstationsInfo_3 e)
	{
		if (e.Info != null)
		{
			m_WorkstationInfo_3 = e.Info;
		}
		m_WorkstationInfo_3_Event?.Set();
	}

	public void OnWorkstationInfo_2(object sender, MethodArgsWorkstationsInfo_2 e)
	{
		if (e.Infos != null)
		{
			m_WorkstationsInfo = e.Infos;
		}
		m_GetInfo?.Set();
		WorkstationInfo_2?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnWorkstationInfo_3(object sender, MethodArgsWorkstationsInfo_3 e)
	{
		if (e.Infos != null)
		{
			m_WorkstationsInfo_3 = e.Infos;
		}
		m_WorkstationsInfo_3_Event?.Set();
		WorkstationInfo_3?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnLogChanged(object sender, EventArgsLogChanged e)
	{
		LogChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnTableChanged(object sender, EventArgsTableChanged e)
	{
		TableChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnRefresh(object sender, EventArgsRefresh e)
	{
		Refresh?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnAlert(object sender, EventArgsAlert e)
	{
		Alert?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnDisconnected(object sender, EventArgsDisconnected e)
	{
		Disconnected?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void OnConnected(object sender, EventArgsConnected e)
	{
		Connected?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	public void Send(object e, bool blocking)
	{
		m_Exception = null;
		try
		{
			if (blocking)
			{
				if (m_tcpClient != null)
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						object objectValue = RuntimeHelpers.GetObjectValue(e);
						ProcessResponse process;
						bool useBinarySerializer = (process = m_Process).UseBinarySerializer;
						Serialize(memoryStream, objectValue, ref useBinarySerializer);
						process.UseBinarySerializer = useBinarySerializer;
						ProcessResponse.WriteNetwork(m_tcpClient.Client, memoryStream.GetBuffer(), checked((int)memoryStream.Length), m_Process.UsePackets);
						memoryStream.Close();
						return;
					}
				}
			}
			else
			{
				SendInfo2 sendInfo = new SendInfo2(m_Process.UseBinarySerializer, m_Process.UsePackets);
				sendInfo.tcpClient = m_tcpClient;
				sendInfo.e = RuntimeHelpers.GetObjectValue(e);
				Thread thread = new Thread(sendInfo.SendCallback)
				{
					Name = ClientName + ".RealTimeRefresh.Send"
				};
				thread.Start();
			}
		}
		finally
		{
		}
	}

	public void Kill(int Id)
	{
		MethodArgsKill e = new MethodArgsKill
		{
			Id = Id
		};
		Send(e, blocking: false);
	}

	public void KillClient(string Identifier)
	{
		MethodArgsKill e = new MethodArgsKill
		{
			Identifier = Identifier,
			Id = -1
		};
		Send(e, blocking: false);
	}

	public string Screen(int Id)
	{
		MethodArgsScreen e = new MethodArgsScreen
		{
			Id = Id
		};
		Send(e, blocking: false);
		return string.Empty;
	}

	public RfInfo Info(int Id)
	{
		checked
		{
			if (m_Infos != null)
			{
				int num = m_Infos.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (m_Infos[i] != null && m_Infos[i].Id == Id)
					{
						return m_Infos[i];
					}
				}
			}
			return null;
		}
	}

	public RfInfo[] Infos()
	{
		MethodArgsInfos e = new MethodArgsInfos();
		Send(e, blocking: false);
		return m_Infos;
	}

	public void GetWorkstationInfo()
	{
		MethodArgsWorkstationsInfo e = new MethodArgsWorkstationsInfo();
		Send(e, blocking: false);
	}

	public void GetWorkstationInfo_2()
	{
		MethodArgsWorkstationsInfo_2 e = new MethodArgsWorkstationsInfo_2();
		Send(e, blocking: false);
	}

	public void GetWorkstationInfo_3()
	{
		MethodArgsWorkstationsInfo_3 e = new MethodArgsWorkstationsInfo_3();
		Send(e, blocking: false);
	}

	public RfWorkstation_2 GetMyWorkstationInfo()
	{
		m_WorkstationInfo_Event = new ManualResetEvent(initialState: false);
		MethodArgsGetWorkstationsInfo e = new MethodArgsGetWorkstationsInfo();
		Send(e, blocking: true);
		if (!m_WorkstationInfo_Event.WaitOne(10000, exitContext: true))
		{
		}
		m_WorkstationInfo_Event.Close();
		if (m_Exception != null)
		{
			throw new RemoteServerException($"RFComm on {RemoteName} version is incompatible", m_Exception);
		}
		return m_WorkstationInfo;
	}

	public RfWorkstation_3 GetMyWorkstationInfo_3()
	{
		m_WorkstationInfo_3_Event = new ManualResetEvent(initialState: false);
		MethodArgsGetWorkstationsInfo_3 e = new MethodArgsGetWorkstationsInfo_3();
		Send(e, blocking: true);
		if (!m_WorkstationInfo_3_Event.WaitOne(10000, exitContext: true))
		{
		}
		m_WorkstationInfo_3_Event.Close();
		if (m_Exception != null)
		{
			throw new RemoteServerException($"RFComm on {RemoteName} version is incompatible", m_Exception);
		}
		return m_WorkstationInfo_3;
	}

	public RfWorkstation_2[] GetAllWorkstationInfo()
	{
		m_GetInfo = new ManualResetEvent(initialState: false);
		MethodArgsWorkstationsInfo_2 e = new MethodArgsWorkstationsInfo_2();
		Send(e, blocking: true);
		if (!m_GetInfo.WaitOne(10000, exitContext: true))
		{
		}
		m_GetInfo.Close();
		if (m_Exception != null)
		{
			throw new RemoteServerException($"RFComm on {RemoteName} version is incompatible", m_Exception);
		}
		return m_WorkstationsInfo;
	}

	public RfWorkstation_3[] GetAllWorkstationInfo_3()
	{
		m_WorkstationsInfo_3_Event = new ManualResetEvent(initialState: false);
		MethodArgsWorkstationsInfo_3 e = new MethodArgsWorkstationsInfo_3();
		Send(e, blocking: true);
		if (!m_WorkstationsInfo_3_Event.WaitOne(15000, exitContext: true))
		{
		}
		m_WorkstationsInfo_3_Event.Close();
		if (m_Exception != null)
		{
			throw new RemoteServerException($"RFComm on {RemoteName} version is incompatible", m_Exception);
		}
		return m_WorkstationsInfo_3;
	}

	public void SetMyWorkstationInfo(RfWorkstation_2 info)
	{
		MethodArgsSetWorkstationsInfo e = new MethodArgsSetWorkstationsInfo
		{
			Info = info
		};
		Send(e, blocking: false);
	}

	public void SetMyWorkstationInfo_3(RfWorkstation_3 info)
	{
		MethodArgsSetWorkstationsInfo_3 e = new MethodArgsSetWorkstationsInfo_3
		{
			Info = info
		};
		Send(e, blocking: false);
	}

	public void GetServerInfo()
	{
		MethodArgsServerInfo e = new MethodArgsServerInfo();
		Send(e, blocking: false);
	}

	public void OnRemoteConfig(object sender, LVisionRemoteConfig e)
	{
		m_RemoteConfigInfo = e;
		m_RemoteConfig_Event?.Set();
	}

	public void OnRemoteFiles(object sender, LVisionRemoteFiles e)
	{
		m_RemoteFilesInfo = e;
		m_RemoteFiles_Event?.Set();
	}

	public void OnOpenFile(object sender, OpenFileArgs e)
	{
		m_OpenFileInfo = e;
		m_OpenFile_Event?.Set();
	}

	public void RemoteFiles(ref LVisionRemoteFiles data, int timeout, Action<LVisionRemoteFiles> onsuccess, Action<Exception> onfailed)
	{
		try
		{
			m_RemoteFilesInfo = null;
			m_RemoteFiles_Event = new ManualResetEvent(initialState: false);
			LVisionRemoteFiles e = data;
			Send(e, blocking: false);
			Task.Factory.StartNew([SpecialName] () =>
			{
				try
				{
					bool flag = m_RemoteFiles_Event.WaitOne(timeout, exitContext: true);
					m_RemoteFiles_Event.Close();
					if (!flag)
					{
						throw new TimeoutException();
					}
					onsuccess(m_RemoteFilesInfo);
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception obj2 = ex2;
					onfailed(obj2);
					ProjectData.ClearProjectError();
				}
			});
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception obj = ex;
			onfailed(obj);
			ProjectData.ClearProjectError();
		}
	}

	public void RemoteConfig(ref LVisionRemoteConfig data, Action<LVisionRemoteConfig> callback)
	{
		RemoteConfig(ref data, 20000, callback);
	}

	public void RemoteConfig(ref LVisionRemoteConfig data, int timeout, Action<LVisionRemoteConfig> callback)
	{
		m_RemoteConfigInfo = null;
		m_RemoteConfig_Event = new ManualResetEvent(initialState: false);
		LVisionRemoteConfig e = data;
		Send(e, blocking: false);
		Task.Factory.StartNew([SpecialName] () =>
		{
			try
			{
				bool flag = m_RemoteConfig_Event.WaitOne(timeout, exitContext: true);
				m_RemoteConfig_Event.Close();
				if (!flag)
				{
					callback(null);
				}
				else
				{
					callback(m_RemoteConfigInfo);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		});
	}

	public void OpenFile(string name, ref byte[] data)
	{
		m_OpenFileInfo = null;
		m_OpenFile_Event = new ManualResetEvent(initialState: false);
		OpenFileArgs e = new OpenFileArgs
		{
			name = name
		};
		Send(e, blocking: true);
		bool flag = m_OpenFile_Event.WaitOne(20000, exitContext: true);
		m_OpenFile_Event.Close();
		if (!flag)
		{
			throw new TimeoutException();
		}
		if (m_OpenFileInfo != null)
		{
			if (Operators.CompareString(m_OpenFileInfo.ErrorMessage, string.Empty, TextCompare: false) != 0)
			{
				throw new Exception(m_OpenFileInfo.ErrorMessage);
			}
			data = m_OpenFileInfo.Data;
		}
	}

	public void ChangeLicense(string key, string activation)
	{
		LicenseArgs e = new LicenseArgs
		{
			Identifier = string.Empty,
			Id = -1,
			Key = key,
			Activation = activation,
			DBName = DBName,
			DBServer = DBServer
		};
		Send(e, blocking: false);
	}

	public void ValidateLicense(string key, string activation)
	{
		ValidateLicenseArgs e = new ValidateLicenseArgs
		{
			Identifier = string.Empty,
			Id = -1,
			Key = key,
			Activation = activation,
			DBName = DBName,
			DBServer = DBServer
		};
		Send(e, blocking: false);
	}

	public void SendMessage(int Id, string msg, string from)
	{
		MethodArgsSendMessage e = new MethodArgsSendMessage
		{
			From = from,
			Id = Id,
			Message = msg
		};
		Send(e, blocking: false);
	}

	public void SendBroadcastMessage(string msg, string from)
	{
		MethodArgsSendBroadcast e = new MethodArgsSendBroadcast
		{
			From = from,
			Message = msg
		};
		Send(e, blocking: false);
	}

	public void TableChange(string tablename)
	{
		EventArgsTableChanged e = new EventArgsTableChanged
		{
			Table = tablename
		};
		Send(e, blocking: false);
	}

	public bool Open(ILVisionForm frm, string serverName)
	{
		return _Open(frm, serverName, m_RemoteTcpPort);
	}

	public bool Open(ILVisionForm frm, string serverName, int port)
	{
		return _Open(frm, serverName, port);
	}

	private bool _Open(ILVisionForm frm, string serverName, int port)
	{
		RemoteName = serverName;
		Close();
		m_tcpClient = new TcpClient();
		IAsyncResult asyncResult = m_tcpClient.BeginConnect(serverName, port, null, null);
		if (!asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(20.0)))
		{
			throw new Exception($"RF Communication Server {serverName} connection timed out");
		}
		m_tcpClient.EndConnect(asyncResult);
		TimeSpan timeout;
		if (ConfigurationManager.AppSettings.AllKeys.Contains("LicenseTimeout") && long.TryParse(ConfigurationManager.AppSettings["LicenseTimeout"], out var result))
		{
			timeout = TimeSpan.FromSeconds(result);
			m_tcpClient.SendTimeout = Convert.ToInt32(timeout.TotalMilliseconds);
		}
		else
		{
			timeout = TimeSpan.FromMilliseconds(30000.0);
			m_tcpClient.SendTimeout = 5000;
		}
		m_AutoEvent.Reset();
		m_Process = new ProcessResponse(this, m_AutoEvent)
		{
			ClientName = m_ClientName,
			ClientIP = m_ClientIP,
			RFServerName = m_RfServerName,
			ClientType = m_ClientType,
			Program = Program,
			MaxUsers = Maxusers,
			UserName = UserName,
			DBName = DBName,
			DBServer = DBServer,
			EnableEvents = EnableEvents,
			Verbose = Verbose
		};
		m_Thread = new Thread(m_Process.Process)
		{
			Name = ClientName + ".RealTimeRefresh.Open"
		};
		m_Thread.Start();
		if (!m_AutoEvent.WaitOne(timeout, exitContext: false))
		{
			throw new Exception($"RF Communication Server {serverName} invalid state");
		}
		return true;
	}

	public void Close()
	{
		try
		{
			if (m_Process != null)
			{
				m_Process.StopMonitor = true;
				m_Process = null;
			}
			if (m_tcpClient != null)
			{
				m_tcpClient.GetStream()?.Close();
				m_tcpClient.Close();
				m_tcpClient.Dispose();
				m_tcpClient = null;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static object Deserialize(MemoryStream stream, ref bool useBinarySerializer)
	{
		object result;
		if (useBinarySerializer)
		{
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(BinarySerializerVision.Deserialize(stream));
				result = objectValue;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				object objectValue2 = RuntimeHelpers.GetObjectValue(BinaryFormatterVision.Deserialize(stream));
				useBinarySerializer = false;
				result = objectValue2;
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			try
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(BinaryFormatterVision.Deserialize(stream));
				result = objectValue3;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				object objectValue4 = RuntimeHelpers.GetObjectValue(BinarySerializerVision.Deserialize(stream));
				useBinarySerializer = true;
				result = objectValue4;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public static void Serialize(Stream stream, object graph, ref bool useBinarySerializer)
	{
		if (useBinarySerializer)
		{
			try
			{
				BinarySerializerVision.Serialize(stream, RuntimeHelpers.GetObjectValue(graph));
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				useBinarySerializer = false;
				BinaryFormatterVision.Serialize(stream, RuntimeHelpers.GetObjectValue(graph));
				ProjectData.ClearProjectError();
				return;
			}
		}
		try
		{
			BinaryFormatterVision.Serialize(stream, RuntimeHelpers.GetObjectValue(graph));
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			BinarySerializerVision.Serialize(stream, RuntimeHelpers.GetObjectValue(graph));
			useBinarySerializer = true;
			ProjectData.ClearProjectError();
		}
	}

	private static byte[] MakeHeader(int size)
	{
		string text = "MANTIS";
		byte[] array = null;
		checked
		{
			byte[][] array2 = new byte[text.Length + 1][];
			int num = text.Length - 1;
			int i;
			for (i = 0; i <= num; i++)
			{
				array2[i] = BitConverter.GetBytes(Conversions.ToChar(text.Substring(i, 1)));
			}
			array2[i] = BitConverter.GetBytes(size);
			int num2 = array2.Length - 1;
			int num3 = default;
			for (i = 0; i <= num2; i++)
			{
				array = ((array != null) ? ((byte[])Utils.CopyArray(array, new byte[Microsoft.VisualBasic.Information.UBound(array) + array2[i].Length + 1])) : new byte[array2[i].Length - 1 + 1]);
				Array.Copy(array2[i], 0, array, num3, array2[i].Length);
				num3 += array2[i].Length;
			}
			return array;
		}
	}

	private static int ReadHeader(byte[] source)
	{
		string text = "MANTIS";
		if (source.Length < 16)
		{
			return 0;
		}
		string text2 = string.Empty;
		checked
		{
			int num = 2 * (text.Length - 1);
			int i;
			for (i = 0; i <= num; i += 2)
			{
				text2 += Conversions.ToString(BitConverter.ToChar(source, i));
			}
			if (Operators.CompareString(text2, "MANTIS", TextCompare: false) == 0)
			{
				return BitConverter.ToInt32(source, i);
			}
			return 0;
		}
	}

	public static List<List<T>> ChunkBy<T>(List<T> source, int chunkSize)
	{
		return (from x in source.Select([SpecialName] (T x, int i) => new VB_AnonymousType_0<int, T>(i, x))
			group x by (double)x.Index / (double)chunkSize into x
			select x.Select([SpecialName] (VB_AnonymousType_0<int, T> v) => v.Value).ToList()).ToList();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue && disposing)
		{
			try
			{
				if (m_tcpClient != null)
				{
					if (m_tcpClient.Client != null)
					{
						m_tcpClient.Client.Dispose();
					}
					m_tcpClient.Close();
					m_tcpClient = null;
				}
				if (m_WorkstationInfo_Event != null)
				{
					m_WorkstationInfo_Event.Dispose();
					m_WorkstationInfo_Event.Close();
					m_WorkstationInfo_Event = null;
				}
				if (m_RemoteFiles_Event != null)
				{
					m_RemoteFiles_Event.Dispose();
					m_RemoteFiles_Event.Close();
					m_RemoteFiles_Event = null;
				}
				if (m_RemoteConfig_Event != null)
				{
					m_RemoteConfig_Event.Dispose();
					m_RemoteConfig_Event.Close();
					m_RemoteConfig_Event = null;
				}
				if (m_OpenFile_Event != null)
				{
					m_OpenFile_Event.Dispose();
					m_OpenFile_Event.Close();
					m_OpenFile_Event = null;
				}
				if (m_AutoEvent != null)
				{
					m_AutoEvent.Dispose();
					m_AutoEvent = null;
				}
				m_Thread = null;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
