using System.Collections.Generic;
using System.Data;

namespace Mantis.LVision.Interfaces;

public class EventManagerAddOn
{
	public class TaskDeletedEventArgs
	{
		public ILVisionForm Arguments;

		public IDbConnection Con;

		public IDbTransaction Trans;

		public int TaskID;

		public string Where;
	}

	public class ShipContainerCheckedEventArgs
	{
		public ILVisionForm Arguments;

		public IDbConnection Con;

		public IDbTransaction Trans;

		public int ShipContainerID;
	}

	public class ManifestClosedEventArgs
	{
		public ILVisionForm Arguments;

		public int ManifestID;

		public int AgencyID;
	}

	public class ManifestCancelEventArgs : ManifestClosedEventArgs
	{
	}

	public class ManifestAddPackageEventArgs : ManifestClosedEventArgs
	{
	}

	public class ManifestDeletePackageEventArgs : ManifestClosedEventArgs
	{
		public List<int> ManifestCargoDetailIDs;
	}

	public class OrderShipmentStatusChangedEventArgs
	{
		public ILVisionForm Arguments;

		public int OrderShipmentID;

		public string OrderShipmentWhere;

		public int oldStatusID;

		public int newStatusID;
	}

	public class OrderShipItemOrderStatusChangedEventArgs
	{
		public ILVisionForm Arguments { get; set; }

		public int StatusID { get; set; }

		public List<int> OrderShipitemID { get; set; }

		public string TransactionCode { get; set; }

		public IDbConnection Connection { get; set; }

		public IDbTransaction Transaction { get; set; }
	}

	public delegate void TaskDeletedEventHanlder(TaskDeletedEventArgs e);

	public TaskDeletedEventHanlder OnDeleteTask;

	public virtual void OnOrderShipmentStatusChanged(OrderShipmentStatusChangedEventArgs e)
	{
	}

	public virtual void OnOrderShipItemStatusChanged(OrderShipItemOrderStatusChangedEventArgs e)
	{
	}

	public virtual void OnManifestDeletePackage(ManifestDeletePackageEventArgs e)
	{
	}

	public virtual void OnManifestAddPackage(ManifestAddPackageEventArgs e)
	{
	}

	public virtual void OnManifestCancel(ManifestCancelEventArgs e)
	{
	}

	public virtual void OnManifestClosed(ManifestClosedEventArgs e)
	{
	}

	public virtual void OnShipContainerChecked(ShipContainerCheckedEventArgs e)
	{
	}

	public virtual void OnAfterCommit(ILVisionForm args, IDbConnection con)
	{
	}

	public virtual void OnBeforeCommit(ILVisionForm args, IDbTransaction trans)
	{
	}

	public virtual void OnInitialize(ILVisionForm args)
	{
	}

	public virtual void OnClose(ILVisionForm args)
	{
	}
}
