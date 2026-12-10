using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfConfiguration : ISerializable
{
	public enum eClientType
	{
		RF,
		PC,
		LVSCHEDULER
	}

	public bool EventRefresh;

	public bool EventConnected;

	public bool EventDisconnected;

	public bool EventAlert;

	public bool EventLogChanged;

	public bool EventLocationChanged;

	public bool EventLocationTransactionChanged;

	public eClientType ClientType;

	public string ClientHostName;

	public string ClientIPAddress;

	public string ClientApplication;

	public string MaxUsers;

	public string RFServerName;

	public RfConfiguration()
	{
		EventRefresh = false;
		EventConnected = false;
		EventDisconnected = false;
		EventAlert = false;
		EventLogChanged = false;
		EventLocationChanged = false;
		EventLocationTransactionChanged = false;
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
			SerializeTools.ValueAdd(info, "ClientApplication", ClientApplication, typeof(string));
			SerializeTools.ValueAdd(info, "ClientHostName", ClientHostName, typeof(string));
			SerializeTools.ValueAdd(info, "ClientIPAddress", ClientIPAddress, typeof(string));
			SerializeTools.ValueAdd(info, "ClientType", ClientType, typeof(eClientType));
			SerializeTools.ValueAdd(info, "MaxUsers", MaxUsers, typeof(string));
			SerializeTools.ValueAdd(info, "RFServerName", RFServerName, typeof(string));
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

	public RfConfiguration(SerializationInfo info, StreamingContext context)
	{
		EventRefresh = false;
		EventConnected = false;
		EventDisconnected = false;
		EventAlert = false;
		EventLogChanged = false;
		EventLocationChanged = false;
		EventLocationTransactionChanged = false;
		ClientApplication = SerializeTools.ValueGet(info, "ClientApplication");
		ClientHostName = SerializeTools.ValueGet(info, "ClientHostName");
		ClientIPAddress = SerializeTools.ValueGet(info, "ClientIPAddress");
		ClientType = SerializeTools.ValueGet(info, "ClientType", eClientType.RF);
		MaxUsers = SerializeTools.ValueGet(info, "MaxUsers");
		RFServerName = SerializeTools.ValueGet(info, "RFServerName");
		Serialize_New(info, context);
	}
}
