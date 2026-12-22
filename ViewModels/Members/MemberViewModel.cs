namespace MVC_Demo05.ViewModels.Members
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
    }
}


