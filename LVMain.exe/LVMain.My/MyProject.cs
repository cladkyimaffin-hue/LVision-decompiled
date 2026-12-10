using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain.My;

[StandardModule]
[HideModuleName]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal sealed class MyProject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class MyForms
	{
		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmAbout m_frmAbout;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmChangeLogisticSite m_frmChangeLogisticSite;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmCustomCommand m_frmCustomCommand;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmCustomizeRibbon m_frmCustomizeRibbon;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmDefineMenu m_frmDefineMenu;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmEditAction m_frmEditAction;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmLicense m_frmLicense;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMainBase m_frmMainBase;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMainClassic m_frmMainClassic;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMainRibbon m_frmMainRibbon;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmMainTDI m_frmMainTDI;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmNewAction m_frmNewAction;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmPassword m_frmPassword;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmRenameToolStrip m_frmRenameToolStrip;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSettings m_frmSettings;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSplash m_frmSplash;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSplashOld m_frmSplashOld;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmSQLTrace m_frmSQLTrace;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public frmUIOptions m_frmUIOptions;

		public frmAbout frmAbout
		{
			[DebuggerHidden]
			get
			{
				m_frmAbout = Create__Instance__(m_frmAbout);
				return m_frmAbout;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmAbout)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmAbout);
				}
			}
		}

		public frmChangeLogisticSite frmChangeLogisticSite
		{
			[DebuggerHidden]
			get
			{
				m_frmChangeLogisticSite = Create__Instance__(m_frmChangeLogisticSite);
				return m_frmChangeLogisticSite;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmChangeLogisticSite)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChangeLogisticSite);
				}
			}
		}

		public frmCustomCommand frmCustomCommand
		{
			[DebuggerHidden]
			get
			{
				m_frmCustomCommand = Create__Instance__(m_frmCustomCommand);
				return m_frmCustomCommand;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmCustomCommand)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomCommand);
				}
			}
		}

		public frmCustomizeRibbon frmCustomizeRibbon
		{
			[DebuggerHidden]
			get
			{
				m_frmCustomizeRibbon = Create__Instance__(m_frmCustomizeRibbon);
				return m_frmCustomizeRibbon;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmCustomizeRibbon)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmCustomizeRibbon);
				}
			}
		}

		public frmDefineMenu frmDefineMenu
		{
			[DebuggerHidden]
			get
			{
				m_frmDefineMenu = Create__Instance__(m_frmDefineMenu);
				return m_frmDefineMenu;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmDefineMenu)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDefineMenu);
				}
			}
		}

		public frmEditAction frmEditAction
		{
			[DebuggerHidden]
			get
			{
				m_frmEditAction = Create__Instance__(m_frmEditAction);
				return m_frmEditAction;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmEditAction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEditAction);
				}
			}
		}

		public frmLicense frmLicense
		{
			[DebuggerHidden]
			get
			{
				m_frmLicense = Create__Instance__(m_frmLicense);
				return m_frmLicense;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmLicense)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLicense);
				}
			}
		}

		public frmMainBase frmMainBase
		{
			[DebuggerHidden]
			get
			{
				m_frmMainBase = Create__Instance__(m_frmMainBase);
				return m_frmMainBase;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmMainBase)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMainBase);
				}
			}
		}

		public frmMainClassic frmMainClassic
		{
			[DebuggerHidden]
			get
			{
				m_frmMainClassic = Create__Instance__(m_frmMainClassic);
				return m_frmMainClassic;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmMainClassic)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMainClassic);
				}
			}
		}

		public frmMainRibbon frmMainRibbon
		{
			[DebuggerHidden]
			get
			{
				m_frmMainRibbon = Create__Instance__(m_frmMainRibbon);
				return m_frmMainRibbon;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmMainRibbon)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMainRibbon);
				}
			}
		}

		public frmMainTDI frmMainTDI
		{
			[DebuggerHidden]
			get
			{
				m_frmMainTDI = Create__Instance__(m_frmMainTDI);
				return m_frmMainTDI;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmMainTDI)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMainTDI);
				}
			}
		}

		public frmNewAction frmNewAction
		{
			[DebuggerHidden]
			get
			{
				m_frmNewAction = Create__Instance__(m_frmNewAction);
				return m_frmNewAction;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmNewAction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmNewAction);
				}
			}
		}

		public frmPassword frmPassword
		{
			[DebuggerHidden]
			get
			{
				m_frmPassword = Create__Instance__(m_frmPassword);
				return m_frmPassword;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmPassword)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPassword);
				}
			}
		}

		public frmRenameToolStrip frmRenameToolStrip
		{
			[DebuggerHidden]
			get
			{
				m_frmRenameToolStrip = Create__Instance__(m_frmRenameToolStrip);
				return m_frmRenameToolStrip;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmRenameToolStrip)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmRenameToolStrip);
				}
			}
		}

		public frmSettings frmSettings
		{
			[DebuggerHidden]
			get
			{
				m_frmSettings = Create__Instance__(m_frmSettings);
				return m_frmSettings;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmSettings)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSettings);
				}
			}
		}

		public frmSplash frmSplash
		{
			[DebuggerHidden]
			get
			{
				m_frmSplash = Create__Instance__(m_frmSplash);
				return m_frmSplash;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmSplash)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSplash);
				}
			}
		}

		public frmSplashOld frmSplashOld
		{
			[DebuggerHidden]
			get
			{
				m_frmSplashOld = Create__Instance__(m_frmSplashOld);
				return m_frmSplashOld;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmSplashOld)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSplashOld);
				}
			}
		}

		public frmSQLTrace frmSQLTrace
		{
			[DebuggerHidden]
			get
			{
				m_frmSQLTrace = Create__Instance__(m_frmSQLTrace);
				return m_frmSQLTrace;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmSQLTrace)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmSQLTrace);
				}
			}
		}

		public frmUIOptions frmUIOptions
		{
			[DebuggerHidden]
			get
			{
				m_frmUIOptions = Create__Instance__(m_frmUIOptions);
				return m_frmUIOptions;
			}
			[DebuggerHidden]
			set
			{
				if (value != m_frmUIOptions)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUIOptions);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError(ex);
					return ex.InnerException != null;
				}).Invoke())
				{
					string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", ex.InnerException.Message);
					throw new InvalidOperationException(resourceString, ex.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			instance.Dispose();
			instance = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class MyWebServices
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
