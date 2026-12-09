using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.SessionViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Member mappings
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.Address.BuldingNumber}-{src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address()
                    {
                        BuldingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuldingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                });

            // Trainer mappings
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialties,
                    opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(src => src.HireDate.ToShortDateString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialties,
                    opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.Address.BuldingNumber}-{src.Address.Street}, {src.Address.City}"))
                .ForMember(dest => dest.SessionsCount,
                    opt => opt.MapFrom(src => src.Sessions != null ? src.Sessions.Count : 0))
                .ForMember(dest => dest.UpcomingSessionsCount,
                    opt => opt.MapFrom(src => src.Sessions != null ? src.Sessions.Count(s => s.StartDate > DateTime.Now) : 0));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address()
                    {
                        BuldingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuldingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                });

            // Membership mappings
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.MemberEmail, opt => opt.MapFrom(src => src.Member.Email))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.PlanPrice, opt => opt.MapFrom(src => src.Plan.Price))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToShortDateString()))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToShortDateString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            // Session mappings
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.TrainerSpecialty, opt => opt.MapFrom(src => src.Trainer.Specialties.ToString()));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
        }
    }
}
