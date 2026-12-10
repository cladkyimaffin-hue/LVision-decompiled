using Mantis.LVision.Interfaces;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class LVInterfaceSettingClass : SettingsBase<string, string>
{
	public int DocumentTabBehaviour
	{
		get
		{
			return int.Parse(GetValue("DocumentTabBehaviour"));
		}
		set
		{
			if (DocumentTabBehaviour != value)
			{
				SetValue("DocumentTabBehaviour", value.ToString());
			}
		}
	}

	public int UserInterfaceType
	{
		get
		{
			return int.Parse(GetValue("UserInterfaceType"));
		}
		set
		{
			if (UserInterfaceType != value)
			{
				SetValue("UserInterfaceType", value.ToString());
			}
		}
	}

	public bool TabsOnMaximize
	{
		get
		{
			return bool.Parse(GetValue("TabsOnMaximize"));
		}
		set
		{
			if (TabsOnMaximize != value)
			{
				SetValue("TabsOnMaximize", value.ToString());
			}
		}
	}

	public bool UseRibbon
	{
		get
		{
			return bool.Parse(GetValue("UseRibbon"));
		}
		set
		{
			if (UseRibbon != value)
			{
				SetValue("UseRibbon", value.ToString());
			}
		}
	}

	public bool KeepFormsOnClose
	{
		get
		{
			return bool.Parse(GetValue("KeepFormsOnClose"));
		}
		set
		{
			if (KeepFormsOnClose != value)
			{
				SetValue("KeepFormsOnClose", value.ToString());
			}
		}
	}

	public bool ShowDocumentCloseButton
	{
		get
		{
			return bool.Parse(GetValue("ShowDocumentCloseButton"));
		}
		set
		{
			if (ShowDocumentCloseButton != value)
			{
				SetValue("ShowDocumentCloseButton", value.ToString());
			}
		}
	}

	public bool MDIToolsMinimized
	{
		get
		{
			return bool.Parse(GetValue("MDIToolsMinimized"));
		}
		set
		{
			if (MDIToolsMinimized != value)
			{
				SetValue("MDIToolsMinimized", value.ToString());
			}
		}
	}

	public bool MDIToolsHidden
	{
		get
		{
			return bool.Parse(GetValue("MDIToolsHidden"));
		}
		set
		{
			if (MDIToolsHidden != value)
			{
				SetValue("MDIToolsHidden", value.ToString());
			}
		}
	}

	public string Theme
	{
		get
		{
			return GetValue("Theme");
		}
		set
		{
			if (Operators.CompareString(Theme, value, TextCompare: false) != 0)
			{
				SetValue("Theme", value.ToString());
			}
		}
	}

	public bool AeroMode
	{
		get
		{
			return Conversions.ToBoolean(GetValue("AeroMode"));
		}
		set
		{
			if (AeroMode != value)
			{
				SetValue("AeroMode", value.ToString());
			}
		}
	}

	protected override void CreateProperties()
	{
		AddProperty("KeepFormsOnClose", "false");
		AddProperty("UseRibbon", "false");
		AddProperty("UserInterfaceType", "0");
		AddProperty("TabsOnMaximize", "false");
		AddProperty("MDIToolsMinimized", "false");
		AddProperty("MDIToolsHidden", "false");
		AddProperty("Theme", "ControlDefault");
		AddProperty("AeroMode", "false");
		AddProperty("DocumentTabBehaviour", "0");
		AddProperty("ShowDocumentCloseButton", "false");
	}
}
