using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;
using LVMain.SendFileTo;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class LogUsers
{
	[Serializable]
	[XmlRoot("X1", Namespace = "http://rfcomm.exe/x1", IsNullable = true)]
	public class X1
	{
		[OptionalField]
		[XmlAttribute("db", Namespace = "http://rfcomm.exe/x1")]
		public string database;

		[OptionalField]
		[XmlAttribute("sv", Namespace = "http://rfcomm.exe/x1")]
		public string servername;

		[OptionalField]
		[XmlAttribute("dd", Namespace = "http://rfcomm.exe/x1")]
		public int day;

		[OptionalField]
		[XmlAttribute("dm", Namespace = "http://rfcomm.exe/x1")]
		public int month;

		[OptionalField]
		[XmlAttribute("dy", Namespace = "http://rfcomm.exe/x1")]
		public int year;

		[OptionalField]
		[XmlAttribute("us", Namespace = "http://rfcomm.exe/x1")]
		public int total;

		[OptionalField]
		[XmlAttribute("mx", Namespace = "http://rfcomm.exe/x1")]
		public int max;

		[OptionalField]
		[XmlAttribute("o", Namespace = "http://rfcomm.exe/x1")]
		public string other;

		[OptionalField]
		[XmlAttribute("h", Namespace = "http://rfcomm.exe/x1")]
		public string rfserver;
	}

	private class SendMailException : Exception
	{
		public SendMailException(Exception ex)
			: base(ex.Message, ex)
		{
		}
	}

	private static XmlSerializer _xm = null;

	public void XX(frmMainBase frm, string activation, string license)
	{
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (frm == null || frm.Remote == null)
			{
				return;
			}
			string text3 = "!@#$FSHkomBZZ_+)8nBHa8hhJgfr%5F$33D67hjk()^g^7HQ123%8hGbMkjhVnZ0(7Hgf^5#$";
			byte[] data = default;
			frm.Remote.OpenFile("Mantis.LVision.RFInternal.dll", ref data);
			if (data == null)
			{
				return;
			}
			try
			{
				byte[] data2 = default;
				frm.Remote.OpenFile("Mantis.LVision.RFConfig.dll", ref data2);
				if (data2 != null)
				{
					text2 = "Extra: " + Convert.ToBase64String(data2) + "\r\n";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					text = streamReader.ReadLine();
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || Operators.CompareString(text, "!@#$DFFIN{_+}{}:MSH!X)_(JSQKmqkk1(*1o)_!", TextCompare: false) != 0) ? string.Empty : streamReader.ReadToEnd());
					streamReader.Close();
				}
				memoryStream.Close();
			}
			try
			{
				using StreamWriter streamWriter = new StreamWriter(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt", append: false, Encoding.UTF8);
				streamWriter.Write("Activation: " + activation + "\r\nLicense: " + license + "\r\n\r\nInformation: " + text + "\r\n" + text2);
				streamWriter.Close();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				SendLicenceByMail("Activation: " + activation + "\r\nLicense: " + license + "\r\n\r\nInformation: " + text + "\r\n" + text2, "Mantis LVision License Key");
			}
			else
			{
				SendLicenceByMail("Activation: " + activation + "\r\nLicense: " + license + "\r\n" + text2, "Mantis LVision License Key");
			}
		}
		catch (SendMailException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SendMailException ex6 = ex5;
			try
			{
				if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt"))
				{
					using (new Process())
					{
						ProcessStartInfo processStartInfo = new ProcessStartInfo();
						processStartInfo.FileName = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt";
						Process.Start(processStartInfo);
					}
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			try
			{
				SendLicenceByMail("Activation: " + activation + "\r\nLicense: " + license + "\r\n\r\n", "Mantis LVision License Key");
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				try
				{
					if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt"))
					{
						using (new Process())
						{
							ProcessStartInfo processStartInfo2 = new ProcessStartInfo();
							processStartInfo2.FileName = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt";
							Process.Start(processStartInfo2);
						}
					}
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
	}

	private static void SendMail(string body, string subject)
	{
		try
		{
			MAPI mAPI = new MAPI();
			mAPI.AddRecipientTo("LicenseKeys@mantis.gr");
			mAPI.AddRecipientCC("info@mantis.gr");
			mAPI.SendMailPopup(subject, body);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new SendMailException(ex2);
		}
	}

	private static void SendLicenceByMail(string body, string subject)
	{
		try
		{
			MAPI mAPI = new MAPI();
			mAPI.AddRecipientTo("LicenseKeys@mantis.gr");
			if (ConfigurationManager.AppSettings.AllKeys.Contains("LicenseMailAddress"))
			{
				string text = ConfigurationManager.AppSettings["LicenseMailAddress"];
				if (!string.IsNullOrEmpty(text))
				{
					mAPI.AddRecipientTo(text);
				}
			}
			mAPI.AddRecipientCC("info@mantis.gr");
			if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt"))
			{
				mAPI.AddAttachment(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\LVision\\License.txt");
				mAPI.SendMailPopup(subject, "Licence Key");
			}
			else
			{
				mAPI.SendMailPopup(subject, body);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new SendMailException(ex2);
		}
	}

	public static string EncryptData(string Message, string passphrase)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] key = mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(passphrase));
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
		tripleDESCryptoServiceProvider.Key = key;
		tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
		tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
		byte[] bytes = uTF8Encoding.GetBytes(Message);
		byte[] inArray;
		try
		{
			ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateEncryptor();
			inArray = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
		}
		finally
		{
			tripleDESCryptoServiceProvider.Clear();
			mD5CryptoServiceProvider.Clear();
		}
		return Convert.ToBase64String(inArray);
	}

	public static string DecryptString(string Message, string passphrase)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] key = mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(passphrase));
		TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
		tripleDESCryptoServiceProvider.Key = key;
		tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
		tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
		byte[] array = Convert.FromBase64String(Message);
		byte[] bytes;
		try
		{
			ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateDecryptor();
			bytes = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		}
		finally
		{
			tripleDESCryptoServiceProvider.Clear();
			mD5CryptoServiceProvider.Clear();
		}
		return uTF8Encoding.GetString(bytes);
	}
}
