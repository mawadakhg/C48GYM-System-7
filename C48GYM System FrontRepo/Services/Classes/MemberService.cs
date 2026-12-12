using AutoMapper;
using C48GYM_System_FrontRepo.Constants;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IAttachmentService attachmentService,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = (await _memberRepository.GetAllAsync(ct)).ToList();
            var viewModels = _mapper.Map<List<MemberViewModel>>(members);

            for (var i = 0; i < viewModels.Count; i++)
                viewModels[i].PhotoUrl = _attachmentService.GetFileUrl(members[i].Photo, AttachmentFolders.Members);

            return viewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.GetMemberWithMembershipsAsync(id, ct);
            if (member is null) return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            viewModel.PhotoUrl = _attachmentService.GetFileUrl(member.Photo, AttachmentFolders.Members);
            return viewModel;
        }

        public async Task<(bool Success, string Message)> CreateMemberAsync(CreateMemberViewModel newMember, CancellationToken ct)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == newMember.Email, ct))
                return (false, "This email is already used by another member");

            if (await _memberRepository.AnyAsync(m => m.Phone == newMember.Phone, ct))
                return (false, "This phone number is already used by another member");

            var member = _mapper.Map<Member>(newMember);

            if (newMember.PhotoFile is not null)
            {
                member.Photo = await _attachmentService.UploadAsync(newMember.PhotoFile, AttachmentFolders.Members, ct);
                if (member.Photo is null) return (false, "The photo could not be uploaded");
            }

            var result = await _memberRepository.AddAsync(member, ct);
            if (result > 0) return (true, $"{member.Name} added successfully");

            _attachmentService.Delete(member.Photo, AttachmentFolders.Members);
            return (false, "Failed to add the member");
        }

        public async Task<(UpdateMemberViewModel? Member, string? Error)> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return (null, "Member not found");

            var viewModel = _mapper.Map<UpdateMemberViewModel>(member);
            viewModel.PhotoUrl = _attachmentService.GetFileUrl(member.Photo, AttachmentFolders.Members);
            return (viewModel, null);
        }

        public async Task<(bool Success, string Message)> UpdateMemberAsync(int id, UpdateMemberViewModel updatedMember, CancellationToken ct)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return (false, "Member not found");

            if (await _memberRepository.AnyAsync(m => m.Id != id && m.Email == updatedMember.Email, ct))
                return (false, "This email is already used by another member");

            if (await _memberRepository.AnyAsync(m => m.Id != id && m.Phone == updatedMember.Phone, ct))
                return (false, "This phone number is already used by another member");

            _mapper.Map(updatedMember, member);

            var oldPhoto = member.Photo;
            string? newPhoto = null;

            if (updatedMember.PhotoFile is not null)
            {
                newPhoto = await _attachmentService.UploadAsync(updatedMember.PhotoFile, AttachmentFolders.Members, ct);
                if (newPhoto is null) return (false, "The photo could not be uploaded");

                member.Photo = newPhoto;
            }

            var result = await _memberRepository.UpdateAsync(member, ct);
            if (result > 0)
            {
                if (newPhoto is not null) _attachmentService.Delete(oldPhoto, AttachmentFolders.Members);
                return (true, $"{member.Name} updated successfully");
            }

            if (newPhoto is not null) _attachmentService.Delete(newPhoto, AttachmentFolders.Members);
            return (false, "No changes were made to the member");
        }

        public async Task<(bool Success, string Message)> DeleteMemberAsync(int id, CancellationToken ct)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return (false, "Member not found");

            if (await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct))
                return (false, "This member has an active membership and can not be deleted");

            var result = await _memberRepository.DeleteAsync(member, ct);
            if (result <= 0) return (false, "Failed to delete the member");

            _attachmentService.Delete(member.Photo, AttachmentFolders.Members);
            return (true, $"{member.Name} deleted successfully");
        }
    }
}
