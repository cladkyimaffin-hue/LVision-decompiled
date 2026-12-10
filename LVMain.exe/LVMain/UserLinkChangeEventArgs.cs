using System;

namespace LVMain;

public class UserLinkChangeEventArgs : EventArgs
{
	private int m_UserFavoriteRecordID;

	private string m_Description;

	private string m_Name;

	public int UserFavoriteRecordID => m_UserFavoriteRecordID;

	public string Description => m_Description;

	public string Name => m_Name;
}
