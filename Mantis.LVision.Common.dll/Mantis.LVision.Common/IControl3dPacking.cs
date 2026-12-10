using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Mantis.LVision.Common;

public interface IControl3dPacking
{
	List<Control3dBox> UnpackedItems { get; set; }

	int Id { get; set; }

	double ContainerZSize { get; set; }

	double ContainerXSize { get; set; }

	double ContainerYSize { get; set; }

	event EventHandler<Control3dSelectedCartonEventArgs> SelectedCarton;

	bool Create(Control parent, decimal width, decimal height, decimal length);

	void Clear();

	void AddBox(List<Control3dBox> boxes);

	void SelectBoxes(List<int> boxes);
}
