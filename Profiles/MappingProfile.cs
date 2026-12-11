using AutoMapper;
using MVC_02.Entites;
using MVC_02.ViewModel.Member;

namespace MVC_02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, Opt => Opt.MapFrom(S => S.Gender.ToString()));

        }
    }
}
