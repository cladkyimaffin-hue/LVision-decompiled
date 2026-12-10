using System;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class Information
{
	public string Name;

	public string Directory;

	public long Size;

	public DateTime LastWriteTime;

	public Information()
	{
	}

	public Information(string n, string d, DateTime l)
	{
		if (Operators.CompareString(d, string.Empty, TextCompare: false) != 0 && Operators.CompareString(d.Substring(checked(d.Length - 1)), Conversions.ToString(Path.DirectorySeparatorChar), TextCompare: false) != 0)
		{
			d += Conversions.ToString(Path.DirectorySeparatorChar);
		}
		Name = n;
		Directory = d;
		LastWriteTime = l;
	}

	public Information(string n, string d, DateTime l, long s)
	{
		if (Operators.CompareString(d, string.Empty, TextCompare: false) != 0 && Operators.CompareString(d.Substring(checked(d.Length - 1)), Conversions.ToString(Path.DirectorySeparatorChar), TextCompare: false) != 0)
		{
			d += Conversions.ToString(Path.DirectorySeparatorChar);
		}
		Name = n;
		Directory = d;
		LastWriteTime = l;
		Size = s;
	}

	public Information Copy()
	{
		return new Information
		{
			Directory = Directory,
			Name = Name,
			LastWriteTime = LastWriteTime,
			Size = Size
		};
	}
}
