using System;
using System.Windows.Forms;

namespace Mantis.LVision.Common;

public interface IConsigmentFromOrder
{
	event EventHandler<ConsigmentFromOrderCreatedEventArgs> ConsigmentFromOrderCreated;

	event EventHandler<FormClosedEventArgs> ConsignmentFormClosed;
}
