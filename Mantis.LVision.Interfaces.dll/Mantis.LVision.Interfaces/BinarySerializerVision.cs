using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Soap;
using System.Threading;

namespace Mantis.LVision.Interfaces;

public class BinarySerializerVision
{
	public static object Deserialize(Stream stream)
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			stream.Seek(0L, SeekOrigin.Begin);
			SoapFormatter soapFormatter = new SoapFormatter
			{
				TypeFormat = FormatterTypeStyle.TypesAlways,
				AssemblyFormat = FormatterAssemblyStyle.Full
			};
			return soapFormatter.Deserialize(stream);
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	public static void Serialize(Stream serializationStream, object graph)
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			SoapFormatter soapFormatter = new SoapFormatter();
			soapFormatter.Serialize(serializationStream, RuntimeHelpers.GetObjectValue(graph));
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	public static object Deserialize(MemoryStream stream, FormatterTypeStyle TypeFormat)
	{
		stream.Seek(0L, SeekOrigin.Begin);
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return Deserialize(memoryStream);
	}

	public static void Serialize(Stream serializationStream, object graph, FormatterTypeStyle TypeFormat)
	{
		Serialize(serializationStream, RuntimeHelpers.GetObjectValue(graph));
	}
}
