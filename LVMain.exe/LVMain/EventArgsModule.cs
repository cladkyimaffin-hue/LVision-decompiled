using System;

namespace LVMain;

public class EventArgsModule : EventArgs
{
	public string Description;

	public string ShortName;

	public int Id;

	public EventArgsModule(string descr, string name, int identity)
	{
		Description = descr;
		Id = identity;
		ShortName = name;
	}
}
