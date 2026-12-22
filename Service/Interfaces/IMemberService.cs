using MVC_02.ViewModel.Member;

namespace MVC_02.Service.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct=default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct=default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct=default);

    }
}
