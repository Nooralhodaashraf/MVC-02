using AutoMapper;
using MVC_02.Entites;
using MVC_02.ViewModel.Trainer;
using MVC_02.ViewModel.Member;

namespace MVC_02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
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
    }
}
