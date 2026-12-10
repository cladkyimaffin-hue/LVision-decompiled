using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;

namespace Mantis.LVision.Interfaces;

public class BinaryFormatterVision
{
	public static object Deserialize(Stream stream)
	{
		stream.Seek(0L, SeekOrigin.Begin);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		return binaryFormatter.Deserialize(stream);
	}

	public static object Deserialize(MemoryStream s, FormatterTypeStyle TypeFormat)
	{
		s.Seek(0L, SeekOrigin.Begin);
		BinaryFormatter binaryFormatter = new BinaryFormatter
		{
			TypeFormat = TypeFormat
		};
		return binaryFormatter.Deserialize(s);
	}

	public static void Serialize(Stream serializationStream, object graph)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(serializationStream, RuntimeHelpers.GetObjectValue(graph));
	}

	public static void Serialize(Stream serializationStream, object graph, FormatterTypeStyle TypeFormat)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter
		{
			TypeFormat = TypeFormat
		};
		binaryFormatter.Serialize(serializationStream, RuntimeHelpers.GetObjectValue(graph));
	}
}
