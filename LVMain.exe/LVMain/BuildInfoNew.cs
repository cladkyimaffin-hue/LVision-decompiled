using System.Reflection;

namespace LVMain;

public class BuildInfoNew
{
	private static string _date = null;

	private static string _version = null;

	public static string BuildVersion
	{
		get
		{
			if (_version == null)
			{
				_version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
				AssemblyTitleAttribute customAttribute = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>();
				if (customAttribute == null)
				{
					_date = "15/1/2026";
				}
				else
				{
					_date = customAttribute.Title.Replace("Mantis Logistics Vision 3+ Build date: ", "").Replace("Mantis Logistics Vision 3+ 64 Build date: ", "");
				}
			}
			return _version;
		}
	}

	public static string BuildDate
	{
		get
		{
			if (_version == null)
			{
				_version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
				AssemblyTitleAttribute customAttribute = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>();
				if (customAttribute == null)
				{
					_date = "15/1/2026";
				}
				else
				{
					_date = customAttribute.Title.Replace("Mantis Logistics Vision 3+ Build date: ", "").Replace("Mantis Logistics Vision 3+ 64 Build date: ", "");
				}
			}
			return _date;
		}
	}
}
