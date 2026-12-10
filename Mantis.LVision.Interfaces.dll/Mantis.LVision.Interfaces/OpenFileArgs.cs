using System;
using System.Runtime.Serialization;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class OpenFileArgs
{
	[OptionalField]
	public string name;

	[OptionalField]
	public byte[] Data;

	[OptionalField]
	public string ErrorMessage;

	[OptionalField]
	public long Size;

	[OptionalField]
	public DateTime ModifiedDate;
}
