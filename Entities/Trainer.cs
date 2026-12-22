using MVC_Demo05.Entities.Enums;

namespace MVC_Demo05.Entities;

public class Trainer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Specialties Specialties { get; set; }
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Address => $"{BuildingNumber} {Street}, {City}";
}

