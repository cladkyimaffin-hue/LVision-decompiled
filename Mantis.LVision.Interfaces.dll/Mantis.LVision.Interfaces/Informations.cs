using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class Informations : SortedDictionary<string, Information>
{
	public bool GetInfo(string path)
	{
		Informations fileVersion = this;
		return _GetInfo(path, ref fileVersion, "", null);
	}

	public bool GetInfo(string path, object checkDate)
	{
		Informations fileVersion = this;
		return _GetInfo(path, ref fileVersion, "", RuntimeHelpers.GetObjectValue(checkDate));
	}

	public bool GetInfo(string path, string subfolder, object checkDate)
	{
		Informations fileVersion = this;
		return _GetInfo(path, ref fileVersion, subfolder, RuntimeHelpers.GetObjectValue(checkDate));
	}

	private bool _GetInfo(string path, ref Informations fileVersion, string startupDirectory, object checkDate)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if ((checkDate == null || (checkDate is DateTime && DateTime.Compare(Conversions.ToDate(checkDate), fileInfo.LastWriteTime) < 0)) && (Path.GetExtension(fileInfo.Name).Equals(".dll", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(fileInfo.Name).Equals(".rpt", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(fileInfo.Name).Equals(".xsd", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(fileInfo.Name).Equals(".ico", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(fileInfo.Name).Equals(".bin", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(fileInfo.Name).Equals(".exe", StringComparison.InvariantCultureIgnoreCase)))
			{
				Information information = new Information(fileInfo.Name, startupDirectory, fileInfo.LastWriteTime, fileInfo.Length);
				fileVersion.Add(information.Directory.ToLowerInvariant() + "@" + information.Name.ToLowerInvariant(), information);
			}
		}
		if (Operators.CompareString(startupDirectory, string.Empty, TextCompare: false) != 0)
		{
			startupDirectory += Conversions.ToString(Path.DirectorySeparatorChar);
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			_GetInfo(path + Conversions.ToString(Path.DirectorySeparatorChar) + directoryInfo2.Name, ref fileVersion, startupDirectory + directoryInfo2.Name, RuntimeHelpers.GetObjectValue(checkDate));
		}
		return true;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		DateTime maxDate = GetMaxDate();
		if (!maxDate.Equals(DateTime.MinValue))
		{
			stringBuilder.AppendLine(maxDate.ToFileTime().ToString());
		}
		else
		{
			stringBuilder.AppendLine(DateAndTime.Now.ToFileTime().ToString());
		}
		foreach (Information value in Values)
		{
			if (Operators.CompareString(value.Name.ToLower(), "fileinfo.txt", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(value.Name + "," + value.Directory + "," + Conversions.ToString(value.LastWriteTime.ToFileTime()));
			}
		}
		return stringBuilder.ToString();
	}

	public bool WriteTo(TextWriter sr)
	{
		sr.WriteLine(GetMaxDate().ToFileTime());
		foreach (Information value in Values)
		{
			if (Operators.CompareString(value.Name.ToLower(), "fileinfo.txt", TextCompare: false) != 0)
			{
				sr.WriteLine(value.Name + "," + value.Directory + "," + Conversions.ToString(value.LastWriteTime.ToFileTime()));
			}
		}
		return true;
	}

	public DateTime GetMaxDate()
	{
		DateTime minValue = DateTime.MinValue;
		minValue = DateTime.MinValue;
		foreach (Information value in Values)
		{
			if (DateTime.Compare(value.LastWriteTime, minValue) > 0)
			{
				minValue = value.LastWriteTime;
			}
		}
		return minValue;
	}

	public bool WriteTo(string path)
	{
		StreamWriter streamWriter = new StreamWriter(path);
		try
		{
			return WriteTo(streamWriter);
		}
		finally
		{
			streamWriter.Close();
		}
	}

	public bool ReadFromString(string str)
	{
		using StringReader sr = new StringReader(str);
		return ReadFrom(sr);
	}

	public bool ReadFrom(TextReader sr)
	{
		Clear();
		sr.ReadLine();
		while (sr.Peek() > -1)
		{
			string text = sr.ReadLine();
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
			{
				continue;
			}
			string[] array = Strings.Split(text, ",");
			if (array == null)
			{
				continue;
			}
			if (array.Length == 3)
			{
				if (Operators.CompareString(array[0].ToLower(), "fileinfo.txt", TextCompare: false) != 0)
				{
					Add(array[1].ToLowerInvariant() + "@" + array[0].ToLowerInvariant(), new Information(array[0], array[1], DateTime.FromFileTime(Conversions.ToLong(array[2]))));
				}
			}
			else if (array.Length == 4 && Operators.CompareString(array[0].ToLower(), "fileinfo.txt", TextCompare: false) != 0)
			{
				Add(array[1].ToLowerInvariant() + "@" + array[0].ToLowerInvariant(), new Information(array[0], array[1], DateTime.FromFileTime(Conversions.ToLong(array[2])), Conversions.ToLong(array[3])));
			}
		}
		return true;
	}

	public bool ReadFrom(string path)
	{
		if (File.Exists(path))
		{
			StreamReader streamReader = new StreamReader(path);
			try
			{
				return ReadFrom(streamReader);
			}
			finally
			{
				streamReader.Close();
			}
		}
		return true;
	}

	public Informations GetChanges(Informations destination)
	{
		return GetChanges(this, destination);
	}

	public static Informations GetChanges(Informations source, Informations destination)
	{
		Informations informations = new Informations();
		foreach (string key in source.Keys)
		{
			bool flag = false;
			Information information = source[key];
			if (destination.ContainsKey(key))
			{
				Information information2 = destination[key];
				if (DateTime.Compare(information.LastWriteTime, information2.LastWriteTime) > 0)
				{
					informations.Add(information.Directory.ToLowerInvariant() + "@" + information.Name.ToLowerInvariant(), information.Copy());
				}
				flag = true;
			}
			if (!flag)
			{
				informations.Add(information.Directory.ToLowerInvariant() + "@" + information.Name.ToLowerInvariant(), information.Copy());
			}
		}
		return informations;
	}
}
