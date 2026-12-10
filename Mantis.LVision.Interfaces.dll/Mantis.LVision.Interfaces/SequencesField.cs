namespace Mantis.LVision.Interfaces;

public class SequencesField
{
	public int Id;

	public int Max;

	public SequencesField(int _id, int count)
	{
		Id = _id;
		Max = checked(_id + count);
	}
}
