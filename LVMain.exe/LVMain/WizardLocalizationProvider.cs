using System;
using Telerik.WinControls.UI;

namespace LVMain;

[CLSCompliant(false)]
public class WizardLocalizationProvider : RadWizardLocalizationProvider
{
	public override string GetLocalizedString(string id)
	{
		return id switch
		{
			"BackButtonText" => MantisLocalizationManager.GetLocalizedString("Back"), 
			"NextButtonText" => MantisLocalizationManager.GetLocalizedString("Next"), 
			"CancelButtonText" => MantisLocalizationManager.GetLocalizedString("Cancel"), 
			"FinishButtonText" => MantisLocalizationManager.GetLocalizedString("Node_End"), 
			"HelpButtonText" => "<html><u>" + MantisLocalizationManager.GetLocalizedString("Help") + "</u></html>", 
			_ => id, 
		};
	}
}
