using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class TreeViewFavorites : LVTreeView
{
	public delegate void ChangedEventHandler(object sender, EventArgs e);

	private int m_UserID;

	private LVBasicForm m_frm;

	private ContextMenuStrip m_Menu;

	private DataSet m_dsUserFavoritesFolder;

	private DataSet m_dsUserFavoritesAction;

	private TreeNode m_NodeDrag;

	private const int Action_NewFolder = 0;

	private const int Action_Remove = 1;

	private const int Action_NewAction = 2;

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	internal virtual ImageList ImageList1
	{
		[CompilerGenerated]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ImageList1 = value;
		}
	}

	public event ChangedEventHandler Changed;

	public void Init(LVBasicForm frm, int userID = -1)
	{
		try
		{
			m_frm = frm;
			if (userID == -1)
			{
				m_UserID = m_frm.UserID;
			}
			else
			{
				m_UserID = userID;
			}
			HideSelection = true;
			FullRowSelect = true;
			LabelEdit = true;
			AllowDrop = true;
			m_Menu = new ContextMenuStrip();
			LVMenuStripItem lVMenuStripItem = new LVMenuStripItem();
			lVMenuStripItem.Text = m_frm.GetFormMessage("NewFolder");
			lVMenuStripItem.Tag = "NewFolder";
			lVMenuStripItem.Enabled = true;
			lVMenuStripItem.Click += MenuHandler;
			m_Menu.Items.Add(lVMenuStripItem);
			lVMenuStripItem = new LVMenuStripItem();
			lVMenuStripItem.Text = m_frm.GetFormMessage("Remove");
			lVMenuStripItem.Tag = "Remove";
			lVMenuStripItem.Enabled = false;
			lVMenuStripItem.Click += MenuHandler;
			m_Menu.Items.Add(lVMenuStripItem);
			lVMenuStripItem = new LVMenuStripItem();
			lVMenuStripItem.Text = m_frm.GetFormMessage("NewAction");
			lVMenuStripItem.Tag = "NewAction";
			lVMenuStripItem.Enabled = false;
			lVMenuStripItem.Click += MenuHandler;
			m_Menu.Items.Add(lVMenuStripItem);
			ContextMenuStrip = m_Menu;
			LoadUserFavorites();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public override void Refresh()
	{
		try
		{
			LoadUserFavorites();
			base.Refresh();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void LoadUserFavorites()
	{
		Nodes.Clear();
		WsUsers wsUsers = new WsUsers();
		DataSet dataSet = wsUsers.OpenUserFavoriteAction(m_UserID, m_frm);
		DataSet dataSet2 = wsUsers.OpenUserFavoriteFolder(m_UserID, m_frm);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			dataSet.Tables[0].TableName = "V_UserFavoritesAction";
		}
		if (dataSet2 != null && dataSet2.Tables.Count > 0)
		{
			dataSet2.Tables[0].TableName = "LV_UserFavoritesFolder";
			DataRow[] array = dataSet2.Tables[0].Select("uff_ParentID IS NULL");
			foreach (DataRow dataRow in array)
			{
				TreeNode treeNode = new TreeNode();
				treeNode.Text = Conversions.ToString(dataRow["uff_Name"]);
				treeNode.Tag = dataRow;
				treeNode.ImageIndex = 1;
				treeNode.SelectedImageIndex = 0;
				Nodes.Add(treeNode);
				AddChildFolder(dataSet2, Conversions.ToInteger(dataRow["uff_ID"]), treeNode, dataSet);
				if (dataSet != null && dataSet.Tables.Count > 0)
				{
					DataRow[] array2 = dataSet.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ufa_FolderID = ", dataRow["uff_ID"])));
					foreach (DataRow dataRow2 in array2)
					{
						TreeNode treeNode2 = new TreeNode();
						treeNode2.Text = Conversions.ToString(dataRow2["ActionName"]);
						treeNode2.Tag = dataRow2;
						AddImageToNode(treeNode2, RuntimeHelpers.GetObjectValue(dataRow2["ufa_Image"]));
						treeNode.Nodes.Add(treeNode2);
					}
				}
			}
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			DataRow[] array3 = dataSet.Tables[0].Select("ufa_FolderID IS NULL");
			foreach (DataRow dataRow2 in array3)
			{
				TreeNode treeNode2 = new TreeNode();
				treeNode2.Text = Conversions.ToString(dataRow2["ActionName"]);
				treeNode2.Tag = dataRow2;
				AddImageToNode(treeNode2, RuntimeHelpers.GetObjectValue(dataRow2["ufa_Image"]));
				Nodes.Add(treeNode2);
			}
		}
		dataSet2 = null;
		dataSet = null;
	}

	private void AddChildFolder(DataSet dsFolder, int FolderID, TreeNode parentNode, DataSet dsAction)
	{
		DataRow[] array = dsFolder.Tables[0].Select("uff_ParentID = " + Conversions.ToString(FolderID));
		if (array.Length == 0)
		{
			return;
		}
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			if (!Operators.ConditionalCompareObjectEqual(dataRow["uff_ParentID"], FolderID, TextCompare: false))
			{
				continue;
			}
			TreeNode treeNode = new TreeNode();
			treeNode.Text = Conversions.ToString(dataRow["uff_Name"]);
			treeNode.Tag = dataRow;
			treeNode.ImageIndex = 1;
			treeNode.SelectedImageIndex = 0;
			parentNode.Nodes.Add(treeNode);
			AddChildFolder(dsFolder, Conversions.ToInteger(dataRow["uff_ID"]), treeNode, dsAction);
			if (dsAction != null && dsAction.Tables.Count > 0)
			{
				DataRow[] array3 = dsAction.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("ufa_FolderID = ", dataRow["uff_ID"])));
				foreach (DataRow dataRow2 in array3)
				{
					TreeNode treeNode2 = new TreeNode();
					treeNode2.Text = Conversions.ToString(dataRow2["ActionName"]);
					treeNode2.Tag = dataRow2;
					AddImageToNode(treeNode2, RuntimeHelpers.GetObjectValue(dataRow2["ufa_Image"]));
					treeNode.Nodes.Add(treeNode2);
				}
			}
		}
	}

	private void MenuHandler(object sender, EventArgs e)
	{
		try
		{
			if (!(sender is LVMenuStripItem))
			{
				return;
			}
			LVMenuStripItem lVMenuStripItem = (LVMenuStripItem)sender;
			TreeNode treeNode = SelectedNode;
			if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "NewFolder", TextCompare: false) == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				frmFolder frmFolder2 = (frmFolder)controlRoutines.CreateFormFromAssembly(m_frm, "Mantis.LVision.Users", "frmFolder", 0, AllowMultiple: false, null, modal: true);
				controlRoutines.ShowForm(frmFolder2, modal: true);
				if (Operators.CompareString(frmFolder2.FolderName, string.Empty, TextCompare: false) != 0)
				{
					AddFolder(frmFolder2.FolderName, frmFolder2.FolderDescription, m_UserID, treeNode);
				}
			}
			else if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "NewAction", TextCompare: false) == 0)
			{
				ControlRoutines controlRoutines = new ControlRoutines();
				frmAction frmAction2 = (frmAction)controlRoutines.CreateFormFromAssembly(m_frm, "Mantis.LVision.Users", "frmAction");
				frmAction2.Closed += Action_Closed;
				frmAction2.TagExtra = treeNode;
				controlRoutines.ShowForm(frmAction2);
			}
			else if (Operators.CompareString(Conversions.ToString(lVMenuStripItem.Tag), "Remove", TextCompare: false) == 0)
			{
				RemoveItem();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void Action_Closed(object sender, EventArgs e)
	{
		try
		{
			frmAction frmAction2 = (frmAction)sender;
			if (frmAction2.Datarow != null)
			{
				AddAction(frmAction2.Datarow, frmAction2.ActionImage, (TreeNode)frmAction2.TagExtra);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	protected override void OnBeforeSelect(TreeViewCancelEventArgs e)
	{
		base.OnBeforeSelect(e);
	}

	protected override void OnAfterSelect(TreeViewEventArgs e)
	{
		base.OnAfterSelect(e);
	}

	private void TreeViewFavorites_BeforeSelect(object sender, TreeViewCancelEventArgs e)
	{
		EnableMenu();
	}

	private void TreeViewFavorites_AfterSelect(object sender, TreeViewEventArgs e)
	{
		EnableMenu();
	}

	private void EnableMenu()
	{
		if (SelectedNode == null)
		{
			m_Menu.Items[1].Enabled = false;
			m_Menu.Items[0].Enabled = true;
			m_Menu.Items[2].Enabled = true;
		}
		else
		{
			m_Menu.Items[1].Enabled = true;
			m_Menu.Items[0].Enabled = true;
			m_Menu.Items[2].Enabled = false;
			if (SelectedNode.Tag is DataRow && Operators.CompareString(((DataRow)SelectedNode.Tag).Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
			{
				m_Menu.Items[2].Enabled = true;
			}
		}
		ContextMenuStrip = m_Menu;
	}

	private void AddFolder(string strFolder, string strDescription, int userID, TreeNode selNode)
	{
		if (m_dsUserFavoritesFolder == null)
		{
			WsSchemas wsSchemas = new WsSchemas();
			m_dsUserFavoritesFolder = wsSchemas.Open(m_frm, "LV_UserFavoritesFolder");
			wsSchemas = null;
		}
		DataRow dataRow = default;
		if (selNode != null && selNode.Tag is DataRow)
		{
			dataRow = (DataRow)selNode.Tag;
			if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
			{
				dataRow = null;
			}
		}
		DataSet dataSet = m_dsUserFavoritesFolder.Clone();
		DataRow dataRow2 = dataSet.Tables[0].NewRow();
		dataRow2["uff_ID"] = -1;
		dataRow2["uff_UserID"] = userID;
		if (dataRow != null && !dataRow.IsNull("uff_ID"))
		{
			dataRow2["uff_ParentID"] = RuntimeHelpers.GetObjectValue(dataRow["uff_ID"]);
		}
		else
		{
			dataRow2["uff_ParentID"] = DBNull.Value;
		}
		dataRow2["uff_Name"] = strFolder;
		dataRow2["uff_Description"] = strDescription;
		dataRow2["uff_DomainID"] = m_frm.DomainID;
		dataSet.Tables[0].Rows.Add(dataRow2);
		WsUsers wsUsers = new WsUsers();
		if (wsUsers.UpdateUserFavoriteFolder(dataSet, m_frm) > 0)
		{
			TreeNode treeNode = new TreeNode();
			dataSet.Tables[0].AcceptChanges();
			treeNode.Tag = dataSet.Tables[0].Rows[0];
			treeNode.Text = Conversions.ToString(dataRow2["uff_Name"]);
			treeNode.ImageIndex = 1;
			treeNode.SelectedImageIndex = 0;
			if (selNode != null)
			{
				selNode.Nodes.Add(treeNode);
			}
			else
			{
				Nodes.Add(treeNode);
			}
		}
		wsUsers = null;
	}

	private void AddAction(DataRow row, byte[] actionImage, TreeNode selnode)
	{
		if (m_dsUserFavoritesAction == null)
		{
			WsSchemas wsSchemas = new WsSchemas();
			m_dsUserFavoritesAction = wsSchemas.Open(m_frm, "V_UserFavoritesAction");
			wsSchemas = null;
		}
		DataSet dataSet = m_dsUserFavoritesAction.Clone();
		DataRow dataRow = dataSet.Tables[0].NewRow();
		dataRow["ufa_ID"] = -1;
		dataRow["ufa_ActionID"] = RuntimeHelpers.GetObjectValue(row["act_ID"]);
		dataRow["ufa_UserID"] = m_UserID;
		dataRow["ufa_FolderID"] = DBNull.Value;
		if (actionImage == null)
		{
			dataRow["ufa_Image"] = DBNull.Value;
		}
		else
		{
			dataRow["ufa_Image"] = actionImage;
		}
		dataRow["act_AssemblyName"] = RuntimeHelpers.GetObjectValue(row["act_AssemblyName"]);
		dataRow["act_ClassName"] = RuntimeHelpers.GetObjectValue(row["act_ClassName"]);
		dataRow["act_FormID"] = RuntimeHelpers.GetObjectValue(row["act_FormID"]);
		dataRow["act_Parameter"] = RuntimeHelpers.GetObjectValue(row["act_Parameter"]);
		dataRow["ActionName"] = RuntimeHelpers.GetObjectValue(row["ActionDescription"]);
		dataRow["GroupName"] = RuntimeHelpers.GetObjectValue(row["GroupDescription"]);
		TreeNode treeNode = default;
		if (selnode != null && selnode.Tag is DataRow && Operators.CompareString(((DataRow)selnode.Tag).Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			treeNode = selnode;
			dataRow["ufa_FolderID"] = RuntimeHelpers.GetObjectValue(((DataRow)selnode.Tag)["uff_ID"]);
		}
		dataRow["ufa_DomainID"] = m_frm.DomainID;
		dataSet.Tables[0].Rows.Add(dataRow);
		WsUsers wsUsers = new WsUsers();
		if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0)
		{
			TreeNode treeNode2 = new TreeNode();
			dataSet.Tables[0].AcceptChanges();
			treeNode2.Tag = dataSet.Tables[0].Rows[0];
			treeNode2.Text = Conversions.ToString(row["ActionDescription"]);
			AddImageToNode(treeNode2, RuntimeHelpers.GetObjectValue(dataSet.Tables[0].Rows[0]["ufa_Image"]));
			if (treeNode != null)
			{
				treeNode.Nodes.Add(treeNode2);
				treeNode.ExpandAll();
			}
			else
			{
				Nodes.Add(treeNode2);
			}
			Changed?.Invoke(this, new EventArgs());
		}
	}

	private void RemoveItem()
	{
		if (SelectedNode == null || !(SelectedNode.Tag is DataRow))
		{
			return;
		}
		DataRow dataRow = (DataRow)SelectedNode.Tag;
		if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			DataSet dataSet = new DataSet();
			dataSet.Merge(new DataRow[1] { dataRow });
			dataSet.Tables[0].Rows[0].Delete();
			DeleteChild(dataSet, SelectedNode);
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.UpdateUserFavoriteFolder(dataSet, m_frm) > 0)
			{
				SelectedNode.Remove();
			}
		}
		else if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
		{
			DataSet dataSet = new DataSet();
			dataSet.Merge(new DataRow[1] { dataRow });
			dataSet.Tables[0].Rows[0].Delete();
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0)
			{
				SelectedNode.Remove();
			}
		}
	}

	private void DeleteChild(DataSet ds, TreeNode node)
	{
		foreach (TreeNode node2 in node.Nodes)
		{
			if (node2.Tag is DataRow)
			{
				DataRow dataRow = (DataRow)node2.Tag;
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					ds.Merge(new DataRow[1] { dataRow });
					ds.Tables[0].Rows.Find(RuntimeHelpers.GetObjectValue(dataRow["uff_ID"])).Delete();
					DeleteChild(ds, node2);
				}
			}
		}
	}

	private void TreeViewFavorites_MouseDown(object sender, MouseEventArgs e)
	{
		if (GetNodeAt(e.X, e.Y) == null)
		{
			SelectedNode = null;
		}
	}

	private void TreeViewFavorites_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
	{
		try
		{
			if (!(e.Node.Tag is DataRow))
			{
				return;
			}
			if (Operators.CompareString(((DataRow)e.Node.Tag).Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
			{
				e.CancelEdit = true;
				return;
			}
			DataRow dataRow = (DataRow)e.Node.Tag;
			DataSet dataSet = new DataSet();
			dataRow["uff_Name"] = e.Label;
			dataSet.Merge(new DataRow[1] { dataRow });
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.UpdateUserFavoriteFolder(dataSet, m_frm) <= 0)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void TreeViewFavorites_BeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
	{
		if (e.Node.Tag is DataRow && Operators.CompareString(((DataRow)e.Node.Tag).Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0)
		{
			e.CancelEdit = true;
		}
	}

	private void TreeViewFavorites_DragOver(object sender, DragEventArgs e)
	{
		try
		{
			object objectValue;
			if (m_NodeDrag == null)
			{
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("NewRowAction", autoConvert: true));
				SelectedNode = GetNodeAt(PointToClient(new Point(e.X, e.Y)));
				if (objectValue is frmAction)
				{
					frmAction frmAction2 = (frmAction)objectValue;
					if (!(frmAction2.Datarow is DataRow))
					{
						return;
					}
					if (SelectedNode != null && SelectedNode.Tag is DataRow)
					{
						if (Operators.CompareString(((DataRow)SelectedNode.Tag).Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
						{
							e.Effect = DragDropEffects.All;
						}
					}
					else if (SelectedNode == null)
					{
						e.Effect = DragDropEffects.All;
					}
				}
				else if (objectValue is string)
				{
					e.Effect = DragDropEffects.All;
				}
				return;
			}
			objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("RowAction", autoConvert: true));
			if (!(objectValue is DataRow))
			{
				return;
			}
			DataRow dataRow = (DataRow)objectValue;
			e.Effect = DragDropEffects.All;
			SelectedNode = GetNodeAt(PointToClient(new Point(e.X, e.Y)));
			if (SelectedNode == null)
			{
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					if (dataRow.IsNull("uff_ParentID"))
					{
						e.Effect = DragDropEffects.None;
					}
				}
				else if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && dataRow.IsNull("ufa_FolderID"))
				{
					e.Effect = DragDropEffects.None;
				}
			}
			else if (SelectedNode.Tag is DataRow)
			{
				DataRow dataRow2 = (DataRow)SelectedNode.Tag;
				if ((Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & (Operators.CompareString(dataRow2.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0))
				{
					e.Effect = DragDropEffects.None;
				}
				else if ((Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & (Operators.CompareString(dataRow2.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) != 0))
				{
					e.Effect = DragDropEffects.None;
				}
				else if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && IsChildNode(m_NodeDrag, SelectedNode))
				{
					e.Effect = DragDropEffects.None;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void TreeViewFavorites_DragDrop(object sender, DragEventArgs e)
	{
		try
		{
			object objectValue;
			if (m_NodeDrag == null)
			{
				objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("NewRowAction", autoConvert: true));
				if (objectValue is frmAction)
				{
					frmAction frmAction2 = (frmAction)objectValue;
					AddAction(frmAction2.Datarow, frmAction2.ActionImage, SelectedNode);
				}
				else if (objectValue is string)
				{
					AddFolder(Conversions.ToString(objectValue), "", m_UserID, SelectedNode);
				}
				return;
			}
			objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData("RowAction", autoConvert: true));
			if (!(objectValue is DataRow))
			{
				return;
			}
			DataRow dataRow = (DataRow)objectValue;
			if (SelectedNode == null)
			{
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					dataRow["ufa_FolderID"] = DBNull.Value;
					DataSet dataSet = new DataSet();
					dataSet.Merge(new DataRow[1] { dataRow });
					WsUsers wsUsers = new WsUsers();
					if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0 && m_NodeDrag != null)
					{
						m_NodeDrag.Remove();
						Nodes.Add(m_NodeDrag);
						m_NodeDrag = null;
					}
				}
				else if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					dataRow["uff_ParentID"] = DBNull.Value;
					DataSet dataSet = new DataSet();
					dataSet.Merge(new DataRow[1] { dataRow });
					WsUsers wsUsers = new WsUsers();
					if (wsUsers.UpdateUserFavoriteFolder(dataSet, m_frm) > 0 && m_NodeDrag != null)
					{
						m_NodeDrag.Remove();
						Nodes.Add(m_NodeDrag);
						m_NodeDrag = null;
					}
				}
			}
			else
			{
				if (!(SelectedNode.Tag is DataRow))
				{
					return;
				}
				DataRow dataRow2 = (DataRow)SelectedNode.Tag;
				if ((Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & (Operators.CompareString(dataRow2.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0))
				{
					dataRow["ufa_FolderID"] = RuntimeHelpers.GetObjectValue(dataRow2["uff_ID"]);
					DataSet dataSet = new DataSet();
					dataSet.Merge(new DataRow[1] { dataRow });
					WsUsers wsUsers = new WsUsers();
					if (wsUsers.UpdateUserFavoriteAction(dataSet, m_frm) > 0 && m_NodeDrag != null)
					{
						m_NodeDrag.Remove();
						SelectedNode.Nodes.Add(m_NodeDrag);
						SelectedNode.ExpandAll();
						m_NodeDrag = null;
					}
				}
				else if ((Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0) & (Operators.CompareString(dataRow2.Table.TableName.ToLower(CultureInfo.InvariantCulture), "LV_UserFavoritesFolder".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0))
				{
					dataRow["uff_ParentID"] = RuntimeHelpers.GetObjectValue(dataRow2["uff_ID"]);
					DataSet dataSet = new DataSet();
					dataSet.Merge(new DataRow[1] { dataRow });
					WsUsers wsUsers = new WsUsers();
					if (wsUsers.UpdateUserFavoriteFolder(dataSet, m_frm) > 0 && m_NodeDrag != null)
					{
						m_NodeDrag.Remove();
						SelectedNode.Nodes.Add(m_NodeDrag);
						SelectedNode.ExpandAll();
						m_NodeDrag = null;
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
		finally
		{
			m_NodeDrag = null;
		}
	}

	private void TreeViewFavorites_ItemDrag(object sender, ItemDragEventArgs e)
	{
		if (e.Item is TreeNode)
		{
			TreeNode treeNode = (TreeNode)e.Item;
			if (treeNode.Tag is DataRow)
			{
				m_NodeDrag = treeNode;
				DataObject data = new DataObject("RowAction", RuntimeHelpers.GetObjectValue(treeNode.Tag));
				DoDragDrop(data, DragDropEffects.All);
				m_NodeDrag = null;
			}
		}
	}

	private bool IsChildNode(TreeNode parentnode, TreeNode childnode)
	{
		if (parentnode == null)
		{
			return false;
		}
		if (parentnode == childnode)
		{
			return true;
		}
		foreach (TreeNode node in parentnode.Nodes)
		{
			if (IsChildNode(node, childnode))
			{
				return true;
			}
		}
		return false;
	}

	private void TreeViewFavorites_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (m_frm.UserID == m_UserID && SelectedNode != null && SelectedNode.Tag is DataRow)
			{
				DataRow dataRow = (DataRow)SelectedNode.Tag;
				if (Operators.CompareString(dataRow.Table.TableName.ToLower(CultureInfo.InvariantCulture), "V_UserFavoritesAction".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0 && (!dataRow.IsNull("act_AssemblyName") & !dataRow.IsNull("act_ClassName")))
				{
					object obj = (dataRow.IsNull("act_Parameter") ? null : RuntimeHelpers.GetObjectValue(dataRow["act_Parameter"]));
					ControlRoutines controlRoutines = new ControlRoutines();
					controlRoutines.ShowFormFromAssembly(m_frm, Conversions.ToString(dataRow["act_AssemblyName"]), Conversions.ToString(dataRow["act_ClassName"]), 0, null, AllowMultiple: true, RuntimeHelpers.GetObjectValue(obj));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void AddImageToNode(TreeNode node, object imagevalue)
	{
		checked
		{
			try
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(imagevalue)))
				{
					ImageList.Images.Add(CImage.DeserializeImage((byte[])imagevalue));
					node.SelectedImageIndex = ImageList.Images.Count - 1;
					node.ImageIndex = ImageList.Images.Count - 1;
				}
				else
				{
					node.ImageIndex = 2;
					node.SelectedImageIndex = 2;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				node.ImageIndex = 2;
				node.SelectedImageIndex = 2;
				ProjectData.ClearProjectError();
			}
		}
	}

	public TreeViewFavorites()
	{
		BeforeSelect += TreeViewFavorites_BeforeSelect;
		AfterSelect += TreeViewFavorites_AfterSelect;
		MouseDown += TreeViewFavorites_MouseDown;
		AfterLabelEdit += TreeViewFavorites_AfterLabelEdit;
		BeforeLabelEdit += TreeViewFavorites_BeforeLabelEdit;
		DragOver += TreeViewFavorites_DragOver;
		DragDrop += TreeViewFavorites_DragDrop;
		ItemDrag += TreeViewFavorites_ItemDrag;
		DoubleClick += TreeViewFavorites_DoubleClick;
		m_NodeDrag = null;
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Resources.ResourceManager resourceManager = new System.Resources.ResourceManager(typeof(Mantis.LVision.Users.TreeViewFavorites));
		this._ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this._ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this._ImageList1.ImageSize = new System.Drawing.Size(16, 16);
		this._ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resourceManager.GetObject("ImageList1.ImageStream");
		this._ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		base.ImageIndex = 0;
		base.ImageList = this._ImageList1;
		base.SelectedImageIndex = 0;
	}
}
