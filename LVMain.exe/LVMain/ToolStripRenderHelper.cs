using System.Drawing;
using System.Windows.Forms;
using Mantis.LVision.Win32;

namespace LVMain;

internal class ToolStripRenderHelper
{
	internal static void ApplyTheme(AvailableThemes theme)
	{
		ToolStripManager.Renderer = GenerateTheme(theme);
	}

	private static LVCustomRenderer GenerateTheme(AvailableThemes theme)
	{
		return theme switch
		{
			AvailableThemes.ControlDefault => new LVCustomRenderer(), 
			AvailableThemes.Desert => GenerateDesert(), 
			AvailableThemes.Office2010 => GenerateOffice2010(), 
			AvailableThemes.Windows7 => GenerateWindows7(), 
			AvailableThemes.Office2010Black => GenerateOffice2010Black(), 
			AvailableThemes.Office2010Blue => new LVCustomRenderer(), 
			AvailableThemes.TelerikMetro => GenerateTelerikMetro(), 
			AvailableThemes.TelerikMetroBlue => GenerateTelerikMetroBlue(), 
			AvailableThemes.Office2013Dark => GenerateOffice2013Dark(), 
			AvailableThemes.Office2013Light => GenerateOffice2013Light(), 
			AvailableThemes.VisualStudio2012Dark => GenerateVisualStudio2012Dark(), 
			AvailableThemes.VisualStudio2012Light => GenerateVisualStudio2012Light(), 
			AvailableThemes.Windows8 => GenerateWindows8(), 
			_ => null, 
		};
	}

	private static LVCustomRenderer GenerateDesert()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.OverrideColor = Color.Black;
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 228, 163),
			Color.FromArgb(248, 197, 104)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(224, 123, 46);
		lVCustomRenderer.StatusBar.GripTop = Color.Gray;
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(255, 237, 137);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[4]
		{
			Color.FromArgb(178, 227, 228),
			Color.FromArgb(134, 187, 191),
			Color.FromArgb(111, 171, 180),
			Color.FromArgb(155, 206, 212)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[4] { 0f, 0.4624146f, 0.47f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(99, 140, 148);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(99, 140, 148);
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromKnownColor(KnownColor.ControlDarkDark);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Silver;
		lVCustomRenderer.ToolstripControls.GripTop = Color.Silver;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.Transparent;
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.SplitButton.ArrowColor = Color.Black;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(237, 189, 62);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 215, 104);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(221, 221, 208);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(221, 221, 208);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(255, 232, 180);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(248, 190, 83);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(255, 232, 180);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(248, 190, 83);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 237, 137);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(224, 123, 46);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(252, 175, 45);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(255, 232, 180);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(224, 123, 46);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(222, 222, 204);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(222, 222, 204);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromKnownColor(KnownColor.Control);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2007Black()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.OverrideColor = Color.White;
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[4]
		{
			Color.FromArgb(76, 83, 92),
			Color.FromArgb(57, 62, 70),
			Color.FromArgb(36, 39, 43),
			Color.FromArgb(51, 56, 63)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[4] { 0f, 0.43052393f, 0.45102507f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.GripTop = Color.Black;
		lVCustomRenderer.StatusBar.GripBottom = Color.White;
		lVCustomRenderer.StatusBar.LightBorder = Color.Transparent;
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[4]
		{
			Color.FromArgb(224, 230, 240),
			Color.FromArgb(214, 218, 224),
			Color.FromArgb(192, 198, 210),
			Color.FromArgb(229, 231, 235)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[4] { 0f, 0.4624146f, 0.4738041f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(55, 56, 59);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(55, 56, 59);
		lVCustomRenderer.Toolstrip.OverrideColor = Color.Black;
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromKnownColor(KnownColor.ControlDarkDark);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Silver;
		lVCustomRenderer.ToolstripControls.GripTop = Color.Silver;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(252, 188, 112);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(252, 211, 111);
		lVCustomRenderer.SplitButton.ArrowColor = Color.Black;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(89, 89, 89);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(89, 89, 89);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(255, 244, 199);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(255, 221, 127);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.Black;
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.Black;
		lVCustomRenderer.Menu.Items.OverrideColor = Color.Black;
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(255, 244, 199);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(255, 221, 127);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(145, 153, 164);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(193, 169, 101);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(250, 250, 250);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(250, 250, 250);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.SeperatorDark = Color.Black;
		lVCustomRenderer.Menu.SeperatorLight = Color.FromKnownColor(KnownColor.Control);
		lVCustomRenderer.Menu.HoverOverrideColor = Color.Black;
		lVCustomRenderer.Menu.OverrideColor = Color.White;
		lVCustomRenderer.Menu.ClickOverrideColor = Color.Black;
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2007Silver()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.OverrideColor = Color.Black;
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[4]
		{
			Color.FromArgb(198, 197, 198),
			Color.FromArgb(180, 180, 180),
			Color.FromArgb(151, 152, 152),
			Color.FromArgb(68, 67, 66)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[4] { 0f, 0.33257404f, 0.35763097f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.GripTop = Color.Black;
		lVCustomRenderer.StatusBar.GripBottom = Color.White;
		lVCustomRenderer.StatusBar.LightBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.OverrideColor = Color.White;
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[4]
		{
			Color.FromArgb(234, 238, 245),
			Color.FromArgb(231, 235, 243),
			Color.FromArgb(215, 221, 232),
			Color.FromArgb(245, 247, 252)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[4] { 0f, 0.4624146f, 0.4738041f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(185, 188, 194);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(185, 188, 194);
		lVCustomRenderer.Toolstrip.OverrideColor = Color.Black;
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromKnownColor(KnownColor.ControlDarkDark);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(229, 238, 255);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(164, 169, 177);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(252, 188, 112);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(252, 211, 111);
		lVCustomRenderer.SplitButton.ArrowColor = Color.FromArgb(125, 126, 127);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(255, 244, 199);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(255, 221, 127);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.Black;
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.Black;
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(232, 233, 241);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(193, 169, 101);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(250, 250, 250);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(250, 250, 250);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(232, 232, 239);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2010()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 189, 105);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(255, 226, 149);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(254, 245, 188);
		lVCustomRenderer.Menu.Items.Curve = 2;
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(255, 226, 149);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(254, 245, 188);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(232, 232, 232);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(232, 233, 241);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(168, 167, 174);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(232, 232, 239);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.StatusBar.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(234, 237, 239),
			Color.FromArgb(221, 225, 233)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(248, 251, 253);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(187, 190, 194);
		lVCustomRenderer.StatusBar.LightBorder = Color.Transparent;
		lVCustomRenderer.Toolstrip.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(230, 233, 236),
			Color.FromArgb(230, 233, 236)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(113, 111, 100);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(113, 111, 100);
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(243, 199, 63);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(253, 245, 188);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(255, 226, 149);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(254, 245, 188);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(166, 172, 177);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(170, 169, 176);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(250, 250, 250);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2010Black()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(90, 92, 97),
			Color.FromArgb(90, 92, 97)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(114, 116, 119);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(68, 69, 72);
		lVCustomRenderer.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(96, 98, 101);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(71, 73, 76);
		lVCustomRenderer.ToolstripButton.HoverOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.ClickOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(245, 225, 124);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(245, 207, 57);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(71, 73, 76);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(96, 98, 101);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(51, 51, 53);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(96, 98, 101);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.ClickOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(225, 225, 225);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(225, 225, 225);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 0, 0);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 0, 0);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(199, 199, 199);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(199, 199, 199);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(225, 225, 225);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(225, 225, 225);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(199, 199, 199);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(199, 199, 199);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(225, 225, 225),
			Color.FromArgb(174, 174, 174)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(117, 117, 117);
		lVCustomRenderer.ToolstripControls.GripShadow = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(192, 192, 192);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateWindows7()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(240, 240, 240);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(240, 240, 240);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BackgroundBlend.Factors = new float[4] { 0f, 0.3f, 0.6f, 1f };
		lVCustomRenderer.Menu.Items.BackgroundBlend.Positions = new float[4] { 0f, 0.25f, 0.75f, 1f };
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(132, 172, 221);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(132, 172, 221);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(209, 229, 254);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(239, 246, 254);
		lVCustomRenderer.Menu.Items.Curve = 2;
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(209, 229, 254);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(239, 246, 254);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(239, 244, 250);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(240, 240, 240);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(240, 240, 240);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(192, 192, 177);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(200, 202, 208);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(168, 167, 174);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.BackgroundBlend.Factors = new float[5] { 0f, 0f, 0f, 0.8f, 1f };
		lVCustomRenderer.Panels.BackgroundBlend.Positions = new float[5] { 0f, 0.4f, 0.4f, 0.4f, 1f };
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(251, 253, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(251, 253, 255);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(251, 141, 60);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(255, 220, 174);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(244, 194, 51);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 251, 229);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(234, 237, 239),
			Color.FromArgb(221, 225, 233)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(59, 90, 130);
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripSpacing = 3;
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(143, 151, 186);
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(234, 237, 239);
		lVCustomRenderer.Toolstrip.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(230, 233, 236),
			Color.FromArgb(230, 233, 236)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(113, 111, 100);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(113, 111, 100);
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 190, 106);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(243, 199, 63);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(253, 245, 188);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(255, 226, 149);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(254, 245, 188);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(254, 245, 195);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(166, 172, 177);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(170, 169, 176);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(250, 250, 250);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateTelerikMetro()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(224, 224, 224);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(170, 204, 50);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(128, 181, 2);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(197, 197, 197);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateTelerikMetroBlue()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(224, 224, 224);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(27, 161, 226);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(54, 189, 255);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(197, 197, 197);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateVisualStudio2012Dark()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.HighLightItemsColor = Color.Transparent;
		lVCustomRenderer.HighLightInsertColor = Color.Transparent;
		lVCustomRenderer.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginLeft = Color.Transparent;
		lVCustomRenderer.Menu.MarginRight = Color.Transparent;
		lVCustomRenderer.Menu.MenuBorderDark = Color.Transparent;
		lVCustomRenderer.Menu.MenuBorderLight = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.Transparent;
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(45, 45, 47);
		lVCustomRenderer.SplitButton.ArrowColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderBottom = Color.Transparent;
		lVCustomRenderer.SplitButton.BorderTop = Color.Transparent;
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.SplitButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(0, 122, 204),
			Color.FromArgb(0, 122, 204)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.LightBorder = Color.Transparent;
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(45, 45, 47),
			Color.FromArgb(45, 45, 47)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.Transparent;
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.ToolstripControls.GripShadow = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(62, 62, 66);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(62, 62, 66);
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateVisualStudio2012Light()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.HighLightItemsColor = Color.Transparent;
		lVCustomRenderer.HighLightInsertColor = Color.Transparent;
		lVCustomRenderer.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.White;
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.White;
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.White;
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.White;
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginLeft = Color.Transparent;
		lVCustomRenderer.Menu.MarginRight = Color.Transparent;
		lVCustomRenderer.Menu.MenuBorderDark = Color.Transparent;
		lVCustomRenderer.Menu.MenuBorderLight = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.Transparent;
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(106, 106, 106);
		lVCustomRenderer.Menu.SeperatorLight = Color.Transparent;
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.SplitButton.ArrowColor = Color.FromArgb(106, 106, 106);
		lVCustomRenderer.SplitButton.BorderBottom = Color.Transparent;
		lVCustomRenderer.SplitButton.BorderTop = Color.Transparent;
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.White;
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.White;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.White;
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.White;
		lVCustomRenderer.SplitButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(0, 122, 204),
			Color.FromArgb(0, 122, 204)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.LightBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(246, 246, 246),
			Color.FromArgb(246, 246, 246)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.Transparent;
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.White;
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.White;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.White;
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.White;
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.ToolstripControls.GripShadow = Color.White;
		lVCustomRenderer.ToolstripControls.GripTop = Color.White;
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(106, 106, 106);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Transparent;
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateWindows8()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.HighLightItemsColor = Color.Transparent;
		lVCustomRenderer.HighLightInsertColor = Color.Transparent;
		lVCustomRenderer.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.BackgroundBottom = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.BackgroundTop = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(197, 224, 252);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(197, 224, 252);
		lVCustomRenderer.Menu.Items.Curve = 0;
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(220, 236, 252);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(220, 236, 252);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginBorder = Color.Transparent;
		lVCustomRenderer.Menu.MarginLeft = Color.Transparent;
		lVCustomRenderer.Menu.MarginRight = Color.Transparent;
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.Menu.MenuBorderLight = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.Transparent;
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(106, 106, 106);
		lVCustomRenderer.Menu.SeperatorLight = Color.Transparent;
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(246, 246, 246);
		lVCustomRenderer.SplitButton.ArrowColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(217, 235, 252);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(197, 224, 252);
		lVCustomRenderer.SplitButton.Curve = 0;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(235, 244, 252);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(220, 236, 252);
		lVCustomRenderer.SplitButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(198, 198, 198);
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(198, 198, 198);
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(198, 198, 198);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(246, 246, 246),
			Color.FromArgb(246, 246, 246)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.Transparent;
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(86, 157, 229);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(217, 235, 252);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(197, 224, 252);
		lVCustomRenderer.ToolstripButton.Curve = 0;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(235, 244, 252);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(220, 236, 252);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.ToolstripControls.GripShadow = Color.FromArgb(226, 227, 228);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(226, 227, 228);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(226, 227, 228);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Transparent;
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2013Light()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripControls.GripShadow = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.RoundedEdges = false;
		lVCustomRenderer.Menu.Items.BorderBottom = Color.Transparent;
		lVCustomRenderer.Menu.Items.BorderTop = Color.Transparent;
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.SplitButton.Curve = 0;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.SplitButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.HoverOverrideColor = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.ToolstripButton.Curve = 0;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(0, 114, 198),
			Color.FromArgb(0, 114, 198)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(0, 114, 198);
		lVCustomRenderer.StatusBar.GripBottom = Color.Transparent;
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(0, 114, 198);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Transparent;
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateOffice2013Dark()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.SeperatorLight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripControls.GripShadow = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenustripButtonBackground = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.Menu.SeperatorDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.RoundedEdges = false;
		lVCustomRenderer.Menu.Items.BorderBottom = Color.Transparent;
		lVCustomRenderer.Menu.Items.BorderTop = Color.Transparent;
		lVCustomRenderer.Menu.Items.InnerBorder = Color.Transparent;
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.SplitButton.Curve = 0;
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.SplitButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.Toolstrip.BorderTop = Color.FromArgb(105, 105, 105);
		lVCustomRenderer.Toolstrip.Curve = 0;
		lVCustomRenderer.ToolstripButton.HoverOverrideColor = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(171, 171, 171);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(146, 192, 224);
		lVCustomRenderer.ToolstripButton.Curve = 0;
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(205, 230, 247);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.Transparent;
		lVCustomRenderer.StatusBar.OverrideColor = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripBottom = Color.Transparent;
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.ToolstripControls.SeperatorLight = Color.Transparent;
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(222, 222, 222);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(222, 222, 222);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(44, 44, 44),
			Color.FromArgb(44, 44, 44)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(44, 44, 44);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(217, 217, 217);
		lVCustomRenderer.StatusBar.LightBorder = Color.FromArgb(44, 44, 44);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(222, 222, 222),
			Color.FromArgb(222, 222, 222)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		return lVCustomRenderer;
	}

	private static LVCustomRenderer GenerateLVision()
	{
		LVCustomRenderer lVCustomRenderer = new LVCustomRenderer();
		lVCustomRenderer.Menu.Items.BorderBottom = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.Menu.Items.BorderTop = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.Menu.Items.ClickBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.ClickBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundBottom = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.HoverBackgroundTop = Color.FromArgb(240, 243, 240);
		lVCustomRenderer.Menu.Items.InnerBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginBorder = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginLeft = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MarginRight = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Menu.MenuBorderDark = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Menu.MenustripButtonBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.Panels.ContentPanelBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Panels.ContentPanelTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.Toolstrip.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.Menu.Items.HoverOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.ClickOverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.Items.OverrideColor = Color.FromArgb(0, 0, 0);
		lVCustomRenderer.Menu.MenuBorderLight = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.SplitButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.ClickBackgroundBottom = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.SplitButton.ClickBackgroundTop = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.SplitButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.SplitButton.InnerBorder = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Colors = new Color[2]
		{
			Color.FromArgb(255, 255, 255),
			Color.FromArgb(255, 255, 255)
		};
		lVCustomRenderer.StatusBar.BackgroundColorBlend.Positions = new float[2] { 0f, 1f };
		lVCustomRenderer.StatusBar.DarkBorder = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.StatusBar.GripBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.StatusBar.GripTop = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.Toolstrip.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.Toolstrip.BorderTop = Color.Transparent;
		lVCustomRenderer.ToolstripButton.BorderBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.BorderTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.ClickBackgroundBottom = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.ToolstripButton.ClickBackgroundTop = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.ToolstripButton.HoverBackgroundBottom = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.HoverBackgroundTop = Color.FromArgb(255, 255, 255);
		lVCustomRenderer.ToolstripButton.InnerBorder = Color.FromArgb(85, 149, 214);
		lVCustomRenderer.ToolstripControls.GripTop = Color.FromArgb(197, 197, 197);
		lVCustomRenderer.ToolstripControls.SeperatorDark = Color.FromArgb(197, 197, 197);
		return lVCustomRenderer;
	}
}
