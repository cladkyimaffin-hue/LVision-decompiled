using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;
using Telerik.WinControls.Elements;
using Telerik.WinControls.Keyboard;
using Telerik.WinControls.UI;

namespace LVMain;

public class RadMenuXML
{
	public static RadMenuItemBase[] LoadMenu(LVBasicForm frm, string sFile, MouseEventHandler itemClickHandler)
	{
		Messages messages = new Messages();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(sFile);
		XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
		Hashtable messages2 = messages.LoadMessages(frm, CollectXMLMessageCodes(xmlDocument.DocumentElement));
		int num = 0;
		checked
		{
			RadMenuItemBase[] array = default;
			foreach (XmlElement item in childNodes)
			{
				if (Operators.CompareString(item.Name.ToLower(CultureInfo.InvariantCulture), "MenuItem".ToLower(CultureInfo.InvariantCulture), TextCompare: false) == 0)
				{
					array = (RadMenuItemBase[])Utils.CopyArray(array, new RadMenuItemBase[num + 1]);
					array[num] = LoadRadMenuItem(frm, item, messages2, itemClickHandler);
					num++;
				}
			}
			return array;
		}
	}

	public static void SaveMenu(MainMenu mnuMain, string sFile)
	{
		FileStream w = new FileStream(sFile, FileMode.Create);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, null);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.WriteStartDocument(standalone: false);
		xmlTextWriter.WriteComment("Mantis LVision Main Menu");
		xmlTextWriter.WriteStartElement("MainMenu");
		xmlTextWriter.WriteStartElement("Header");
		xmlTextWriter.WriteAttributeString("Custom", "", "True");
		xmlTextWriter.WriteEndElement();
		foreach (LVMenuStripItem menuItem in mnuMain.MenuItems)
		{
			xmlTextWriter.WriteStartElement("MenuItem");
			WriteMenuItemInfo(menuItem, xmlTextWriter);
			SaveMenuItem(menuItem, xmlTextWriter);
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
	}

	private static void SaveMenuItem(LVMenuStripItem mnuMain, XmlTextWriter w)
	{
		foreach (LVMenuStripItem menuItem in mnuMain.MenuItems)
		{
			w.WriteStartElement("MenuItem");
			WriteMenuItemInfo(menuItem, w);
			SaveMenuItem(menuItem, w);
			w.WriteEndElement();
		}
	}

	private static void WriteMenuItemInfo(LVMenuStripItem mnuItem, XmlWriter w)
	{
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(Keys));
		w.WriteAttributeString("Shortcut", "", converter.ConvertToInvariantString(mnuItem.Shortcut));
		w.WriteAttributeString("Enabled", "", Conversions.ToString(mnuItem.Enabled));
		w.WriteAttributeString("AllowMultipleWindow", "", Conversions.ToString(mnuItem.AllowMultipleWindow));
		w.WriteAttributeString("AssemblyName", "", mnuItem.AssemblyName);
		w.WriteAttributeString("ConstructParam", "", Conversions.ToString(mnuItem.ConstructParam));
		w.WriteAttributeString("MessageCode", "", mnuItem.MessageCode);
		w.WriteAttributeString("Text", "", mnuItem.Text);
		w.WriteAttributeString("TypeName", "", mnuItem.TypeName);
		w.WriteAttributeString("Visible", "", Conversions.ToString(mnuItem.Visible));
		w.WriteAttributeString("Tag", "", Conversions.ToString(mnuItem.Tag));
		w.WriteAttributeString("MdiList", "", Conversions.ToString(mnuItem.MdiList));
	}

	private static LVMenuStripItem LoadMenuItem(LVBasicForm frm, XmlElement element)
	{
		string text = element.Attributes["MessageCode"].Value;
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(Keys));
		if (text.IndexOf("&") != -1)
		{
			text = text.Replace("&amp;", "&");
		}
		string text2 = element.Attributes["Text"].Value;
		if (text2.IndexOf("&") != -1)
		{
			text2 = text2.Replace("&amp;", "&");
		}
		string value = element.Attributes["Shortcut"].Value;
		string value2 = element.Attributes["AllowMultipleWindow"].Value;
		string value3 = element.Attributes["AssemblyName"].Value;
		string value4 = element.Attributes["ConstructParam"].Value;
		string value5 = element.Attributes["TypeName"].Value;
		string value6 = element.Attributes["Visible"].Value;
		string value7 = element.Attributes["Tag"].Value;
		string value8 = element.Attributes["MdiList"].Value;
		string value9 = element.Attributes["Enabled"].Value;
		Keys shortcut = Keys.None;
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				shortcut = (Keys)Conversions.ToInteger(converter.ConvertFromInvariantString(value));
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				shortcut = Keys.None;
				ProjectData.ClearProjectError();
			}
		}
		LVMenuStripItem lVMenuStripItem = new LVMenuStripItem();
		lVMenuStripItem.Text = text;
		lVMenuStripItem.MessageCode = text;
		lVMenuStripItem.Text = text2;
		lVMenuStripItem.Shortcut = shortcut;
		if (Operators.CompareString(value2, "True", TextCompare: false) == 0)
		{
			lVMenuStripItem.AllowMultipleWindow = true;
		}
		if (Operators.CompareString(value3, string.Empty, TextCompare: false) != 0)
		{
			lVMenuStripItem.AssemblyName = value3;
		}
		else
		{
			lVMenuStripItem.AssemblyName = null;
		}
		if (Operators.CompareString(value4, string.Empty, TextCompare: false) != 0)
		{
			lVMenuStripItem.ConstructParam = value4;
		}
		if (Operators.CompareString(value5, string.Empty, TextCompare: false) != 0)
		{
			lVMenuStripItem.TypeName = value5;
		}
		else
		{
			lVMenuStripItem.TypeName = null;
		}
		if (Operators.CompareString(value6, "False", TextCompare: false) == 0)
		{
			lVMenuStripItem.Visible = false;
		}
		if (Operators.CompareString(value7, string.Empty, TextCompare: false) != 0)
		{
			lVMenuStripItem.Tag = value7;
		}
		if (Operators.CompareString(value8, "True", TextCompare: false) == 0)
		{
			lVMenuStripItem.MdiList = true;
		}
		if (Operators.CompareString(value9, "False", TextCompare: false) == 0)
		{
			lVMenuStripItem.Enabled = false;
		}
		lVMenuStripItem.MainForm = frm;
		XmlNodeList childNodes = element.ChildNodes;
		checked
		{
			if (childNodes.Count > 0)
			{
				LVMenuStripItem[] array = new LVMenuStripItem[childNodes.Count - 1 + 1];
				int num = 0;
				foreach (XmlElement item in childNodes)
				{
					array[num] = LoadMenuItem(frm, item);
					if (array[num] != null)
					{
						lVMenuStripItem.MenuItems.Add(array[num]);
					}
					num++;
				}
			}
			return lVMenuStripItem;
		}
	}

	private static RadMenuItemBase LoadRadMenuItem(LVBasicForm frm, XmlElement element, Hashtable messages, MouseEventHandler itemClickHandler)
	{
		string text = element.Attributes["MessageCode"].Value;
		if (text.IndexOf("&") != -1)
		{
			text = text.Replace("&amp;", "&");
		}
		string text2 = element.Attributes["Text"].Value;
		if (text2.IndexOf("&") != -1)
		{
			text2 = text2.Replace("&amp;", "&");
		}
		string value = element.Attributes["AllowMultipleWindow"].Value;
		string value2 = element.Attributes["AssemblyName"].Value;
		string value3 = element.Attributes["ConstructParam"].Value;
		string value4 = element.Attributes["TypeName"].Value;
		string value5 = element.Attributes["Visible"].Value;
		string value6 = element.Attributes["Tag"].Value;
		string value7 = element.Attributes["MdiList"].Value;
		string value8 = element.Attributes["Enabled"].Value;
		RadMenuItemBase radMenuItemBase;
		if (Operators.CompareString(text, "-", TextCompare: false) == 0 || Operators.CompareString(text2, "-", TextCompare: false) == 0)
		{
			radMenuItemBase = new RadMenuSeparatorItem();
		}
		else
		{
			radMenuItemBase = new RadMenuItem();
			if (messages.Contains(text))
			{
				radMenuItemBase.Text = Conversions.ToString(messages[text]);
			}
			else
			{
				radMenuItemBase.Text = text2;
			}
			if (element.Attributes["Shortcut"] != null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(Keys));
				Keys keys = (Keys)Conversions.ToInteger(converter.ConvertFromInvariantString(element.Attributes["Shortcut"].Value));
				if (keys != Keys.None)
				{
					radMenuItemBase.Shortcuts.Add(new RadShortcut(keys & Keys.Modifiers, keys & Keys.KeyCode));
				}
			}
			radMenuItemBase.CommandBinding = GetShortcuts(element, radMenuItemBase);
			radMenuItemBase.Tag = GetActionDetails(element);
			if (Operators.CompareString(value7, "True", TextCompare: false) == 0)
			{
				radMenuItemBase.MdiList = true;
			}
			if (Operators.CompareString(value8, "False", TextCompare: false) == 0)
			{
				radMenuItemBase.Enabled = false;
			}
			XmlNodeList childNodes = element.ChildNodes;
			if (childNodes.Count > 0)
			{
				foreach (XmlElement item in childNodes)
				{
					radMenuItemBase.Items.Add(LoadRadMenuItem(frm, item, messages, itemClickHandler));
				}
			}
			radMenuItemBase.MouseUp += itemClickHandler;
		}
		return radMenuItemBase;
	}

	private static string CollectXMLMessageCodes(XmlElement root)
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
			text3 = CollectXMLMessageCodes(childNode);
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

	private static InputBinding GetShortcuts(XmlNode xmlNode, RadItem control)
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
				return inputBinding;
			}
		}
		return null;
	}

	private static ActionClass GetActionDetails(XmlNode xmlNode)
	{
		string assemblyName = "";
		string typeName = "";
		string constructParam = "";
		string tag = "";
		bool allowMultipleWindow = true;
		ActionClass result = default;
		if (xmlNode.Attributes.Count <= 0)
		{
			return result;
		}
		foreach (XmlAttribute attribute in xmlNode.Attributes)
		{
			string left = attribute.Name.ToLower();
			if (Operators.CompareString(left, "AllowMultipleWindow".ToLower(), TextCompare: false) == 0)
			{
				allowMultipleWindow = bool.Parse(attribute.Value);
			}
			else if (Operators.CompareString(left, "AssemblyName".ToLower(), TextCompare: false) == 0)
			{
				assemblyName = attribute.Value;
			}
			else if (Operators.CompareString(left, "TypeName".ToLower(), TextCompare: false) == 0)
			{
				typeName = attribute.Value;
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
		return new ActionClass(assemblyName, typeName, constructParam, tag, allowMultipleWindow);
	}
}
