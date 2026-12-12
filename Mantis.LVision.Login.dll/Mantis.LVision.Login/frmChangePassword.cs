using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Mantis.LVision.Proxy;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Login;

public class frmChangePassword : frmChangePassword_Design
{
	internal override LVButton cmdOK
	{
		[CompilerGenerated]
		get
		{
			return base.cmdOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmdOK_Click;
			LVButton lVButton = base.cmdOK;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.cmdOK = value;
			lVButton = base.cmdOK;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	internal override LVButton cmdCancel
	{
		[CompilerGenerated]
		get
		{
			return base.cmdCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cmdCancel_Click;
			LVButton lVButton = base.cmdCancel;
			if (lVButton != null)
			{
				lVButton.Click -= value2;
			}
			base.cmdCancel = value;
			lVButton = base.cmdCancel;
			if (lVButton != null)
			{
				lVButton.Click += value2;
			}
		}
	}

	public override bool LVInitialize()
	{
		bool result;
		try
		{
			LVMessage[] arrMessages = new LVMessage[4]
			{
				new LVMessage("ProductTitle"),
				new LVMessage("ChangePassword"),
				new LVMessage("UpdateDone"),
				new LVMessage("UpdateError")
			};
			InitializeFormMessage(arrMessages);
			base.LVInitialize();
			Messages messages = new Messages();
			messages.AssignMessagesToControls(this, ref arrMessages);
			Text = GetFormMessage("ChangePassword");
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtNewPasssword.Text, string.Empty, TextCompare: false) == 0)
			{
				Interaction.Beep();
				txtNewPasssword.Focus();
				return;
			}
			if (Operators.CompareString(txtOldPassword.Text, string.Empty, TextCompare: false) == 0)
			{
				Interaction.Beep();
				txtOldPassword.Focus();
				return;
			}
			if (Operators.CompareString(txtNewPasssword.Text, txtConfirm.Text, TextCompare: false) != 0)
			{
				Interaction.Beep();
				txtConfirm.Focus();
				return;
			}
			WsUsers wsUsers = new WsUsers();
			if (wsUsers.ChangeUserPassword(UserName, txtOldPassword.Text, txtNewPasssword.Text, this))
			{
				MessageBox.Show(GetFormMessage("UpdateDone"), GetFormMessage("ProductTitle"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				Close();
			}
			else
			{
				MessageBox.Show(GetFormMessage("UpdateError"), GetFormMessage("ProductTitle"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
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

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		Close();
	}
}
