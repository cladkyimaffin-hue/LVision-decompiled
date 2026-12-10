using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Proxy;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.UI;

namespace LVMain;

public class CActions
{
	private class CNodes
	{
		public string Name;

		public LVRadTreeNode node;
	}

	public static void FillActions(ILVisionForm frm, RadTreeView tv)
	{
		List<LVRadTreeNode> list = new List<LVRadTreeNode>();
		WsUsers wsUsers = new WsUsers();
		DataSet dataSet = wsUsers.OpenActions(frm);
		if (dataSet == null || dataSet.Tables.Count == 0)
		{
			return;
		}
		dataSet.Tables[0].Columns.Add("Enabled", typeof(bool));
		dataSet.Tables[0].Columns.Add("AllowMultiple", typeof(bool));
		dataSet.Tables[0].Columns.Add("ShortcutKey", typeof(Keys));
		dataSet.Tables[0].Columns.Add("Tag", typeof(string));
		checked
		{
			CNodes[] array = default;
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				LVRadTreeNode lVRadTreeNode;
				if (array == null)
				{
					lVRadTreeNode = new LVRadTreeNode();
					lVRadTreeNode.Text = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
					array = new CNodes[1];
					array[Microsoft.VisualBasic.Information.UBound(array)] = new CNodes();
					array[Microsoft.VisualBasic.Information.UBound(array)].Name = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
					array[Microsoft.VisualBasic.Information.UBound(array)].node = lVRadTreeNode;
					lVRadTreeNode.ImageKey = "Closed";
					list.Add(lVRadTreeNode);
				}
				else
				{
					lVRadTreeNode = null;
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (Operators.ConditionalCompareObjectEqual(array[i].Name, Operators.ConcatenateObject(row["GroupDescription"], ""), TextCompare: false))
						{
							lVRadTreeNode = array[i].node;
							break;
						}
					}
					if (lVRadTreeNode == null)
					{
						lVRadTreeNode = new LVRadTreeNode();
						lVRadTreeNode.Text = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
						if (row.Table.Columns.Contains("GroupMessageCode"))
						{
							lVRadTreeNode.Tag = Operators.ConcatenateObject(row["GroupMessageCode"], "");
						}
						array = (CNodes[])Utils.CopyArray(array, new CNodes[Microsoft.VisualBasic.Information.UBound(array) + 1 + 1]);
						array[Microsoft.VisualBasic.Information.UBound(array)] = new CNodes();
						array[Microsoft.VisualBasic.Information.UBound(array)].Name = Conversions.ToString(Operators.ConcatenateObject(row["GroupDescription"], ""));
						array[Microsoft.VisualBasic.Information.UBound(array)].node = lVRadTreeNode;
						lVRadTreeNode.ImageKey = "Closed";
						list.Add(lVRadTreeNode);
					}
				}
				LVRadTreeNode lVRadTreeNode2 = new LVRadTreeNode();
				lVRadTreeNode2.Text = Conversions.ToString(row["ActionDescription"]);
				lVRadTreeNode2.Tag = row;
				lVRadTreeNode.Nodes.Add(lVRadTreeNode2);
			}
			tv.Nodes.AddRange(list);
		}
	}
}
