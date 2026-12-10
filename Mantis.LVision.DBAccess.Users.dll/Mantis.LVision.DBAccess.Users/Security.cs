using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mantis.LVision.DBAccess.DbRoutines;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

public class Security
{
	public enum LogisticVisionModules
	{
		Base = 1,
		Routing = 2,
		Value = 4,
		Billing = 8,
		Traceability = 0x10,
		ControlCenter = 0x20,
		TradePartner = 0x40,
		QualityVision = 0x80,
		Automation = 0x100,
		AdaptabilityPartner = 0x200,
		Statements = 0x400,
		PlantVision = 0x800,
		GateContainer = 0x1000,
		WarehouseVision = 0x2000,
		Other = 0x4000,
		Version_3_Plus = 0x8000
	}

	private static bool IsLicenseServer(ILVisionForm args)
	{
		return args.Parameters["sys_LicenseRESTFulUrl"] != null || args.Parameters["sys_LicenseUrl"] != null;
	}

	public static string MakeDisplayActivationKeyString(ILVisionForm frm, string company, string activationKey)
	{
		string text;
		if (Operators.CompareString(activationKey, string.Empty, TextCompare: false) == 0)
		{
			object userDefaultLinks = GetUserDefaultLinks(frm);
			if (userDefaultLinks != null && Operators.CompareString(userDefaultLinks.ToString(), string.Empty, TextCompare: false) != 0)
			{
				string sText = userDefaultLinks.ToString();
				byte[] bytesOut = null;
				text = CryptoX.ConvertStringFromHex(sText, ref bytesOut);
				string V = null;
				string V2 = null;
				string V3 = null;
				GetVesrionString(ref V, ref V2, ref V3);
				text = text + "-" + V + V2 + V3;
			}
			else
			{
				text = string.Empty;
			}
			text += "-";
			text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || Operators.CompareString(company, string.Empty, TextCompare: false) == 0) ? (text + "UNKN") : (text + company));
			ProductKey productKey = new ProductKey();
			return CryptoX.ConvertStringToHex(text);
		}
		if (activationKey != null && Operators.CompareString(activationKey, string.Empty, TextCompare: false) != 0)
		{
			byte[] bytesOut = null;
			text = CryptoX.ConvertStringFromHex(activationKey, ref bytesOut);
			string V4 = null;
			string V5 = null;
			string V6 = null;
			GetVesrionString(ref V4, ref V5, ref V6);
			text = text + "-" + V4 + V5 + V6;
		}
		else
		{
			text = string.Empty;
		}
		text += "-";
		text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || Operators.CompareString(company, string.Empty, TextCompare: false) == 0) ? (text + "UNKN") : (text + company));
		return CryptoX.ConvertStringToHex(text);
	}

	public static string GenerateActivationKey(ILVisionForm ofrmMain)
	{
		string text = string.Empty;
		string V = null;
		string V2 = null;
		string V3 = null;
		GetVesrionString(ref V, ref V2, ref V3);
		bool flag = false;
		string servername = ofrmMain.Parameters.get_ItemString((object)"sys_RFServerName");
		if (Operators.CompareString(servername, string.Empty, TextCompare: false) == 0)
		{
			string databasename = "";
			string version = "";
			DBFunctions.GetDBInfo(ofrmMain, ref databasename, ref servername, ref version);
			if (Operators.CompareString(servername, string.Empty, TextCompare: false) == 0)
			{
				throw new Exception("RF server not started");
			}
			if (servername.IndexOf("\\") >= 0)
			{
				servername = servername.Substring(0, servername.IndexOf("\\"));
			}
		}
		if (Operators.CompareString(servername, string.Empty, TextCompare: false) != 0)
		{
			servername = servername.ToUpper(CultureInfo.InvariantCulture);
		}
		object userFormDesignDefaults = GetUserFormDesignDefaults(ofrmMain);
		string text2 = ((userFormDesignDefaults == null) ? string.Empty : userFormDesignDefaults.ToString());
		if (Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
		{
			text2 = GetUserDefaultLinks(ofrmMain);
		}
		checked
		{
			if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
			{
				try
				{
					string sText = text2;
					byte[] bytesOut = null;
					text = CryptoX.ConvertStringFromHex(sText, ref bytesOut);
					string text3 = text;
					if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						string text4 = ((Operators.CompareString(servername, string.Empty, TextCompare: false) == 0 || Strings.Asc(servername.Substring(0, 1)) < 66 || Strings.Asc(servername.Substring(0, 1)) > 90) ? string.Empty : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(0, 1)) - 1)));
						string text5 = ((Operators.CompareString(servername, string.Empty, TextCompare: false) == 0 || servername.Length <= 1 || Strings.Asc(servername.Substring(1, 1)) < 66 || Strings.Asc(servername.Substring(1, 1)) > 90) ? string.Empty : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(1, 1)) - 1)));
						string text6 = ((Operators.CompareString(servername, string.Empty, TextCompare: false) == 0 || servername.Length <= 2 || Strings.Asc(servername.Substring(2, 1)) < 66 || Strings.Asc(servername.Substring(2, 1)) > 90) ? string.Empty : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(2, 1)) - 1)));
						string text7 = ((Operators.CompareString(servername, string.Empty, TextCompare: false) == 0 || servername.Length <= 3 || Strings.Asc(servername.Substring(3, 1)) < 66 || Strings.Asc(servername.Substring(3, 1)) > 90) ? string.Empty : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(3, 1)) - 1)));
						if (text3.Length < 11 || (Operators.CompareString(V, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text3.Substring(8, 1), V, TextCompare: false) != 0) || (Operators.CompareString(V2, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text3.Substring(6, 1), V2, TextCompare: false) != 0) || Operators.CompareString(V3, string.Empty, TextCompare: false) == 0 || Operators.CompareString(text3.Substring(0, 1), V3, TextCompare: false) == 0)
						{
						}
						if (Operators.CompareString(text3, "14A0K4D07AX", TextCompare: false) == 0)
						{
							flag = true;
						}
						if (text3.Length < 11 || (Operators.CompareString(text4, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text3.Substring(4, 1), text4, TextCompare: false) != 0) || (Operators.CompareString(text5, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text3.Substring(9, 1), text5, TextCompare: false) != 0) || (Operators.CompareString(text6, string.Empty, TextCompare: false) != 0 && Operators.CompareString(text3.Substring(2, 1), text6, TextCompare: false) != 0) || Operators.CompareString(text7, string.Empty, TextCompare: false) == 0 || Operators.CompareString(text3.Substring(10, 1), text7, TextCompare: false) == 0)
						{
						}
						DateTime date = new DateTime(DateAndTime.Now.Year, Convert.ToInt32(text3.Substring(7, 1) + text3.Substring(5, 1)), Convert.ToInt32(text3.Substring(3, 1) + text3.Substring(1, 1)));
						if (DateAndTime.DateDiff(DateInterval.Day, date, DateAndTime.Now) >= 180 || DateAndTime.DateDiff(DateInterval.Day, date, DateAndTime.Now) < 0)
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				string text8 = ((DateAndTime.Now.Day.ToString().Length != 1) ? DateAndTime.Now.Day.ToString() : ("0" + Conversions.ToString(DateAndTime.Now.Day)));
				string text9 = ((DateAndTime.Now.Month.ToString().Length != 1) ? DateAndTime.Now.Month.ToString() : ("0" + Conversions.ToString(DateAndTime.Now.Month)));
				VBMath.Randomize(DateTime.Now.Ticks);
				if (servername.Length <= 2)
				{
					servername += "X";
				}
				if (servername.Length <= 3)
				{
					servername += "Y";
				}
				string text4 = Conversions.ToString(Strings.Chr(65 + (int)Conversion.Int(24f * VBMath.Rnd() + 1f)));
				string text5 = Conversions.ToString(Strings.Chr(65 + (int)Conversion.Int(24f * VBMath.Rnd() + 1f)));
				string text6 = Conversions.ToString(Strings.Chr(65 + (int)Conversion.Int(24f * VBMath.Rnd() + 1f)));
				string text7 = Conversions.ToString(Strings.Chr(65 + (int)Conversion.Int(24f * VBMath.Rnd() + 1f)));
				if (Operators.CompareString(servername, string.Empty, TextCompare: false) != 0)
				{
					text4 = ((Strings.Asc(servername.Substring(0, 1)) < 66 || Strings.Asc(servername.Substring(0, 1)) > 90) ? servername.Substring(0, 1) : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(0, 1)) - 1)));
					text5 = ((servername.Length <= 1 || Strings.Asc(servername.Substring(1, 1)) < 66 || Strings.Asc(servername.Substring(1, 1)) > 90) ? servername.Substring(1, 1) : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(1, 1)) - 1)));
					text6 = ((servername.Length <= 2 || Strings.Asc(servername.Substring(2, 1)) < 66 || Strings.Asc(servername.Substring(2, 1)) > 90) ? servername.Substring(2, 1) : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(2, 1)) - 1)));
					text7 = ((servername.Length <= 3 || Strings.Asc(servername.Substring(3, 1)) < 66 || Strings.Asc(servername.Substring(3, 1)) > 90) ? servername.Substring(3, 1) : Conversions.ToString(Strings.Chr(Strings.Asc(servername.Substring(3, 1)) - 1)));
				}
				text = V3 + text8.Substring(1, 1) + text6 + text8.Substring(0, 1) + text4 + text9.Substring(1, 1) + V2 + text9.Substring(0, 1) + V + text5 + text7;
			}
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				string text10 = CryptoX.ConvertStringToHex(text);
				object userFormDesignDefaults2 = GetUserFormDesignDefaults(ofrmMain);
				if ((userFormDesignDefaults2 == null || Operators.CompareString(userFormDesignDefaults2.ToString(), text10, TextCompare: false) != 0) && Operators.CompareString(GetUserDefaultLinks(ofrmMain), text10, TextCompare: false) != 0)
				{
					SetUserFormDesignDefaults(ofrmMain, text10);
				}
			}
			return text;
		}
	}

	public static void GetVesrionString(ref string V1, ref string V2, ref string V3)
	{
		V1 = "2";
		V2 = "0";
		V3 = "0";
		string text = "1";
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
			string productVersion = versionInfo.ProductVersion;
			if (Operators.CompareString(productVersion, string.Empty, TextCompare: false) != 0)
			{
				if (productVersion.Length >= 1)
				{
					V1 = productVersion.Substring(0, 1).ToUpper(CultureInfo.InvariantCulture);
					if (Strings.Asc(V1) < 48 || Strings.Asc(V1) > 57)
					{
						V1 = "2";
					}
				}
				if (productVersion.Length >= 3)
				{
					V2 = productVersion.Substring(2, 1).ToUpper(CultureInfo.InvariantCulture);
					if (Strings.Asc(V2) < 48 || Strings.Asc(V2) > 57)
					{
						V2 = "0";
					}
				}
				if (productVersion.Length >= 4)
				{
					V3 = productVersion.Substring(3, 1).ToUpper(CultureInfo.InvariantCulture);
					if (Strings.Asc(V3) < 48 || Strings.Asc(V3) > 57)
					{
						V3 = "0";
					}
				}
				if (productVersion.Length >= 5)
				{
					text = productVersion.Substring(4, 1).ToUpper(CultureInfo.InvariantCulture);
					if (Strings.Asc(text) < 48 || Strings.Asc(text) > 57)
					{
						text = "1";
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		string s = V1 + V2 + V3 + text;
		V1 = Conversion.Hex(int.Parse(s)).Substring(0, 1).ToUpper(CultureInfo.InvariantCulture);
		V2 = Conversion.Hex(int.Parse(s)).Substring(1, 1).ToUpper(CultureInfo.InvariantCulture);
		V3 = Conversion.Hex(int.Parse(s)).Substring(2, 1).ToUpper(CultureInfo.InvariantCulture);
	}

	public static bool ValidateKey(ILVisionForm args, string key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, string ActivateKey, ref string sModules, object expireDate, ref bool bIsPartner)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			return fire.ValidateKey(args, key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ActivateKey, ref sModules, RuntimeHelpers.GetObjectValue(expireDate), ref bIsPartner);
		}
		return SecurityServer.ValidateKey(args, key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ActivateKey, ref sModules, RuntimeHelpers.GetObjectValue(expireDate), ref bIsPartner);
	}

	public static bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules)
	{
		bool bIsPartner = false;
		bool bIsNew = false;
		return ReadKey(args, ref Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ref ActivationKey, ref sModules, ref bIsNew, ref bIsPartner);
	}

	public static bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules, ref bool bIsNew)
	{
		bool bIsPartner = false;
		return ReadKey(args, ref Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ref ActivationKey, ref sModules, ref bIsNew, ref bIsPartner);
	}

	public static bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules, ref bool bIsNew, ref bool bIsPartner)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			return fire.ReadKey(args, ref Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ref ActivationKey, ref sModules, ref bIsNew, ref bIsPartner);
		}
		return SecurityServer.ReadKey(args, ref Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ref ActivationKey, ref sModules, ref bIsNew, ref bIsPartner);
	}

	public static string GetUserDefaultLinks(ILVisionForm args)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			return fire.GetUserDefaultLinks(args);
		}
		return SecurityServer.GetUserDefaultLinks(args);
	}

	public static void SetUserDefaultLinks(ILVisionForm args, string value)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			fire.SetUserDefaultLinks(args, value);
		}
		else
		{
			SecurityServer.SetUserDefaultLinks(args, value);
		}
	}

	public static string GetUserFormDesignDefaults(ILVisionForm args)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			return fire.GetUserFormDesignDefaults(args);
		}
		return SecurityServer.GetUserFormDesignDefaults(args);
	}

	public static void SetUserFormDesignDefaults(ILVisionForm args, string value)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			fire.SetUserFormDesignDefaults(args, value);
		}
		else
		{
			SecurityServer.SetUserFormDesignDefaults(args, value);
		}
	}

	public static void Reset(string key, string sSQLValue, ILVisionForm args)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			fire.Reset(key, sSQLValue, args);
		}
		else
		{
			SecurityServer.Reset(key, sSQLValue, args);
		}
	}

	public static bool SetInvalidKey(ILVisionForm args)
	{
		if (IsLicenseServer(args))
		{
			WSSecurityClient.Fire fire = new WSSecurityClient.Fire(args);
			return fire.SetInvalidKey(args);
		}
		return SecurityServer.SetInvalidKey(args);
	}
}
