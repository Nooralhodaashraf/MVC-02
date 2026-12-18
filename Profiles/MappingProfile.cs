using AutoMapper;
using MVC_02.ViewModel.Memberships;
using MVC_02.Entites;
using MVC_02.ViewModel.Member;
using MVC_02.ViewModel.Sessions;
using MVC_02.ViewModel.Trainer;
using System.Drawing.Text;

namespace MVC_02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            SessionMapping();
            MemershipMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateMemberViewModel, Member>().ForMember(D=>D.Address, Opt => Opt.MapFrom(S => new Address
            {
                BuildingNumber= S.BuildingNumber,
                City = S.City,
                Country = S.Street
            }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, Opt => Opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, Opt => Opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, Opt => Opt.MapFrom(S => S.Address.Country));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D=>D.Name,opt=>opt.Ignore())
                .AfterMap((S,D)=>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.City = S.City;
                    D.Address.Country = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }
        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateTrainerViewModel, Trainer>().ForMember(D => D.Address, Opt => Opt.MapFrom(S => new Address
            {
                BuildingNumber = S.BuildingNumber,
                City = S.City,
                Country = S.Street
            }));
            CreateMap<Trainer , TrainerDetailsViewModel>();
            CreateMap<TrainerDetailsViewModel, Trainer >();
            CreateMap<Trainer , CreateTrainerViewModel>();
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(D => D.BuildingNumber, Opt => Opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, Opt => Opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, Opt => Opt.MapFrom(S => S.Address.Country));
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.City = S.City;
                    D.Address.Country = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });



            
        }


    
    
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>().ForMember(D => D.Description,
        Opt => Opt.MapFrom(S => S.Descreption))
    .ForMember(D => D.StartDate,
        Opt => Opt.MapFrom(S => S.StartDate.ToDateTime(TimeOnly.MinValue)))
    .ForMember(D => D.EndDate,
        Opt => Opt.MapFrom(S => S.EndDate.ToDateTime(TimeOnly.MinValue)))
    .ForMember(D => D.TrainerName,
        Opt => Opt.MapFrom(S => S.Trainer.Name)); ;

            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(D => D.Descreption,
                    Opt => Opt.MapFrom(S => S.Description))
                .ForMember(D => D.StartDate,
                    Opt => Opt.MapFrom(S => DateOnly.FromDateTime(S.StartDate)))
                .ForMember(D => D.EndDate,
                    Opt => Opt.MapFrom(S => DateOnly.FromDateTime(S.EndDate)));

            CreateMap<Session, UpdateSessionViewModel>()
                .ForMember(D => D.StartDate,
                    Opt => Opt.MapFrom(S => S.StartDate.ToDateTime(TimeOnly.MinValue)))
                .ForMember(D => D.EndDate,
                    Opt => Opt.MapFrom(S => S.EndDate.ToDateTime(TimeOnly.MinValue)));

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(D => D.TrainerId, Opt => Opt.MapFrom(S => S.TrainerId))
                .ForMember(D => D.Descreption, Opt => Opt.MapFrom(S => S.Description))
                .ForMember(D => D.StartDate,
                    Opt => Opt.MapFrom(S => DateOnly.FromDateTime(S.StartDate)))
                .ForMember(D => D.EndDate,
                    Opt => Opt.MapFrom(S => DateOnly.FromDateTime(S.EndDate)))
                .AfterMap((S, D) =>
                {
                    D.UpdatedAt = DateTime.Now;
                });
        }



        private void MemershipMapping()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();



            ;
        }
    }
}
