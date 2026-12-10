using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class DllResolveService
{
	private static Version m_OracleVersion;

	private static Mutex m_Lock;

	static DllResolveService()
	{
		m_OracleVersion = null;
		m_Lock = new Mutex();
		m_OracleVersion = LoadOracleVersion();
	}

	public static Assembly DllResolveHandler(object sender, ResolveEventArgs args)
	{
		Assembly result;
		checked
		{
			if (args.Name.StartsWith("Oracle.ManagedDataAccess"))
			{
				string text = Path.GetDirectoryName(Tools.StartupPath()) + Conversions.ToString(Path.DirectorySeparatorChar) + "Oracle.ManagedDataAccess.dll";
				if (!File.Exists(text))
				{
					goto IL_0485;
				}
				result = Assembly.LoadFrom(text);
			}
			else
			{
				if (!args.Name.StartsWith("Oracle.DataAccess"))
				{
					if (args.Name.StartsWith("CrystalDecisions"))
					{
						string text2 = Regex.Match(args.Name, "\\d+\\.\\d+\\.\\d+\\.\\d+").ToString();
						if (!string.IsNullOrEmpty(text2))
						{
							string[] array = args.Name.Split(',');
							if (array != null && array.Length > 0 && !string.IsNullOrEmpty(array[0]))
							{
								Version version = DetectOracleVersion(array[0]);
								if ((object)version != null && !version.ToString().Equals(text2))
								{
									try
									{
										result = Assembly.Load(args.Name.Replace(text2, version.ToString()));
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										ProjectData.ClearProjectError();
										goto IL_0485;
									}
									goto IL_0489;
								}
							}
						}
					}
					else
					{
						if (args.Name.StartsWith("Telerik") && !args.Name.Contains("XmlSerializers") && !args.Name.StartsWith("Telerik.ReportViewer") && !args.Name.StartsWith("Telerik.Reporting"))
						{
							Assembly assembly = null;
							try
							{
								string directoryName = Path.GetDirectoryName(typeof(DllResolveService).Assembly.Location);
								assembly = Assembly.LoadFile(directoryName + "\\Mantis.LVision.WinControls.dll");
								Type type = assembly.GetType("Telerik.WinControls.RadTypeResolver");
								PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
								object objectValue = RuntimeHelpers.GetObjectValue(property.GetValue(null, null));
								objectValue.GetType().GetProperty("TypeResolverAssemblyName").SetValue(RuntimeHelpers.GetObjectValue(objectValue), "Mantis.LVision.WinControls", null);
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								assembly = null;
								ProjectData.ClearProjectError();
							}
							result = assembly;
							goto IL_0489;
						}
						try
						{
							string text3 = args.Name.Split(new char[1] { ',' }, 2)[0] + ".dll";
							string text4 = Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + Conversions.ToString(Path.DirectorySeparatorChar) + text3;
							if (File.Exists(text4))
							{
								result = Assembly.LoadFrom(text4);
								goto IL_0489;
							}
							text4 = Path.GetDirectoryName(Tools.StartupPath()) + Conversions.ToString(Path.DirectorySeparatorChar) + text3;
							if (File.Exists(text4))
							{
								result = Assembly.LoadFrom(text4);
								goto IL_0489;
							}
						}
						catch (Exception projectError)
						{
							ProjectData.SetProjectError(projectError);
							result = null;
							ProjectData.ClearProjectError();
							goto IL_0489;
						}
					}
					goto IL_0485;
				}
				Assembly assembly2 = null;
				string text5 = "";
				try
				{
					if ((object)m_OracleVersion != null && !m_OracleVersion.Equals(new Version(0, 0, 0, 0)))
					{
						text5 = m_OracleVersion.ToString();
						m_OracleVersion = null;
						try
						{
							assembly2 = Assembly.Load($"Oracle.DataAccess, Version={text5}, Culture=neutral, PublicKeyToken=89b483f429c47342");
							if ((object)assembly2 != null)
							{
								SaveOracleVersion(assembly2.GetName().Version);
							}
						}
						catch (Exception projectError2)
						{
							ProjectData.SetProjectError(projectError2);
							ProjectData.ClearProjectError();
						}
					}
					else
					{
						if ((object)m_OracleVersion == null)
						{
							m_OracleVersion = DetectOracleVersion("Oracle.DataAccess");
						}
						if ((object)m_OracleVersion == null || m_OracleVersion.Equals(new Version(0, 0, 0, 0)))
						{
							Assembly assembly3 = Assembly.GetAssembly(typeof(DllResolveService));
							Stream manifestResourceStream = assembly3.GetManifestResourceStream("Oracle.DataAccess.dll");
							if (manifestResourceStream != null)
							{
								byte[] array2 = new byte[(int)manifestResourceStream.Length - 1 + 1];
								manifestResourceStream.Read(array2, 0, (int)manifestResourceStream.Length);
								assembly2 = Assembly.Load(array2);
								SaveOracleVersion(new Version(0, 0, 0, 0));
							}
						}
						else
						{
							assembly2 = Assembly.Load($"Oracle.DataAccess, Version={m_OracleVersion.ToString()}, Culture=neutral, PublicKeyToken=89b483f429c47342");
							if ((object)assembly2 != null)
							{
								SaveOracleVersion(assembly2.GetName().Version);
							}
						}
					}
					result = assembly2;
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					throw new ResolveException(ex6.Message, ex6);
				}
			}
			goto IL_0489;
		}
		IL_0485:
		result = null;
		goto IL_0489;
		IL_0489:
		return result;
	}

	public static Version DetectOracleVersion(string token)
	{
		Version version = null;
		List<DirectoryInfo> list = new List<DirectoryInfo>();
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetEnvironmentVariable("windir") + "\\assembly");
			list.AddRange(directoryInfo.GetDirectories(token, SearchOption.AllDirectories));
			directoryInfo = new DirectoryInfo(Environment.GetEnvironmentVariable("windir") + "\\Microsoft.NET\\assembly");
			list.AddRange(directoryInfo.GetDirectories(token, SearchOption.AllDirectories));
			foreach (DirectoryInfo item in list)
			{
				DirectoryInfo[] directories = item.GetDirectories();
				DirectoryInfo[] array = directories;
				foreach (DirectoryInfo directoryInfo2 in array)
				{
					if (!directoryInfo2.Name.Contains("_"))
					{
						continue;
					}
					try
					{
						string[] array2 = directoryInfo2.Name.Split('_');
						Version version2;
						if (array2.Length == 4)
						{
							version2 = Version.Parse(array2[1]);
							goto IL_00fe;
						}
						if (array2.Length == 3)
						{
							version2 = Version.Parse(array2[0]);
							goto IL_00fe;
						}
						continue;
						IL_00fe:
						if ((object)version2 != null)
						{
							if ((object)version == null)
							{
								version = version2;
							}
							else if (version != version2)
							{
								if ((version2.Major >= 1) & (version2.Major < 9))
								{
									if ((version.Major >= 1) & (version.Major < 9))
									{
										if (version2 > version)
										{
											version = version2;
										}
									}
									else
									{
										version = version2;
									}
								}
								else if (!((version.Major >= 1) & (version.Major < 9)) && version2 > version)
								{
									version = version2;
								}
								version = version2;
							}
						}
						if (!(version == version2))
						{
						}
					}
					catch (Exception projectError)
					{
						ProjectData.SetProjectError(projectError);
						ProjectData.ClearProjectError();
					}
				}
			}
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			ProjectData.ClearProjectError();
		}
		return version;
	}

	public static void SaveOracleVersion(Version orclVer)
	{
		string text = "";
		StreamWriter streamWriter = null;
		try
		{
			m_Lock.WaitOne();
			text = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision\\oracle.ind";
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			streamWriter = new StreamWriter(text);
			streamWriter.WriteLine(orclVer.ToString());
			m_OracleVersion = orclVer;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			streamWriter?.Close();
			m_Lock.ReleaseMutex();
		}
	}

	private static Version LoadOracleVersion()
	{
		string text = "";
		StreamReader streamReader = null;
		string text2 = "";
		Version result;
		try
		{
			m_Lock.WaitOne();
			text = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\LVision\\oracle.ind";
			if (File.Exists(text))
			{
				streamReader = new StreamReader(text);
				text2 = streamReader.ReadLine();
			}
			result = ((!string.IsNullOrEmpty(text2)) ? Version.Parse(text2) : null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		finally
		{
			streamReader?.Close();
			m_Lock.ReleaseMutex();
		}
		return result;
	}
}
