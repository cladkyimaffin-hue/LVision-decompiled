using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mantis.LVision.Win32;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class ImageResizeProvider : IDisposable
{
	private const string ADD_OVERLAY = "iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAYAAADEUlfTAAAABGdBTUEAALGPC/xhBQAAABl0RVh0U29mdHdhcmUAUGFpbnQuTkVUIHYzLjUuNUmK/OAAAACQSURBVBhXY2CAguiD6f+Ndjj9TzmR9x8mBqeVVpj9T3lX+t9oswNCMmRn2n/FRUb/jTc4/A99nfZfd5X1f6P1dv9TDmb/Z9BaYvXf8XkQBjZabvufIWxjyn+teRb/teZa/Nd5ZPtfaZr+f6OFVv+Tt2cgjNeaZv5f6r72f4VePUwHhc1N+K/bYvLfudsHLgkA1qBJ+kHq9CQAAAAASUVORK5CYII=";

	private const string SEARCH_OVERLAY = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAAHNJREFUKFOFkIsNwCAIRMtSpju4lMu4i0mHoj4LKfZrQjzNyx0gix1Vba65RWSN76E7tJVSFEmh+ZvACHWdeuWUksNnikXiAIRV5T6CQjsBzAYB1EeQnohzR+/3OuBtmL+hGg5e7mobmFb3tY130PY7EtA7khSp1xYb10UAAAAASUVORK5CYII=";

	private List<ToolStrip> m_ToolStrips;

	private Dictionary<string, MultipleSizeImage> m_Images;

	private Dictionary<ImageSizeEnum, ImageList> m_ImageLists;

	private bool disposedValue;

	// C# has no syntax for parameterized property 'ImageList'.
	public ImageList get_ImageList(ImageSizeEnum size)
	{
		return m_ImageLists[size];
	}

	public ImageResizeProvider()
	{
		disposedValue = false;
		m_ToolStrips = new List<ToolStrip>();
		m_Images = new Dictionary<string, MultipleSizeImage>();
		m_ImageLists = new Dictionary<ImageSizeEnum, ImageList>();
		m_ImageLists[ImageSizeEnum.Small] = new ImageList();
		m_ImageLists[ImageSizeEnum.Large] = new ImageList();
	}

	public void RegisterToolStrip(ToolStrip ts)
	{
		m_ToolStrips.Add(ts);
		foreach (ToolStripItem item in ts.Items)
		{
			item.ImageScaling = ToolStripItemImageScaling.None;
		}
	}

	public bool AddImage(string name, Image image)
	{
		if (!m_Images.ContainsKey(name))
		{
			MultipleSizeImage multipleSizeImage = MultipleSizeImage.LoadFrom(name, image);
			if (multipleSizeImage == null)
			{
				return false;
			}
			m_Images.Add(name, multipleSizeImage);
			m_ImageLists[ImageSizeEnum.Small].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Small));
			m_ImageLists[ImageSizeEnum.Large].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Large));
		}
		return true;
	}

	public bool AddImages(string name, Image[] images)
	{
		if (!m_Images.ContainsKey(name))
		{
			MultipleSizeImage multipleSizeImage = MultipleSizeImage.LoadFrom(name, images);
			if (multipleSizeImage == null)
			{
				return false;
			}
			m_Images.Add(name, multipleSizeImage);
			m_ImageLists[ImageSizeEnum.Small].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Small));
			m_ImageLists[ImageSizeEnum.Large].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Large));
		}
		return true;
	}

	public bool AddImage(string name, string file)
	{
		if (!m_Images.ContainsKey(name))
		{
			MultipleSizeImage multipleSizeImage = MultipleSizeImage.LoadFrom(name, file);
			if (multipleSizeImage == null)
			{
				return false;
			}
			m_Images.Add(name, multipleSizeImage);
			m_ImageLists[ImageSizeEnum.Small].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Small));
			m_ImageLists[ImageSizeEnum.Large].Images.Add(name, multipleSizeImage.get_Image(ImageSizeEnum.Large));
		}
		return true;
	}

	public Image GetImage(string name, ImageSizeEnum size, bool overlaySearch = false, bool overlayInsert = false)
	{
		if (m_Images.ContainsKey(name))
		{
			Image image = m_Images[name].get_Image(size);
			if (overlayInsert)
			{
				image = DoOverlayInsert(image);
			}
			if (overlaySearch)
			{
				image = DoOverlaySearch(image);
			}
			return image;
		}
		return null;
	}

	protected Image DoOverlay(Image img, Image overlayImage)
	{
		Image image = (Image)img.Clone();
		Graphics graphics = Graphics.FromImage(image);
		Rectangle destRect = checked(new Rectangle(img.Width - overlayImage.Width, img.Height - overlayImage.Height, overlayImage.Width, overlayImage.Height));
		graphics.DrawImage(overlayImage, destRect, new Rectangle(0, 0, overlayImage.Width, overlayImage.Height), GraphicsUnit.Pixel);
		graphics.Flush();
		graphics.Dispose();
		image.Tag = RuntimeHelpers.GetObjectValue(img.Tag);
		return image;
	}

	protected Image DoOverlayInsert(Image img)
	{
		return DoOverlay(img, ImageFromBase64("iVBORw0KGgoAAAANSUhEUgAAAAcAAAAHCAYAAADEUlfTAAAABGdBTUEAALGPC/xhBQAAABl0RVh0U29mdHdhcmUAUGFpbnQuTkVUIHYzLjUuNUmK/OAAAACQSURBVBhXY2CAguiD6f+Ndjj9TzmR9x8mBqeVVpj9T3lX+t9oswNCMmRn2n/FRUb/jTc4/A99nfZfd5X1f6P1dv9TDmb/Z9BaYvXf8XkQBjZabvufIWxjyn+teRb/teZa/Nd5ZPtfaZr+f6OFVv+Tt2cgjNeaZv5f6r72f4VePUwHhc1N+K/bYvLfudsHLgkA1qBJ+kHq9CQAAAAASUVORK5CYII="));
	}

	protected Image DoOverlaySearch(Image img)
	{
		return DoOverlay(img, ImageFromBase64("iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAgY0hSTQAAeiYAAICEAAD6AAAAgOgAAHUwAADqYAAAOpgAABdwnLpRPAAAAHNJREFUKFOFkIsNwCAIRMtSpju4lMu4i0mHoj4LKfZrQjzNyx0gix1Vba65RWSN76E7tJVSFEmh+ZvACHWdeuWUksNnikXiAIRV5T6CQjsBzAYB1EeQnohzR+/3OuBtmL+hGg5e7mobmFb3tY130PY7EtA7khSp1xYb10UAAAAASUVORK5CYII="));
	}

	public void RefreshImages(ToolStrip toolStrip, ImageSizeEnum size)
	{
		foreach (ToolStripItem item in toolStrip.Items)
		{
			if (item.Tag is ICommand)
			{
				if (item.Tag is LVFormCommand)
				{
					item.Image = GetImage(((LVFormCommand)item.Tag).Identity, size, ((LVFormCommand)item.Tag).IsSearchForm, !((LVFormCommand)item.Tag).IsSearchForm);
				}
				else
				{
					item.Image = GetImage(((ICommand)item.Tag).Identity, size);
				}
			}
			else if (item.Image != null)
			{
				if (item.Image.Tag == null)
				{
					item.ImageScaling = ToolStripItemImageScaling.SizeToFit;
					continue;
				}
				item.ImageScaling = ToolStripItemImageScaling.None;
				item.Image = m_Images[Conversions.ToString(item.Image.Tag)].get_Image(size);
			}
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				m_Images.Clear();
				foreach (ImageList value in m_ImageLists.Values)
				{
					value.Dispose();
				}
				m_ImageLists.Clear();
			}
			m_Images = null;
			m_ImageLists = null;
		}
		disposedValue = true;
	}

	public static Image ImageFromBase64(string base64)
	{
		byte[] array = Convert.FromBase64String(base64);
		MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
		memoryStream.Write(array, 0, array.Length);
		return Image.FromStream(memoryStream, useEmbeddedColorManagement: true);
	}

	public static string ImageToBase64(Image image)
	{
		MemoryStream memoryStream = new MemoryStream();
		image.Save(memoryStream, ImageFormat.Png);
		return Convert.ToBase64String(memoryStream.ToArray());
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
