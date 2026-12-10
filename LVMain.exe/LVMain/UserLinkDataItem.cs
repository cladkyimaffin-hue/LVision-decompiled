using System.Data;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace LVMain;

public class UserLinkDataItem : RadListDataItem
{
	public static readonly RadProperty AvailableProperty = RadProperty.Register("DataRow", typeof(DataRow), typeof(UserLinkDataItem), new RadElementPropertyMetadata(null));

	public DataRow DataRow
	{
		get
		{
			return (DataRow)GetValue(AvailableProperty);
		}
		set
		{
			SetValue(AvailableProperty, value);
		}
	}

	public UserLinkDataItem()
	{
	}

	public UserLinkDataItem(string text)
		: base(text)
	{
	}
}
