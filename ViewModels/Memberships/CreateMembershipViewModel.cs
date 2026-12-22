using System.ComponentModel.DataAnnotations;

namespace MVC_Demo05.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Choose an active plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start date")]
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    }
}


