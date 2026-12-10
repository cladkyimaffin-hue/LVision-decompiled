using System.Diagnostics;
using System.Runtime.CompilerServices;

// A VB anonymous type. Its properties are settable and only those declared 'Key'
// take part in Equals and GetHashCode, so it cannot be written as a C# anonymous
// type and is declared here instead.
[CompilerGenerated]
[DebuggerDisplay("Index={Index}, Value={Value}")]
internal sealed class VB_AnonymousType_0<T0, T1>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private T0 _Index;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private T1 _Value;

	public T0 Index
	{
		get
		{
			return _Index;
		}
		set
		{
			_Index = value;
		}
	}

	public T1 Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
		}
	}

	[DebuggerHidden]
	public VB_AnonymousType_0(T0 Index, T1 Value)
	{
		_Index = Index;
		_Value = Value;
	}

	[DebuggerHidden]
	public override string ToString()
	{
		return string.Format(null, "{{ Index = {0}, Value = {1} }}", new object[2] { _Index, _Value });
	}
}
