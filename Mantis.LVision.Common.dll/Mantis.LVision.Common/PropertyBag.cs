using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class PropertyBag : ICustomTypeDescriptor
{
	[Serializable]
	public class PropertySpecCollection : IList
	{
		private ArrayList m_innerArray;

		public int Count => m_innerArray.Count;

		public bool IsFixedSize => false;

		public bool IsReadOnly => false;

		public bool IsSynchronized => false;

		public object SyncRoot => null;

		public PropertySpec this[int index]
		{
			get
			{
				return (PropertySpec)m_innerArray[index];
			}
			set
			{
				m_innerArray[index] = value;
			}
		}

		// C# has no syntax for parameterized property 'IListItem'.
		private object get_IListItem(int index)
		{
			return this[index];
		}

		object IList.get_Item(int index)
		{
			//ILSpy generated this explicit interface implementation from .override directive in get_IListItem
			return this.get_IListItem(index);
		}

		private void set_IListItem(int index, object Value)
		{
			this[index] = (PropertySpec)value;
		}

		void IList.set_Item(int index, object Value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in set_IListItem
			this.set_IListItem(index, Value);
		}

		public PropertySpecCollection()
		{
			m_innerArray = new ArrayList();
		}

		public int Add(PropertySpec value)
		{
			return m_innerArray.Add(value);
		}

		public void AddRange(PropertySpec[] array)
		{
			m_innerArray.AddRange(array);
		}

		public void Clear()
		{
			m_innerArray.Clear();
		}

		void IList.Clear()
		{
			//ILSpy generated this explicit interface implementation from .override directive in Clear
			this.Clear();
		}

		public bool Contains(PropertySpec item)
		{
			return m_innerArray.Contains(item);
		}

		public bool Contains(string name)
		{
			foreach (PropertySpec item in m_innerArray)
			{
				if (Operators.CompareString(item.Name, name, TextCompare: false) == 0)
				{
					return true;
				}
			}
			return false;
		}

		public void CopyTo(PropertySpec[] array)
		{
			m_innerArray.CopyTo(array);
		}

		public void CopyTo(PropertySpec[] array, int index)
		{
			m_innerArray.CopyTo(array, index);
		}

		public IEnumerator GetEnumerator()
		{
			return m_innerArray.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in GetEnumerator
			return this.GetEnumerator();
		}

		public int IndexOf(PropertySpec value)
		{
			return m_innerArray.IndexOf(value);
		}

		public int IndexOf(string name)
		{
			int num = 0;
			foreach (PropertySpec item in m_innerArray)
			{
				if (Operators.CompareString(item.Name, name, TextCompare: false) == 0)
				{
					return num;
				}
				num = checked(num + 1);
			}
			return -1;
		}

		public void Insert(int index, PropertySpec value)
		{
			m_innerArray.Insert(index, value);
		}

		public void Remove(PropertySpec obj)
		{
			m_innerArray.Remove(obj);
		}

		public void Remove(string name)
		{
			int index = IndexOf(name);
			RemoveAt(index);
		}

		public void RemoveAt(int index)
		{
			m_innerArray.RemoveAt(index);
		}

		void IList.RemoveAt(int index)
		{
			//ILSpy generated this explicit interface implementation from .override directive in RemoveAt
			this.RemoveAt(index);
		}

		public PropertySpec[] ToArray()
		{
			return (PropertySpec[])m_innerArray.ToArray(typeof(PropertySpec));
		}

		private void CopyTo(Array array, int index)
		{
			CopyTo((PropertySpec[])array, index);
		}

		void ICollection.CopyTo(Array array, int index)
		{
			//ILSpy generated this explicit interface implementation from .override directive in CopyTo
			this.CopyTo(array, index);
		}

		private int Add(object value)
		{
			return Add((PropertySpec)value);
		}

		int IList.Add(object value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Add
			return this.Add(value);
		}

		private bool Contains(object obj)
		{
			return Contains((PropertySpec)obj);
		}

		bool IList.Contains(object obj)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Contains
			return this.Contains(obj);
		}

		private int IndexOf(object obj)
		{
			return IndexOf((PropertySpec)obj);
		}

		int IList.IndexOf(object obj)
		{
			//ILSpy generated this explicit interface implementation from .override directive in IndexOf
			return this.IndexOf(obj);
		}

		private void Insert(int index, object value)
		{
			Insert(index, (PropertySpec)value);
		}

		void IList.Insert(int index, object value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Insert
			this.Insert(index, value);
		}

		public void Remove(object value)
		{
			Remove((PropertySpec)value);
		}

		void IList.Remove(object value)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Remove
			this.Remove(value);
		}
	}

	public class PropertySpecDescriptor : PropertyDescriptor
	{
		private PropertyBag m_bag;

		private PropertySpec m_item;

		public override Type ComponentType => m_item.GetType();

		public override bool IsReadOnly => Attributes.Matches(ReadOnlyAttribute.Yes);

		public override Type PropertyType => Type.GetType(m_item.TypeName);

		public PropertySpec Item => m_item;

		public PropertyBag Bag => m_bag;

		public PropertySpecDescriptor(PropertySpec item, PropertyBag bag, string name, Attribute[] attrs)
			: base(name, attrs)
		{
			m_bag = bag;
			m_item = item;
		}

		public override bool CanResetValue(object component)
		{
			if (m_item.DefaultValue == null)
			{
				return false;
			}
			return !GetValue(RuntimeHelpers.GetObjectValue(component)).Equals(RuntimeHelpers.GetObjectValue(m_item.DefaultValue));
		}

		public override object GetValue(object component)
		{
			PropertySpecEventArgs e = new PropertySpecEventArgs(m_item, null);
			m_bag.OnGetValue(e);
			return e.Value;
		}

		public override void ResetValue(object component)
		{
			SetValue(RuntimeHelpers.GetObjectValue(component), RuntimeHelpers.GetObjectValue(m_item.DefaultValue));
		}

		public override void SetValue(object component, object value)
		{
			PropertySpecEventArgs e = new PropertySpecEventArgs(m_item, RuntimeHelpers.GetObjectValue(value));
			m_bag.OnSetValue(e);
		}

		public override bool ShouldSerializeValue(object component)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(GetValue(RuntimeHelpers.GetObjectValue(component)));
			if (m_item.DefaultValue == null && objectValue == null)
			{
				return false;
			}
			return !objectValue.Equals(RuntimeHelpers.GetObjectValue(m_item.DefaultValue));
		}
	}

	private string m_defaultProperty;

	private PropertySpecCollection m_properties;

	public string DefaultProperty
	{
		get
		{
			return m_defaultProperty;
		}
		set
		{
			m_defaultProperty = value;
		}
	}

	public PropertySpecCollection Properties => m_properties;

	public event PropertySpecEventHandler GetValue;

	public event PropertySpecEventHandler SetValue;

	public PropertyBag()
	{
		m_defaultProperty = null;
		m_properties = new PropertySpecCollection();
	}

	protected virtual void OnGetValue(PropertySpecEventArgs e)
	{
		GetValue?.Invoke(this, e);
	}

	protected virtual void OnSetValue(PropertySpecEventArgs e)
	{
		SetValue?.Invoke(this, e);
	}

	private AttributeCollection GetAttributes()
	{
		return TypeDescriptor.GetAttributes(this, noCustomTypeDesc: true);
	}

	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAttributes
		return this.GetAttributes();
	}

	private string GetClassName()
	{
		return TypeDescriptor.GetClassName(this, noCustomTypeDesc: true);
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetClassName
		return this.GetClassName();
	}

	private string GetComponentName()
	{
		return TypeDescriptor.GetComponentName(this, noCustomTypeDesc: true);
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetComponentName
		return this.GetComponentName();
	}

	private TypeConverter GetConverter()
	{
		return TypeDescriptor.GetConverter(this, noCustomTypeDesc: true);
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetConverter
		return this.GetConverter();
	}

	private EventDescriptor GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(this, noCustomTypeDesc: true);
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetDefaultEvent
		return this.GetDefaultEvent();
	}

	private PropertyDescriptor GetDefaultProperty()
	{
		PropertySpec propertySpec = null;
		if (DefaultProperty != null)
		{
			int index = m_properties.IndexOf(DefaultProperty);
			propertySpec = m_properties[index];
		}
		if (propertySpec != null)
		{
			return new PropertySpecDescriptor(propertySpec, this, propertySpec.Name, null);
		}
		return null;
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetDefaultProperty
		return this.GetDefaultProperty();
	}

	private object GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(this, editorBaseType, noCustomTypeDesc: true);
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEditor
		return this.GetEditor(editorBaseType);
	}

	private EventDescriptorCollection GetEvents()
	{
		return TypeDescriptor.GetEvents(this, noCustomTypeDesc: true);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEvents
		return this.GetEvents();
	}

	private EventDescriptorCollection GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(this, attributes, noCustomTypeDesc: true);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetEvents
		return this.GetEvents(attributes);
	}

	private PropertyDescriptorCollection GetProperties()
	{
		return ((ICustomTypeDescriptor)this).GetProperties(new Attribute[1]);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetProperties
		return this.GetProperties();
	}

	private PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		ArrayList arrayList = new ArrayList();
		foreach (PropertySpec property in m_properties)
		{
			ArrayList arrayList2 = new ArrayList();
			if (property.Category != null)
			{
				arrayList2.Add(new CategoryAttribute(property.Category));
			}
			if (property.Description != null)
			{
				arrayList2.Add(new DescriptionAttribute(property.Description));
			}
			if (property.EditorTypeName != null)
			{
				arrayList2.Add(new EditorAttribute(property.EditorTypeName, typeof(UITypeEditor)));
			}
			if (property.ConverterTypeName != null)
			{
				arrayList2.Add(new TypeConverterAttribute(property.ConverterTypeName));
			}
			if (property.DefaultValue != null)
			{
				arrayList2.Add(new DefaultValueAttribute(RuntimeHelpers.GetObjectValue(property.DefaultValue)));
			}
			if (property.Attributes != null)
			{
				arrayList2.AddRange(property.Attributes);
			}
			Attribute[] attrs = (Attribute[])arrayList2.ToArray(typeof(Attribute));
			PropertySpecDescriptor value = new PropertySpecDescriptor(property, this, property.Name, attrs);
			arrayList.Add(value);
		}
		PropertyDescriptor[] properties = (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
		return new PropertyDescriptorCollection(properties);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetProperties
		return this.GetProperties(attributes);
	}

	private object GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetPropertyOwner
		return this.GetPropertyOwner(pd);
	}
}
