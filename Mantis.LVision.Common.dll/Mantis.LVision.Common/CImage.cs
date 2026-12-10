using System.Drawing;
using System.IO;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Common;

public class CImage
{
	public static byte[] SerializeImage(Image img)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatterVision.Serialize(memoryStream, img);
		byte[] result = memoryStream.ToArray();
		memoryStream.Close();
		return result;
	}

	public static Image DeserializeImage(byte[] data)
	{
		MemoryStream memoryStream = new MemoryStream(data);
		Image result = (Image)BinaryFormatterVision.Deserialize(memoryStream);
		memoryStream.Close();
		return result;
	}
}
