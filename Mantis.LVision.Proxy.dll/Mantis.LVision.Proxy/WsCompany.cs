using System.Data;
using Mantis.LVision.DBAccess.Interfaces;
using Mantis.LVision.Interfaces;

namespace Mantis.LVision.Proxy;

public class WsCompany
{
	public DataSet SearchCompany(ILVisionForm frm, DataSet dsCriteria, string Identity, string ExtraFields = null, string ExtraFrom = null, string ExtraWhere = null)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.SearchCompany(frm, dsCriteria, Identity, ExtraFields, ExtraFrom, ExtraWhere);
		}
		DataSet result = default;
		return result;
	}

	public DataSet[] OpenCompanyDataSets(int id, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		return company.OpenCompanyDataSets(id, frm);
	}

	public int UpdateCompanyDatasets(ref DataSet dsCompany, ref DataSet dsCarrierAccount, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs))?.UpdateCompanyDatasets(ref dsCompany, ref dsCarrierAccount, frm) ?? num;
	}

	public DataSet Open(ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.Open(frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet Open(int id, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.Open(id, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet Open(string strText, Paging pageing, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.Open(strText, pageing, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet Open(string strText, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.Open(strText, frm);
		}
		DataSet result = default;
		return result;
	}

	public int UpdateCompany(ref DataSet ds, ILVisionForm frm)
	{
		object oArgs = null;
		int num = default;
		return ((ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs))?.UpdateCompany(ref ds, frm) ?? num;
	}

	public DataSet OpenCompanybyCode(string Code, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.OpenCompanyByCode(Code, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCompanybyFullName(string FullName, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.OpenCompanyByFullName(FullName, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCompanybyFullNameLike(string strLike, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.OpenCompanyByFullNameLike(strLike, frm);
		}
		DataSet result = default;
		return result;
	}

	public DataSet OpenCompanybyCodeAndFullNameLike(string strLike, ILVisionForm frm)
	{
		object oArgs = null;
		ICompany company = (ICompany)modDebug.ExecuteDebug(frm, modDebug.enmExecDLL.COMPANY, ref oArgs);
		if (company != null)
		{
			return company.OpenCompanyByCodeandFullNameLike(strLike, frm);
		}
		DataSet result = default;
		return result;
	}
}
