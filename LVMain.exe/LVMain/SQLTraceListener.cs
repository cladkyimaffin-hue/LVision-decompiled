using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LVMain;

public class SQLTraceListener : Stream
{
	private ListView _listview;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 1L;
		}
		set
		{
		}
	}

	public SQLTraceListener(ListView list)
	{
		_listview = list;
	}

	public override void Flush()
	{
	}

	public override void SetLength(long value)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		string[] array = Encoding.UTF8.GetString(buffer, offset, count).Split('\r');
		if (array == null)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (Operators.CompareString(text, "\n", TextCompare: false) != 0)
			{
				ListViewItem listViewItem = _listview.Items.Add(DateAndTime.Now.ToString("hh:mm:ss.ffff"));
				listViewItem.ForeColor = Color.DarkRed;
				listViewItem.BackColor = Color.White;
				listViewItem.SubItems.Add("00:00:00");
				listViewItem.SubItems.Add(text);
				listViewItem.EnsureVisible();
			}
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}
}
