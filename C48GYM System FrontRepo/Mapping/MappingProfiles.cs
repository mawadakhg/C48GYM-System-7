using AutoMapper;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Mapping
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.PhotoUrl, opt => opt.Ignore());

            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom((src, dest) => src.StartDate.ToString("dd MMM yyyy")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom((src, dest) => src.EndDate.ToString("dd MMM yyyy")))
                .ForMember(dest => dest.Status, opt => opt.MapFrom((src, dest) => src.Status));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom((src, dest) => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom((src, dest) => src.DateOfBirth.ToString("dd MMM yyyy")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom((src, dest) => $"{src.Address.BuildingNumber} {src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.PhotoUrl, opt => opt.Ignore())
                .ForMember(dest => dest.PlanName, opt => opt.Ignore())
                .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore())
                .ForMember(dest => dest.MembershipStartDate, opt => opt.Ignore())
                .ForMember(dest => dest.MembershipEndDate, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    var current = src.Memberships
                        .Where(ms => ms.EndDate > DateTime.Now)
                        .OrderByDescending(ms => ms.EndDate)
                        .FirstOrDefault();

                    if (current is null) return;

                    dest.PlanName = current.Plan.Name;
                    dest.MembershipStatus = current.Status;
                    dest.MembershipStartDate = current.StartDate.ToString("dd MMM yyyy");
                    dest.MembershipEndDate = current.EndDate.ToString("dd MMM yyyy");
                });

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Memberships, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.MapFrom((src, dest) => new Address
                {
                    BuildingNumber = src.BuildingNumber!.Value,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.PhotoUrl, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoFile, opt => opt.Ignore())
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Memberships, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber!.Value;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom((src, dest) => src.Specialization.ToString()))
                .ForMember(dest => dest.PhotoUrl, opt => opt.Ignore());

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Sessions, opt => opt.Ignore())
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom((src, dest) => src.Specialization!.Value));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.PhotoUrl, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoFile, opt => opt.Ignore());

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.HireDate, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.Sessions, opt => opt.Ignore())
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom((src, dest) => src.Specialization!.Value));

            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Day, opt => opt.MapFrom((src, dest) => src.StartDate.ToString("dd")))
                .ForMember(dest => dest.Month, opt => opt.MapFrom((src, dest) => src.StartDate.ToString("MMM")))
                .ForMember(dest => dest.Date, opt => opt.MapFrom((src, dest) => src.StartDate.ToString("ddd, dd MMM yyyy")))
                .ForMember(dest => dest.Time, opt => opt.MapFrom((src, dest) => $"{src.StartDate:hh:mm tt} - {src.EndDate:hh:mm tt}"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom((src, dest) => src.Status));

            CreateMap<Session, SessionDetailsViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom((src, dest) => src.StartDate.ToString("ddd, dd MMM yyyy · hh:mm tt")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom((src, dest) => src.EndDate.ToString("ddd, dd MMM yyyy · hh:mm tt")))
                .ForMember(dest => dest.Duration, opt => opt.MapFrom((src, dest) => FormatDuration(src.EndDate - src.StartDate)))
                .ForMember(dest => dest.Status, opt => opt.MapFrom((src, dest) => src.Status));

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());

            CreateMap<Session, UpdateSessionViewModel>()
                .ForMember(dest => dest.Trainers, opt => opt.Ignore());

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.Memberships, opt => opt.Ignore());
        }

        private static string FormatDuration(TimeSpan duration)
        {
            var hours = (int)duration.TotalHours;
            var minutes = duration.Minutes;

            if (hours == 0) return $"{minutes} min";
            return minutes == 0 ? $"{hours} h" : $"{hours} h {minutes} min";
        }
    }
}
