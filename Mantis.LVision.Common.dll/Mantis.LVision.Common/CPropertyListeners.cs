using System.Collections;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPropertyListeners : CollectionBase
{
	private bool mblnPublishingEvents;

	private bool mblnPendingRegistration;

	private CPropertyListeners mPendingPropertyListeners;

	public bool PendingRegistration => mblnPendingRegistration;

	public void PublishEvent(CPropertyEvent pEvent)
	{
		for (int i = 0; i < InnerList.Count; i = checked(i + 1))
		{
			object[] array;
			bool[] array2;
			NewLateBinding.LateCall(InnerList[i], null, "OnPropertyEvent", array = new object[1] { pEvent }, null, null, array2 = new bool[1] { true }, IgnoreReturn: true);
			if (array2[0])
			{
				pEvent = (CPropertyEvent)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(CPropertyEvent));
			}
		}
	}

	public IPropertyListener Add(IPropertyListener listener)
	{
		InnerList.Add(listener);
		return listener;
	}

	public IPropertyListener Item(int Index)
	{
		return (IPropertyListener)InnerList[Index];
	}

	public void Remove(IPropertyListener plistener)
	{
		if (plistener != null)
		{
			InnerList.Remove(plistener);
		}
	}

	public void Remove(int Index)
	{
		IPropertyListener propertyListener = (IPropertyListener)InnerList[Index];
		if (propertyListener != null)
		{
			InnerList.Remove(propertyListener);
		}
	}
}
