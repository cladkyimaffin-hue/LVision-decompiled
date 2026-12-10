namespace Mantis.LVision.Common;

public interface IPropertyOwner
{
	void AddPropertyListener(IPropertyListener pListener);

	void RemovePropertyListener(IPropertyListener pListener);

	void PublishPropertyEvent(CPropertyEvent pEvent);
}
