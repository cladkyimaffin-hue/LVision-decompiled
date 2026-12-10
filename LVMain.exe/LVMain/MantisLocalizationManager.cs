using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Mantis.LVision.Interfaces;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class MantisLocalizationManager
{
	private static object @lock;

	private static Dictionary<string, string> m_Messages;

	static MantisLocalizationManager()
	{
		@lock = RuntimeHelpers.GetObjectValue(new object());
		m_Messages = new Dictionary<string, string>();
		m_Messages.Add("CloseButton", "Close selected page");
		m_Messages.Add("ItemListButton", "Available pages");
		m_Messages.Add("LeftScrollButton", "Scroll strip left");
		m_Messages.Add("RightScrollButton", "Scroll strip right");
		m_Messages.Add("ShowMoreButtonsItemCaption", "Show more buttons");
		m_Messages.Add("ShowFewerButtonsItemCaption", "Show fewer buttons");
		m_Messages.Add("AddRemoveButtonsItemCaption", "Add or remove buttons");
		m_Messages.Add("ItemCloseButton", "Close page");
		m_Messages.Add("ItemPinButtonTooltip", "Toggle pin status");
		m_Messages.Add("ItemPinButtonPreviewTooltip", "Keep open");
		m_Messages.Add("NewItemTooltipText", "Add new page");
		m_Messages.Add("ContextMenuFloating", "Floating");
		m_Messages.Add("ContextMenuDockable", "Dockable");
		m_Messages.Add("ContextMenuTabbedDocument", "Tabbed document");
		m_Messages.Add("ContextMenuAutoHide", "Auto hide");
		m_Messages.Add("ContextMenuHide", "Hide");
		m_Messages.Add("ContextMenuClose", "Close");
		m_Messages.Add("ContextMenuCloseAll", "Close all");
		m_Messages.Add("ContextMenuCloseAllButThis", "Close all but this");
		m_Messages.Add("ContextMenuCloseAllButPinned", "Close All But Pinned");
		m_Messages.Add("ContextMenuNewHorizontalTabGroup", "New horizontal tab group");
		m_Messages.Add("ContextMenuNewVerticalTabGroup", "New vertical tab group");
		m_Messages.Add("ContextMenuMoveToPreviousTabGroup", "Move to previous tab group");
		m_Messages.Add("ContextMenuMoveToNextTabGroup", "Move to next tab group");
		m_Messages.Add("ContextMenuCancel", "Cancel");
		m_Messages.Add("ToolTabStripCloseButton", "Close window");
		m_Messages.Add("ToolTabStripUnpinButton", "Auto hide");
		m_Messages.Add("ToolTabStripPinButton", "Docked");
		m_Messages.Add("ToolTabStripDockStateButton", "Window state");
		m_Messages.Add("DocumentTabStripCloseButton", "Close document");
		m_Messages.Add("DocumentTabStripListButton", "Active documents");
		m_Messages.Add("MaximizeRibbon", "Maximize the ribbon");
		m_Messages.Add("MinimizeRibbon", "Minimize the ribbon");
		m_Messages.Add("ShowQuickAccessMenuAbove", "Show above the ribbon");
		m_Messages.Add("ShowQuickAccessMenuBelow", "Show below the ribbon");
		m_Messages.Add("Back", "<   Back");
		m_Messages.Add("Next", "Next   >");
		m_Messages.Add("Cancel", "Cancel");
		m_Messages.Add("Node_End", "Finish");
		m_Messages.Add("Help", "<html><u>Help</u></html>");
		m_Messages.Add("Copy", "Copy");
		m_Messages.Add("SelectAll", "Select all");
		m_Messages.Add("DeselectAll", "Deselect all");
		m_Messages.Add("Hand", "Hand");
		m_Messages.Add("Select", "Select");
		m_Messages.Add("PreviousPage", "Previous page");
		m_Messages.Add("NextPage", "Next page");
		m_Messages.Add("Print", "Print");
		m_Messages.Add("FindNext", "Find next");
		m_Messages.Add("FindPrevious", "Find previous");
		m_Messages.Add("Open", "Open");
		m_Messages.Add("RotateCounterclockwise", "Rotate counterclockwise");
		m_Messages.Add("RotateClockwise", "Rotate clockwise");
		m_Messages.Add("CurrentPage", "Current page");
		m_Messages.Add("TotalPages", "Total pages");
		m_Messages.Add("ZoomIn", "Zoom in");
		m_Messages.Add("ZoomOut", "Zoom out");
		m_Messages.Add("ZoomDropDown", "Zoom drop-down");
		m_Messages.Add("HandTool", "Pan");
		m_Messages.Add("Search", "Search");
		m_Messages.Add("NoResultMessage", "No results found according to the specified criteria.");
		m_Messages.Add("Information", "Information");
		m_Messages.Add("DefaultStrip", "Default strip");
		m_Messages.Add("LED_Preview", "Preview");
		m_Messages.Add("Orientation", "Orientation");
		m_Messages.Add("RP_Settings", "Settings");
		m_Messages.Add("Watermark", "Watermark");
		m_Messages.Add("PrintPreviewSettings", "Print Settings");
		m_Messages.Add("PageSizeInches", "{0:F2} x {1:F2} Inches");
		m_Messages.Add("PageSizeCm", "{0:F2}cm x {1:F2}cm");
		m_Messages.Add("Scale", "Scale: {0}%");
		m_Messages.Add("CurrentPageLabel", "Page {0} of {1}");
		m_Messages.Add("PrintPreview", "Print Preview");
		m_Messages.Add("PrintError", "Error printing the document!");
		m_Messages.Add("Portrait", "Portrait");
		m_Messages.Add("Landscape", "Landscape");
		m_Messages.Add("Auto", "Auto");
		m_Messages.Add("FitToWidth", "Fit To Width");
		m_Messages.Add("FitToPage", "Fit Full Page");
		m_Messages.Add("PageThumbnails", "Page Thumbnails");
		m_Messages.Add("SaveFileAs", "Save As");
		m_Messages.Add("ShowSignature", "Signature Panel");
		m_Messages.Add("SignatureDialogTitle", "Signature Validation Status");
		m_Messages.Add("InvalidSignature", "At least one signature is invalid.");
		m_Messages.Add("UnknownSignature", "At least one signature has problems.");
		m_Messages.Add("ValidSignature", "Signed and all signatures are valid.");
		m_Messages.Add("SignaturePropertiesDialogHeader", "Signature Validation Status");
		m_Messages.Add("SignaturePropertiesDocumentIsNotModified", "The document is not modified since this signature was applied.");
		m_Messages.Add("SignaturePropertiesDocumentIsModified", "The document has been altered or corrupted since the Signature was applied.");
		m_Messages.Add("SignaturePropertiesDocumentSignatureIsInvalid", "Signature is Invalid.");
		m_Messages.Add("SignaturePropertiesDocumentSignatureIsUnknown", "Signature validity is Unknown.");
		m_Messages.Add("SignaturePropertiesDocumentSignatureIsValid", "Signature is Valid, signed by ");
		m_Messages.Add("SignaturePropertiesDocumentSignerIsUnknown", "The signer's identity is unknown.");
		m_Messages.Add("SignaturePropertiesDocumentSignerIsUntrusted", "The signer's identity is unknown because it has not been included in your list of trusted certificates and none of its parent certificates are trusted.");
		m_Messages.Add("SignaturePropertiesDocumentSignerIsValid", "The signer's identity is valid.");
		m_Messages.Add("Sign", "Sign");
		m_Messages.Add("Password", "Password");
		m_Messages.Add("SelectCertTextBox", "Select a PFX certificate");
		m_Messages.Add("SignaturePropertiesValidationSigningTime", "Signature was validated as of the signing time:");
		m_Messages.Add("SignaturePropertiesCertificateOrPasswordError", "The password is invalid or the certificate is corrupted.");
		m_Messages.Add("Error", "Error");
		m_Messages.Add("SignSignatureDialogTitle", "Sign Signature");
	}

	public static string GetLocalizedString(string id)
	{
		object obj = @lock;
		ObjectFlowControl.CheckForSyncLockOnValueType(obj);
		bool lockTaken = false;
		try
		{
			Monitor.Enter(obj, ref lockTaken);
			if (m_Messages.ContainsKey(id))
			{
				return m_Messages[id];
			}
			return id;
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
		}
	}

	public static string[] GetMessages()
	{
		return m_Messages.Keys.ToArray();
	}

	public static void LoadMessages(ILVisionForm frm)
	{
		string text = "";
		object obj = @lock;
		ObjectFlowControl.CheckForSyncLockOnValueType(obj);
		bool lockTaken = false;
		try
		{
			Monitor.Enter(obj, ref lockTaken);
			List<string> list = new List<string>(m_Messages.Keys);
			foreach (string item in list)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(Interaction.IIf(text.Length == 0, "", ","), item)));
			}
			Messages messages = new Messages();
			Hashtable hashtable = messages.LoadMessages(frm, text);
			foreach (string item2 in list)
			{
				string text2 = Conversions.ToString(hashtable[item2]);
				if (text2 != null && text2.Length > 0 && !item2.Equals(text2))
				{
					m_Messages[item2] = text2;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
		}
	}

	public static void LoadMessages(LVBasicForm frm)
	{
		object obj = @lock;
		ObjectFlowControl.CheckForSyncLockOnValueType(obj);
		bool lockTaken = false;
		try
		{
			Monitor.Enter(obj, ref lockTaken);
			List<string> list = new List<string>(m_Messages.Keys);
			foreach (string item in list)
			{
				string formMessage = frm.GetFormMessage(item);
				if (formMessage != null && formMessage.Length > 0)
				{
					m_Messages[item] = formMessage;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(obj);
			}
		}
	}
}
