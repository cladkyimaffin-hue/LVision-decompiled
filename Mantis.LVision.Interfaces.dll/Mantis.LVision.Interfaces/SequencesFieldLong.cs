namespace Mantis.LVision.Interfaces;

public class SequencesFieldLong
{
	public long Id;

	public long Max;

	public SequencesFieldLong(long _id, long count)
	{
		Id = _id;
		Max = checked(_id + count);
	}
}
