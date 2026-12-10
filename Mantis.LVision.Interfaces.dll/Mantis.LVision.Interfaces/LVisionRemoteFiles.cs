using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LVisionRemoteFiles : ISerializable
{
	public string LocalFiles { get; set; }

	public string RemoteFiles { get; set; }

	public string Platform { get; set; }

	public string Version { get; set; }

	public string BuildDate { get; set; }

	public LVisionRemoteFiles()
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
			SerializeTools.ValueAdd(info, "LocalFiles", LocalFiles, typeof(string));
			SerializeTools.ValueAdd(info, "RemoteFiles", RemoteFiles, typeof(string));
			SerializeTools.ValueAdd(info, "Platform", Platform, typeof(string));
			SerializeTools.ValueAdd(info, "Version", Version, typeof(string));
			SerializeTools.ValueAdd(info, "BuildDate", BuildDate, typeof(string));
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

	public LVisionRemoteFiles(SerializationInfo info, StreamingContext context)
	{
		LocalFiles = SerializeTools.ValueGet(info, "LocalFiles");
		RemoteFiles = SerializeTools.ValueGet(info, "RemoteFiles");
		Platform = SerializeTools.ValueGet(info, "Platform");
		Version = SerializeTools.ValueGet(info, "Version");
		BuildDate = SerializeTools.ValueGet<string>(info, "BuildDate", null);
		Serialize_New(info, context);
	}
}
