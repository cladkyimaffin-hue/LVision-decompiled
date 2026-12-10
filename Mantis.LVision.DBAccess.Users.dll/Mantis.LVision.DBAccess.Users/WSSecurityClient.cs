using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.DBAccess.Users;

public class WSSecurityClient
{
	public class Fire
	{
		private string _WSServiceUrl;

		private string _WSServiceRESFulUrl;

		private readonly string _WSServiceCommand;

		public Fire(ILVisionForm args)
		{
			_WSServiceUrl = "";
			_WSServiceRESFulUrl = "";
			_WSServiceCommand = "SecurityClient";
			if (args.Parameters["sys_LicenseRESTFulUrl"] != null)
			{
				_WSServiceRESFulUrl = args.Parameters["sys_LicenseRESTFulUrl"].ToString();
			}
			if (args.Parameters["sys_LicenseUrl"] != null)
			{
				_WSServiceUrl = args.Parameters["sys_LicenseUrl"].ToString();
				if (!_WSServiceUrl.StartsWith("http://", StringComparison.InvariantCultureIgnoreCase))
				{
					_WSServiceUrl = "http://" + _WSServiceUrl;
				}
			}
		}

		public void RF_UpdateExpireDate2(ILVisionForm args, string HardwareID, string sExpire)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSUpdateExpireDateRequest request = new WSUpdateExpireDateRequest
				{
					Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient"),
					ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient"),
					DatabaseType = args.DataBaseType,
					HardwareID = HardwareID,
					sExpire = sExpire
				};
				WSUpdateExpireDateResponse wSUpdateExpireDateResponse = iWSSecurityClient.RF_UpdateExpireDate2(request);
				if (wSUpdateExpireDateResponse != null)
				{
					string text = ((Operators.CompareString(wSUpdateExpireDateResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSUpdateExpireDateResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSUpdateExpireDateResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSUpdateExpireDateResponse.ExceptionMessage;
						exceptionType = wSUpdateExpireDateResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
		}

		public void RF_UpdateExpireDate(ILVisionForm args, string HardwareID, string sExpire)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSUpdateExpireDateRequest request = new WSUpdateExpireDateRequest
				{
					HardwareID = HardwareID,
					sExpire = sExpire,
					Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient"),
					ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient"),
					DatabaseType = args.DataBaseType
				};
				WSUpdateExpireDateResponse wSUpdateExpireDateResponse = iWSSecurityClient.RF_UpdateExpireDate(request);
				if (wSUpdateExpireDateResponse != null)
				{
					string text = ((Operators.CompareString(wSUpdateExpireDateResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSUpdateExpireDateResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSUpdateExpireDateResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSUpdateExpireDateResponse.ExceptionMessage;
						exceptionType = wSUpdateExpireDateResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
		}

		public bool ValidateKey(ILVisionForm args, string key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, string ActivateKey, ref string sModules, object expireDate, ref bool bIsPartner)
		{
			IWSSecurityClient iWSSecurityClient = null;
			bool result = false;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSValidateKeyRequest wSValidateKeyRequest = new WSValidateKeyRequest
				{
					ActivateKey = ActivateKey,
					Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient"),
					ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient"),
					DatabaseType = args.DataBaseType
				};
				if (expireDate != null)
				{
					wSValidateKeyRequest.expireDate = Conversions.ToDate(expireDate).Ticks;
				}
				wSValidateKeyRequest.key = key;
				WSValidateKeyResponse wSValidateKeyResponse = iWSSecurityClient.ValidateKey(wSValidateKeyRequest);
				if (wSValidateKeyResponse != null)
				{
					result = wSValidateKeyResponse.ReturnValue;
					bIsPartner = wSValidateKeyResponse.bIsPartner;
					daysLeft = wSValidateKeyResponse.daysLeft;
					string text = ((Operators.CompareString(wSValidateKeyResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSValidateKeyResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSValidateKeyResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSValidateKeyResponse.ExceptionMessage;
						exceptionType = wSValidateKeyResponse.ExceptionType;
					}
					maxUsers = wSValidateKeyResponse.maxUsers;
					sCompany = wSValidateKeyResponse.sCompany;
					if (wSValidateKeyResponse.sExpireDate > 0)
					{
						sExpireDate = new DateTime(wSValidateKeyResponse.sExpireDate);
					}
					sModules = wSValidateKeyResponse.sModules;
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
			return result;
		}

		public bool ReadKey(ILVisionForm args, ref string Key, ref int maxUsers, ref string sCompany, ref DateTime sExpireDate, ref int daysLeft, ref string ActivationKey, ref string sModules, ref bool bIsNew, ref bool bIsPartner)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			bool returnValue = default;
			try
			{
				iWSSecurityClient = GetObject();
				WSReadKeyRequest request = new WSReadKeyRequest
				{
					Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient"),
					ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient"),
					DatabaseType = args.DataBaseType
				};
				WSReadKeyResponse wSReadKeyResponse = iWSSecurityClient.ReadKey(request);
				if (wSReadKeyResponse != null)
				{
					ActivationKey = wSReadKeyResponse.ActivationKey;
					bIsNew = wSReadKeyResponse.bIsNew;
					bIsPartner = wSReadKeyResponse.bIsPartner;
					daysLeft = wSReadKeyResponse.daysLeft;
					string text = ((Operators.CompareString(wSReadKeyResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSReadKeyResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSReadKeyResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSReadKeyResponse.ExceptionMessage;
						exceptionType = wSReadKeyResponse.ExceptionType;
					}
					Key = wSReadKeyResponse.Key;
					maxUsers = wSReadKeyResponse.maxUsers;
					returnValue = wSReadKeyResponse.ReturnValue;
					sCompany = wSReadKeyResponse.sCompany;
					if (wSReadKeyResponse.sExpireDate > 0)
					{
						sExpireDate = new DateTime(wSReadKeyResponse.sExpireDate);
					}
					sModules = wSReadKeyResponse.sModules;
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
			return returnValue;
		}

		public string GetUserDefaultLinks(ILVisionForm args)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			string result = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSGetUserDefaultLinksRequest wSGetUserDefaultLinksRequest = new WSGetUserDefaultLinksRequest();
				wSGetUserDefaultLinksRequest.Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient");
				wSGetUserDefaultLinksRequest.ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient");
				wSGetUserDefaultLinksRequest.DatabaseType = args.DataBaseType;
				WSGetUserDefaultLinksResponse userDefaultLinks = iWSSecurityClient.GetUserDefaultLinks(wSGetUserDefaultLinksRequest);
				if (userDefaultLinks != null)
				{
					result = userDefaultLinks.ReturnValue;
					string text = ((Operators.CompareString(userDefaultLinks.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(userDefaultLinks.Confirm, "lvclient") : ProductKey.DecrytNew(userDefaultLinks.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = userDefaultLinks.ExceptionMessage;
						exceptionType = userDefaultLinks.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
			return result;
		}

		public void SetUserDefaultLinks(ILVisionForm args, string value)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSSetUserDefaultLinksRequest wSSetUserDefaultLinksRequest = new WSSetUserDefaultLinksRequest();
				wSSetUserDefaultLinksRequest.value = value;
				wSSetUserDefaultLinksRequest.Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient");
				wSSetUserDefaultLinksRequest.ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient");
				wSSetUserDefaultLinksRequest.DatabaseType = args.DataBaseType;
				WSSetUserDefaultLinksResponse wSSetUserDefaultLinksResponse = iWSSecurityClient.SetUserDefaultLinks(wSSetUserDefaultLinksRequest);
				if (wSSetUserDefaultLinksResponse != null)
				{
					string text = ((Operators.CompareString(wSSetUserDefaultLinksResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSSetUserDefaultLinksResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSSetUserDefaultLinksResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSSetUserDefaultLinksResponse.ExceptionMessage;
						exceptionType = wSSetUserDefaultLinksResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
		}

		public string GetUserFormDesignDefaults(ILVisionForm args)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			string result = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSGetUserFormDesignDefaultsRequest wSGetUserFormDesignDefaultsRequest = new WSGetUserFormDesignDefaultsRequest();
				wSGetUserFormDesignDefaultsRequest.Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient");
				wSGetUserFormDesignDefaultsRequest.ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient");
				wSGetUserFormDesignDefaultsRequest.DatabaseType = args.DataBaseType;
				WSGetUserFormDesignDefaultsResponse userFormDesignDefaults = iWSSecurityClient.GetUserFormDesignDefaults(wSGetUserFormDesignDefaultsRequest);
				if (userFormDesignDefaults != null)
				{
					result = userFormDesignDefaults.ReturnValue;
					string text = ((Operators.CompareString(userFormDesignDefaults.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(userFormDesignDefaults.Confirm, "lvclient") : ProductKey.DecrytNew(userFormDesignDefaults.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = userFormDesignDefaults.ExceptionMessage;
						exceptionType = userFormDesignDefaults.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
			return result;
		}

		public void SetUserFormDesignDefaults(ILVisionForm args, string value)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSSetUserFormDesignDefaultsRequest wSSetUserFormDesignDefaultsRequest = new WSSetUserFormDesignDefaultsRequest();
				wSSetUserFormDesignDefaultsRequest.value = value;
				wSSetUserFormDesignDefaultsRequest.Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient");
				wSSetUserFormDesignDefaultsRequest.ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient");
				wSSetUserFormDesignDefaultsRequest.DatabaseType = args.DataBaseType;
				WSSetUserFormDesignDefaultsResponse wSSetUserFormDesignDefaultsResponse = iWSSecurityClient.SetUserFormDesignDefaults(wSSetUserFormDesignDefaultsRequest);
				if (wSSetUserFormDesignDefaultsResponse != null)
				{
					string text = ((Operators.CompareString(wSSetUserFormDesignDefaultsResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSSetUserFormDesignDefaultsResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSSetUserFormDesignDefaultsResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSSetUserFormDesignDefaultsResponse.ExceptionMessage;
						exceptionType = wSSetUserFormDesignDefaultsResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
		}

		public void Reset(string key, string sSQLValue, ILVisionForm args)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSResetRequest request = new WSResetRequest
				{
					Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient"),
					ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient"),
					DatabaseType = args.DataBaseType,
					key = key,
					sSQLValue = sSQLValue
				};
				WSResetResponse wSResetResponse = iWSSecurityClient.Reset(request);
				if (wSResetResponse != null)
				{
					string text = ((Operators.CompareString(wSResetResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSResetResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSResetResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSResetResponse.ExceptionMessage;
						exceptionType = wSResetResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
		}

		public bool SetInvalidKey(ILVisionForm args)
		{
			IWSSecurityClient iWSSecurityClient = null;
			string exceptionMessage = null;
			string exceptionType = null;
			try
			{
				iWSSecurityClient = GetObject();
				WSSetInvalidKeyRequest wSSetInvalidKeyRequest = new WSSetInvalidKeyRequest();
				wSSetInvalidKeyRequest.Connection = ProductKey.Encrypt("ConnectionString:" + args.ConnectionString, "lvclient");
				wSSetInvalidKeyRequest.ConnectionWeb = ProductKey.EncryptNew("ConnectionString:" + args.ConnectionString, "lvwebclient");
				wSSetInvalidKeyRequest.DatabaseType = args.DataBaseType;
				WSSetInvalidKeyResponse wSSetInvalidKeyResponse = iWSSecurityClient.SetInvalidKey(wSSetInvalidKeyRequest);
				if (wSSetInvalidKeyResponse != null)
				{
					string text = ((Operators.CompareString(wSSetInvalidKeyResponse.ConfirmWeb, string.Empty, TextCompare: false) == 0) ? ProductKey.Decryt(wSSetInvalidKeyResponse.Confirm, "lvclient") : ProductKey.DecrytNew(wSSetInvalidKeyResponse.ConfirmWeb, "lvwebclient"));
					if (text == null || !text.Equals("ola pane mia xara", StringComparison.InvariantCultureIgnoreCase))
					{
						exceptionMessage = "Invalid reply";
						exceptionType = "GeneralException";
					}
					else
					{
						exceptionMessage = wSSetInvalidKeyResponse.ExceptionMessage;
						exceptionType = wSSetInvalidKeyResponse.ExceptionType;
					}
				}
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Close();
					}
					iWSSecurityClient = null;
				}
				catch (TimeoutException ex)
				{
					ProjectData.SetProjectError(ex);
					TimeoutException ex2 = ex;
					exceptionMessage = ex2.Message;
					exceptionType = "GeneralException";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				try
				{
					if (iWSSecurityClient is LVisionSecurityClient)
					{
						((LVisionSecurityClient)iWSSecurityClient).Abort();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				throw new Exception("RF Server invalid state");
			}
			finally
			{
				if (iWSSecurityClient != null && iWSSecurityClient is LVisionSecurityClient && ((LVisionSecurityClient)iWSSecurityClient).State == CommunicationState.Opened && iWSSecurityClient is LVisionSecurityClient)
				{
					((LVisionSecurityClient)iWSSecurityClient).Close();
				}
			}
			CheckException(exceptionType, exceptionMessage);
			return false;
		}

		private IWSSecurityClient GetObject()
		{
			if (!string.IsNullOrEmpty(_WSServiceRESFulUrl))
			{
				return new LVisionSecurityClientHTTP(_WSServiceRESFulUrl, _WSServiceCommand);
			}
			BasicHttpBinding basicHttpBinding;
			try
			{
				basicHttpBinding = new BasicHttpBinding("BasicHttpBinding_Default");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				basicHttpBinding = new BasicHttpBinding
				{
					OpenTimeout = new TimeSpan(0, 2, 0),
					CloseTimeout = new TimeSpan(0, 0, 1),
					ReceiveTimeout = new TimeSpan(0, 2, 0),
					SendTimeout = new TimeSpan(0, 2, 0),
					AllowCookies = false,
					BypassProxyOnLocal = false,
					HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
					MaxBufferSize = 65536,
					MaxBufferPoolSize = 524288L,
					MaxReceivedMessageSize = 65536L,
					MessageEncoding = WSMessageEncoding.Text,
					TextEncoding = Encoding.UTF8,
					TransferMode = TransferMode.Buffered,
					UseDefaultWebProxy = true
				};
				basicHttpBinding.ReaderQuotas.MaxDepth = 32;
				basicHttpBinding.ReaderQuotas.MaxStringContentLength = 64000;
				basicHttpBinding.ReaderQuotas.MaxArrayLength = 16384;
				basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 4096;
				basicHttpBinding.ReaderQuotas.MaxNameTableCharCount = 16384;
				basicHttpBinding.Security.Mode = BasicHttpSecurityMode.None;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
				basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.None;
				basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
				ProjectData.ClearProjectError();
			}
			LVisionSecurityClient lVisionSecurityClient = new LVisionSecurityClient(basicHttpBinding, new EndpointAddress(new Uri($"{_WSServiceUrl}/{_WSServiceCommand}")));
			lVisionSecurityClient.Open();
			return lVisionSecurityClient;
		}

		private void CheckException(string ExceptionType, string ExceptionMessage)
		{
			if (ExceptionType != null)
			{
				if (ExceptionType.IndexOf("ExpiredKeyException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.ExpiredKeyException();
				}
				if (ExceptionType.IndexOf("GeneralException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.GeneralException();
				}
				if (ExceptionType.IndexOf("InvalidKeyException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.InvalidKeyException();
				}
				if (ExceptionType.IndexOf("LicenceNotAvailableException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.LicenceNotAvailableException();
				}
				if (ExceptionType.IndexOf("LicenceViolationException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.LicenceViolationException();
				}
				if (ExceptionType.IndexOf("LicenceWrongVersionException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new SecurityExceptions.LicenceWrongVersionException();
				}
				if (ExceptionType.IndexOf("MissingKeyException", StringComparison.InvariantCultureIgnoreCase) >= 0)
				{
					throw new Exception(ExceptionMessage);
				}
			}
		}
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSException", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSRequest
	{
		[DataMember]
		public string Connection { get; set; }

		[DataMember]
		public string ConnectionWeb { get; set; }

		[DataMember]
		public int DatabaseType { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSException", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSException
	{
		[DataMember]
		public string ExceptionType { get; set; }

		[DataMember]
		public string ExceptionMessage { get; set; }

		[DataMember]
		public string Confirm { get; set; }

		[DataMember]
		public string ConfirmWeb { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSResetResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSResetResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSResetRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSResetRequest : WSRequest
	{
		[DataMember]
		public string key { get; set; }

		[DataMember]
		public string sSQLValue { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetUserDefaultLinksResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetUserDefaultLinksResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetUserDefaultLinksRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetUserDefaultLinksRequest : WSRequest
	{
		[DataMember]
		public string value { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetUserFormDesignDefaultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetUserFormDesignDefaultsResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetUserFormDesignDefaultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetUserFormDesignDefaultsRequest : WSRequest
	{
		[DataMember]
		public string value { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetUserDefaultLinksRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetUserDefaultLinksRequest : WSRequest
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetUserDefaultLinksResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetUserDefaultLinksResponse : WSException
	{
		[DataMember]
		public string ReturnValue { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetUserFormDesignDefaultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetUserFormDesignDefaultsRequest : WSRequest
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetUserFormDesignDefaultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetUserFormDesignDefaultsResponse : WSException
	{
		[DataMember]
		public string ReturnValue { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSReadKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSReadKeyRequest : WSRequest
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSUpdateExpireDateRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSUpdateExpireDateRequest : WSRequest
	{
		[DataMember]
		public string HardwareID { get; set; }

		[DataMember]
		public string sExpire { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSUpdateExpireDateReply", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSUpdateExpireDateResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetInfoResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetInfoResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSGetInfoRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSGetInfoRequest : WSRequest
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetInvalidKeyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetInvalidKeyResponse : WSException
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSSetInvalidKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSSetInvalidKeyRequest : WSRequest
	{
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSReadKeyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSReadKeyResponse : WSException
	{
		[DataMember]
		public bool ReturnValue { get; set; }

		[DataMember]
		public string Key { get; set; }

		[DataMember]
		public int maxUsers { get; set; }

		[DataMember]
		public string sCompany { get; set; }

		[DataMember]
		public long sExpireDate { get; set; }

		[DataMember]
		public int daysLeft { get; set; }

		[DataMember]
		public string ActivationKey { get; set; }

		[DataMember]
		public string sModules { get; set; }

		[DataMember]
		public bool bIsNew { get; set; }

		[DataMember]
		public bool bIsPartner { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSReadKeyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSValidateKeyResponse : WSException
	{
		[DataMember]
		public bool ReturnValue { get; set; }

		[DataMember]
		public int maxUsers { get; set; }

		[DataMember]
		public string sCompany { get; set; }

		[DataMember]
		public long sExpireDate { get; set; }

		[DataMember]
		public int daysLeft { get; set; }

		[DataMember]
		public string sModules { get; set; }

		[DataMember]
		public bool bIsPartner { get; set; }
	}

	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "WSSecutityServer.WSValidateKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Mantis.LVision.RFApplication")]
	public class WSValidateKeyRequest : WSRequest
	{
		[DataMember]
		public string key { get; set; }

		[DataMember]
		public long expireDate { get; set; }

		[DataMember]
		public string ActivateKey { get; set; }
	}

	public class LVisionSecurityClientHTTP : IWSSecurityClient
	{
		private string _url;

		private string _command;

		private static HttpClient _httpClient = null;

		public LVisionSecurityClientHTTP(string url, string command)
		{
			if (_httpClient == null)
			{
				_httpClient = new HttpClient
				{
					Timeout = new TimeSpan(0, 0, 60)
				};
				CryptoX cryptoX = new CryptoX();
				string parameter = cryptoX.EncryptNew("46334731413844303753482D3744462D54455354");
				_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", parameter);
			}
			_url = url;
			_command = command;
		}

		private T2 Execute<T1, T2>(T1 request, string command)
		{
			using (new MemoryStream())
			{
				Assembly assembly = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(Mantis.LVision.Interfaces.Tools.StartupPath()), "Newtonsoft.Json.dll"));
				Type type = assembly.GetType("Newtonsoft.Json.JsonConvert");
				MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
				List<MethodInfo> list = methods.Where([SpecialName] (MethodInfo f) => f.Name.Equals("SerializeObject") && f.GetParameters().Count() == 1).ToList();
				object objectValue = RuntimeHelpers.GetObjectValue(list[0].Invoke(null, new object[1] { request }));
				string content = objectValue.ToString();
				StringContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
				HttpResponseMessage result = _httpClient.PostAsync($"{_url}/{command}", content2).Result;
				result.EnsureSuccessStatusCode();
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				list = methods.Where([SpecialName] (MethodInfo f) => f.Name.Equals("DeserializeObject") && f.GetParameters().Count() == 1 && f.IsGenericMethod).ToList();
				MethodInfo methodInfo = list[0].MakeGenericMethod(typeof(T2));
				objectValue = RuntimeHelpers.GetObjectValue(methodInfo.Invoke(null, new object[1] { result2 }));
				return Conversions.ToGenericParameter<T2>(objectValue);
			}
		}

		public WSGetInfoResponse GetInfo(WSGetInfoRequest request)
		{
			return Execute<WSGetInfoRequest, WSGetInfoResponse>(request, "GetInfo");
		}

		WSGetInfoResponse IWSSecurityClient.GetInfo(WSGetInfoRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetInfo
			return this.GetInfo(request);
		}

		public WSSetInvalidKeyResponse SetInvalidKey(WSSetInvalidKeyRequest request)
		{
			return Execute<WSSetInvalidKeyRequest, WSSetInvalidKeyResponse>(request, "SetInvalidKey");
		}

		WSSetInvalidKeyResponse IWSSecurityClient.SetInvalidKey(WSSetInvalidKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetInvalidKey
			return this.SetInvalidKey(request);
		}

		public WSResetResponse Reset(WSResetRequest request)
		{
			return Execute<WSResetRequest, WSResetResponse>(request, "Reset");
		}

		WSResetResponse IWSSecurityClient.Reset(WSResetRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Reset
			return this.Reset(request);
		}

		public WSSetUserFormDesignDefaultsResponse SetUserFormDesignDefaults(WSSetUserFormDesignDefaultsRequest request)
		{
			return Execute<WSSetUserFormDesignDefaultsRequest, WSSetUserFormDesignDefaultsResponse>(request, "SetUserFormDesignDefaults");
		}

		WSSetUserFormDesignDefaultsResponse IWSSecurityClient.SetUserFormDesignDefaults(WSSetUserFormDesignDefaultsRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetUserFormDesignDefaults
			return this.SetUserFormDesignDefaults(request);
		}

		public WSGetUserFormDesignDefaultsResponse GetUserFormDesignDefaults(WSGetUserFormDesignDefaultsRequest request)
		{
			return Execute<WSGetUserFormDesignDefaultsRequest, WSGetUserFormDesignDefaultsResponse>(request, "GetUserFormDesignDefaults");
		}

		WSGetUserFormDesignDefaultsResponse IWSSecurityClient.GetUserFormDesignDefaults(WSGetUserFormDesignDefaultsRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetUserFormDesignDefaults
			return this.GetUserFormDesignDefaults(request);
		}

		public WSSetUserDefaultLinksResponse SetUserDefaultLinks(WSSetUserDefaultLinksRequest request)
		{
			return Execute<WSSetUserDefaultLinksRequest, WSSetUserDefaultLinksResponse>(request, "SetUserDefaultLinks");
		}

		WSSetUserDefaultLinksResponse IWSSecurityClient.SetUserDefaultLinks(WSSetUserDefaultLinksRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetUserDefaultLinks
			return this.SetUserDefaultLinks(request);
		}

		public WSGetUserDefaultLinksResponse GetUserDefaultLinks(WSGetUserDefaultLinksRequest request)
		{
			return Execute<WSGetUserDefaultLinksRequest, WSGetUserDefaultLinksResponse>(request, "GetUserDefaultLinks");
		}

		WSGetUserDefaultLinksResponse IWSSecurityClient.GetUserDefaultLinks(WSGetUserDefaultLinksRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetUserDefaultLinks
			return this.GetUserDefaultLinks(request);
		}

		public WSReadKeyResponse ReadKey(WSReadKeyRequest request)
		{
			return Execute<WSReadKeyRequest, WSReadKeyResponse>(request, "ReadKey");
		}

		WSReadKeyResponse IWSSecurityClient.ReadKey(WSReadKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ReadKey
			return this.ReadKey(request);
		}

		public WSValidateKeyResponse ValidateKey(WSValidateKeyRequest request)
		{
			return Execute<WSValidateKeyRequest, WSValidateKeyResponse>(request, "ValidateKey");
		}

		WSValidateKeyResponse IWSSecurityClient.ValidateKey(WSValidateKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ValidateKey
			return this.ValidateKey(request);
		}

		public WSUpdateExpireDateResponse RF_UpdateExpireDate2(WSUpdateExpireDateRequest request)
		{
			return Execute<WSUpdateExpireDateRequest, WSUpdateExpireDateResponse>(request, "RF_UpdateExpireDate2");
		}

		WSUpdateExpireDateResponse IWSSecurityClient.RF_UpdateExpireDate2(WSUpdateExpireDateRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RF_UpdateExpireDate2
			return this.RF_UpdateExpireDate2(request);
		}

		public WSUpdateExpireDateResponse RF_UpdateExpireDate(WSUpdateExpireDateRequest request)
		{
			return Execute<WSUpdateExpireDateRequest, WSUpdateExpireDateResponse>(request, "RF_UpdateExpireDate");
		}

		WSUpdateExpireDateResponse IWSSecurityClient.RF_UpdateExpireDate(WSUpdateExpireDateRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RF_UpdateExpireDate
			return this.RF_UpdateExpireDate(request);
		}
	}

	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[ServiceContract(ConfigurationName = "LvisionEvents_Config")]
	public interface IWSSecurityClient
	{
		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/SetInvalidKey")]
		WSSetInvalidKeyResponse SetInvalidKey(WSSetInvalidKeyRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/GetInfo")]
		WSGetInfoResponse GetInfo(WSGetInfoRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/Reset")]
		WSResetResponse Reset(WSResetRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/SetUserFormDesignDefaults")]
		WSSetUserFormDesignDefaultsResponse SetUserFormDesignDefaults(WSSetUserFormDesignDefaultsRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/GetUserFormDesignDefaults")]
		WSGetUserFormDesignDefaultsResponse GetUserFormDesignDefaults(WSGetUserFormDesignDefaultsRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/SetUserDefaultLinks")]
		WSSetUserDefaultLinksResponse SetUserDefaultLinks(WSSetUserDefaultLinksRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/GetUserDefaultLinks")]
		WSGetUserDefaultLinksResponse GetUserDefaultLinks(WSGetUserDefaultLinksRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/ValidateKey")]
		WSValidateKeyResponse ValidateKey(WSValidateKeyRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/ReadKey")]
		WSReadKeyResponse ReadKey(WSReadKeyRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/RF_UpdateExpireDate2")]
		WSUpdateExpireDateResponse RF_UpdateExpireDate2(WSUpdateExpireDateRequest request);

		[OperationContract(Action = "http://tempuri.org/ILVisionWSSecurity/RF_UpdateExpireDate")]
		WSUpdateExpireDateResponse RF_UpdateExpireDate(WSUpdateExpireDateRequest request);
	}

	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	public class LVisionSecurityClient : ClientBase<IWSSecurityClient>, IWSSecurityClient
	{
		public LVisionSecurityClient()
		{
		}

		public LVisionSecurityClient(string endpointConfigurationName)
			: base(endpointConfigurationName)
		{
		}

		public LVisionSecurityClient(string endpointConfigurationName, string remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		public LVisionSecurityClient(string endpointConfigurationName, EndpointAddress remoteAddress)
			: base(endpointConfigurationName, remoteAddress)
		{
		}

		public LVisionSecurityClient(Binding binding, EndpointAddress remoteAddress)
			: base(binding, remoteAddress)
		{
		}

		public virtual WSGetInfoResponse GetInfo(WSGetInfoRequest request)
		{
			return Channel.GetInfo(request);
		}

		WSGetInfoResponse IWSSecurityClient.GetInfo(WSGetInfoRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetInfo
			return this.GetInfo(request);
		}

		public virtual WSSetInvalidKeyResponse SetInvalidKey(WSSetInvalidKeyRequest request)
		{
			return Channel.SetInvalidKey(request);
		}

		WSSetInvalidKeyResponse IWSSecurityClient.SetInvalidKey(WSSetInvalidKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetInvalidKey
			return this.SetInvalidKey(request);
		}

		public virtual WSResetResponse Reset(WSResetRequest request)
		{
			return Channel.Reset(request);
		}

		WSResetResponse IWSSecurityClient.Reset(WSResetRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Reset
			return this.Reset(request);
		}

		public virtual WSSetUserFormDesignDefaultsResponse SetUserFormDesignDefaults(WSSetUserFormDesignDefaultsRequest request)
		{
			return Channel.SetUserFormDesignDefaults(request);
		}

		WSSetUserFormDesignDefaultsResponse IWSSecurityClient.SetUserFormDesignDefaults(WSSetUserFormDesignDefaultsRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetUserFormDesignDefaults
			return this.SetUserFormDesignDefaults(request);
		}

		public virtual WSGetUserFormDesignDefaultsResponse GetUserFormDesignDefaults(WSGetUserFormDesignDefaultsRequest request)
		{
			return Channel.GetUserFormDesignDefaults(request);
		}

		WSGetUserFormDesignDefaultsResponse IWSSecurityClient.GetUserFormDesignDefaults(WSGetUserFormDesignDefaultsRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetUserFormDesignDefaults
			return this.GetUserFormDesignDefaults(request);
		}

		public virtual WSSetUserDefaultLinksResponse SetUserDefaultLinks(WSSetUserDefaultLinksRequest request)
		{
			return Channel.SetUserDefaultLinks(request);
		}

		WSSetUserDefaultLinksResponse IWSSecurityClient.SetUserDefaultLinks(WSSetUserDefaultLinksRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetUserDefaultLinks
			return this.SetUserDefaultLinks(request);
		}

		public virtual WSGetUserDefaultLinksResponse GetUserDefaultLinks(WSGetUserDefaultLinksRequest request)
		{
			return Channel.GetUserDefaultLinks(request);
		}

		WSGetUserDefaultLinksResponse IWSSecurityClient.GetUserDefaultLinks(WSGetUserDefaultLinksRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetUserDefaultLinks
			return this.GetUserDefaultLinks(request);
		}

		public virtual WSReadKeyResponse ReadKey(WSReadKeyRequest request)
		{
			return Channel.ReadKey(request);
		}

		WSReadKeyResponse IWSSecurityClient.ReadKey(WSReadKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ReadKey
			return this.ReadKey(request);
		}

		public virtual WSValidateKeyResponse ValidateKey(WSValidateKeyRequest request)
		{
			return Channel.ValidateKey(request);
		}

		WSValidateKeyResponse IWSSecurityClient.ValidateKey(WSValidateKeyRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in ValidateKey
			return this.ValidateKey(request);
		}

		public virtual WSUpdateExpireDateResponse RF_UpdateExpireDate2(WSUpdateExpireDateRequest request)
		{
			return Channel.RF_UpdateExpireDate2(request);
		}

		WSUpdateExpireDateResponse IWSSecurityClient.RF_UpdateExpireDate2(WSUpdateExpireDateRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RF_UpdateExpireDate2
			return this.RF_UpdateExpireDate2(request);
		}

		public virtual WSUpdateExpireDateResponse RF_UpdateExpireDate(WSUpdateExpireDateRequest request)
		{
			return Channel.RF_UpdateExpireDate(request);
		}

		WSUpdateExpireDateResponse IWSSecurityClient.RF_UpdateExpireDate(WSUpdateExpireDateRequest request)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RF_UpdateExpireDate
			return this.RF_UpdateExpireDate(request);
		}
	}
}
