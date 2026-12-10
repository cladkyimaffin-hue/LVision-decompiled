using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

internal class processSend
{
	public object o;

	private RealTimeRefresh m_Parent;

	private AutoResetEvent m_Event;

	public processSend(object obj, RealTimeRefresh parent, AutoResetEvent eve)
	{
		o = RuntimeHelpers.GetObjectValue(obj);
		m_Parent = parent;
		m_Event = eve;
	}

	public void Send()
	{
		checked
		{
			try
			{
				if (o is EventArgsLocationChanged)
				{
					m_Parent.OnLocationChanged(this, (EventArgsLocationChanged)o);
				}
				else if (o is EventArgsRemoteError)
				{
					m_Parent.OnRemoteError(this, (EventArgsRemoteError)o);
				}
				else if (o is EventArgsLocationTransactionChanged)
				{
					m_Parent.OnLocationTransactionChanged(this, (EventArgsLocationTransactionChanged)o);
				}
				else
				{
					if (o is MethodArgsSendBroadcast)
					{
						return;
					}
					if (o is EventArgsAlert)
					{
						m_Parent.OnAlert(this, (EventArgsAlert)o);
					}
					else if (o is EventArgsConnected)
					{
						m_Parent.OnConnected(this, (EventArgsConnected)o);
					}
					else if (o is EventArgsDisconnected)
					{
						m_Parent.OnDisconnected(this, (EventArgsDisconnected)o);
					}
					else if (o is EventArgsLogChanged)
					{
						m_Parent.OnLogChanged(this, (EventArgsLogChanged)o);
					}
					else if (o is EventArgsTableChanged)
					{
						m_Parent.OnTableChanged(this, (EventArgsTableChanged)o);
					}
					else if (o is EventArgsRefresh)
					{
						if (m_Parent.Information != null)
						{
							bool flag = false;
							int num = m_Parent.Information.Length - 1;
							for (int i = 0; i <= num; i++)
							{
								if (((EventArgsRefresh)o).Infos.Id == m_Parent.Information[i].Id)
								{
									m_Parent.Information[i] = ((EventArgsRefresh)o).Infos;
									flag = true;
								}
							}
							if (!flag)
							{
								if (m_Parent.Information == null)
								{
									RealTimeRefresh parent;
									(parent = m_Parent).Information = (RfInfo[])Utils.CopyArray(parent.Information, new RfInfo[1]);
									m_Parent.Information[0] = ((EventArgsRefresh)o).Infos;
								}
								else
								{
									RealTimeRefresh parent;
									(parent = m_Parent).Information = (RfInfo[])Utils.CopyArray(parent.Information, new RfInfo[Microsoft.VisualBasic.Information.UBound(m_Parent.Information) + 1 + 1]);
									m_Parent.Information[Microsoft.VisualBasic.Information.UBound(m_Parent.Information)] = ((EventArgsRefresh)o).Infos;
								}
							}
						}
						else
						{
							RealTimeRefresh parent;
							(parent = m_Parent).Information = (RfInfo[])Utils.CopyArray(parent.Information, new RfInfo[1]);
							m_Parent.Information[0] = ((EventArgsRefresh)o).Infos;
						}
						m_Parent.OnRefresh(this, (EventArgsRefresh)o);
					}
					else if (o is Ping)
					{
						m_Parent.Send(RuntimeHelpers.GetObjectValue(o), blocking: false);
					}
					else if (o is MethodArgsInfos)
					{
						m_Parent.Information = ((MethodArgsInfos)o).Infos;
						m_Event.Set();
					}
					else if (o is MethodArgsServerInfo)
					{
						m_Parent.OnServerInfo(this, (MethodArgsServerInfo)o);
					}
					else if (o is MethodArgsWorkstationsInfo)
					{
						m_Parent.OnWorkstationInfo(this, (MethodArgsWorkstationsInfo)o);
					}
					else if (o is MethodArgsWorkstationsInfo_2)
					{
						m_Parent.OnWorkstationInfo_2(this, (MethodArgsWorkstationsInfo_2)o);
					}
					else if (o is MethodArgsWorkstationsInfo_3)
					{
						m_Parent.OnWorkstationInfo_3(this, (MethodArgsWorkstationsInfo_3)o);
					}
					else if (o is MethodArgsSetWorkstationsInfo)
					{
						m_Parent.OnSetWorkstationInfo(this, (MethodArgsSetWorkstationsInfo)o);
					}
					else if (o is MethodArgsSetWorkstationsInfo_3)
					{
						m_Parent.OnSetWorkstationInfo_3(this, (MethodArgsSetWorkstationsInfo_3)o);
					}
					else if (o is MethodArgsGetWorkstationsInfo)
					{
						m_Parent.OnGetWorkstationInfo(this, (MethodArgsGetWorkstationsInfo)o);
					}
					else if (o is OpenFileArgs)
					{
						m_Parent.OnOpenFile(this, (OpenFileArgs)o);
					}
					else if (o is LVisionRemoteFiles)
					{
						m_Parent.OnRemoteFiles(this, (LVisionRemoteFiles)o);
					}
					else if (o is LVisionRemoteConfig)
					{
						m_Parent.OnRemoteConfig(this, (LVisionRemoteConfig)o);
					}
					else if (o is MethodArgsGetWorkstationsInfo_3)
					{
						m_Parent.OnGetWorkstationInfo_3(this, (MethodArgsGetWorkstationsInfo_3)o);
					}
					else
					{
						if (!(o is MethodArgsInfo))
						{
							return;
						}
						try
						{
							if (m_Parent.Information != null)
							{
								int num2 = m_Parent.Information.Length - 1;
								for (int j = 0; j <= num2; j++)
								{
									if (((MethodArgsInfo)o).Id == m_Parent.Information[j].Id)
									{
										m_Parent.Information[j] = ((MethodArgsInfo)o).Infos;
									}
								}
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProcessResponse.LogError("ProcessSend", ex2);
							ProjectData.ClearProjectError();
						}
						m_Event.Set();
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProcessResponse.LogError("ProcessSend2", ex4);
				ProjectData.ClearProjectError();
			}
		}
	}
}
