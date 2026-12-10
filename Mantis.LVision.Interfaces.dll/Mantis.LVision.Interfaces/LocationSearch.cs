namespace Mantis.LVision.Interfaces;

public class LocationSearch : IVSLSearchLocation
{
	private string m_Column;

	private int m_LogisticSiteID;

	private int m_BuildingID;

	private string m_SectorCode;

	private int m_StorageSystemID;

	public string Column
	{
		get
		{
			return m_Column;
		}
		set
		{
			m_Column = value;
		}
	}

	public int LogisticSiteID
	{
		get
		{
			return m_LogisticSiteID;
		}
		set
		{
			m_LogisticSiteID = value;
		}
	}

	public int BuildingID
	{
		get
		{
			return m_BuildingID;
		}
		set
		{
			m_BuildingID = value;
		}
	}

	public string SectorCode
	{
		get
		{
			return m_SectorCode;
		}
		set
		{
			m_SectorCode = value;
		}
	}

	public int StorageSystemID
	{
		get
		{
			return m_StorageSystemID;
		}
		set
		{
			m_StorageSystemID = value;
		}
	}
}
