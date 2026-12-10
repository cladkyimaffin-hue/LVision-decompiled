using System.Data;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Users;

public class CActions
{
	private class CNodes
	{
		public string Name;

		public TreeNode node;
	}

	public static void FillActions(ILVisionForm frm, TreeView tv)
	{
		WsUsers wsUsers = new WsUsers();
		DataSet dataSet = wsUsers.OpenActions(frm);
		if (dataSet == null || dataSet.Tables.Count == 0)
		{
			return;
		}
		checked
		{
			CNodes[] array = default;
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				TreeNode treeNode;
				if (array == null)
				{
					treeNode = new TreeNode();
					treeNode.Text = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
					treeNode.ImageIndex = 1;
					treeNode.SelectedImageIndex = 0;
					array = new CNodes[1];
					array[Microsoft.VisualBasic.Information.UBound(array)] = new CNodes();
					array[Microsoft.VisualBasic.Information.UBound(array)].Name = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
					array[Microsoft.VisualBasic.Information.UBound(array)].node = treeNode;
					tv.Nodes.Add(treeNode);
				}
				else
				{
					treeNode = null;
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.ConditionalCompareObjectEqual(array[i].Name, Operators.ConcatenateObject(row["GroupDescription"], ""), TextCompare: false))
						{
							treeNode = array[i].node;
							break;
						}
					}
					if (treeNode == null)
					{
						treeNode = new TreeNode();
						treeNode.Text = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
						if (row.Table.Columns.Contains("GroupMessageCode"))
						{
							treeNode.Tag = Operators.ConcatenateObject(row["GroupMessageCode"], "");
						}
						treeNode.ImageIndex = 1;
						treeNode.SelectedImageIndex = 0;
						array = (CNodes[])Utils.CopyArray(array, new CNodes[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1]);
						array[Microsoft.VisualBasic.Information.UBound(array)] = new CNodes();
						array[Microsoft.VisualBasic.Information.UBound(array)].Name = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
						array[Microsoft.VisualBasic.Information.UBound(array)].node = treeNode;
						tv.Nodes.Add(treeNode);
					}
				}
				TreeNode treeNode2 = new TreeNode();
				treeNode2.Text = Conversions.ToString(row["ActionDescription"]);
				treeNode2.Tag = row;
				treeNode2.ImageIndex = 2;
				treeNode2.SelectedImageIndex = 2;
				treeNode.Nodes.Add(treeNode2);
			}
		}
	}
}
