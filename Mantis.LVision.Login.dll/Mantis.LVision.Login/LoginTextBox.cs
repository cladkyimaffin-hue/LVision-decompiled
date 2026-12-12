using System;
using Telerik.WinControls.UI;

namespace Mantis.LVision.Login;

public class LoginTextBox : RadTextBoxControl
{
	public override string ThemeClassName
	{
		get
		{
			return typeof(RadTextBoxControl).FullName;
		}
		set
		{
			base.ThemeClassName = value;
		}
	}

	protected override RadTextBoxControlElement CreateTextBoxElement()
	{
		return new LoginTextBoxControlElement();
	}

	protected override void OnEnter(EventArgs e)
	{
		base.OnEnter(e);
		TextBoxElement.BorderBottomWidth = 3f;
	}

	protected override void OnLeave(EventArgs e)
	{
		base.OnLeave(e);
		TextBoxElement.BorderBottomWidth = 1f;
	}
}
