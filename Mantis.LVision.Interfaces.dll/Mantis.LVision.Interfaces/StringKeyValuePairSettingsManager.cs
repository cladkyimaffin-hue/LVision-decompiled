using System;

namespace Mantis.LVision.Interfaces;

public class StringKeyValuePairSettingsManager<T> : LVGenericSettingsManager<T, string, string> where T : SettingsBase<string, string>, new()
{
	public StringKeyValuePairSettingsManager(string name, ILVisionForm frm, Environment.SpecialFolder path)
		: base(name, frm, path)
	{
	}

	public StringKeyValuePairSettingsManager(string name, ILVisionForm frm, string path)
		: base(name, frm, path)
	{
	}
}
