using System.ComponentModel.DataAnnotations;
using MVC_Demo05.Entities.Enums;

namespace MVC_Demo05.ViewModels.Trainers;

public class TrainerToUpdateViewModel
{
    public string Name { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$")]
    public string Phone { get; set; } = string.Empty;
    [EnumDataType(typeof(Specialties))]
    public Specialties Specialties { get; set; }
    [Range(1, 9000), Display(Name = "Building number")]
    public int BuildingNumber { get; set; }
    [Required]
    public string Street { get; set; } = string.Empty;
    [Required]
    public string City { get; set; } = string.Empty;
}
