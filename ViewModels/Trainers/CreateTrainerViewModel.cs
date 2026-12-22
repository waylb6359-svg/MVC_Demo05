using System.ComponentModel.DataAnnotations;
using MVC_Demo05.Entities;
using MVC_Demo05.Entities.Enums;

namespace MVC_Demo05.ViewModels.Trainers;

public class CreateTrainerViewModel
{
    [Required, StringLength(60, MinimumLength = 3), RegularExpression(@"^[a-zA-Z\s]+$")]
    public string Name { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$")]
    public string Phone { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    [EnumDataType(typeof(Specialties))]
    public Specialties Specialties { get; set; }
    [Range(1, 9000), Display(Name = "Building number")]
    public int BuildingNumber { get; set; }
    [Required, RegularExpression(@"^[a-zA-Z0-9\s]+$")]
    public string Street { get; set; } = string.Empty;
    [Required, RegularExpression(@"^[a-zA-Z\s]+$")]
    public string City { get; set; } = string.Empty;
}
