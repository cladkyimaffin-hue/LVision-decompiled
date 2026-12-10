using System;
using System.IO;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class WsIO
{
	public bool CopyRemoteFile(ILVisionForm frm, string remoteFileName, string localFileName, bool CopyAlways = false, bool IgnoreError = false)
	{
		bool result;
		try
		{
			bool flag = true;
			IRemoteConfig remoteConfig = default;
			DateTime dateTime;
			if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
			{
				remoteConfig = (IRemoteConfig)Activator.GetObject(typeof(IRemoteConfig), "tcp://" + frm.RemoteMachine + ":" + frm.RemoteTcpPort + "/LVISION/RemoteConfig");
				dateTime = remoteConfig.ReadFileLastWriteTime(remoteFileName);
			}
			else
			{
				dateTime = File.GetLastWriteTime(remoteFileName);
			}
			if (!CopyAlways && File.Exists(localFileName))
			{
				if (File.GetLastWriteTime(localFileName).Subtract(dateTime).Minutes < 0)
				{
					File.Delete(localFileName);
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				byte[] array = default;
				if ((Operators.CompareString(frm.RemoteMachine, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(frm.RemoteTcpPort, string.Empty, TextCompare: false) != 0))
				{
					array = remoteConfig.ReadFileData(remoteFileName);
				}
				else
				{
					FileStream fileStream = new FileStream(remoteFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					if (fileStream != null)
					{
						BinaryReader binaryReader = new BinaryReader(fileStream);
						array = binaryReader.ReadBytes(checked((int)fileStream.Length));
						binaryReader.Close();
						fileStream.Close();
					}
				}
				if (array != null)
				{
					FileStream fileStream2 = new FileStream(localFileName, FileMode.CreateNew);
					BinaryWriter binaryWriter = new BinaryWriter(fileStream2);
					binaryWriter.Write(array);
					binaryWriter.Close();
					fileStream2.Close();
					File.SetLastWriteTime(localFileName, dateTime);
				}
			}
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (!IgnoreError)
			{
				throw;
			}
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
		return result;
	}
}
