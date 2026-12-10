using System.Drawing;
using System.IO;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Common;

public class CImage
{
	public static Image LoadFromFile(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return null;
		}
		return Image.FromFile(path);
	}

	public static byte[] ImageToByteArray(Image image)
	{
		if (image == null)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		image.Save(memoryStream, image.RawFormat);
		return memoryStream.ToArray();
	}
}
