using AutoMapper;
using MVC_02.Entites;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;

namespace MVC_02.Service.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IGenaricRepository<Membership> membershipRepository;
        private readonly IAttachmentService attachmentService;

        public MemberService(IMemberRepository memberRepo, 
            IMapper mapper,
            IGenaricRepository<Membership> membershipRepository,
            IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepository = membershipRepository;
            this.attachmentService = attachmentService;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {

            var members = await memberRepo.GetAllAsync(ct);
        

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
                Name = member.Name,
                phone = member.Phone,
                Email = member.Email,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.City}-{member.Address.Country}",

            };
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone)) 
                return false;


            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email)) 
            return false;



            //upload photo
            using var stream = createMember.PhotoFile.OpenReadStream();
            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "Members");
            
            var member= mapper.Map<Member>(createMember);
            member.photo = photo;
            var result = await memberRepo.AddAsync(member, ct) > 0;

            if(result == false)
            {
                attachmentService.Delete(member.photo, "MembersPhoto");
            }

            return result;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M=>M.Id == id, ct);
            if(member is null) return null;
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;


        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member is null) return false;
            if (await memberRepo.AnyAsync(M => M.Email == updateMember.Email && M.Id != id)) return false;
            if (await memberRepo.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id)) return false;
            mapper.Map(updateMember, member);
            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if(member is null) return false;

            var flag = await membershipRepository.AnyAsync(M=>M.MemberId==id&& M.EndDate > DateTime.Now, ct);
            if(flag) return false;


            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if(result&&member.photo is not null)
            {
                attachmentService.Delete(member.photo, "MembersPhoto");
            }

            return result;
        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct = default)
        {

            return await memberRepo.GetMemberPhoto(id, ct);


        }
    }
}
