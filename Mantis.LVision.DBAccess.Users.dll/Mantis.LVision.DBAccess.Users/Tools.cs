#define TRACE
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Mantis.LVision.DBAccess.DBCode;
using Mantis.LVision.DBAccess.DbRoutines;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

public class Tools : MarshalByRefObject, IUsers, IActions
{
	public class InvalidUserNameOrPasswordException : Exception
	{
		public InvalidUserNameOrPasswordException(string msg)
			: base(msg)
		{
		}
	}

	public int UpdateUserDashboard(ref DataSet ds, ILVisionForm args)
	{
		int num = 0;
		using (IDbConnection dbConnection = DBConnection.Open(args))
		{
			using (IDbTransaction trans = DBConnection.BeginTransaction(dbConnection))
			{
				try
				{
					num = checked(num + ParcelSQL.Change(ref ds, "LV_UserDBoardRights", "ubr_ID", "ubr_DomainID", args, dbConnection, trans, bGetNextRow: true));
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					DBConnection.Rollback(trans, args);
					throw;
				}
				DBConnection.Commit(trans, args);
			}
			dbConnection.Close();
		}
		return num;
	}

	int IUsers.UpdateUserDashboard(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserDashboard
		return this.UpdateUserDashboard(ref ds, args);
	}

	public DataSet OpenUserDashboard(ILVisionForm args, int userid)
	{
		using IDbConnection dbConnection = DBConnection.Open(args);
		DataSet result = new Routines().SelectTable("LV_UserDBoardRights", ParcelSQL.Open(args, "LV_UserDBoardRights", "LV_UserDBoardRights.*, COM_Dashboard.dbd_Code {ADD} ' - ' {ADD} COM_DashboardLang.dbdl_Description Dashboard", $"LV_UserDBoardRights.ubr_UserID = <PARAM_NUM>{userid}</PARAM>", SQLTools.LockingTypes.NO_LOCK, "INNER JOIN COM_Dashboard {NOLOCK}    ON COM_Dashboard.dbd_ID = LV_UserDBoardRights.ubr_DashboardID INNER JOIN COM_DashboardLang {NOLOCK}    ON COM_Dashboard.dbd_ID = COM_DashboardLang.dbdl_DashboardID " + $" AND dbdl_LanguageID = <PARAM_NUM>{args.LanguageID}</PARAM>"), args, dbConnection, null);
		dbConnection.Close();
		return result;
	}

	DataSet IUsers.OpenUserDashboard(ILVisionForm args, int userid)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserDashboard
		return this.OpenUserDashboard(args, userid);
	}

	public DataSet OpenDashboard(ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($" dbdl_LanguageID = <PARAM_NUM>{args.LanguageID}</PARAM> ");
		stringBuilder.AppendLine(" AND exists (");
		stringBuilder.AppendLine("\tselect 1 from LV_Users {NOLOCK} ");
		stringBuilder.AppendLine($"\twhere (LV_Users.usr_ID = <PARAM_NUM>{args.UserID}</PARAM> and LV_Users.usr_AllDashboardsLED = 1) or ");
		stringBuilder.AppendLine("\texists (");
		stringBuilder.AppendLine("\t\tselect 1 from LV_UserDBoardRights {NOLOCK}");
		stringBuilder.AppendLine("\t\twhere LV_Users.usr_ID = LV_UserDBoardRights.ubr_UserID and ");
		stringBuilder.AppendLine($"\t\tLV_Users.usr_ID = <PARAM_NUM>{args.UserID}</PARAM> and ");
		stringBuilder.AppendLine("\t\tLV_UserDBoardRights.ubr_DashboardID = dbd_ID) or exists (");
		stringBuilder.AppendLine("\t\t\tselect 1 from LV_UserCategory {NOLOCK} ");
		stringBuilder.AppendLine("\t\t\tinner join LV_UserRoles {NOLOCK} ");
		stringBuilder.AppendLine("\t\t\t\ton LV_UserRoles.uro_CategoryID = LV_UserCategory.usc_ID and ");
		stringBuilder.AppendLine($"\t\t\t\tLV_UserRoles.uro_UserID = <PARAM_NUM>{args.UserID}</PARAM> ");
		stringBuilder.AppendLine("\t\t\twhere LV_UserCategory.usc_AllDashboardsLED = 1 or exists (");
		stringBuilder.AppendLine("\t\t\t\tselect 1 from LV_UserCategoryDBoardRights");
		stringBuilder.AppendLine("\t\t\t\twhere udr_UserCategoryID = usc_ID and udr_DashboardID = dbd_ID)");
		stringBuilder.AppendLine("\t\t\t)");
		stringBuilder.AppendLine("\t\t)");
		using IDbConnection dbConnection = DBConnection.Open(args);
		DataSet result = new Routines().SelectTable(null, ParcelSQL.Open(args, "COM_Dashboard", "COM_Dashboard.*, COM_DashboardLang.dbdl_Description", stringBuilder.ToString(), SQLTools.LockingTypes.NO_LOCK, "INNER JOIN COM_DashboardLang {NOLOCK}    ON COM_Dashboard.dbd_ID = COM_DashboardLang.dbdl_DashboardID"), args, dbConnection, null);
		dbConnection.Close();
		return result;
	}

	DataSet IUsers.OpenDashboard(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenDashboard
		return this.OpenDashboard(args);
	}

	public DataSet GetUserInfo(string UserName, string Password, ILVisionForm args)
	{
		return _GetUserInfo(UserName, Password, isVoicePassword: false, args, IsValidatedByDomain: false);
	}

	DataSet IUsers.GetUserInfo(string UserName, string Password, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserInfo
		return this.GetUserInfo(UserName, Password, args);
	}

	public DataSet GetUserLoginInfo(string UserName, string Password, ILVisionForm args)
	{
		return _GetUserLoginInfo(UserName, Password, isVoicePassword: false, args, IsValidatedByDomain: false, null);
	}

	DataSet IUsers.GetUserLoginInfo(string UserName, string Password, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserLoginInfo
		return this.GetUserLoginInfo(UserName, Password, args);
	}

	public DataSet GetUserLoginInfo(string UserName, string Password, ILVisionForm args, bool IsValidatedByDomain)
	{
		return _GetUserLoginInfo(UserName, Password, isVoicePassword: false, args, IsValidatedByDomain, null);
	}

	public DataSet GetUserLoginInfo(string UserName, string Password, ILVisionForm args, bool IsValidatedByDomain, string domain)
	{
		return _GetUserLoginInfo(UserName, Password, isVoicePassword: false, args, IsValidatedByDomain, domain);
	}

	public DataSet GetVoiceUserInfo(string UserName, string Password, ILVisionForm args)
	{
		return _GetUserInfo(UserName, Password, isVoicePassword: true, args, IsValidatedByDomain: false);
	}

	DataSet IUsers.GetVoiceUserInfo(string UserName, string Password, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetVoiceUserInfo
		return this.GetVoiceUserInfo(UserName, Password, args);
	}

	public DataSet GetVoiceUserLoginInfo(string UserName, string Password, ILVisionForm args)
	{
		return _GetUserLoginInfo(UserName, Password, isVoicePassword: true, args, IsValidatedByDomain: false, null);
	}

	DataSet IUsers.GetVoiceUserLoginInfo(string UserName, string Password, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetVoiceUserLoginInfo
		return this.GetVoiceUserLoginInfo(UserName, Password, args);
	}

	public DataSet GetVoiceUserInfo(string UserName, string Password, ILVisionForm args, bool IsValidatedByDomain)
	{
		return _GetUserInfo(UserName, Password, isVoicePassword: true, args, IsValidatedByDomain);
	}

	private DataSet _GetUserInfo(string UserName, string Password, bool isVoicePassword, ILVisionForm args, bool IsValidatedByDomain)
	{
		if (Operators.CompareString(args.ConnectionString, "", TextCompare: false) == 0)
		{
			return null;
		}
		string domain = "";
		int num = 0;
		int num2 = 0;
		if (!isVoicePassword)
		{
			DataSet dataSet;
			try
			{
				dataSet = modTools.DBRoutines.SelectTable(ParametersSQLSelect.LV_SystemParameters(args, "sys_UserValidationType, sys_UserValidationDomain", "", "", SQLTools.LockingTypes.NO_LOCK), args);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataSet = null;
				ProjectData.ClearProjectError();
			}
			if (!DatasetExtensions.IsEmpty(dataSet))
			{
				domain = ((!dataSet.Tables[0].Columns.Contains("sys_UserValidationDomain") || dataSet.Tables[0].Rows[0].IsNull("sys_UserValidationDomain") || Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString(), "", TextCompare: false) == 0) ? null : dataSet.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString());
				if (dataSet.Tables[0].Columns.Contains("sys_UserValidationType") && !dataSet.Tables[0].Rows[0].IsNull("sys_UserValidationType"))
				{
					if (Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
					{
						num = 1;
					}
					else if (Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
					{
						num = 2;
					}
				}
			}
		}
		string text = DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>") + " AND (usr_EncryptedLED = 0 OR usr_EncryptedLED IS NULL)";
		if (!isVoicePassword)
		{
			if (num == 0)
			{
				text = text + " AND usr_Password = <PARAM_CHAR>'" + Password + "'</PARAM>";
			}
		}
		else
		{
			text = text + " AND usr_VoicePassword = <PARAM_CHAR>'" + Password + "'</PARAM>";
		}
		if (args.LogisticSiteID != 0)
		{
			text = text + " AND usr_LogisticSiteID = " + Conversions.ToString(args.LogisticSiteID);
		}
		DataSet dataSet2 = modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
		if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0 && dataSet2.Tables[0].Columns.Contains("usr_InactiveLED") && !dataSet2.Tables[0].Rows[0].IsNull("usr_InactiveLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet2.Tables[0].Rows[0]["usr_InactiveLED"])) == 1)
		{
			return dataSet2.Clone();
		}
		if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
		{
			if (isVoicePassword)
			{
				return dataSet2;
			}
			num2 = 0;
			if (dataSet2.Tables[0].Columns.Contains("usr_UserValidationType") && !dataSet2.Tables[0].Rows[0].IsNull("usr_UserValidationType"))
			{
				if (Operators.CompareString(dataSet2.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
				{
					num2 = 1;
				}
				else if (Operators.CompareString(dataSet2.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
				{
					num2 = 2;
				}
			}
			if (IsValidatedByDomain || num2 == 1 || num == 1)
			{
				if (IsValidatedByDomain || ValidateDomainUser(args, UserName, Password, domain))
				{
					return dataSet2;
				}
				return dataSet2.Clone();
			}
			if (!dataSet2.Tables[0].Rows[0].IsNull("usr_Password") && Operators.CompareString(Password, dataSet2.Tables[0].Rows[0]["usr_Password"].ToString(), TextCompare: false) == 0)
			{
				return dataSet2;
			}
		}
		try
		{
			text = DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>");
			if (args.LogisticSiteID != 0)
			{
				text = text + " AND usr_LogisticSiteID = " + Conversions.ToString(args.LogisticSiteID);
			}
			dataSet2 = modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
			if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
			{
				CCrypto cCrypto = new CCrypto();
				string left = cCrypto.EncryptString(Password, utf8: false);
				foreach (DataRow row in dataSet2.Tables[0].Rows)
				{
					if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0 && dataSet2.Tables[0].Columns.Contains("usr_InactiveLED") && !row.IsNull("usr_InactiveLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["usr_InactiveLED"])) == 1)
					{
						continue;
					}
					if (!isVoicePassword)
					{
						num2 = 0;
						if (row.Table.Columns.Contains("usr_UserValidationType") && !row.IsNull("usr_UserValidationType"))
						{
							if (Operators.CompareString(row["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
							{
								num2 = 1;
							}
							else if (Operators.CompareString(row["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
							{
								num2 = 2;
							}
						}
						if (IsValidatedByDomain || num2 == 1 || num == 1)
						{
							if (IsValidatedByDomain || ValidateDomainUser(args, UserName, Password, domain))
							{
								DataSet dataSet3 = dataSet2.Clone();
								dataSet3.Merge(new DataRow[1] { row });
								return dataSet3;
							}
						}
						else if (!row.IsNull("usr_Password") && Operators.CompareString(left, row["usr_Password"].ToString(), TextCompare: false) == 0)
						{
							DataSet dataSet3 = dataSet2.Clone();
							dataSet3.Merge(new DataRow[1] { row });
							return dataSet3;
						}
					}
					else if (!row.IsNull("usr_VoicePassword") && Operators.CompareString(left, row["usr_VoicePassword"].ToString(), TextCompare: false) == 0)
					{
						DataSet dataSet3 = dataSet2.Clone();
						dataSet3.Merge(new DataRow[1] { row });
						return dataSet3;
					}
				}
				cCrypto = new CCrypto();
				left = cCrypto.EncryptString(Password, utf8: true);
				foreach (DataRow row2 in dataSet2.Tables[0].Rows)
				{
					if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0 && dataSet2.Tables[0].Columns.Contains("usr_InactiveLED") && !row2.IsNull("usr_InactiveLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["usr_InactiveLED"])) == 1)
					{
						continue;
					}
					if (!isVoicePassword)
					{
						num2 = 0;
						if (row2.Table.Columns.Contains("usr_UserValidationType") && !row2.IsNull("usr_UserValidationType"))
						{
							if (Operators.CompareString(row2["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
							{
								num2 = 1;
							}
							else if (Operators.CompareString(row2["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
							{
								num2 = 2;
							}
						}
						if (IsValidatedByDomain || num2 == 1 || num == 1)
						{
							if (IsValidatedByDomain || ValidateDomainUser(args, UserName, Password, domain))
							{
								DataSet dataSet3 = dataSet2.Clone();
								dataSet3.Merge(new DataRow[1] { row2 });
								return dataSet3;
							}
						}
						else if (!row2.IsNull("usr_Password") && Operators.CompareString(left, row2["usr_Password"].ToString(), TextCompare: false) == 0)
						{
							DataSet dataSet3 = dataSet2.Clone();
							dataSet3.Merge(new DataRow[1] { row2 });
							return dataSet3;
						}
					}
					else if (!row2.IsNull("usr_VoicePassword") && Operators.CompareString(left, row2["usr_VoicePassword"].ToString(), TextCompare: false) == 0)
					{
						DataSet dataSet3 = dataSet2.Clone();
						dataSet3.Merge(new DataRow[1] { row2 });
						return dataSet3;
					}
				}
			}
		}
		catch (InvalidUserNameOrPasswordException ex3)
		{
			ProjectData.SetProjectError(ex3);
			InvalidUserNameOrPasswordException ex4 = ex3;
			throw new Exception("Invalid user name or password");
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return dataSet2?.Clone();
	}

	private bool ValidateDomainUser(ILVisionForm args, string username, string password, string domain)
	{
		if (Operators.CompareString(password, "** DOMAIN **", TextCompare: false) == 0)
		{
			return true;
		}
		using PrincipalContext principalContext = new PrincipalContext(ContextType.Domain, domain);
		if (!principalContext.ValidateCredentials(username, password))
		{
			throw new InvalidUserNameOrPasswordException("Invliid user name or password");
		}
		return true;
	}

	public int GetLogonType(string UserName, ILVisionForm args)
	{
		string text = "";
		int num = 0;
		int num2 = 0;
		DataSet dataSet = null;
		DataSet dataSet2 = modTools.DBRoutines.SelectTable(UsersSQLSelect.lv_Users(args, "*", DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>"), "", SQLTools.LockingTypes.NO_LOCK), args);
		if (DatasetExtensions.IsEmpty(dataSet2))
		{
			return -1;
		}
		dataSet = modTools.DBRoutines.SelectTable("LV_SystemParameters", ParametersSQLSelect.LV_SystemParameters(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
		if (!DatasetExtensions.IsEmpty(dataSet))
		{
			if (dataSet.Tables[0].Columns.Contains("sys_UserValidationDomain") && !dataSet.Tables[0].Rows[0].IsNull("sys_UserValidationDomain") && Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString(), "", TextCompare: false) != 0)
			{
				text = dataSet.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString();
			}
			else
			{
				text = null;
			}
			if (dataSet.Tables[0].Columns.Contains("sys_UserValidationType") && !dataSet.Tables[0].Rows[0].IsNull("sys_UserValidationType"))
			{
				if (Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
				{
					return 1;
				}
				if (Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "0", TextCompare: false) == 0)
				{
					return 0;
				}
				if (Operators.CompareString(dataSet.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
				{
					num = 2;
				}
			}
		}
		if (num == 2 && dataSet2.Tables[0].Columns.Contains("usr_UserValidationType") && !dataSet2.Tables[0].Rows[0].IsNull("usr_UserValidationType"))
		{
			if (Operators.CompareString(dataSet2.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
			{
				return 1;
			}
			if (Operators.CompareString(dataSet2.Tables[0].Rows[0]["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
			{
				return 2;
			}
		}
		return 0;
	}

	int IUsers.GetLogonType(string UserName, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetLogonType
		return this.GetLogonType(UserName, args);
	}

	private DataSet _GetUserLoginInfo(string UserName, string Password, bool isVoicePassword, ILVisionForm args, bool IsValidatedByDomain, string UserDomain)
	{
		string empty = string.Empty;
		DataSet dataSet = null;
		DataSet dataSet2 = null;
		DataRow dataRow = null;
		DataSet dataSet3 = null;
		if (Operators.CompareString(args.ConnectionString, "", TextCompare: false) == 0)
		{
			return null;
		}
		string text = "";
		int num = 0;
		int num2 = 0;
		DataSet dataSet4 = null;
		dataSet4 = modTools.DBRoutines.SelectTable("LV_SystemParameters", ParametersSQLSelect.LV_SystemParameters(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
		if (!isVoicePassword && !DatasetExtensions.IsEmpty(dataSet4))
		{
			text = ((!dataSet4.Tables[0].Columns.Contains("sys_UserValidationDomain") || dataSet4.Tables[0].Rows[0].IsNull("sys_UserValidationDomain") || Operators.CompareString(dataSet4.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString(), "", TextCompare: false) == 0) ? null : dataSet4.Tables[0].Rows[0]["sys_UserValidationDomain"].ToString());
			if (dataSet4.Tables[0].Columns.Contains("sys_UserValidationType") && !dataSet4.Tables[0].Rows[0].IsNull("sys_UserValidationType"))
			{
				if (Operators.CompareString(dataSet4.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
				{
					num = 1;
				}
				else if (Operators.CompareString(dataSet4.Tables[0].Rows[0]["sys_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
				{
					num = 2;
				}
			}
		}
		empty = DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>") + " AND (usr_EncryptedLED = 0 OR usr_EncryptedLED IS NULL)";
		if (!isVoicePassword)
		{
			if (num == 0)
			{
				empty = empty + " AND usr_Password = <PARAM_CHAR>'" + Password + "'</PARAM>";
			}
		}
		else
		{
			empty = empty + " AND usr_VoicePassword = <PARAM_CHAR>'" + Password + "'</PARAM>";
		}
		dataSet = modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", empty, "", SQLTools.LockingTypes.NO_LOCK), args);
		if (dataSet.Tables[0].Rows.Count == 0)
		{
			try
			{
				empty = DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>");
				dataSet = modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", empty, "", SQLTools.LockingTypes.NO_LOCK), args);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					CCrypto cCrypto = new CCrypto();
					string left = cCrypto.EncryptString(Password, utf8: false);
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && dataSet.Tables[0].Columns.Contains("usr_InactiveLED") && !row.IsNull("usr_InactiveLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["usr_InactiveLED"])) == 1)
						{
							continue;
						}
						if (!isVoicePassword)
						{
							num2 = 0;
							if (row.Table.Columns.Contains("usr_UserValidationType") && !row.IsNull("usr_UserValidationType"))
							{
								if (Operators.CompareString(row["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
								{
									num2 = 1;
								}
								else if (Operators.CompareString(row["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
								{
									num2 = 2;
								}
							}
							if (IsValidatedByDomain || num2 == 1 || num == 1)
							{
								if ((string.IsNullOrEmpty(text) || string.IsNullOrEmpty(UserDomain) || text.Equals(UserDomain, StringComparison.InvariantCultureIgnoreCase)) && (IsValidatedByDomain || ValidateDomainUser(args, UserName, Password, text)))
								{
									dataSet3 = dataSet.Clone();
									dataSet3.Merge(new DataRow[1] { row });
									break;
								}
							}
							else if (!row.IsNull("usr_Password") && Operators.CompareString(left, row["usr_Password"].ToString(), TextCompare: false) == 0)
							{
								dataSet3 = dataSet.Clone();
								dataSet3.Merge(new DataRow[1] { row });
								break;
							}
						}
						else if (!row.IsNull("usr_VoicePassword") && Operators.CompareString(left, row["usr_VoicePassword"].ToString(), TextCompare: false) == 0)
						{
							dataSet3 = dataSet.Clone();
							dataSet3.Merge(new DataRow[1] { row });
							break;
						}
					}
					if (DatasetExtensions.IsEmpty(dataSet3))
					{
						cCrypto = new CCrypto();
						left = cCrypto.EncryptString(Password, utf8: true);
						foreach (DataRow row2 in dataSet.Tables[0].Rows)
						{
							if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0 && dataSet.Tables[0].Columns.Contains("usr_InactiveLED") && !row2.IsNull("usr_InactiveLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["usr_InactiveLED"])) == 1)
							{
								continue;
							}
							if (!isVoicePassword)
							{
								num2 = 0;
								if (row2.Table.Columns.Contains("usr_UserValidationType") && !row2.IsNull("usr_UserValidationType"))
								{
									if (Operators.CompareString(row2["usr_UserValidationType"].ToString(), "1", TextCompare: false) == 0)
									{
										num2 = 1;
									}
									else if (Operators.CompareString(row2["usr_UserValidationType"].ToString(), "2", TextCompare: false) == 0)
									{
										num2 = 2;
									}
								}
								if (IsValidatedByDomain || num2 == 1 || num == 1)
								{
									if (IsValidatedByDomain || ValidateDomainUser(args, UserName, Password, text))
									{
										dataSet3 = dataSet.Clone();
										dataSet3.Merge(new DataRow[1] { row2 });
										break;
									}
								}
								else if (!row2.IsNull("usr_Password") && Operators.CompareString(left, row2["usr_Password"].ToString(), TextCompare: false) == 0)
								{
									dataSet3 = dataSet.Clone();
									dataSet3.Merge(new DataRow[1] { row2 });
									break;
								}
							}
							else if (!row2.IsNull("usr_VoicePassword") && Operators.CompareString(left, row2["usr_VoicePassword"].ToString(), TextCompare: false) == 0)
							{
								dataSet3 = dataSet.Clone();
								dataSet3.Merge(new DataRow[1] { row2 });
								break;
							}
						}
					}
				}
			}
			catch (InvalidUserNameOrPasswordException ex)
			{
				ProjectData.SetProjectError(ex);
				InvalidUserNameOrPasswordException ex2 = ex;
				throw new Exception("Invalid user name or password");
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			dataSet = ((dataSet3 == null) ? dataSet.Clone() : dataSet3);
		}
		if (dataSet.Tables[0].Rows.Count == 0)
		{
			return dataSet;
		}
		if (num != 1 && num2 != 1 && dataSet.Tables[0].Columns.Contains("usr_PasswordChangedDate") && !dataSet4.Tables[0].Rows[0].IsNull("sys_PasswordDuration") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["sys_PasswordDuration"])) > 0)
		{
			DateTime date = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(DBFunctions.ServerDate(args), args)));
			long num3 = default;
			if (!dataSet.Tables[0].Rows[0].IsNull("usr_PasswordChangedDate"))
			{
				num3 = DateAndTime.DateDiff(DateInterval.Day, Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["usr_PasswordChangedDate"])), date);
			}
			if (dataSet.Tables[0].Rows[0].IsNull("usr_PasswordChangedDate") || num3 > Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["sys_PasswordDuration"])))
			{
				dataSet.Tables[0].Columns.Add("_EXPIRED_", typeof(int));
				dataSet.Tables[0].Rows[0]["_EXPIRED_"] = 1;
			}
		}
		if (!dataSet.Tables[0].Rows[0].IsNull("usr_AllLSLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["usr_AllLSLED"])) == 1)
		{
			return dataSet;
		}
		if (dataSet4.Tables[0].Rows[0].IsNull("sys_UseLSAccessLED") || Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet4.Tables[0].Rows[0]["sys_UseLSAccessLED"])) == 0)
		{
			return dataSet;
		}
		dataSet2 = modTools.DBRoutines.SelectTable("COM_LSUserAccess", UsersSQLSelect.COM_LSUserAccess(args, "*", " lua_UserID = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["usr_ID"]))), "", SQLTools.LockingTypes.NO_LOCK), args);
		if (dataSet2 == null || dataSet2.Tables[0].Rows.Count == 0)
		{
			return dataSet.Clone();
		}
		if (args.LogisticUnitID == 0 && args.LogisticSiteID == 0 && !dataSet.Tables[0].Rows[0].IsNull("usr_LogisticSiteID"))
		{
			args.LogisticSiteID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["usr_LogisticSiteID"]));
			if (!dataSet.Tables[0].Rows[0].IsNull("usr_LogisticUnitID"))
			{
				args.LogisticUnitID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["usr_LogisticUnitID"]));
			}
		}
		foreach (DataRow row3 in dataSet2.Tables[0].Rows)
		{
			if (!row3.IsNull("lua_LogisticSiteID") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3["lua_LogisticSiteID"])) == args.LogisticSiteID)
			{
				return dataSet;
			}
		}
		return dataSet.Clone();
	}

	public DataSet GetUserByPersonName(string FullName, ILVisionForm args)
	{
		string text = modTools.DBRoutines.CheckQuote(args, FullName.ToUpper(CultureInfo.InvariantCulture));
		string text2 = DBFunctions.SQLUpper(args, "per_LastName") + " " + DBFunctions.SQLAdd(args) + " " + DBFunctions.SQLUpper(args, "per_FirstName");
		text2 = text2 + " = <PARAM_CHAR>'" + text + "'</PARAM> ";
		return modTools.DBRoutines.SelectTable("COM_Person", UsersSQLSelect.COM_Person(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUserByPersonName(string FullName, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserByPersonName
		return this.GetUserByPersonName(FullName, args);
	}

	public DataSet GetUserByPersonCode(string Code, ILVisionForm args)
	{
		string text = DBFunctions.SQLUpper(args, "per_code") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + Code + "'</PARAM>") + " ";
		return modTools.DBRoutines.SelectTable("COM_Person", UsersSQLSelect.COM_Person(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUserByPersonCode(string Code, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserByPersonCode
		return this.GetUserByPersonCode(Code, args);
	}

	public DataSet SearchUser(DataSet dsCriteria, string Identity, ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		string text = "V_Users " + SQLTools.ExtraSQL(args, SQLTools.LockingTypes.NO_LOCK) + " " + ExtraFrom;
		string text2 = "V_Users.*";
		string text3 = "";
		if (Operators.CompareString(ExtraFields, string.Empty, TextCompare: false) != 0)
		{
			text2 = text2 + ", " + ExtraFields;
		}
		if (dsCriteria.Tables.Contains("LV_UserDepositor") && !DatasetExtensions.IsEmpty(dsCriteria.Tables["LV_UserDepositor"]))
		{
			string text4 = SQLTools.ExtraSQL(args, SQLTools.LockingTypes.NO_LOCK);
			text3 = " ( usr_ID in (select usd_UserID from LV_UserDepositor " + text4 + " where usd_DepositorID = <PARAM_NUM>" + dsCriteria.Tables["LV_UserDepositor"].Rows[0]["sql_fieldValue"].ToString() + "</PARAM>) ";
			text3 += " or usr_AllDepositorsLED = 1) ";
			dsCriteria.Tables.Remove("LV_UserDepositor");
		}
		string text5 = modTools.DBRoutines.GetSearchSQL(dsCriteria, Identity, args);
		if ((Operators.CompareString(text5, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0))
		{
			text5 = text5 + " AND " + text3;
		}
		else if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
		{
			text5 = " where " + text3;
		}
		if (Operators.CompareString(ExtraWhere, string.Empty, TextCompare: false) != 0)
		{
			if (Operators.CompareString(text5, string.Empty, TextCompare: false) != 0)
			{
				text5 += " AND ";
			}
			text5 += ExtraWhere;
		}
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_UsersEx(args, text, text2, text5, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.SearchUser(DataSet dsCriteria, string Identity, ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchUser
		return this.SearchUser(dsCriteria, Identity, args, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchUsers(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.SearchUsers(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchUsers
		return this.SearchUsers(args);
	}

	public DataSet SearchUsers(ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		string text = "V_Users " + SQLTools.ExtraSQL(args, SQLTools.LockingTypes.NO_LOCK) + " " + ExtraFrom;
		string text2 = "V_Users.*";
		if (Operators.CompareString(ExtraFields, string.Empty, TextCompare: false) != 0)
		{
			text2 = text2 + ", " + ExtraFields;
		}
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_UsersEx(args, text, text2, ExtraWhere, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.SearchUsers(ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchUsers
		return this.SearchUsers(args, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet ViewUsers(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", "usr_LogisticSiteID = " + Conversions.ToString(args.LogisticSiteID), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.ViewUsers(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ViewUsers
		return this.ViewUsers(args);
	}

	public DataSet GetUserByID(long id, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", "usr_ID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUserByID(long id, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserByID
		return this.GetUserByID(id, args);
	}

	public DataSet GetUsersLike(string strLike, ILVisionForm args)
	{
		string text = null;
		if (Operators.CompareString(strLike, string.Empty, TextCompare: false) != 0)
		{
			text = DBFunctions.SQLUpper(args, "usr_Name") + " LIKE " + DBFunctions.SQLUpper(args, "'%" + modTools.DBRoutines.CheckQuote(args, strLike) + "%'") + " or " + DBFunctions.SQLUpper(args, "usr_Code") + " LIKE " + DBFunctions.SQLUpper(args, "'%" + modTools.DBRoutines.CheckQuote(args, strLike) + "%'");
		}
		return modTools.DBRoutines.SelectTable("V_Users", UsersSQLSelect.v_Users(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUsersLike(string strLike, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUsersLike
		return this.GetUsersLike(strLike, args);
	}

	public int UpdateUsers(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0 && ds.Tables[0].Columns.Contains("usr_EncryptedLED"))
				{
					CCrypto cCrypto = new CCrypto();
					foreach (DataRow row in ds.Tables[0].Rows)
					{
						if (row.RowState == DataRowState.Added)
						{
							row["usr_Password"] = cCrypto.EncryptString(row["usr_Password"].ToString(), utf8: true);
							row["usr_EncryptedLED"] = 1;
							if (row.Table.Columns.Contains("usr_VoicePassword") && !row.IsNull("usr_VoicePassword"))
							{
								row["usr_VoicePassword"] = cCrypto.EncryptString(row["usr_VoicePassword"].ToString(), utf8: true);
							}
						}
						else
						{
							if (row.RowState != DataRowState.Modified)
							{
								continue;
							}
							if (row.Table.Columns.Contains("usr_VoicePassword") && !row.IsNull("usr_VoicePassword") && Operators.CompareString(IsFieldNull(RuntimeHelpers.GetObjectValue(row["usr_VoicePassword"]), "").ToString(), IsFieldNull(RuntimeHelpers.GetObjectValue(row["usr_VoicePassword", DataRowVersion.Original]), "").ToString(), TextCompare: false) != 0)
							{
								row["usr_VoicePassword"] = cCrypto.EncryptString(row["usr_VoicePassword"].ToString(), utf8: true);
							}
							if (row.IsNull("usr_EncryptedLED") || Operators.CompareString(IsFieldNull(RuntimeHelpers.GetObjectValue(row["usr_Password"]), "").ToString(), IsFieldNull(RuntimeHelpers.GetObjectValue(row["usr_Password", DataRowVersion.Original]), "").ToString(), TextCompare: false) != 0)
							{
								row["usr_Password"] = cCrypto.EncryptString(row["usr_Password"].ToString(), utf8: true);
								row["usr_EncryptedLED"] = 1;
								if (row.Table.Columns.Contains("usr_PasswordChangedDate") && args.Parameters["sys_PasswordDuration"] != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(args.Parameters["sys_PasswordDuration"])) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(args.Parameters["sys_PasswordDuration"])) > 0)
								{
									row["usr_PasswordChangedDate"] = DateTime.Now;
								}
							}
						}
					}
				}
				return UsersSQLDataset.LV_Users(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUsers(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUsers
		return this.UpdateUsers(ref ds, args);
	}

	public DataSet getUserCategories(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("v_UserCategory", UsersSQLSelect.V_UserCategory(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.getUserCategories(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in getUserCategories
		return this.getUserCategories(args);
	}

	public DataSet UserCategoriesByUserID(int UserID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_UserRoleInfo", UsersSQLSelect.V_UserRoleInfo(args, "*", " uro_UserID = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.UserCategoriesByUserID(int UserID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UserCategoriesByUserID
		return this.UserCategoriesByUserID(UserID, args);
	}

	public int UpdateUserCategories(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserCategory(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserCategories(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserCategories
		return this.UpdateUserCategories(ref ds, args);
	}

	public int UpdateUserRoles(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserRoles(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserRoles(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserRoles
		return this.UpdateUserRoles(ref ds, args);
	}

	public DataSet GetDepartments(ILVisionForm args)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(args.Parameters["V_CompanyDepartment_Dataset"]);
		if (objectValue != null)
		{
			return ((DataSet)objectValue).Copy();
		}
		DataSet dataSet = modTools.DBRoutines.SelectTable("V_CompanyDepartment", CompanySQLSelect.V_CompanyDepartment(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
		args.Parameters.Add("V_CompanyDepartment_Dataset", dataSet.Copy());
		return dataSet;
	}

	DataSet IUsers.GetDepartments(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetDepartments
		return this.GetDepartments(args);
	}

	public DataSet GetEmployees(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Employee", UsersSQLSelect.V_Employee(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetEmployees(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEmployees
		return this.GetEmployees(args);
	}

	public DataSet GetEmployees(string strLike, ILVisionForm args)
	{
		string text = null;
		if (Operators.CompareString(strLike, string.Empty, TextCompare: false) != 0)
		{
			text = DBFunctions.SQLUpper(args, "Name") + " LIKE " + DBFunctions.SQLUpper(args, "'%" + modTools.DBRoutines.CheckQuote(args, strLike) + "%'");
		}
		return modTools.DBRoutines.SelectTable("V_Employee", UsersSQLSelect.V_Employee(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetEmployees(string strLike, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEmployees
		return this.GetEmployees(strLike, args);
	}

	public DataSet GetPersons(string strLike, ILVisionForm args)
	{
		string text = null;
		if (Operators.CompareString(strLike, string.Empty, TextCompare: false) != 0)
		{
			text = DBFunctions.SQLUpper(args, "Name") + " LIKE " + DBFunctions.SQLUpper(args, "'%" + modTools.DBRoutines.CheckQuote(args, strLike) + "%'");
		}
		return modTools.DBRoutines.SelectTable("V_Person", UsersSQLSelect.V_Person(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetPersons(string strLike, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetPersons
		return this.GetPersons(strLike, args);
	}

	public DataSet GetPerson(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Person", UsersSQLSelect.V_Person(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetPersons(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetPerson
		return this.GetPerson(args);
	}

	public DataSet GetDepartmentFromId(long id, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_CompanyDepartment", CompanySQLSelect.V_CompanyDepartment(args, "*", " cmd_Id = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetDepartmentFromId(long id, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetDepartmentFromId
		return this.GetDepartmentFromId(id, args);
	}

	public int UpdateDepartments(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				args.Parameters.Remove("V_CompanyDepartment_Dataset");
				return UsersSQLDataset.LV_CompanyDepartment(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateDepartments(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateDepartments
		return this.UpdateDepartments(ref ds, args);
	}

	public bool GetUserRights(int UserID, bool bSelect, bool bInsert, bool bUpdate, bool bDelete, bool bPrint, bool bExport, string SecurityCode, ILVisionForm args)
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		bool flag5 = true;
		bool flag6 = true;
		DataSet dataSet = modTools.DBRoutines.SelectTable(UsersSQLSelect.V_UserRights(args, "*", " uro_UserID = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM> AND frm_SecurityCode = <PARAM_CHAR>'" + SecurityCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
		if (dataSet.Tables[0].Rows.Count == 0)
		{
			return false;
		}
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rSelect"])) == 0)
			{
				flag = false;
			}
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rInsert"])) == 0)
			{
				flag2 = false;
			}
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rUpdate"])) == 0)
			{
				flag3 = false;
			}
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rDelete"])) == 0)
			{
				flag4 = false;
			}
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rPrint"])) == 0)
			{
				flag5 = false;
			}
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["rExport"])) == 0)
			{
				flag6 = false;
			}
		}
		if (bSelect && !flag)
		{
			return false;
		}
		if (bInsert && !flag2)
		{
			return false;
		}
		if (bUpdate && !flag3)
		{
			return false;
		}
		if (bDelete && !flag4)
		{
			return false;
		}
		if (bPrint && !flag5)
		{
			return false;
		}
		if (bExport && !flag6)
		{
			return false;
		}
		return true;
	}

	bool IUsers.GetUserRights(int UserID, bool bSelect, bool bInsert, bool bUpdate, bool bDelete, bool bPrint, bool bExport, string SecurityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserRights
		return this.GetUserRights(UserID, bSelect, bInsert, bUpdate, bDelete, bPrint, bExport, SecurityCode, args);
	}

	public DataSet GetRoleByUserID(int UserID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_RoleCategoryDescription", UsersSQLSelect.V_RoleCategoryDescription(args, "*", " uro_UserID = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetRoleByUserID(int UserID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetRoleByUserID
		return this.GetRoleByUserID(UserID, args);
	}

	public DataSet OpenUserType(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_UserType", UsersSQLSelect.V_UserType(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserType(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserType
		return this.OpenUserType(args);
	}

	public DataSet OpenUserCategoryFormRightsByGroup(int CategoryID, string GroupMessageCode, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_FormUserRights", UsersSQLSelect.V_FormUserRights(args, "*", " ucr_CategoryID = <PARAM_NUM>" + Conversions.ToString(CategoryID) + "</PARAM> and GroupDescription = <PARAM_CHAR>'" + GroupMessageCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserCategoryFormRightsByGroup(int CategoryID, string GroupMessageCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserCategoryFormRightsByGroup
		return this.OpenUserCategoryFormRightsByGroup(CategoryID, GroupMessageCode, args);
	}

	public DataSet GetUserCategoryFieldRights(int CategoryID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("LV_UserCategoryFieldRights", UsersSQLSelect.LV_UserCategoryFieldRights(args, "*", " ufr_CategoryID = <PARAM_NUM>" + Conversions.ToString(CategoryID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUserCategoryFieldRights(int CategoryID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserCategoryFieldRights
		return this.GetUserCategoryFieldRights(CategoryID, args);
	}

	public DataSet OpenAccessRights(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_AccessRight", UsersSQLSelect.V_AccessRight(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenAccessRights(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenAccessRights
		return this.OpenAccessRights(args);
	}

	public DataSet OpenForms(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Forms", UsersSQLSelect.V_Forms(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenForms(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenForms
		return this.OpenForms(args);
	}

	public DataSet OpenFormsOrderByDescription(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Forms", UsersSQLSelect.V_Forms(args, "*", "", "FormDescription", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenFormsOrderByDescription(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenFormsOrderByDescription
		return this.OpenFormsOrderByDescription(args);
	}

	public DataSet OpenFormsBySecurityCode(string SecurityCode, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Forms", UsersSQLSelect.V_Forms(args, "*", " frm_SecurityCode = <PARAM_CHAR>'" + SecurityCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenFormsBySecurityCode(string SecurityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenFormsBySecurityCode
		return this.OpenFormsBySecurityCode(SecurityCode, args);
	}

	public DataSet OpenFormsByGroup(string GroupMessageCode, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Forms", UsersSQLSelect.V_Forms(args, "*", "GroupDescription = <PARAM_CHAR>'" + GroupMessageCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenFormsByGroup(string GroupMessageCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenFormsByGroup
		return this.OpenFormsByGroup(GroupMessageCode, args);
	}

	public DataSet OpenFormGroups(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable(UsersSQLSelect.V_Forms(args, "distinct GroupDescription", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenFormGroups(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenFormGroups
		return this.OpenFormGroups(args);
	}

	public DataSet OpenUserDepositorTable(int userID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("LV_UserDepositor", UsersSQLSelect.LV_UserDepositor(args, "*", "usd_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserDepositorTable(int userID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserDepositorTable
		return this.OpenUserDepositorTable(userID, args);
	}

	public DataSet OpenUserDepositors(int UserId, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_UserDepositors", UsersSQLSelect.V_UserDepositors(args, "*", "usd_UserID = <PARAM_NUM>" + Conversions.ToString(UserId) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserDepositors(int UserId, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserDepositors
		return this.OpenUserDepositors(UserId, args);
	}

	public int UpdateUserDepositors(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserDepositors(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserDepositors(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserDepositors
		return this.UpdateUserDepositors(ref ds, args);
	}

	public DataSet OpenFields(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Fields", UsersSQLSelect.V_Fields(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenFields(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenFields
		return this.OpenFields(args);
	}

	public DataSet FormRightsByCategories(string strCategoryIDs, string strSecurityCode, ILVisionForm args)
	{
		string text = ((Strings.Split(strCategoryIDs, ",").Length <= 1) ? ("ucr_CategoryId = <PARAM_NUM>" + strCategoryIDs + "</PARAM> AND ") : ("ucr_CategoryId IN (<PARAM_ARRAYNUM>" + strCategoryIDs + "</PARAM>) AND "));
		text = text + DBFunctions.SQLUpper(args, "frm_SecurityCode") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + strSecurityCode + "'</PARAM>");
		return modTools.DBRoutines.SelectTable("V_FormUserRights", UsersSQLSelect.V_FormUserRights(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.FormRightsByCategories(string strCategoryIDs, string strSecurityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in FormRightsByCategories
		return this.FormRightsByCategories(strCategoryIDs, strSecurityCode, args);
	}

	public DataSet FieldRightsByCategories(string strCategoryIDs, int FormId, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable(UsersSQLSelect.V_UserCategoryFieldRights(args, "*", "ufr_CategoryId IN (<PARAM_ARRAYNUM>" + strCategoryIDs + "</PARAM>) and FormID = <PARAM_NUM>" + Conversions.ToString(FormId) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.FieldRightsByCategories(string strCategoryIDs, int FormId, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in FieldRightsByCategories
		return this.FieldRightsByCategories(strCategoryIDs, FormId, args);
	}

	public DataSet OpenUserListFormat(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_UserListFormat", UserListFormatSQLSelect.V_UserListFormat(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserListFormat(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserListFormat
		return this.OpenUserListFormat(args);
	}

	public DataSet OpenUserListFormat(ILVisionForm args, int userID)
	{
		string text = "ulf_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM>";
		return modTools.DBRoutines.SelectTable("V_UserListFormat", UserListFormatSQLSelect.Vi_UserListFormat(args, "V_UserListFormat.*, msg_Greek As FormName", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserListFormat(ILVisionForm args, int userID)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserListFormat
		return this.OpenUserListFormat(args, userID);
	}

	public DataSet OpenUserListFormat(ILVisionForm args, int userID, int formID, string formCode)
	{
		string text = "ulf_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM> AND ulf_FormID = <PARAM_NUM>" + Conversions.ToString(formID) + "</PARAM>";
		text = ((Operators.CompareString(formCode, string.Empty, TextCompare: false) == 0) ? (text + " AND ulf_FormCode IS NULL") : (text + " AND ulf_FormCode = <PARAM_CHAR>'" + formCode + "'</PARAM>"));
		return modTools.DBRoutines.SelectTable("V_UserListFormat", UserListFormatSQLSelect.V_UserListFormat(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserListFormat(ILVisionForm args, int userID, int formID, string formCode)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserListFormat
		return this.OpenUserListFormat(args, userID, formID, formCode);
	}

	public int UpdateUserListFormat(ILVisionForm args, ref DataSet ds)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UserListFormatDataSet.LV_UserListFormat(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserListFormat(ILVisionForm args, ref DataSet ds)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserListFormat
		return this.UpdateUserListFormat(args, ref ds);
	}

	public int RemoveUserListFormat(ILVisionForm args, int userID, int formID, string formCode)
	{
		IDbTransaction dbTransaction = null;
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
			string text = "ulf_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM> AND ulf_FormID = <PARAM_NUM>" + Conversions.ToString(formID) + "</PARAM>";
			if (Operators.CompareString(formCode, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND ulf_FormCode = <PARAM_CHAR>'" + formCode + "'</PARAM>";
			}
			int result = ParcelSQL.DeleteEx(args, "LV_UserListFormat", text, dbConnection, dbTransaction);
			DBConnection.Commit(dbTransaction, args);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Trace.WriteLine("RemoveUserListFormat: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			throw ex4;
		}
		finally
		{
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
			dbTransaction?.Dispose();
			dbTransaction = null;
		}
	}

	int IUsers.RemoveUserListFormat(ILVisionForm args, int userID, int formID, string formCode)
	{
		//ILSpy generated this explicit interface implementation from .override directive in RemoveUserListFormat
		return this.RemoveUserListFormat(args, userID, formID, formCode);
	}

	public int EndSession(int sessionID, ILVisionForm args)
	{
		IDbTransaction dbTransaction = null;
		int result;
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Mantis.LVision.Interfaces.ConnectionState.ConnectionException ex)
		{
			ProjectData.SetProjectError(ex);
			Mantis.LVision.Interfaces.ConnectionState.ConnectionException ex2 = ex;
			result = 1;
			ProjectData.ClearProjectError();
			goto IL_01a0;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		try
		{
			dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
			DataSet dataSet = modTools.DBRoutines.SelectTable("LV_Session", SessionkSQLSelect.LV_Session(args, "*", "ses_ID = <PARAM_NUM>" + Conversions.ToString(sessionID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args, dbConnection, dbTransaction);
			int num = default;
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				dataSet.Tables[0].Rows[0]["ses_EndTime"] = DateTime.Now;
				num = SessionSQLDataset.LV_Session(dataSet, args, dbConnection, dbTransaction);
			}
			try
			{
				ParcelSQL.DeleteEx(args, "LV_LocTransactionType", "ltr_SessionID = <PARAM_NUM>" + Conversions.ToString(sessionID) + "</PARAM>", dbConnection, dbTransaction);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			DBConnection.Commit(dbTransaction, args);
			result = num;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			Trace.WriteLine("EndSession: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
			throw ex8;
		}
		finally
		{
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
			dbTransaction?.Dispose();
			dbTransaction = null;
		}
		goto IL_01a0;
		IL_01a0:
		return result;
	}

	int IUsers.EndSession(int sessionID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in EndSession
		return this.EndSession(sessionID, args);
	}

	public int StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm args)
	{
		return StartSession(hostName, IPAddress, hostTypeCode, ref HostID, args, -1);
	}

	int IUsers.StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in StartSession
		return this.StartSession(hostName, IPAddress, hostTypeCode, ref HostID, args);
	}

	public int StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm args, int ClarkID)
	{
		IDbTransaction dbTransaction = null;
		while (true)
		{
			IDbConnection dbConnection;
			try
			{
				dbConnection = DBConnection.Open(args);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			try
			{
				dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
				HostID = -1;
				int num = -1;
				object objectValue = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(ClarkSQLSelect.LV_HostType(args, "htt_ID", "htt_Code = <PARAM_CHAR>'" + hostTypeCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args, dbConnection, dbTransaction));
				if (objectValue != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
				{
					num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
				}
				string strSQL = ((Operators.CompareString(hostName, string.Empty, TextCompare: false) == 0) ? ClarkSQLSelect.LV_Host(args, "Hst_ID", "hst_IP = <PARAM_CHAR>'" + IPAddress + "'</PARAM> and hst_TypeID = <PARAM_NUM>" + Conversions.ToString(num) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK) : ClarkSQLSelect.LV_Host(args, "Hst_ID", DBFunctions.SQLUpper(args, "hst_Name") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + hostName + "'</PARAM>") + " and hst_TypeID = <PARAM_NUM>" + Conversions.ToString(num) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK));
				objectValue = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(strSQL, args, dbConnection, dbTransaction));
				if (objectValue != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)))
				{
					HostID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
				}
				DataSet dataSet;
				DataRow dataRow;
				if (HostID == -1)
				{
					dataSet = modTools.DBRoutines.OpenSchema("LV_Host", args);
					dataRow = dataSet.Tables[0].NewRow();
					dataRow["Hst_ID"] = -1;
					if (num != -1)
					{
						dataRow["hst_TypeID"] = num;
					}
					else
					{
						dataRow["hst_TypeID"] = DBNull.Value;
					}
					dataRow["hst_Name"] = hostName;
					if (Operators.CompareString(IPAddress, string.Empty, TextCompare: false) == 0)
					{
						dataRow["hst_IP"] = DBNull.Value;
					}
					else
					{
						dataRow["hst_IP"] = IPAddress;
					}
					dataRow["hst_DomainID"] = args.DomainID;
					dataSet.Tables[0].Rows.Add(dataRow);
					ClarkSQLDataset.LV_Host(dataSet, args, dbConnection, dbTransaction);
					HostID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["hst_ID"]));
				}
				dataSet = modTools.DBRoutines.OpenSchema("LV_Session", args);
				dataRow = dataSet.Tables[0].NewRow();
				dataRow["ses_ID"] = -1;
				dataRow["ses_Code"] = DBNull.Value;
				dataRow["ses_UserID"] = args.UserID;
				if (dataSet.Tables[0].Columns.Contains("ses_ClarkID") && ClarkID > 0)
				{
					dataRow["ses_ClarkID"] = ClarkID;
				}
				dataRow["ses_HostID"] = HostID;
				dataRow["ses_StartTime"] = DateTime.Now;
				dataSet.Tables[0].Rows.Add(dataRow);
				SessionSQLDataset.LV_Session(dataSet, args, dbConnection, dbTransaction);
				int result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["ses_ID"]));
				DBConnection.Commit(dbTransaction, args);
				return result;
			}
			catch (DbDeadLockException ex3)
			{
				ProjectData.SetProjectError(ex3);
				DbDeadLockException ex4 = ex3;
				try
				{
					DBConnection.Rollback(dbTransaction, args);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				Trace.WriteLine("StartSession: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
				try
				{
					DBConnection.Rollback(dbTransaction, args);
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					ProjectData.ClearProjectError();
				}
				throw ex8;
			}
			finally
			{
				dbConnection.Close();
				dbConnection.Dispose();
				dbConnection = null;
				dbTransaction?.Dispose();
				dbTransaction = null;
			}
		}
	}

	int IUsers.StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm args, int ClarkID)
	{
		//ILSpy generated this explicit interface implementation from .override directive in StartSession
		return this.StartSession(hostName, IPAddress, hostTypeCode, ref HostID, args, ClarkID);
	}

	public int GetClarkID(string hostName, ref string ClarkCode, ILVisionForm args)
	{
		try
		{
			object[] array = modTools.DBRoutines.SelectMultipleValues(ClarkSQLSelect.V_HostClark(args, "clk_ID, clk_Code", "hst_Name = <PARAM_CHAR>'" + hostName + "'</PARAM> And clk_LogisticUnitID = <PARAM_NUM>" + Conversions.ToString(args.LogisticUnitID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
			int result = default;
			if (array != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0])))
			{
				result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]));
				ClarkCode = Convert.ToString(RuntimeHelpers.GetObjectValue(array[1]));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	int IUsers.GetClarkID(string hostName, ref string ClarkCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetClarkID
		return this.GetClarkID(hostName, ref ClarkCode, args);
	}

	public int UpdateUserQuery(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserQuery(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserQuery(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserQuery
		return this.UpdateUserQuery(ref ds, args);
	}

	public DataSet OpenUserQueryBySecurityCode(int UserID, string SecurityCode, ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("uqr_UserID = <PARAM_NUM>");
		stringBuilder.Append(UserID.ToString());
		stringBuilder.Append("</PARAM>");
		if (Operators.CompareString(SecurityCode, string.Empty, TextCompare: false) != 0)
		{
			stringBuilder.Append(" AND ");
			stringBuilder.Append("frm_SecurityCode = <PARAM_CHAR>'");
			stringBuilder.Append(SecurityCode);
			stringBuilder.Append("'</PARAM>");
		}
		return modTools.DBRoutines.SelectTable("V_UserQuery", UsersSQLSelect.V_UserQuery(args, "*", stringBuilder.ToString(), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserQueryBySecurityCode(int UserID, string SecurityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserQueryBySecurityCode
		return this.OpenUserQueryBySecurityCode(UserID, SecurityCode, args);
	}

	public int GetFormIDFromSecurityCode(string securityCode, ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder("frm_SecurityCode = <PARAM_CHAR>'").Append(securityCode).Append("'</PARAM>");
		return Convert.ToInt32(RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(UsersSQLSelect.V_Forms(args, "frm_ID", stringBuilder.ToString(), "", SQLTools.LockingTypes.NO_LOCK), args)));
	}

	int IUsers.GetFormIDFromSecurityCode(string securityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetFormIDFromSecurityCode
		return this.GetFormIDFromSecurityCode(securityCode, args);
	}

	public DataSet GetUserQueryNames(int UserID, string SecurityCode, ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("uqr_UserID= <PARAM_NUM>");
		stringBuilder.Append(UserID.ToString());
		stringBuilder.Append("</PARAM>");
		if (Operators.CompareString(SecurityCode, string.Empty, TextCompare: false) != 0)
		{
			stringBuilder.Append(" AND ");
			stringBuilder.Append("frm_SecurityCode = <PARAM_CHAR>'");
			stringBuilder.Append(SecurityCode);
			stringBuilder.Append("'</PARAM>");
		}
		return modTools.DBRoutines.SelectTable(UsersSQLSelect.V_UserQuery(args, "uqr_Name, uqr_ID", stringBuilder.ToString(), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.GetUserQueryNames(int UserID, string SecurityCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserQueryNames
		return this.GetUserQueryNames(UserID, SecurityCode, args);
	}

	public DataSet OpenUserQueryByID(int UserID, int id, ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder("uqr_ID = ").Append(id.ToString());
		return modTools.DBRoutines.SelectTable(UsersSQLSelect.LV_UserQuery(args, "*", stringBuilder.ToString(), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserQueryByID(int UserID, int id, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserQueryByID
		return this.OpenUserQueryByID(UserID, id, args);
	}

	public DataSet OpenUserFavorite(int UserID, ILVisionForm args)
	{
		StringBuilder stringBuilder = new StringBuilder("urc_UserID = ").Append(UserID.ToString());
		return modTools.DBRoutines.SelectTable(UsersSQLSelect.LV_UserFavoriteRecord(args, "*", stringBuilder.ToString(), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserFavorite(int UserID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserFavorite
		return this.OpenUserFavorite(UserID, args);
	}

	public int UpdateUserFavorite(DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserFavoriteRecord(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserFavorite(DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserFavorite
		return this.UpdateUserFavorite(ds, args);
	}

	public int RenameUserFavorite(int id, string linkname, string description, ILVisionForm args)
	{
		IDbTransaction dbTransaction = null;
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
			string value = ((Operators.CompareString(description, string.Empty, TextCompare: false) != 0) ? ("'" + description + "'") : "null");
			int result = UsersSQLUpdate.LV_UserFavoriteRecord(args, new SQLTools.UpdateValues
			{
				new SQLTools.UpdateValue("urc_Name", "<PARAM_CHAR>", linkname, "</PARAM>"),
				new SQLTools.UpdateValue("urc_Description", value)
			}, "urc_ID = " + Conversions.ToString(id), dbConnection, dbTransaction);
			DBConnection.Commit(dbTransaction, args);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Trace.WriteLine("RemoveUserFavorite: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			throw ex4;
		}
		finally
		{
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
			dbTransaction?.Dispose();
			dbTransaction = null;
		}
	}

	int IUsers.RenameUserFavorite(int id, string linkname, string description, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in RenameUserFavorite
		return this.RenameUserFavorite(id, linkname, description, args);
	}

	public int RemoveUserFavorite(int id, ILVisionForm args)
	{
		IDbTransaction dbTransaction = null;
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
			int result = ParcelSQL.DeleteEx(args, "LV_UserFavoriteRecord", "urc_ID = " + Conversions.ToString(id), dbConnection, dbTransaction);
			DBConnection.Commit(dbTransaction, args);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Trace.WriteLine("RemoveUserFavorite: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			throw ex4;
		}
		finally
		{
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
			dbTransaction?.Dispose();
			dbTransaction = null;
		}
	}

	int IUsers.RemoveUserFavorite(int id, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in RemoveUserFavorite
		return this.RemoveUserFavorite(id, args);
	}

	public DataSet OpenActions(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable(ActionsSQLSelect.V_Actions(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IActions.OpenActions(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenActions
		return this.OpenActions(args);
	}

	public int UpdateActions(DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return ActionsSQLDataset.LV_Actions(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IActions.UpdateActions(DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateActions
		return this.UpdateActions(ds, args);
	}

	public DataSet OpenUserFavoriteAction(int UserID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_UserFavoritesAction", UsersSQLSelect.V_UserFavoritesAction(args, "*", "ufa_UserID = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserFavoriteAction(int UserID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserFavoriteAction
		return this.OpenUserFavoriteAction(UserID, args);
	}

	public DataSet OpenUserFavoriteFolder(int UserID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("LV_UserFavoritesFolder", UsersSQLSelect.LV_UserFavoritesFolder(args, "*", "uff_UserID = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserFavoriteFolder(int UserID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserFavoriteFolder
		return this.OpenUserFavoriteFolder(UserID, args);
	}

	public int UpdateUserFavoriteAction(DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserFavoritesAction(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserFavoriteAction(DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserFavoriteAction
		return this.UpdateUserFavoriteAction(ds, args);
	}

	public int UpdateUserFavoriteFolder(DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_UserFavoritesFolder(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserFavoriteFolder(DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserFavoriteFolder
		return this.UpdateUserFavoriteFolder(ds, args);
	}

	public DataSet OpenModule(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Module", ModuleSQLSelect.V_Module(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenModule(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenModule
		return this.OpenModule(args);
	}

	public DataSet SearchPerson(DataSet dsCriteria, string Identity, ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_SearchPerson(args, "*", modTools.DBRoutines.GetSearchSQL(dsCriteria, Identity, args), "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_SearchPerson", sQL, args);
	}

	DataSet IUsers.SearchPerson(DataSet dsCriteria, string Identity, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchPerson
		return this.SearchPerson(dsCriteria, Identity, args);
	}

	public DataSet OpenPersonByID(long PersonID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Person", UsersSQLSelect.V_Person(args, "*", " per_ID = <PARAM_NUM>" + Conversions.ToString(PersonID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenPersonByID(long PersonID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenPersonByID
		return this.OpenPersonByID(PersonID, args);
	}

	public int UpdatePerson(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_Person(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdatePerson(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdatePerson
		return this.UpdatePerson(ref ds, args);
	}

	public DataSet SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_Employee(args, "*", modTools.DBRoutines.GetSearchSQL(dsCriteria, Identity, args), "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_Employee", sQL, args);
	}

	DataSet IUsers.SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchEmployee
		return this.SearchEmployee(dsCriteria, Identity, args);
	}

	public DataSet SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		string text = "V_Employee " + SQLTools.ExtraSQL(args, SQLTools.LockingTypes.NO_LOCK) + " " + ExtraFrom;
		string text2 = "V_Employee.*";
		if (Operators.CompareString(ExtraFields, string.Empty, TextCompare: false) != 0)
		{
			text2 = text2 + ", " + ExtraFields;
		}
		string text3 = modTools.DBRoutines.GetSearchSQL(dsCriteria, Identity, args);
		if (Operators.CompareString(ExtraWhere, string.Empty, TextCompare: false) != 0)
		{
			if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
			{
				text3 += " AND ";
			}
			text3 += ExtraFields;
		}
		string sQL = UsersSQLSelect.V_EmployeeEx(args, text, text2, text3, "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_Employee", sQL, args);
	}

	DataSet IUsers.SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm args, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SearchEmployee
		return this.SearchEmployee(dsCriteria, Identity, args, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet OpenEmployeeByID(long EmployeeID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Employee", UsersSQLSelect.V_Employee(args, "*", " emp_ID = <PARAM_NUM>" + Conversions.ToString(EmployeeID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeByID(long EmployeeID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByID
		return this.OpenEmployeeByID(EmployeeID, args);
	}

	public DataSet OpenEmployeeByDepartmentID(int departmentID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Employee", UsersSQLSelect.V_Employee(args, "*", " emp_DepartmentID = <PARAM_NUM>" + Conversions.ToString(departmentID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeByDepartmentID(int departmentID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByDepartmentID
		return this.OpenEmployeeByDepartmentID(departmentID, args);
	}

	public DataSet OpenEmployeeByLS(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_EmployeeByLS", UsersSQLSelect.V_EmployeeByLS(args, "*", " lou_LogisticSiteID = <PARAM_NUM>" + Conversions.ToString(args.LogisticSiteID) + "</PARAM> AND emp_ActiveLED = 1", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeByLS(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByLS
		return this.OpenEmployeeByLS(args);
	}

	public int UpdateEmployee(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_Empoyee(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateEmployee(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateEmployee
		return this.UpdateEmployee(ref ds, args);
	}

	public DataSet OpenSkillsByEmployee(long EmployeeID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_SkillsByEmployee", UsersSQLSelect.V_SkillsByEmployee(args, "*", " ske_EmployeeID = <PARAM_NUM>" + Conversions.ToString(EmployeeID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenSkillsByEmployee(long EmployeeID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenSkillsByEmployee
		return this.OpenSkillsByEmployee(EmployeeID, args);
	}

	public int UpdateSkillsByEmployee(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_SkillsByEmpoyee(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateSkillsByEmployee(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateSkillsByEmployee
		return this.UpdateSkillsByEmployee(ref ds, args);
	}

	public DataSet OpenSkills(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Skills", UsersSQLSelect.V_Skills(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenSkills(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenSkills
		return this.OpenSkills(args);
	}

	public DataSet OpenEmployeeGroup(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_EmployeeGroup", UsersSQLSelect.V_EmployeeGroup(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeGroup(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeGroup
		return this.OpenEmployeeGroup(args);
	}

	public DataSet OpenEmployeeGroupByLS(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_EmployeeGroup", UsersSQLSelect.V_EmployeeGroup(args, "*", "egr_LogisticSiteID = <PARAM_NUM>" + Conversions.ToString(args.LogisticSiteID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeGroupByLS(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeGroupByLS
		return this.OpenEmployeeGroupByLS(args);
	}

	public DataSet OpenEmployeeGroupByEmpID(int EmployeeID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_GroupByEmployee", UsersSQLSelect.V_GroupByEmployee(args, "*", " ebg_EmployeeID = <PARAM_NUM>" + Conversions.ToString(EmployeeID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeGroupByEmpID(int EmployeeID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeGroupByEmpID
		return this.OpenEmployeeGroupByEmpID(EmployeeID, args);
	}

	public DataSet OpenEmployeeByOperation(string[] OperationCodes, ILVisionForm args)
	{
		string text = null;
		string text2 = UsersSQLSelect.V_EmployeeByOperation(args, "distinct emp_ID, emp_PersonID, Per_Code, Person", " emp_ID in ", "", SQLTools.LockingTypes.NO_LOCK);
		checked
		{
			int num = OperationCodes.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text += " And emp_ID IN ";
				}
				text = text + "(" + UsersSQLSelect.V_EmployeeByOperation(args, "emp_ID", " egr_LogisticSiteID = <PARAM_NUM>" + Conversions.ToString(args.LogisticSiteID) + "</PARAM> And trt_Code = '" + OperationCodes[i] + "'", "", SQLTools.LockingTypes.NO_LOCK) + ")";
			}
			text2 += text;
			return modTools.DBRoutines.SelectTable("V_EmployeeByOperation", text2, args);
		}
	}

	DataSet IUsers.OpenEmployeeByOperation(string[] OperationCodes, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByOperation
		return this.OpenEmployeeByOperation(OperationCodes, args);
	}

	public DataSet OpenEmployeeByOperation(string[] OperationCodes, int ActiveLED, ILVisionForm args)
	{
		string text = null;
		string text2 = UsersSQLSelect.V_EmployeeByOperation(args, "distinct emp_ID, emp_PersonID, Per_Code, Person", " emp_ID in ", "", SQLTools.LockingTypes.NO_LOCK);
		checked
		{
			int num = OperationCodes.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text += " And emp_ID IN ";
				}
				text = text + "(" + UsersSQLSelect.V_EmployeeByOperation(args, "emp_ID", " egr_LogisticSiteID = <PARAM_NUM>" + Conversions.ToString(args.LogisticSiteID) + "</PARAM> And trt_Code = " + OperationCodes[i], "", SQLTools.LockingTypes.NO_LOCK) + ")";
			}
			if (ActiveLED == 0 || ActiveLED == 1)
			{
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text += " And ";
				}
				text = text + "emp_ActiveLED = " + Conversions.ToString(ActiveLED);
			}
			text2 += text;
			return modTools.DBRoutines.SelectTable("V_EmployeeByOperation", text2, args);
		}
	}

	DataSet IUsers.OpenEmployeeByOperation(string[] OperationCodes, int ActiveLED, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByOperation
		return this.OpenEmployeeByOperation(OperationCodes, ActiveLED, args);
	}

	public bool CheckEmployeeRights(string OperationCode, int EmployeeID, ILVisionForm args)
	{
		object obj = null;
		string empty = string.Empty;
		bool flag = false;
		obj = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(UsersSQLSelect.V_EmployeeByOperation(args, "emp_ID", "trt_Code = <PARAM_CHAR>'" + OperationCode + "'</PARAM> AND emp_ID = <PARAM_NUM>" + Conversions.ToString(EmployeeID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args));
		flag = ((obj != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj))) ? true : false);
		obj = null;
		return flag;
	}

	bool IUsers.CheckEmployeeRights(string OperationCode, int EmployeeID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in CheckEmployeeRights
		return this.CheckEmployeeRights(OperationCode, EmployeeID, args);
	}

	public string[] GetEmployeeRights(int EmployeeID, ILVisionForm args)
	{
		string empty = string.Empty;
		bool flag = false;
		DataSet dataSet = modTools.DBRoutines.SelectTable(UsersSQLSelect.V_EmployeeByOperation(args, "trt_Code", "emp_ID = <PARAM_NUM>" + Conversions.ToString(EmployeeID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
		if (DatasetExtensions.IsEmpty(dataSet))
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			list.Add(row["trt_Code"].ToString());
		}
		return list.ToArray();
	}

	string[] IUsers.GetEmployeeRights(int EmployeeID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEmployeeRights
		return this.GetEmployeeRights(EmployeeID, args);
	}

	public bool OpenEmployeeGroupDatasets(int GroupID, ref DataSet EmployeeGroupDs, ref DataSet EmployeesByGroupDs, ref DataSet OperationsByGroup, ILVisionForm args)
	{
		try
		{
			EmployeeGroupDs = modTools.DBRoutines.SelectTable("V_EmployeeGroup", UsersSQLSelect.V_EmployeeGroup(args, "*", "egr_ID = <PARAM_NUM>" + Conversions.ToString(GroupID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
			EmployeesByGroupDs = modTools.DBRoutines.SelectTable("V_employeesByGroup", UsersSQLSelect.V_employeesByGroup(args, "*", "ebg_GroupID = <PARAM_NUM>" + Conversions.ToString(GroupID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
			OperationsByGroup = modTools.DBRoutines.SelectTable("V_OperationsByGroup", UsersSQLSelect.V_OperationsByGroup(args, "*", "obg_GroupID = <PARAM_NUM>" + Conversions.ToString(GroupID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IUsers.OpenEmployeeGroupDatasets(int GroupID, ref DataSet EmployeeGroupDs, ref DataSet EmployeesByGroupDs, ref DataSet OperationsByGroup, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeGroupDatasets
		return this.OpenEmployeeGroupDatasets(GroupID, ref EmployeeGroupDs, ref EmployeesByGroupDs, ref OperationsByGroup, args);
	}

	public DataSet OpenEmployeeGroupByID(int GroupID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_EmployeeGroup", UsersSQLSelect.V_EmployeeGroup(args, "*", "egr_ID = <PARAM_NUM>" + Conversions.ToString(GroupID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeGroupByID(int GroupID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeGroupByID
		return this.OpenEmployeeGroupByID(GroupID, args);
	}

	public DataSet OpenEmployeesByGroup(int GroupID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_employeesByGroup", UsersSQLSelect.V_employeesByGroup(args, "*", "ebg_GroupID = <PARAM_NUM>" + Conversions.ToString(GroupID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeesByGroup(int GroupID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeesByGroup
		return this.OpenEmployeesByGroup(GroupID, args);
	}

	public int UpdateEmployeesByGroup(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.Com_EmployeesByGroup(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateEmployeesByGroup(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateEmployeesByGroup
		return this.UpdateEmployeesByGroup(ref ds, args);
	}

	public int UpdateEmployeeGroup(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.Com_EmployeeGroup(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateEmployeeGroup(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateEmployeeGroup
		return this.UpdateEmployeeGroup(ref ds, args);
	}

	public int UpdateEmployeeGroupDatasets(ref DataSet dsEmployeeGroup, ref DataSet dsEmployeesByGroup, ref DataSet dsOperationsByGroup, ILVisionForm args)
	{
		IDbTransaction dbTransaction = null;
		DataSet dataSet = null;
		DataSet dataSet2 = null;
		DataSet dataSet3 = null;
		if (dsEmployeeGroup != null)
		{
			dataSet = dsEmployeeGroup.Copy();
		}
		if (dsEmployeesByGroup != null)
		{
			dataSet2 = dsEmployeesByGroup.Copy();
		}
		if (dsOperationsByGroup != null)
		{
			dataSet3 = dsOperationsByGroup.Copy();
		}
		checked
		{
			int num = default;
			while (true)
			{
				IDbConnection dbConnection;
				try
				{
					dbConnection = DBConnection.Open(args);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				try
				{
					dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
					modTools.DBRoutines.RelateDatasets(args, dsEmployeeGroup, new DataSet[2] { dsEmployeesByGroup, dsOperationsByGroup }, "egr_ID", new string[2] { "ebg_GroupID", "obg_GroupID" }, null, dbConnection, dbTransaction);
					num += UsersSQLDataset.Com_EmployeeGroup(dsEmployeeGroup, args, dbConnection, dbTransaction, (DataRowState)(-1), bGetNextRow: false);
					num += UsersSQLDataset.Com_EmployeesByGroup(dsEmployeesByGroup, args, dbConnection, dbTransaction);
					num += UsersSQLDataset.Com_OperationsByGroup(dsOperationsByGroup, args, dbConnection, dbTransaction);
					DBConnection.Commit(dbTransaction, args);
					return num;
				}
				catch (DbDeadLockException ex3)
				{
					ProjectData.SetProjectError(ex3);
					DbDeadLockException ex4 = ex3;
					Trace.WriteLine("UpdateEmployeeGroupDatasets: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsEmployeeGroup = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsEmployeesByGroup = dataSet2.Copy();
					}
					if (dataSet3 != null)
					{
						dsOperationsByGroup = dataSet3.Copy();
					}
					ProjectData.ClearProjectError();
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					Trace.WriteLine("UpdateEmployeeGroupDatasets: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsEmployeeGroup = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsEmployeesByGroup = dataSet2.Copy();
					}
					if (dataSet3 != null)
					{
						dsOperationsByGroup = dataSet3.Copy();
					}
					throw new Exception(ex8.Message, ex8);
				}
				finally
				{
					dbConnection.Close();
					dbConnection.Dispose();
					dbConnection = null;
					dbTransaction?.Dispose();
					dbTransaction = null;
				}
			}
		}
	}

	int IUsers.UpdateEmployeeGroupDatasets(ref DataSet dsEmployeeGroup, ref DataSet dsEmployeesByGroup, ref DataSet dsOperationsByGroup, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateEmployeeGroupDatasets
		return this.UpdateEmployeeGroupDatasets(ref dsEmployeeGroup, ref dsEmployeesByGroup, ref dsOperationsByGroup, args);
	}

	public DataSet OpenSkillsByType(string Type, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Skills", UsersSQLSelect.V_Skills(args, "*", " skt_Code = <PARAM_CHAR>'" + Type + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenSkillsByType(string Type, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenSkillsByType
		return this.OpenSkillsByType(Type, args);
	}

	public int UpdateSkills(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_Skills(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateSkills(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateSkills
		return this.UpdateSkills(ref ds, args);
	}

	public DataSet OpenSkillTypes(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_SkillTypes", UsersSQLSelect.V_SkillTypes(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenSkillTypes(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenSkillTypes
		return this.OpenSkillTypes(args);
	}

	public DataSet OpenCrafts(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Crafts", UsersSQLSelect.V_Crafts(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenCrafts(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenCrafts
		return this.OpenCrafts(args);
	}

	public int UpdateCrafts(ref DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_Crafts(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateCrafts(ref DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateCrafts
		return this.UpdateCrafts(ref ds, args);
	}

	public DataSet OpenCraftTypes(ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_CraftTypes", UsersSQLSelect.V_CraftTypes(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenCraftTypes(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenCraftTypes
		return this.OpenCraftTypes(args);
	}

	public DataSet UserLogisticSiteAccess(int userID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_LSUserAccess", UsersSQLSelect.V_LSUserAccess(args, "*", " lua_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.UserLogisticSiteAccess(int userID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UserLogisticSiteAccess
		return this.UserLogisticSiteAccess(userID, args);
	}

	public DataSet UserLogisticSiteAccessTable(int userID, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("COM_LSUserAccess", UsersSQLSelect.COM_LSUserAccess(args, "*", " lua_UserID = <PARAM_NUM>" + Conversions.ToString(userID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.UserLogisticSiteAccessTable(int userID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UserLogisticSiteAccessTable
		return this.UserLogisticSiteAccessTable(userID, args);
	}

	public int UpdateUserLogisticSiteAccess(DataSet ds, ILVisionForm args)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.COM_LSUserAccess(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateUserLogisticSiteAccess(DataSet ds, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserLogisticSiteAccess
		return this.UpdateUserLogisticSiteAccess(ds, args);
	}

	public DataSet OpenDepartmentByCode(string code, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_CompanyDepartment", CompanySQLSelect.V_CompanyDepartment(args, "*", DBFunctions.SQLUpper(args, "cmd_Code") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + code + "'</PARAM>"), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenDepartmentByCode(string code, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenDepartmentByCode
		return this.OpenDepartmentByCode(code, args);
	}

	public DataSet OpenEmployeeByPersonCode(string PersonCode, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("V_Employee", UsersSQLSelect.V_Employee(args, "*", DBFunctions.SQLUpper(args, "per_Code") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + PersonCode + "'</PARAM>"), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenEmployeeByPersonCode(string PersonCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenEmployeeByPersonCode
		return this.OpenEmployeeByPersonCode(PersonCode, args);
	}

	public DataSet OpenUserByLogIn(string LogIn, ILVisionForm args)
	{
		return modTools.DBRoutines.SelectTable("LV_Users", UsersSQLSelect.lv_Users(args, "*", DBFunctions.SQLUpper(args, "usr_LogIn") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + LogIn + "'</PARAM>"), "", SQLTools.LockingTypes.NO_LOCK), args);
	}

	DataSet IUsers.OpenUserByLogIn(string LogIn, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserByLogIn
		return this.OpenUserByLogIn(LogIn, args);
	}

	public bool GetUserDatasets(int id, ref DataSet dsPerson, ref DataSet dsUser, ref DataSet dsUserDepositor, ref DataSet dsUserRoles, ref DataSet dsEmployee, ref DataSet dsEmpGroups, ref DataSet dsEmpTeams, ref DataSet dsSkills, ILVisionForm args)
	{
		string text = null;
		try
		{
			dsPerson = modTools.DBRoutines.OpenSchema("COM_Person", args);
			dsUser = modTools.DBRoutines.OpenSchema("lv_Users", args);
			dsUserDepositor = modTools.DBRoutines.OpenSchema("lv_userDepositor", args);
			dsUserRoles = modTools.DBRoutines.OpenSchema("lv_userRoles", args);
			dsEmployee = modTools.DBRoutines.OpenSchema("COM_employee", args);
			dsEmpGroups = modTools.DBRoutines.OpenSchema("COM_employeesByGroup", args);
			dsEmpTeams = modTools.DBRoutines.OpenSchema("COM_employeesByTeam", args);
			if (id < 1)
			{
				return true;
			}
			string text2 = "per_Id = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>";
			dsPerson = modTools.DBRoutines.SelectTable("COM_Person", UsersSQLSelect.COM_Person(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
			text2 = "usr_personID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>";
			dsUser = modTools.DBRoutines.SelectTable("lv_users", UsersSQLSelect.lv_Users(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
			if (dsUser.Tables[0].Rows.Count > 0)
			{
				foreach (DataRow row in dsUser.Tables[0].Rows)
				{
					text = text + row["usr_ID"].ToString() + ",";
				}
				text = text.Substring(0, checked(text.Length - 1));
				text2 = "usd_UserID in (" + text + ") ";
				dsUserDepositor = modTools.DBRoutines.SelectTable("lv_userDepositor", UsersSQLSelect.LV_UserDepositor(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
				text2 = "uro_UserID in (" + text + ") ";
				dsUserRoles = modTools.DBRoutines.SelectTable("lv_userRoles", UsersSQLSelect.LV_UserRoles(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
			}
			text2 = "emp_PersonID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>";
			dsEmployee = modTools.DBRoutines.SelectTable("COM_employee", UsersSQLSelect.COM_Employee(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
			if (dsEmployee.Tables[0].Rows.Count > 0)
			{
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dsEmployee.Tables[0].Rows[0]["emp_Id"]));
				text2 = "ebg_EmployeeID = <PARAM_NUM>" + Conversions.ToString(num) + "</PARAM>";
				dsEmpGroups = modTools.DBRoutines.SelectTable("V_employeesByGroup", UsersSQLSelect.V_employeesByGroup(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
				text2 = "ebt_EmployeeID = <PARAM_NUM>" + Conversions.ToString(num) + "</PARAM>";
				text2 = "ske_EmployeeID = <PARAM_NUM>" + Conversions.ToString(num) + "</PARAM>";
				dsSkills = modTools.DBRoutines.SelectTable("COM_SkillsByEmployee", UsersSQLSelect.V_SkillsByEmployee(args, "*", text2, "", SQLTools.LockingTypes.NO_LOCK), args);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
		finally
		{
		}
		return false;
	}

	bool IUsers.GetUserDatasets(int id, ref DataSet dsPerson, ref DataSet dsUser, ref DataSet dsUserDepositor, ref DataSet dsUserRoles, ref DataSet dsEmployee, ref DataSet dsEmpGroups, ref DataSet dsEmpTeams, ref DataSet dsSkills, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetUserDatasets
		return this.GetUserDatasets(id, ref dsPerson, ref dsUser, ref dsUserDepositor, ref dsUserRoles, ref dsEmployee, ref dsEmpGroups, ref dsEmpTeams, ref dsSkills, args);
	}

	public DataSet OpenHostTypes(ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_HostType(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_HostType", sQL, args);
	}

	DataSet IUsers.OpenHostTypes(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenHostTypes
		return this.OpenHostTypes(args);
	}

	public DataSet OpenHostName(int SessionID, ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_HostName(args, "*", "ses_ID = <PARAM_NUM>" + Conversions.ToString(SessionID) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_HostName", sQL, args);
	}

	DataSet IUsers.OpenHostName(int SessionID, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenHostName
		return this.OpenHostName(SessionID, args);
	}

	public DataSet OpenHostsByType(string TypeCode, ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_Hosts(args, "*", "htt_Code = <PARAM_CHAR>'" + TypeCode + "'</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_Hosts", sQL, args);
	}

	DataSet IUsers.OpenHostsByType(string TypeCode, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenHostsByType
		return this.OpenHostsByType(TypeCode, args);
	}

	public DataSet OpenHosts(ILVisionForm args)
	{
		string sQL = UsersSQLSelect.V_Hosts(args, "*", "", "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("V_Hosts", sQL, args);
	}

	DataSet IUsers.OpenHosts(ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenHosts
		return this.OpenHosts(args);
	}

	public int UpdateHosts(ILVisionForm args, ref DataSet ds)
	{
		DataSet dataSet = null;
		if (ds != null)
		{
			dataSet = ds.Copy();
		}
		while (true)
		{
			try
			{
				return UsersSQLDataset.LV_Host(ds, args, null, null);
			}
			catch (DbDeadLockException ex)
			{
				ProjectData.SetProjectError(ex);
				DbDeadLockException ex2 = ex;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (dataSet != null)
				{
					ds = dataSet.Copy();
				}
				throw new Exception(ex4.Message, ex4);
			}
		}
	}

	int IUsers.UpdateHosts(ILVisionForm args, ref DataSet ds)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateHosts
		return this.UpdateHosts(args, ref ds);
	}

	public void OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm args)
	{
		DataSet dsDashboard = null;
		OpenUserCategoriesDatasets(id, ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, args);
	}

	void IUsers.OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserCategoriesDatasets
		this.OpenUserCategoriesDatasets(id, ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, args);
	}

	public void OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm args)
	{
		IDbConnection dbConnection = DBConnection.Open(args);
		try
		{
			if (id == 0)
			{
				dsUserCategories = modTools.DBRoutines.OpenSchema("V_UserCategory", args);
				dsUserRoles = modTools.DBRoutines.OpenSchema("V_UserRoleInfo", args);
				dsFormRights = modTools.DBRoutines.OpenSchema("V_FormUserRights", args);
				dsFieldRights = modTools.DBRoutines.OpenSchema("V_FieldUserRights", args);
				DataSet dataSet = modTools.DBRoutines.OpenSchema("LV_UserCategoryDBoardRights", args);
				dataSet.Tables[0].Columns.Add("Dashboard", typeof(string)).MaxLength = int.MaxValue;
				dsDashboard = dataSet;
			}
			else
			{
				string sQL = UsersSQLSelect.V_UserCategory(args, "*", "usc_ID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
				dsUserCategories = modTools.DBRoutines.SelectTable("V_UserCategory", sQL, args);
				sQL = UsersSQLSelect.V_UserRoleInfo(args, "*", "uro_CategoryID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
				dsUserRoles = modTools.DBRoutines.SelectTable("V_UserRoleInfo", sQL, args);
				sQL = UsersSQLSelect.V_FormUserRights(args, "*", "ucr_CategoryID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
				dsFormRights = modTools.DBRoutines.SelectTable("V_FormUserRights", sQL, args);
				sQL = UsersSQLSelect.V_FieldUserRights(args, "*", "ufr_CategoryID = <PARAM_NUM>" + Conversions.ToString(id) + "</PARAM>", "", SQLTools.LockingTypes.NO_LOCK);
				dsFieldRights = modTools.DBRoutines.SelectTable("V_FieldUserRights", sQL, args);
				dsDashboard = modTools.DBRoutines.SelectTable("LV_UserCategoryDBoardRights", ParcelSQL.Open(args, "LV_UserCategoryDBoardRights", "LV_UserCategoryDBoardRights.*, COM_Dashboard.dbd_Code {ADD} ' - ' {ADD} COM_DashboardLang.dbdl_Description Dashboard", $"udr_UserCategoryID = <PARAM_NUM>{id}</PARAM>", SQLTools.LockingTypes.NO_LOCK, "INNER JOIN COM_Dashboard {NOLOCK} on udr_DashboardID = COM_Dashboard.dbd_ID INNER JOIN COM_DashboardLang {NOLOCK} " + $" on COM_DashboardLang.dbdl_DashboardID = COM_Dashboard.dbd_ID AND COM_DashboardLang.dbdl_LanguageID = <PARAM_NUM>{args.LanguageID}</PARAM>"), args);
			}
		}
		finally
		{
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
		}
	}

	void IUsers.OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenUserCategoriesDatasets
		this.OpenUserCategoriesDatasets(id, ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, args);
	}

	public int UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm args)
	{
		DataSet dsDashboard = null;
		return UpdateUserCategoriesDatasets(ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, args);
	}

	int IUsers.UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserCategoriesDatasets
		return this.UpdateUserCategoriesDatasets(ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, args);
	}

	public int UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm args)
	{
		IDbTransaction dbTransaction = null;
		int num = 0;
		DataSet dataSet = null;
		DataSet dataSet2 = null;
		DataSet dataSet3 = null;
		DataSet dataSet4 = null;
		DataSet dataSet5 = null;
		if (dsUserCategories != null)
		{
			dataSet = dsUserCategories.Copy();
		}
		if (dsUserRoles != null)
		{
			dataSet2 = dsUserRoles.Copy();
		}
		if (dsFormRights != null)
		{
			dataSet3 = dsFormRights.Copy();
		}
		if (dsFieldRights != null)
		{
			dataSet4 = dsFieldRights.Copy();
		}
		if (dsDashboard != null)
		{
			dataSet5 = dsDashboard.Copy();
		}
		checked
		{
			while (true)
			{
				IDbConnection dbConnection;
				try
				{
					dbConnection = DBConnection.Open(args);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				try
				{
					dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
					modTools.DBRoutines.RelateDatasets(args, dsUserCategories, new DataSet[4] { dsUserRoles, dsFormRights, dsFieldRights, dsDashboard }, "usc_ID", new string[4] { "uro_CategoryID", "ucr_CategoryID", "ufr_CategoryID", "udr_UserCategoryID" }, null, dbConnection, dbTransaction);
					num += UsersSQLDataset.LV_UserCategory(dsUserCategories, args, dbConnection, dbTransaction, (DataRowState)(-1), bGetNextRow: false);
					num += UsersSQLDataset.LV_UserRoles(dsUserRoles, args, dbConnection, dbTransaction);
					num += UsersSQLDataset.LV_UserCategoryFormRights(dsFormRights, args, dbConnection, dbTransaction);
					num += UsersSQLDataset.LV_UserCategoryFieldRights(dsFieldRights, args, dbConnection, dbTransaction);
					num += ParcelSQL.Change(ref dsDashboard, "LV_UserCategoryDboardRights", "udr_ID", "udr_DomainID", args, dbConnection, dbTransaction, bGetNextRow: true);
					DBConnection.Commit(dbTransaction, args);
					return num;
				}
				catch (DbDeadLockException ex3)
				{
					ProjectData.SetProjectError(ex3);
					DbDeadLockException ex4 = ex3;
					Trace.WriteLine("UpdateUserCategoriesDatasets: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsUserCategories = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsUserRoles = dataSet2.Copy();
					}
					if (dataSet3 != null)
					{
						dsFormRights = dataSet3.Copy();
					}
					if (dataSet4 != null)
					{
						dsFieldRights = dataSet4.Copy();
					}
					ProjectData.ClearProjectError();
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					Trace.WriteLine("UpdateUserCategoriesDatasets: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsUserCategories = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsUserRoles = dataSet2.Copy();
					}
					if (dataSet3 != null)
					{
						dsFormRights = dataSet3.Copy();
					}
					if (dataSet4 != null)
					{
						dsFieldRights = dataSet4.Copy();
					}
					throw new Exception(ex8.Message, ex8);
				}
				finally
				{
					dbTransaction?.Dispose();
					dbTransaction = null;
					dbConnection.Close();
					dbConnection.Dispose();
					dbConnection = null;
				}
			}
		}
	}

	int IUsers.UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdateUserCategoriesDatasets
		return this.UpdateUserCategoriesDatasets(ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, args);
	}

	public object IsFieldNull(object value, object defaultvalue)
	{
		if (Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(value)))
		{
			return defaultvalue;
		}
		return value;
	}

	public bool UserCanPressPackItemButton(ILVisionForm args, int UserID)
	{
		IDbTransaction dbTransaction = null;
		bool result = false;
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
			string text = "SELECT Count(*) FROM LV_UserRoles inner join LV_UserCategory on uro_CategoryID = usc_ID";
			object objectValue = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(text + " WHERE uro_Userid = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM>", args, dbConnection, dbTransaction));
			object objectValue2 = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(text + " WHERE uro_Userid = <PARAM_NUM>" + Conversions.ToString(UserID) + "</PARAM> AND usc_UsePackItemButtonLED = 1", args, dbConnection, dbTransaction));
			if (objectValue != null && objectValue2 != null && Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue)) > 0 && Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue2)) > 0 && Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue)) == Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue2)))
			{
				result = true;
			}
			DBConnection.Commit(dbTransaction, args);
			return result;
		}
		catch (DbDeadLockException ex3)
		{
			ProjectData.SetProjectError(ex3);
			DbDeadLockException ex4 = ex3;
			Trace.WriteLine("UserCanPressPackItemButton: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			Trace.WriteLine("UserCanPressPackItemButton: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
			try
			{
				DBConnection.Rollback(dbTransaction, args);
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
			throw new Exception(ex8.Message, ex8);
		}
		finally
		{
			dbTransaction?.Dispose();
			dbTransaction = null;
			dbConnection.Close();
			dbConnection.Dispose();
			dbConnection = null;
		}
		return false;
	}

	bool IUsers.UserCanPressPackItemButton(ILVisionForm args, int UserID)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UserCanPressPackItemButton
		return this.UserCanPressPackItemButton(args, UserID);
	}

	public bool ChangeUserPassword(string UserName, string OldPassword, string NewPassword, ILVisionForm args)
	{
		string text = DBFunctions.SQLUpper(args, "usr_Login") + " = " + DBFunctions.SQLUpper(args, "<PARAM_CHAR>'" + UserName + "'</PARAM>");
		if (args.LogisticSiteID != 0)
		{
			text = text + " AND usr_LogisticSiteID = <PARAM_NUM>" + Conversions.ToString(args.LogisticSiteID) + "</PARAM>";
		}
		DataSet dataSet = modTools.DBRoutines.SelectTable("LV_Users", UsersSQLSelect.lv_Users(args, "*", text, "", SQLTools.LockingTypes.NO_LOCK), args);
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (!dataRow.IsNull("usr_EncryptedLED") && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow["usr_EncryptedLED"])) == 1)
			{
				CCrypto cCrypto = new CCrypto();
				string left = cCrypto.EncryptString(OldPassword, utf8: false);
				if (!dataRow.IsNull("usr_Password") && Operators.CompareString(left, dataRow["usr_Password"].ToString(), TextCompare: false) == 0)
				{
					string text2 = cCrypto.EncryptString(NewPassword, utf8: true);
					if (Operators.CompareString(left, text2, TextCompare: false) == 0)
					{
						string text3;
						using (IDbConnection con = DBConnection.Open(args))
						{
							text3 = CMessages.GetMessage("MSG_PasswordsMustDifferError", con, null, args);
						}
						if (string.IsNullOrEmpty(text3))
						{
							text3 = "The new password is the same as the old one. Please choose a different password.";
						}
						throw new Exception(text3);
					}
					dataRow["usr_Password"] = text2;
					dataRow["usr_EncryptedLED"] = 1;
					dataRow["usr_PasswordChangedDate"] = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(DBFunctions.ServerDate(args), args));
					if (UsersSQLDataset.LV_Users(dataSet, args, null, null) > 0)
					{
						return true;
					}
					return false;
				}
				left = cCrypto.EncryptString(OldPassword, utf8: true);
				if (!dataRow.IsNull("usr_Password") && Operators.CompareString(left, dataRow["usr_Password"].ToString(), TextCompare: false) == 0)
				{
					string text4 = cCrypto.EncryptString(NewPassword, utf8: true);
					if (Operators.CompareString(left, text4, TextCompare: false) == 0)
					{
						string text5;
						using (IDbConnection con2 = DBConnection.Open(args))
						{
							text5 = CMessages.GetMessage("MSG_PasswordsMustDifferError", con2, null, args);
						}
						if (string.IsNullOrEmpty(text5))
						{
							text5 = "The new password is the same as the old one. Please choose a different password.";
						}
						throw new Exception(text5);
					}
					dataRow["usr_Password"] = text4;
					dataRow["usr_EncryptedLED"] = 1;
					dataRow["usr_PasswordChangedDate"] = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(DBFunctions.ServerDate(args), args));
					if (UsersSQLDataset.LV_Users(dataSet, args, null, null) > 0)
					{
						return true;
					}
					return false;
				}
			}
			else if (!dataRow.IsNull("usr_Password") && Operators.CompareString(OldPassword, dataRow["usr_Password"].ToString(), TextCompare: false) == 0)
			{
				CCrypto cCrypto2 = new CCrypto();
				if (Operators.CompareString(dataRow["usr_Password"].ToString(), NewPassword, TextCompare: false) == 0)
				{
					string text6;
					using (IDbConnection con3 = DBConnection.Open(args))
					{
						text6 = CMessages.GetMessage("MSG_PasswordsMustDifferError", con3, null, args);
					}
					if (string.IsNullOrEmpty(text6))
					{
						text6 = "The new password is the same as the old one. Please choose a different password.";
					}
					throw new Exception(text6);
				}
				dataRow["usr_Password"] = cCrypto2.EncryptString(NewPassword, utf8: true);
				dataRow["usr_EncryptedLED"] = 1;
				dataRow["usr_PasswordChangedDate"] = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(DBFunctions.ServerDate(args), args));
				if (UsersSQLDataset.LV_Users(dataSet, args, null, null) > 0)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	bool IUsers.ChangeUserPassword(string UserName, string OldPassword, string NewPassword, ILVisionForm args)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ChangeUserPassword
		return this.ChangeUserPassword(UserName, OldPassword, NewPassword, args);
	}

	public void OpenPersonDatasets(ILVisionForm args, string code, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		int personID = 0;
		if (Operators.CompareString(code, string.Empty, TextCompare: false) != 0)
		{
			string strSQL = UsersSQLSelect.V_Person(args, "per_ID", DBFunctions.SQLUpper(args, "SmartCard") + " = " + DBFunctions.SQLUpper(args, "'" + modTools.DBRoutines.CheckQuote(args, code) + "'"), "", SQLTools.LockingTypes.NO_LOCK);
			object objectValue = RuntimeHelpers.GetObjectValue(modTools.DBRoutines.SelectSingleValue(strSQL, args));
			if (objectValue != null && !Microsoft.VisualBasic.Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)) && Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue)) > 0)
			{
				personID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		_OpenPersonDatasets(args, personID, ref dsPerson, ref dsTransportMean);
	}

	void IUsers.OpenPersonDatasets(ILVisionForm args, string code, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenPersonDatasets
		this.OpenPersonDatasets(args, code, ref dsPerson, ref dsTransportMean);
	}

	public void OpenPersonDatasets(ILVisionForm args, int PersonID, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		_OpenPersonDatasets(args, PersonID, ref dsPerson, ref dsTransportMean);
	}

	void IUsers.OpenPersonDatasets(ILVisionForm args, int PersonID, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenPersonDatasets
		this.OpenPersonDatasets(args, PersonID, ref dsPerson, ref dsTransportMean);
	}

	public void _OpenPersonDatasets(ILVisionForm args, int PersonID, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		IDbConnection dbConnection;
		try
		{
			dbConnection = DBConnection.Open(args);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			if (PersonID <= 0)
			{
				dsPerson = modTools.DBRoutines.OpenSchema("V_Person", args);
				dsTransportMean = modTools.DBRoutines.OpenSchema("VGT_PersonTransportMean", args);
				return;
			}
			string sQL = UsersSQLSelect.V_Person(args, "*", "per_ID = " + Conversions.ToString(PersonID), "", SQLTools.LockingTypes.NO_LOCK);
			dsPerson = modTools.DBRoutines.SelectTable("V_Person", sQL, args, dbConnection);
			sQL = GateSQLSelect.VGT_PersonTransportMean(args, "*", "ptm_PersonID = " + Conversions.ToString(PersonID), "", SQLTools.LockingTypes.NO_LOCK);
			dsTransportMean = modTools.DBRoutines.SelectTable("VGT_PersonTransportMean", sQL, args, dbConnection);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			if (dbConnection != null)
			{
				dbConnection.Close();
				dbConnection.Dispose();
			}
		}
	}

	public int UpdatePersonDatasets(ILVisionForm args, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		IDbTransaction dbTransaction = null;
		DataSet dataSet = null;
		DataSet dataSet2 = null;
		if (dsPerson != null)
		{
			dataSet = dsPerson.Copy();
		}
		if (dsTransportMean != null)
		{
			dataSet2 = dsTransportMean.Copy();
		}
		checked
		{
			int num = default;
			while (true)
			{
				IDbConnection dbConnection;
				try
				{
					dbConnection = DBConnection.Open(args);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				try
				{
					dbTransaction = DBConnection.BeginTransaction(args, dbConnection);
					modTools.DBRoutines.RelateDatasets(args, dsPerson, dsTransportMean, "per_ID", "ptm_PersonID", null, dbConnection, dbTransaction);
					num += UsersSQLDataset.COM_Person(dsPerson, args, dbConnection, dbTransaction, (DataRowState)(-1), bGetNextRow: false);
					num += GateSQLDataset.GT_PersonTransportMean(dsTransportMean, args, dbConnection, dbTransaction);
					DBConnection.Commit(dbTransaction, args);
					return num;
				}
				catch (DbDeadLockException ex3)
				{
					ProjectData.SetProjectError(ex3);
					DbDeadLockException ex4 = ex3;
					Trace.WriteLine("UpdatePersonDatasets: \r\n" + ex4.Message + "\r\n" + ex4.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsPerson = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsTransportMean = dataSet2.Copy();
					}
					ProjectData.ClearProjectError();
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					Trace.WriteLine("UpdatePersonDatasets: \r\n" + ex8.Message + "\r\n" + ex8.StackTrace);
					try
					{
						DBConnection.Rollback(dbTransaction, args);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ProjectData.ClearProjectError();
					}
					if (dataSet != null)
					{
						dsPerson = dataSet.Copy();
					}
					if (dataSet2 != null)
					{
						dsTransportMean = dataSet2.Copy();
					}
					throw new Exception(ex8.Message, ex8);
				}
				finally
				{
					dbConnection.Close();
					dbConnection.Dispose();
					dbConnection = null;
					dbTransaction?.Dispose();
					dbTransaction = null;
				}
			}
		}
	}

	int IUsers.UpdatePersonDatasets(ILVisionForm args, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		//ILSpy generated this explicit interface implementation from .override directive in UpdatePersonDatasets
		return this.UpdatePersonDatasets(args, ref dsPerson, ref dsTransportMean);
	}

	public DataSet OpenPersonTransportMean(ILVisionForm args, int PersonID)
	{
		string sQL = GateSQLSelect.VGT_PersonTransportMean(args, "*", "ptm_PersonID = " + Conversions.ToString(PersonID), "", SQLTools.LockingTypes.NO_LOCK);
		return modTools.DBRoutines.SelectTable("VGT_PersonTransportMean", sQL, args);
	}

	DataSet IUsers.OpenPersonTransportMean(ILVisionForm args, int PersonID)
	{
		//ILSpy generated this explicit interface implementation from .override directive in OpenPersonTransportMean
		return this.OpenPersonTransportMean(args, PersonID);
	}
}
