namespace MVC_Demo05.ViewModels.Members
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}


