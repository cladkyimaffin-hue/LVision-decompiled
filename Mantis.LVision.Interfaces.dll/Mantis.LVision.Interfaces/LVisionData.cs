using System;
using System.Diagnostics;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LVisionData : ILVisionForm
{
	private string m_ConnectionString;

	private int m_LanguageID;

	private string m_UserName;

	private int m_UserID;

	private int m_DomainID;

	private int m_LogisticSiteID;

	private int m_DebugLevel;

	private int m_CurrentID;

	private int m_DataBaseType;

	private int m_MetricSystemID;

	private string m_ExecutablePath;

	private string m_DatasetPath;

	private int[] m_MultipleIDs;

	private bool m_Local;

	private int m_SessionID;

	private string m_RemoteMachine;

	private string m_RemoteTcpPort;

	private int[] m_DepositorAccess;

	private int[] m_LogisticSiteAccess;

	private int m_LogisticUnitID;

	private int m_EmployeeID;

	private int m_MaxRecords;

	private bool m_isOverride;

	private bool m_ShowMaximized;

	private int m_DataBaseVersionMajor;

	private int m_DataBaseVersionMinor;

	private CParameters m_Parameters;

	[NonSerialized]
	private LVisionInfo m_Info;

	private ILVisionForm.OnProgressEventHandler m_Progress;

	public LVisionInfo Info
	{
		[DebuggerStepThrough]
		get
		{
			return m_Info;
		}
		[DebuggerStepThrough]
		set
		{
			m_Info = value;
		}
	}

	public bool ShowMaximized
	{
		[DebuggerStepThrough]
		get
		{
			return m_ShowMaximized;
		}
		[DebuggerStepThrough]
		set
		{
			m_ShowMaximized = value;
		}
	}

	public bool isOverride
	{
		[DebuggerStepThrough]
		get
		{
			return m_isOverride;
		}
		[DebuggerStepThrough]
		set
		{
			m_isOverride = value;
		}
	}

	public int MaxRecords
	{
		[DebuggerStepThrough]
		get
		{
			return m_MaxRecords;
		}
		[DebuggerStepThrough]
		set
		{
			m_MaxRecords = value;
		}
	}

	public int LogisticUnitID
	{
		[DebuggerStepThrough]
		get
		{
			return m_LogisticUnitID;
		}
		[DebuggerStepThrough]
		set
		{
			m_LogisticUnitID = value;
		}
	}

	public string RemoteMachine
	{
		[DebuggerStepThrough]
		get
		{
			return m_RemoteMachine;
		}
		[DebuggerStepThrough]
		set
		{
			m_RemoteMachine = value;
		}
	}

	public string RemoteTcpPort
	{
		[DebuggerStepThrough]
		get
		{
			return m_RemoteTcpPort;
		}
		[DebuggerStepThrough]
		set
		{
			m_RemoteTcpPort = value;
		}
	}

	public int SessionID
	{
		[DebuggerStepThrough]
		get
		{
			return m_SessionID;
		}
		[DebuggerStepThrough]
		set
		{
			m_SessionID = value;
		}
	}

	public bool Local
	{
		[DebuggerStepThrough]
		get
		{
			return m_Local;
		}
		[DebuggerStepThrough]
		set
		{
			m_Local = value;
		}
	}

	public int[] MultipleIDs
	{
		[DebuggerStepThrough]
		get
		{
			return m_MultipleIDs;
		}
		[DebuggerStepThrough]
		set
		{
			m_MultipleIDs = value;
		}
	}

	public string DatasetPath
	{
		[DebuggerStepThrough]
		get
		{
			return m_DatasetPath;
		}
		[DebuggerStepThrough]
		set
		{
			m_DatasetPath = value;
		}
	}

	public string ExecutablePath
	{
		[DebuggerStepThrough]
		get
		{
			return m_ExecutablePath;
		}
		[DebuggerStepThrough]
		set
		{
			m_ExecutablePath = value;
		}
	}

	public int DataBaseType
	{
		[DebuggerStepThrough]
		get
		{
			return m_DataBaseType;
		}
		[DebuggerStepThrough]
		set
		{
			m_DataBaseType = value;
		}
	}

	public int CurrentID
	{
		[DebuggerStepThrough]
		get
		{
			return m_CurrentID;
		}
		[DebuggerStepThrough]
		set
		{
			m_CurrentID = value;
		}
	}

	public int MetricSystemID
	{
		[DebuggerStepThrough]
		get
		{
			return m_MetricSystemID;
		}
		[DebuggerStepThrough]
		set
		{
			m_MetricSystemID = value;
		}
	}

	public int DebugLevel
	{
		[DebuggerStepThrough]
		get
		{
			return m_DebugLevel;
		}
		[DebuggerStepThrough]
		set
		{
			m_DebugLevel = value;
		}
	}

	public int DomainID
	{
		[DebuggerStepThrough]
		get
		{
			return m_DomainID;
		}
		[DebuggerStepThrough]
		set
		{
			m_DomainID = value;
		}
	}

	public int LogisticSiteID
	{
		[DebuggerStepThrough]
		get
		{
			return m_LogisticSiteID;
		}
		[DebuggerStepThrough]
		set
		{
			m_LogisticSiteID = value;
		}
	}

	public int UserID
	{
		[DebuggerStepThrough]
		get
		{
			return m_UserID;
		}
		[DebuggerStepThrough]
		set
		{
			m_UserID = value;
		}
	}

	public string UserName
	{
		[DebuggerStepThrough]
		get
		{
			return m_UserName;
		}
		[DebuggerStepThrough]
		set
		{
			m_UserName = value;
		}
	}

	public string ConnectionString
	{
		[DebuggerStepThrough]
		get
		{
			return m_ConnectionString;
		}
		[DebuggerStepThrough]
		set
		{
			m_ConnectionString = value;
		}
	}

	public int LanguageID
	{
		[DebuggerStepThrough]
		get
		{
			return m_LanguageID;
		}
		[DebuggerStepThrough]
		set
		{
			m_LanguageID = value;
		}
	}

	public int DataBaseVersionMajor
	{
		[DebuggerStepThrough]
		get
		{
			return m_DataBaseVersionMajor;
		}
		[DebuggerStepThrough]
		set
		{
			m_DataBaseVersionMajor = value;
		}
	}

	public int DataBaseVersionMinor
	{
		[DebuggerStepThrough]
		get
		{
			return m_DataBaseVersionMinor;
		}
		[DebuggerStepThrough]
		set
		{
			m_DataBaseVersionMinor = value;
		}
	}

	public CParameters Parameters
	{
		[DebuggerStepThrough]
		get
		{
			return m_Parameters;
		}
		[DebuggerStepThrough]
		set
		{
			m_Parameters = value;
		}
	}

	public int[] DepositorAccess
	{
		[DebuggerStepThrough]
		get
		{
			return m_DepositorAccess;
		}
		[DebuggerStepThrough]
		set
		{
			m_DepositorAccess = value;
		}
	}

	public int[] LogisticSiteAccess
	{
		[DebuggerStepThrough]
		get
		{
			return m_LogisticSiteAccess;
		}
		[DebuggerStepThrough]
		set
		{
			m_LogisticSiteAccess = value;
		}
	}

	public int EmployeeID
	{
		[DebuggerStepThrough]
		get
		{
			return m_EmployeeID;
		}
		[DebuggerStepThrough]
		set
		{
			m_EmployeeID = value;
		}
	}

	public ILVisionForm.OnProgressEventHandler Progress
	{
		[DebuggerStepThrough]
		get
		{
			return m_Progress;
		}
		[DebuggerStepThrough]
		set
		{
			m_Progress = value;
		}
	}

	public LVisionData()
	{
		m_DebugLevel = 0;
		m_MetricSystemID = 1;
		m_MultipleIDs = null;
		m_Local = false;
		m_MaxRecords = 0;
		m_isOverride = false;
		m_ShowMaximized = false;
		m_Parameters = new CParameters();
		m_Info = new LVisionInfo();
	}

	public void AssignPropertiesToForm(ILVisionForm destination, ILVisionForm source)
	{
		if (source.Info != null)
		{
			destination.Info = source.Info.Copy();
		}
		else
		{
			destination.Info = new LVisionInfo();
		}
		destination.ConnectionString = source.ConnectionString;
		destination.LanguageID = source.LanguageID;
		destination.DomainID = source.DomainID;
		destination.UserID = source.UserID;
		destination.UserName = source.UserName;
		destination.DataBaseType = source.DataBaseType;
		destination.MetricSystemID = source.MetricSystemID;
		destination.ExecutablePath = source.ExecutablePath;
		destination.DebugLevel = source.DebugLevel;
		destination.DatasetPath = source.DatasetPath;
		destination.Local = source.Local;
		destination.Parameters = source.Parameters;
		destination.SessionID = source.SessionID;
		destination.RemoteMachine = source.RemoteMachine;
		destination.RemoteTcpPort = source.RemoteTcpPort;
		destination.DepositorAccess = source.DepositorAccess;
		destination.LogisticSiteAccess = source.LogisticSiteAccess;
		destination.LogisticUnitID = source.LogisticUnitID;
		destination.EmployeeID = source.EmployeeID;
		destination.LogisticSiteID = source.LogisticSiteID;
		destination.Progress = source.Progress;
		destination.MaxRecords = source.MaxRecords;
		destination.ShowMaximized = source.ShowMaximized;
		destination.DataBaseVersionMajor = source.DataBaseVersionMajor;
		destination.DataBaseVersionMinor = source.DataBaseVersionMinor;
	}

	void ILVisionForm.AssignPropertiesToForm(ILVisionForm destination, ILVisionForm source)
	{
		//ILSpy generated this explicit interface implementation from .override directive in AssignPropertiesToForm
		this.AssignPropertiesToForm(destination, source);
	}
}
