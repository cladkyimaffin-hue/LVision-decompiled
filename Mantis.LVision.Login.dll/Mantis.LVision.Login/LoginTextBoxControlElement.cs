using System.Drawing;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace Mantis.LVision.Login;

public class LoginTextBoxControlElement : RadTextBoxControlElement
{
	protected override void OnLoaded()
	{
		BorderBoxStyle = BorderBoxStyle.FourBorders;
		BorderLeftColor = Color.Transparent;
		BorderTopColor = Color.Transparent;
		BorderRightColor = Color.Transparent;
		BorderBottomColor = Color.White;
		ForeColor = Color.White;
		BackColor = Color.Transparent;
		SelectionColor = Color.White;
	}
}
