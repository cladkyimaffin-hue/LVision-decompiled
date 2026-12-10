using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfWorkstation_3 : ISerializable
{
	public int ID;

	public string Program;

	public string Username;

	public string ClientIP;

	public string LogonDate;

	public int LogisticSiteID;

	public int LogisticUnitID;

	public int LockedReplLocationID;

	public int LockedPutLocationID;

	public string[] Data;

	public string BuildVersion;

	public string BuildDate;

	public string ConnectionString;

	public string RFServer;

	public string DBName;

	public string DBServer;

	public int LanguageID;

	public bool RightToLeft;

	public string Identifier;

	public RfWorkstation_3()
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
			SerializeTools.ValueAdd(info, "ID", ID, typeof(int));
			SerializeTools.ValueAdd(info, "Program", Program, typeof(string));
			SerializeTools.ValueAdd(info, "Username", Username, typeof(string));
			SerializeTools.ValueAdd(info, "ClientIP", ClientIP, typeof(string));
			SerializeTools.ValueAdd(info, "LogonDate", LogonDate, typeof(string));
			SerializeTools.ValueAdd(info, "LogisticSiteID", LogisticSiteID, typeof(int));
			SerializeTools.ValueAdd(info, "LogisticUnitID", LogisticUnitID, typeof(int));
			SerializeTools.ValueAdd(info, "LockedReplLocationID", LockedReplLocationID, typeof(int));
			SerializeTools.ValueAdd(info, "LockedPutLocationID", LockedPutLocationID, typeof(int));
			SerializeTools.ValueAdd(info, "Data", Data, typeof(string));
			SerializeTools.ValueAdd(info, "BuildVersion", BuildVersion, typeof(string));
			SerializeTools.ValueAdd(info, "BuildDate", BuildDate, typeof(string));
			SerializeTools.ValueAdd(info, "ConnectionString", ConnectionString, typeof(string));
			SerializeTools.ValueAdd(info, "RFServer", RFServer, typeof(string));
			SerializeTools.ValueAdd(info, "DBName", DBName, typeof(string));
			SerializeTools.ValueAdd(info, "DBServer", DBServer, typeof(string));
			SerializeTools.ValueAdd(info, "LanguageID", LanguageID, typeof(int));
			SerializeTools.ValueAdd(info, "RightToLeft", RightToLeft, typeof(bool));
			SerializeTools.ValueAdd(info, "Identifier", Identifier, typeof(string));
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

	public RfWorkstation_3(SerializationInfo info, StreamingContext context)
	{
		ID = SerializeTools.ValueGet(info, "ID", 0);
		Program = SerializeTools.ValueGet(info, "Program");
		Username = SerializeTools.ValueGet(info, "Username");
		ClientIP = SerializeTools.ValueGet(info, "ClientIP");
		LogonDate = SerializeTools.ValueGet(info, "LogonDate");
		LogisticSiteID = SerializeTools.ValueGet(info, "LogisticSiteID", 0);
		LogisticUnitID = SerializeTools.ValueGet(info, "LogisticUnitID", 0);
		LockedReplLocationID = SerializeTools.ValueGet(info, "LockedReplLocationID", 0);
		LockedPutLocationID = SerializeTools.ValueGet(info, "LockedPutLocationID", 0);
		Data = SerializeTools.ValueGet<string[]>(info, "Data", null);
		BuildVersion = SerializeTools.ValueGet(info, "BuildVersion");
		BuildDate = SerializeTools.ValueGet(info, "BuildDate");
		ConnectionString = SerializeTools.ValueGet(info, "ConnectionString");
		RFServer = SerializeTools.ValueGet(info, "RFServer");
		DBName = SerializeTools.ValueGet(info, "DBName");
		DBServer = SerializeTools.ValueGet(info, "DBServer");
		LanguageID = SerializeTools.ValueGet(info, "LanguageID", 0);
		RightToLeft = SerializeTools.ValueGet(info, "RightToLeft", defaultValue: false);
		Identifier = SerializeTools.ValueGet(info, "Identifier");
		Serialize_New(info, context);
	}
}
