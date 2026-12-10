using System;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class OnProgressEventArgs : EventArgs
{
	public object Data;

	public bool Cancel;

	public int Records;

	public double Records1;

	public double Records2;

	public double Records3;

	public double Records4;

	public double Records5;

	public double Records6;

	public object Data1;

	public object Data2;
}
