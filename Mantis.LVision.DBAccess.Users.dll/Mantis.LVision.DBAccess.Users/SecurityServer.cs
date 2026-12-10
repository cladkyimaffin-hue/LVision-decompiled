using System;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using Mantis.LVision.DBAccess.DbRoutines;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

public class SecurityServer
{
	private class UserQuery
	{
		public string Name { get; set; }

		public string Data { get; set; }
	}

	private class WebService
	{
		public string URL { get; set; }

		public string Category { get; set; }
	}

	public class SystemParameters
	{
		public string UserDefaultFavorites { get; set; }

		public string UserDefaultLinks { get; set; }

		public string UserFormDesignDefaults { get; set; }
	}

	private static readonly string[] _KnownHardware = new string[3] { "CF1E-D352-5309-43EE-9EC4-B681-06E7-66A9", "8037-2D2B-FF3D-2E96-41EC-86F0-5391-AF82", "5A81-B009-915C-35CA-E541-CEF3-BD60-8F25" };

	private static string[] _ValidCompanies = new string[2] { "PCDC", "0959" };

	private static DataSet GetCurrentDate(ILVisionForm args)
	{
		if (args.DataBaseType == 2)
		{
			return ReadTable("select sysdate as SYSTEMDATE from dual", args);
		}
		if (args.DataBaseType == 4)
		{
			return ReadTable("select CURRENT_TIMESTAMP as SYSTEMDATE", args);
		}
		return ReadTable("select getdate() as SYSTEMDATE ", args);
	}

	private static int ExecuteCommand(string sql, ILVisionForm args)
	{
		using IDbConnection con = DBConnection.Open(args);
		return modTools.DBRoutines.Execute(sql, con, null, args);
	}

	private static DataSet ReadTable(string sql, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable(sql, args);
	}

	private static int UpdateSystemParameters1(string UserDefaultFavorites, string UserDefaultLinks, ILVisionForm args)
	{
		int result;
		if ((!string.IsNullOrEmpty(UserDefaultFavorites) && UserDefaultFavorites.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) || (!string.IsNullOrEmpty(UserDefaultLinks) && UserDefaultLinks.StartsWith("414E5F45434F5649554D5F434F4D50414E59")))
		{
			result = ExecuteCommand("update LV_SystemParameters set sys_UserFormDesignDefaults = null, sys_UserDefaultFavorites = null, sys_UserDefaultLinks = null, sys_UserFormDesignDefaultsWeb = null, " + string.Format("sys_UserDefaultFavoritesWeb = {0}, ", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultFavorites), "null", string.Format("<PARAM_CHAR>'{0}'</PARAM>", UserDefaultFavorites?.Replace("'", "''"))))) + string.Format("sys_UserDefaultLinksWeb = {0}", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultLinks), "null", $"<PARAM_CHAR>'{UserDefaultLinks}'</PARAM>"))), args);
		}
		else
		{
			try
			{
				result = ExecuteCommand("update LV_SystemParameters set sys_UserFormDesignDefaultsWeb = null, sys_UserDefaultFavoritesWeb = null, sys_UserDefaultLinksWeb = null, sys_UserFormDesignDefaults = null, " + string.Format("sys_UserDefaultFavorites = {0}, ", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultFavorites), "null", string.Format("<PARAM_CHAR>'{0}'</PARAM>", UserDefaultFavorites?.Replace("'", "''"))))) + string.Format("sys_UserDefaultLinks = {0}", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultLinks), "null", $"<PARAM_CHAR>'{UserDefaultLinks}'</PARAM>"))), args);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = ExecuteCommand("update LV_SystemParameters set sys_UserFormDesignDefaults = null, " + string.Format("sys_UserDefaultFavorites = {0}, ", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultFavorites), "null", string.Format("<PARAM_CHAR>'{0}'</PARAM>", UserDefaultFavorites?.Replace("'", "''"))))) + string.Format("sys_UserDefaultLinks = {0}", RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultLinks), "null", $"<PARAM_CHAR>'{UserDefaultLinks}'</PARAM>"))), args);
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	private static int UpdateSystemParametersLinks(string UserDefaultLinks, ILVisionForm args)
	{
		string arg = ((string.IsNullOrEmpty(UserDefaultLinks) || !UserDefaultLinks.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? "sys_UserDefaultLinks" : "sys_UserDefaultLinksWeb");
		return ExecuteCommand(string.Format("update LV_SystemParameters set {0} = {1}", arg, RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserDefaultLinks), "null", string.Format("<PARAM_CHAR>'{0}'</PARAM>", UserDefaultLinks?.Replace("'", "''"))))), args);
	}

	private static int UpdateSystemParametersDefaults(string UserFormDesignDefaults, ILVisionForm args)
	{
		string arg = ((string.IsNullOrEmpty(UserFormDesignDefaults) || !UserFormDesignDefaults.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? "sys_UserFormDesignDefaults" : "sys_UserFormDesignDefaultsWeb");
		return ExecuteCommand(string.Format("update LV_SystemParameters set {0} = {1}", arg, RuntimeHelpers.GetObjectValue(Interaction.IIf(string.IsNullOrEmpty(UserFormDesignDefaults), "null", string.Format("<PARAM_CHAR>'{0}'</PARAM>", UserFormDesignDefaults?.Replace("'", "''"))))), args);
	}

	private static int DeleteWebServices(ILVisionForm args)
	{
		ExecuteCommand("delete from LV_WebServices where wsc_ID = 0", args);
		return ExecuteCommand("delete from LV_WebServices where wsc_ID = -1", args);
	}

	private static int InsertWebServices(string key, string activationKey, ILVisionForm args)
	{
		int num = 0;
		num = (((!string.IsNullOrEmpty(key) && key.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) || (!string.IsNullOrEmpty(activationKey) && activationKey.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))) ? (-1) : 0);
		return ExecuteCommand(string.Format("Insert into LV_WebServices (wsc_ID, wsc_URL, wsc_Category) values (<PARAM_NUM>{0}</PARAM>, <PARAM_CHAR>'{1}'</PARAM>, <PARAM_CHAR>'{2}'</PARAM>)", num, key?.Replace("'", "''"), activationKey?.Replace("'", "''")), args);
	}

	private static UserQuery SelectUserQuery(ILVisionForm args)
	{
		DataSet dataSet = ReadTable("select uqr_ID, uqr_Name, uqr_Data from LV_UserQuery where uqr_ID IN (<PARAM_NUM>0</PARAM>, <PARAM_NUM>-1</PARAM>)", args);
		if (!DatasetExtensions.IsEmpty(dataSet))
		{
			int num = -1;
			int num2 = 0;
			UserQuery userQuery = (from x in dataSet.Tables[0].AsEnumerable()
				where Convert.ToInt32(RuntimeHelpers.GetObjectValue(x["uqr_ID"])) == num
				select new UserQuery
				{
					Data = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("uqr_Data"), null, RuntimeHelpers.GetObjectValue(x["uqr_Data"])))),
					Name = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("uqr_Name"), null, RuntimeHelpers.GetObjectValue(x["uqr_Name"]))))
				}).FirstOrDefault();
			if (userQuery == null)
			{
				userQuery = (from x in dataSet.Tables[0].AsEnumerable()
					where Convert.ToInt32(RuntimeHelpers.GetObjectValue(x["uqr_ID"])) == num2
					select new UserQuery
					{
						Data = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("uqr_Data"), null, RuntimeHelpers.GetObjectValue(x["uqr_Data"])))),
						Name = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("uqr_Name"), null, RuntimeHelpers.GetObjectValue(x["uqr_Name"]))))
					}).FirstOrDefault();
			}
			return userQuery;
		}
		return null;
	}

	private static int DeleteUserQuery(ILVisionForm args, string key)
	{
		if (!string.IsNullOrEmpty(key) && key.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))
		{
			return ExecuteCommand("delete from LV_UserQuery where uqr_ID IN (<PARAM_NUM>0</PARAM>, <PARAM_NUM>-1</PARAM>)", args);
		}
		return ExecuteCommand("delete from LV_UserQuery where uqr_ID IN (<PARAM_NUM>0</PARAM>, <PARAM_NUM>0</PARAM>)", args);
	}

	private static int InsertUserQuery(string HardwareID, string sExpire, ILVisionForm args)
	{
		int num = (((!string.IsNullOrEmpty(HardwareID) && HardwareID.Equals("36B74E78-6178-4AB0-848C-0F326515AD1F")) || (!string.IsNullOrEmpty(sExpire) && sExpire.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))) ? (-1) : 0);
		return ExecuteCommand(string.Format("insert into LV_UserQuery (uqr_ID, uqr_Data, uqr_Name, uqr_DomainID) values (<PARAM_NUM>{0}</PARAM>, <PARAM_CHAR>'{1}'</PARAM>, <PARAM_CHAR>'{2}'</PARAM>, <PARAM_NUM>1</PARAM>)", num, HardwareID.Replace("'", "''"), sExpire), args);
	}

	private static int InsertUserQueryData(string HardwareID, ILVisionForm args)
	{
		int num = ((!string.IsNullOrEmpty(HardwareID) && HardwareID.Equals("36B74E78-6178-4AB0-848C-0F326515AD1F")) ? (-1) : 0);
		return ExecuteCommand(string.Format("insert into LV_UserQuery (uqr_ID, uqr_Data, uqr_DomainID) values (<PARAM_NUM>{0}</PARAM>, <PARAM_CHAR>'{1}'</PARAM>, <PARAM_NUM>1</PARAM>)", num, HardwareID.Replace("'", "''")), args);
	}

	private static int InsertUserQueryName(string sExpire, ILVisionForm args)
	{
		int num = ((!string.IsNullOrEmpty(sExpire) && sExpire.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? (-1) : 0);
		return ExecuteCommand($"insert into LV_UserQuery (uqr_ID, uqr_Name, uqr_DomainID) values (<PARAM_NUM>{num}</PARAM>, <PARAM_CHAR>'{sExpire}'</PARAM>, <PARAM_NUM>1</PARAM>)", args);
	}

	private static int UpdateUserQueryName(string sExpire, ILVisionForm args)
	{
		int num = ((!string.IsNullOrEmpty(sExpire) && sExpire.StartsWith("414E5F45434F5649554D5F434F4D50414E59")) ? (-1) : 0);
		return ExecuteCommand($"update LV_UserQuery set uqr_Name = <PARAM_CHAR>'{sExpire}'</PARAM> where uqr_ID = <PARAM_NUM>{num}</PARAM>", args);
	}

	private static int UpdateUserQueryNameData(string HardwareID, ILVisionForm args)
	{
		return ExecuteCommand(string.Format(arg1: (!string.IsNullOrEmpty(HardwareID) && HardwareID.Equals("36B74E78-6178-4AB0-848C-0F326515AD1F")) ? (-1) : 0, format: "update LV_UserQuery set uqr_Data = <PARAM_CHAR>'{0}'</PARAM> where uqr_ID = <PARAM_NUM>{1}</PARAM>", arg0: HardwareID.Replace("'", "''")), args);
	}

	private static int UpdateUserQuery(string HardwareID, string sExpire, ILVisionForm args)
	{
		return ExecuteCommand(string.Format(arg2: ((!string.IsNullOrEmpty(HardwareID) && HardwareID.Equals("36B74E78-6178-4AB0-848C-0F326515AD1F")) || (!string.IsNullOrEmpty(sExpire) && sExpire.StartsWith("414E5F45434F5649554D5F434F4D50414E59"))) ? (-1) : 0, format: "update LV_UserQuery set uqr_Data = <PARAM_CHAR>'{0}'</PARAM>, uqr_Name = <PARAM_CHAR>'{1}'</PARAM> where uqr_ID = <PARAM_NUM>{2}</PARAM>", arg0: HardwareID.Replace("'", "''"), arg1: sExpire), args);
	}

	private static WebService ReadWebService(ILVisionForm args)
	{
		DataSet dataSet = ReadTable("select wsc_ID, wsc_URL, wsc_Category from LV_WebServices where wsc_ID IN (<PARAM_NUM>0</PARAM>, <PARAM_NUM>-1</PARAM>)", args);
		if (!DatasetExtensions.IsEmpty(dataSet))
		{
			WebService webService = (from x in dataSet.Tables[0].AsEnumerable()
				where Convert.ToInt32(RuntimeHelpers.GetObjectValue(x["wsc_ID"])) == -1
				select new WebService
				{
					URL = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("wsc_URL"), null, RuntimeHelpers.GetObjectValue(x["wsc_URL"])))),
					Category = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("wsc_Category"), null, RuntimeHelpers.GetObjectValue(x["wsc_Category"]))))
				}).FirstOrDefault();
			if (webService == null)
			{
				webService = (from x in dataSet.Tables[0].AsEnumerable()
					select new WebService
					{
						URL = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("wsc_URL"), null, RuntimeHelpers.GetObjectValue(x["wsc_URL"])))),
						Category = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(x.IsNull("wsc_Category"), null, RuntimeHelpers.GetObjectValue(x["wsc_Category"]))))
					}).FirstOrDefault();
			}
			return webService;
		}
		return null;
	}

	private static SystemParameters ReadSystemParameters(ILVisionForm args)
	{
		DataSet dataSet = ReadTable("select * from LV_SystemParameters", args);
		if (!DatasetExtensions.IsEmpty(dataSet))
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (dataRow.Table.Columns.Contains("sys_UserFormDesignDefaultsWeb") && dataRow.Table.Columns.Contains("sys_UserDefaultLinksWeb") && dataRow.Table.Columns.Contains("sys_UserDefaultFavoritesWeb") && (!dataRow.IsNull("sys_UserDefaultFavoritesWeb") || !dataRow.IsNull("sys_UserDefaultLinksWeb") || !dataRow.IsNull("sys_UserFormDesignDefaultsWeb")))
			{
				return new SystemParameters
				{
					UserDefaultFavorites = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserDefaultFavoritesWeb"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserDefaultFavoritesWeb"])))),
					UserDefaultLinks = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserDefaultLinksWeb"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserDefaultLinksWeb"])))),
					UserFormDesignDefaults = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserFormDesignDefaultsWeb"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserFormDesignDefaultsWeb"]))))
				};
			}
			return new SystemParameters
			{
				UserDefaultFavorites = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserDefaultFavorites"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserDefaultFavorites"])))),
				UserDefaultLinks = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserDefaultLinks"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserDefaultLinks"])))),
				UserFormDesignDefaults = Convert.ToString(RuntimeHelpers.GetObjectValue(Interaction.IIf(dataRow.IsNull("sys_UserFormDesignDefaults"), null, RuntimeHelpers.GetObjectValue(dataRow["sys_UserFormDesignDefaults"]))))
			};
		}
		return null;
	}

	public static bool ValidateKey(ILVisionForm args, string key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, string ActivateKey, ref string sModules, object expireDate, ref bool bIsPartner)
	{
		return ValidateKey(args, key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ActivateKey, ref sModules, RuntimeHelpers.GetObjectValue(expireDate), ref bIsPartner, "");
	}

	public static bool ValidateKey(ILVisionForm args, string key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, string ActivateKey, ref string sModules, object expireDate, ref bool bIsPartner, string LocalHardwareID)
	{
		DateTime dateTime;
		if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
		{
			dateTime = DateAndTime.Now;
		}
		else
		{
			DataSet currentDate = GetCurrentDate(args);
			if (currentDate == null || currentDate.Tables.Count == 0 || currentDate.Tables[0].Rows.Count == 0)
			{
				throw new SecurityExceptions.GeneralException();
			}
			dateTime = ((!currentDate.Tables[0].Rows[0].IsNull("SYSTEMDATE")) ? Convert.ToDateTime(RuntimeHelpers.GetObjectValue(currentDate.Tables[0].Rows[0]["SYSTEMDATE"])) : DateAndTime.Now);
		}
		bIsPartner = false;
		string text;
		try
		{
			if (Operators.CompareString(ActivateKey, "PARTNERPRG", TextCompare: false) == 0)
			{
				throw new SecurityExceptions.InvalidKeyException();
			}
			text = ProductKey.Decryt(key, "PARTNERPRG");
			if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || text.Length < 9 || text.Length > 13)
			{
				throw new SecurityExceptions.InvalidKeyException();
			}
			bIsPartner = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			bIsPartner = false;
			text = ProductKey.Decryt(key, ActivateKey);
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0 || (!text.StartsWith("414E5F45434F5649554D5F434F4D50414E59") && (text.Length < 9 || text.Length > 13)))
		{
			throw new SecurityExceptions.InvalidKeyException();
		}
		checked
		{
			if (Operators.CompareString(ActivateKey, string.Empty, TextCompare: false) == 0)
			{
				sExpireDate = new DateTime(2000 + Convert.ToInt32(text.Substring(2, 2)), Convert.ToInt32(text.Substring(0, 2)), 1);
				daysLeft = Convert.ToInt32(DateAndTime.DateDiff("d", Convert.ToDateTime(dateTime), Convert.ToDateTime(sExpireDate)));
				maxUsers = Convert.ToInt32(text.Substring(4, 3));
				sCompany = text.Substring(7);
				if (text.Length > 12 && Operators.CompareString(sCompany, string.Empty, TextCompare: false) != 0 && sCompany.Length >= 6)
				{
					sCompany = text.Substring(7, 4);
					sModules = text.Substring(11);
				}
				else
				{
					sModules = "7FFF";
				}
			}
			else
			{
				string text2 = text.Substring(0, 1);
				text2 = (Strings.Asc(text2) - 65).ToString();
				string text3 = text.Substring(1, 1);
				text3 = (Strings.Asc(text3) - 65 + 9).ToString();
				sExpireDate = new DateTime(2000 + Conversions.ToInteger(text3), Conversions.ToInteger(text2), 1);
				daysLeft = Convert.ToInt32(DateAndTime.DateDiff("d", dateTime, sExpireDate));
				maxUsers = Convert.ToInt32(text.Substring(2, 3));
				sCompany = text.Substring(5);
				if (text.Length > 12 && Operators.CompareString(sCompany, string.Empty, TextCompare: false) != 0 && sCompany.Length >= 6)
				{
					sCompany = text.Substring(5, 4);
					sModules = text.Substring(9);
				}
			}
			if (expireDate != null)
			{
				sExpireDate = Conversions.ToDate(expireDate);
				daysLeft = Convert.ToInt32(DateAndTime.DateDiff("d", dateTime, sExpireDate));
			}
			if (Operators.CompareString(sCompany, "0959", TextCompare: false) == 0)
			{
				sExpireDate = new DateTime(2050, 12, 31);
				daysLeft = Convert.ToInt32(DateAndTime.DateDiff("d", dateTime, sExpireDate));
			}
			if (daysLeft < 0)
			{
				if (DateAndTime.Now.DayOfWeek != DayOfWeek.Saturday && DateAndTime.Now.DayOfWeek != DayOfWeek.Sunday)
				{
					throw new SecurityExceptions.ExpiredKeyException();
				}
				daysLeft = 1;
			}
			return true;
		}
	}

	public static bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules, ref bool bIsNew, ref bool bIsPartner)
	{
		return ReadKey(args, ref Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ref ActivationKey, ref sModules, ref bIsNew, ref bIsPartner, "");
	}

	public static bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules, ref bool bIsNew, ref bool bIsPartner, string LocalHardwareID)
	{
		bool flag = false;
		bool flag2 = false;
		bIsNew = false;
		UserQuery userQuery = null;
		SystemParameters systemParameters = null;
		checked
		{
			DateTime dateTime = default;
			try
			{
				if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
				{
					LicDetails licDetails = new LicDetails();
					licDetails.Open(LocalHardwareID);
					if (licDetails != null)
					{
						if (licDetails.uqr_Data != null && !Microsoft.VisualBasic.Information.IsDBNull(licDetails.uqr_Data) && Operators.CompareString(licDetails.uqr_Data, string.Empty, TextCompare: false) != 0 && IsValid(licDetails.uqr_Data))
						{
							flag2 = true;
						}
						if (!flag2 && licDetails.uqr_Name != null && !Microsoft.VisualBasic.Information.IsDBNull(licDetails.uqr_Name) && Operators.CompareString(licDetails.uqr_Name, string.Empty, TextCompare: false) != 0)
						{
							string[] array = Strings.Split(licDetails.uqr_Name, ",");
							dateTime = new DateTime(Convert.ToInt32(array[2]) - 9034, Convert.ToInt32(array[1]) - 296, Convert.ToInt32(array[0]) - 430);
							dateTime = dateTime.AddDays(30.0);
							flag = true;
						}
					}
				}
				else
				{
					userQuery = SelectUserQuery(args);
					if (userQuery != null)
					{
						if (!string.IsNullOrEmpty(userQuery.Data) && IsValid(userQuery.Data))
						{
							flag2 = true;
						}
						if (!flag2 && !string.IsNullOrEmpty(userQuery.Name))
						{
							string[] array2 = Strings.Split(userQuery.Name, ",");
							dateTime = new DateTime(Convert.ToInt32(array2[2]) - 9034, Convert.ToInt32(array2[1]) - 296, Convert.ToInt32(array2[0]) - 430);
							dateTime = dateTime.AddDays(30.0);
							flag = true;
						}
					}
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			bool flag3 = false;
			try
			{
				if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
				{
					LicDetails licDetails2 = new LicDetails();
					licDetails2.Open(LocalHardwareID);
					if (licDetails2 == null || ((licDetails2.sys_UserDefaultFavorites == null || Microsoft.VisualBasic.Information.IsDBNull(licDetails2.sys_UserDefaultFavorites) || Operators.CompareString(licDetails2.sys_UserDefaultFavorites, string.Empty, TextCompare: false) == 0) && (licDetails2.sys_UserDefaultLinks == null || Microsoft.VisualBasic.Information.IsDBNull(licDetails2.sys_UserDefaultLinks) || Operators.CompareString(licDetails2.sys_UserDefaultLinks, string.Empty, TextCompare: false) == 0)))
					{
						flag3 = true;
					}
				}
				else
				{
					systemParameters = ReadSystemParameters(args);
					if (systemParameters == null || (string.IsNullOrEmpty(systemParameters.UserDefaultLinks) && string.IsNullOrEmpty(systemParameters.UserDefaultFavorites)))
					{
						flag3 = true;
					}
				}
				try
				{
					if (flag3)
					{
						dateTime = DateTime.Now.AddDays(60.0);
						string text = ((dateTime.Month.ToString().Length != 1) ? dateTime.Month.ToString() : ("0" + Conversions.ToString(dateTime.Month)));
						text += dateTime.Year.ToString().Substring(2, 2);
						int num = Conversions.ToInteger(text.Substring(2, 2));
						num = 2000 + num - 2009;
						if (num > 25)
						{
							num = 25;
						}
						text = Conversions.ToString(Strings.Chr(65 + Conversions.ToInteger(text.Substring(0, 2))));
						text += Conversions.ToString(Strings.Chr(65 + num));
						ActivationKey = "14A0K4D07AX";
						Key = ProductKey.Encrypt(text + "005DEMOBFFF", ActivationKey);
						if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
						{
							LicDetails licDetails3 = new LicDetails();
							licDetails3.Open(LocalHardwareID);
							licDetails3.sys_UserFormDesignDefaults = null;
							licDetails3.sys_UserDefaultFavorites = Key;
							licDetails3.sys_UserDefaultLinks = CryptoX.ConvertStringToHex(ActivationKey);
							licDetails3.Write(LocalHardwareID);
						}
						else
						{
							UpdateSystemParameters1(Key, CryptoX.ConvertStringToHex(ActivationKey), args);
						}
						SetUserFormDesignDefaults(args, null, LocalHardwareID);
						if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
						{
							LicDetails licDetails4 = new LicDetails();
							licDetails4.Open(LocalHardwareID);
							licDetails4.wsc_URL = null;
							licDetails4.wsc_Category = null;
							licDetails4.uqr_Name = null;
							licDetails4.uqr_Data = null;
							licDetails4.wsc_URL = Key;
							licDetails4.wsc_Category = CryptoX.ConvertStringToHex(ActivationKey);
							licDetails4.Write(LocalHardwareID);
						}
						else
						{
							DeleteWebServices(args);
							DeleteUserQuery(args, Key);
							InsertWebServices(Key, CryptoX.ConvertStringToHex(ActivationKey), args);
						}
						bIsNew = true;
						if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) == 0)
						{
							systemParameters = ReadSystemParameters(args);
						}
					}
				}
				catch (Exception projectError2)
				{
					ProjectData.SetProjectError(projectError2);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new SecurityExceptions.LicenceNotAvailableException();
			}
			if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) == 0 && systemParameters == null)
			{
				throw new SecurityExceptions.LicenceNotAvailableException();
			}
			if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
			{
				LicDetails licDetails5 = new LicDetails();
				licDetails5.Open(LocalHardwareID);
				if (licDetails5 != null && licDetails5.wsc_URL != null && !Microsoft.VisualBasic.Information.IsDBNull(licDetails5.wsc_URL) && Operators.CompareString(licDetails5.wsc_URL, string.Empty, TextCompare: false) != 0)
				{
					if (!licDetails5.sys_UserDefaultFavorites.Equals(licDetails5.wsc_URL) && DateAndTime.Now.DayOfWeek != DayOfWeek.Saturday && DateAndTime.Now.DayOfWeek != DayOfWeek.Sunday)
					{
						throw new SecurityExceptions.ExpiredKeyException();
					}
					if (licDetails5.sys_UserDefaultLinks.Equals(licDetails5.wsc_Category))
					{
					}
				}
				if (licDetails5.sys_UserDefaultFavorites != null && !Microsoft.VisualBasic.Information.IsDBNull(licDetails5.sys_UserDefaultFavorites) && Operators.CompareString(licDetails5.sys_UserDefaultFavorites, string.Empty, TextCompare: false) != 0)
				{
					Key = licDetails5.sys_UserDefaultFavorites;
				}
				else
				{
					Key = string.Empty;
				}
			}
			else
			{
				WebService webService = ReadWebService(args);
				if (webService != null && !string.IsNullOrEmpty(webService.URL))
				{
					if (!systemParameters.UserDefaultFavorites.Equals(webService.URL) && DateAndTime.Now.DayOfWeek != DayOfWeek.Saturday && DateAndTime.Now.DayOfWeek != DayOfWeek.Sunday)
					{
						throw new SecurityExceptions.ExpiredKeyException();
					}
					if (systemParameters.UserDefaultLinks.Equals(webService.Category))
					{
					}
				}
				if (!string.IsNullOrEmpty(systemParameters.UserDefaultFavorites))
				{
					Key = systemParameters.UserDefaultFavorites;
				}
				else
				{
					Key = string.Empty;
				}
			}
			if (Operators.CompareString(ActivationKey, string.Empty, TextCompare: false) == 0)
			{
				if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
				{
					LicDetails licDetails6 = new LicDetails();
					licDetails6.Open(LocalHardwareID);
					if (licDetails6.sys_UserDefaultLinks != null && !Microsoft.VisualBasic.Information.IsDBNull(licDetails6.sys_UserDefaultLinks) && Operators.CompareString(licDetails6.sys_UserDefaultLinks, string.Empty, TextCompare: false) != 0)
					{
						string sys_UserDefaultLinks = licDetails6.sys_UserDefaultLinks;
						byte[] bytesOut = null;
						ActivationKey = CryptoX.ConvertStringFromHex(sys_UserDefaultLinks, ref bytesOut);
					}
					else
					{
						ActivationKey = string.Empty;
					}
				}
				else if (!string.IsNullOrEmpty(systemParameters.UserDefaultLinks))
				{
					string userDefaultLinks = systemParameters.UserDefaultLinks;
					byte[] bytesOut = null;
					ActivationKey = CryptoX.ConvertStringFromHex(userDefaultLinks, ref bytesOut);
				}
				else
				{
					ActivationKey = string.Empty;
				}
			}
			if (Operators.CompareString(Key, "FBA03B9C8039B144FF2F10C1FDC95445", TextCompare: false) == 0 || Operators.CompareString(ActivationKey, string.Empty, TextCompare: false) == 0)
			{
				throw new SecurityExceptions.MissingKeyException();
			}
			if (Operators.CompareString(Key, string.Empty, TextCompare: false) == 0)
			{
				throw new SecurityExceptions.MissingKeyException();
			}
			bool result = (flag ? ValidateKey(args, Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ActivationKey, ref sModules, dateTime, ref bIsPartner, LocalHardwareID) : ValidateKey(args, Key, ref maxUsers, ref sCompany, ref sExpireDate, ref daysLeft, ActivationKey, ref sModules, null, ref bIsPartner, LocalHardwareID));
			if (!flag2 && daysLeft > 1825 && !_ValidCompanies.Contains(sCompany))
			{
				throw new SecurityExceptions.MissingKeyException();
			}
			return result;
		}
	}

	public static string GetUserDefaultLinks(ILVisionForm args)
	{
		return GetUserDefaultLinks(args, "");
	}

	public static string GetUserDefaultLinks(ILVisionForm args, string LocalHardwareID)
	{
		if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
		{
			LicDetails licDetails = new LicDetails();
			licDetails.Open(LocalHardwareID);
			if (licDetails == null || licDetails.sys_UserDefaultLinks == null || Microsoft.VisualBasic.Information.IsDBNull(licDetails.sys_UserDefaultLinks))
			{
				return null;
			}
			return licDetails.sys_UserDefaultLinks;
		}
		SystemParameters systemParameters = ReadSystemParameters(args);
		if (systemParameters != null && !string.IsNullOrEmpty(systemParameters.UserDefaultLinks))
		{
			return systemParameters.UserDefaultLinks;
		}
		return null;
	}

	public static void SetUserDefaultLinks(ILVisionForm args, string value)
	{
		SetUserDefaultLinks(args, value, "");
	}

	public static void SetUserDefaultLinks(ILVisionForm args, string value, string LocalHardwareID)
	{
		if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
		{
			LicDetails licDetails = new LicDetails();
			if (value != null)
			{
				licDetails.sys_UserDefaultLinks = value;
			}
			else
			{
				licDetails.sys_UserDefaultLinks = null;
			}
			licDetails.Write(LocalHardwareID);
		}
		else
		{
			UpdateSystemParametersLinks(value, args);
		}
	}

	public static string GetUserFormDesignDefaults(ILVisionForm args)
	{
		return GetUserFormDesignDefaults(args, "");
	}

	public static string GetUserFormDesignDefaults(ILVisionForm args, string LocalHardwareID)
	{
		if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
		{
			LicDetails licDetails = new LicDetails();
			licDetails.Open(LocalHardwareID);
			if (licDetails.sys_UserFormDesignDefaults == null || Microsoft.VisualBasic.Information.IsDBNull(licDetails.sys_UserFormDesignDefaults) || Operators.CompareString(licDetails.sys_UserFormDesignDefaults, string.Empty, TextCompare: false) == 0)
			{
				return null;
			}
			return licDetails.sys_UserFormDesignDefaults;
		}
		SystemParameters systemParameters = ReadSystemParameters(args);
		if (systemParameters != null && !string.IsNullOrEmpty(systemParameters.UserFormDesignDefaults))
		{
			return systemParameters.UserFormDesignDefaults;
		}
		return null;
	}

	public static void SetUserFormDesignDefaults(ILVisionForm args, string value)
	{
		SetUserFormDesignDefaults(args, value, "");
	}

	public static void SetUserFormDesignDefaults(ILVisionForm args, string value, string LocalHardwareID)
	{
		if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
		{
			LicDetails licDetails = new LicDetails();
			licDetails.Open(LocalHardwareID);
			if (value != null)
			{
				licDetails.sys_UserFormDesignDefaults = value;
			}
			else
			{
				licDetails.sys_UserFormDesignDefaults = null;
			}
		}
		else
		{
			UpdateSystemParametersDefaults(value, args);
		}
	}

	public static void Reset(string key, string sSQLValue, ILVisionForm args)
	{
		Reset(key, sSQLValue, args, "");
	}

	public static void Reset(string key, string activationKey, ILVisionForm args, string LocalHardwareID)
	{
		string text;
		if (args.Parameters["Debug_ShowSQL"] != null)
		{
			text = args.Parameters["Debug_ShowSQL"].ToString();
			args.Parameters.Remove("Debug_ShowSQL");
		}
		else
		{
			text = string.Empty;
		}
		try
		{
			if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
			{
				LicDetails licDetails = new LicDetails();
				licDetails.Open(LocalHardwareID);
				licDetails.sys_UserFormDesignDefaults = null;
				licDetails.sys_UserDefaultFavorites = key;
				licDetails.sys_UserDefaultLinks = activationKey;
				SetUserFormDesignDefaults(args, null, LocalHardwareID);
				licDetails.wsc_URL = null;
				licDetails.wsc_Category = null;
				licDetails.uqr_Data = null;
				licDetails.uqr_Name = null;
				licDetails.wsc_URL = key;
				licDetails.wsc_Category = activationKey;
				licDetails.Write(LocalHardwareID);
			}
			else
			{
				UpdateSystemParameters1(key, activationKey, args);
				SetUserFormDesignDefaults(args, null, LocalHardwareID);
				DeleteWebServices(args);
				DeleteUserQuery(args, key);
				InsertWebServices(key, activationKey, args);
			}
		}
		finally
		{
			if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
			{
				args.Parameters.Add("Debug_ShowSQL", text);
			}
		}
	}

	public static bool SetInvalidKey(ILVisionForm args)
	{
		return SetInvalidKey(args, "");
	}

	public static bool SetInvalidKey(ILVisionForm args, string LocalHardwareID)
	{
		string text;
		if (args.Parameters["Debug_ShowSQL"] != null)
		{
			text = args.Parameters["Debug_ShowSQL"].ToString();
			args.Parameters.Remove("Debug_ShowSQL");
		}
		else
		{
			text = string.Empty;
		}
		checked
		{
			string text2 = Conversions.ToString(DateTime.Now.Day + 430) + "," + Conversions.ToString(DateTime.Now.Month + 296) + "," + Conversions.ToString(DateTime.Now.Year + 9034);
			try
			{
				if (Operators.CompareString(LocalHardwareID, string.Empty, TextCompare: false) != 0)
				{
					LicDetails licDetails = new LicDetails();
					licDetails.Open(LocalHardwareID);
					if (licDetails.uqr_Name == null || Microsoft.VisualBasic.Information.IsDBNull(licDetails.uqr_Name) || Operators.CompareString(licDetails.uqr_Name, string.Empty, TextCompare: false) == 0)
					{
						licDetails.uqr_Name = text2;
					}
					else
					{
						string[] array = Strings.Split(licDetails.uqr_Name, ",");
						if (array != null && array.Length == 3)
						{
							DateTime dateTime;
							try
							{
								dateTime = new DateTime(Convert.ToInt32(array[2]) - 9034, Convert.ToInt32(array[1]) - 296, Convert.ToInt32(array[0]) - 430);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								licDetails.uqr_Name = text2;
								dateTime = DateTime.Now;
								ProjectData.ClearProjectError();
							}
							dateTime = dateTime.AddDays(30.0);
							if (DateAndTime.DateDiff("d", DateTime.Now, dateTime) < 0)
							{
								return false;
							}
						}
					}
					licDetails.Write(LocalHardwareID);
				}
				else
				{
					UserQuery userQuery = SelectUserQuery(args);
					if (userQuery == null)
					{
						InsertUserQueryName(text2, args);
					}
					else if (string.IsNullOrEmpty(userQuery.Name))
					{
						UpdateUserQueryName(text2, args);
					}
					else
					{
						string[] array2 = Strings.Split(userQuery.Name, ",");
						if (array2 != null && array2.Length == 3)
						{
							DateTime dateTime2;
							try
							{
								dateTime2 = new DateTime(Convert.ToInt32(array2[2]) - 9034, Convert.ToInt32(array2[1]) - 296, Convert.ToInt32(array2[0]) - 430);
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								UpdateUserQueryName(text2, args);
								dateTime2 = DateTime.Now;
								ProjectData.ClearProjectError();
							}
							dateTime2 = dateTime2.AddDays(30.0);
							if (DateAndTime.DateDiff("d", DateTime.Now, dateTime2) < 0)
							{
								return false;
							}
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					args.Parameters.Add("Debug_ShowSQL", text);
				}
			}
			return true;
		}
	}

	private static string FixString(string s, int l, string p)
	{
		checked
		{
			if (Operators.CompareString(s, string.Empty, TextCompare: false) != 0 && s.Length != l)
			{
				int num = l - s.Length;
				int num2 = num;
				for (int i = 1; i <= num2; i++)
				{
					s = p + s;
				}
			}
			return s;
		}
	}

	private static bool IsValid(string id)
	{
		return Array.IndexOf(_KnownHardware, id) >= 0;
	}
}
