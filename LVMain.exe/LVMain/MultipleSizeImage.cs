using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class MultipleSizeImage : IDisposable
{
	private Dictionary<ImageSizeEnum, Image> m_Images;

	private Dictionary<ImageSizeEnum, Size> m_Size;

	private string m_Name;

	private bool disposedValue;

	// C# has no syntax for parameterized property 'Image'.
	public Image get_Image(ImageSizeEnum size)
	{
		return m_Images[size];
	}

	public void set_Image(ImageSizeEnum size, Image value)
	{
		m_Images[size] = value;
	}

	public MultipleSizeImage(string name)
	{
		m_Name = "";
		disposedValue = false;
		m_Size = new Dictionary<ImageSizeEnum, Size>();
		m_Size.Add(ImageSizeEnum.Small, new Size(16, 16));
		m_Size.Add(ImageSizeEnum.Large, new Size(32, 32));
		m_Images = new Dictionary<ImageSizeEnum, Image>();
		m_Name = name;
	}

	public static MultipleSizeImage LoadFrom(string name, string filename)
	{
		MultipleSizeImage result;
		try
		{
			MultipleSizeImage multipleSizeImage = new MultipleSizeImage(name);
			result = (multipleSizeImage.LoadImage(filename) ? multipleSizeImage : null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static MultipleSizeImage LoadFrom(string name, Image image)
	{
		MultipleSizeImage result;
		try
		{
			MultipleSizeImage multipleSizeImage = new MultipleSizeImage(name);
			foreach (object value in Enum.GetValues(typeof(ImageSizeEnum)))
			{
				ImageSizeEnum imageSizeEnum = (ImageSizeEnum)Conversions.ToInteger(value);
				if (imageSizeEnum != ImageSizeEnum.None)
				{
					image.Tag = name;
					multipleSizeImage.m_Images.Add(imageSizeEnum, image);
				}
			}
			result = multipleSizeImage;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static MultipleSizeImage LoadFrom(string name, Image[] images)
	{
		MultipleSizeImage result;
		try
		{
			MultipleSizeImage multipleSizeImage = new MultipleSizeImage(name);
			foreach (object value in Enum.GetValues(typeof(ImageSizeEnum)))
			{
				ImageSizeEnum imageSizeEnum = (ImageSizeEnum)Conversions.ToInteger(value);
				if (imageSizeEnum != ImageSizeEnum.None)
				{
					if (images[(int)imageSizeEnum] == null)
					{
						multipleSizeImage = null;
						break;
					}
					images[(int)imageSizeEnum].Tag = name;
					multipleSizeImage.m_Images.Add(imageSizeEnum, images[(int)imageSizeEnum]);
				}
			}
			result = multipleSizeImage;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	protected bool LoadImage(string filename)
	{
		bool result;
		foreach (object value in Enum.GetValues(typeof(ImageSizeEnum)))
		{
			ImageSizeEnum imageSizeEnum = (ImageSizeEnum)Conversions.ToInteger(value);
			if (imageSizeEnum == ImageSizeEnum.None)
			{
				continue;
			}
			if (File.Exists(filename))
			{
				try
				{
					Icon icon = new Icon(filename, m_Size[imageSizeEnum]);
					Image image = icon.ToBitmap();
					image.Tag = m_Name;
					icon.Dispose();
					m_Images.Add(imageSizeEnum, image);
				}
				catch (ArgumentException ex)
				{
					ProjectData.SetProjectError(ex);
					ArgumentException ex2 = ex;
					foreach (Image value2 in m_Images.Values)
					{
						value2.Dispose();
					}
					m_Images.Clear();
					result = false;
					ProjectData.ClearProjectError();
					goto IL_0170;
				}
				continue;
			}
			foreach (Image value3 in m_Images.Values)
			{
				value3.Dispose();
			}
			m_Images.Clear();
			result = false;
			goto IL_0170;
		}
		result = true;
		goto IL_0170;
		IL_0170:
		return result;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				foreach (Image value in m_Images.Values)
				{
					value.Dispose();
				}
				m_Images.Clear();
			}
			m_Images = null;
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
