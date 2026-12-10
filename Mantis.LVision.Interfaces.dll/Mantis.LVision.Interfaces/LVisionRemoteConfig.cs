using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LVisionRemoteConfig : ISerializable
{
	private List<LVisionRemoteConfigPairValues> _parameters;

	public string ConnectionString { get; set; }

	public int DatabaseType { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public List<string> IP { get; set; }

	public string BuildVersion { get; set; }

	public string BuildDate { get; set; }

	public bool LogSQL { get; set; }

	public bool CheckOrderShipItemStock { get; set; }

	public int WorkForceServerPort { get; set; }

	public List<LVisionRemoteConfigPairValues> Parameters => _parameters;

	public LVisionRemoteConfig()
	{
		_parameters = new List<LVisionRemoteConfigPairValues>();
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
			SerializeTools.ValueAdd(info, "BuildDate", BuildDate, typeof(string));
			SerializeTools.ValueAdd(info, "BuildVersion", BuildVersion, typeof(string));
			SerializeTools.ValueAdd(info, "CheckOrderShipItemStock", CheckOrderShipItemStock, typeof(bool));
			SerializeTools.ValueAdd(info, "ConnectionString", ConnectionString, typeof(string));
			SerializeTools.ValueAdd(info, "DatabaseType", DatabaseType, typeof(int));
			SerializeTools.ValueAdd(info, "Description", Description, typeof(string));
			SerializeTools.ValueAdd(info, "IP", IP, typeof(List<string>));
			SerializeTools.ValueAdd(info, "LogSQL", LogSQL, typeof(bool));
			SerializeTools.ValueAdd(info, "Name", Name, typeof(string));
			SerializeTools.ValueAdd(info, "WorkForceServerPort", WorkForceServerPort, typeof(int));
			SerializeTools.ValueAdd(info, "Parameters", _parameters, typeof(LVisionRemoteConfigPairValues));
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

	public LVisionRemoteConfig(SerializationInfo info, StreamingContext context)
	{
		_parameters = new List<LVisionRemoteConfigPairValues>();
		BuildDate = SerializeTools.ValueGet<string>(info, "BuildDate", null);
		BuildVersion = SerializeTools.ValueGet<string>(info, "BuildVersion", null);
		CheckOrderShipItemStock = SerializeTools.ValueGet(info, "CheckOrderShipItemStock", defaultValue: false);
		ConnectionString = SerializeTools.ValueGet<string>(info, "ConnectionString", null);
		DatabaseType = SerializeTools.ValueGet(info, "DatabaseType", 0);
		Description = SerializeTools.ValueGet<string>(info, "Description", null);
		IP = SerializeTools.ValueGet<List<string>>(info, "IP", null);
		LogSQL = SerializeTools.ValueGet(info, "LogSQL", defaultValue: false);
		Name = SerializeTools.ValueGet<string>(info, "Name", null);
		WorkForceServerPort = SerializeTools.ValueGet(info, "WorkForceServerPort", 0);
		_parameters = SerializeTools.ValueGet<List<LVisionRemoteConfigPairValues>>(info, "Parameters", null);
		Serialize_New(info, context);
	}
}
