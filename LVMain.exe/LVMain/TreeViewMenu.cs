using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class TreeViewMenu : TreeView
{
	private LVBasicForm m_frm;

	public TreeViewMenu()
	{
		DoubleClick += tvMain_DoubleClick;
		MouseDown += tvMain_MouseDown;
		BeforeExpand += tvMain_BeforeExpand;
		AfterCollapse += tvMain_AfterCollapse;
	}

	public void Init(LVBasicForm frm)
	{
		LVToolbar lVToolbar = new LVToolbar();
		ImageList = lVToolbar.GetImageList(frm, enmLVImage.lvFolderClose, enmLVImage.lvFolderOpen, enmLVImage.lvProductAttributes, enmLVImage.lvStockAttributes, enmLVImage.lvUser, enmLVImage.lvCategories, enmLVImage.lvDepartments, enmLVImage.lvDepositors, enmLVImage.lvCompany, enmLVImage.lvAdminTools, enmLVImage.lvStorage);
		lVToolbar = null;
		m_frm = frm;
		DefineTree();
	}

	private void DefineTree()
	{
		ImageIndex = 0;
		SelectedImageIndex = 1;
		LVTreeNode lVTreeNode = new LVTreeNode(this, "MENU_Administrator", null, null, allowMultiple: false, null, null, -1);
		lVTreeNode.ImageIndex = 9;
		lVTreeNode.SelectedImageIndex = 9;
		LVTreeNode lVTreeNode2 = new LVTreeNode(lVTreeNode, "ProductAttributes", "Mantis.LVision.ProductAttributes", "ProductAttributesComponent", allowMultiple: false, null, 0, 2, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "StockAttributes", "Mantis.LVision.ProductAttributes", "ProductAttributesComponent", allowMultiple: false, null, 1, 3, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "ReceiptAttributes", "Mantis.LVision.ProductAttributes", "ProductAttributesComponent", allowMultiple: false, null, 2, 3, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "OrderAttributes", "Mantis.LVision.ProductAttributes", "ProductAttributesComponent", allowMultiple: false, null, 3, 3, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Company", "Mantis.LVision.Depositors", "frmCompany", allowMultiple: false, null, null, -1);
		lVTreeNode2.ImageIndex = 8;
		lVTreeNode2.SelectedImageIndex = 8;
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Products", "Mantis.LVision.Product", "ProductComponent", allowMultiple: true, "Product", null, -1, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Orders", "Mantis.LVision.Order", "OrderComponent", allowMultiple: true, "Order", null, -1, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Locations", "Mantis.LVision.Storage", "LocationComponent", allowMultiple: true, "Location", null, -1, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Tasks", "Mantis.LVision.Task", "TaskComponent", allowMultiple: true, "Task", null, -1, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Categories", "Mantis.LVision.Users", "UsersComponent", allowMultiple: false, "Categories", null, 5, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Users", "Mantis.LVision.Users", "UsersComponent", allowMultiple: false, "Users", null, 4, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Departments", "Mantis.LVision.Users", "UsersComponent", allowMultiple: false, "Departments", null, 6, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Depositors", "Mantis.LVision.Depositors", "depComponent", allowMultiple: false, null, null, 7, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "StorageSystems", "Mantis.LVision.Storage", "storageComponent", allowMultiple: false, null, null, 10, 0, hasChilds: true);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "Buildings", "Mantis.LVision.Storage", "BuildingComponent", allowMultiple: false, null, null, -1, 0, hasChilds: false);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
		lVTreeNode2 = new LVTreeNode(lVTreeNode, "PackTypes", "Mantis.LVision.Product", "", allowMultiple: false, null, null, -1, 0, hasChilds: false);
		lVTreeNode2.ContextMenuActions = new int[3] { 5, 6, 7 };
	}

	public void DataChanged(string data)
	{
		try
		{
			LVTreeNode nodeChildFromCode = default;
			foreach (LVTreeNode node in Nodes)
			{
				nodeChildFromCode = GetNodeChildFromCode(node, data);
				if (nodeChildFromCode != null)
				{
					break;
				}
			}
			if (nodeChildFromCode != null)
			{
				RefreshNode(nodeChildFromCode);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, null, m_frm);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void RefreshNode(TreeNode nod)
	{
		try
		{
			if (nod != null)
			{
				LVTreeNode lVTreeNode = (LVTreeNode)nod;
				if (!((lVTreeNode.AssemblyName == null) | (lVTreeNode.TypeName == null)))
				{
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.ShowFormFromAssembly(m_frm, lVTreeNode.AssemblyName, lVTreeNode.TypeName, lVTreeNode.CurrentID, lVTreeNode, lVTreeNode.AllowMultipleWindow, RuntimeHelpers.GetObjectValue(lVTreeNode.ConstructParam), lVTreeNode.DefaultAction);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex, null, m_frm);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ControlRoutines controlRoutines = null;
		}
	}

	private void tvMain_DoubleClick(object sender, EventArgs e)
	{
		RefreshNode(SelectedNode);
	}

	private void tvMain_MouseDown(object sender, MouseEventArgs e)
	{
		ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
		LVTreeNode lVTreeNode = (LVTreeNode)SelectedNode;
		if (e.Button != MouseButtons.Right || lVTreeNode == null || !checked((e.X >= lVTreeNode.Bounds.X) & (e.Y >= lVTreeNode.Bounds.Y) & (e.X <= lVTreeNode.Bounds.X + lVTreeNode.Bounds.Width) & (e.Y <= lVTreeNode.Bounds.Y + lVTreeNode.Bounds.Height)) || lVTreeNode.ContextMenuActions == null)
		{
			return;
		}
		int[] contextMenuActions = lVTreeNode.ContextMenuActions;
		string text = default;
		for (int i = 0; i < contextMenuActions.Length; i = checked(i + 1))
		{
			enmExecuteAction enmExecuteAction2 = (enmExecuteAction)contextMenuActions[i];
			text = enmExecuteAction2 switch
			{
				enmExecuteAction.Add => m_frm.GetFormMessage("Add"), 
				enmExecuteAction.Edit => m_frm.GetFormMessage("Edit"), 
				enmExecuteAction.Delete => m_frm.GetFormMessage("Delete"), 
				enmExecuteAction.Search => m_frm.GetFormMessage("Search"), 
				enmExecuteAction.Refresh => m_frm.GetFormMessage("Refresh"), 
				_ => "", 
			};
			if (Strings.Len(text) != 0)
			{
				if (contextMenuStrip == null)
				{
					contextMenuStrip = new ContextMenuStrip();
				}
				LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(null, text, lVTreeNode.AssemblyName, lVTreeNode.TypeName, m_frm, RuntimeHelpers.GetObjectValue(lVTreeNode.Tag), RuntimeHelpers.GetObjectValue(lVTreeNode.ConstructParam));
				lVMenuStripItem.DefaultAction = enmExecuteAction2;
				lVMenuStripItem.TreeNode = lVTreeNode;
				contextMenuStrip.Items.Add(lVMenuStripItem);
			}
		}
		if (lVTreeNode.CustomMenu != null)
		{
			LVCustomMenu[] customMenu = lVTreeNode.CustomMenu;
			foreach (LVCustomMenu lVCustomMenu in customMenu)
			{
				if (lVCustomMenu.DisplayName != null)
				{
					text = lVCustomMenu.DisplayName;
				}
				if (Strings.Len(text) != 0)
				{
					if (contextMenuStrip == null)
					{
						contextMenuStrip = new ContextMenuStrip();
					}
					LVMenuStripItem lVMenuStripItem = new LVMenuStripItem(null, text, lVTreeNode.AssemblyName, lVTreeNode.TypeName, m_frm, RuntimeHelpers.GetObjectValue(lVTreeNode.Tag), RuntimeHelpers.GetObjectValue(lVTreeNode.ConstructParam));
					lVMenuStripItem.DefaultAction = lVCustomMenu.Action;
					lVMenuStripItem.TreeNode = lVTreeNode;
					contextMenuStrip.Items.Add(lVMenuStripItem);
				}
			}
		}
		if (contextMenuStrip != null)
		{
			contextMenuStrip.Show(this, new Point(e.X, e.Y));
			contextMenuStrip.Items.Clear();
			contextMenuStrip = null;
		}
	}

	private void tvMain_BeforeExpand(object sender, TreeViewCancelEventArgs e)
	{
		if (e.Node.Nodes.Count == 1 && Operators.CompareString(e.Node.Nodes[0].Text, "@@DUMMY@@", TextCompare: false) == 0)
		{
			RefreshNode(e.Node);
		}
	}

	private void tvMain_AfterCollapse(object sender, TreeViewEventArgs e)
	{
		LVTreeNode lVTreeNode = (LVTreeNode)e.Node;
		if (lVTreeNode.HasChilds)
		{
			lVTreeNode.Nodes.Clear();
			LVTreeNode lVTreeNode2 = new LVTreeNode();
			lVTreeNode2.Text = "@@DUMMY@@";
			lVTreeNode.Nodes.Add(lVTreeNode2);
		}
	}

	private LVTreeNode GetNodeChildFromCode(LVTreeNode tvRoot, string code)
	{
		if (tvRoot.MessageCode != null && Operators.CompareString(tvRoot.MessageCode.ToLower(CultureInfo.InvariantCulture), code.ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			return tvRoot;
		}
		foreach (LVTreeNode node in tvRoot.Nodes)
		{
			LVTreeNode nodeChildFromCode = GetNodeChildFromCode(node, code);
			if (nodeChildFromCode != null)
			{
				return nodeChildFromCode;
			}
		}
		return null;
	}
}
