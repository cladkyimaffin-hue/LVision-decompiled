using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms.Design;

namespace Mantis.LVision.Common;

public class MultiLineStringEditor : UITypeEditor
{
	private IWindowsFormsEditorService service;

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (context != null && context.Instance != null && provider != null)
		{
			service = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
			if (service != null)
			{
				string format = null;
				EditorFormat editorFormat = (from object x in context.PropertyDescriptor.Attributes
					where (object)x.GetType() == typeof(EditorFormat)
					select (EditorFormat)x).FirstOrDefault();
				if (editorFormat != null)
				{
					format = editorFormat.Format;
				}
				object objectValue = RuntimeHelpers.GetObjectValue(value);
				DefaultValueAttribute defaultValueAttribute = (from x in context.PropertyDescriptor.Attributes.OfType<DefaultValueAttribute>()
					where (object)x.GetType() == typeof(DefaultValueAttribute)
					select (x)).FirstOrDefault();
				if (defaultValueAttribute != null && defaultValueAttribute.Value != null && objectValue == null)
				{
					objectValue = RuntimeHelpers.GetObjectValue(defaultValueAttribute.Value);
				}
				string InputValue = ((objectValue != null && objectValue.ToString().IndexOf("\r") < 0) ? objectValue.ToString().Replace("\n", "\r\n") : objectValue?.ToString());
				if (MultiLineStringEditorForm.Edit(ref InputValue, context.PropertyDescriptor.Name, format))
				{
					return InputValue;
				}
			}
		}
		return value;
	}

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		if (context != null && context.Instance != null)
		{
			return UITypeEditorEditStyle.Modal;
		}
		return base.GetEditStyle(context);
	}
}
