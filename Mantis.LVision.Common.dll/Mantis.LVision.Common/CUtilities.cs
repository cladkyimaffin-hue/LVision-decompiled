using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CUtilities
{
	public static string Concatenate(params string[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in args)
		{
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}

	public static string Concatenate(char Separator, bool EndWithoutSeparator, params string[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in args)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(Separator);
		}
		checked
		{
			if (stringBuilder.Length > 0 && EndWithoutSeparator)
			{
				stringBuilder.Length--;
			}
			return stringBuilder.ToString();
		}
	}

	public static string Concatenate(params int[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int num in args)
		{
			stringBuilder.Append(num.ToString());
		}
		return stringBuilder.ToString();
	}

	public static string Concatenate(char Separator, bool EndWithoutSeparator, params int[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int num in args)
		{
			stringBuilder.Append(num.ToString());
			stringBuilder.Append(Separator);
		}
		checked
		{
			if (stringBuilder.Length > 0 && EndWithoutSeparator)
			{
				stringBuilder.Length--;
			}
			return stringBuilder.ToString();
		}
	}

	public static string Concatenate(char Separator, bool EndWithoutSeparator, params long[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (long num in args)
		{
			stringBuilder.Append(num.ToString());
			stringBuilder.Append(Separator);
		}
		checked
		{
			if (stringBuilder.Length > 0 && EndWithoutSeparator)
			{
				stringBuilder.Length--;
			}
			return stringBuilder.ToString();
		}
	}

	public static int LvwTag2Int32(LVListView.LVListViewItem poListViewItem)
	{
		return Conversions.ToInteger(Interaction.IIf(Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(poListViewItem.Tag)), Conversions.ToInteger(poListViewItem.Tag), 0));
	}

	public static string RowValue2String(DataRow dr, string psColumnName)
	{
		if (!dr.IsNull(psColumnName))
		{
			return Conversions.ToString(dr[psColumnName]);
		}
		return string.Empty;
	}

	public static int RowValue2Int32(DataRow dr, string psColumnName)
	{
		if (!dr.IsNull(psColumnName))
		{
			return Conversions.ToInteger(dr[psColumnName]);
		}
		return 0;
	}

	public static object RowValue(DataRow dr, string pscolumnName, object pDefaultValue = null)
	{
		if (dr == null)
		{
			return pDefaultValue;
		}
		if (!dr.IsNull(pscolumnName))
		{
			DataColumn dataColumn = dr.Table.Columns[pscolumnName];
			if ((object)dataColumn.DataType == typeof(int))
			{
				return Conversions.ToInteger(dr[pscolumnName]);
			}
			if ((object)dataColumn.DataType == typeof(string))
			{
				return Conversions.ToString(dr[pscolumnName]);
			}
			return dr[pscolumnName];
		}
		return pDefaultValue;
	}

	public static string Serialize(object o)
	{
		StringBuilder sb = new StringBuilder();
		StringWriter stringWriter = new StringWriter(sb);
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(o.GetType());
			xmlSerializer.Serialize(stringWriter, RuntimeHelpers.GetObjectValue(o));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "Error Serializing Object :" + o.GetType().ToString());
			ProjectData.ClearProjectError();
		}
		finally
		{
			stringWriter.Close();
		}
		return stringWriter.ToString();
	}

	public static object Deserialize(string pXMLString, Type pType)
	{
		if (Operators.CompareString(pXMLString, string.Empty, TextCompare: false) == 0)
		{
			return null;
		}
		StringReader stringReader = new StringReader(pXMLString);
		object objectValue = default;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(pType);
			objectValue = RuntimeHelpers.GetObjectValue(xmlSerializer.Deserialize(stringReader));
			stringReader.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, "Error Deserializing object:" + pType.ToString());
			ProjectData.ClearProjectError();
		}
		finally
		{
			stringReader.Close();
		}
		return objectValue;
	}

	public static object DeserializeEx(string pXMLString, Type pType)
	{
		if (Operators.CompareString(pXMLString, string.Empty, TextCompare: false) == 0)
		{
			return null;
		}
		StringReader stringReader = new StringReader(pXMLString);
		object objectValue;
		try
		{
			XmlSerializer xmlSerializer = new XmlSerializer(pType);
			objectValue = RuntimeHelpers.GetObjectValue(xmlSerializer.Deserialize(stringReader));
			stringReader.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
			stringReader.Close();
		}
		return objectValue;
	}

	public static string IsEmpty(string s, string sdefault = "0")
	{
		if (s.Length == 0)
		{
			return sdefault;
		}
		return s;
	}

	public static object IsFieldNull(object value, object defaultValue)
	{
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultValue;
		}
		return value;
	}

	public double ToDouble(string s)
	{
		if (Operators.CompareString(s, string.Empty, TextCompare: false) != 0)
		{
			string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			return double.Parse(s.Replace(",", numberDecimalSeparator).Replace(".", numberDecimalSeparator));
		}
		return 0.0;
	}
}
