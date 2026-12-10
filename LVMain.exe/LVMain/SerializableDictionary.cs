using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

[XmlRoot("dictionary")]
public class SerializableDictionary<TValue> : Dictionary<string, TValue>, IXmlSerializable
{
	public XmlSchema GetSchema()
	{
		return null;
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetSchema
		return this.GetSchema();
	}

	public void ReadXml(XmlReader reader)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TValue));
		bool isEmptyElement = reader.IsEmptyElement;
		try
		{
			reader.Read();
			if (!isEmptyElement)
			{
				while (reader.NodeType != XmlNodeType.EndElement)
				{
					string attribute = reader.GetAttribute("key");
					reader.ReadStartElement("Item");
					TValue value = Conversions.ToGenericParameter<TValue>(xmlSerializer.Deserialize(reader));
					Add(attribute, value);
					reader.ReadEndElement();
					reader.MoveToContent();
				}
				reader.ReadEndElement();
			}
		}
		finally
		{
			xmlSerializer = null;
		}
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReadXml
		this.ReadXml(reader);
	}

	public void WriteXml(XmlWriter writer)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TValue));
		try
		{
			foreach (string key in Keys)
			{
				writer.WriteStartElement("Item");
				writer.WriteStartAttribute("key");
				writer.WriteString(key.ToString());
				writer.WriteEndAttribute();
				TValue val = base[key];
				xmlSerializer.Serialize(writer, val);
				writer.WriteEndElement();
			}
		}
		finally
		{
			xmlSerializer = null;
		}
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		//ILSpy generated this explicit interface implementation from .override directive in WriteXml
		this.WriteXml(writer);
	}
}
