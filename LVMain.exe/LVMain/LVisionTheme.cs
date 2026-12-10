using System;
using System.Reflection;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls;

namespace LVMain;

public class LVisionTheme : RadThemeComponentBase
{
	public delegate void ThemeChangeEventHandler(object sender, EventArgs e);

	private static LVisionTheme m_Instance;

	private static bool m_SharedPreloading = true;

	private AvailableThemes m_Theme;

	private Theme m_CurrentTheme;

	public static LVisionTheme Instance => m_Instance;

	public static bool PreLoading
	{
		get
		{
			return m_SharedPreloading;
		}
		set
		{
			m_SharedPreloading = value;
		}
	}

	public AvailableThemes Theme
	{
		get
		{
			return m_Theme;
		}
		set
		{
			m_Theme = value;
			Load();
		}
	}

	public override string ThemeName => this.get_ThemeName(Theme);

	// C# has no syntax for parameterized property 'ThemeName'.
	public string get_ThemeName(AvailableThemes theme)
	{
		return theme switch
		{
			AvailableThemes.ControlDefault => GetMessage(frmMainBase.CurrentMainForm, "DefaultTheme", "Default"), 
			AvailableThemes.Desert => GetMessage(frmMainBase.CurrentMainForm, "DesertTheme", "Desert"), 
			AvailableThemes.Office2010 => GetMessage(frmMainBase.CurrentMainForm, "Office2010Theme", "Office 2010"), 
			AvailableThemes.Office2010Black => GetMessage(frmMainBase.CurrentMainForm, "Office2010BlackTheme", "Office 2010 Black"), 
			AvailableThemes.Office2010Blue => GetMessage(frmMainBase.CurrentMainForm, "Office2010BlueTheme", "Office 2010 Blue"), 
			AvailableThemes.TelerikMetro => GetMessage(frmMainBase.CurrentMainForm, "MetroTheme", "Metro"), 
			AvailableThemes.TelerikMetroBlue => GetMessage(frmMainBase.CurrentMainForm, "MetroBlueTheme", "Metro Blue"), 
			AvailableThemes.Windows7 => GetMessage(frmMainBase.CurrentMainForm, "Windows7Theme", "Windows 7"), 
			AvailableThemes.Office2013Dark => GetMessage(frmMainBase.CurrentMainForm, "Office2013DarkTheme", "Office 2013 Dark"), 
			AvailableThemes.Office2013Light => GetMessage(frmMainBase.CurrentMainForm, "Office2013LightTheme", "Office 2013 Light"), 
			AvailableThemes.VisualStudio2012Dark => GetMessage(frmMainBase.CurrentMainForm, "VisualStudio2012DarkTheme", "Dark"), 
			AvailableThemes.VisualStudio2012Light => GetMessage(frmMainBase.CurrentMainForm, "VisualStudio2012LightTheme", "Light"), 
			AvailableThemes.Windows8 => GetMessage(frmMainBase.CurrentMainForm, "Windows8Theme", "Windows 8"), 
			_ => GetMessage(frmMainBase.CurrentMainForm, "DefaultTheme", "Default"), 
		};
	}

	public Theme CurrentTheme => m_CurrentTheme;

	// C# has no syntax for parameterized property 'Name'.
	public string get_Name(AvailableThemes theme)
	{
		return theme switch
		{
			AvailableThemes.ControlDefault => "DefaultTheme", 
			AvailableThemes.Desert => "DesertTheme", 
			AvailableThemes.Office2010 => "Office2010Theme", 
			AvailableThemes.Office2010Black => "Office2010BlackTheme", 
			AvailableThemes.Office2010Blue => "Office2010BlueTheme", 
			AvailableThemes.TelerikMetro => "MetroTheme", 
			AvailableThemes.TelerikMetroBlue => "MetroBlueTheme", 
			AvailableThemes.Windows7 => "Windows7Theme", 
			AvailableThemes.Office2013Dark => "Office2013DarkTheme", 
			AvailableThemes.Office2013Light => "Office2013LightTheme", 
			AvailableThemes.VisualStudio2012Dark => "VisualStudio2012DarkTheme", 
			AvailableThemes.VisualStudio2012Light => "VisualStudio2012LightTheme", 
			AvailableThemes.Windows8 => "Windows8Theme", 
			_ => "DefaultTheme", 
		};
	}

	public event ThemeChangeEventHandler ThemeChange;

	public LVisionTheme()
	{
		m_Theme = AvailableThemes.ControlDefault;
		ThemeRepository.RegisterTheme(this);
		m_Instance = this;
	}

	private string GetMessage(LVBasicForm frm, string code, string @default)
	{
		string text = @default;
		if (frm != null)
		{
			text = frm.GetFormMessage(code);
			if (string.IsNullOrEmpty(text))
			{
				text = @default;
			}
		}
		return text;
	}

	public void LoadTheme(string name)
	{
		switch (name)
		{
		case "ControlDefault":
			Theme = AvailableThemes.ControlDefault;
			break;
		case "Desert":
			Theme = AvailableThemes.Desert;
			break;
		case "Office2010":
			Theme = AvailableThemes.Office2010;
			break;
		case "Office2010Black":
			Theme = AvailableThemes.Office2010Black;
			break;
		case "Office2010Blue":
			Theme = AvailableThemes.Office2010Blue;
			break;
		case "TelerikMetro":
			Theme = AvailableThemes.TelerikMetro;
			break;
		case "TelerikMetroBlue":
			Theme = AvailableThemes.TelerikMetroBlue;
			break;
		case "Windows7":
			Theme = AvailableThemes.Windows7;
			break;
		case "Office2007Black":
			Theme = AvailableThemes.Office2010Black;
			break;
		case "Office2007Silver":
			Theme = AvailableThemes.Office2010;
			break;
		case "Office2013Dark":
			Theme = AvailableThemes.Office2013Dark;
			break;
		case "Office2013Light":
			Theme = AvailableThemes.Office2013Light;
			break;
		case "VisualStudio2012Dark":
			Theme = AvailableThemes.VisualStudio2012Dark;
			break;
		case "VisualStudio2012Light":
			Theme = AvailableThemes.VisualStudio2012Light;
			break;
		case "Windows8":
			Theme = AvailableThemes.Windows8;
			break;
		default:
			Theme = AvailableThemes.ControlDefault;
			break;
		}
	}

	public override void Load()
	{
		if (m_SharedPreloading)
		{
			return;
		}
		Assembly assembly = typeof(LVisionTheme).Assembly;
		string text = Enum.GetName(typeof(AvailableThemes), m_Theme);
		if (m_Theme == AvailableThemes.ControlDefault)
		{
			text = "ControlDefault";
		}
		else
		{
			if (m_Theme == AvailableThemes.Office2010)
			{
				text = "Office2010Silver";
			}
			if (!ThemeLoaded(text))
			{
				LoadResource(assembly, "LVMain." + text + ".tssp");
			}
		}
		m_CurrentTheme = ThemeResolutionService.GetTheme(text);
		ThemeResolutionService.ApplicationThemeName = text;
		ToolStripRenderHelper.ApplyTheme(m_Theme);
		ThemeChange?.Invoke(this, EventArgs.Empty);
	}

	internal bool ThemeLoaded(string themeName)
	{
		foreach (Theme availableTheme in ThemeResolutionService.GetAvailableThemes())
		{
			if (Operators.CompareString(availableTheme.Name, themeName, TextCompare: false) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
