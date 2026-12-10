using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Data;

namespace LVMain;

public class MainToolbars : IDisposable
{
	public struct ComboValues
	{
		public int ID;

		public string Value;

		public override string ToString()
		{
			return Value;
		}
	}

	private static List<string> m_LookInAssemblies;

	private bool disposedValue;

	private Image m_ImageSearch;

	private Image m_ImageAdd;

	private LVBasicForm m_frm;

	private bool m_Ribbon;

	private string m_rootPath;

	private Dictionary<string, List<LVCommandCategory>> m_CommandCategories;

	private Dictionary<string, LVCommandGroup> m_CommandGroups;

	private Dictionary<string, ICommand> m_IdentityCommands;

	private ImageResizeProvider m_ImageProvider;

	private Dictionary<string, string> m_SecurityCodes;

	[SpecialName]
	private string _0024STATIC_0024AddCommand_002420111280E5_0024SearchString;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init;

	[SpecialName]
	private string _0024STATIC_0024AddCommand_002420111280E5_0024InsertString;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init;

	public Dictionary<string, string> SecurityCodes
	{
		get
		{
			return m_SecurityCodes;
		}
		set
		{
			m_SecurityCodes = value;
		}
	}

	public ImageResizeProvider ImageProvider => m_ImageProvider;

	public Dictionary<string, List<LVCommandCategory>> CommandCategories => m_CommandCategories;

	public Dictionary<string, LVCommandGroup> CommandGroups => m_CommandGroups;

	public Dictionary<string, ICommand> IdentityCommands => m_IdentityCommands;

	static MainToolbars()
	{
		m_LookInAssemblies = new List<string>();
	}

	public MainToolbars(LVBasicForm frm, bool useRibbon)
	{
		disposedValue = false;
		m_CommandCategories = new Dictionary<string, List<LVCommandCategory>>();
		m_CommandGroups = new Dictionary<string, LVCommandGroup>();
		m_IdentityCommands = new Dictionary<string, ICommand>();
		m_SecurityCodes = new Dictionary<string, string>();
		m_ImageProvider = new ImageResizeProvider();
		m_frm = frm;
		m_Ribbon = useRibbon;
		m_rootPath = "";
		m_CommandCategories = new Dictionary<string, List<LVCommandCategory>>();
		m_CommandGroups = new Dictionary<string, LVCommandGroup>();
		m_IdentityCommands = new Dictionary<string, ICommand>();
	}

	public static void AddAssemblyFiles(string assemblyNames)
	{
		string[] array = assemblyNames.Split(';');
		foreach (string text in array)
		{
			if (text.Length > 0)
			{
				m_LookInAssemblies.Add(text);
			}
		}
	}

	public void Load()
	{
		LoadToolbars(m_LookInAssemblies);
		LoadCommands();
		foreach (List<LVCommandCategory> value in m_CommandCategories.Values)
		{
			foreach (LVCommandCategory item in value)
			{
				foreach (LVCommandGroup group in item.Groups)
				{
					foreach (LVActionGroup actionGroup in group.ActionGroups)
					{
						foreach (ICommand action in actionGroup.Actions)
						{
							if (!m_IdentityCommands.ContainsKey(action.Identity))
							{
								m_IdentityCommands.Add(action.Identity, action);
							}
						}
					}
				}
			}
		}
		foreach (LVCommandGroup value2 in m_CommandGroups.Values)
		{
			foreach (LVActionGroup actionGroup2 in value2.ActionGroups)
			{
				foreach (ICommand action2 in actionGroup2.Actions)
				{
					if (!m_IdentityCommands.ContainsKey(action2.Identity))
					{
						m_IdentityCommands.Add(action2.Identity, action2);
					}
				}
			}
		}
	}

	private void LoadToolbars(List<string> lookInAssemblies)
	{
		m_rootPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
		AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += MyReflectionOnlyResolveEventHandler;
		Assembly assembly = default;
		Assembly assembly2 = default;
		Type type2 = default;
		foreach (string lookInAssembly in lookInAssemblies)
		{
			string text = lookInAssembly;
			if (!Path.IsPathRooted(text))
			{
				text = m_rootPath + Conversions.ToString(Path.DirectorySeparatorChar) + text + ".dll";
			}
			try
			{
				if (File.Exists(text))
				{
					assembly = Assembly.ReflectionOnlyLoadFrom(text);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				assembly = null;
				ProjectData.ClearProjectError();
			}
			if ((object)assembly == null)
			{
				continue;
			}
			Type[] exportedTypes = assembly.GetExportedTypes();
			foreach (Type type in exportedTypes)
			{
				if ((object)type.GetInterface("Mantis.LVision.Win32.IActionsProvider", ignoreCase: true) != null)
				{
					if ((object)assembly2 == null)
					{
						assembly2 = Assembly.LoadFrom(text);
						type2 = assembly2.GetType(type.FullName);
					}
					if ((object)type2 != null)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(type2.GetConstructor(new Type[0]).Invoke(null));
						LoadCommandCategories(((IActionsProvider)objectValue).GetAvailableCommandCategories(m_frm));
					}
				}
			}
			assembly2 = null;
		}
		AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve -= MyReflectionOnlyResolveEventHandler;
	}

	private void LoadCommands()
	{
		try
		{
			WsUsers wsUsers = new WsUsers();
			DataSet dataSet = wsUsers.OpenActions(m_frm);
			if (dataSet != null && dataSet.Tables.Count != 0)
			{
				DataRow[] array = dataSet.Tables[0].Select();
				foreach (DataRow row in array)
				{
					AddCommand(row);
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
			WsUsers wsUsers = null;
			DataSet dataSet = null;
		}
	}

	private void AddCommand(DataRow row)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string constructParam = "";
		string text7 = "";
		string text8 = "";
		bool imgFromGroup = false;
		bool flag = true;
		bool flag2 = true;
		if (_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init, ref lockTaken);
			if (_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init.State == 0)
			{
				_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init.State = 2;
				_0024STATIC_0024AddCommand_002420111280E5_0024SearchString = m_frm.GetFormMessage("Search");
			}
			else if (_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024AddCommand_002420111280E5_0024SearchString_0024Init);
			}
		}
		if (_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken2 = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init, ref lockTaken2);
			if (_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init.State == 0)
			{
				_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init.State = 2;
				_0024STATIC_0024AddCommand_002420111280E5_0024InsertString = m_frm.GetFormMessage("Insert");
			}
			else if (_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init.State = 1;
			if (lockTaken2)
			{
				Monitor.Exit(_0024STATIC_0024AddCommand_002420111280E5_0024InsertString_0024Init);
			}
		}
		if (!row.IsNull("frm_SecurityCode"))
		{
			text = Conversions.ToString(row["frm_SecurityCode"]);
		}
		if (!row.IsNull("GroupMessageCode"))
		{
			text2 = Conversions.ToString(row["GroupMessageCode"]);
		}
		if (!row.IsNull("act_Parameter"))
		{
			constructParam = Conversions.ToString(row["act_Parameter"]);
		}
		if (!row.IsNull("act_MessageCode"))
		{
			text7 = Conversions.ToString(row["act_MessageCode"]);
		}
		if (!row.IsNull("FormDescription"))
		{
			text8 = Conversions.ToString(row["FormDescription"]);
		}
		if (!row.IsNull("act_AssemblyName"))
		{
			text3 = Conversions.ToString(row["act_AssemblyName"]);
		}
		if (!row.IsNull("act_ClassName"))
		{
			text5 = Conversions.ToString(row["act_ClassName"]);
		}
		if (!row.IsNull("act_AssemblyNameManage"))
		{
			text4 = Conversions.ToString(row["act_AssemblyNameManage"]);
		}
		if (!row.IsNull("act_ClassNameManage"))
		{
			text6 = Conversions.ToString(row["act_ClassNameManage"]);
		}
		if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text5) || string.IsNullOrEmpty(text3))
		{
			flag = false;
		}
		if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text6) || string.IsNullOrEmpty(text4))
		{
			flag2 = false;
		}
		if (string.IsNullOrEmpty(text2) || (!flag && !flag2))
		{
			return;
		}
		if (!m_CommandGroups.ContainsKey(text2))
		{
			m_CommandGroups.Add(text2, new LVCommandGroup(null, m_frm, text2));
			m_CommandGroups[text2].ActionGroups.Add(new LVActionGroup(m_CommandGroups[text2]));
		}
		if (flag)
		{
			LVFormCommand lVFormCommand = new LVFormCommand(m_CommandGroups[text2].ActionGroups[0]);
			lVFormCommand.ActionType = ActionButtonType.Button;
			lVFormCommand.AssemblyName = text3;
			lVFormCommand.ClassName = text5;
			lVFormCommand.ConstructParam = constructParam;
			lVFormCommand.IsSearchForm = true;
			lVFormCommand.Text = "";
			lVFormCommand.NameCode = text7;
			lVFormCommand.ToolTip = Conversions.ToString(Operators.ConcatenateObject(_0024STATIC_0024AddCommand_002420111280E5_0024SearchString + " - ", row["ActionDescription"]));
			if (!string.IsNullOrEmpty(text) && !m_SecurityCodes.ContainsKey(text))
			{
				m_SecurityCodes.Add(text, text2);
			}
			if (LoadImage(lVFormCommand.Identity, text7, text2, ref imgFromGroup))
			{
				lVFormCommand.Image = m_ImageProvider.GetImage(lVFormCommand.Identity, ImageSizeEnum.Small, overlaySearch: true);
			}
			if (lVFormCommand.Image != null)
			{
				lVFormCommand.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
			}
			m_CommandGroups[text2].ActionGroups[0].Actions.Add(lVFormCommand);
		}
		if (false)
		{
			LVFormCommand lVFormCommand = new LVFormCommand(m_CommandGroups[text2].ActionGroups[0]);
			lVFormCommand.ActionType = ActionButtonType.Button;
			lVFormCommand.AssemblyName = text4;
			lVFormCommand.ClassName = text6;
			lVFormCommand.ConstructParam = constructParam;
			lVFormCommand.IsSearchForm = false;
			lVFormCommand.Text = "";
			lVFormCommand.NameCode = text7;
			lVFormCommand.ToolTip = Conversions.ToString(Operators.ConcatenateObject(_0024STATIC_0024AddCommand_002420111280E5_0024InsertString + " - ", row["ActionDescription"]));
			if (!string.IsNullOrEmpty(text) && !m_SecurityCodes.ContainsKey(text))
			{
				m_SecurityCodes.Add(text, text2);
			}
			if (LoadImage(lVFormCommand.Identity, text7, text2, ref imgFromGroup))
			{
				lVFormCommand.Image = m_ImageProvider.GetImage(lVFormCommand.Identity, ImageSizeEnum.Small, overlaySearch: false, overlayInsert: true);
			}
			if (lVFormCommand.Image != null)
			{
				lVFormCommand.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
			}
			m_CommandGroups[text2].ActionGroups[0].Actions.Add(lVFormCommand);
		}
	}

	internal bool LoadImage(string identity, string form, string group, ref bool imgFromGroup)
	{
		imgFromGroup = false;
		LVToolbar lVToolbar = new LVToolbar();
		m_ImageProvider.AddImage(group, lVToolbar.GetImageFile(m_frm, group + ".ico"));
		if (!m_ImageProvider.AddImage(identity, lVToolbar.GetImageFile(m_frm, form + ".ico")))
		{
			return false;
		}
		return true;
	}

	private Assembly MyReflectionOnlyResolveEventHandler(object sender, ResolveEventArgs args)
	{
		AssemblyName assemblyName = new AssemblyName(args.Name);
		string text = m_rootPath + "\\" + assemblyName.Name + ".dll";
		if (File.Exists(text))
		{
			return Assembly.ReflectionOnlyLoadFrom(text);
		}
		return Assembly.ReflectionOnlyLoad(args.Name);
	}

	private void LoadCommandCategories(List<LVCommandCategory> list)
	{
		foreach (LVCommandCategory item in list)
		{
			if (!m_CommandCategories.ContainsKey(item.CategoryCode))
			{
				m_CommandCategories.Add(item.CategoryCode, new List<LVCommandCategory>());
			}
			m_CommandCategories[item.CategoryCode].Add(item);
		}
	}

	public ToolStripItem GenerateToolStripItem(string identity, ImageSizeEnum imageSize = ImageSizeEnum.Small)
	{
		if (Operators.CompareString(identity, "-", TextCompare: false) == 0)
		{
			return new ToolStripSeparator();
		}
		if (!m_IdentityCommands.ContainsKey(identity))
		{
			return null;
		}
		return GenerateToolStripItem(m_IdentityCommands[identity], imageSize);
	}

	public ToolStripItem GenerateToolStripItem(ICommand command, ImageSizeEnum imageSize = ImageSizeEnum.Small)
	{
		ToolStripItem toolStripItem = default;
		switch (command.ActionType)
		{
		case ActionButtonType.Button:
			toolStripItem = new ToolStripButton();
			toolStripItem.Click += ItemClickEvent;
			break;
		case ActionButtonType.ComboBox:
			toolStripItem = new ToolStripComboBox();
			if (command is LVGenericCommandWithResults)
			{
				if (!((LVGenericCommandWithResults)command).IsList)
				{
					((ToolStripComboBox)toolStripItem).DropDownStyle = ComboBoxStyle.DropDown;
					((ToolStripComboBox)toolStripItem).TextChanged += itemTextChangedEvent;
				}
				else
				{
					((ToolStripComboBox)toolStripItem).DropDownStyle = ComboBoxStyle.DropDownList;
				}
			}
			((ToolStripComboBox)toolStripItem).DropDown += ItemGetOptionsEvent;
			((ToolStripComboBox)toolStripItem).SelectedIndexChanged += ItemOptionComboEvent;
			break;
		case ActionButtonType.DropDownMenu:
			toolStripItem = new ToolStripSplitButton();
			((ToolStripSplitButton)toolStripItem).ButtonClick += ItemClickEvent;
			((ToolStripSplitButton)toolStripItem).DropDownOpened += ItemGetOptionsEvent;
			((ToolStripSplitButton)toolStripItem).DropDownItemClicked += ItemOptionMenuItemEvent;
			break;
		case ActionButtonType.Label:
			toolStripItem = new ToolStripLabel();
			break;
		case ActionButtonType.Separator:
			toolStripItem = new ToolStripSeparator();
			break;
		case ActionButtonType.TextBox:
			toolStripItem = new ToolStripTextBox();
			toolStripItem.TextChanged += itemTextChangedEvent;
			break;
		case ActionButtonType.ToggleButton:
			toolStripItem = new ToolStripButton();
			((ToolStripButton)toolStripItem).CheckOnClick = true;
			((ToolStripButton)toolStripItem).CheckedChanged += ItemCheckChangedEvent;
			break;
		}
		if (!(toolStripItem is ToolStripSeparator))
		{
			toolStripItem.Tag = command;
			toolStripItem.DisplayStyle = command.DisplayStyle;
			toolStripItem.Text = command.Name;
			if (command is LVFormCommand)
			{
				toolStripItem.Image = m_ImageProvider.GetImage(command.Identity, imageSize, ((LVFormCommand)command).IsSearchForm, !((LVFormCommand)command).IsSearchForm);
			}
			else
			{
				toolStripItem.Image = m_ImageProvider.GetImage(command.Identity, imageSize);
			}
			toolStripItem.TextImageRelation = command.TextImageRelation;
			toolStripItem.ToolTipText = command.ToolTip;
			toolStripItem.ImageScaling = ToolStripItemImageScaling.None;
		}
		command.Control = toolStripItem;
		return toolStripItem;
	}

	public RadItem GenerateRibbonItem(ICommand command, ImageSizeEnum imageSize = ImageSizeEnum.Small)
	{
		RadItem radItem = default;
		switch (command.ActionType)
		{
		case ActionButtonType.Button:
			radItem = new RadButtonElement();
			radItem.Click += ItemClickEvent;
			break;
		case ActionButtonType.ComboBox:
			radItem = new RadDropDownListElement();
			if (command is LVGenericCommandWithResults)
			{
				if (!((LVGenericCommandWithResults)command).IsList)
				{
					((RadDropDownListElement)radItem).DropDownStyle = RadDropDownStyle.DropDown;
					((RadDropDownListElement)radItem).TextChanged += itemTextChangedEvent;
				}
				else
				{
					((RadDropDownListElement)radItem).DropDownStyle = RadDropDownStyle.DropDownList;
				}
			}
			((RadDropDownListElement)radItem).MouseUp += ItemGetOptionsFirstTimeEvent;
			break;
		case ActionButtonType.DropDownMenu:
			radItem = new RadSplitButtonElement();
			((RadDropDownListElement)radItem).Click += ItemGetOptionsFirstTimeEvent;
			break;
		case ActionButtonType.Label:
			radItem = new RadLabelElement();
			break;
		case ActionButtonType.Separator:
			radItem = new RibbonBarGroupSeparator();
			break;
		case ActionButtonType.TextBox:
			radItem = new RadTextBoxElement();
			radItem.TextChanged += itemTextChangedEvent;
			break;
		case ActionButtonType.ToggleButton:
			radItem = new RadToggleButtonElement();
			((RadToggleButtonElement)radItem).ToggleStateChanged += ItemToggleChangedEvent;
			break;
		}
		if (!(radItem is RibbonBarGroupSeparator))
		{
			radItem.Tag = command;
			if (radItem is RadButtonElement)
			{
				((RadButtonElement)radItem).DisplayStyle = (DisplayStyle)command.DisplayStyle;
				if (command is LVFormCommand)
				{
					((RadButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize, ((LVFormCommand)command).IsSearchForm, !((LVFormCommand)command).IsSearchForm);
				}
				else
				{
					((RadButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize);
				}
				((RadButtonElement)radItem).TextImageRelation = command.TextImageRelation;
			}
			else if (radItem is RadSplitButtonElement)
			{
				((RadSplitButtonElement)radItem).DisplayStyle = (DisplayStyle)command.DisplayStyle;
				if (command is LVFormCommand)
				{
					((RadSplitButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize, ((LVFormCommand)command).IsSearchForm, !((LVFormCommand)command).IsSearchForm);
				}
				else
				{
					((RadSplitButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize);
				}
				((RadSplitButtonElement)radItem).TextImageRelation = command.TextImageRelation;
			}
			else if (radItem is RadLabelElement)
			{
				if (command is LVFormCommand)
				{
					((RadLabelElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize, ((LVFormCommand)command).IsSearchForm, !((LVFormCommand)command).IsSearchForm);
				}
				else
				{
					((RadLabelElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize);
				}
				((RadLabelElement)radItem).TextImageRelation = command.TextImageRelation;
			}
			else if (radItem is RadToggleButtonElement)
			{
				((RadToggleButtonElement)radItem).DisplayStyle = (DisplayStyle)command.DisplayStyle;
				if (command is LVFormCommand)
				{
					((RadToggleButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize, ((LVFormCommand)command).IsSearchForm, !((LVFormCommand)command).IsSearchForm);
				}
				else
				{
					((RadToggleButtonElement)radItem).Image = m_ImageProvider.GetImage(command.Identity, imageSize);
				}
				((RadToggleButtonElement)radItem).TextImageRelation = command.TextImageRelation;
			}
			radItem.Text = command.Name;
			radItem.ToolTipText = command.ToolTip;
		}
		command.Control = radItem;
		return radItem;
	}

	public RadItem GenerateRibbonItem(string identity, ImageSizeEnum imageSize = ImageSizeEnum.Small)
	{
		if (Operators.CompareString(identity, "-", TextCompare: false) == 0)
		{
			return new RibbonBarGroupSeparator();
		}
		if (!m_IdentityCommands.ContainsKey(identity))
		{
			return null;
		}
		return GenerateRibbonItem(m_IdentityCommands[identity], imageSize);
	}

	public LVToolbarControl GenerateToolbar(string name)
	{
		LVToolbarControl lVToolbarControl = default;
		foreach (LVCommandCategory item in m_CommandCategories[name])
		{
			lVToolbarControl?.Items.Add(new ToolStripSeparator());
			foreach (LVCommandGroup group in item.Groups)
			{
				if (lVToolbarControl == null)
				{
					lVToolbarControl = new LVToolbarControl();
					lVToolbarControl.GripStyle = ToolStripGripStyle.Visible;
					lVToolbarControl.Name = item.CategoryCode;
					lVToolbarControl.Text = item.Category;
				}
				foreach (LVActionGroup actionGroup in group.ActionGroups)
				{
					foreach (ICommand action in actionGroup.Actions)
					{
						lVToolbarControl.Items.Add(GenerateToolStripItem(action));
					}
				}
			}
		}
		return lVToolbarControl;
	}

	public static Image ImageFromBase64(string base64)
	{
		return ImageResizeProvider.ImageFromBase64(base64);
	}

	public static string ImageToBase64(Image image)
	{
		return ImageResizeProvider.ImageToBase64(image);
	}

	private void ItemClickEvent(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		if (CustomizeToolStrip.CustomizeStripsOpen)
		{
			return;
		}
		try
		{
			ICommand command = default;
			if (sender is ToolStripItem toolStripItem)
			{
				command = toolStripItem.Tag as ICommand;
			}
			else if (sender is RadItem radItem)
			{
				command = radItem.Tag as ICommand;
			}
			if (command != null)
			{
				frmMainTDI frmMainTDI2 = m_frm as frmMainTDI;
				if (frmMainTDI2 == null)
				{
					frmMainRibbon frmMainRibbon2 = m_frm as frmMainRibbon;
				}
				command.Execute(m_frm);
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

	private void ItemGetOptionsFirstTimeEvent(object sender, EventArgs e)
	{
		if (!(sender is RadItem radItem))
		{
			return;
		}
		ICommand command = radItem.Tag as ICommand;
		if (FillItemValues(radItem, (LVGenericCommandWithResults)command))
		{
			if (sender is RadDropDownListElement)
			{
				((RadItem)sender).MouseUp -= ItemGetOptionsFirstTimeEvent;
				((RadDropDownListElement)sender).ShowPopup();
				((RadDropDownListElement)sender).PopupOpening += ItemGetOptionsEvent;
			}
			else if (sender is RadSplitButtonElement)
			{
				((RadItem)sender).Click -= ItemGetOptionsFirstTimeEvent;
				((RadSplitButtonElement)sender).ShowDropDown();
				((RadSplitButtonElement)sender).DropDownOpening += ItemGetOptionsEvent;
			}
		}
	}

	private void ItemGetOptionsEvent(object sender, EventArgs e)
	{
		ControlRoutines controlRoutines = new ControlRoutines();
		try
		{
			ToolStripItem toolStripItem = sender as ToolStripItem;
			ICommand command = default;
			RadItem radItem = default;
			if (toolStripItem != null)
			{
				command = toolStripItem.Tag as ICommand;
			}
			else
			{
				radItem = sender as RadItem;
				if (radItem != null)
				{
					command = radItem.Tag as ICommand;
				}
			}
			if (command == null || !(command is LVGenericCommandWithResults))
			{
				return;
			}
			if (radItem != null)
			{
				if (!FillItemValues(radItem, (LVGenericCommandWithResults)command))
				{
					if (radItem is RadDropDownListElement)
					{
						((RadItem)sender).MouseUp += ItemGetOptionsFirstTimeEvent;
						((RadDropDownListElement)sender).PopupOpening -= ItemGetOptionsEvent;
					}
					else if (radItem is RadSplitButtonElement)
					{
						((RadItem)sender).Click += ItemGetOptionsFirstTimeEvent;
						((RadSplitButtonElement)sender).DropDownOpening -= ItemGetOptionsEvent;
					}
				}
			}
			else if (toolStripItem != null)
			{
				FillItemValues(toolStripItem, (LVGenericCommandWithResults)command);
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

	private void ItemOptionValueChangedEvent(object sender, Telerik.WinControls.UI.Data.ValueChangedEventArgs e)
	{
		if (m_Ribbon && sender is RadDropDownListElement { SelectedValue: not null } radDropDownListElement && NewLateBinding.LateGet(radDropDownListElement.SelectedValue, null, "Tag", new object[0], null, null, null) is LVGenericCommandWithResults lVGenericCommandWithResults)
		{
			lVGenericCommandWithResults.Value = RuntimeHelpers.GetObjectValue(radDropDownListElement.Value);
		}
	}

	private void ItemOptionComboEvent(object sender, EventArgs e)
	{
		if (!m_Ribbon && sender is ToolStripComboBox toolStripComboBox)
		{
			object selectedItem = toolStripComboBox.ComboBox.SelectedItem;
			ComboValues comboValues = ((selectedItem != null) ? ((ComboValues)selectedItem) : default(ComboValues));
			if (toolStripComboBox.Tag is LVGenericCommandWithResults lVGenericCommandWithResults)
			{
				lVGenericCommandWithResults.Value = comboValues.ID;
			}
		}
	}

	private void ItemOptionMenuItemEvent(object sender, ToolStripItemClickedEventArgs e)
	{
		if (!m_Ribbon)
		{
			if (sender is ToolStripMenuItem toolStripMenuItem)
			{
				int num = Conversions.ToInteger(toolStripMenuItem.Tag);
				if (toolStripMenuItem.OwnerItem.Tag is LVGenericCommandWithResults lVGenericCommandWithResults)
				{
					lVGenericCommandWithResults.Value = num;
				}
			}
		}
		else if (sender is RadMenuItem radMenuItem)
		{
			int num = Conversions.ToInteger(radMenuItem.Tag);
			if (NewLateBinding.LateGet(radMenuItem.Owner, null, "Tag", new object[0], null, null, null) is LVGenericCommandWithResults lVGenericCommandWithResults2)
			{
				lVGenericCommandWithResults2.Value = num;
			}
			((RadSplitButtonElement)radMenuItem.Owner).DefaultItem = radMenuItem;
			((RadSplitButtonElement)radMenuItem.Owner).Image = radMenuItem.Image;
			((RadSplitButtonElement)radMenuItem.Owner).Text = radMenuItem.Text;
		}
	}

	private void itemTextChangedEvent(object sender, EventArgs e)
	{
		if (!m_Ribbon)
		{
			if (sender is ToolStripItem toolStripItem)
			{
				LVGenericCommand lVGenericCommand = (LVGenericCommand)toolStripItem.Tag;
				lVGenericCommand.Value = toolStripItem.Text;
			}
		}
		else if (sender is RadItem radItem)
		{
			LVGenericCommand lVGenericCommand = (LVGenericCommand)radItem.Tag;
			lVGenericCommand.Text = radItem.Text;
		}
	}

	private void ItemToggleChangedEvent(object sender, StateChangedEventArgs e)
	{
		if (sender is RadToggleButtonElement { Tag: LVGenericCommand tag } radToggleButtonElement)
		{
			if (radToggleButtonElement.ToggleState == ToggleState.On)
			{
				tag.Value = true;
			}
			else
			{
				tag.Value = false;
			}
		}
	}

	private void ItemCheckChangedEvent(object sender, EventArgs e)
	{
		if (sender is ToolStripButton { Tag: LVGenericCommand tag } toolStripButton)
		{
			tag.Value = toolStripButton.Checked;
		}
	}

	private bool FillItemValues(RadItem radItem, LVGenericCommandWithResults c)
	{
		if (radItem is RadDropDownListElement radDropDownListElement)
		{
			radDropDownListElement.Items.Clear();
			foreach (int key in c.Results.Keys)
			{
				RadListDataItem radListDataItem = new RadListDataItem();
				radListDataItem.Value = key;
				radListDataItem.Text = c.Results[key];
				radDropDownListElement.Items.Add(radListDataItem);
				radDropDownListElement.SelectedValueChanged += ItemOptionValueChangedEvent;
			}
		}
		else if (radItem is RadSplitButtonElement radSplitButtonElement)
		{
			radSplitButtonElement.Items.Clear();
			foreach (int key2 in c.Results.Keys)
			{
				string text = c.Results[key2];
				RadMenuItem radMenuItem = new RadMenuItem(text);
				radMenuItem.Tag = key2;
				radMenuItem.Click += [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
				{
					ItemOptionMenuItemEvent(RuntimeHelpers.GetObjectValue(a0), (ToolStripItemClickedEventArgs)a1);
				};
				radSplitButtonElement.Items.Add(radMenuItem);
			}
		}
		bool result = default;
		return result;
	}

	private void FillItemValues(ToolStripItem tsItem, LVGenericCommandWithResults c)
	{
		if (tsItem is ToolStripComboBox toolStripComboBox)
		{
			toolStripComboBox.Items.Clear();
			{
				foreach (int key in c.Results.Keys)
				{
					ComboValues comboValues = new ComboValues
					{
						ID = key,
						Value = c.Results[key]
					};
					toolStripComboBox.Items.Add(comboValues);
				}
				return;
			}
		}
		if (!(tsItem is ToolStripSplitButton toolStripSplitButton))
		{
			return;
		}
		toolStripSplitButton.DropDownItems.Clear();
		foreach (int key2 in c.Results.Keys)
		{
			string text = c.Results[key2];
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(text, null);
			toolStripMenuItem.Tag = key2;
			toolStripSplitButton.DropDownItems.Add(toolStripMenuItem);
		}
	}

	protected void Dispose(bool disposing)
	{
		if (!disposedValue && disposing)
		{
			m_ImageSearch.Dispose();
			m_ImageSearch = null;
			m_ImageAdd.Dispose();
			m_ImageAdd = null;
			m_ImageProvider.Dispose();
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
