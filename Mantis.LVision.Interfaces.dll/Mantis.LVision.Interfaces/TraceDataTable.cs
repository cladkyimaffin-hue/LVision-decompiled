namespace Mantis.LVision.Interfaces;

public class TraceDataTable
{
	public string PrimaryKey { get; set; }

	public string DomainField { get; set; }

	public string ForeignKey { get; set; }

	public string[] UpdateFields { get; set; }

	public string[] InsertFields { get; set; }

	public string InsertCommand { get; set; }

	public string DeleteCommand { get; set; }

	public string UpdateCommand { get; set; }

	public bool IsMaster { get; set; }

	public bool InTransaction { get; set; }
}
