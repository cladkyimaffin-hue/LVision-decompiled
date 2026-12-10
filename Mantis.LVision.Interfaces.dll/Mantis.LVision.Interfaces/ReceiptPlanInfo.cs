using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

[ComVisible(false)]
public class ReceiptPlanInfo
{
	public class PlanProductStep
	{
		public double Quantity;

		public int StepID;

		public string StepCode;

		public static int Add(int id, double qty, ref PlanProductStep[] buffer)
		{
			if (buffer == null)
			{
				buffer = new PlanProductStep[1];
				buffer[0] = new PlanProductStep
				{
					StepID = id,
					Quantity = qty
				};
				return 0;
			}
			checked
			{
				int num = buffer.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (buffer[i].StepID == id)
					{
						buffer[i].Quantity += qty;
						return i;
					}
				}
				buffer = (PlanProductStep[])Utils.CopyArray(buffer, new PlanProductStep[Microsoft.VisualBasic.Information.UBound(buffer) + 1 + 1]);
				buffer[Microsoft.VisualBasic.Information.UBound(buffer)] = new PlanProductStep
				{
					StepID = id,
					Quantity = qty
				};
				return Microsoft.VisualBasic.Information.UBound(buffer);
			}
		}
	}

	public class PlanProduct
	{
		public int ProducID;

		public double Quantity;

		public int CUItemUnitID;

		public PlanProductStep[] Existing;

		public PlanProductStep[] Previous;

		public static PlanProduct Find(int prdID, PlanProduct[] buffer)
		{
			checked
			{
				if (buffer != null)
				{
					int num = buffer.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						if (buffer[i].ProducID == prdID)
						{
							return buffer[i];
						}
					}
				}
				return null;
			}
		}

		public static int Add(int prdID, double qty, ref PlanProduct[] buffer, int cu)
		{
			if (buffer == null)
			{
				buffer = new PlanProduct[1];
				buffer[0] = new PlanProduct
				{
					ProducID = prdID,
					Quantity = qty,
					CUItemUnitID = cu
				};
				return 0;
			}
			checked
			{
				int num = buffer.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (buffer[i].ProducID == prdID)
					{
						buffer[i].Quantity += qty;
						return i;
					}
				}
				buffer = (PlanProduct[])Utils.CopyArray(buffer, new PlanProduct[Microsoft.VisualBasic.Information.UBound(buffer) + 1 + 1]);
				buffer[Microsoft.VisualBasic.Information.UBound(buffer)] = new PlanProduct
				{
					ProducID = prdID,
					Quantity = qty,
					CUItemUnitID = cu
				};
				return Microsoft.VisualBasic.Information.UBound(buffer);
			}
		}
	}

	public class PlanResult
	{
		public int productID;

		public double Quantity;

		public int StepID;

		public string StepCode;

		public string StepDescription;

		public int ContainerUnitID;

		public double QuantityPerContainer;

		public bool PalletInPallet;

		public int Priority;

		public int LocationID;

		public int ItemUnitID;

		public double TotalQuantity;

		public double SelectedQuantity;

		public int SelectedItemUnitID;

		public int ReceiptProductPlanID;
	}

	public class PlanInProgress
	{
		private PlanInProgressItem[] buffer;

		public int Add(int sessID, int Id, int prdID, double qty)
		{
			if (buffer == null)
			{
				buffer = new PlanInProgressItem[1];
				buffer[0] = new PlanInProgressItem
				{
					PlanProductID = prdID,
					SessionID = sessID,
					Quantity = qty,
					PlanID = Id
				};
				return 0;
			}
			checked
			{
				int num = buffer.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (buffer[i].SessionID == sessID && buffer[i].PlanID == Id && buffer[i].PlanProductID == prdID)
					{
						buffer[i].Quantity += qty;
						return i;
					}
				}
				ref PlanInProgressItem[] reference = ref buffer;
				reference = (PlanInProgressItem[])Utils.CopyArray(reference, new PlanInProgressItem[Microsoft.VisualBasic.Information.UBound(buffer) + 1 + 1]);
				buffer[Microsoft.VisualBasic.Information.UBound(buffer)] = new PlanInProgressItem
				{
					PlanProductID = prdID,
					PlanID = Id,
					SessionID = sessID,
					Quantity = qty
				};
				return Microsoft.VisualBasic.Information.UBound(buffer);
			}
		}

		public void Release(int sessID, int id, int prdid, double quantity)
		{
			double num = 0.0;
			if (buffer == null)
			{
				return;
			}
			checked
			{
				int num2 = buffer.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (quantity <= 0.0)
					{
						break;
					}
					if (buffer[i].SessionID == sessID && buffer[i].PlanID == id && buffer[i].PlanProductID == prdid)
					{
						if (buffer[i].Quantity > quantity)
						{
							buffer[i].Quantity -= quantity;
							quantity = 0.0;
						}
						else
						{
							quantity -= buffer[i].Quantity;
							buffer[i].Quantity = 0.0;
						}
					}
				}
			}
		}

		public double Find(int id, int prdid)
		{
			double num = 0.0;
			checked
			{
				if (buffer != null)
				{
					int num2 = buffer.Length - 1;
					for (int i = 0; i <= num2; i++)
					{
						if (buffer[i].PlanID == id && buffer[i].PlanProductID == prdid)
						{
							num += buffer[i].Quantity;
						}
					}
				}
				return num;
			}
		}
	}

	public class PlanInProgressItem
	{
		public int SessionID;

		public int PlanID;

		public int PlanProductID;

		public double Quantity;
	}
}
