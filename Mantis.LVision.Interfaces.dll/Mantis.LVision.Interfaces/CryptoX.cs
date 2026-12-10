using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class CryptoX
{
	private enum EncryptionMethod
	{
		BlockEncryption = 1,
		StreamEncryption
	}

	private enum CryptoErrors
	{
		ErrorAquiringContext = -2147220448,
		ErrorCreatingHash,
		ErrorCreatingHashData,
		ErrorDerivingKey,
		ErrorEncryptingData,
		ErrorDecryptingData,
		ErrorInvalidHexString,
		ErrorMissingParameter,
		ErrorBadEncryptionType
	}

	private const string ERROR_AQUIRING_CONTEXT = "Could not acquire context";

	private const string ERROR_CREATING_HASH = "Could not create hash";

	private const string ERROR_CREATING_HASH_DATA = "Could not create hash data";

	private const string ERROR_DERIVING_KEY = "Could not derive key";

	private const string ERROR_ENCRYPTING_DATA = "Could not encrypt data";

	private const string ERROR_DECRYPTING_DATA = "Could not decrypt data";

	private const string ERROR_INVALID_HEX_STRING = "Not a valid hex string";

	private const string ERROR_MISSING_PARAMETER = "Both a string and a key are required";

	private const string ERROR_BAD_ENCRYPTION_TYPE = "Invalid encryption type specified";

	private const string CRYPTO_PROVIDER = "Microsoft Base Cryptographic Provider v1.0";

	private const long CRYPT_VERIFYCONTEXT = -268435456L;

	private const long PROV_RSA_FULL = 1L;

	private const long ALG_CLASS_HASH = 32768L;

	private const long ALG_TYPE_ANY = 0L;

	private const long ALG_SID_MD5 = 3L;

	private const long CALG_MD5 = 32771L;

	private const long CRYPT_NO_SALT = 16L;

	private const long ALG_CLASS_DATA_ENCRYPT = 24576L;

	private const long ALG_TYPE_BLOCK = 1536L;

	private const long ALG_TYPE_STREAM = 2048L;

	private const long ALG_SID_RC2 = 2L;

	private const long ALG_SID_RC4 = 1L;

	private const long CALG_RC2 = 26114L;

	private const long CALG_RC4 = 26625L;

	private string mErrorMsg;

	private string mEncrypted;

	private bool mAsHex;

	private EncryptionMethod mMethod;

	public string Keyword { get; set; }

	private string ErrorMsg
	{
		get
		{
			return mErrorMsg;
		}
		set
		{
			mErrorMsg = value;
		}
	}

	private string Encrypted
	{
		get
		{
			return mEncrypted;
		}
		set
		{
			mEncrypted = value;
		}
	}

	private EncryptionMethod Method
	{
		get
		{
			return mMethod;
		}
		set
		{
			mMethod = value;
		}
	}

	private bool AsHex
	{
		get
		{
			return mAsHex;
		}
		set
		{
			mAsHex = value;
		}
	}

	public CryptoX()
	{
		Keyword = "InternalKeyword_S))V#$";
		mAsHex = true;
		mMethod = EncryptionMethod.BlockEncryption;
	}

	private byte[] CreateMd5Hash(string input)
	{
		checked
		{
			using MD5 mD = MD5.Create();
			byte[] bytes = Encoding.ASCII.GetBytes(input);
			byte[] array = mD.ComputeHash(bytes);
			StringBuilder stringBuilder = new StringBuilder();
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				stringBuilder.Append(array[i].ToString("X2"));
			}
			return Encoding.UTF8.GetBytes(stringBuilder.ToString());
		}
	}

	public string EncryptNew(string text)
	{
		if (text != null && text.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			text = text.Substring("414E5F45434F5649554D5F434F4D50414E59".Length);
		}
		string input = ((Keyword == null || !Keyword.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? Keyword : Keyword.Substring("414E5F45434F5649554D5F434F4D50414E59".Length));
		byte[] rgbKey = CreateMd5Hash(input);
		using Aes aes = Aes.Create();
		KeySizes[] legalKeySizes = aes.LegalKeySizes;
		if (legalKeySizes != null && legalKeySizes.Length > 0)
		{
			aes.KeySize = aes.LegalKeySizes.Max([SpecialName] (KeySizes n) => n.MaxSize);
		}
		using ICryptoTransform transform = aes.CreateEncryptor(rgbKey, aes.IV);
		byte[] iV = aes.IV;
		foreach (byte b in iV)
		{
		}
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		using (StreamWriter streamWriter = new StreamWriter(stream))
		{
			streamWriter.Write(text);
		}
		byte[] iV2 = aes.IV;
		byte[] array = memoryStream.ToArray();
		byte[] array2 = new byte[checked(iV2.Length + array.Length - 1 + 1)];
		Buffer.BlockCopy(iV2, 0, array2, 0, iV2.Length);
		Buffer.BlockCopy(array, 0, array2, iV2.Length, array.Length);
		return "414E5F45434F5649554D5F434F4D50414E59" + ConvertStringToHex(Convert.ToBase64String(array2));
	}

	public string DecryptNew(string cipherText)
	{
		if (cipherText != null && cipherText.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			cipherText = cipherText.Substring("414E5F45434F5649554D5F434F4D50414E59".Length);
		}
		string input = ((Keyword == null || !Keyword.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? Keyword : Keyword.Substring("414E5F45434F5649554D5F434F4D50414E59".Length));
		string sText = cipherText;
		byte[] bytesOut = null;
		cipherText = ConvertStringFromHex(sText, ref bytesOut);
		byte[] rgbKey = CreateMd5Hash(input);
		byte[] array = Convert.FromBase64String(cipherText);
		byte[] array2 = new byte[16];
		checked
		{
			byte[] array3 = new byte[array.Length - array2.Length - 1 + 1];
			Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
			Buffer.BlockCopy(array, array2.Length, array3, 0, array.Length - array2.Length);
			using Aes aes = Aes.Create();
			KeySizes[] legalKeySizes = aes.LegalKeySizes;
			if (legalKeySizes != null && legalKeySizes.Length > 0)
			{
				aes.KeySize = aes.LegalKeySizes.Max([SpecialName] (KeySizes n) => n.MaxSize);
			}
			using ICryptoTransform transform = aes.CreateDecryptor(rgbKey, array2);
			using MemoryStream stream = new MemoryStream(array3);
			using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
			using StreamReader streamReader = new StreamReader(stream2);
			return streamReader.ReadToEnd();
		}
	}

	public static string ConvertStringToHex(string sText)
	{
		string text = string.Empty;
		int num = Strings.Len(sText);
		for (int i = 1; i <= num; i = checked(i + 1))
		{
			string text2 = Conversion.Hex(Strings.Asc(Strings.Mid(sText, i, 1)));
			if (Strings.Len(text2) == 1)
			{
				text2 = "0" + text2;
			}
			text += text2;
		}
		return text;
	}

	public static string ConvertStringFromHex(string sText, [Optional][DefaultParameterValue(null)] ref byte[] bytesOut)
	{
		string text = "";
		int num = Strings.Len(sText);
		if (num % 2 != 0)
		{
			return string.Empty;
		}
		int num2 = num;
		checked
		{
			for (int i = 1; i <= num2; i++)
			{
				string left = Strings.Mid(sText, i, 1);
				if ((Operators.CompareString(left, "0", TextCompare: false) < 0 || Operators.CompareString(left, "9", TextCompare: false) > 0) && (Operators.CompareString(left, "A", TextCompare: false) < 0 || Operators.CompareString(left, "F", TextCompare: false) > 0))
				{
					return string.Empty;
				}
			}
			bytesOut = null;
			int num3 = num;
			for (int i = 1; i <= num3; i += 2)
			{
				int value = Conversions.ToInteger("&H" + Strings.Mid(sText, i, 2));
				if (bytesOut == null)
				{
					bytesOut = new byte[1];
				}
				else
				{
					bytesOut = (byte[])Utils.CopyArray(bytesOut, new byte[Microsoft.VisualBasic.Information.UBound(bytesOut) + 1 + 1]);
				}
				bytesOut[Microsoft.VisualBasic.Information.UBound(bytesOut)] = Convert.ToByte(value);
			}
			return Encoding.GetEncoding(1253).GetString(bytesOut);
		}
	}

	public string Decrypt(string Encrypted)
	{
		byte[] bytesOut = null;
		if (Encrypted != null && Encrypted.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			return DecryptNew(Encrypted);
		}
		ErrorMsg = "";
		if ((Method != EncryptionMethod.BlockEncryption) & (Method != EncryptionMethod.StreamEncryption))
		{
			ErrorMsg = Conversions.ToString(-2147220440) + ": Crypto.Decrypt - Invalid encryption type specified";
			return string.Empty;
		}
		if (Operators.CompareString(Encrypted, "", TextCompare: false) == 0 || Operators.CompareString(Keyword, "", TextCompare: false) == 0)
		{
			ErrorMsg = Conversions.ToString(-2147220441) + ": Crypto.Decrypt - Both a string and a key are required";
			return string.Empty;
		}
		if (AsHex)
		{
			Encrypted = ConvertStringFromHex(Encrypted, ref bytesOut);
		}
		return EncryptDecrypt(Encrypted, Keyword, bEncrypt: false, Method, bytesOut);
	}

	public string Encrypt(string RawData)
	{
		if (RawData != null && RawData.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			return EncryptNew(RawData);
		}
		ErrorMsg = "";
		Encrypted = "";
		if ((Method != EncryptionMethod.BlockEncryption) & (Method != EncryptionMethod.StreamEncryption))
		{
			ErrorMsg = Conversions.ToString(-2147220440) + ": Crypto.Encrypt - Invalid encryption type specified";
			return string.Empty;
		}
		if (Operators.CompareString(RawData, "", TextCompare: false) == 0 || Operators.CompareString(Keyword, "", TextCompare: false) == 0)
		{
			ErrorMsg = Conversions.ToString(-2147220441) + ": Crypto.Encrypt - Both a string and a key are required";
			return string.Empty;
		}
		string text = EncryptDecrypt(RawData, Keyword, bEncrypt: true, Method);
		if (AsHex)
		{
			return ConvertStringToHex(text);
		}
		return text;
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptAcquireContext(ref IntPtr phProv, string pszContainer, string pszProvider, uint dwProvType, int dwFlags);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptCreateHash(IntPtr hProv, int algid, IntPtr hKey, uint dwFlags, ref IntPtr phHash);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptDeriveKey(IntPtr hProv, int algid, IntPtr hBaseData, uint dwFlags, ref IntPtr phKey);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptDestroyHash(IntPtr hHash);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptDestroyKey(IntPtr hKey);

	[DllImport("advapi32.dll", EntryPoint = "CryptEncrypt", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptEncryptByte(IntPtr hkey, IntPtr hHash, [MarshalAs(UnmanagedType.Bool)] bool final, int flags, byte[] data, ref int dataLen, int bufferlen);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptEncrypt(long hKey, long hHash, long Final, long dwFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pbData, ref long pdwDataLen, long dwBufLen);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptDecrypt(long hKey, long hHash, long Final, long dwFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pbData, ref long pdwDataLen);

	[DllImport("advapi32.dll", EntryPoint = "CryptDecrypt", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptDecryptByte(IntPtr hKey, IntPtr hHash, [MarshalAs(UnmanagedType.Bool)] bool final, uint dwFlags, byte[] pbData, ref int pdwDataLen);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptHashData(IntPtr hHash, byte[] pbData, int dwDataLen, uint dwFlags);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CryptReleaseContext(IntPtr hProv, uint dwFlags);

	private string EncryptDecrypt(string sText, string sKeyRoot, bool bEncrypt, EncryptionMethod Method, byte[] b = null)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		checked
		{
			try
			{
				IntPtr phProv = default;
				num = Convert.ToInt64(CryptAcquireContext(ref phProv, null, "Microsoft Base Cryptographic Provider v1.0", 1u, -268435456));
				num4 = phProv.ToInt64();
				if (num == 0)
				{
					string text = Marshal.GetLastWin32Error().ToString("X");
					ErrorMsg = string.Format("{0} {1}: Crypto.Class_Initialize - {2} {3}]", DateAndTime.Now, CryptoErrors.ErrorAquiringContext, "Could not acquire context", text);
					throw new Exception(ErrorMsg);
				}
				Method = EncryptionMethod.BlockEncryption;
				AsHex = true;
				IntPtr phHash = default;
				num = Convert.ToInt64(CryptCreateHash(new IntPtr(num4), 32771, IntPtr.Zero, 0u, ref phHash));
				num2 = phHash.ToInt64();
				if (num == 0)
				{
					string text2 = Marshal.GetLastWin32Error().ToString("X");
					ErrorMsg = string.Format("{0} {1}: Crypto.EncryptDecrypt - {2} {3}", DateAndTime.Now, CryptoErrors.ErrorCreatingHash, "Could not create hash", text2);
					throw new Exception(ErrorMsg);
				}
				long num5 = Strings.Len(sKeyRoot);
				num = Convert.ToInt64(CryptHashData(new IntPtr(num2), Encoding.ASCII.GetBytes(sKeyRoot), sKeyRoot.Length, 0u));
				if (num == 0)
				{
					string text3 = Marshal.GetLastWin32Error().ToString("X");
					ErrorMsg = string.Format("{0} {1}: Crypto.EncryptDecrypt - {2} {3}", DateAndTime.Now, CryptoErrors.ErrorCreatingHashData, "Could not create hash data", text3);
					throw new Exception(ErrorMsg);
				}
				long num6 = ((Method != EncryptionMethod.BlockEncryption) ? 26625 : 26114);
				uint dwFlags = 16u;
				IntPtr phKey = default;
				num = Convert.ToInt64(CryptDeriveKey(new IntPtr(num4), (int)num6, new IntPtr(num2), dwFlags, ref phKey));
				if (num == 0)
				{
					string text4 = Marshal.GetLastWin32Error().ToString("X");
					ErrorMsg = string.Format("{0} {1}: Crypto.EncryptDecrypt - {2} {3}", DateAndTime.Now, CryptoErrors.ErrorDerivingKey, "Could not derive key", text4);
					throw new Exception(ErrorMsg);
				}
				num3 = phKey.ToInt64();
				int pdwDataLen = Strings.Len(sText);
				if (bEncrypt)
				{
					b = Encoding.GetEncoding(1253).GetBytes(sText);
					pdwDataLen = b.Length;
					int dataLen = pdwDataLen;
					num = Convert.ToInt64(CryptEncryptByte(phKey, IntPtr.Zero, Convert.ToBoolean(1), 0, null, ref pdwDataLen, dataLen));
					if (num == 0)
					{
						string text5 = Marshal.GetLastWin32Error().ToString("X");
						ErrorMsg = string.Format("{0} {1}: Crypto.EncryptDecrypt - {2} {3}", DateAndTime.Now, CryptoErrors.ErrorEncryptingData, "Could not encrypt data", text5);
						throw new Exception(ErrorMsg);
					}
					b = (byte[])Utils.CopyArray(b, new byte[pdwDataLen - 1 + 1]);
					num = Convert.ToInt64(CryptEncryptByte(phKey, IntPtr.Zero, Convert.ToBoolean(1), 0, b, ref dataLen, pdwDataLen));
					if (num == 0)
					{
						string text6 = Marshal.GetLastWin32Error().ToString("X");
						ErrorMsg = string.Format("{0} {1}: Crypto.EncryptDecrypt - {2} {3}", DateAndTime.Now, CryptoErrors.ErrorEncryptingData, "Could not encrypt data", text6);
						throw new Exception(ErrorMsg);
					}
					sText = Encoding.GetEncoding(1253).GetString(b);
				}
				else
				{
					if (b != null)
					{
						pdwDataLen = b.Length;
						num = Convert.ToInt64(CryptDecryptByte(phKey, IntPtr.Zero, Convert.ToBoolean(1), 0u, b, ref pdwDataLen));
						if (num != 0)
						{
							byte[] array = new byte[pdwDataLen - 1 + 1];
							Array.Copy(b, array, pdwDataLen);
							sText = Encoding.GetEncoding(1253).GetString(array);
						}
					}
					else
					{
						long hKey = num3;
						long hHash = 0L;
						long final = 1L;
						long dwFlags2 = 0L;
						long pdwDataLen2 = Convert.ToInt64(pdwDataLen);
						num = CryptDecrypt(hKey, hHash, final, dwFlags2, ref sText, ref pdwDataLen2);
						if (num != 0)
						{
							sText = Strings.Left(sText, pdwDataLen);
						}
					}
					if (num == 0)
					{
						string text7 = Marshal.GetLastWin32Error().ToString("X");
						string text8 = string.Empty;
						if (b != null)
						{
							text8 = Convert.ToBase64String(b);
						}
						ErrorMsg = string.Format("{0}: Crypto.EncryptDecrypt - {1} {2} [{3}{4}Data:[{5}]{6}Length:[{7}]{8}[{9}]{10}", CryptoErrors.ErrorDecryptingData, "Could not decrypt data", text7, Assembly.GetExecutingAssembly().CodeBase, Environment.NewLine, text8, Environment.NewLine, pdwDataLen, Environment.NewLine, Convert.ToBase64String(Encoding.UTF8.GetBytes(sKeyRoot)), Environment.NewLine);
						throw new Exception(ErrorMsg);
					}
				}
				return sText;
			}
			finally
			{
				if (num3 != 0)
				{
					num = Convert.ToInt64(CryptDestroyKey(new IntPtr(num3)));
				}
				if (num2 != 0)
				{
					num = Convert.ToInt64(CryptDestroyHash(new IntPtr(num2)));
				}
				if (num4 > 0)
				{
					num = Convert.ToInt64(CryptReleaseContext(new IntPtr(num4), 0u));
				}
			}
		}
	}
}
