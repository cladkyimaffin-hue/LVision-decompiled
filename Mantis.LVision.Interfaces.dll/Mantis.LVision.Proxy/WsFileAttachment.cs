using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsFileAttachment
{
	public bool OpenAttachmentGroupDatasets(ref int AttachmentGroupID, ref DataSet dsAttachmentGroup, ref DataSet dsAttachmentGroupByFrm, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentGroupDatasets(ref AttachmentGroupID, ref dsAttachmentGroup, ref dsAttachmentGroupByFrm, frm);
	}

	public int UpdateAttachmentGroupDatasets(ref DataSet dsAttachmentGroup, ref DataSet dsAttachmentGroupByFrm, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.UpdateAttachmentGroupDatasets(ref dsAttachmentGroup, ref dsAttachmentGroupByFrm, frm);
	}

	public DataSet OpenAttachmentType(ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentType(frm);
	}

	public DataSet OpenAttachmentGroupByFrm(ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentGroupByFrm(frm);
	}

	public int UpdateAttachmentGroupByFrm(DataSet dsAttachmentGroupByFrm, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.UpdateAttachmentGroup(dsAttachmentGroupByFrm, frm);
	}

	public DataSet OpenFormsAttachments(ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenFormsAttachments(frm);
	}

	public DataSet OpenFormsAttachments(int FormID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenFormsAttachments(FormID, frm);
	}

	public DataSet OpenFormsAttachmentsInfo(int FormID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenFormsAttachmentsInfo(FormID, frm);
	}

	public DataSet OpenAttachmentGroup(ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentGroup(frm);
	}

	public DataSet OpenAttachmentGroup(string Identity, DataSet Criteria, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentGroup(Identity, Criteria, frm);
	}

	public int UpdateAttachmentGroup(DataSet dsAttachmentGroup, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.UpdateAttachmentGroup(dsAttachmentGroup, frm);
	}

	public DataSet OpenAttachment(ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachment(frm);
	}

	public DataSet OpenAttachment(int ID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachment(ID, frm);
	}

	public DataSet OpenAttachment(int FormID, int OriginRecordID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachment(FormID, OriginRecordID, frm);
	}

	public DataSet OpenAttachmentInfo(int FormID, int OriginRecordID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachmentInfo(FormID, OriginRecordID, frm);
	}

	public DataSet OpenAttachment(int FormID, int OriginRecordID, int AttachmentGroupID, int MemoLanguageID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.OpenAttachment(FormID, OriginRecordID, AttachmentGroupID, MemoLanguageID, frm);
	}

	public bool IsFormInAttachment(int FormID, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.IsFormInAttachment(FormID, frm);
	}

	public int UpdateAttachment(DataSet dsAttachment, ILVisionForm frm)
	{
		object oArgs = null;
		IFileAttachments fileAttachments = (IFileAttachments)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.FILEATTACHMENTS, ref oArgs);
		return fileAttachments.UpdateAttachment(dsAttachment, frm);
	}
}
