using System;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class EventArgsForwardRefresh : EventArgs
{
	public RfInfo Infos;
}
