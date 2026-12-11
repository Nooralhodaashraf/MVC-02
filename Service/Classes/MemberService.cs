using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;

namespace MVC_02.Service.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService( IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {

            var members = await memberRepo.GetAllAsync(ct);
            var memberVM = members.Select(M => new MemberViewModel()
            {
                id = M.Id,
                Email = M.Email,
                Gender = M.Gender.ToString(),
                Nmae = M.Name,
                phone = M.Phone

            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberVM = new MemberDetailsViewModel()
            {
                id = memberVM.Id,
                Nmae = memberVM.Name,
                phone =memberVM.Phone,
                Email = memberVM.Email,
                Gender = memberVM.Gender.ToString(),
                DateOfBirth = memberVM.DateOfBirth.ToString(),
                Address =$"{memberVM.Address.BuildingNumber}-{memberVM.Address.City}-{memberVM.Address.Country}",

            }
            return memberVM;
        }
        
    }
}
