using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Mantis.LVision.Common;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.WinControls.UI.Docking;

namespace LVMain;

internal class MdiController
{
	internal delegate void FormRegisteredEventHandler(object sender, FormEventArgs e);

	internal delegate void FormTextChangedEventHandler(object sender, FormEventArgs e);

	internal delegate void FormCloseEventHandler(object sender, FormEventArgs e);

	private Form m_Form;

	private List<Form> m_mdiChildren;

	private MdiClient m_mdiClient;

	private bool m_loaded;

	private bool m_enabled;

	private byte m_suspendFormClear;

	public bool Enabled
	{
		get
		{
			return m_enabled;
		}
		set
		{
			if (m_enabled != value)
			{
				m_enabled = value;
				OnEnabledChanged();
			}
		}
	}

	public List<Form> MdiChildren => m_mdiChildren;

	internal event FormRegisteredEventHandler FormRegistered;

	internal event FormTextChangedEventHandler FormTextChanged;

	internal event FormCloseEventHandler FormClose;

	public MdiController(Form frm)
	{
		m_Form = frm;
		m_enabled = false;
		m_mdiChildren = new List<Form>();
	}

	public void Dispose()
	{
		UnwireEvents();
	}

	public void Load()
	{
		if (!m_loaded)
		{
			m_loaded = true;
			if (m_enabled)
			{
				WireEvents();
			}
		}
	}

	internal void OnMdiChildClosing(Form form, CancelEventArgs e)
	{
		if (form == null)
		{
			return;
		}
		checked
		{
			try
			{
				m_suspendFormClear++;
				form.Close();
				if (form.IsDisposed)
				{
					ClearForm(form, callClose: false);
				}
				else
				{
					e.Cancel = true;
				}
				m_suspendFormClear--;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex);
				ProjectData.ClearProjectError();
			}
		}
	}

	internal void OnMdiChildClosing(Form form, DockWindowCancelEventArgs e)
	{
		if (!(e.NewWindow is HostWindow))
		{
			return;
		}
		checked
		{
			try
			{
				if (form != null)
				{
					m_suspendFormClear++;
					form.Close();
					if (form.IsDisposed)
					{
						ClearForm(form, callClose: false);
					}
					else
					{
						e.Cancel = true;
					}
					m_suspendFormClear--;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception pex = ex;
				CException.Message(pex);
				ProjectData.ClearProjectError();
			}
		}
	}

	internal void WireEvents()
	{
		if (m_Form != null && m_enabled)
		{
			FindMdiClient();
			if (m_mdiClient == null)
			{
				m_Form.ControlAdded += OnMdiParent_ControlAdded;
			}
			else
			{
				UpdateMdiClient();
			}
		}
	}

	internal void UnwireEvents()
	{
		foreach (Form mdiChild in m_mdiChildren)
		{
			mdiChild.FormClosed -= OnChildForm_Closed;
			mdiChild.Disposed -= OnChildForm_Disposed;
		}
		m_mdiChildren.Clear();
		if (m_Form != null)
		{
			m_Form.ControlAdded -= OnMdiParent_ControlAdded;
			if (m_mdiClient != null)
			{
				m_mdiClient.ControlAdded -= OnMdiClient_ControlAdded;
			}
		}
	}

	internal void OnFormRemoved(Form form)
	{
		if (m_mdiChildren.Contains(form))
		{
			ClearForm(form, callClose: false);
		}
	}

	private void FindMdiClient()
	{
		if (m_Form == null)
		{
			return;
		}
		foreach (Control control in m_Form.Controls)
		{
			m_mdiClient = control as MdiClient;
			if (m_mdiClient != null)
			{
				m_mdiClient.ControlAdded += OnMdiClient_ControlAdded;
				break;
			}
		}
	}

	private void UpdateMdiClient()
	{
		if (m_mdiClient == null)
		{
			return;
		}
		if (m_enabled)
		{
			m_mdiClient.Dock = DockStyle.None;
			m_mdiClient.SetBounds(0, 0, 0, 0);
			while (m_mdiClient.Controls.Count > 0)
			{
				RegisterForm(m_mdiClient.Controls[0] as Form);
			}
		}
		else
		{
			m_mdiClient.Dock = DockStyle.Fill;
		}
	}

	private void OnEnabledChanged()
	{
		if (m_loaded)
		{
			UnwireEvents();
			if (m_enabled)
			{
				WireEvents();
			}
		}
	}

	private void RegisterForm(Form form)
	{
		form.FormClosed += OnChildForm_Closed;
		form.Disposed += OnChildForm_Disposed;
		form.TextChanged += OnChildForm_TextChanged;
		m_mdiChildren.Add(form);
		FormRegistered?.Invoke(this, new FormEventArgs(form));
	}

	private void OnChildForm_TextChanged(object sender, EventArgs e)
	{
		if (sender is Form frm)
		{
			FormTextChanged?.Invoke(this, new FormEventArgs(frm));
		}
	}

	private void ClearForm(Form form, bool callClose)
	{
		if (form != null)
		{
			form.FormClosed -= OnChildForm_Closed;
			form.Disposed -= OnChildForm_Disposed;
			form.TextChanged -= OnChildForm_TextChanged;
			m_mdiChildren.Remove(form);
			if (callClose)
			{
				FormClose?.Invoke(this, new FormEventArgs(form));
			}
		}
	}

	private void OnMdiClient_ControlAdded(object sender, ControlEventArgs e)
	{
		try
		{
			if (m_enabled)
			{
				RegisterForm((Form)e.Control);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void OnChildForm_Disposed(object sender, EventArgs e)
	{
		try
		{
			if (m_suspendFormClear <= 0 && sender is Form form)
			{
				ClearForm(form, callClose: true);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void OnChildForm_Closed(object sender, FormClosedEventArgs e)
	{
		try
		{
			if (m_suspendFormClear <= 0 && sender is Form form)
			{
				ClearForm(form, callClose: true);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}

	private void OnMdiParent_ControlAdded(object sender, ControlEventArgs e)
	{
		try
		{
			if (m_mdiClient == null && m_enabled)
			{
				FindMdiClient();
				UpdateMdiClient();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception pex = ex;
			CException.Message(pex);
			ProjectData.ClearProjectError();
		}
	}
}
