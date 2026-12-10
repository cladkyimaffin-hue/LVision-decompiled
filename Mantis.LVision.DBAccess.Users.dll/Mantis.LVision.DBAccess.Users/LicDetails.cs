using System;
using System.IO;
using System.IO.IsolatedStorage;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

[Serializable]
[XmlType(Namespace = "http://www.mantis.gr/lvisionlic/2")]
[XmlRoot("LicDetails", Namespace = "http://www.mantis.gr/lvisionlic/2", IsNullable = false)]
public class LicDetails
{
	public string uqr_Name;

	public string uqr_Data;

	public string sys_UserFormDesignDefaults;

	public string sys_UserDefaultFavorites;

	public string sys_UserDefaultLinks;

	public string wsc_URL;

	public string wsc_Category;

	private static readonly byte[] _entropy = new byte[16]
	{
		4, 5, 1, 2, 8, 19, 34, 66, 28, 5,
		16, 11, 12, 29, 4, 7
	};

	private static XmlSerializer xxx = new XmlSerializer(typeof(LicDetails));

	public void Write(string HardwareID)
	{
		string path = HardwareID + ".lic";
		IsolatedStorageFile store = IsolatedStorageFile.GetStore(IsolatedStorageScope.User | IsolatedStorageScope.Assembly, null, null);
		using MemoryStream memoryStream = new MemoryStream();
		xxx.Serialize(memoryStream, this);
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		byte[] array = Protect(buffer, _entropy);
		using IsolatedStorageFileStream isolatedStorageFileStream = new IsolatedStorageFileStream(path, FileMode.Create, store);
		isolatedStorageFileStream.Write(array, 0, array.Length);
		isolatedStorageFileStream.Close();
	}

	private byte[] Unprotect(byte[] fb, byte[] entropy)
	{
		return ProtectedData.Unprotect(fb, entropy, DataProtectionScope.LocalMachine);
	}

	private byte[] Protect(byte[] fb, byte[] entropy)
	{
		return ProtectedData.Protect(fb, entropy, DataProtectionScope.LocalMachine);
	}

	public void Open(string HardwareID)
	{
		string path = HardwareID + ".lic";
		IsolatedStorageFile store;
		try
		{
			store = IsolatedStorageFile.GetStore(IsolatedStorageScope.User | IsolatedStorageScope.Assembly, null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		byte[] array = null;
		using IsolatedStorageFileStream isolatedStorageFileStream = new IsolatedStorageFileStream(path, FileMode.Open, store);
		if (isolatedStorageFileStream.Length > 0)
		{
			Array.Resize(ref array, Convert.ToInt32(isolatedStorageFileStream.Length));
			isolatedStorageFileStream.Read(array, 0, Convert.ToInt32(isolatedStorageFileStream.Length));
			isolatedStorageFileStream.Close();
			byte[] buffer;
			try
			{
				buffer = Unprotect(array, _entropy);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw;
			}
			using MemoryStream stream = new MemoryStream(buffer);
			object objectValue = RuntimeHelpers.GetObjectValue(xxx.Deserialize(stream));
			sys_UserDefaultFavorites = ((LicDetails)objectValue).sys_UserDefaultFavorites;
			sys_UserDefaultLinks = ((LicDetails)objectValue).sys_UserDefaultLinks;
			sys_UserFormDesignDefaults = ((LicDetails)objectValue).sys_UserFormDesignDefaults;
			uqr_Data = ((LicDetails)objectValue).uqr_Data;
			uqr_Name = ((LicDetails)objectValue).uqr_Name;
			wsc_Category = ((LicDetails)objectValue).wsc_Category;
			wsc_URL = ((LicDetails)objectValue).wsc_URL;
			return;
		}
		isolatedStorageFileStream.Close();
	}
}
