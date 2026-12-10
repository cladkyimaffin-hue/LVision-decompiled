using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class CParameters_NEW : ConcurrentDictionary<string, object>
{
	// C# has no syntax for parameterized property 'ItemInteger'.
	public int get_ItemInteger(object key)
	{
		object value = null;
		if (TryGetValue(key.ToString(), out value))
		{
			if (value == null || Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
			{
				return 0;
			}
			if (value is int)
			{
				return Conversions.ToInteger(value);
			}
			if (int.TryParse(value.ToString(), out var result))
			{
				return result;
			}
			return 0;
		}
		return 0;
	}

	// C# has no syntax for parameterized property 'ItemInteger'.
	public int get_ItemInteger(object key, int defaultvalue)
	{
		object value = null;
		if (TryGetValue(key.ToString(), out value))
		{
			if (value == null || Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
			{
				return defaultvalue;
			}
			if (value is int)
			{
				return Conversions.ToInteger(value);
			}
			if (int.TryParse(value.ToString(), out var result))
			{
				return result;
			}
			return defaultvalue;
		}
		return defaultvalue;
	}

	// C# has no syntax for parameterized property 'ItemString'.
	public string get_ItemString(object key)
	{
		object value = null;
		if (TryGetValue(key.ToString(), out value))
		{
			if (value == null || Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
			{
				return string.Empty;
			}
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}
		return string.Empty;
	}

	// C# has no syntax for parameterized property 'ItemString'.
	public string get_ItemString(object key, string defaultvalue)
	{
		object value = defaultvalue;
		if (TryGetValue(key.ToString(), out value))
		{
			if (value == null || Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
			{
				return defaultvalue;
			}
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}
		return defaultvalue;
	}

	public object this[object key]
	{
		get
		{
			object value = null;
			if (TryGetValue(key.ToString(), out value))
			{
				if (value == null || Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
				{
					return null;
				}
				return value;
			}
			return null;
		}
		set
		{
			AddOrUpdate(key.ToString(), RuntimeHelpers.GetObjectValue(value), [SpecialName] (string k, object v) => value);
		}
	}

	public bool Contains(string key)
	{
		return ContainsKey(key);
	}

	public void Remove(string key)
	{
		object value = null;
		TryRemove(key, out value);
	}

	public void Add(object key, object value)
	{
		AddOrUpdate(key.ToString(), RuntimeHelpers.GetObjectValue(value), [SpecialName] (string k, object v) => value);
	}
}
