using System;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class ValidateLicenseArgs : ISerializable
{
	public string Identifier;

	public int Id;

	public string Key;

	public string Activation;

	public string DBName;

	public string DBServer;

	[OptionalField]
	private DateTime _Expire;

	public DateTime Expire
	{
		get
		{
			return _Expire;
		}
		set
		{
			_Expire = value;
		}
	}

	public ValidateLicenseArgs()
	{
		_Expire = new DateTime(0L);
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
			SerializeTools.ValueAdd(info, "Identifier", Identifier, typeof(string));
			SerializeTools.ValueAdd(info, "Id", Id, typeof(int));
			SerializeTools.ValueAdd(info, "Key", Key, typeof(string));
			SerializeTools.ValueAdd(info, "Activation", Activation, typeof(string));
			SerializeTools.ValueAdd(info, "DBName", DBName, typeof(string));
			SerializeTools.ValueAdd(info, "DBServer", DBServer, typeof(string));
			SerializeTools.ValueAdd(info, "Expire", Expire, typeof(DateTime));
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

	public ValidateLicenseArgs(SerializationInfo info, StreamingContext context)
	{
		_Expire = new DateTime(0L);
		Identifier = SerializeTools.ValueGet(info, "Identifier");
		Id = SerializeTools.ValueGet(info, "Id", 0);
		Key = SerializeTools.ValueGet(info, "Key");
		Activation = SerializeTools.ValueGet(info, "Activation");
		DBName = SerializeTools.ValueGet(info, "DBName");
		DBServer = SerializeTools.ValueGet(info, "DBServer");
		Expire = SerializeTools.ValueGet(info, "Expire", DateTime.MinValue);
		Serialize_New(info, context);
	}
}
