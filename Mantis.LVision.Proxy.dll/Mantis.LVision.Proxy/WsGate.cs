using System;
using System.Data;
using System.Runtime.InteropServices;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsGate
{
	public DataSet SearchTransportMeanLocationPlan(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchTransportMeanLocationPlan(frm, dsCriteria, Identity);
	}

	public int UpdateTransportMeanLocation(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateTransportMeanLocation(frm, ref ds);
	}

	public bool CheckTerminalLocationReservation(ILVisionForm frm, ref DataSet dsPassageNote)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.CheckTerminalLocationReservation(frm, ref dsPassageNote);
	}

	public bool OpenPassageNoteLinkDatasets(ILVisionForm frm, int PassageNoteID, ref DataSet dsPNoteReceipt, ref DataSet dsPNoteReturn, ref DataSet dsPNoteShipMent)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteLinkDatasets(frm, PassageNoteID, ref dsPNoteReceipt, ref dsPNoteReturn, ref dsPNoteShipMent);
	}

	public DataSet OpenPassageNoteReceiptByReceiptID(ILVisionForm frm, int ReceiptID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteReceiptByReceiptID(frm, ReceiptID);
	}

	public DataSet OpenPassageNoteReturnByReturnID(ILVisionForm frm, int ReturnID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteReturnByReturnID(frm, ReturnID);
	}

	public DataSet OpenPassageNoteShipmentByShipmentID(ILVisionForm frm, int ShipmentID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteShipmentByShipmentID(frm, ShipmentID);
	}

	public DataSet OpenDebitStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenDebitStatus(frm);
	}

	public DataSet OpenPassageStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageStatus(frm);
	}

	public DataSet OpenPassageType(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageType(frm);
	}

	public DataSet OpenPassageNoteRemarks(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteRemarks(frm);
	}

	public int UpdatePassageNoteRemarks(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdatePassageNoteRemarks(frm, ref ds);
	}

	public DataSet OpenEntryTerminalPoint(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenEntryTerminalPoint(frm);
	}

	public DataSet OpenExitTerminalPoint(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenExitTerminalPoint(frm);
	}

	public DataSet OpenAdminTerminalPoint(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenAdminTerminalPoint(frm);
	}

	public int UpdateAdminTerminalPoint(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateAdminTerminalPoint(frm, ref ds);
	}

	public void OpenPassageNoteDatasets(ILVisionForm frm, string code, ref DataSet dsPassageNote, ref DataSet dsEscortedPersons, bool bSmartCard = false, bool bShorePass = false, bool bPlateNo = false)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenPassageNoteDatasets(frm, code, ref dsPassageNote, ref dsEscortedPersons, bSmartCard, bShorePass, bPlateNo);
	}

	public void OpenPassageNoteDatasets(ILVisionForm frm, int PassageNoteID, ref DataSet dsPassageNote, ref DataSet dsEscortedPersons)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenPassageNoteDatasets(frm, PassageNoteID, ref dsPassageNote, ref dsEscortedPersons);
	}

	public int UpdatePassageNoteDatasets(ILVisionForm frm, ref DataSet dsPassageNote, ref DataSet dsEscortedPersons, [Optional][DefaultParameterValue(null)] ref DataSet dsLogBookStatements, [Optional][DefaultParameterValue(null)] ref DataSet dsLogBookStatementDetails, [Optional][DefaultParameterValue(null)] ref DataSet dsServiceOrders, [Optional][DefaultParameterValue(null)] ref DataSet dsServiceOrderDetails, [Optional][DefaultParameterValue(null)] ref DataSet dsPNoteReceipt, [Optional][DefaultParameterValue(null)] ref DataSet dsPNoteReturn, [Optional][DefaultParameterValue(null)] ref DataSet dsPNoteShipment)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdatePassageNoteDatasets(frm, ref dsPassageNote, ref dsEscortedPersons, ref dsLogBookStatements, ref dsLogBookStatementDetails, ref dsServiceOrders, ref dsServiceOrderDetails, ref dsPNoteReceipt, ref dsPNoteReturn, ref dsPNoteShipment);
	}

	public DataSet SearchPassageNote(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = "", string ExtraFrom = "", string ExtraWhere = "")
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchPassageNote(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
	}

	public DataSet SearchTerminalLocation(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchTerminalLocation(frm, dsCriteria, Identity);
	}

	public int UpdatePassageNote(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdatePassageNote(frm, ref ds);
	}

	public DataSet OpenTerminalArea(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenTerminalArea(frm);
	}

	public int UpdateTerminalArea(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateTerminalArea(frm, ref ds);
	}

	public DataSet OpenTerminalLocation(ILVisionForm frm, int TerminalAreaID, int TransportMeanTypeID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenTerminalLocation(frm, TerminalAreaID, TransportMeanTypeID);
	}

	public DataSet OpenTerminalLocation(ILVisionForm frm, int id)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenTerminalLocation(frm, id);
	}

	public int UpdateTerminalLocation(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateTerminalLocation(frm, ref ds);
	}

	public DataSet OpenTransportMeanLocation(ILVisionForm frm, int LocationTransportMeanTypeID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenTransportMeanLocation(frm, LocationTransportMeanTypeID);
	}

	public DataSet OpenTransportMeanLocationByPassageNoteID(ILVisionForm frm, int PassageNoteID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenTransportMeanLocationByPassageNoteID(frm, PassageNoteID);
	}

	public int AssignTransportMeanLocation(ILVisionForm frm, int PassageNoteID, int TransportMeanID, int TerminalLocationID, DateTime StartTime, DateTime EndTime)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.AssignTransportMeanLocation(frm, PassageNoteID, TransportMeanID, TerminalLocationID, StartTime, EndTime);
	}

	public int ReleaseTransportMeanLocation(ILVisionForm frm, int PassageNoteID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.ReleaseTransportMeanLocation(frm, PassageNoteID);
	}

	public bool GetTerminalPointInfo(ILVisionForm frm, ref int TerminalPointID, ref int iPassageTypeLED, [Optional][DefaultParameterValue("")] ref string TerminalPoint)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.GetTerminalPointInfo(frm, ref TerminalPointID, ref iPassageTypeLED, ref TerminalPoint);
	}

	public void OpenPassageGuidelineDatasets(ILVisionForm frm, ref DataSet dsMemo, ref DataSet dsMemoLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenPassageGuidelineDatasets(frm, ref dsMemo, ref dsMemoLang);
	}

	public int UpdatePassageGuidelineDatasets(ILVisionForm frm, ref DataSet dsMemo, ref DataSet dsMemoLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdatePassageGuidelineDatasets(frm, ref dsMemo, ref dsMemoLang);
	}

	public DataSet OpenPassageNoteShip(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteShip(frm);
	}

	public DataSet OpenPassageNoteChecks(ILVisionForm frm, string strSmartCard)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteChecks(frm, strSmartCard);
	}

	public DataSet OpenServiceType(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenServiceType(frm);
	}

	public int UpdateServiceType(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateServiceType(frm, ref ds);
	}

	public DataSet OpenLogBookStatementStatus(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenLogBookStatementStatus(frm);
	}

	public int UpdateLogBookStatementStatus(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateLogBookStatementStatus(frm, ref ds);
	}

	public void OpenLogBookFactGroupDatasets(ILVisionForm frm, ref DataSet dsGroup, ref DataSet dsGroupLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenLogBookFactGroupDatasets(frm, ref dsGroup, ref dsGroupLang);
	}

	public int UpdateLogBookFactGroupDatasets(ILVisionForm frm, ref DataSet dsGroup, ref DataSet dsGroupLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateLogBookFactGroupDatasets(frm, ref dsGroup, ref dsGroupLang);
	}

	public bool IsProvidedServiceUsed(ILVisionForm frm, int ServiceID, string xValue = "")
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.IsProvidedServiceUsed(frm, ServiceID, xValue);
	}

	public DataSet OpenProvidedServices(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenProvidedServices(frm);
	}

	public int UpdateProvidedServices(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateProvidedServices(frm, ref ds);
	}

	public void OpenProvidedServicesDatasets(ILVisionForm frm, int id, ref DataSet dsService, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenProvidedServicesDatasets(frm, id, ref dsService, ref dsLabel, ref dsList, ref dsListValue);
	}

	public int UpdateProvidedServicesDatasets(ILVisionForm frm, ref DataSet dsService, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateProvidedServicesDatasets(frm, ref dsService, ref dsLabel, ref dsList, ref dsListValue);
	}

	public DataSet OpenLogBookFactGroups(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenLogBookFactGroups(frm);
	}

	public DataSet OpenLogBookFacts(ILVisionForm frm, int GroupID = 0)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenLogBookFacts(frm, GroupID);
	}

	public int UpdateLogBookFacts(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateLogBookFacts(frm, ref ds);
	}

	public void OpenLogBookFactDatasets(ILVisionForm frm, int id, ref DataSet dsLogBookFact, ref DataSet dsLogBookFactLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenLogBookFactDatasets(frm, id, ref dsLogBookFact, ref dsLogBookFactLang);
	}

	public int UpdateLogBookFactDatasets(ILVisionForm frm, ref DataSet dsLogBookFact, ref DataSet dsLogBookFactLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateLogBookFactDatasets(frm, ref dsLogBookFact, ref dsLogBookFactLang);
	}

	public bool IsControlActivityUsed(ILVisionForm frm, int ActivityID, string xValue = "")
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.IsControlActivityUsed(frm, ActivityID, xValue);
	}

	public DataSet OpenControlActivities(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenControlActivities(frm);
	}

	public int UpdateControlActivities(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateControlActivities(frm, ref ds);
	}

	public void OpenControlActivitiesDatasets(ILVisionForm frm, int id, ref DataSet dsActivity, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenControlActivitiesDatasets(frm, id, ref dsActivity, ref dsLabel, ref dsList, ref dsListValue);
	}

	public int UpdateControlActivitiesDatasets(ILVisionForm frm, ref DataSet dsActivity, ref DataSet dsLabel, ref DataSet dsList, ref DataSet dsListValue)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateControlActivitiesDatasets(frm, ref dsActivity, ref dsLabel, ref dsList, ref dsListValue);
	}

	public void OpenLogBookStatementDatasets(ILVisionForm frm, int PassageNoteID, ref DataSet dsLogBookStatements, ref DataSet dsLogBookStatementDetails)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenLogBookStatementDatasets(frm, PassageNoteID, ref dsLogBookStatements, ref dsLogBookStatementDetails);
	}

	public int UpdateServiceOrder(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateServiceOrder(frm, ref ds);
	}

	public DataSet SearchServiceOrder(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchServiceOrder(frm, dsCriteria, Identity);
	}

	public void OpenServiceOrderDatasets(int PassageNoteID, ILVisionForm frm, ref DataSet dsServiceOrder, ref DataSet dsServiceOrderDetails)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenServiceOrderDatasets(PassageNoteID, frm, ref dsServiceOrder, ref dsServiceOrderDetails);
	}

	public void OpenServiceOrderDatasets(ILVisionForm frm, int id, ref DataSet dsServiceOrder, ref DataSet dsServiceOrderDetails)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenServiceOrderDatasets(frm, id, ref dsServiceOrder, ref dsServiceOrderDetails);
	}

	public int UpdateServiceOrderDatasets(ILVisionForm frm, ref DataSet dsServiceOrder, ref DataSet dsServiceOrderDetails)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateServiceOrderDatasets(frm, ref dsServiceOrder, ref dsServiceOrderDetails);
	}

	public DataSet OpenProvidedServiceList(ILVisionForm frm, int ServiceID)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenProvidedServiceList(frm, ServiceID);
	}

	public DataSet OpenPassageNoteByTransportMeanType(ILVisionForm frm, string TransportMeanType, int LogisticSiteID, string code)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNoteByTransportMeanType(frm, TransportMeanType, LogisticSiteID, code);
	}

	public DataSet OpenPassageNote(ILVisionForm frm, string code = "")
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageNote(frm, code);
	}

	public DataSet OpenSecurityCard(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenSecurityCard(frm);
	}

	public DataSet OpenSecurityCard(ILVisionForm frm, int id)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenSecurityCard(frm, id);
	}

	public DataSet OpenSecurityCard(ILVisionForm frm, string xCode)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenSecurityCard(frm, xCode);
	}

	public int UpdateSecurityCard(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateSecurityCard(frm, ref ds);
	}

	public DataSet SearchSecurityCard(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchSecurityCard(frm, dsCriteria, Identity);
	}

	public DataSet OpenHazardClass(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenHazardClass(frm);
	}

	public void OpenHazardClassDatasets(ILVisionForm frm, ref DataSet dsHazardClass, ref DataSet dsHazardClassLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenHazardClassDatasets(frm, ref dsHazardClass, ref dsHazardClassLang);
	}

	public int UpdateHazardClassDatasets(ILVisionForm frm, ref DataSet dsHazardClass, ref DataSet dsHazardClassLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateHazardClassDatasets(frm, ref dsHazardClass, ref dsHazardClassLang);
	}

	public DataSet OpenHazardClassification(ILVisionForm frm)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenHazardClassification(frm);
	}

	public void OpenHazardClassificationDatasets(ILVisionForm frm, int id, ref DataSet dsHazardClassification, ref DataSet dsHazardClassificationLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		gate.OpenHazardClassificationDatasets(frm, id, ref dsHazardClassification, ref dsHazardClassificationLang);
	}

	public int UpdateHazardClassificationDatasets(ILVisionForm frm, ref DataSet dsHazardClassification, ref DataSet dsHazardClassificationLang)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateHazardClassificationDatasets(frm, ref dsHazardClassification, ref dsHazardClassificationLang);
	}

	public DataSet SearchHazardClassification(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchHazardClassification(frm, dsCriteria, Identity);
	}

	public int UpdateHazardClassification(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdateHazardClassification(frm, ref ds);
	}

	public DataSet SearchGateLog(ILVisionForm frm, DataSet dsCriteria, string Identity)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.SearchGateLog(frm, dsCriteria, Identity);
	}

	public DataSet OpenPassageBookParameters(ILVisionForm frm, int Year)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.OpenPassageBookParameters(frm, Year);
	}

	public int UpdatePassageBookParameters(ILVisionForm frm, ref DataSet ds)
	{
		object oArgs = null;
		IGate gate = (IGate)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.GATE, ref oArgs);
		return gate.UpdatePassageBookParameters(frm, ref ds);
	}
}
