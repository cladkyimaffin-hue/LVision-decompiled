using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ProcessResponse
{
	private RealTimeRefresh m_Parent;

	private readonly AutoResetEvent m_Event;

	public bool StopMonitor;

	public bool EnableEvents;

	public string RFServerName;

	public string ClientName;

	public string ClientIP;

	public string Program;

	public int MaxUsers;

	public string DBName;

	public string DBServer;

	public string UserName;

	public RfConfiguration.eClientType ClientType;

	private List<string> _invalidHosts;

	public bool UseBinarySerializer { get; set; }

	public bool UsePackets { get; set; }

	public bool Verbose { get; set; }

	public ProcessResponse(RealTimeRefresh p, AutoResetEvent e)
	{
		StopMonitor = false;
		EnableEvents = true;
		Program = "WORKFORCE";
		MaxUsers = 0;
		ClientType = RfConfiguration.eClientType.PC;
		_invalidHosts = new List<string>();
		UseBinarySerializer = false;
		UsePackets = false;
		m_Parent = p;
		m_Event = e;
		StopMonitor = false;
	}

	private string GetIP(string sMachineName)
	{
		IPHostEntry iPHostEntry = null;
		string result;
		try
		{
			iPHostEntry = Dns.GetHostEntry(sMachineName);
			IPAddress[] addressList = iPHostEntry.AddressList;
			IPAddress[] array = addressList;
			int num = 0;
			while (true)
			{
				if (num < array.Length)
				{
					IPAddress iPAddress = array[num];
					if (!iPAddress.IsIPv6LinkLocal && !iPAddress.IsIPv6Multicast && !iPAddress.IsIPv6SiteLocal && !iPAddress.IsIPv6Teredo)
					{
						result = iPAddress.ToString();
						break;
					}
					num = checked(num + 1);
					continue;
				}
				result = addressList[0].ToString();
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (iPHostEntry == null)
			{
				_invalidHosts.Add(sMachineName);
				throw;
			}
			result = iPHostEntry.AddressList[0].ToString();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void LogError(string msg, Exception ex)
	{
		int num = 1;
		do
		{
			try
			{
				string path = ((num <= 1) ? Path.Combine(Path.GetDirectoryName(Mantis.LVision.Interfaces.Tools.StartupPath()), "CommunicationError.txt") : Path.Combine(Path.GetDirectoryName(Mantis.LVision.Interfaces.Tools.StartupPath()), $"CommunicationError{num:00}.txt"));
				if (ex != null)
				{
					File.WriteAllLines(path, new string[4]
					{
						DateTime.Now.ToString(),
						msg,
						ex.ToString(),
						""
					});
				}
				break;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			num = checked(num + 1);
		}
		while (num <= 100);
	}

	public virtual int ReceivePacket(byte[] buffer, int size, SocketFlags socketFlags, bool check)
	{
		byte[] array = new byte[1024];
		int num = m_Parent.Client.Client.Receive(array, array.Length, SocketFlags.Peek);
		checked
		{
			if (num >= 4)
			{
				byte[] array2 = new byte[4];
				Array.Copy(array, array2, 4);
				int num2 = BitConverter.ToInt32(array2, 0);
				num = m_Parent.Client.Client.Receive(array, 4, SocketFlags.None);
				if (num > 0)
				{
					if (size < num2)
					{
						return -9999;
					}
					int val = 8096;
					array = new byte[num2 - 1 + 1];
					num = m_Parent.Client.Client.Receive(array, Math.Min(val, num2), SocketFlags.None);
					Array.Copy(array, 0, buffer, 0, num);
					while (num < num2)
					{
						int num3 = m_Parent.Client.Client.Receive(array, Math.Min(val, num2 - num), SocketFlags.None);
						if (num3 > 0)
						{
							Array.Copy(array, 0, buffer, num, num3);
							num += num3;
						}
					}
				}
			}
			return num;
		}
	}

	public void Process()
	{
		if (m_Parent == null)
		{
			LogError("Invalid parameter (Parent)", null);
			return;
		}
		if (m_Parent.Client == null)
		{
			LogError("Invalid parameter (Client)", null);
			return;
		}
		m_Parent.Client.ReceiveBufferSize = 1000000;
		int receiveTimeout = m_Parent.Client.ReceiveTimeout;
		m_Parent.Client.ReceiveTimeout = 2000;
		checked
		{
			byte[] array;
			try
			{
				array = new byte[1001];
				int num = m_Parent.Client.Client.Receive(array, SocketFlags.Peek);
				if (num > 0)
				{
					array = (byte[])Utils.CopyArray(array, new byte[num - 1 + 1]);
					string text = Encoding.UTF8.GetString(array);
					if (text.StartsWith("<[{+}]"))
					{
						if (Verbose)
						{
							LogError($"Received {text}", null);
						}
						int num2 = text.IndexOf("[{+}]>");
						if (num2 > 0)
						{
							text = text.Substring("<[{+}]".Length, num2 - "<[{+}]>".Length + 1);
							string[] array2 = text.Split(';');
							if (array2.Length >= 3)
							{
								if (array2[0].Equals("true", StringComparison.InvariantCultureIgnoreCase))
								{
									UsePackets = true;
								}
								string text2 = array2[1];
								if (array2[2].Equals("true", StringComparison.InvariantCultureIgnoreCase))
								{
									UseBinarySerializer = true;
								}
							}
							array = new byte[num2 + "<[{+}]".Length - 1 + 1];
							num = m_Parent.Client.Client.Receive(array, array.Length, SocketFlags.None);
						}
					}
				}
				if (UsePackets)
				{
					string text3 = "<[{+}]true;0;false[{+}]>";
					byte[] bytes = Encoding.UTF8.GetBytes(text3);
					WriteNetwork(m_Parent.Client.Client, array, array.Length, UsePackets: false);
					if (Verbose)
					{
						LogError($"Sending ({array.Length} bytes): {text3}", null);
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				UseBinarySerializer = false;
				ProjectData.ClearProjectError();
			}
			finally
			{
				m_Parent.Client.ReceiveTimeout = receiveTimeout;
			}
			if (!UseBinarySerializer)
			{
			}
			try
			{
				RfConfiguration_3 rfConfiguration_ = new RfConfiguration_3();
				if (EnableEvents)
				{
					rfConfiguration_.EventLocationTransactionChanged = true;
					rfConfiguration_.EventLocationChanged = true;
					rfConfiguration_.EventAlert = true;
					rfConfiguration_.EventConnected = true;
					rfConfiguration_.EventDisconnected = true;
					rfConfiguration_.EventLocationChanged = true;
					rfConfiguration_.EventLogChanged = true;
					rfConfiguration_.EventRefresh = true;
				}
				else if (Operators.CompareString(Program, "LVSCHEDULER", TextCompare: false) == 0)
				{
					rfConfiguration_.EventTableChanged = true;
				}
				rfConfiguration_.ClientApplication = Program;
				rfConfiguration_.MaxUsers = MaxUsers.ToString();
				rfConfiguration_.DBName = DBName;
				rfConfiguration_.DBServer = DBServer;
				rfConfiguration_.UserName = UserName;
				if (Operators.CompareString(ClientName, string.Empty, TextCompare: false) == 0)
				{
					rfConfiguration_.ClientHostName = Dns.GetHostName();
					try
					{
						if (Operators.CompareString(ClientIP, string.Empty, TextCompare: false) != 0)
						{
							rfConfiguration_.ClientIPAddress = ClientIP;
						}
						else if (!_invalidHosts.Contains(rfConfiguration_.ClientHostName, StringComparer.InvariantCultureIgnoreCase))
						{
							rfConfiguration_.ClientIPAddress = GetIP(rfConfiguration_.ClientHostName);
						}
					}
					catch (Exception projectError)
					{
						ProjectData.SetProjectError(projectError);
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					rfConfiguration_.ClientHostName = ClientName;
					try
					{
						if (Operators.CompareString(ClientIP, string.Empty, TextCompare: false) != 0)
						{
							rfConfiguration_.ClientIPAddress = ClientIP;
						}
						else if (!_invalidHosts.Contains(rfConfiguration_.ClientHostName, StringComparer.InvariantCultureIgnoreCase))
						{
							rfConfiguration_.ClientIPAddress = GetIP(ClientName);
						}
						else
						{
							rfConfiguration_.ClientIPAddress = ClientName;
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						rfConfiguration_.ClientIPAddress = ClientName;
						ProjectData.ClearProjectError();
					}
				}
				rfConfiguration_.RFServerName = RFServerName;
				rfConfiguration_.ClientType = ClientType;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					bool useBinarySerializer = UseBinarySerializer;
					RealTimeRefresh.Serialize(memoryStream, rfConfiguration_, ref useBinarySerializer);
					UseBinarySerializer = useBinarySerializer;
					array = memoryStream.GetBuffer();
					memoryStream.Close();
					if (Verbose)
					{
						LogError($"Sending ({array.Length} bytes): {rfConfiguration_?.GetType()}", null);
					}
				}
				WriteNetwork(m_Parent.Client.Client, array, array.Length, UsePackets);
				MethodArgsInfos methodArgsInfos = new MethodArgsInfos();
				using MemoryStream memoryStream2 = new MemoryStream();
				bool useBinarySerializer = UseBinarySerializer;
				RealTimeRefresh.Serialize(memoryStream2, methodArgsInfos, ref useBinarySerializer);
				UseBinarySerializer = useBinarySerializer;
				if (Verbose)
				{
					LogError($"Sending ({memoryStream2.Length} bytes): {methodArgsInfos?.GetType()}", null);
				}
				WriteNetwork(m_Parent.Client.Client, memoryStream2.GetBuffer(), (int)memoryStream2.Length, UsePackets);
				memoryStream2.Close();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				LogError("Initial", ex6);
				ProjectData.ClearProjectError();
			}
			byte[] array3 = null;
			try
			{
				while (!StopMonitor)
				{
					bool flag = false;
					m_Parent.Client.ReceiveBufferSize = 1000000;
					array = new byte[m_Parent.Client.ReceiveBufferSize + 1];
					int num;
					if (UsePackets)
					{
						num = ReceivePacket(array, array.Length, SocketFlags.None, check: false);
						if (num == -9999)
						{
							continue;
						}
					}
					else if (array3 != null)
					{
						num = array3.Length;
						array = new byte[num - 1 + 1];
						Array.Clear(array, 0, array.Length);
						Array.Copy(array3, 0, array, 0, num);
						while (m_Parent.Client.Available > 0)
						{
							array3 = null;
							array3 = new byte[m_Parent.Client.ReceiveBufferSize + 1];
							int num3 = m_Parent.Client.Client.Receive(array3, m_Parent.Client.ReceiveBufferSize, SocketFlags.None);
							if (num3 > 0)
							{
								flag = true;
								array3 = (byte[])Utils.CopyArray(array3, new byte[num3 - 1 + 1]);
								array = (byte[])Utils.CopyArray(array, new byte[Microsoft.VisualBasic.Information.UBound(array) + num3 + 1]);
								Array.Copy(array3, 0, array, num, num3);
								num += num3;
							}
						}
						array3 = null;
					}
					else
					{
						num = m_Parent.Client.Client.Receive(array, m_Parent.Client.ReceiveBufferSize, SocketFlags.None);
						flag = true;
					}
					if (num <= 0)
					{
						try
						{
							m_Parent?.OnRFCommStopped(new EventArgs());
							break;
						}
						catch (Exception projectError2)
						{
							ProjectData.SetProjectError(projectError2);
							ProjectData.ClearProjectError();
							break;
						}
					}
					array = (byte[])Utils.CopyArray(array, new byte[num - 1 + 1]);
					try
					{
						object obj;
						using (MemoryStream memoryStream3 = new MemoryStream(array))
						{
							try
							{
								obj = null;
								bool useBinarySerializer = UseBinarySerializer;
								object obj2 = RealTimeRefresh.Deserialize(memoryStream3, ref useBinarySerializer);
								UseBinarySerializer = useBinarySerializer;
								obj = RuntimeHelpers.GetObjectValue(obj2);
								if (Verbose)
								{
									LogError($"Received ({array.Length} bytes): {obj?.GetType()}", null);
								}
								if (UseBinarySerializer)
								{
									try
									{
										string text4 = Encoding.UTF8.GetString(array);
										if (text4 != null)
										{
											string text5 = "</SOAP-ENV:Envelope>";
											int num4 = text4.IndexOf(text5);
											if (num4 >= 0)
											{
												string text6 = text4.Substring(0, num4 + text5.Length - 1);
												string text7 = text4.Substring(num4 + text5.Length);
												text7 = text7.Replace("\r\n", "");
												text7 = text7.Replace("\0", "");
												if (Operators.CompareString(text7, string.Empty, TextCompare: false) != 0)
												{
													int num5 = num - text6.Length;
													array3 = Encoding.UTF8.GetBytes(text7);
													array = Encoding.UTF8.GetBytes(text6);
												}
											}
										}
									}
									catch (Exception ex7)
									{
										ProjectData.SetProjectError(ex7);
										Exception ex8 = ex7;
										ProjectData.ClearProjectError();
									}
								}
								else
								{
									try
									{
										using MemoryStream memoryStream4 = new MemoryStream();
										object objectValue = RuntimeHelpers.GetObjectValue(obj);
										useBinarySerializer = UseBinarySerializer;
										RealTimeRefresh.Serialize(memoryStream4, objectValue, ref useBinarySerializer);
										UseBinarySerializer = useBinarySerializer;
										if (memoryStream4.GetBuffer().Length < num)
										{
											int num6 = num - memoryStream4.GetBuffer().Length;
											array3 = new byte[num6 - 1 + 1];
											Array.Copy(array, memoryStream4.GetBuffer().Length, array3, 0, num6);
											array = (byte[])Utils.CopyArray(array, new byte[memoryStream4.GetBuffer().Length - 1 + 1]);
										}
										memoryStream4.Close();
									}
									catch (Exception projectError3)
									{
										ProjectData.SetProjectError(projectError3);
										ProjectData.ClearProjectError();
									}
								}
							}
							catch (Exception ex9)
							{
								ProjectData.SetProjectError(ex9);
								Exception ex10 = ex9;
								LogError("Parsing reply", ex10);
								obj = new EventArgsRemoteError(ex10);
								if (flag)
								{
									array3 = new byte[num - 1 + 1];
									Array.Copy(array, 0, array3, 0, num);
								}
								else
								{
									array3 = null;
								}
								ProjectData.ClearProjectError();
							}
							memoryStream3.Close();
						}
						if ((Operators.CompareString(m_Parent.Program, "LVMain", TextCompare: false) != 0 || !(obj is Ping)) && !(obj is RemoteParameters))
						{
							processSend processSend2 = new processSend(RuntimeHelpers.GetObjectValue(obj), m_Parent, m_Event);
							Thread thread = new Thread(processSend2.Send)
							{
								Name = ClientName + ".ProcessResponse.Process"
							};
							thread.Start();
						}
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						LogError("Parsing reply 2", ex12);
						ProjectData.ClearProjectError();
					}
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				if (!StopMonitor)
				{
					LogError("Process(*)", ex14);
				}
				if (ex14 is SocketException { ErrorCode: not 10004 })
				{
					LogError("Process", ex14);
				}
				try
				{
					if (m_Parent != null && !StopMonitor)
					{
						m_Parent.OnRFCommStopped(new EventArgs());
					}
				}
				catch (Exception projectError4)
				{
					ProjectData.SetProjectError(projectError4);
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void WriteNetwork(Socket socket, byte[] buffer, int size, bool UsePackets)
	{
		bool flag = true;
		if (UsePackets)
		{
			byte[] array = (byte[])Utils.CopyArray(array, new byte[checked(size - 1 + 1)]);
			Array.Copy(buffer, array, size);
			array = WrapMessage(array, size);
			socket.Send(array, array.Length, SocketFlags.None);
		}
		else
		{
			socket.Send(buffer, size, SocketFlags.None);
		}
	}

	public static byte[] WrapMessage(byte[] message, int size)
	{
		byte[] bytes = BitConverter.GetBytes(size);
		byte[] array = new byte[checked(bytes.Length + (size - 1) + 1)];
		bytes.CopyTo(array, 0);
		Array.Copy(message, 0, array, bytes.Length, size);
		return array;
	}
}
