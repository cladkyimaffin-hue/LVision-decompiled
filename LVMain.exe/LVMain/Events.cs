using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class Events
{
	public class Fire
	{
		private readonly string _SchedulerServerName;

		private readonly string _SchedulerServicePort;

		private readonly string _SchedulerServiceCommand;

		private readonly ILVisionForm _args;

		private static HttpClient _httpClient = null;

		public TableChangedInfo Info { get; set; }

		public Fire(ILVisionForm args, string servername, string port)
		{
			Info = new TableChangedInfo();
			_SchedulerServicePort = "8081";
			_SchedulerServiceCommand = "LVEvents";
			if (_httpClient == null)
			{
				_httpClient = new HttpClient();
				CryptoX cryptoX = new CryptoX();
				string parameter = cryptoX.EncryptNew("46334731413844303753482D3744462D54455354");
				_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", parameter);
			}
			_args = args;
			_SchedulerServerName = servername;
			if (Operators.CompareString(port, string.Empty, TextCompare: false) != 0)
			{
				_SchedulerServicePort = port;
			}
		}

		public void TableChanged()
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					Assembly assembly = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Newtonsoft.Json.dll"));
					Type type = assembly.GetType("Newtonsoft.Json.JsonConvert");
					MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
					List<MethodInfo> list = methods.Where([SpecialName] (MethodInfo f) => f.Name.Equals("SerializeObject") && f.GetParameters().Count() == 1).ToList();
					object objectValue = RuntimeHelpers.GetObjectValue(list[0].Invoke(null, new object[1] { Info }));
					string content = objectValue.ToString();
					using (new MemoryStream())
					{
						StringContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
						HttpResponseMessage result = _httpClient.PostAsync($"{_SchedulerServerName}/LVEvents/TableChanged", content2).Result;
						return;
					}
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = int.MaxValue,
						MaxBufferPoolSize = 2147483647L,
						MaxReceivedMessageSize = 2147483647L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 2000000;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = int.MaxValue;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = int.MaxValue;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = int.MaxValue;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = int.MaxValue;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.TableChanged(Info);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					LogSchedulerError(ex6);
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				LogSchedulerError(ex8);
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
				if (Info != null)
				{
					Info.Datasource = null;
				}
			}
		}

		private void LogSchedulerError(Exception ex)
		{
			try
			{
				if (File.Exists(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}LogSchedulerErrors.txt"))
				{
					List<string> list = new List<string>
					{
						"----------------------",
						DateTime.Now.ToString(),
						ex.Message,
						ex.StackTrace,
						"----------------------",
						""
					};
					string[] contents = list.ToArray();
					string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}LogSchedulerErrors.txt";
					File.AppendAllLines(path, contents);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		private void LogSchedulerError(string[] msg)
		{
			try
			{
				if (File.Exists(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}LogSchedulerErrors.txt"))
				{
					List<string> list = new List<string>
					{
						"----------------------",
						DateTime.Now.ToString()
					};
					list.AddRange(msg);
					list.Add("----------------------");
					list.Add("");
					string[] contents = list.ToArray();
					string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + $"{Path.DirectorySeparatorChar}LogSchedulerErrors.txt";
					File.AppendAllLines(path, contents);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		public string GetLogTables()
		{
			return GetLogTables(throwerror: false);
		}

		public string GetLogTables(bool throwerror)
		{
			string schedulerServicePort = _SchedulerServicePort;
			string result2;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/GetLogTables").Result;
					result.EnsureSuccessStatusCode();
					string text = result.Content.ReadAsStringAsync().Result;
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && text.Length > 1 && text.StartsWith("\"") && text.EndsWith("\""))
					{
						text = text.Substring(1, checked(text.Length - 2));
					}
					result2 = text;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (throwerror)
					{
						throw;
					}
					result2 = null;
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				LVisionEventsClient lVisionEventsClient = null;
				string text2 = null;
				try
				{
					BasicHttpBinding basicHttpBinding;
					try
					{
						basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						basicHttpBinding = new BasicHttpBinding
						{
							OpenTimeout = new TimeSpan(0, 2, 0),
							CloseTimeout = new TimeSpan(0, 0, 1),
							ReceiveTimeout = new TimeSpan(0, 2, 0),
							SendTimeout = new TimeSpan(0, 2, 0),
							AllowCookies = false,
							BypassProxyOnLocal = false,
							HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
							MaxBufferSize = 65536,
							MaxBufferPoolSize = 524288L,
							MaxReceivedMessageSize = 65536L,
							MessageEncoding = WSMessageEncoding.Text,
							TextEncoding = Encoding.UTF8,
							TransferMode = TransferMode.Buffered,
							UseDefaultWebProxy = true
						};
						basicHttpBinding.ReaderQuotas.MaxDepth = 32;
						basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
						basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
						basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
						basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
						basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
						basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
						basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
						basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
						ProjectData.ClearProjectError();
					}
					lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
					try
					{
						text2 = lVisionEventsClient.GetLogTables();
						if (text2 != null)
						{
							LogSchedulerError(new string[1] { "LVScheduler.exe Tables: " + text2 });
						}
						try
						{
							lVisionEventsClient.Close();
						}
						catch (TimeoutException ex5)
						{
							ProjectData.SetProjectError(ex5);
							TimeoutException ex6 = ex5;
							ProjectData.ClearProjectError();
						}
					}
					catch (EndpointNotFoundException ex7)
					{
						ProjectData.SetProjectError(ex7);
						EndpointNotFoundException ex8 = ex7;
						lVisionEventsClient.Abort();
						if (throwerror)
						{
							throw;
						}
						ProjectData.ClearProjectError();
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						lVisionEventsClient.Abort();
						ProjectData.ClearProjectError();
					}
					lVisionEventsClient = null;
				}
				catch (EndpointNotFoundException ex11)
				{
					ProjectData.SetProjectError(ex11);
					EndpointNotFoundException ex12 = ex11;
					if (throwerror)
					{
						throw;
					}
					ProjectData.ClearProjectError();
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					if (throwerror)
					{
						throw;
					}
					ProjectData.ClearProjectError();
				}
				finally
				{
					if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
					{
						lVisionEventsClient.Close();
					}
				}
				result2 = text2;
			}
			return result2;
		}

		public void JobChanged(int id)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobChanged?id={id}").Result;
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.JobChanged(id);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (EndpointNotFoundException ex5)
				{
					ProjectData.SetProjectError(ex5);
					EndpointNotFoundException ex6 = ex5;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex9)
			{
				ProjectData.SetProjectError(ex9);
				EndpointNotFoundException ex10 = ex9;
				throw;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
		}

		public void JobStop(int id)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobStop?id={id}").Result;
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.JobStop(id);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (EndpointNotFoundException ex5)
				{
					ProjectData.SetProjectError(ex5);
					EndpointNotFoundException ex6 = ex5;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex9)
			{
				ProjectData.SetProjectError(ex9);
				EndpointNotFoundException ex10 = ex9;
				throw;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
		}

		public string JobCommandOptions(int id)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobCommandOptions?id={id}").Result;
					string text = result.Content.ReadAsStringAsync().Result;
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0 && text.Length > 1 && text.StartsWith("\"") && text.EndsWith("\""))
					{
						text = text.Substring(1, checked(text.Length - 2));
					}
					return text;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
				}
				return null;
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					return lVisionEventsClient.JobCommandOptions(id);
				}
				catch (EndpointNotFoundException ex3)
				{
					ProjectData.SetProjectError(ex3);
					EndpointNotFoundException ex4 = ex3;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex7)
			{
				ProjectData.SetProjectError(ex7);
				EndpointNotFoundException ex8 = ex7;
				throw;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
			return null;
		}

		public void JobCommand(int id, string options)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobCommand?id={id}&options={options}").Result;
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.JobCommand(id, options);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (EndpointNotFoundException ex5)
				{
					ProjectData.SetProjectError(ex5);
					EndpointNotFoundException ex6 = ex5;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex9)
			{
				ProjectData.SetProjectError(ex9);
				EndpointNotFoundException ex10 = ex9;
				throw;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
		}

		public void JobRestart(int id)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobRestart?id={id}").Result;
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.JobRestart(id);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (EndpointNotFoundException ex5)
				{
					ProjectData.SetProjectError(ex5);
					EndpointNotFoundException ex6 = ex5;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex9)
			{
				ProjectData.SetProjectError(ex9);
				EndpointNotFoundException ex10 = ex9;
				throw;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
		}

		public void JobStartNow(int id)
		{
			string schedulerServicePort = _SchedulerServicePort;
			if (schedulerServicePort != null && schedulerServicePort.Equals("0"))
			{
				try
				{
					HttpResponseMessage result = _httpClient.GetAsync($"{_SchedulerServerName}/LVEvents/JobStartNow?id={id}").Result;
					return;
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
					return;
				}
			}
			LVisionEventsClient lVisionEventsClient = null;
			try
			{
				BasicHttpBinding basicHttpBinding;
				try
				{
					basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					basicHttpBinding = new BasicHttpBinding
					{
						OpenTimeout = new TimeSpan(0, 2, 0),
						CloseTimeout = new TimeSpan(0, 0, 1),
						ReceiveTimeout = new TimeSpan(0, 2, 0),
						SendTimeout = new TimeSpan(0, 2, 0),
						AllowCookies = false,
						BypassProxyOnLocal = false,
						HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
						MaxBufferSize = 65536,
						MaxBufferPoolSize = 524288L,
						MaxReceivedMessageSize = 65536L,
						MessageEncoding = WSMessageEncoding.Text,
						TextEncoding = Encoding.UTF8,
						TransferMode = TransferMode.Buffered,
						UseDefaultWebProxy = true
					};
					basicHttpBinding.ReaderQuotas.MaxDepth = 32;
					basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
					basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
					basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
					basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = new LVisionEventsClient(basicHttpBinding, new EndpointAddress(new Uri($"http://{_SchedulerServerName}:{_SchedulerServicePort}/{_SchedulerServiceCommand}")));
				try
				{
					lVisionEventsClient.JobStartNow(id);
					try
					{
						lVisionEventsClient.Close();
					}
					catch (TimeoutException ex3)
					{
						ProjectData.SetProjectError(ex3);
						TimeoutException ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				catch (EndpointNotFoundException ex5)
				{
					ProjectData.SetProjectError(ex5);
					EndpointNotFoundException ex6 = ex5;
					lVisionEventsClient.Abort();
					throw;
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					lVisionEventsClient.Abort();
					ProjectData.ClearProjectError();
				}
				lVisionEventsClient = null;
			}
			catch (EndpointNotFoundException ex9)
			{
				ProjectData.SetProjectError(ex9);
				EndpointNotFoundException ex10 = ex9;
				throw;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw;
			}
			finally
			{
				if (lVisionEventsClient != null && lVisionEventsClient.State == CommunicationState.Opened)
				{
					lVisionEventsClient.Close();
				}
			}
		}
	}

	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[ServiceContract(ConfigurationName = "LvisionEvents_Config")]
	public interface ILVisionEvents
	{
		[OperationContract(IsOneWay = true, Action = "http://tempuri.org/ILVisionEvents/TableChanged")]
		void TableChanged(TableChangedInfo info);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/GetLogTables")]
		string GetLogTables();

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobChanged")]
		void JobChanged(int id);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobStop")]
		void JobStop(int id);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobRestart")]
		void JobRestart(int id);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobStartNow")]
		void JobStartNow(int id);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobCommandOptions")]
		string JobCommandOptions(int id);

		[OperationContract(Action = "http://tempuri.org/ILVisionEvents/JobCommand")]
		void JobCommand(int id, string options);
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "OtherServices.TableChangedInfo", Namespace = "http://schemas.datacontract.org/2004/07/LVSchedule")]
	public class TableChangedInfo
	{
		[NonSerialized]
		private ExtensionDataObject extensionDataField;

		[OptionalField]
		private string ConnectionStringField;

		[OptionalField]
		private DataSet DatasourceField;

		[OptionalField]
		private int EmployeeIDField;

		[OptionalField]
		private int LanguageIDField;

		[OptionalField]
		private int LogisticSiteIDField;

		[OptionalField]
		private int LogisticUnitIDField;

		[OptionalField]
		private int SessionIDField;

		[OptionalField]
		private string TableNameField;

		[OptionalField]
		private string ProgramField;

		[OptionalField]
		private int AffectedField;

		[OptionalField]
		private int UserIDField;

		[OptionalField]
		private string UserNameField;

		[OptionalField]
		private string ValuesField;

		[OptionalField]
		private string WhereField;

		[OptionalField]
		private string SqlTextField;

		[OptionalField]
		private DataTable SchemaField;

		[DataMember]
		public string ConnectionString
		{
			get
			{
				return ConnectionStringField;
			}
			set
			{
				ConnectionStringField = value;
			}
		}

		[DataMember]
		public DataTable Schema
		{
			get
			{
				return SchemaField;
			}
			set
			{
				SchemaField = value;
			}
		}

		[DataMember]
		public string SqlText
		{
			get
			{
				return SqlTextField;
			}
			set
			{
				SqlTextField = value;
			}
		}

		[DataMember]
		public DataSet Datasource
		{
			get
			{
				return DatasourceField;
			}
			set
			{
				DatasourceField = value;
			}
		}

		[DataMember]
		public int EmployeeID
		{
			get
			{
				return EmployeeIDField;
			}
			set
			{
				EmployeeIDField = value;
			}
		}

		[DataMember]
		public int LanguageID
		{
			get
			{
				return LanguageIDField;
			}
			set
			{
				LanguageIDField = value;
			}
		}

		[DataMember]
		public int LogisticSiteID
		{
			get
			{
				return LogisticSiteIDField;
			}
			set
			{
				LogisticSiteIDField = value;
			}
		}

		[DataMember]
		public int LogisticUnitID
		{
			get
			{
				return LogisticUnitIDField;
			}
			set
			{
				LogisticUnitIDField = value;
			}
		}

		[DataMember]
		public int SessionID
		{
			get
			{
				return SessionIDField;
			}
			set
			{
				SessionIDField = value;
			}
		}

		[DataMember]
		public string Program
		{
			get
			{
				return ProgramField;
			}
			set
			{
				ProgramField = value;
			}
		}

		[DataMember]
		public string TableName
		{
			get
			{
				return TableNameField;
			}
			set
			{
				TableNameField = value;
			}
		}

		[DataMember]
		public int Affected
		{
			get
			{
				return AffectedField;
			}
			set
			{
				AffectedField = value;
			}
		}

		[DataMember]
		public int UserID
		{
			get
			{
				return UserIDField;
			}
			set
			{
				UserIDField = value;
			}
		}

		[DataMember]
		public string UserName
		{
			get
			{
				return UserNameField;
			}
			set
			{
				UserNameField = value;
			}
		}

		[DataMember]
		public string Values
		{
			get
			{
				return ValuesField;
			}
			set
			{
				ValuesField = value;
			}
		}

		[DataMember]
		public string Where
		{
			get
			{
				return WhereField;
			}
			set
			{
				WhereField = value;
			}
		}
	}

	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public class LVisionEventsClient : ClientBase<ILVisionEvents>, ILVisionEvents
	{
		public LVisionEventsClient()
		{
		}

		public LVisionEventsClient(string endpointConfigurationName)
			: base(endpointConfigurationName)
		{
		}

		public LVisionEventsClient(string endpointConfigurationName, string remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		public LVisionEventsClient(string endpointConfigurationName, EndpointAddress remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		public LVisionEventsClient(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
		}

		public void TableChanged(TableChangedInfo info)
		{
			Channel.TableChanged(info);
		}

		void ILVisionEvents.TableChanged(TableChangedInfo info)
		{
			//ILSpy generated this explicit interface implementation from .override directive in TableChanged
			this.TableChanged(info);
		}

		public void JobChanged(int id)
		{
			Channel.JobChanged(id);
		}

		void ILVisionEvents.JobChanged(int id)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobChanged
			this.JobChanged(id);
		}

		public void JobRestart(int id)
		{
			Channel.JobRestart(id);
		}

		void ILVisionEvents.JobRestart(int id)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobRestart
			this.JobRestart(id);
		}

		public void JobStartNow(int id)
		{
			Channel.JobStartNow(id);
		}

		void ILVisionEvents.JobStartNow(int id)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobStartNow
			this.JobStartNow(id);
		}

		public void JobStop(int id)
		{
			Channel.JobStop(id);
		}

		void ILVisionEvents.JobStop(int id)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobStop
			this.JobStop(id);
		}

		public void JobCommand(int id, string options)
		{
			Channel.JobCommand(id, options);
		}

		void ILVisionEvents.JobCommand(int id, string options)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobCommand
			this.JobCommand(id, options);
		}

		public string GetLogTables()
		{
			return Channel.GetLogTables();
		}

		string ILVisionEvents.GetLogTables()
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetLogTables
			return this.GetLogTables();
		}

		public string JobCommandOptions(int id)
		{
			return Channel.JobCommandOptions(id);
		}

		string ILVisionEvents.JobCommandOptions(int id)
		{
			//ILSpy generated this explicit interface implementation from .override directive in JobCommandOptions
			return this.JobCommandOptions(id);
		}
	}
}
