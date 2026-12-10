using System;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class EventArgsRefresh : EventArgs
{
	public RfInfo Infos;
}
