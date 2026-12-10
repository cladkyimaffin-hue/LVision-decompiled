using System.Globalization;
using System.Runtime.CompilerServices;
using Mantis.LVision.Win32;

namespace Mantis.LVision.Users;

public class UsersComponent : LVComponent
{
	public override bool ExecuteOption(enmExecuteAction action, LVTreeNode tvItem)
	{
		switch (action)
		{
		case enmExecuteAction.Fill:
		case enmExecuteAction.Refresh:
			return FillTreeNode(tvItem);
		case enmExecuteAction.Edit:
			ExecuteUserAction(tvItem, enmExecuteAction.Edit);
			break;
		case enmExecuteAction.Add:
			ExecuteUserAction(tvItem, enmExecuteAction.Add);
			break;
		case enmExecuteAction.Search:
			SearchRecord(tvItem);
			break;
		}
		bool result = default;
		return result;
	}

	private bool FillTreeNode(LVTreeNode tvItem)
	{
		if (tvItem.Tag == null)
		{
			return false;
		}
		switch (tvItem.Tag.ToString().ToLower(CultureInfo.InvariantCulture))
		{
		case "users":
			CUserTools.FillNodeOfUsers((LVBasicForm)MainForm, tvItem);
			break;
		case "departments":
			CUserTools.FillNodeOfDepartments((LVBasicForm)MainForm, tvItem);
			break;
		case "categories":
			CUserTools.FillNodeOfCategories((LVBasicForm)MainForm, tvItem);
			break;
		default:
			return false;
		}
		return true;
	}

	private bool ExecuteUserAction(LVTreeNode tvItem, enmExecuteAction action)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		if (tvItem.Tag == null)
		{
			return false;
		}
		switch (tvItem.Tag.ToString().ToLower(CultureInfo.InvariantCulture))
		{
		case "users":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmManageUsers", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam), action);
			break;
		case "departments":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmManageDepartments", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam), action);
			break;
		case "categories":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmManageCategories", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam), action);
			break;
		default:
			return false;
		}
		controlRoutines = null;
		return true;
	}

	private bool SearchRecord(LVTreeNode tvItem)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		if (tvItem.Tag == null)
		{
			return false;
		}
		switch (tvItem.Tag.ToString().ToLower(CultureInfo.InvariantCulture))
		{
		case "users":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmSearchUsers", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam));
			break;
		case "departments":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmSearchDepartments", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam));
			break;
		case "categories":
			controlRoutines.ShowFormFromAssembly((LVBasicForm)MainForm, "Mantis.LVision.Users", "frmSearchCategories", tvItem.CurrentID, null, tvItem.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(tvItem.ConstructParam));
			break;
		default:
			return false;
		}
		controlRoutines = null;
		return true;
	}
}
