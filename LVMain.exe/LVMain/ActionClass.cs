namespace LVMain;

internal class ActionClass
{
	private string m_AssemblyName;

	private string m_TypeName;

	private string m_ConstructParam;

	private string m_Tag;

	private bool m_AllowMultipleWindow;

	public string AssemblyName => m_AssemblyName;

	public string TypeName => m_TypeName;

	public string ConstructParam => m_ConstructParam;

	public string Tag => m_Tag;

	public bool AllowMultiple => m_AllowMultipleWindow;

	public ActionClass(string assemblyName, string typeName, string constructParam = "", string tag = "", bool allowMultipleWindow = true)
	{
		m_AssemblyName = assemblyName;
		m_TypeName = typeName;
		m_Tag = tag;
		m_ConstructParam = constructParam;
		m_AllowMultipleWindow = allowMultipleWindow;
	}
}
