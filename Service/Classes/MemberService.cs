using AutoMapper;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;

namespace MVC_02.Service.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;

        public MemberService( IMemberRepository memberRepo, IMapper mapper)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {

            var members = await memberRepo.GetAllAsync(ct);
            //var memberVM = members.Select(M => new MemberViewModel()
            //{
            //    id = M.Id,
            //    Email = M.Email,
            //    Gender = M.Gender.ToString(),
            //    Nmae = M.Name,
            //    phone = M.Phone

            //});

            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberVM = new MemberDetailsViewModel()
            {
                id = member.Id,
                Nmae = member.Name,
                phone = member.Phone,
                Email = member.Email,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.City}-{member.Address.Country}",

            };
            return memberVM;
        }
        
    }
}
