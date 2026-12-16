using AutoMapper;
using MVC_02.Entites;
using MVC_02.ViewModel.Trainer;
using MVC_02.ViewModel.Member;
using System.Drawing.Text;
using MVC_02.ViewModel.Sessions;

namespace MVC_02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            SessionMapping();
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
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(D => D.TrainerId, opt => opt.MapFrom(S => S.TrainerId))
                .ForMember(D => D.Descreption, opt => opt.MapFrom(S => S.Description))
                .ForMember(D => D.StartDate, opt => opt.MapFrom(S => S.StartDate))
                .ForMember(D => D.EndDate, opt => opt.MapFrom(S => S.EndDate))
                .AfterMap((S, D) =>
                {
                    D.UpdatedAt = DateTime.Now;
                });
        }
    }
}
