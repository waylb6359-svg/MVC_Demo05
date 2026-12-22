namespace MVC_Demo05.Entities;

public class Membership : BaseEntity
{
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public int PlanId { get; set; }
    public Plan? Plan { get; set; }
    public DateTime StartDate { get; set; }
    public int DurationDays { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime EndDate => StartDate.AddDays(DurationDays);
    public bool IsUpcoming => CancelledAt == null && StartDate > DateTime.Now;
    public bool IsCurrent => CancelledAt == null && StartDate <= DateTime.Now && EndDate > DateTime.Now;
    public string Status => CancelledAt != null || EndDate <= DateTime.Now ? "Expired" : IsUpcoming ? "Upcoming" : "Active";
    public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
}


