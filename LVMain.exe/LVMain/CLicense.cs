using System;
using System.Globalization;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class CLicense
{
	public static bool ValidateLicense(LVBasicForm ofrmMain, ref string SiteKey, ref DateTime expireDate, ref int iMaxUsers, ref string sCompany, ref int daysLeft, ref string sModules, ref bool bIsNew, ref string activationkey, ref bool bIsPartner)
	{
		bool result = false;
		SQLExecutedEventHandler sQLExecuted = ofrmMain.Info.SQLExecuted;
		try
		{
			ofrmMain.Info.SQLExecuted = null;
			bool flag = default;
			while (true)
			{
				IL_0828:
				try
				{
					result = false;
					flag = false;
					sCompany = string.Empty;
					activationkey = string.Empty;
					bIsPartner = false;
					Security.ReadKey(ofrmMain, ref SiteKey, ref iMaxUsers, ref sCompany, ref expireDate, ref daysLeft, ref activationkey, ref sModules, ref bIsNew, ref bIsPartner);
					int num = ((Operators.CompareString(sModules, string.Empty, TextCompare: false) != 0) ? int.Parse(sModules, NumberStyles.AllowHexSpecifier) : 0);
					if ((num & 0x8000) != 32768)
					{
						throw new SecurityExceptions.LicenceWrongVersionException();
					}
					result = true;
				}
				catch (SecurityExceptions.LicenceWrongVersionException ex)
				{
					ProjectData.SetProjectError(ex);
					SecurityExceptions.LicenceWrongVersionException ex2 = ex;
					string text = ofrmMain.GetFormMessage("MSG_NoAccessToForm");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "You do not have access rights for this operation";
					}
					MessageBox.Show(text + ": Version 3+", ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (SecurityExceptions.LicenceNotAvailableException ex3)
				{
					ProjectData.SetProjectError(ex3);
					SecurityExceptions.LicenceNotAvailableException ex4 = ex3;
					string text = ofrmMain.GetFormMessage("MSG_NoLicenseKeyError");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "No license key found. Please enter a license key.";
					}
					MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (SecurityExceptions.ExpiredKeyException ex5)
				{
					ProjectData.SetProjectError(ex5);
					SecurityExceptions.ExpiredKeyException ex6 = ex5;
					string text = ofrmMain.GetFormMessage("MSG_LicenseExpiredError");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "Licence Key has Expired";
					}
					MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (SecurityExceptions.LicenceViolationException ex7)
				{
					ProjectData.SetProjectError(ex7);
					SecurityExceptions.LicenceViolationException ex8 = ex7;
					if (MessageBox.Show(ofrmMain.GetFormMessage("MSG_MaxUsersConnected"), ofrmMain.Text, MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand) != DialogResult.Retry)
					{
						ProjectData.ClearProjectError();
						break;
					}
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (SecurityExceptions.InvalidKeyException ex9)
				{
					ProjectData.SetProjectError(ex9);
					SecurityExceptions.InvalidKeyException ex10 = ex9;
					string text = ofrmMain.GetFormMessage("MSG_InvalidKeyError");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "The license key is invalid. Please enter a valid license key.";
					}
					MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (SecurityExceptions.MissingKeyException ex11)
				{
					ProjectData.SetProjectError(ex11);
					SecurityExceptions.MissingKeyException ex12 = ex11;
					string text = ofrmMain.GetFormMessage("MSG_NoLicenseKeyError");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "No license key found. Please enter a license key.";
					}
					MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					string text = ofrmMain.GetFormMessage("MSG_InvalidKeyError");
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "The license key is invalid. Please enter a valid license key.";
					}
					MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
					flag = true;
					ProjectData.ClearProjectError();
					goto IL_02c2;
				}
				break;
				IL_02c2:
				if (!flag)
				{
					break;
				}
				string text2 = Security.GenerateActivationKey(ofrmMain);
				while (true)
				{
					frmLicense frmLicense2 = new frmLicense();
					frmLicense2.txtActivation.Text = Security.MakeDisplayActivationKeyString(ofrmMain, sCompany, CryptoX.ConvertStringToHex(text2));
					if (Operators.CompareString(SiteKey, string.Empty, TextCompare: false) != 0 && SiteKey.Length == 32)
					{
						frmLicense2.txtKey1.Text = SiteKey.Substring(0, 4);
						frmLicense2.txtKey2.Text = SiteKey.Substring(4, 4);
						frmLicense2.txtKey3.Text = SiteKey.Substring(8, 4);
						frmLicense2.txtKey4.Text = SiteKey.Substring(12, 4);
						frmLicense2.txtKey5.Text = SiteKey.Substring(16, 4);
						frmLicense2.txtKey6.Text = SiteKey.Substring(20, 4);
						frmLicense2.txtKey7.Text = SiteKey.Substring(24, 4);
						frmLicense2.txtKey8.Text = SiteKey.Substring(28, 4);
						frmLicense2.GroupBox1.Visible = true;
						frmLicense2.GroupBoxWebKey.Visible = false;
					}
					else
					{
						frmLicense2.GroupBox1.Visible = false;
						frmLicense2.GroupBoxWebKey.Visible = true;
						frmLicense2.TextBoxWebKey.Text = SiteKey;
					}
					string text3;
					while (true)
					{
						switch (frmLicense2.ShowDialog())
						{
						case DialogResult.OK:
							text3 = ((Operators.CompareString(frmLicense2.TextBoxWebKey.Text, string.Empty, TextCompare: false) == 0) ? (frmLicense2.txtKey1.Text + frmLicense2.txtKey2.Text + frmLicense2.txtKey3.Text + frmLicense2.txtKey4.Text + frmLicense2.txtKey5.Text + frmLicense2.txtKey6.Text + frmLicense2.txtKey7.Text + frmLicense2.txtKey8.Text) : frmLicense2.TextBoxWebKey.Text);
							break;
						case DialogResult.Yes:
							goto IL_0505;
						default:
							text3 = string.Empty;
							break;
						}
						break;
						IL_0505:
						LogUsers logUsers = new LogUsers();
						logUsers.XX((frmMainBase)ofrmMain, frmLicense2.txtActivation.Text, SiteKey);
					}
					if (Operators.CompareString(text3, string.Empty, TextCompare: false) == 0)
					{
						break;
					}
					if (text3.Length < 255)
					{
						try
						{
							string left = sCompany;
							if (Security.ValidateKey(ofrmMain, text3, ref iMaxUsers, ref sCompany, ref expireDate, ref daysLeft, text2, ref sModules, null, ref bIsPartner))
							{
								if (Operators.CompareString(sCompany, string.Empty, TextCompare: false) == 0 || Operators.CompareString(left, string.Empty, TextCompare: false) == 0 || Operators.CompareString(left, sCompany, TextCompare: false) != 0)
								{
								}
								int num = ((Operators.CompareString(sModules, string.Empty, TextCompare: false) != 0) ? int.Parse(sModules, NumberStyles.AllowHexSpecifier) : 0);
								if ((num & 0x8000) != 32768)
								{
									throw new SecurityExceptions.LicenceWrongVersionException();
								}
								if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
								{
									Security.SetUserDefaultLinks(ofrmMain, CryptoX.ConvertStringToHex(text2));
								}
								if (!bIsPartner)
								{
									if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
									{
										Security.Reset(text3, CryptoX.ConvertStringToHex(text2), ofrmMain);
									}
									else
									{
										Security.Reset(text3, null, ofrmMain);
									}
									try
									{
										if (((frmMainBase)ofrmMain).Remote != null)
										{
											if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
											{
												((frmMainBase)ofrmMain).Remote.ChangeLicense(text3, CryptoX.ConvertStringToHex(text2).Replace("'", "''"));
											}
											else
											{
												((frmMainBase)ofrmMain).Remote.ChangeLicense(text3, "");
											}
										}
									}
									catch (Exception ex15)
									{
										ProjectData.SetProjectError(ex15);
										Exception ex16 = ex15;
										ProjectData.ClearProjectError();
									}
								}
								SiteKey = text3;
								if (bIsPartner)
								{
									result = true;
									break;
								}
							}
						}
						catch (SecurityExceptions.LicenceWrongVersionException ex17)
						{
							ProjectData.SetProjectError(ex17);
							SecurityExceptions.LicenceWrongVersionException ex18 = ex17;
							string text = ofrmMain.GetFormMessage("MSG_NoAccessToForm");
							if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
							{
								text = "You do not have access rights for this operation";
							}
							MessageBox.Show(text + ": Version 3+", ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							ProjectData.ClearProjectError();
							continue;
						}
						catch (SecurityExceptions.ExpiredKeyException ex19)
						{
							ProjectData.SetProjectError(ex19);
							SecurityExceptions.ExpiredKeyException ex20 = ex19;
							string text = ofrmMain.GetFormMessage("MSG_LicenseExpiredError");
							if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
							{
								text = "Licence Key has Expired";
							}
							MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							ProjectData.ClearProjectError();
							continue;
						}
						catch (Exception ex21)
						{
							ProjectData.SetProjectError(ex21);
							Exception ex22 = ex21;
							string text = ofrmMain.GetFormMessage("MSG_InvalidKeyError");
							if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
							{
								text = "The license key is invalid. Please enter a valid license key.";
							}
							MessageBox.Show(text, ofrmMain.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							ProjectData.ClearProjectError();
							continue;
						}
					}
					goto IL_0828;
				}
				break;
			}
		}
		finally
		{
			ofrmMain.Info.SQLExecuted = sQLExecuted;
		}
		return result;
	}

	public static string CryptActivationKey(string key)
	{
		if (Operators.CompareString(key, string.Empty, TextCompare: false) == 0)
		{
			return key;
		}
		return CryptoX.ConvertStringToHex(key);
	}

	public static string DecryptActivationKey(string key)
	{
		if (Operators.CompareString(key, string.Empty, TextCompare: false) == 0)
		{
			return key;
		}
		byte[] bytesOut = null;
		return CryptoX.ConvertStringFromHex(key, ref bytesOut);
	}
}
