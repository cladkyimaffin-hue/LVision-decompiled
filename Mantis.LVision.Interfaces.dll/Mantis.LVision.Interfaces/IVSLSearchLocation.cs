namespace Mantis.LVision.Interfaces;

public interface IVSLSearchLocation
{
	string Column { get; set; }

	int LogisticSiteID { get; set; }

	int BuildingID { get; set; }

	string SectorCode { get; set; }

	int StorageSystemID { get; set; }
}
