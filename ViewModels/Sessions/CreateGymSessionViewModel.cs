using System.ComponentModel.DataAnnotations;

namespace MVC_Demo05.ViewModels.Sessions;

public class CreateGymSessionViewModel
{
    [Required, StringLength(120, MinimumLength = 4)]
    public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }
    [Required, DataType(DataType.DateTime), Display(Name = "Start date")]
    public DateTime StartDate { get; set; }
    [Required, DataType(DataType.DateTime), Display(Name = "End date")]
    public DateTime EndDate { get; set; }
    [Range(1, 25)]
    public int Capacity { get; set; }
}
