

namespace JobCreator.Models;

public class JobModel

{	
	public int Id { get; set; }
	public JobType JobType {get;set;}
	public Priority Priority {get;set;}
	public DateTime CreatedAt {get;set;}
    public Status Status {get;set;}
}

public enum JobType
{
	Email,
	SMS,
	Telegram
}

public enum Status 
{
	Pending,
	SendToNodeManager,
	Done,
	Cancelled,
	Failed
}

public enum Priority
{
	High,
	Low,
	Critical
}

