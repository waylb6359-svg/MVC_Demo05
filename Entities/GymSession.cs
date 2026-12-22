namespace MVC_Demo05.Entities;

public enum GymSessionStatus
{
    Upcoming,
    Ongoing,
    Completed
}

public class GymSession : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Capacity { get; set; }
    public GymSessionStatus Status => DateTime.Now < StartDate ? GymSessionStatus.Upcoming : DateTime.Now <= EndDate ? GymSessionStatus.Ongoing : GymSessionStatus.Completed;
}



