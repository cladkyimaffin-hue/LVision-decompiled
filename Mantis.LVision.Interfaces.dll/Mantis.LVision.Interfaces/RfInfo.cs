using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class RfInfo : ISerializable
{
	public int Id;

	public string UserName;

	public int UserId;

	public string Screen;

	public string Host;

	public int DomainId;

	public int LogisticSiteId;

	public string FormName;

	public int ClarkId;

	public int SessionId;

	public int DepositorId;

	public string LogonDateTime;

	public int SplitColumn;

	public int Columns;

	public int Rows;

	public string IP;

	public int CodePage;

	public int Movements;

	public double TotalTime;

	public RfStatistics Statistics;

	public string RFServer;

	public int LanguageID;

	public bool RightToLeft;

	public string Identifier;

	public RfInfo()
	{
		Statistics = new RfStatistics();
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
			SerializeTools.ValueAdd(info, "Id", Id, typeof(int));
			SerializeTools.ValueAdd(info, "UserName", UserName, typeof(string));
			SerializeTools.ValueAdd(info, "UserId", UserId, typeof(int));
			SerializeTools.ValueAdd(info, "Screen", Screen, typeof(string));
			SerializeTools.ValueAdd(info, "Host", Host, typeof(string));
			SerializeTools.ValueAdd(info, "DomainId", DomainId, typeof(int));
			SerializeTools.ValueAdd(info, "LogisticSiteId", LogisticSiteId, typeof(int));
			SerializeTools.ValueAdd(info, "FormName", FormName, typeof(string));
			SerializeTools.ValueAdd(info, "ClarkId", ClarkId, typeof(int));
			SerializeTools.ValueAdd(info, "SessionId", SessionId, typeof(int));
			SerializeTools.ValueAdd(info, "DepositorId", DepositorId, typeof(int));
			SerializeTools.ValueAdd(info, "LogonDateTime", LogonDateTime, typeof(string));
			SerializeTools.ValueAdd(info, "SplitColumn", SplitColumn, typeof(int));
			SerializeTools.ValueAdd(info, "Columns", Columns, typeof(int));
			SerializeTools.ValueAdd(info, "Rows", Rows, typeof(int));
			SerializeTools.ValueAdd(info, "IP", IP, typeof(string));
			SerializeTools.ValueAdd(info, "CodePage", CodePage, typeof(int));
			SerializeTools.ValueAdd(info, "Movements", Movements, typeof(int));
			SerializeTools.ValueAdd(info, "TotalTime", TotalTime, typeof(double));
			SerializeTools.ValueAdd(info, "Statistics", Statistics, typeof(RfStatistics));
			SerializeTools.ValueAdd(info, "RFServer", RFServer, typeof(string));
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

	public RfInfo(SerializationInfo info, StreamingContext context)
	{
		Statistics = new RfStatistics();
		Id = SerializeTools.ValueGet(info, "Id", 0);
		UserName = SerializeTools.ValueGet(info, "UserName");
		UserId = SerializeTools.ValueGet(info, "UserId", 0);
		Screen = SerializeTools.ValueGet(info, "Screen");
		Host = SerializeTools.ValueGet(info, "Host");
		DomainId = SerializeTools.ValueGet(info, "DomainId", 0);
		LogisticSiteId = SerializeTools.ValueGet(info, "LogisticSiteId", 0);
		FormName = SerializeTools.ValueGet(info, "FormName");
		ClarkId = SerializeTools.ValueGet(info, "ClarkId", 0);
		SessionId = SerializeTools.ValueGet(info, "SessionId", 0);
		DepositorId = SerializeTools.ValueGet(info, "DepositorId", 0);
		LogonDateTime = SerializeTools.ValueGet(info, "LogonDateTime");
		SplitColumn = SerializeTools.ValueGet(info, "SplitColumn", 0);
		Columns = SerializeTools.ValueGet(info, "Columns", 0);
		Rows = SerializeTools.ValueGet(info, "Rows", 0);
		IP = SerializeTools.ValueGet(info, "IP");
		CodePage = SerializeTools.ValueGet(info, "CodePage", 0);
		Movements = SerializeTools.ValueGet(info, "Movements", 0);
		TotalTime = SerializeTools.ValueGet(info, "TotalTime", 0.0);
		Statistics = SerializeTools.ValueGet<RfStatistics>(info, "Statistics", null);
		RFServer = SerializeTools.ValueGet(info, "RFServer");
		LanguageID = SerializeTools.ValueGet(info, "LanguageID", 0);
		RightToLeft = SerializeTools.ValueGet(info, "RightToLeft", defaultValue: false);
		Identifier = SerializeTools.ValueGet(info, "Identifier");
		Serialize_New(info, context);
	}
}
