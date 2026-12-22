namespace MVC_Demo05.ViewModels.Sessions;

public class GymSessionViewModel
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } = string.Empty;
}
