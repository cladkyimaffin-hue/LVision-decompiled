using System;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Common;

public class CPackTypeHierarchy : IDisposable
{
	public int[] ID;

	public string[] Description;

	public string[] Code;

	public string[] PackTypeCode;

	public double[] Quantity;

	public double[] OriginalQuantity;

	public double[] NetWeight;

	public double[] DeadWeight;

	public double[] Volume;

	public double[] WeightConversion;

	public int[] Rounding;

	public double[] VolumeConversion;

	public double[] Length;

	public double[] Width;

	public double[] Height;

	public bool[] EmptyDimensionsLED;

	public bool[] MinReceivingLED;

	public UseLevel[] UseLevelCode;

	public bool[] AlternateStockUnitLED;

	public Dimension[] DimensionCode;

	public bool[] ConsumerLED;

	public bool[] ContainerLED;

	public bool[] VariableDeadWeightLED;

	public int[] LengthUnitID;

	public int[] VolumeUnitID;

	public int[] WeightUnitID;

	public void AppendTo(CPackTypeHierarchy pHier)
	{
		checked
		{
			if (ID != null)
			{
				int num = ID.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					ref int[] iD = ref pHier.ID;
					iD = (int[])Utils.CopyArray(iD, new int[Information.UBound(pHier.ID) + 1 + 1]);
					pHier.ID[Information.UBound(pHier.ID)] = ID[i];
				}
			}
			if (DeadWeight != null)
			{
				int num2 = DeadWeight.Length - 1;
				for (int i = 0; i <= num2; i++)
				{
					ref double[] deadWeight = ref pHier.DeadWeight;
					deadWeight = (double[])Utils.CopyArray(deadWeight, new double[Information.UBound(pHier.DeadWeight) + 1 + 1]);
					pHier.DeadWeight[Information.UBound(pHier.DeadWeight)] = DeadWeight[i];
				}
			}
			if (UseLevelCode != null)
			{
				int num3 = UseLevelCode.Length - 1;
				for (int i = 0; i <= num3; i++)
				{
					ref UseLevel[] useLevelCode = ref pHier.UseLevelCode;
					useLevelCode = (UseLevel[])Utils.CopyArray(useLevelCode, new UseLevel[Information.UBound(pHier.UseLevelCode) + 1 + 1]);
					pHier.UseLevelCode[Information.UBound(pHier.UseLevelCode)] = UseLevelCode[i];
				}
			}
			if (AlternateStockUnitLED != null)
			{
				int num4 = AlternateStockUnitLED.Length - 1;
				for (int i = 0; i <= num4; i++)
				{
					ref bool[] alternateStockUnitLED = ref pHier.AlternateStockUnitLED;
					alternateStockUnitLED = (bool[])Utils.CopyArray(alternateStockUnitLED, new bool[Information.UBound(pHier.AlternateStockUnitLED) + 1 + 1]);
					pHier.AlternateStockUnitLED[Information.UBound(pHier.AlternateStockUnitLED)] = AlternateStockUnitLED[i];
				}
			}
			if (Description != null)
			{
				int num5 = Description.Length - 1;
				for (int i = 0; i <= num5; i++)
				{
					ref string[] description = ref pHier.Description;
					description = (string[])Utils.CopyArray(description, new string[Information.UBound(pHier.Description) + 1 + 1]);
					pHier.Description[Information.UBound(pHier.Description)] = Description[i];
				}
			}
			if (Code != null)
			{
				int num6 = Code.Length - 1;
				for (int i = 0; i <= num6; i++)
				{
					ref string[] code = ref pHier.Code;
					code = (string[])Utils.CopyArray(code, new string[Information.UBound(pHier.Code) + 1 + 1]);
					pHier.Code[Information.UBound(pHier.Code)] = Code[i];
				}
			}
			if (DimensionCode != null)
			{
				int num7 = DimensionCode.Length - 1;
				for (int i = 0; i <= num7; i++)
				{
					ref Dimension[] dimensionCode = ref pHier.DimensionCode;
					dimensionCode = (Dimension[])Utils.CopyArray(dimensionCode, new Dimension[Information.UBound(pHier.DimensionCode) + 1 + 1]);
					pHier.DimensionCode[Information.UBound(pHier.DimensionCode)] = DimensionCode[i];
				}
			}
			if (EmptyDimensionsLED != null)
			{
				int num8 = EmptyDimensionsLED.Length - 1;
				for (int i = 0; i <= num8; i++)
				{
					ref bool[] emptyDimensionsLED = ref pHier.EmptyDimensionsLED;
					emptyDimensionsLED = (bool[])Utils.CopyArray(emptyDimensionsLED, new bool[Information.UBound(pHier.EmptyDimensionsLED) + 1 + 1]);
					pHier.EmptyDimensionsLED[Information.UBound(pHier.EmptyDimensionsLED)] = EmptyDimensionsLED[i];
				}
			}
			if (Height != null)
			{
				int num9 = Height.Length - 1;
				for (int i = 0; i <= num9; i++)
				{
					ref double[] height = ref pHier.Height;
					height = (double[])Utils.CopyArray(height, new double[Information.UBound(pHier.Height) + 1 + 1]);
					pHier.Height[Information.UBound(pHier.Height)] = Height[i];
				}
			}
			if (Length != null)
			{
				int num10 = Length.Length - 1;
				for (int i = 0; i <= num10; i++)
				{
					ref double[] length = ref pHier.Length;
					length = (double[])Utils.CopyArray(length, new double[Information.UBound(pHier.Length) + 1 + 1]);
					pHier.Length[Information.UBound(pHier.Length)] = Length[i];
				}
			}
			if (MinReceivingLED != null)
			{
				int num11 = MinReceivingLED.Length - 1;
				for (int i = 0; i <= num11; i++)
				{
					ref bool[] minReceivingLED = ref pHier.MinReceivingLED;
					minReceivingLED = (bool[])Utils.CopyArray(minReceivingLED, new bool[Information.UBound(pHier.MinReceivingLED) + 1 + 1]);
					pHier.MinReceivingLED[Information.UBound(pHier.MinReceivingLED)] = MinReceivingLED[i];
				}
			}
			if (ConsumerLED != null)
			{
				int num12 = ConsumerLED.Length - 1;
				for (int i = 0; i <= num12; i++)
				{
					ref bool[] consumerLED = ref pHier.ConsumerLED;
					consumerLED = (bool[])Utils.CopyArray(consumerLED, new bool[Information.UBound(pHier.ConsumerLED) + 1 + 1]);
					pHier.ConsumerLED[Information.UBound(pHier.ConsumerLED)] = ConsumerLED[i];
				}
			}
			if (ContainerLED != null)
			{
				int num13 = ContainerLED.Length - 1;
				for (int i = 0; i <= num13; i++)
				{
					ref bool[] containerLED = ref pHier.ContainerLED;
					containerLED = (bool[])Utils.CopyArray(containerLED, new bool[Information.UBound(pHier.ContainerLED) + 1 + 1]);
					pHier.ContainerLED[Information.UBound(pHier.ContainerLED)] = ContainerLED[i];
				}
			}
			if (VariableDeadWeightLED != null)
			{
				int num14 = VariableDeadWeightLED.Length - 1;
				for (int i = 0; i <= num14; i++)
				{
					ref bool[] variableDeadWeightLED = ref pHier.VariableDeadWeightLED;
					variableDeadWeightLED = (bool[])Utils.CopyArray(variableDeadWeightLED, new bool[Information.UBound(pHier.VariableDeadWeightLED) + 1 + 1]);
					pHier.VariableDeadWeightLED[Information.UBound(pHier.VariableDeadWeightLED)] = VariableDeadWeightLED[i];
				}
			}
			if (NetWeight != null)
			{
				int num15 = NetWeight.Length - 1;
				for (int i = 0; i <= num15; i++)
				{
					ref double[] netWeight = ref pHier.NetWeight;
					netWeight = (double[])Utils.CopyArray(netWeight, new double[Information.UBound(pHier.NetWeight) + 1 + 1]);
					pHier.NetWeight[Information.UBound(pHier.NetWeight)] = NetWeight[i];
				}
			}
			if (LengthUnitID != null)
			{
				int num16 = LengthUnitID.Length - 1;
				for (int i = 0; i <= num16; i++)
				{
					ref int[] lengthUnitID = ref pHier.LengthUnitID;
					lengthUnitID = (int[])Utils.CopyArray(lengthUnitID, new int[Information.UBound(pHier.LengthUnitID) + 1 + 1]);
					pHier.LengthUnitID[Information.UBound(pHier.LengthUnitID)] = LengthUnitID[i];
				}
			}
			if (VolumeUnitID != null)
			{
				int num17 = VolumeUnitID.Length - 1;
				for (int i = 0; i <= num17; i++)
				{
					ref int[] volumeUnitID = ref pHier.VolumeUnitID;
					volumeUnitID = (int[])Utils.CopyArray(volumeUnitID, new int[Information.UBound(pHier.VolumeUnitID) + 1 + 1]);
					pHier.VolumeUnitID[Information.UBound(pHier.VolumeUnitID)] = VolumeUnitID[i];
				}
			}
			if (WeightUnitID != null)
			{
				int num18 = WeightUnitID.Length - 1;
				for (int i = 0; i <= num18; i++)
				{
					ref int[] weightUnitID = ref pHier.WeightUnitID;
					weightUnitID = (int[])Utils.CopyArray(weightUnitID, new int[Information.UBound(pHier.WeightUnitID) + 1 + 1]);
					pHier.WeightUnitID[Information.UBound(pHier.WeightUnitID)] = WeightUnitID[i];
				}
			}
			if (PackTypeCode != null)
			{
				int num19 = PackTypeCode.Length - 1;
				for (int i = 0; i <= num19; i++)
				{
					ref string[] packTypeCode = ref pHier.PackTypeCode;
					packTypeCode = (string[])Utils.CopyArray(packTypeCode, new string[Information.UBound(pHier.PackTypeCode) + 1 + 1]);
					pHier.PackTypeCode[Information.UBound(pHier.PackTypeCode)] = PackTypeCode[i];
				}
			}
			if (Quantity != null)
			{
				int num20 = Quantity.Length - 1;
				for (int i = 0; i <= num20; i++)
				{
					ref double[] quantity = ref pHier.Quantity;
					quantity = (double[])Utils.CopyArray(quantity, new double[Information.UBound(pHier.Quantity) + 1 + 1]);
					pHier.Quantity[Information.UBound(pHier.Quantity)] = Quantity[i];
				}
			}
			if (OriginalQuantity != null)
			{
				int num21 = OriginalQuantity.Length - 1;
				for (int i = 0; i <= num21; i++)
				{
					ref double[] originalQuantity = ref pHier.OriginalQuantity;
					originalQuantity = (double[])Utils.CopyArray(originalQuantity, new double[Information.UBound(pHier.OriginalQuantity) + 1 + 1]);
					pHier.OriginalQuantity[Information.UBound(pHier.OriginalQuantity)] = OriginalQuantity[i];
				}
			}
			if (Volume != null)
			{
				int num22 = Volume.Length - 1;
				for (int i = 0; i <= num22; i++)
				{
					ref double[] volume = ref pHier.Volume;
					volume = (double[])Utils.CopyArray(volume, new double[Information.UBound(pHier.Volume) + 1 + 1]);
					pHier.Volume[Information.UBound(pHier.Volume)] = Volume[i];
				}
			}
			if (VolumeConversion != null)
			{
				int num23 = VolumeConversion.Length - 1;
				for (int i = 0; i <= num23; i++)
				{
					ref double[] volumeConversion = ref pHier.VolumeConversion;
					volumeConversion = (double[])Utils.CopyArray(volumeConversion, new double[Information.UBound(pHier.VolumeConversion) + 1 + 1]);
					pHier.VolumeConversion[Information.UBound(pHier.VolumeConversion)] = VolumeConversion[i];
				}
			}
			if (WeightConversion != null)
			{
				int num24 = WeightConversion.Length - 1;
				for (int i = 0; i <= num24; i++)
				{
					ref double[] weightConversion = ref pHier.WeightConversion;
					weightConversion = (double[])Utils.CopyArray(weightConversion, new double[Information.UBound(pHier.WeightConversion) + 1 + 1]);
					pHier.WeightConversion[Information.UBound(pHier.WeightConversion)] = WeightConversion[i];
				}
			}
			if (Rounding != null)
			{
				int num25 = Rounding.Length - 1;
				for (int i = 0; i <= num25; i++)
				{
					ref int[] rounding = ref pHier.Rounding;
					rounding = (int[])Utils.CopyArray(rounding, new int[Information.UBound(pHier.Rounding) + 1 + 1]);
					pHier.Rounding[Information.UBound(pHier.Rounding)] = Rounding[i];
				}
			}
			if (Width != null)
			{
				int num26 = Width.Length - 1;
				for (int i = 0; i <= num26; i++)
				{
					ref double[] width = ref pHier.Width;
					width = (double[])Utils.CopyArray(width, new double[Information.UBound(pHier.Width) + 1 + 1]);
					pHier.Width[Information.UBound(pHier.Width)] = Width[i];
				}
			}
		}
	}

	public CPackTypeHierarchy Copy(int fromID)
	{
		checked
		{
			int num = ID.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (fromID == ID[i])
				{
					CPackTypeHierarchy cPackTypeHierarchy = new CPackTypeHierarchy();
					if (ID != null)
					{
						cPackTypeHierarchy.ID = new int[1];
						cPackTypeHierarchy.ID[0] = ID[i];
					}
					if (DeadWeight != null)
					{
						cPackTypeHierarchy.DeadWeight = new double[1];
						cPackTypeHierarchy.DeadWeight[0] = DeadWeight[i];
					}
					if (Description != null)
					{
						cPackTypeHierarchy.Description = new string[1];
						cPackTypeHierarchy.Description[0] = Description[i];
					}
					if (Code != null)
					{
						cPackTypeHierarchy.Code = new string[1];
						cPackTypeHierarchy.Code[0] = Code[i];
					}
					if (DimensionCode != null)
					{
						cPackTypeHierarchy.DimensionCode = new Dimension[1];
						cPackTypeHierarchy.DimensionCode[0] = DimensionCode[i];
					}
					if (AlternateStockUnitLED != null)
					{
						cPackTypeHierarchy.AlternateStockUnitLED = new bool[1];
						cPackTypeHierarchy.AlternateStockUnitLED[0] = AlternateStockUnitLED[i];
					}
					if (UseLevelCode != null)
					{
						cPackTypeHierarchy.UseLevelCode = new UseLevel[1];
						cPackTypeHierarchy.UseLevelCode[0] = UseLevelCode[i];
					}
					if (EmptyDimensionsLED != null)
					{
						cPackTypeHierarchy.EmptyDimensionsLED = new bool[1];
						cPackTypeHierarchy.EmptyDimensionsLED[0] = EmptyDimensionsLED[i];
					}
					if (Height != null)
					{
						cPackTypeHierarchy.Height = new double[1];
						cPackTypeHierarchy.Height[0] = Height[i];
					}
					if (Length != null)
					{
						cPackTypeHierarchy.Length = new double[1];
						cPackTypeHierarchy.Length[0] = Length[i];
					}
					if (MinReceivingLED != null)
					{
						cPackTypeHierarchy.MinReceivingLED = new bool[1];
						cPackTypeHierarchy.MinReceivingLED[0] = MinReceivingLED[i];
					}
					if (ConsumerLED != null)
					{
						cPackTypeHierarchy.ConsumerLED = new bool[1];
						cPackTypeHierarchy.ConsumerLED[0] = ConsumerLED[i];
					}
					if (ContainerLED != null)
					{
						cPackTypeHierarchy.ContainerLED = new bool[1];
						cPackTypeHierarchy.ContainerLED[0] = ContainerLED[i];
					}
					if (VariableDeadWeightLED != null)
					{
						cPackTypeHierarchy.VariableDeadWeightLED = new bool[1];
						cPackTypeHierarchy.VariableDeadWeightLED[0] = VariableDeadWeightLED[i];
					}
					if (NetWeight != null)
					{
						cPackTypeHierarchy.NetWeight = new double[1];
						cPackTypeHierarchy.NetWeight[0] = NetWeight[i];
					}
					if (LengthUnitID != null)
					{
						cPackTypeHierarchy.LengthUnitID = new int[1];
						cPackTypeHierarchy.LengthUnitID[0] = LengthUnitID[i];
					}
					if (VolumeUnitID != null)
					{
						cPackTypeHierarchy.VolumeUnitID = new int[1];
						cPackTypeHierarchy.VolumeUnitID[0] = VolumeUnitID[i];
					}
					if (WeightUnitID != null)
					{
						cPackTypeHierarchy.WeightUnitID = new int[1];
						cPackTypeHierarchy.WeightUnitID[0] = WeightUnitID[i];
					}
					if (PackTypeCode != null)
					{
						cPackTypeHierarchy.PackTypeCode = new string[1];
						cPackTypeHierarchy.PackTypeCode[0] = PackTypeCode[i];
					}
					if (Quantity != null)
					{
						cPackTypeHierarchy.Quantity = new double[1];
						cPackTypeHierarchy.Quantity[0] = Quantity[i];
					}
					if (OriginalQuantity != null)
					{
						cPackTypeHierarchy.OriginalQuantity = new double[1];
						cPackTypeHierarchy.OriginalQuantity[0] = OriginalQuantity[i];
					}
					if (Volume != null)
					{
						cPackTypeHierarchy.Volume = new double[1];
						cPackTypeHierarchy.Volume[0] = Volume[i];
					}
					if (VolumeConversion != null)
					{
						cPackTypeHierarchy.VolumeConversion = new double[1];
						cPackTypeHierarchy.VolumeConversion[0] = VolumeConversion[i];
					}
					if (WeightConversion != null)
					{
						cPackTypeHierarchy.WeightConversion = new double[1];
						cPackTypeHierarchy.WeightConversion[0] = WeightConversion[i];
					}
					if (Rounding != null)
					{
						cPackTypeHierarchy.Rounding = new int[1];
						cPackTypeHierarchy.Rounding[0] = Rounding[i];
					}
					if (Width != null)
					{
						cPackTypeHierarchy.Width = new double[1];
						cPackTypeHierarchy.Width[0] = Width[i];
					}
					return cPackTypeHierarchy;
				}
			}
			return null;
		}
	}

	[DebuggerStepThrough]
	public CPackTypeHierarchy Copy()
	{
		CPackTypeHierarchy cPackTypeHierarchy = new CPackTypeHierarchy();
		checked
		{
			if (ID != null)
			{
				cPackTypeHierarchy.ID = new int[ID.Length - 1 + 1];
				ID.CopyTo(cPackTypeHierarchy.ID, 0);
			}
			if (Description != null)
			{
				cPackTypeHierarchy.Description = new string[Description.Length - 1 + 1];
				Description.CopyTo(cPackTypeHierarchy.Description, 0);
			}
			if (Code != null)
			{
				cPackTypeHierarchy.Code = new string[Code.Length - 1 + 1];
				Code.CopyTo(cPackTypeHierarchy.Code, 0);
			}
			if (DimensionCode != null)
			{
				cPackTypeHierarchy.DimensionCode = new Dimension[DimensionCode.Length - 1 + 1];
				DimensionCode.CopyTo(cPackTypeHierarchy.DimensionCode, 0);
			}
			if (AlternateStockUnitLED != null)
			{
				cPackTypeHierarchy.AlternateStockUnitLED = new bool[AlternateStockUnitLED.Length - 1 + 1];
				AlternateStockUnitLED.CopyTo(cPackTypeHierarchy.AlternateStockUnitLED, 0);
			}
			if (UseLevelCode != null)
			{
				cPackTypeHierarchy.UseLevelCode = new UseLevel[UseLevelCode.Length - 1 + 1];
				UseLevelCode.CopyTo(cPackTypeHierarchy.UseLevelCode, 0);
			}
			if (Quantity != null)
			{
				cPackTypeHierarchy.Quantity = new double[Quantity.Length - 1 + 1];
				Quantity.CopyTo(cPackTypeHierarchy.Quantity, 0);
			}
			if (OriginalQuantity != null)
			{
				cPackTypeHierarchy.OriginalQuantity = new double[OriginalQuantity.Length - 1 + 1];
				OriginalQuantity.CopyTo(cPackTypeHierarchy.OriginalQuantity, 0);
			}
			if (PackTypeCode != null)
			{
				cPackTypeHierarchy.PackTypeCode = new string[PackTypeCode.Length - 1 + 1];
				PackTypeCode.CopyTo(cPackTypeHierarchy.PackTypeCode, 0);
			}
			if (NetWeight != null)
			{
				cPackTypeHierarchy.NetWeight = new double[NetWeight.Length - 1 + 1];
				NetWeight.CopyTo(cPackTypeHierarchy.NetWeight, 0);
			}
			if (LengthUnitID != null)
			{
				cPackTypeHierarchy.LengthUnitID = new int[LengthUnitID.Length - 1 + 1];
				LengthUnitID.CopyTo(cPackTypeHierarchy.LengthUnitID, 0);
			}
			if (VolumeUnitID != null)
			{
				cPackTypeHierarchy.VolumeUnitID = new int[VolumeUnitID.Length - 1 + 1];
				VolumeUnitID.CopyTo(cPackTypeHierarchy.VolumeUnitID, 0);
			}
			if (WeightUnitID != null)
			{
				cPackTypeHierarchy.WeightUnitID = new int[WeightUnitID.Length - 1 + 1];
				WeightUnitID.CopyTo(cPackTypeHierarchy.WeightUnitID, 0);
			}
			if (DeadWeight != null)
			{
				cPackTypeHierarchy.DeadWeight = new double[DeadWeight.Length - 1 + 1];
				DeadWeight.CopyTo(cPackTypeHierarchy.DeadWeight, 0);
			}
			if (Volume != null)
			{
				cPackTypeHierarchy.Volume = new double[Volume.Length - 1 + 1];
				Volume.CopyTo(cPackTypeHierarchy.Volume, 0);
			}
			if (WeightConversion != null)
			{
				cPackTypeHierarchy.WeightConversion = new double[WeightConversion.Length - 1 + 1];
				WeightConversion.CopyTo(cPackTypeHierarchy.WeightConversion, 0);
			}
			if (Rounding != null)
			{
				cPackTypeHierarchy.Rounding = new int[Rounding.Length - 1 + 1];
				Rounding.CopyTo(cPackTypeHierarchy.Rounding, 0);
			}
			if (VolumeConversion != null)
			{
				cPackTypeHierarchy.VolumeConversion = new double[VolumeConversion.Length - 1 + 1];
				VolumeConversion.CopyTo(cPackTypeHierarchy.VolumeConversion, 0);
			}
			if (Length != null)
			{
				cPackTypeHierarchy.Length = new double[Length.Length - 1 + 1];
				Length.CopyTo(cPackTypeHierarchy.Length, 0);
			}
			if (Width != null)
			{
				cPackTypeHierarchy.Width = new double[Width.Length - 1 + 1];
				Width.CopyTo(cPackTypeHierarchy.Width, 0);
			}
			if (Height != null)
			{
				cPackTypeHierarchy.Height = new double[Height.Length - 1 + 1];
				Height.CopyTo(cPackTypeHierarchy.Height, 0);
			}
			if (EmptyDimensionsLED != null)
			{
				cPackTypeHierarchy.EmptyDimensionsLED = new bool[EmptyDimensionsLED.Length - 1 + 1];
				EmptyDimensionsLED.CopyTo(cPackTypeHierarchy.EmptyDimensionsLED, 0);
			}
			if (MinReceivingLED != null)
			{
				cPackTypeHierarchy.MinReceivingLED = new bool[MinReceivingLED.Length - 1 + 1];
				MinReceivingLED.CopyTo(cPackTypeHierarchy.MinReceivingLED, 0);
			}
			if (ConsumerLED != null)
			{
				cPackTypeHierarchy.ConsumerLED = new bool[ConsumerLED.Length - 1 + 1];
				ConsumerLED.CopyTo(cPackTypeHierarchy.ConsumerLED, 0);
			}
			if (ContainerLED != null)
			{
				cPackTypeHierarchy.ContainerLED = new bool[ContainerLED.Length - 1 + 1];
				ContainerLED.CopyTo(cPackTypeHierarchy.ContainerLED, 0);
			}
			if (VariableDeadWeightLED != null)
			{
				cPackTypeHierarchy.VariableDeadWeightLED = new bool[VariableDeadWeightLED.Length - 1 + 1];
				VariableDeadWeightLED.CopyTo(cPackTypeHierarchy.VariableDeadWeightLED, 0);
			}
			return cPackTypeHierarchy;
		}
	}

	public void Dispose()
	{
		AlternateStockUnitLED = null;
		Code = null;
		ConsumerLED = null;
		ContainerLED = null;
		VariableDeadWeightLED = null;
		DeadWeight = null;
		Description = null;
		DimensionCode = null;
		EmptyDimensionsLED = null;
		Height = null;
		ID = null;
		Length = null;
		MinReceivingLED = null;
		NetWeight = null;
		LengthUnitID = null;
		VolumeUnitID = null;
		WeightUnitID = null;
		OriginalQuantity = null;
		PackTypeCode = null;
		Quantity = null;
		UseLevelCode = null;
		Volume = null;
		VolumeConversion = null;
		WeightConversion = null;
		Rounding = null;
		Width = null;
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
