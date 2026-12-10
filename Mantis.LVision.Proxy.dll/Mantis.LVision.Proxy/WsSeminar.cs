using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsSeminar
{
	public string GetSeminarCode(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.GetSeminarCode(frm);
	}

	public bool OpenSeminarDatasets(ref int SeminarID, ref DataSet dsSeminar, ref DataSet dsParticipants, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminarDatasets(SeminarID, ref dsSeminar, ref dsParticipants, frm);
	}

	public int UpdateSeminarDatasets(ref DataSet dsSeminar, ref DataSet dsParticipants, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateSeminarDatasets(ref dsSeminar, ref dsParticipants, frm);
	}

	public DataSet OpenSeminarCategory(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminarCategory(frm);
	}

	public int UpdateSeminarCategory(DataSet dsSeminarCategory, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateSeminarCategory(dsSeminarCategory, frm);
	}

	public DataSet OpenSeminarOrganizer(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminarOrganizer(frm);
	}

	public int UpdateSeminarOrganizer(DataSet dsSeminarOrganizer, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateSeminarOrganizer(dsSeminarOrganizer, frm);
	}

	public DataSet OpenSeminarStatus(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminarStatus(frm);
	}

	public int UpdateSeminarStatus(DataSet dsSeminarStatus, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateSeminarStatus(dsSeminarStatus, frm);
	}

	public DataSet OpenTaxCode(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenTaxCode(frm);
	}

	public int UpdateTaxCode(DataSet dsTaxCode, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateTaxCode(dsTaxCode, frm);
	}

	public DataSet OpenSeminars(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminars(frm);
	}

	public DataSet OpenSeminars(int Code, int SeminarCategoryID, int SeminarStatus, int StartDateTime, int EndDateTime, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminars(Code, SeminarCategoryID, SeminarStatus, StartDateTime, EndDateTime, frm);
	}

	public DataSet OpenSeminars(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminars(ID, frm);
	}

	public DataSet OpenSeminars(DataSet dsCriteria, string Identity, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenSeminars(dsCriteria, Identity, frm);
	}

	public int UpdateSeminars(DataSet dsSeminar, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateSeminars(dsSeminar, frm);
	}

	public DataSet OpenParticipantsBySeminar(ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenParticipantsBySeminar(frm);
	}

	public DataSet OpenParticipantsBySeminar(string ids, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.OpenParticipantsBySeminar(ids, frm);
	}

	public int UpdateParticipantsBySeminar(DataSet dsParticipantsBySeminar, ILVisionForm frm)
	{
		object oArgs = null;
		ISeminars seminars = (ISeminars)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.SEMINARS, ref oArgs);
		return seminars.UpdateParticipantsBySeminar(dsParticipantsBySeminar, frm);
	}
}
