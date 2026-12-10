using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Elements;
using Telerik.WinControls.Keyboard;
using Telerik.WinControls.UI;

namespace LVMain;

public class RibbonXML1
{
	private RadRibbonBar m_RibbonControl;

	private EventHandler m_ItemClickHandler;

	private ILVisionForm m_args;

	public RibbonXML1(RadRibbonBar ribbonControl, ILVisionForm args, EventHandler itemClickHandler)
	{
		m_RibbonControl = ribbonControl;
		m_ItemClickHandler = itemClickHandler;
		m_args = args;
	}

	public void LoadRibbonXML(string fileName)
	{
		string text = "";
		Messages messages = new Messages();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(fileName);
		XmlElement documentElement = xmlDocument.DocumentElement;
		text = CollectRibbonXMLMessageCodes(documentElement);
		Hashtable messages2 = messages.LoadMessages(m_args, text);
		if (!documentElement.HasAttributes)
		{
			return;
		}
		if (documentElement.Attributes["StartButtonIcon"] != null && File.Exists(documentElement.Attributes["StartButtonIcon"].Value))
		{
			m_RibbonControl.StartButtonImage = Image.FromFile(documentElement.Attributes["StartButtonIcon"].Value);
		}
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (Operators.CompareString(childNode.Name, "RibbonTab", TextCompare: false) == 0)
			{
				RibbonTab ribbonTab = new RibbonTab();
				ribbonTab.Text = GetMessageCodeAttribute(childNode, "Name", "MessageCode", messages2);
				if (childNode.HasChildNodes)
				{
					PopulateTab(ribbonTab, childNode.ChildNodes, messages2);
				}
				m_RibbonControl.CommandTabs.Add(ribbonTab);
			}
		}
	}

	private void PopulateTab(RibbonTab ribbonTab, XmlNodeList nodes, Hashtable messages)
	{
		foreach (XmlNode node in nodes)
		{
			if (Operators.CompareString(node.Name, "RibbonTabGroup", TextCompare: false) == 0)
			{
				RadRibbonBarGroup radRibbonBarGroup = new RadRibbonBarGroup();
				radRibbonBarGroup.Text = GetMessageCodeAttribute(node, "Name", "MessageCode", messages);
				GetShortcuts(node, radRibbonBarGroup);
				PopulateGroup(radRibbonBarGroup, node.ChildNodes, messages);
				ribbonTab.Items.Add(radRibbonBarGroup);
			}
		}
	}

	private void PopulateGroup(RadRibbonBarGroup rtGroup, XmlNodeList nodes, Hashtable messages)
	{
		foreach (XmlNode node in nodes)
		{
			switch (node.Name)
			{
			case "ButtonGroup":
				rtGroup.Items.Add(GenerateButtonGroup(node, messages));
				break;
			case "Button":
				rtGroup.Items.Add(GenerateButton(node, messages));
				break;
			case "Menu":
				rtGroup.Items.Add(GenerateMenu(node, messages));
				break;
			case "Combo":
				rtGroup.Items.Add(GenerateCombo(node, messages));
				break;
			}
		}
	}

	private RadRibbonBarButtonGroup GenerateButtonGroup(XmlNode xmlNode, Hashtable messages)
	{
		RadRibbonBarButtonGroup radRibbonBarButtonGroup = new RadRibbonBarButtonGroup();
		radRibbonBarButtonGroup.Orientation = Orientation.Horizontal;
		if (xmlNode.Attributes.Count > 0 && xmlNode.Attributes["Allignement"] != null && string.Compare(xmlNode.Attributes["Allignement"].Value, "vertical", ignoreCase: true) == 0)
		{
			radRibbonBarButtonGroup.Orientation = Orientation.Vertical;
			GetShortcuts(xmlNode, radRibbonBarButtonGroup);
		}
		if (xmlNode.HasChildNodes)
		{
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				string left = childNode.Name.ToLower();
				if (Operators.CompareString(left, "ButtonGroup".ToLower(), TextCompare: false) == 0)
				{
					radRibbonBarButtonGroup.Items.Add(GenerateButtonGroup(childNode, messages));
				}
				else if (Operators.CompareString(left, "Button".ToLower(), TextCompare: false) == 0)
				{
					radRibbonBarButtonGroup.Items.Add(GenerateButton(childNode, messages));
				}
				else if (Operators.CompareString(left, "Menu".ToLower(), TextCompare: false) == 0)
				{
					radRibbonBarButtonGroup.Items.Add(GenerateMenu(childNode, messages));
				}
				else if (Operators.CompareString(left, "Separator".ToLower(), TextCompare: false) == 0)
				{
					radRibbonBarButtonGroup.Items.Add(new RibbonBarGroupSeparator());
				}
				else if (Operators.CompareString(left, "Combo".ToLower(), TextCompare: false) == 0)
				{
					radRibbonBarButtonGroup.Items.Add(GenerateCombo(childNode, messages));
				}
			}
		}
		return radRibbonBarButtonGroup;
	}

	private RadDropDownListElement GenerateCombo(XmlNode xmlNode, Hashtable messages)
	{
		RadDropDownListElement radDropDownListElement = new RadDropDownListElement();
		radDropDownListElement.Text = GetMessageCodeAttribute(xmlNode, "Text", "MessageCode", messages);
		radDropDownListElement.Tag = GetActionDetails(xmlNode);
		GetShortcuts(xmlNode, radDropDownListElement);
		radDropDownListElement.Click += m_ItemClickHandler;
		return radDropDownListElement;
	}

	private RadButtonElement GenerateButton(XmlNode xmlNode, Hashtable messages)
	{
		RadButtonElement radButtonElement = new RadButtonElement();
		radButtonElement.Text = GetMessageCodeAttribute(xmlNode, "Text", "MessageCode", messages);
		radButtonElement.DisplayStyle = GetDisplayStyle(xmlNode);
		radButtonElement.Tag = GetActionDetails(xmlNode);
		GetShortcuts(xmlNode, radButtonElement);
		radButtonElement.Click += m_ItemClickHandler;
		return radButtonElement;
	}

	private RadDropDownButtonElement GenerateMenu(XmlNode xmlNode, Hashtable messages)
	{
		RadDropDownButtonElement radDropDownButtonElement = new RadDropDownButtonElement();
		radDropDownButtonElement.Text = GetMessageCodeAttribute(xmlNode, "Text", "MessageCode", messages);
		radDropDownButtonElement.DisplayStyle = GetDisplayStyle(xmlNode);
		radDropDownButtonElement.TextImageRelation = TextImageRelation.ImageBeforeText;
		GetShortcuts(xmlNode, radDropDownButtonElement);
		if (radDropDownButtonElement.DisplayStyle == DisplayStyle.Image)
		{
			radDropDownButtonElement.Image = GetIcon(xmlNode).ToBitmap();
			radDropDownButtonElement.ToolTipText = radDropDownButtonElement.Text;
		}
		else if (radDropDownButtonElement.DisplayStyle == DisplayStyle.ImageAndText)
		{
			radDropDownButtonElement.Image = GetIcon(xmlNode).ToBitmap();
			radDropDownButtonElement.ToolTipText = "";
		}
		if (xmlNode.HasChildNodes)
		{
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				if (string.Compare(childNode.Name, "Option", ignoreCase: true) == 0)
				{
					RadMenuItem radMenuItem = new RadMenuItem();
					radMenuItem.TextImageRelation = TextImageRelation.ImageBeforeText;
					radMenuItem.DisplayStyle = GetDisplayStyle(childNode);
					GetShortcuts(childNode, radMenuItem);
					radMenuItem.Tag = GetActionDetails(childNode);
					radMenuItem.Click += m_ItemClickHandler;
					if (radMenuItem.DisplayStyle == DisplayStyle.Image)
					{
						radMenuItem.Image = GetIcon(childNode).ToBitmap();
						radMenuItem.ToolTipText = radMenuItem.Text;
					}
					else if (radMenuItem.DisplayStyle == DisplayStyle.ImageAndText)
					{
						radMenuItem.Image = GetIcon(childNode).ToBitmap();
						radMenuItem.ToolTipText = "";
					}
					radMenuItem.Text = GetMessageCodeAttribute(childNode, "Text", "MessageCode", messages);
					radDropDownButtonElement.Items.Add(radMenuItem);
				}
				else if (string.Compare(childNode.Name, "Separator", ignoreCase: true) == 0)
				{
					radDropDownButtonElement.Items.Add(new RadMenuSeparatorItem());
				}
			}
		}
		return radDropDownButtonElement;
	}

	private string GetMessageCodeAttribute(XmlNode xmlNode, string text, string messageCodeText, Hashtable messages)
	{
		string text2 = "";
		if (xmlNode.Attributes[messageCodeText] == null)
		{
			if (xmlNode.Attributes[text] != null && xmlNode.Attributes[text].Value.Length > 0)
			{
				text2 = xmlNode.Attributes[text].Value;
			}
		}
		else if (xmlNode.Attributes[messageCodeText].Value.Length > 0)
		{
			text2 = xmlNode.Attributes[messageCodeText].Value;
		}
		else if (xmlNode.Attributes[text] != null && xmlNode.Attributes[text].Value.Length > 0)
		{
			text2 = xmlNode.Attributes[text].Value;
		}
		if (messages.Contains(text2))
		{
			return Conversions.ToString(messages[text2]);
		}
		return text2;
	}

	private string CollectRibbonXMLMessageCodes(XmlElement root)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		if (root.Attributes["CategoryMessageCode"] != null && root.Attributes["CategoryMessageCode"].Value.Length > 0)
		{
			text2 = root.Attributes["CategoryMessageCode"].Value;
		}
		text = text2;
		if (root.Attributes["MessageCode"] != null && root.Attributes["MessageCode"].Value.Length > 0)
		{
			text2 = root.Attributes["MessageCode"].Value;
		}
		if (text.Length > 0)
		{
			text += ",";
		}
		text += text2;
		foreach (XmlElement childNode in root.ChildNodes)
		{
			text3 = "";
			text3 = CollectRibbonXMLMessageCodes(childNode);
			if (text3.Length > 0)
			{
				if (text.Length > 0)
				{
					text += ",";
				}
				text += text3;
			}
		}
		return text;
	}

	private void GetShortcuts(XmlNode xmlNode, RadItem control)
	{
		string text = "";
		if (xmlNode.Attributes.Count > 0 && xmlNode.Attributes["Shortcut"] != null)
		{
			text = xmlNode.Attributes["Shortcut"].Value;
			if (string.Compare(text, "none", ignoreCase: true) != 0)
			{
				InputBinding inputBinding = new InputBinding();
				Chord chord = new Chord();
				ClickCommand clickCommand = new ClickCommand();
				chord.Keys = text;
				inputBinding.Chord = chord;
				clickCommand.Name = "ActionCommand";
				clickCommand.OwnerType = typeof(RadItem);
				inputBinding.Command = clickCommand;
				inputBinding.CommandContext = control;
				m_RibbonControl.CommandBindings.AddRange(new InputBinding[1] { inputBinding });
			}
		}
	}

	private ActionClass GetActionDetails(XmlNode xmlNode)
	{
		string text = "";
		string text2 = "";
		string constructParam = "";
		string tag = "";
		bool allowMultipleWindow = true;
		if (xmlNode.Attributes.Count > 0)
		{
			foreach (XmlAttribute attribute in xmlNode.Attributes)
			{
				string left = attribute.Name.ToLower();
				if (Operators.CompareString(left, "AllowMultipleWindow".ToLower(), TextCompare: false) == 0)
				{
					allowMultipleWindow = bool.Parse(attribute.Value);
				}
				else if (Operators.CompareString(left, "AssemblyName".ToLower(), TextCompare: false) == 0)
				{
					text = attribute.Value;
				}
				else if (Operators.CompareString(left, "TypeName".ToLower(), TextCompare: false) == 0)
				{
					text2 = attribute.Value;
				}
				else if (Operators.CompareString(left, "ConstructParam".ToLower(), TextCompare: false) == 0)
				{
					constructParam = attribute.Value;
				}
				else if (Operators.CompareString(left, "Tag".ToLower(), TextCompare: false) == 0)
				{
					tag = attribute.Value;
				}
			}
			if (text.Length > 0 && text2.Length > 0)
			{
				return new ActionClass(text, text2, constructParam, tag, allowMultipleWindow);
			}
		}
		ActionClass result = default;
		return result;
	}

	private DisplayStyle GetDisplayStyle(XmlNode xmlNode)
	{
		if (xmlNode.Attributes.Count > 0 && xmlNode.Attributes["DisplayStyle"] != null)
		{
			switch (xmlNode.Attributes["DisplayStyle"].Value.ToLower())
			{
			case "text":
				return DisplayStyle.Text;
			case "image":
				return DisplayStyle.Image;
			case "imageandtext":
				return DisplayStyle.ImageAndText;
			case "none":
				return DisplayStyle.None;
			}
		}
		return DisplayStyle.None;
	}

	private Icon GetIcon(XmlNode xmlNode)
	{
		LVToolbar lVToolbar = new LVToolbar();
		enmLVImage enmLVImage2 = enmLVImage.lvQuestion;
		Icon result = default;
		if (xmlNode.Attributes.Count > 0 && xmlNode.Attributes["Icon"] != null)
		{
			string value = default;
			try
			{
				value = xmlNode.Attributes["Icon"].Value;
				enmLVImage2 = (enmLVImage)Conversions.ToInteger(Enum.Parse(typeof(enmLVImage), value));
				result = lVToolbar.GetIcon(m_args, enmLVImage2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = ((!File.Exists(value)) ? lVToolbar.GetIcon(m_args, enmLVImage.lvQuestion) : new Icon(value));
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}
}
