using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class UserHistoryData
{
	public class Execute
	{
		[XmlIgnore]
		internal UserHistoryItem ListItem { get; set; }

		[XmlElement("Image", IsNullable = true)]
		public string ImageString
		{
			get
			{
				string result;
				if (Image == null)
				{
					result = "";
				}
				else
				{
					try
					{
						result = MainToolbars.ImageToBase64(Image);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						result = "";
						ProjectData.ClearProjectError();
					}
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", TextCompare: false) == 0)
				{
					Image = null;
					return;
				}
				try
				{
					Image = MainToolbars.ImageFromBase64(value);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Image = null;
					ProjectData.ClearProjectError();
				}
			}
		}

		[XmlIgnore]
		public Image Image { get; set; }

		public string MessageCode { get; set; }

		public string Assembly { get; set; }

		public string ClassName { get; set; }

		public string ConstructParam { get; set; }

		public LVFormTypeEnum FormType { get; set; }

		public int ID { get; set; }

		public string Identity { get; set; }

		public Execute()
		{
			MessageCode = "";
			Assembly = "";
			ClassName = "";
			ConstructParam = "";
			FormType = LVFormTypeEnum.Other;
			ID = 0;
			Identity = "";
		}

		public Execute(string assemblyName, string className, string messageCode, object constructParam, LVFormTypeEnum formType, int id, Image image)
		{
			MessageCode = "";
			Assembly = "";
			ClassName = "";
			ConstructParam = "";
			FormType = LVFormTypeEnum.Other;
			ID = 0;
			Identity = "";
			Image = image;
			MessageCode = messageCode;
			Assembly = assemblyName;
			ClassName = className;
			if (constructParam == null)
			{
				ConstructParam = "";
			}
			else if (constructParam is string)
			{
				ConstructParam = Conversions.ToString(constructParam);
			}
			else if (constructParam is int)
			{
				ConstructParam = Conversions.ToInteger(constructParam).ToString();
			}
			FormType = formType;
			ID = id;
			Identity = Conversions.ToString((int)FormType) + ":" + Assembly + ":" + ClassName + ":" + Conversions.ToString(ID) + ":" + ConstructParam;
		}
	}

	[XmlAttribute("MaximumHistory")]
	public int MaximumHistory { get; set; }

	public List<Execute> History { get; set; }

	public UserHistoryData()
	{
		MaximumHistory = 10;
		History = new List<Execute>();
	}
}
