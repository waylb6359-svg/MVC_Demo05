using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MVC_Demo05.Entities;

namespace MVC_Demo05.ViewModels.Members;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is required"), StringLength(50, MinimumLength = 3), RegularExpression(@"^[a-zA-Z\s]+$")]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$")]
    public string Phone { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    [Range(1, 9000), Display(Name = "Building number")]
    public int BuildingNumber { get; set; }
    [Required]
    public string Street { get; set; } = string.Empty;
    [Required]
    public string City { get; set; } = string.Empty;
    public IFormFile? PhotoFile { get; set; }
}
