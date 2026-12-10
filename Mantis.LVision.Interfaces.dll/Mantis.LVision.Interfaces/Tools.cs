using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class Tools
{
	public static string GetExecutingAssemblyLocation()
	{
		string localPath = new Uri(Assembly.GetCallingAssembly().CodeBase).LocalPath;
		return Path.Combine(Path.GetDirectoryName(localPath), Path.GetFileName(localPath));
	}

	public static string StartupPath()
	{
		return new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;
	}

	public static object CreateObject(ILVisionForm args, string assemblyName, string typeName = null, string fileName = null, object[] parameters = null)
	{
		Assembly assembly = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		int num = Microsoft.VisualBasic.Information.UBound(assemblies);
		checked
		{
			for (int i = 0; i <= num; i++)
			{
				if (!assemblies[i].IsDynamic && Operators.CompareString(assemblies[i].GetName().Name.ToLower(CultureInfo.InvariantCulture), assemblyName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					assembly = assemblies[i];
					break;
				}
			}
			if ((object)assembly == null)
			{
				if (!string.IsNullOrEmpty(fileName) && File.Exists(fileName))
				{
					assembly = Assembly.LoadFrom(fileName);
				}
				else if (File.Exists(assemblyName))
				{
					assembly = Assembly.LoadFrom(assemblyName);
				}
				else if (File.Exists(assemblyName + ".dll"))
				{
					assembly = Assembly.LoadFrom(assemblyName + ".dll");
				}
				else
				{
					string text = Path.GetDirectoryName(StartupPath()) + Conversions.ToString(Path.DirectorySeparatorChar) + assemblyName;
					if (File.Exists(text))
					{
						assembly = Assembly.LoadFrom(text);
					}
					else
					{
						assembly = ((!File.Exists(text + ".dll")) ? Assembly.Load(assemblyName) : Assembly.LoadFrom(text + ".dll"));
					}
				}
			}
			if (typeName == null)
			{
				return null;
			}
			if ((object)assembly != null)
			{
				if (assemblyName.EndsWith(".dll", StringComparison.InvariantCultureIgnoreCase))
				{
					assemblyName = assemblyName.Substring(0, assemblyName.Length - 4);
				}
				return RuntimeHelpers.GetObjectValue(assembly.CreateInstance(assemblyName + "." + typeName, ignoreCase: true, BindingFlags.Default, null, parameters, null, null));
			}
			return null;
		}
	}

	public static object InvokeMethod(ILVisionForm args, string assemblyName, string typeName, string methodName, object[] methodParams, string fileName, ref bool bMethodFound, object[] constructParams = null)
	{
		Assembly assembly = null;
		if (Operators.CompareString(fileName, string.Empty, TextCompare: false) != 0 && !File.Exists(fileName))
		{
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + Conversions.ToString(Path.DirectorySeparatorChar) + fileName))
			{
				fileName = AppDomain.CurrentDomain.BaseDirectory + Conversions.ToString(Path.DirectorySeparatorChar) + fileName;
			}
			else if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + fileName))
			{
				fileName = AppDomain.CurrentDomain.BaseDirectory + fileName;
			}
			else if (File.Exists(fileName.Replace("{LVPATH}", AppDomain.CurrentDomain.BaseDirectory)))
			{
				fileName = fileName.Replace("{LVPATH}", AppDomain.CurrentDomain.BaseDirectory);
			}
		}
		bMethodFound = false;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		int num = Microsoft.VisualBasic.Information.UBound(assemblies);
		for (int i = 0; i <= num; i = checked(i + 1))
		{
			if (!assemblies[i].IsDynamic && Operators.CompareString(assemblies[i].GetName().Name.ToLower(CultureInfo.InvariantCulture), assemblyName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
			{
				assembly = assemblies[i];
				break;
			}
		}
		if ((object)assembly == null)
		{
			assembly = (string.IsNullOrEmpty(fileName) ? Assembly.Load(assemblyName) : Assembly.LoadFrom(fileName));
		}
		if (typeName == null)
		{
			return null;
		}
		if ((object)assembly != null)
		{
			Type type = assembly.GetType(assemblyName + "." + typeName, throwOnError: false, ignoreCase: true);
			if ((object)type != null)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(assembly.CreateInstance(assemblyName + "." + typeName, ignoreCase: true, BindingFlags.Default, null, constructParams, null, null));
				if (methodName == null)
				{
					return type;
				}
				MethodInfo[] methods = type.GetMethods();
				foreach (MethodInfo methodInfo in methods)
				{
					if (Operators.CompareString(methodInfo.Name.ToLower(CultureInfo.InvariantCulture), methodName.ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
					{
						continue;
					}
					bMethodFound = true;
					try
					{
						return methodInfo.Invoke(RuntimeHelpers.GetObjectValue(objectValue), methodParams);
					}
					catch (TargetInvocationException ex)
					{
						ProjectData.SetProjectError(ex);
						TargetInvocationException ex2 = ex;
						if (ex2.InnerException != null)
						{
							throw new Exception(ex2.InnerException.Message + "\r\n" + ex2.StackTrace);
						}
						throw;
					}
				}
			}
		}
		return null;
	}
}
