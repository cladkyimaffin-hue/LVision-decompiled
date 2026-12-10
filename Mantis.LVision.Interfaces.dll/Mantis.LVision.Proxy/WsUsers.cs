using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Proxy;

public class WsUsers
{
	public int UpdateUserDashboard(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		return users.UpdateUserDashboard(ref ds, frm);
	}

	public DataSet OpenDashboard(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		return users.OpenDashboard(frm);
	}

	public DataSet OpenUserDashboard(ILVisionForm frm, int userid)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		return users.OpenUserDashboard(frm, userid);
	}

	public void InitializeUserRights(ILVisionForm frm, bool ALLDepositorLed, bool ALLLSLed)
	{
		frm.DepositorAccess = null;
		frm.LogisticSiteAccess = null;
		if (ALLDepositorLed && ALLLSLed)
		{
			return;
		}
		WsParameters wsParameters = new WsParameters();
		DataSet dataSet = wsParameters.OpenSystemParameters(frm);
		checked
		{
			DataSet dataSet2;
			int num;
			if (Conversions.ToInteger(dataSet.Tables[0].Rows[0]["sys_UseDepositorAccessLED"]) == 1 && !ALLDepositorLed)
			{
				dataSet2 = OpenUserDepositorTable(frm.UserID, frm);
				if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
				{
					num = 0;
					foreach (DataRow row in dataSet2.Tables[0].Rows)
					{
						if (!row.IsNull("usd_DepositorID"))
						{
							ILVisionForm iLVisionForm;
							(iLVisionForm = frm).DepositorAccess = (int[])Utils.CopyArray(iLVisionForm.DepositorAccess, new int[num + 1]);
							frm.DepositorAccess[num] = Conversions.ToInteger(row["usd_DepositorID"]);
							num++;
						}
					}
				}
			}
			if (Conversions.ToInteger(dataSet.Tables[0].Rows[0]["sys_UseLSAccessLED"]) != 1 || ALLLSLed)
			{
				return;
			}
			dataSet2 = UserLogisticSiteAccessTable(frm.UserID, frm);
			if (dataSet2 == null || dataSet2.Tables.Count <= 0 || dataSet2.Tables[0].Rows.Count <= 0)
			{
				return;
			}
			num = 0;
			foreach (DataRow row2 in dataSet2.Tables[0].Rows)
			{
				if (!row2.IsNull("lua_LogisticSiteID"))
				{
					ILVisionForm iLVisionForm;
					(iLVisionForm = frm).LogisticSiteAccess = (int[])Utils.CopyArray(iLVisionForm.LogisticSiteAccess, new int[num + 1]);
					frm.LogisticSiteAccess[num] = Conversions.ToInteger(row2["lua_LogisticSiteID"]);
					num++;
				}
			}
		}
	}

	public bool ChangeUserPassword(string UserName, string OldPassword, string NewPassword, ILVisionForm args)
	{
		object oArgs = null;
		bool flag = default;
		return ((IUsers)modDebug.ExecuteDebug(args, modDebug.enmExecDLL.USERS, ref oArgs))?.ChangeUserPassword(UserName, OldPassword, NewPassword, args) ?? flag;
	}

	public DataSet GetVoiceUserInfo(string UserName, string Password, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetVoiceUserInfo(UserName, Password, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetVoiceUserLoginInfo(string UserName, string Password, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetVoiceUserLoginInfo(UserName, Password, frm);
		}
		DataSet result = default;
		return result;
	}

	public int GetLogonType(string UserName, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.GetLogonType(UserName, frm) ?? num;
	}

	public DataSet GetUserInfo(string UserName, string Password, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUserInfo(UserName, Password, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUserLoginInfo(string UserName, string Password, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUserLoginInfo(UserName, Password, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUser(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchUser(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUsers(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchUsers(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchUsers(ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchUsers(frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet ViewUsers(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.ViewUsers(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUserByID(long ID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUserByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUsersLike(string strLike, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUsersLike(strLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetDepartments(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetDepartments(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetPersons(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetPersons(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetPersons(string strLike, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetPersons(strLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetEmployees(string strLike, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetEmployees(strLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetEmployees(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetEmployees(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetDepartmentFromId(ILVisionForm frm, long id)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetDepartmentFromId(id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenDepartmentByCode(string code, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenDepartmentByCode(code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserByLogIn(string LogIn, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserByLogIn(LogIn, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByPersonCode(string PersonCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByPersonCode(PersonCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateDepartments(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateDepartments(ref ds, frm) ?? num;
	}

	public int UpdateUsers(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUsers(ref ds, frm) ?? num;
	}

	public DataSet getUserCategories(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.getUserCategories(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet FormRightsByCategories(string strCategoryIDs, string strSecurityCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.FormRightsByCategories(strCategoryIDs, strSecurityCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet FieldRightsByCategories(string strCategoryIDs, int FormId, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.FieldRightsByCategories(strCategoryIDs, FormId, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserDepositorTable(int userID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserDepositorTable(userID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserDepositors(int UserId, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserDepositors(UserId, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet UserLogisticSiteAccess(int userID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.UserLogisticSiteAccess(userID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet UserLogisticSiteAccessTable(int userID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.UserLogisticSiteAccessTable(userID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserLogisticSiteAccess(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserLogisticSiteAccess(ds, frm) ?? num;
	}

	public DataSet SearchPerson(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchPerson(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchEmployee(dsCriteria, Identity, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet SearchEmployee(DataSet dsCriteria, string Identity, ILVisionForm frm, string ExtraFields, string ExtraFrom, string ExtraWhere)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.SearchEmployee(dsCriteria, Identity, frm, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenPersonByID(int PersonID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenPersonByID(PersonID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByID(int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByID(EmployeeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByDepartmentID(int departmentID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByDepartmentID(departmentID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSkills(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenSkills(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCrafts(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenCrafts(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSkillTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenSkillTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCraftTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenCraftTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSkillsByEmployee(int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenSkillsByEmployee(EmployeeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateEmployee(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateEmployee(ref ds, frm) ?? num;
	}

	public int UpdateSkillsByEmployee(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateSkillsByEmployee(ref ds, frm) ?? num;
	}

	public int UpdatePerson(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdatePerson(ref ds, frm) ?? num;
	}

	public int UpdateUserDepositors(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserDepositors(ref ds, frm) ?? num;
	}

	public int UpdateSkills(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateSkills(ref ds, frm) ?? num;
	}

	public int UpdateCrafts(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateCrafts(ref ds, frm) ?? num;
	}

	public DataSet UserCategoriesByUserID(int UserID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.UserCategoriesByUserID(UserID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserCategories(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserCategories(ref ds, frm) ?? num;
	}

	public int UpdateUserRoles(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserRoles(ref ds, frm) ?? num;
	}

	public DataSet GetRoleByUserID(int UserID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetRoleByUserID(UserID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserType(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserType(frm);
		}
		DataSet result = default;
		return result;
	}

	public bool GetUserRights(int UserID, bool bSelect, bool bInsert, bool bUpdate, bool bDelete, bool bPrint, bool bExport, string SecurityCode, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.GetUserRights(UserID, bSelect, bInsert, bUpdate, bDelete, bPrint, bExport, SecurityCode, frm) ?? flag;
	}

	public DataSet GetUserCategoryFieldRights(int CategoryID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUserCategoryFieldRights(CategoryID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenAccessRights(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenAccessRights(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFormsBySecurityCode(string SecurityCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenFormsBySecurityCode(SecurityCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenForms(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenForms(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFormsOrderByDescription(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenFormsOrderByDescription(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFormGroups(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenFormGroups(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFields(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenFields(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenFormsByGroup(string GroupMessageCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenFormsByGroup(GroupMessageCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserCategoryFormRightsByGroup(int CategoryID, string GroupMessageCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserCategoryFormRightsByGroup(CategoryID, GroupMessageCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.StartSession(hostName, IPAddress, hostTypeCode, ref HostID, frm) ?? num;
	}

	public int StartSession(string hostName, string IPAddress, string hostTypeCode, ref int HostID, ILVisionForm frm, int clarkID)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.StartSession(hostName, IPAddress, hostTypeCode, ref HostID, frm, clarkID) ?? num;
	}

	public int EndSession(int sessionID, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.EndSession(sessionID, frm) ?? num;
	}

	public DataSet OpenUserListFormat(ILVisionForm frm, int userID, int formID, string formCode)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserListFormat(frm, userID, formID, formCode);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUserListFormat(ILVisionForm frm, int userID, int formID, string formCode)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserListFormat(frm, userID, formID, formCode);
		}
		DataSet result = default;
		return result;
	}

	public DataSet GetUserListFormat(ILVisionForm frm, int userID)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserListFormat(frm, userID);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserListFormat(ILVisionForm frm, ref DataSet dsUserListFormat)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserListFormat(frm, ref dsUserListFormat) ?? num;
	}

	public int RemoveUserListFormat(ILVisionForm frm, int userID, int formID, string formCode)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.RemoveUserListFormat(frm, userID, formID, formCode) ?? num;
	}

	public DataSet OpenUserQueryBySecurityCode(int UserID, string SecurityCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserQueryBySecurityCode(UserID, SecurityCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserQuery(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserQuery(ref ds, frm) ?? num;
	}

	public int GetFormIDFromSecurityCode(string securityCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.GetFormIDFromSecurityCode(securityCode, frm) ?? num;
	}

	public DataSet GetUserQueryNames(int UserID, string SecurityCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetUserQueryNames(UserID, SecurityCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserQueryByID(int UserID, int id, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserQueryByID(UserID, id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserFavorite(int UserID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserFavorite(UserID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserFavorite(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserFavorite(ds, frm) ?? num;
	}

	public int RenameUserFavorite(int id, string linkname, string description, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.RenameUserFavorite(id, linkname, description, frm) ?? num;
	}

	public int RemoveUserFavorite(int id, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.RemoveUserFavorite(id, frm) ?? num;
	}

	public DataSet OpenActions(ILVisionForm frm)
	{
		object oArgs = null;
		IActions actions = (IActions)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.ACTIONS, ref oArgs);
		if (actions != null)
		{
			return actions.OpenActions(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateActions(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IActions)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateActions(ds, frm) ?? num;
	}

	public DataSet OpenUserFavoriteAction(int UserID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserFavoriteAction(UserID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenUserFavoriteFolder(int UserID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenUserFavoriteFolder(UserID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateUserFavoriteAction(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserFavoriteAction(ds, frm) ?? num;
	}

	public int UpdateUserFavoriteFolder(DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserFavoriteFolder(ds, frm) ?? num;
	}

	public DataSet OpenModule(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenModule(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByLS(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByLS(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenSkillsByType(string Type, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenSkillsByType(Type, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeGroup(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeGroup(frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateEmployeeGroup(ref DataSet dsEmployeeGroup, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateEmployeeGroup(ref dsEmployeeGroup, frm) ?? num;
	}

	public DataSet OpenEmployeeGroupByID(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByID(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeesByGroup(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeesByGroup(ID, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateEmployeesByGroup(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateEmployeesByGroup(ref ds, frm) ?? num;
	}

	public bool OpenEmployeeGroupDatasets(int GroupID, ref DataSet EmployeeGroupDs, ref DataSet EmployeesByGroupDs, ref DataSet OperationsByGroupDs, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.OpenEmployeeGroupDatasets(GroupID, ref EmployeeGroupDs, ref EmployeesByGroupDs, ref OperationsByGroupDs, frm) ?? flag;
	}

	public int UpdateEmployeeGroupDatasets(ref DataSet EmployeeGroupDs, ref DataSet EmployeesByGroupDs, ref DataSet OperationsByGroupDs, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateEmployeeGroupDatasets(ref EmployeeGroupDs, ref EmployeesByGroupDs, ref OperationsByGroupDs, frm) ?? num;
	}

	public DataSet OpenEmployeeGroupByLS(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeGroupByLS(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeGroupByEmpID(int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeGroupByEmpID(EmployeeID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByOperation(string[] OperationCodes, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByOperation(OperationCodes, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenEmployeeByOperation(string[] OperationCodes, int ActiveLED, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenEmployeeByOperation(OperationCodes, ActiveLED, frm);
		}
		DataSet result = default;
		return result;
	}

	public string[] GetEmployeeRights(int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.GetEmployeeRights(EmployeeID, frm);
		}
		string[] result = default;
		return result;
	}

	public bool CheckEmployeeRights(string OperationCode, int EmployeeID, ILVisionForm frm)
	{
		object oArgs = null;
		bool flag = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.CheckEmployeeRights(OperationCode, EmployeeID, frm) ?? flag;
	}

	public int GetClarkID(string HostName, ref string ClarkCode, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.GetClarkID(HostName, ref ClarkCode, frm) ?? num;
	}

	public DataSet OpenHostName(int SessionID, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenHostName(SessionID, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenHostTypes(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenHostTypes(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenHosts(ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenHosts(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenHostsByType(string TypeCode, ILVisionForm frm)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenHostsByType(TypeCode, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateHosts(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateHosts(frm, ref ds) ?? num;
	}

	public void OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm frm)
	{
		object oArgs = null;
		((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.OpenUserCategoriesDatasets(id, ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, frm);
	}

	public void OpenUserCategoriesDatasets(int id, ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm frm)
	{
		object oArgs = null;
		((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.OpenUserCategoriesDatasets(id, ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, frm);
	}

	public int UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserCategoriesDatasets(ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, frm) ?? num;
	}

	public int UpdateUserCategoriesDatasets(ref DataSet dsUserCategories, ref DataSet dsUserRoles, ref DataSet dsFormRights, ref DataSet dsFieldRights, ref DataSet dsDashboard, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdateUserCategoriesDatasets(ref dsUserCategories, ref dsUserRoles, ref dsFormRights, ref dsFieldRights, ref dsDashboard, frm) ?? num;
	}

	public bool UserCanPressPackItemButton(ILVisionForm frm, int UserID)
	{
		object oArgs = null;
		bool flag = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UserCanPressPackItemButton(frm, UserID) ?? flag;
	}

	public void OpenPersonDatasets(ILVisionForm frm, string code, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		object oArgs = null;
		((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.OpenPersonDatasets(frm, code, ref dsPerson, ref dsTransportMean);
	}

	public void OpenPersonDatasets(ILVisionForm frm, int PersonID, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		object oArgs = null;
		((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.OpenPersonDatasets(frm, PersonID, ref dsPerson, ref dsTransportMean);
	}

	public int UpdatePersonDatasets(ILVisionForm frm, ref DataSet dsPerson, ref DataSet dsTransportMean)
	{
		object oArgs = null;
		int num = default;
		return ((IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs))?.UpdatePersonDatasets(frm, ref dsPerson, ref dsTransportMean) ?? num;
	}

	public DataSet OpenPersonTransportMean(ILVisionForm frm, int PersonID)
	{
		object oArgs = null;
		IUsers users = (IUsers)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.USERS, ref oArgs);
		if (users != null)
		{
			return users.OpenPersonTransportMean(frm, PersonID);
		}
		DataSet result = default;
		return result;
	}
}
