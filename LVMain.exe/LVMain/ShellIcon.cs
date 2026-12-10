using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace LVMain;

public class ShellIcon
{
	public struct SHFILEINFO
	{
		public IntPtr hIcon;

		public IntPtr iIcon;

		public long dwAttributes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szDisplayName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string szTypeName;
	}

	private class Win32
	{
		public const long SHGFI_ICON = 256L;

		public const long SHGFI_LARGEICON = 0L;

		public const long SHGFI_SMALLICON = 1L;

		[DllImport("shell32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SHGetFileInfo(string pszPath, int dwFileAttributes, ref SHFILEINFO psfi, int cbFileInfo, int uFlags);

		[DllImport("User32.dll")]
		public static extern int DestroyIcon(IntPtr hIcon);
	}

	static ShellIcon()
	{
	}

	public static Icon GetSmallIcon(string fileName)
	{
		return GetIcon(fileName, 1L);
	}

	public static Icon GetLargeIcon(string fileName)
	{
		return GetIcon(fileName, 0L);
	}

	private static Icon GetIcon(string fileName, long flags)
	{
		SHFILEINFO psfi = default;
		IntPtr intPtr = Win32.SHGetFileInfo(fileName, 0, ref psfi, Marshal.SizeOf(psfi), checked((int)(0x100 | flags)));
		Icon result = (Icon)Icon.FromHandle(psfi.hIcon).Clone();
		Win32.DestroyIcon(psfi.hIcon);
		return result;
	}
}
