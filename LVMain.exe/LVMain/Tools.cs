using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

internal class Tools
{
	private struct SHFILEINFO
	{
		public IntPtr hIcon;

		public int iIcon;

		public long dwAttributes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szDisplayName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string szTypeName;
	}

	private const int SHGFI_ICON = 256;

	private const int SHGFI_SMALLICON = 1;

	private const int SHGFI_LARGEICON = 0;

	private const int SHGFI_USEFILEATTRIBUTES = 16;

	internal static byte[] SerializeImage(Image img)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatterVision.Serialize(memoryStream, img);
		byte[] result = memoryStream.ToArray();
		memoryStream.Close();
		return result;
	}

	internal static Image DeserializeImage(byte[] data)
	{
		MemoryStream memoryStream = default;
		Image result = default;
		try
		{
			memoryStream = new MemoryStream(data);
			if (memoryStream.Length > 1)
			{
				result = (Image)BinaryFormatterVision.Deserialize(memoryStream);
			}
		}
		catch (SerializationException ex)
		{
			ProjectData.SetProjectError(ex);
			SerializationException ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		finally
		{
			memoryStream.Close();
		}
		return result;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int DestroyIcon(IntPtr hIcon);

	[DllImport("shell32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SHGetFileInfo(string pszPath, int dwFileAttributes, ref SHFILEINFO psfi, int cbFileInfo, int uFlags);

	internal static Image LoadIcon(string filename)
	{
		bool expression = File.Exists(filename);
		SHFILEINFO psfi = new SHFILEINFO
		{
			szDisplayName = new string('\0', 260),
			szTypeName = new string('\0', 80)
		};
		IntPtr intPtr = SHGetFileInfo(filename, Conversions.ToInteger(Interaction.IIf(expression, 128, 16)), ref psfi, Marshal.SizeOf(psfi), 273);
		Icon icon = default;
		try
		{
			icon = Icon.FromHandle(psfi.hIcon);
			icon = (Icon)icon.Clone();
			DestroyIcon(psfi.hIcon);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		return icon?.ToBitmap();
	}
}
