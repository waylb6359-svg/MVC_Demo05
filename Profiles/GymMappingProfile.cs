using AutoMapper;
using MVC_Demo05.Entities;
using MVC_Demo05.ViewModels.Members;
using MVC_Demo05.ViewModels.Memberships;
using MVC_Demo05.ViewModels.Plans;
using MVC_Demo05.ViewModels.Trainers;

namespace MVC_Demo05.Profiles;

public class GymMappingProfile : Profile
{
    public GymMappingProfile()
    {
        MapMembers();
        MapTrainers();
        MapMemberships();
        CreateMap<Plan, PlanViewModel>();
    }

    private void MapMembers()
    {
        CreateMap<Member, MemberViewModel>().ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));
        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("dd MMM yyyy")));
        CreateMap<Member, EditMemberViewModel>();
        CreateMap<CreateMemberViewModel, Member>().ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.Photo, o => o.Ignore());
        CreateMap<EditMemberViewModel, Member>().ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.Name, o => o.Ignore()).ForMember(d => d.DateOfBirth, o => o.Ignore()).ForMember(d => d.Gender, o => o.Ignore()).ForMember(d => d.Photo, o => o.Ignore());
    }

    private void MapTrainers()
    {
        CreateMap<Trainer, TrainerViewModel>().ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString())).ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.ToString()));
        CreateMap<Trainer, TrainerToUpdateViewModel>();
        CreateMap<CreateTrainerViewModel, Trainer>().ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.HireDate, o => o.Ignore());
        CreateMap<TrainerToUpdateViewModel, Trainer>().ForMember(d => d.Id, o => o.Ignore()).ForMember(d => d.Name, o => o.Ignore()).ForMember(d => d.DateOfBirth, o => o.Ignore()).ForMember(d => d.Gender, o => o.Ignore()).ForMember(d => d.HireDate, o => o.Ignore());
    }

    private void MapMemberships()
    {
        CreateMap<Membership, MembershipViewModel>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member == null ? "Unknown" : s.Member.Name))
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan == null ? "Unknown" : s.Plan.Name));
    }
}


