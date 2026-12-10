using System;
using System.Runtime.CompilerServices;

namespace Mantis.LVision.Common;

public class PropertySpec
{
	private Attribute[] m_attributes;

	private string m_category;

	private object m_defaultValue;

	private string m_description;

	private string m_editor;

	private string m_name;

	private string m_type;

	private string m_typeConverter;

	private object m_Tag;

	public Attribute[] Attributes
	{
		get
		{
			return m_attributes;
		}
		set
		{
			m_attributes = value;
		}
	}

	public string Category
	{
		get
		{
			return m_category;
		}
		set
		{
			m_category = value;
		}
	}

	public string ConverterTypeName
	{
		get
		{
			return m_typeConverter;
		}
		set
		{
			m_typeConverter = value;
		}
	}

	public object DefaultValue
	{
		get
		{
			return m_defaultValue;
		}
		set
		{
			m_defaultValue = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	public string EditorTypeName
	{
		get
		{
			return m_editor;
		}
		set
		{
			m_editor = value;
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public string TypeName
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public object Tag
	{
		get
		{
			return m_Tag;
		}
		set
		{
			m_Tag = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public PropertySpec(string name, string type)
		: this(name, type, null, null, null)
	{
	}

	public PropertySpec(string name, Type type)
		: this(name, type.AssemblyQualifiedName, null, null, null)
	{
	}

	public PropertySpec(string name, string type, string category)
		: this(name, type, category, null, null)
	{
	}

	public PropertySpec(string name, Type type, string category)
		: this(name, type.AssemblyQualifiedName, category, null, null)
	{
	}

	public PropertySpec(string name, string type, string category, string description)
		: this(name, type, category, description, null)
	{
	}

	public PropertySpec(string name, Type type, string category, string description)
		: this(name, type.AssemblyQualifiedName, category, description, null)
	{
	}

	public PropertySpec(string name, string type, string category, string description, object defaultValue)
	{
		m_name = name;
		m_type = type;
		m_category = category;
		m_description = description;
		m_defaultValue = RuntimeHelpers.GetObjectValue(defaultValue);
		m_attributes = null;
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue)
		: this(name, type.AssemblyQualifiedName, category, description, RuntimeHelpers.GetObjectValue(defaultValue))
	{
	}

	public PropertySpec(string name, string type, string category, string description, object defaultValue, string editor, string typeConverter)
		: this(name, type, category, description, RuntimeHelpers.GetObjectValue(defaultValue))
	{
		m_editor = editor;
		m_typeConverter = typeConverter;
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue, string editor, string typeConverter)
		: this(name, type.AssemblyQualifiedName, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor, typeConverter)
	{
	}

	public PropertySpec(string name, string type, string category, string description, object defaultValue, Type editor, string typeConverter)
		: this(name, type, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor.AssemblyQualifiedName, typeConverter)
	{
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue, Type editor, string typeConverter)
		: this(name, type.AssemblyQualifiedName, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor.AssemblyQualifiedName, typeConverter)
	{
	}

	public PropertySpec(string name, string type, string category, string description, object defaultValue, string editor, Type typeConverter)
		: this(name, type, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor, typeConverter.AssemblyQualifiedName)
	{
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue, string editor, Type typeConverter)
		: this(name, type.AssemblyQualifiedName, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor, typeConverter.AssemblyQualifiedName)
	{
	}

	public PropertySpec(string name, string type, string category, string description, object defaultValue, Type editor, Type typeConverter)
		: this(name, type, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor.AssemblyQualifiedName, typeConverter.AssemblyQualifiedName)
	{
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue, Type editor, Type typeConverter)
		: this(name, type.AssemblyQualifiedName, category, description, RuntimeHelpers.GetObjectValue(defaultValue), editor.AssemblyQualifiedName, typeConverter.AssemblyQualifiedName)
	{
	}

	public PropertySpec(string name, Type type, string category, string description, object defaultValue, Type editor)
		: this(name, type, category, description, RuntimeHelpers.GetObjectValue(defaultValue))
	{
		m_editor = editor.AssemblyQualifiedName;
	}
}
