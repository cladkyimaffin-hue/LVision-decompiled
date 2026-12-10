using System.Collections.Generic;

namespace Mantis.LVision.Common;

public class CPropertyListeners
{
	private readonly List<IPropertyListener> _listeners = new List<IPropertyListener>();

	public void Add(IPropertyListener listener)
	{
		if (listener != null && !_listeners.Contains(listener))
		{
			_listeners.Add(listener);
		}
	}

	public void Remove(IPropertyListener listener)
	{
		_listeners.Remove(listener);
	}

	public void Notify(string propertyName)
	{
		foreach (IPropertyListener listener in _listeners)
		{
			listener.OnPropertyChanged(propertyName);
		}
	}
}
