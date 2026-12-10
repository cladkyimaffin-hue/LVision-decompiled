using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Telerik.WinControls.UI;

namespace LVMain;

public class frmAbout : LVBasicForm
{
	public class ListViewItemComparer : IComparer
	{
		private int m_Col;

		private bool m_IsAscending;

		public ListViewItemComparer()
		{
			m_IsAscending = true;
			m_Col = 0;
			m_IsAscending = true;
		}

		public ListViewItemComparer(int column, bool ascending = true)
		{
			m_IsAscending = true;
			if (column < 0)
			{
				m_IsAscending = false;
			}
			else
			{
				m_IsAscending = ascending;
			}
			m_Col = checked(Math.Abs(column) - 1);
		}

		public int Compare(object x, object y)
		{
			int num = string.Compare(((ListViewItem)x).SubItems[m_Col].Text, ((ListViewItem)y).SubItems[m_Col].Text);
			if (m_IsAscending)
			{
				return num;
			}
			return checked(-num);
		}

		int IComparer.Compare(object x, object y)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Compare
			return this.Compare(x, y);
		}
	}

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppTitleLabel")]
	private System.Windows.Forms.Label _AppTitleLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppDescriptionLabel")]
	private System.Windows.Forms.Label _AppDescriptionLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppVersionLabel")]
	private System.Windows.Forms.Label _AppVersionLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppDateLabel")]
	private System.Windows.Forms.Label _AppDateLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ImagePictureBox")]
	private PictureBox _ImagePictureBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppExpireDateLabel")]
	private System.Windows.Forms.Label _AppExpireDateLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppMaxUsersLabel")]
	private System.Windows.Forms.Label _AppMaxUsersLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppCopyrightLabel")]
	private System.Windows.Forms.Label _AppCopyrightLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SystemInfoButton")]
	private RadButton _SystemInfoButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OKButton")]
	private RadButton _OKButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ApplicationPageView")]
	private RadPageView _ApplicationPageView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AboutPage")]
	private RadPageViewPage _AboutPage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ApplicationPage")]
	private RadPageViewPage _ApplicationPage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AssembliesPage")]
	private RadPageViewPage _AssembliesPage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AssemblyDetailsPage")]
	private RadPageViewPage _AssemblyDetailsPage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AppInfoListView")]
	private ListView _AppInfoListView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colKey")]
	private ColumnHeader _colKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colValue")]
	private ColumnHeader _colValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AssemblyInfoListView")]
	private ListView _AssemblyInfoListView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colAssemblyName")]
	private ColumnHeader _colAssemblyName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colAssemblyVersion")]
	private ColumnHeader _colAssemblyVersion;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colAssemblyBuilt")]
	private ColumnHeader _colAssemblyBuilt;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colAssemblyCodeBase")]
	private ColumnHeader _colAssemblyCodeBase;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AssemblyDetailsListView")]
	private ListView _AssemblyDetailsListView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader1")]
	private ColumnHeader _ColumnHeader1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader2")]
	private ColumnHeader _ColumnHeader2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("AssemblyNamesComboBox")]
	private ComboBox _AssemblyNamesComboBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("appkeytxt")]
	private TextBox _appkeytxt;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mantisLogo")]
	private PictureBox _mantisLogo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lnkEmailValue")]
	private LinkLabel _lnkEmailValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lnkURLValue")]
	private LinkLabel _lnkURLValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFaxValue")]
	private System.Windows.Forms.Label _lblFaxValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTelephoneValue")]
	private System.Windows.Forms.Label _lblTelephoneValue;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblEmail")]
	private System.Windows.Forms.Label _lblEmail;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblURL")]
	private System.Windows.Forms.Label _lblURL;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFax")]
	private System.Windows.Forms.Label _lblFax;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTelephone")]
	private System.Windows.Forms.Label _lblTelephone;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("SplitContainer1")]
	private SplitContainer _SplitContainer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadSeparator1")]
	private RadSeparator _RadSeparator1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("linkEmail2Value")]
	private LinkLabel _linkEmail2Value;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblEmailSupport")]
	private System.Windows.Forms.Label _lblEmailSupport;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LvPanelControl1")]
	private LVPanelControl _LvPanelControl1;

	private bool m_IsPainted;

	private string m_EntryAssemblyName;

	private string m_CallingAssemblyName;

	private string m_ExecutingAssemblyName;

	private Assembly m_EntryAssembly;

	private NameValueCollection m_EntryAssemblyAttribCollection;

	private int m_MaxUsers;

	private string m_ProductKey;

	private string m_ExpireDate;

	private string m_Company;

	protected virtual System.Windows.Forms.Label AppTitleLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppTitleLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppTitleLabel = value;
		}
	}

	protected virtual System.Windows.Forms.Label AppDescriptionLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppDescriptionLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppDescriptionLabel = value;
		}
	}

	protected virtual System.Windows.Forms.Label AppVersionLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppVersionLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppVersionLabel = value;
		}
	}

	protected virtual System.Windows.Forms.Label AppDateLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppDateLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppDateLabel = value;
		}
	}

	protected virtual PictureBox ImagePictureBox
	{
		[CompilerGenerated]
		get
		{
			return _ImagePictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ImagePictureBox = value;
		}
	}

	internal virtual System.Windows.Forms.Label AppExpireDateLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppExpireDateLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppExpireDateLabel = value;
		}
	}

	internal virtual System.Windows.Forms.Label AppMaxUsersLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppMaxUsersLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppMaxUsersLabel = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual System.Windows.Forms.Label AppCopyrightLabel
	{
		[CompilerGenerated]
		get
		{
			return _AppCopyrightLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppCopyrightLabel = value;
		}
	}

	internal virtual RadButton SystemInfoButton
	{
		[CompilerGenerated]
		get
		{
			return _SystemInfoButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = SysInfoButton_Click;
			RadButton radButton = _SystemInfoButton;
			if (radButton != null)
			{
				radButton.Click -= value2;
			}
			_SystemInfoButton = value;
			radButton = _SystemInfoButton;
			if (radButton != null)
			{
				radButton.Click += value2;
			}
		}
	}

	internal virtual RadButton OKButton
	{
		[CompilerGenerated]
		get
		{
			return _OKButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OKButton = value;
		}
	}

	internal virtual RadPageView ApplicationPageView
	{
		[CompilerGenerated]
		get
		{
			return _ApplicationPageView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ApplicationPageView_SelectedPageChanged;
			RadPageView radPageView = _ApplicationPageView;
			if (radPageView != null)
			{
				radPageView.SelectedPageChanged -= value2;
			}
			_ApplicationPageView = value;
			radPageView = _ApplicationPageView;
			if (radPageView != null)
			{
				radPageView.SelectedPageChanged += value2;
			}
		}
	}

	internal virtual RadPageViewPage AboutPage
	{
		[CompilerGenerated]
		get
		{
			return _AboutPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AboutPage = value;
		}
	}

	internal virtual RadPageViewPage ApplicationPage
	{
		[CompilerGenerated]
		get
		{
			return _ApplicationPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ApplicationPage = value;
		}
	}

	internal virtual RadPageViewPage AssembliesPage
	{
		[CompilerGenerated]
		get
		{
			return _AssembliesPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AssembliesPage = value;
		}
	}

	internal virtual RadPageViewPage AssemblyDetailsPage
	{
		[CompilerGenerated]
		get
		{
			return _AssemblyDetailsPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AssemblyDetailsPage = value;
		}
	}

	internal virtual ListView AppInfoListView
	{
		[CompilerGenerated]
		get
		{
			return _AppInfoListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AppInfoListView = value;
		}
	}

	internal virtual ColumnHeader colKey
	{
		[CompilerGenerated]
		get
		{
			return _colKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colKey = value;
		}
	}

	internal virtual ColumnHeader colValue
	{
		[CompilerGenerated]
		get
		{
			return _colValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colValue = value;
		}
	}

	internal virtual ListView AssemblyInfoListView
	{
		[CompilerGenerated]
		get
		{
			return _AssemblyInfoListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = AssemblyInfoListView_DoubleClick;
			ColumnClickEventHandler value3 = AssemblyInfoListView_ColumnClick;
			ListView listView = _AssemblyInfoListView;
			if (listView != null)
			{
				listView.DoubleClick -= value2;
				listView.ColumnClick -= value3;
			}
			_AssemblyInfoListView = value;
			listView = _AssemblyInfoListView;
			if (listView != null)
			{
				listView.DoubleClick += value2;
				listView.ColumnClick += value3;
			}
		}
	}

	internal virtual ColumnHeader colAssemblyName
	{
		[CompilerGenerated]
		get
		{
			return _colAssemblyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAssemblyName = value;
		}
	}

	internal virtual ColumnHeader colAssemblyVersion
	{
		[CompilerGenerated]
		get
		{
			return _colAssemblyVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAssemblyVersion = value;
		}
	}

	internal virtual ColumnHeader colAssemblyBuilt
	{
		[CompilerGenerated]
		get
		{
			return _colAssemblyBuilt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAssemblyBuilt = value;
		}
	}

	internal virtual ColumnHeader colAssemblyCodeBase
	{
		[CompilerGenerated]
		get
		{
			return _colAssemblyCodeBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAssemblyCodeBase = value;
		}
	}

	internal virtual ListView AssemblyDetailsListView
	{
		[CompilerGenerated]
		get
		{
			return _AssemblyDetailsListView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_AssemblyDetailsListView = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader1
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader1 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader2
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader2 = value;
		}
	}

	internal virtual ComboBox AssemblyNamesComboBox
	{
		[CompilerGenerated]
		get
		{
			return _AssemblyNamesComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = AssemblyNamesComboBox_SelectedIndexChanged;
			ComboBox comboBox = _AssemblyNamesComboBox;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_AssemblyNamesComboBox = value;
			comboBox = _AssemblyNamesComboBox;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox appkeytxt
	{
		[CompilerGenerated]
		get
		{
			return _appkeytxt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_appkeytxt = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label10
	{
		[CompilerGenerated]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label9
	{
		[CompilerGenerated]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label8
	{
		[CompilerGenerated]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label7
	{
		[CompilerGenerated]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual PictureBox mantisLogo
	{
		[CompilerGenerated]
		get
		{
			return _mantisLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_mantisLogo = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[CompilerGenerated]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual LinkLabel lnkEmailValue
	{
		[CompilerGenerated]
		get
		{
			return _lnkEmailValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkEmailValue_LinkClicked;
			LinkLabel linkLabel = _lnkEmailValue;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_lnkEmailValue = value;
			linkLabel = _lnkEmailValue;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkURLValue
	{
		[CompilerGenerated]
		get
		{
			return _lnkURLValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkURLValue_LinkClicked;
			LinkLabel linkLabel = _lnkURLValue;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_lnkURLValue = value;
			linkLabel = _lnkURLValue;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label lblFaxValue
	{
		[CompilerGenerated]
		get
		{
			return _lblFaxValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFaxValue = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblTelephoneValue
	{
		[CompilerGenerated]
		get
		{
			return _lblTelephoneValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTelephoneValue = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label19
	{
		[CompilerGenerated]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label18
	{
		[CompilerGenerated]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
	{
		[CompilerGenerated]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label16
	{
		[CompilerGenerated]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblEmail
	{
		[CompilerGenerated]
		get
		{
			return _lblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmail = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblURL
	{
		[CompilerGenerated]
		get
		{
			return _lblURL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblURL = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblFax
	{
		[CompilerGenerated]
		get
		{
			return _lblFax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFax = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblTelephone
	{
		[CompilerGenerated]
		get
		{
			return _lblTelephone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTelephone = value;
		}
	}

	internal virtual SplitContainer SplitContainer1
	{
		[CompilerGenerated]
		get
		{
			return _SplitContainer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_SplitContainer1 = value;
		}
	}

	internal virtual RadSeparator RadSeparator1
	{
		[CompilerGenerated]
		get
		{
			return _RadSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadSeparator1 = value;
		}
	}

	public virtual LinkLabel linkEmail2Value
	{
		[CompilerGenerated]
		get
		{
			return _linkEmail2Value;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = linkEmail2Value_LinkClicked;
			LinkLabel linkLabel = _linkEmail2Value;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_linkEmail2Value = value;
			linkLabel = _linkEmail2Value;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label12
	{
		[CompilerGenerated]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblEmailSupport
	{
		[CompilerGenerated]
		get
		{
			return _lblEmailSupport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblEmailSupport = value;
		}
	}

	internal virtual LVPanelControl LvPanelControl1
	{
		[CompilerGenerated]
		get
		{
			return _LvPanelControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LvPanelControl1 = value;
		}
	}

	public bool IsEasy { get; set; }

	public Assembly AppEntryAssembly => m_EntryAssembly;

	public string AppTitle
	{
		get
		{
			return AppTitleLabel.Text;
		}
		set
		{
			AppTitleLabel.Text = value;
		}
	}

	public string AppDescription
	{
		get
		{
			return AppDescriptionLabel.Text;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				AppDescriptionLabel.Visible = false;
				return;
			}
			AppDescriptionLabel.Visible = true;
			AppDescriptionLabel.Text = value;
		}
	}

	public string AppVersion
	{
		get
		{
			return AppVersionLabel.Text;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				AppVersionLabel.Visible = false;
				return;
			}
			AppVersionLabel.Visible = true;
			AppVersionLabel.Text = value;
		}
	}

	public string AppCopyright
	{
		get
		{
			return AppCopyrightLabel.Text;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				AppCopyrightLabel.Visible = false;
				return;
			}
			AppCopyrightLabel.Visible = true;
			AppCopyrightLabel.Text = value;
		}
	}

	public Image AppImage
	{
		get
		{
			return ImagePictureBox.Image;
		}
		set
		{
			ImagePictureBox.Image = value;
		}
	}

	public string AppExpireDate
	{
		get
		{
			return m_ExpireDate;
		}
		set
		{
			m_ExpireDate = value;
		}
	}

	public string AppCompany
	{
		get
		{
			return m_Company;
		}
		set
		{
			m_Company = value;
		}
	}

	public int AppMaxUsers
	{
		get
		{
			return m_MaxUsers;
		}
		set
		{
			m_MaxUsers = value;
		}
	}

	public string AppKey
	{
		get
		{
			return m_ProductKey;
		}
		set
		{
			m_ProductKey = value;
		}
	}

	public frmAbout()
	{
		m_IsPainted = false;
		InitializeComponent();
		if ((object)m_EntryAssembly == null)
		{
			m_EntryAssembly = Assembly.GetEntryAssembly();
		}
		if ((object)m_EntryAssembly == null)
		{
			m_EntryAssembly = Assembly.GetExecutingAssembly();
		}
		m_ExecutingAssemblyName = Assembly.GetExecutingAssembly().GetName().Name;
		m_CallingAssemblyName = Assembly.GetCallingAssembly().GetName().Name;
		try
		{
			m_EntryAssemblyName = Assembly.GetEntryAssembly().GetName().Name;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LVMain.frmAbout));
		this._AppTitleLabel = new System.Windows.Forms.Label();
		this._AppDescriptionLabel = new System.Windows.Forms.Label();
		this._AppVersionLabel = new System.Windows.Forms.Label();
		this._AppDateLabel = new System.Windows.Forms.Label();
		this._ImagePictureBox = new System.Windows.Forms.PictureBox();
		this._AppExpireDateLabel = new System.Windows.Forms.Label();
		this._AppMaxUsersLabel = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._AppCopyrightLabel = new System.Windows.Forms.Label();
		this._SystemInfoButton = new Telerik.WinControls.UI.RadButton();
		this._OKButton = new Telerik.WinControls.UI.RadButton();
		this._ApplicationPageView = new Telerik.WinControls.UI.RadPageView();
		this._AboutPage = new Telerik.WinControls.UI.RadPageViewPage();
		this._RadSeparator1 = new Telerik.WinControls.UI.RadSeparator();
		this._SplitContainer1 = new System.Windows.Forms.SplitContainer();
		this._mantisLogo = new System.Windows.Forms.PictureBox();
		this._TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this._Label12 = new System.Windows.Forms.Label();
		this._lblEmailSupport = new System.Windows.Forms.Label();
		this._linkEmail2Value = new System.Windows.Forms.LinkLabel();
		this._lnkEmailValue = new System.Windows.Forms.LinkLabel();
		this._lnkURLValue = new System.Windows.Forms.LinkLabel();
		this._lblFaxValue = new System.Windows.Forms.Label();
		this._lblTelephoneValue = new System.Windows.Forms.Label();
		this._Label19 = new System.Windows.Forms.Label();
		this._Label18 = new System.Windows.Forms.Label();
		this._Label17 = new System.Windows.Forms.Label();
		this._Label16 = new System.Windows.Forms.Label();
		this._lblEmail = new System.Windows.Forms.Label();
		this._lblURL = new System.Windows.Forms.Label();
		this._lblFax = new System.Windows.Forms.Label();
		this._lblTelephone = new System.Windows.Forms.Label();
		this._Label10 = new System.Windows.Forms.Label();
		this._Label9 = new System.Windows.Forms.Label();
		this._Label8 = new System.Windows.Forms.Label();
		this._Label7 = new System.Windows.Forms.Label();
		this._Label6 = new System.Windows.Forms.Label();
		this._appkeytxt = new System.Windows.Forms.TextBox();
		this._ApplicationPage = new Telerik.WinControls.UI.RadPageViewPage();
		this._AppInfoListView = new System.Windows.Forms.ListView();
		this._colKey = new System.Windows.Forms.ColumnHeader();
		this._colValue = new System.Windows.Forms.ColumnHeader();
		this._AssembliesPage = new Telerik.WinControls.UI.RadPageViewPage();
		this._AssemblyInfoListView = new System.Windows.Forms.ListView();
		this._colAssemblyName = new System.Windows.Forms.ColumnHeader();
		this._colAssemblyVersion = new System.Windows.Forms.ColumnHeader();
		this._colAssemblyBuilt = new System.Windows.Forms.ColumnHeader();
		this._colAssemblyCodeBase = new System.Windows.Forms.ColumnHeader();
		this._AssemblyDetailsPage = new Telerik.WinControls.UI.RadPageViewPage();
		this._AssemblyDetailsListView = new System.Windows.Forms.ListView();
		this._ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		this._AssemblyNamesComboBox = new System.Windows.Forms.ComboBox();
		this._LvPanelControl1 = new Mantis.LVision.Win32.LVPanelControl();
		((System.ComponentModel.ISupportInitialize)this._ImagePictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._SystemInfoButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._OKButton).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._ApplicationPageView).BeginInit();
		this._ApplicationPageView.SuspendLayout();
		this._AboutPage.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._RadSeparator1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._SplitContainer1).BeginInit();
		this._SplitContainer1.Panel1.SuspendLayout();
		this._SplitContainer1.Panel2.SuspendLayout();
		this._SplitContainer1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._mantisLogo).BeginInit();
		this._TableLayoutPanel1.SuspendLayout();
		this._ApplicationPage.SuspendLayout();
		this._AssembliesPage.SuspendLayout();
		this._AssemblyDetailsPage.SuspendLayout();
		this._LvPanelControl1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this).BeginInit();
		base.SuspendLayout();
		this._AppTitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._AppTitleLabel.Location = new System.Drawing.Point(47, 7);
		this._AppTitleLabel.Name = "AppTitleLabel";
		this._AppTitleLabel.Size = new System.Drawing.Size(428, 19);
		this._AppTitleLabel.TabIndex = 2;
		this._AppTitleLabel.Text = "%title%";
		this._AppDescriptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppDescriptionLabel.Location = new System.Drawing.Point(47, 30);
		this._AppDescriptionLabel.Name = "AppDescriptionLabel";
		this._AppDescriptionLabel.Size = new System.Drawing.Size(428, 19);
		this._AppDescriptionLabel.TabIndex = 4;
		this._AppDescriptionLabel.Text = "%description%";
		this._AppVersionLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppVersionLabel.Location = new System.Drawing.Point(132, 84);
		this._AppVersionLabel.Name = "AppVersionLabel";
		this._AppVersionLabel.Size = new System.Drawing.Size(374, 18);
		this._AppVersionLabel.TabIndex = 5;
		this._AppVersionLabel.Text = "%version%";
		this._AppVersionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._AppDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppDateLabel.Location = new System.Drawing.Point(132, 102);
		this._AppDateLabel.Name = "AppDateLabel";
		this._AppDateLabel.Size = new System.Drawing.Size(374, 18);
		this._AppDateLabel.TabIndex = 8;
		this._AppDateLabel.Text = "%builddate%";
		this._AppDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._ImagePictureBox.Location = new System.Drawing.Point(3, 7);
		this._ImagePictureBox.Name = "ImagePictureBox";
		this._ImagePictureBox.Size = new System.Drawing.Size(32, 37);
		this._ImagePictureBox.TabIndex = 9;
		this._ImagePictureBox.TabStop = false;
		this._AppExpireDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppExpireDateLabel.Location = new System.Drawing.Point(132, 120);
		this._AppExpireDateLabel.Name = "AppExpireDateLabel";
		this._AppExpireDateLabel.Size = new System.Drawing.Size(374, 18);
		this._AppExpireDateLabel.TabIndex = 16;
		this._AppExpireDateLabel.Text = "%expiredate%";
		this._AppExpireDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._AppMaxUsersLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppMaxUsersLabel.Location = new System.Drawing.Point(132, 138);
		this._AppMaxUsersLabel.Name = "AppMaxUsersLabel";
		this._AppMaxUsersLabel.Size = new System.Drawing.Size(374, 18);
		this._AppMaxUsersLabel.TabIndex = 17;
		this._AppMaxUsersLabel.Text = "%maxusers%";
		this._AppMaxUsersLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label1.Location = new System.Drawing.Point(0, 84);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(127, 18);
		this._Label1.TabIndex = 19;
		this._Label1.Text = "Версия приложения";
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label2.Location = new System.Drawing.Point(0, 102);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(127, 18);
		this._Label2.TabIndex = 20;
		this._Label2.Text = "Дата сборки";
		this._Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label3.Location = new System.Drawing.Point(0, 120);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(127, 18);
		this._Label3.TabIndex = 21;
		this._Label3.Text = "Истечение лицензии";
		this._Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label4.Location = new System.Drawing.Point(0, 138);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(127, 18);
		this._Label4.TabIndex = 22;
		this._Label4.Text = "Кол-во пользователей";
		this._Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label5.Location = new System.Drawing.Point(0, 156);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(127, 19);
		this._Label5.TabIndex = 23;
		this._Label5.Text = "Ключ приложения";
		this._Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._AppCopyrightLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._AppCopyrightLabel.Location = new System.Drawing.Point(47, 53);
		this._AppCopyrightLabel.Name = "AppCopyrightLabel";
		this._AppCopyrightLabel.Size = new System.Drawing.Size(428, 19);
		this._AppCopyrightLabel.TabIndex = 24;
		this._AppCopyrightLabel.Text = "Copyright © %year%, %company%";
		this._SystemInfoButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._SystemInfoButton.Location = new System.Drawing.Point(385, 6);
		this._SystemInfoButton.Name = "SystemInfoButton";
		this._SystemInfoButton.Size = new System.Drawing.Size(127, 26);
		this._SystemInfoButton.TabIndex = 31;
		this._SystemInfoButton.Text = "Сведения о системе";
		this._OKButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._OKButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._OKButton.Location = new System.Drawing.Point(528, 6);
		this._OKButton.Name = "OKButton";
		this._OKButton.Size = new System.Drawing.Size(46, 26);
		this._OKButton.TabIndex = 32;
		this._OKButton.Text = "OK";
		this._ApplicationPageView.Controls.Add(this._AboutPage);
		this._ApplicationPageView.Controls.Add(this._ApplicationPage);
		this._ApplicationPageView.Controls.Add(this._AssembliesPage);
		this._ApplicationPageView.Controls.Add(this._AssemblyDetailsPage);
		this._ApplicationPageView.Dock = System.Windows.Forms.DockStyle.Fill;
		this._ApplicationPageView.ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.EqualSize;
		this._ApplicationPageView.Location = new System.Drawing.Point(5, 5);
		this._ApplicationPageView.Name = "ApplicationPageView";
		this._ApplicationPageView.Padding = new System.Windows.Forms.Padding(5);
		this._ApplicationPageView.SelectedPage = this._AboutPage;
		this._ApplicationPageView.ShowItemToolTips = false;
		this._ApplicationPageView.Size = new System.Drawing.Size(595, 372);
		this._ApplicationPageView.TabIndex = 17;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).StripButtons = Telerik.WinControls.UI.StripViewButtons.None;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemAlignment = Telerik.WinControls.UI.StripViewItemAlignment.Near;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemFitMode = Telerik.WinControls.UI.StripViewItemFitMode.None;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).StripAlignment = Telerik.WinControls.UI.StripViewAlignment.Left;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemDragMode = Telerik.WinControls.UI.PageViewItemDragMode.None;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemSpacing = 0;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemSizeMode = Telerik.WinControls.UI.PageViewItemSizeMode.EqualSize;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).ItemContentOrientation = Telerik.WinControls.UI.PageViewContentOrientation.Horizontal;
		((Telerik.WinControls.UI.RadPageViewStripElement)this._ApplicationPageView.GetChildAt(0)).Padding = new System.Windows.Forms.Padding(5);
		this._AboutPage.Controls.Add(this._RadSeparator1);
		this._AboutPage.Controls.Add(this._SplitContainer1);
		this._AboutPage.Controls.Add(this._Label10);
		this._AboutPage.Controls.Add(this._Label9);
		this._AboutPage.Controls.Add(this._Label8);
		this._AboutPage.Controls.Add(this._Label7);
		this._AboutPage.Controls.Add(this._Label6);
		this._AboutPage.Controls.Add(this._appkeytxt);
		this._AboutPage.Controls.Add(this._ImagePictureBox);
		this._AboutPage.Controls.Add(this._AppTitleLabel);
		this._AboutPage.Controls.Add(this._AppDescriptionLabel);
		this._AboutPage.Controls.Add(this._AppVersionLabel);
		this._AboutPage.Controls.Add(this._AppDateLabel);
		this._AboutPage.Controls.Add(this._AppCopyrightLabel);
		this._AboutPage.Controls.Add(this._AppExpireDateLabel);
		this._AboutPage.Controls.Add(this._Label5);
		this._AboutPage.Controls.Add(this._AppMaxUsersLabel);
		this._AboutPage.Controls.Add(this._Label4);
		this._AboutPage.Controls.Add(this._Label3);
		this._AboutPage.Controls.Add(this._Label1);
		this._AboutPage.Controls.Add(this._Label2);
		this._AboutPage.ItemSize = new System.Drawing.SizeF(101f, 28f);
		this._AboutPage.Location = new System.Drawing.Point(110, 10);
		this._AboutPage.Name = "AboutPage";
		this._AboutPage.Size = new System.Drawing.Size(475, 352);
		this._AboutPage.Text = "Информация";
		this._RadSeparator1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._RadSeparator1.Location = new System.Drawing.Point(0, 222);
		this._RadSeparator1.Name = "RadSeparator1";
		this._RadSeparator1.Size = new System.Drawing.Size(475, 10);
		this._RadSeparator1.TabIndex = 41;
		((Telerik.WinControls.UI.SeparatorElement)this._RadSeparator1.GetChildAt(0)).Enabled = true;
		this._SplitContainer1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
		this._SplitContainer1.IsSplitterFixed = true;
		this._SplitContainer1.Location = new System.Drawing.Point(0, 238);
		this._SplitContainer1.Name = "SplitContainer1";
		this._SplitContainer1.Panel1.Controls.Add(this._mantisLogo);
		this._SplitContainer1.Panel2.Controls.Add(this._TableLayoutPanel1);
		this._SplitContainer1.Size = new System.Drawing.Size(475, 114);
		this._SplitContainer1.SplitterDistance = 189;
		this._SplitContainer1.TabIndex = 40;
		this._mantisLogo.BackgroundImage = (System.Drawing.Image)resources.GetObject("mantisLogo.BackgroundImage");
		this._mantisLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._mantisLogo.Dock = System.Windows.Forms.DockStyle.Fill;
		this._mantisLogo.Location = new System.Drawing.Point(0, 0);
		this._mantisLogo.Name = "mantisLogo";
		this._mantisLogo.Size = new System.Drawing.Size(189, 114);
		this._mantisLogo.TabIndex = 38;
		this._mantisLogo.TabStop = false;
		this._TableLayoutPanel1.ColumnCount = 3;
		this._TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58f));
		this._TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15f));
		this._TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180f));
		this._TableLayoutPanel1.Controls.Add(this._Label12, 0, 6);
		this._TableLayoutPanel1.Controls.Add(this._lblEmailSupport, 0, 6);
		this._TableLayoutPanel1.Controls.Add(this._linkEmail2Value, 2, 6);
		this._TableLayoutPanel1.Controls.Add(this._lnkEmailValue, 2, 5);
		this._TableLayoutPanel1.Controls.Add(this._lnkURLValue, 2, 4);
		this._TableLayoutPanel1.Controls.Add(this._lblFaxValue, 2, 3);
		this._TableLayoutPanel1.Controls.Add(this._lblTelephoneValue, 2, 2);
		this._TableLayoutPanel1.Controls.Add(this._Label19, 1, 5);
		this._TableLayoutPanel1.Controls.Add(this._Label18, 1, 4);
		this._TableLayoutPanel1.Controls.Add(this._Label17, 1, 3);
		this._TableLayoutPanel1.Controls.Add(this._Label16, 1, 2);
		this._TableLayoutPanel1.Controls.Add(this._lblEmail, 0, 5);
		this._TableLayoutPanel1.Controls.Add(this._lblURL, 0, 4);
		this._TableLayoutPanel1.Controls.Add(this._lblFax, 0, 3);
		this._TableLayoutPanel1.Controls.Add(this._lblTelephone, 0, 2);
		this._TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._TableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this._TableLayoutPanel1.Name = "TableLayoutPanel1";
		this._TableLayoutPanel1.RowCount = 7;
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16f));
		this._TableLayoutPanel1.Size = new System.Drawing.Size(282, 114);
		this._TableLayoutPanel1.TabIndex = 39;
		this._Label12.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label12.Location = new System.Drawing.Point(61, 98);
		this._Label12.Name = "Label12";
		this._Label12.Size = new System.Drawing.Size(9, 16);
		this._Label12.TabIndex = 15;
		this._Label12.Text = ":";
		this._Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblEmailSupport.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblEmailSupport.Location = new System.Drawing.Point(3, 98);
		this._lblEmailSupport.Name = "lblEmailSupport";
		this._lblEmailSupport.Size = new System.Drawing.Size(52, 16);
		this._lblEmailSupport.TabIndex = 14;
		this._lblEmailSupport.Text = "support";
		this._lblEmailSupport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._linkEmail2Value.ActiveLinkColor = System.Drawing.Color.Black;
		this._linkEmail2Value.Dock = System.Windows.Forms.DockStyle.Fill;
		this._linkEmail2Value.LinkColor = System.Drawing.Color.Black;
		this._linkEmail2Value.Location = new System.Drawing.Point(76, 98);
		this._linkEmail2Value.Name = "linkEmail2Value";
		this._linkEmail2Value.Size = new System.Drawing.Size(203, 16);
		this._linkEmail2Value.TabIndex = 13;
		this._linkEmail2Value.Text = "support@ant-tech.ru";
		this._linkEmail2Value.VisitedLinkColor = System.Drawing.Color.Black;
		this._lnkEmailValue.ActiveLinkColor = System.Drawing.Color.Black;
		this._lnkEmailValue.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lnkEmailValue.LinkColor = System.Drawing.Color.Black;
		this._lnkEmailValue.Location = new System.Drawing.Point(76, 82);
		this._lnkEmailValue.Name = "lnkEmailValue";
		this._lnkEmailValue.Size = new System.Drawing.Size(203, 16);
		this._lnkEmailValue.TabIndex = 12;
		this._lnkEmailValue.TabStop = true;
		this._lnkEmailValue.Text = "info@ant-tech.ru";
		this._lnkEmailValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lnkEmailValue.VisitedLinkColor = System.Drawing.Color.Black;
		this._lnkURLValue.ActiveLinkColor = System.Drawing.Color.Black;
		this._lnkURLValue.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lnkURLValue.LinkColor = System.Drawing.Color.Black;
		this._lnkURLValue.Location = new System.Drawing.Point(76, 66);
		this._lnkURLValue.Name = "lnkURLValue";
		this._lnkURLValue.Size = new System.Drawing.Size(203, 16);
		this._lnkURLValue.TabIndex = 11;
		this._lnkURLValue.TabStop = true;
		this._lnkURLValue.Text = "https://www.ant-tech.ru";
		this._lnkURLValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lnkURLValue.VisitedLinkColor = System.Drawing.Color.Black;
		this._lblFaxValue.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblFaxValue.Location = new System.Drawing.Point(76, 50);
		this._lblFaxValue.Name = "lblFaxValue";
		this._lblFaxValue.Size = new System.Drawing.Size(203, 16);
		this._lblFaxValue.TabIndex = 10;
		this._lblFaxValue.Text = "+7 (495) 785-72-28";
		this._lblFaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblTelephoneValue.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblTelephoneValue.Location = new System.Drawing.Point(76, 34);
		this._lblTelephoneValue.Name = "lblTelephoneValue";
		this._lblTelephoneValue.Size = new System.Drawing.Size(203, 16);
		this._lblTelephoneValue.TabIndex = 9;
		this._lblTelephoneValue.Text = "+7 (495) 785-72-28";
		this._lblTelephoneValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label19.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label19.Location = new System.Drawing.Point(61, 79);
		this._Label19.Name = "Label19";
		this._Label19.Size = new System.Drawing.Size(9, 16);
		this._Label19.TabIndex = 8;
		this._Label19.Text = ":";
		this._Label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label18.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label18.Location = new System.Drawing.Point(61, 63);
		this._Label18.Name = "Label18";
		this._Label18.Size = new System.Drawing.Size(9, 16);
		this._Label18.TabIndex = 7;
		this._Label18.Text = ":";
		this._Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label17.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label17.Location = new System.Drawing.Point(61, 47);
		this._Label17.Name = "Label17";
		this._Label17.Size = new System.Drawing.Size(9, 16);
		this._Label17.TabIndex = 6;
		this._Label17.Text = ":";
		this._Label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label16.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label16.Location = new System.Drawing.Point(61, 31);
		this._Label16.Name = "Label16";
		this._Label16.Size = new System.Drawing.Size(9, 16);
		this._Label16.TabIndex = 5;
		this._Label16.Text = ":";
		this._Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblEmail.Location = new System.Drawing.Point(3, 82);
		this._lblEmail.Name = "lblEmail";
		this._lblEmail.Size = new System.Drawing.Size(52, 16);
		this._lblEmail.TabIndex = 4;
		this._lblEmail.Text = "email";
		this._lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblURL.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblURL.Location = new System.Drawing.Point(3, 66);
		this._lblURL.Name = "lblURL";
		this._lblURL.Size = new System.Drawing.Size(52, 16);
		this._lblURL.TabIndex = 3;
		this._lblURL.Text = "url";
		this._lblURL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblFax.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblFax.Location = new System.Drawing.Point(3, 50);
		this._lblFax.Name = "lblFax";
		this._lblFax.Size = new System.Drawing.Size(52, 16);
		this._lblFax.TabIndex = 2;
		this._lblFax.Text = "факс";
		this._lblFax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._lblTelephone.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lblTelephone.Location = new System.Drawing.Point(3, 34);
		this._lblTelephone.Name = "lblTelephone";
		this._lblTelephone.Size = new System.Drawing.Size(52, 16);
		this._lblTelephone.TabIndex = 1;
		this._lblTelephone.Text = "телефон";
		this._lblTelephone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label10.AutoSize = true;
		this._Label10.ForeColor = System.Drawing.SystemColors.ControlText;
		this._Label10.Location = new System.Drawing.Point(120, 83);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(10, 13);
		this._Label10.TabIndex = 37;
		this._Label10.Text = ":";
		this._Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label9.AutoSize = true;
		this._Label9.ForeColor = System.Drawing.SystemColors.ControlText;
		this._Label9.Location = new System.Drawing.Point(120, 101);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(10, 13);
		this._Label9.TabIndex = 36;
		this._Label9.Text = ":";
		this._Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label8.AutoSize = true;
		this._Label8.ForeColor = System.Drawing.SystemColors.ControlText;
		this._Label8.Location = new System.Drawing.Point(120, 119);
		this._Label8.Name = "Label8";
		this._Label8.Size = new System.Drawing.Size(10, 13);
		this._Label8.TabIndex = 35;
		this._Label8.Text = ":";
		this._Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label7.AutoSize = true;
		this._Label7.ForeColor = System.Drawing.SystemColors.ControlText;
		this._Label7.Location = new System.Drawing.Point(120, 137);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(10, 13);
		this._Label7.TabIndex = 34;
		this._Label7.Text = ":";
		this._Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label6.AutoSize = true;
		this._Label6.ForeColor = System.Drawing.SystemColors.ControlText;
		this._Label6.Location = new System.Drawing.Point(120, 155);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(10, 13);
		this._Label6.TabIndex = 33;
		this._Label6.Text = ":";
		this._Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._appkeytxt.BackColor = System.Drawing.Color.FromArgb(233, 240, 249);
		this._appkeytxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._appkeytxt.Location = new System.Drawing.Point(132, 159);
		this._appkeytxt.Multiline = true;
		this._appkeytxt.Name = "appkeytxt";
		this._appkeytxt.ReadOnly = true;
		this._appkeytxt.Size = new System.Drawing.Size(327, 16);
		this._appkeytxt.TabIndex = 32;
		this._appkeytxt.Text = "%appkey%";
		this._ApplicationPage.Controls.Add(this._AppInfoListView);
		this._ApplicationPage.ItemSize = new System.Drawing.SizeF(101f, 28f);
		this._ApplicationPage.Location = new System.Drawing.Point(122, 10);
		this._ApplicationPage.Name = "ApplicationPage";
		this._ApplicationPage.Size = new System.Drawing.Size(433, 307);
		this._ApplicationPage.Text = "Приложение";
		this._AppInfoListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this._colKey, this._colValue });
		this._AppInfoListView.Dock = System.Windows.Forms.DockStyle.Fill;
		this._AppInfoListView.FullRowSelect = true;
		this._AppInfoListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this._AppInfoListView.Location = new System.Drawing.Point(0, 0);
		this._AppInfoListView.Name = "AppInfoListView";
		this._AppInfoListView.Size = new System.Drawing.Size(433, 307);
		this._AppInfoListView.TabIndex = 17;
		this._AppInfoListView.UseCompatibleStateImageBehavior = false;
		this._AppInfoListView.View = System.Windows.Forms.View.Details;
		this._colKey.Text = "Ключ приложения";
		this._colKey.Width = 120;
		this._colValue.Text = "Значение";
		this._colValue.Width = 700;
		this._AssembliesPage.Controls.Add(this._AssemblyInfoListView);
		this._AssembliesPage.ItemSize = new System.Drawing.SizeF(101f, 28f);
		this._AssembliesPage.Location = new System.Drawing.Point(110, 10);
		this._AssembliesPage.Name = "AssembliesPage";
		this._AssembliesPage.Size = new System.Drawing.Size(435, 447);
		this._AssembliesPage.Text = "Сборки";
		this._AssemblyInfoListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[4] { this._colAssemblyName, this._colAssemblyVersion, this._colAssemblyBuilt, this._colAssemblyCodeBase });
		this._AssemblyInfoListView.Dock = System.Windows.Forms.DockStyle.Fill;
		this._AssemblyInfoListView.FullRowSelect = true;
		this._AssemblyInfoListView.Location = new System.Drawing.Point(0, 0);
		this._AssemblyInfoListView.MultiSelect = false;
		this._AssemblyInfoListView.Name = "AssemblyInfoListView";
		this._AssemblyInfoListView.Size = new System.Drawing.Size(435, 447);
		this._AssemblyInfoListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
		this._AssemblyInfoListView.TabIndex = 14;
		this._AssemblyInfoListView.UseCompatibleStateImageBehavior = false;
		this._AssemblyInfoListView.View = System.Windows.Forms.View.Details;
		this._colAssemblyName.Text = "Сборка";
		this._colAssemblyName.Width = 123;
		this._colAssemblyVersion.Text = "Версия";
		this._colAssemblyVersion.Width = 100;
		this._colAssemblyBuilt.Text = "Собрано";
		this._colAssemblyBuilt.Width = 130;
		this._colAssemblyCodeBase.Text = "Кодовая база";
		this._colAssemblyCodeBase.Width = 750;
		this._AssemblyDetailsPage.Controls.Add(this._AssemblyDetailsListView);
		this._AssemblyDetailsPage.Controls.Add(this._AssemblyNamesComboBox);
		this._AssemblyDetailsPage.ItemSize = new System.Drawing.SizeF(101f, 28f);
		this._AssemblyDetailsPage.Location = new System.Drawing.Point(110, 10);
		this._AssemblyDetailsPage.Name = "AssemblyDetailsPage";
		this._AssemblyDetailsPage.Size = new System.Drawing.Size(475, 352);
		this._AssemblyDetailsPage.Text = "Детально о сборке";
		this._AssemblyDetailsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this._ColumnHeader1, this._ColumnHeader2 });
		this._AssemblyDetailsListView.Dock = System.Windows.Forms.DockStyle.Fill;
		this._AssemblyDetailsListView.FullRowSelect = true;
		this._AssemblyDetailsListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this._AssemblyDetailsListView.Location = new System.Drawing.Point(0, 21);
		this._AssemblyDetailsListView.Name = "AssemblyDetailsListView";
		this._AssemblyDetailsListView.Size = new System.Drawing.Size(475, 331);
		this._AssemblyDetailsListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
		this._AssemblyDetailsListView.TabIndex = 21;
		this._AssemblyDetailsListView.UseCompatibleStateImageBehavior = false;
		this._AssemblyDetailsListView.View = System.Windows.Forms.View.Details;
		this._ColumnHeader1.Text = "Ключ сборки";
		this._ColumnHeader1.Width = 120;
		this._ColumnHeader2.Text = "Значение";
		this._ColumnHeader2.Width = 700;
		this._AssemblyNamesComboBox.Dock = System.Windows.Forms.DockStyle.Top;
		this._AssemblyNamesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._AssemblyNamesComboBox.Location = new System.Drawing.Point(0, 0);
		this._AssemblyNamesComboBox.Name = "AssemblyNamesComboBox";
		this._AssemblyNamesComboBox.Size = new System.Drawing.Size(475, 21);
		this._AssemblyNamesComboBox.Sorted = true;
		this._AssemblyNamesComboBox.TabIndex = 20;
		this._LvPanelControl1.Controls.Add(this._OKButton);
		this._LvPanelControl1.Controls.Add(this._SystemInfoButton);
		this._LvPanelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._LvPanelControl1.ExtraMessageCodes = null;
		this._LvPanelControl1.Location = new System.Drawing.Point(5, 377);
		this._LvPanelControl1.Name = "LvPanelControl1";
		this._LvPanelControl1.Size = new System.Drawing.Size(595, 37);
		this._LvPanelControl1.TabIndex = 33;
		base.AcceptButton = this._OKButton;
		base.ClientSize = new System.Drawing.Size(605, 419);
		base.ControlBox = false;
		base.Controls.Add(this._ApplicationPageView);
		base.Controls.Add(this._LvPanelControl1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(567, 404);
		base.Name = "frmAbout";
		base.Padding = new System.Windows.Forms.Padding(5);
		base.RootElement.ApplyShapeToControl = true;
		base.ShowIcon = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "About %title%";
		base.ThemeName = "ControlDefault";
		((System.ComponentModel.ISupportInitialize)this._ImagePictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this._SystemInfoButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this._OKButton).EndInit();
		((System.ComponentModel.ISupportInitialize)this._ApplicationPageView).EndInit();
		this._ApplicationPageView.ResumeLayout(false);
		this._AboutPage.ResumeLayout(false);
		this._AboutPage.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._RadSeparator1).EndInit();
		this._SplitContainer1.Panel1.ResumeLayout(false);
		this._SplitContainer1.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._SplitContainer1).EndInit();
		this._SplitContainer1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._mantisLogo).EndInit();
		this._TableLayoutPanel1.ResumeLayout(false);
		this._ApplicationPage.ResumeLayout(false);
		this._AssembliesPage.ResumeLayout(false);
		this._AssemblyDetailsPage.ResumeLayout(false);
		this._LvPanelControl1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this).EndInit();
		base.ResumeLayout(false);
	}

	private static DateTime AssemblyLastWriteTime(Assembly a)
	{
		DateTime result;
		try
		{
			result = ((!File.Exists(a.Location)) ? DateTime.MaxValue : File.GetLastWriteTime(a.Location));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = DateTime.MaxValue;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static DateTime AssemblyBuildDate(Assembly a, bool ForceFileDate = false)
	{
		Version version = a.GetName().Version;
		DateTime dateTime;
		if (ForceFileDate)
		{
			dateTime = AssemblyLastWriteTime(a);
		}
		else
		{
			dateTime = Conversions.ToDate("01/01/2000").AddDays(version.Build).AddSeconds(checked(version.Revision * 2));
			if (TimeZone.IsDaylightSavingTime(dateTime, TimeZone.CurrentTimeZone.GetDaylightChanges(dateTime.Year)))
			{
				dateTime = dateTime.AddHours(1.0);
			}
			if ((DateTime.Compare(dateTime, DateTime.Now) > 0) | (version.Build < 730) | (version.Revision == 0))
			{
				dateTime = AssemblyLastWriteTime(a);
			}
		}
		return dateTime;
	}

	private NameValueCollection AssemblyAttribs(Assembly a)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		Regex regex = new Regex("(\\.Assembly|\\.)(?<Name>[^.]*)Attribute$", RegexOptions.IgnoreCase);
		try
		{
			object[] customAttributes = a.GetCustomAttributes(inherit: false);
			for (int i = 0; i < customAttributes.Length; i = checked(i + 1))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(customAttributes[i]);
				string text = objectValue.GetType().ToString();
				string name = regex.Match(text).Groups["Name"].ToString();
				string value = "";
				switch (text)
				{
				case "System.CLSCompliantAttribute":
					value = ((CLSCompliantAttribute)objectValue).IsCompliant.ToString();
					break;
				case "System.Diagnostics.DebuggableAttribute":
					value = ((DebuggableAttribute)objectValue).IsJITTrackingEnabled.ToString();
					break;
				case "System.Reflection.AssemblyCompanyAttribute":
					value = ((AssemblyCompanyAttribute)objectValue).Company.ToString();
					break;
				case "System.Reflection.AssemblyConfigurationAttribute":
					value = ((AssemblyConfigurationAttribute)objectValue).Configuration.ToString();
					break;
				case "System.Reflection.AssemblyCopyrightAttribute":
					value = ((AssemblyCopyrightAttribute)objectValue).Copyright.ToString();
					break;
				case "System.Reflection.AssemblyDefaultAliasAttribute":
					value = ((AssemblyDefaultAliasAttribute)objectValue).DefaultAlias.ToString();
					break;
				case "System.Reflection.AssemblyDelaySignAttribute":
					value = ((AssemblyDelaySignAttribute)objectValue).DelaySign.ToString();
					break;
				case "System.Reflection.AssemblyDescriptionAttribute":
					value = ((AssemblyDescriptionAttribute)objectValue).Description.ToString();
					break;
				case "System.Reflection.AssemblyInformationalVersionAttribute":
					value = ((AssemblyInformationalVersionAttribute)objectValue).InformationalVersion.ToString();
					break;
				case "System.Reflection.AssemblyKeyFileAttribute":
					value = ((AssemblyKeyFileAttribute)objectValue).KeyFile.ToString();
					break;
				case "System.Reflection.AssemblyProductAttribute":
					value = ((AssemblyProductAttribute)objectValue).Product.ToString();
					break;
				case "System.Reflection.AssemblyTrademarkAttribute":
					value = ((AssemblyTrademarkAttribute)objectValue).Trademark.ToString();
					break;
				case "System.Reflection.AssemblyTitleAttribute":
					value = ((AssemblyTitleAttribute)objectValue).Title.ToString();
					break;
				case "System.Resources.NeutralResourcesLanguageAttribute":
					value = ((NeutralResourcesLanguageAttribute)objectValue).CultureName.ToString();
					break;
				case "System.Resources.SatelliteContractVersionAttribute":
					value = ((SatelliteContractVersionAttribute)objectValue).Version.ToString();
					break;
				case "System.Runtime.InteropServices.ComVisibleAttribute":
					value = ((ComVisibleAttribute)objectValue).Value.ToString();
					break;
				case "System.Runtime.InteropServices.GuidAttribute":
					value = ((GuidAttribute)objectValue).Value.ToString();
					break;
				case "System.Security.AllowPartiallyTrustedCallersAttribute":
					value = "(Present)";
					value = text;
					break;
				}
				if (Operators.CompareString(nameValueCollection[name], "", TextCompare: false) == 0)
				{
					nameValueCollection.Add(name, value);
				}
			}
			NameValueCollection nameValueCollection2 = nameValueCollection;
			try
			{
				nameValueCollection2.Add("CodeBase", a.CodeBase.Replace("file:///", ""));
			}
			catch (NotSupportedException ex)
			{
				ProjectData.SetProjectError(ex);
				NotSupportedException ex2 = ex;
				nameValueCollection2.Add("CodeBase", "(not supported)");
				ProjectData.ClearProjectError();
			}
			DateTime t = AssemblyBuildDate(a);
			if (DateTime.Compare(t, DateTime.MaxValue) == 0)
			{
				nameValueCollection2.Add("BuildDate", "(unknown)");
			}
			else
			{
				nameValueCollection2.Add("BuildDate", t.ToString("yyyy-MM-dd hh:mm tt"));
			}
			try
			{
				nameValueCollection2.Add("Location", a.Location);
			}
			catch (NotSupportedException ex3)
			{
				ProjectData.SetProjectError(ex3);
				NotSupportedException ex4 = ex3;
				nameValueCollection2.Add("Location", "(not supported)");
				ProjectData.ClearProjectError();
			}
			try
			{
				if ((a.GetName().Version.Major == 0) & (a.GetName().Version.Minor == 0))
				{
					nameValueCollection2.Add("Version", "(unknown)");
				}
				else
				{
					nameValueCollection2.Add("Version", a.GetName().Version.ToString());
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				nameValueCollection2.Add("Version", "(unknown)");
				ProjectData.ClearProjectError();
			}
			nameValueCollection2.Add("FullName", a.FullName);
			nameValueCollection2 = null;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			MessageBox.Show(a.FullName + "\r\n" + ex8.ToString());
			ProjectData.ClearProjectError();
		}
		return nameValueCollection;
	}

	private string RegistryHklmValue(string KeyName, string SubKeyRef)
	{
		string result;
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(KeyName);
			result = Conversions.ToString(registryKey.GetValue(SubKeyRef, ""));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void ShowSysInfo()
	{
		string text = "";
		text = RegistryHklmValue("SOFTWARE\\Microsoft\\Shared Tools Location", "MSINFO");
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			text = RegistryHklmValue("SOFTWARE\\Microsoft\\Shared Tools\\MSINFO", "PATH");
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("System Information is unavailable at this time." + Environment.NewLine + Environment.NewLine + "(couldn't find path for Microsoft System Information Tool in the registry.)", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		try
		{
			Process.Start(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("System Information is unavailable at this time." + Environment.NewLine + Environment.NewLine + "(couldn't launch '" + text + "')", Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void Populate(ListView lvw, string Key, string Value)
	{
		if (Operators.CompareString(Value, "", TextCompare: false) != 0)
		{
			ListViewItem listViewItem = new ListViewItem();
			listViewItem.Text = Key;
			listViewItem.SubItems.Add(Value);
			lvw.Items.Add(listViewItem);
		}
	}

	private void PopulateAppInfo()
	{
		AppDomain currentDomain = AppDomain.CurrentDomain;
		Populate(AppInfoListView, "Application Name", currentDomain.SetupInformation.ApplicationName);
		Populate(AppInfoListView, "Application Base", currentDomain.SetupInformation.ApplicationBase);
		Populate(AppInfoListView, "Cache Path", currentDomain.SetupInformation.CachePath);
		Populate(AppInfoListView, "Configuration File", currentDomain.SetupInformation.ConfigurationFile);
		Populate(AppInfoListView, "Dynamic Base", currentDomain.SetupInformation.DynamicBase);
		Populate(AppInfoListView, "Friendly Name", currentDomain.FriendlyName);
		Populate(AppInfoListView, "License File", currentDomain.SetupInformation.LicenseFile);
		Populate(AppInfoListView, "Private Bin Path", currentDomain.SetupInformation.PrivateBinPath);
		Populate(AppInfoListView, "Shadow Copy Directories", currentDomain.SetupInformation.ShadowCopyDirectories);
		Populate(AppInfoListView, " ", " ");
		Populate(AppInfoListView, "Entry Assembly", m_EntryAssemblyName);
		Populate(AppInfoListView, "Executing Assembly", m_ExecutingAssemblyName);
		Populate(AppInfoListView, "Calling Assembly", m_CallingAssemblyName);
	}

	private void PopulateAssemblies()
	{
		IEnumerable<Assembly> enumerable = from assembly in AppDomain.CurrentDomain.GetAssemblies()
			where !(assembly is AssemblyBuilder) && Operators.CompareString(assembly.GetType().FullName, "System.Reflection.Emit.InternalAssemblyBuilder", TextCompare: false) != 0
			select (assembly);
		foreach (Assembly item in enumerable)
		{
			if (!string.IsNullOrEmpty(item.Location))
			{
				PopulateAssemblySummary(item);
			}
		}
		AssemblyNamesComboBox.SelectedIndex = AssemblyNamesComboBox.FindStringExact(m_EntryAssemblyName);
	}

	private void PopulateAssemblySummary(Assembly a)
	{
		NameValueCollection nameValueCollection = AssemblyAttribs(a);
		string name = a.GetName().Name;
		ListViewItem listViewItem = new ListViewItem();
		ListViewItem listViewItem2 = listViewItem;
		listViewItem2.Text = name;
		listViewItem2.Tag = name;
		if (Operators.CompareString(name, m_CallingAssemblyName, TextCompare: false) == 0)
		{
			listViewItem2.Text += " (calling)";
		}
		if (Operators.CompareString(name, m_ExecutingAssemblyName, TextCompare: false) == 0)
		{
			listViewItem2.Text += " (executing)";
		}
		if (Operators.CompareString(name, m_EntryAssemblyName, TextCompare: false) == 0)
		{
			listViewItem2.Text += " (entry)";
		}
		listViewItem2.SubItems.Add(nameValueCollection["version"]);
		listViewItem2.SubItems.Add(nameValueCollection["builddate"]);
		listViewItem2.SubItems.Add(nameValueCollection["codebase"]);
		listViewItem2 = null;
		AssemblyInfoListView.Items.Add(listViewItem);
		AssemblyNamesComboBox.Items.Add(name);
	}

	private string EntryAssemblyAttrib(string strName, string defValue)
	{
		if (Operators.CompareString(m_EntryAssemblyAttribCollection[strName], "", TextCompare: false) == 0)
		{
			return defValue;
		}
		return m_EntryAssemblyAttribCollection[strName].ToString();
	}

	private void PopulateLabels()
	{
		m_EntryAssemblyAttribCollection = AssemblyAttribs(m_EntryAssembly);
		if (Owner == null)
		{
			ImagePictureBox.Visible = false;
			AppTitleLabel.Left = AppCopyrightLabel.Left;
			AppDescriptionLabel.Left = AppCopyrightLabel.Left;
		}
		else
		{
			Icon = Owner.Icon;
			ImagePictureBox.Image = Icon.ToBitmap();
		}
		Text = ReplaceTokens(Text);
		AppTitleLabel.Text = ReplaceTokens(AppTitleLabel.Text);
		AppDescriptionLabel.Text = ReplaceTokens(AppDescriptionLabel.Text);
		AppCopyrightLabel.Text = ReplaceTokens(AppCopyrightLabel.Text);
		AppVersionLabel.Text = ReplaceTokens(AppVersionLabel.Text);
		AppDateLabel.Text = ReplaceTokens(AppDateLabel.Text);
		AppExpireDateLabel.Text = ReplaceTokens(AppExpireDateLabel.Text);
		AppMaxUsersLabel.Text = ReplaceTokens(AppMaxUsersLabel.Text);
		appkeytxt.Text = ReplaceTokens(appkeytxt.Text);
	}

	private string ReplaceTokens(string s)
	{
		s = ((!IsEasy) ? s.Replace("%title%", EntryAssemblyAttrib("title", "ant LVision")) : s.Replace("%title%", "ant LVision Easy"));
		s = s.Replace("%copyright%", EntryAssemblyAttrib("copyright", "Copyright © 2002-2010, ANT Technologies"));
		s = s.Replace("%description%", EntryAssemblyAttrib("description", "Supply Chain Execution software products"));
		s = s.Replace("%company%", EntryAssemblyAttrib("company", "ANT Technologies"));
		s = s.Replace("%product%", EntryAssemblyAttrib("product", "ant LVision"));
		s = s.Replace("%trademark%", EntryAssemblyAttrib("trademark", "All Rights Reserved"));
		s = s.Replace("%year%", DateTime.Now.Year.ToString());
		s = s.Replace("%version%", BuildInfoNew.BuildVersion);
		s = s.Replace("%builddate%", BuildInfoNew.BuildDate);
		s = ((Operators.CompareString(AppCompany, "0959", TextCompare: false) != 0) ? s.Replace("%expiredate%", m_ExpireDate) : s.Replace("%expiredate%", "** NEVER **"));
		s = s.Replace("%maxusers%", m_MaxUsers.ToString());
		s = s.Replace("%appkey%", m_ProductKey);
		return s;
	}

	private void PopulateAssemblyDetails(Assembly a, ListView lvw)
	{
		lvw.Items.Clear();
		if ((object)a == null)
		{
			return;
		}
		Populate(lvw, "Image Runtime Version", Environment.Version.ToString());
		Populate(lvw, "Loaded from GAC", a.GlobalAssemblyCache.ToString());
		NameValueCollection nameValueCollection = AssemblyAttribs(a);
		foreach (object item in nameValueCollection)
		{
			string text = Conversions.ToString(item);
			Populate(lvw, text, nameValueCollection[text]);
		}
	}

	private Assembly MatchAssemblyByName(string AssemblyName)
	{
		IEnumerable<Assembly> enumerable = from assembly in AppDomain.CurrentDomain.GetAssemblies()
			where !(assembly is AssemblyBuilder) && Operators.CompareString(assembly.GetType().FullName, "System.Reflection.Emit.InternalAssemblyBuilder", TextCompare: false) != 0
			select (assembly);
		foreach (Assembly item in enumerable)
		{
			if (Operators.CompareString(item.GetName().Name, AssemblyName, TextCompare: false) == 0)
			{
				return item;
			}
		}
		return null;
	}

	private void SysInfoButton_Click(object sender, EventArgs e)
	{
		ShowSysInfo();
	}

	private void AssemblyInfoListView_DoubleClick(object sender, EventArgs e)
	{
		if (AssemblyInfoListView.SelectedItems.Count > 0)
		{
			string s = Convert.ToString(RuntimeHelpers.GetObjectValue(AssemblyInfoListView.SelectedItems[0].Tag));
			AssemblyNamesComboBox.SelectedIndex = AssemblyNamesComboBox.FindStringExact(s);
			ApplicationPageView.SelectedPage = AssemblyDetailsPage;
		}
	}

	private void AssemblyNamesComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		string assemblyName = Convert.ToString(RuntimeHelpers.GetObjectValue(AssemblyNamesComboBox.SelectedItem));
		PopulateAssemblyDetails(MatchAssemblyByName(assemblyName), AssemblyDetailsListView);
	}

	private void AssemblyInfoListView_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		checked
		{
			int num = e.Column + 1;
			if (AssemblyInfoListView.Tag != null && Math.Abs(Convert.ToInt32(RuntimeHelpers.GetObjectValue(AssemblyInfoListView.Tag))) == num)
			{
				num = -Convert.ToInt32(RuntimeHelpers.GetObjectValue(AssemblyInfoListView.Tag));
			}
			AssemblyInfoListView.Tag = num;
			AssemblyInfoListView.ListViewItemSorter = new ListViewItemComparer(num);
		}
	}

	private void ApplicationPageView_SelectedPageChanged(object sender, EventArgs e)
	{
		if (ApplicationPageView.SelectedPage == AssemblyDetailsPage)
		{
			AssemblyNamesComboBox.Focus();
		}
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		if (Visible)
		{
			SuspendLayout();
			Icon = Owner.Icon;
			ImagePictureBox.Image = Icon.ToBitmap();
			PopulateAssemblies();
			PopulateAppInfo();
			PopulateLabels();
			ResumeLayout();
		}
		base.OnVisibleChanged(e);
	}

	private void MoreRichTextBox_LinkClicked(object sender, LinkClickedEventArgs e)
	{
		try
		{
			Process.Start(e.LinkText);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lnkURLValue_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			Process.Start("https://www.ant-tech.ru");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lnkEmailValue_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.FileName = "mailto:info@ant-tech.ru?subject=Request Info about ant LVision";
			process.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void linkEmail2Value_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.FileName = "mailto:" + linkEmail2Value.Text + "?subject=Request Info about ant LVision";
			process.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
