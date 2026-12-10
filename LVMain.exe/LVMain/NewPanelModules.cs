using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class NewPanelModules : RadListControl
{
	public delegate void ModuleChangedEventHandler(object sender, EventArgsModule e);

	private LVBasicForm m_frm;

	public override string ThemeClassName
	{
		get
		{
			return "Telerik.WinControls.UI.RadListControl";
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	public event ModuleChangedEventHandler ModuleChanged;

	public NewPanelModules()
	{
		VisualItemFormatting += NewPanelModules_VisualItemFormatting;
	}

	public void Init(LVBasicForm frm)
	{
		try
		{
			m_frm = frm;
			LoadModules();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadModules()
	{
		bool flag = true;
		Items.Clear();
		WsUsers wsUsers = new WsUsers();
		DataSet dataSet = wsUsers.OpenModule(m_frm);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				if ((row.RowState != DataRowState.Deleted) & (row.RowState != DataRowState.Detached))
				{
					AddModule(row, null);
				}
			}
		}
		dataSet = null;
	}

	private RadListDataItem GetItemAtPoint(Point p)
	{
		RadElement elementAtPoint = ElementTree.GetElementAtPoint(p);
		if (elementAtPoint is RadListVisualItem)
		{
			return ((RadListVisualItem)elementAtPoint).Data;
		}
		return null;
	}

	private void AddModule(DataRow rowAction, object img)
	{
		if (!rowAction.IsNull("mod_InstalledLED") && !Operators.ConditionalCompareObjectNotEqual(rowAction["mod_InstalledLED"], 1, TextCompare: false))
		{
			string text = Conversions.ToString(rowAction["ModuleName"]);
			RadListDataItem radListDataItem = new RadListDataItem(text);
			radListDataItem.Tag = rowAction;
			radListDataItem.TextImageRelation = TextImageRelation.ImageBeforeText;
			if (img != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(img)))
			{
				radListDataItem.Image = Tools.DeserializeImage((byte[])img);
			}
			Items.Add(radListDataItem);
		}
	}

	private void ClickedItem(object sender, MouseEventArgs e)
	{
		try
		{
			if (((RadItem)sender).Tag is DataRow)
			{
				DataRow dataRow = (DataRow)((RadItem)sender).Tag;
				ModuleChanged?.Invoke(this, new EventArgsModule(Conversions.ToString(dataRow["ModuleName"]), Conversions.ToString(dataRow["mod_ShortName"]), Conversions.ToInteger(dataRow["mod_ID"])));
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

	private void NewPanelModules_VisualItemFormatting(object sender, VisualItemFormattingEventArgs args)
	{
		if (args.VisualItem.Tag == null)
		{
			args.VisualItem.Tag = RuntimeHelpers.GetObjectValue(args.VisualItem.Data.Tag);
			args.VisualItem.Click += [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
			{
				ClickedItem(RuntimeHelpers.GetObjectValue(a0), (MouseEventArgs)a1);
			};
		}
	}
}
