using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Interfaces;

[Serializable]
public class LinkManagerNodeCollection : IList
{
	private readonly ArrayList _list;

	protected ArrayList InnerList => _list;

	protected IList List => this;

	public int Capacity
	{
		get
		{
			return InnerList.Capacity;
		}
		set
		{
			InnerList.Capacity = value;
		}
	}

	public int Count => _list.Count;

	public bool IsReadOnly => InnerList.IsReadOnly;

	public bool IsFixedSize => InnerList.IsFixedSize;

	public bool IsSynchronized => InnerList.IsSynchronized;

	public object SyncRoot => InnerList.SyncRoot;

	public object this[int index]
	{
		get
		{
			return (LinkManagerNode)List[index];
		}
		set
		{
			List[index] = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public LinkManagerNodeCollection()
	{
		_list = new ArrayList();
	}

	public LinkManagerNodeCollection(int capacity)
	{
		_list = new ArrayList(capacity);
	}

	public void Clear()
	{
		InnerList.Clear();
	}

	void IList.Clear()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Clear
		this.Clear();
	}

	public void RemoveAt(int index)
	{
		InnerList.RemoveAt(index);
	}

	void IList.RemoveAt(int index)
	{
		//ILSpy generated this explicit interface implementation from .override directive in RemoveAt
		this.RemoveAt(index);
	}

	public void CopyTo(Array array, int index)
	{
		InnerList.CopyTo(array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		//ILSpy generated this explicit interface implementation from .override directive in CopyTo
		this.CopyTo(array, index);
	}

	public bool Contains(object value)
	{
		return InnerList.Contains(RuntimeHelpers.GetObjectValue(value));
	}

	bool IList.Contains(object value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Contains
		return this.Contains(value);
	}

	public int Add(object value)
	{
		return InnerList.Add(RuntimeHelpers.GetObjectValue(value));
	}

	int IList.Add(object value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Add
		return this.Add(value);
	}

	public void Remove(object value)
	{
		int index = InnerList.IndexOf(RuntimeHelpers.GetObjectValue(value));
		InnerList.RemoveAt(index);
	}

	void IList.Remove(object value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Remove
		this.Remove(value);
	}

	public int IndexOf(object value)
	{
		return InnerList.IndexOf(RuntimeHelpers.GetObjectValue(value));
	}

	int IList.IndexOf(object value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in IndexOf
		return this.IndexOf(value);
	}

	public void Insert(int index, object value)
	{
		InnerList.Insert(index, RuntimeHelpers.GetObjectValue(value));
	}

	void IList.Insert(int index, object value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in Insert
		this.Insert(index, value);
	}

	public IEnumerator GetEnumerator()
	{
		return InnerList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEnumerator
		return this.GetEnumerator();
	}
}
