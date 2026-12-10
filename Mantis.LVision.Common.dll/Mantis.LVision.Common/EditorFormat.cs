using System;

namespace Mantis.LVision.Common;

public class EditorFormat : Attribute
{
	public string Format { get; set; }

	public EditorFormat(string format)
	{
		Format = format;
	}
}
