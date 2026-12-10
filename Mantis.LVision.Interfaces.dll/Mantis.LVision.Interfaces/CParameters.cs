using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class CParameters : Hashtable
{
	// C# has no syntax for parameterized property 'ItemInteger'.
	public int get_ItemInteger(object key)
	{
		if (!base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
		{
			return 0;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(base[RuntimeHelpers.GetObjectValue(key)]);
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) || objectValue == null)
		{
			return 0;
		}
		if (objectValue is int)
		{
			return Conversions.ToInteger(objectValue);
		}
		int.TryParse(objectValue.ToString(), out var result);
		return result;
	}

	// C# has no syntax for parameterized property 'ItemInteger'.
	public int get_ItemInteger(object key, int defaultvalue)
	{
		if (!base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
		{
			return defaultvalue;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(base[RuntimeHelpers.GetObjectValue(key)]);
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) || objectValue == null)
		{
			return defaultvalue;
		}
		if (objectValue is int)
		{
			return Conversions.ToInteger(objectValue);
		}
		if (int.TryParse(objectValue.ToString(), out var result))
		{
			return result;
		}
		return defaultvalue;
	}

	// C# has no syntax for parameterized property 'ItemString'.
	public string get_ItemString(object key)
	{
		if (!base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
		{
			return string.Empty;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(base[RuntimeHelpers.GetObjectValue(key)]);
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) || objectValue == null)
		{
			return string.Empty;
		}
		return objectValue.ToString();
	}

	// C# has no syntax for parameterized property 'ItemString'.
	public string get_ItemString(object key, string defaultvalue)
	{
		if (!base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
		{
			return defaultvalue;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(base[RuntimeHelpers.GetObjectValue(key)]);
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) || objectValue == null)
		{
			return defaultvalue;
		}
		return objectValue.ToString();
	}

	public override object this[object key]
	{
		get
		{
			if (!base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
			{
				return null;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(base[RuntimeHelpers.GetObjectValue(key)]);
			if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) || objectValue == null)
			{
				return null;
			}
			return objectValue;
		}
		set
		{
			base[RuntimeHelpers.GetObjectValue(key)] = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public CParameters(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public CParameters()
	{
	}

	public override void Add(object key, object value)
	{
		try
		{
			if (base.ContainsKey(RuntimeHelpers.GetObjectValue(key)))
			{
				base[RuntimeHelpers.GetObjectValue(key)] = RuntimeHelpers.GetObjectValue(value);
			}
			else
			{
				base.Add(RuntimeHelpers.GetObjectValue(key), RuntimeHelpers.GetObjectValue(value));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			base[RuntimeHelpers.GetObjectValue(key)] = RuntimeHelpers.GetObjectValue(value);
			ProjectData.ClearProjectError();
		}
	}
}
