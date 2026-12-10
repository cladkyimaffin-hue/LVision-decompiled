using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class UserHistoryItem : RadListDataItem
{
	public static readonly RadProperty AvailableProperty = RadProperty.Register("Execute", typeof(UserHistoryData.Execute), typeof(UserHistoryItem), new RadElementPropertyMetadata(null));

	public UserHistoryData.Execute Execute
	{
		get
		{
			return (UserHistoryData.Execute)GetValue(UserLinkDataItem.AvailableProperty);
		}
		set
		{
			SetValue(UserLinkDataItem.AvailableProperty, value);
		}
	}

	public UserHistoryItem()
	{
	}

	public UserHistoryItem(string text)
		: base(text)
	{
	}
}
