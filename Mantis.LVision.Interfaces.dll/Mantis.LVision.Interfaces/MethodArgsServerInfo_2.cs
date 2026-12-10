using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class MethodArgsServerInfo_2 : ISerializable
{
	public int CodePage;

	public string Culture;

	public bool DisconnectPrevious;

	public string Directory;

	public string StartupMenu;

	public string SendKeys;

	public int TcpPort;

	public string StartUpDate;

	public bool RunAsService;

	public int NumberOfSessions;

	public int NumberOfWorkstations;

	public int VersionMajor;

	public int VersionMinor;

	public MethodArgsServerInfo_2()
	{
	}

	public virtual void Serialize_GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void Serialize_New(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		try
		{
			SerializeTools.ValueAdd(info, "CodePage", CodePage, typeof(int));
			SerializeTools.ValueAdd(info, "Culture", Culture, typeof(string));
			SerializeTools.ValueAdd(info, "DisconnectPrevious", DisconnectPrevious, typeof(bool));
			SerializeTools.ValueAdd(info, "Directory", Directory, typeof(string));
			SerializeTools.ValueAdd(info, "StartupMenu", StartupMenu, typeof(string));
			SerializeTools.ValueAdd(info, "SendKeys", SendKeys, typeof(string));
			SerializeTools.ValueAdd(info, "TcpPort", TcpPort, typeof(int));
			SerializeTools.ValueAdd(info, "StartUpDate", StartUpDate, typeof(string));
			SerializeTools.ValueAdd(info, "RunAsService", RunAsService, typeof(bool));
			SerializeTools.ValueAdd(info, "NumberOfSessions", NumberOfSessions, typeof(int));
			SerializeTools.ValueAdd(info, "NumberOfWorkstations", NumberOfWorkstations, typeof(int));
			SerializeTools.ValueAdd(info, "VersionMajor", VersionMajor, typeof(int));
			SerializeTools.ValueAdd(info, "VersionMinor", VersionMinor, typeof(int));
			Serialize_GetObjectData(info, context);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetObjectData
		this.GetObjectData(info, context);
	}

	public MethodArgsServerInfo_2(SerializationInfo info, StreamingContext context)
	{
		CodePage = SerializeTools.ValueGet(info, "CodePage", 0);
		Culture = SerializeTools.ValueGet(info, "Culture");
		DisconnectPrevious = SerializeTools.ValueGet(info, "DisconnectPrevious", defaultValue: false);
		Directory = SerializeTools.ValueGet(info, "Directory");
		StartupMenu = SerializeTools.ValueGet(info, "StartupMenu");
		SendKeys = SerializeTools.ValueGet(info, "SendKeys");
		TcpPort = SerializeTools.ValueGet(info, "TcpPort", 0);
		StartUpDate = SerializeTools.ValueGet(info, "StartUpDate");
		RunAsService = SerializeTools.ValueGet(info, "RunAsService", defaultValue: false);
		NumberOfSessions = SerializeTools.ValueGet(info, "NumberOfSessions", 0);
		NumberOfWorkstations = SerializeTools.ValueGet(info, "NumberOfWorkstations", 0);
		VersionMajor = SerializeTools.ValueGet(info, "VersionMajor", 0);
		VersionMinor = SerializeTools.ValueGet(info, "VersionMinor", 0);
		Serialize_New(info, context);
	}
}
