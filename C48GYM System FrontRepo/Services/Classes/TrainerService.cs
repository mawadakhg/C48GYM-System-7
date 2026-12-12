using AutoMapper;
using C48GYM_System_FrontRepo.Constants;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public TrainerService(
            ITrainerRepository trainerRepository,
            ISessionRepository sessionRepository,
            IAttachmentService attachmentService,
            IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = (await _trainerRepository.GetAllOrderedAsync(ct)).ToList();
            var viewModels = _mapper.Map<List<TrainerViewModel>>(trainers);

            for (var i = 0; i < viewModels.Count; i++)
                viewModels[i].PhotoUrl = _attachmentService.GetFileUrl(trainers[i].Photo, AttachmentFolders.Trainers);

            return viewModels;
        }

        public async Task<(bool Success, string Message)> CreateTrainerAsync(CreateTrainerViewModel newTrainer, CancellationToken ct)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == newTrainer.Email, ct))
                return (false, "This email is already used by another trainer");

            if (await _trainerRepository.AnyAsync(t => t.Phone == newTrainer.Phone, ct))
                return (false, "This phone number is already used by another trainer");

            var trainer = _mapper.Map<Trainer>(newTrainer);

            if (newTrainer.PhotoFile is not null)
            {
                trainer.Photo = await _attachmentService.UploadAsync(newTrainer.PhotoFile, AttachmentFolders.Trainers, ct);
                if (trainer.Photo is null) return (false, "The photo could not be uploaded");
            }

            var result = await _trainerRepository.AddAsync(trainer, ct);
            if (result > 0) return (true, $"{trainer.Name} added successfully");

            _attachmentService.Delete(trainer.Photo, AttachmentFolders.Trainers);
            return (false, "Failed to add the trainer");
        }

        public async Task<(UpdateTrainerViewModel? Trainer, string? Error)> GetTrainerToUpdateAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null) return (null, "Trainer not found");

            var viewModel = _mapper.Map<UpdateTrainerViewModel>(trainer);
            viewModel.PhotoUrl = _attachmentService.GetFileUrl(trainer.Photo, AttachmentFolders.Trainers);
            return (viewModel, null);
        }

        public async Task<(bool Success, string Message)> UpdateTrainerAsync(int id, UpdateTrainerViewModel updatedTrainer, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null) return (false, "Trainer not found");

            if (await _trainerRepository.AnyAsync(t => t.Id != id && t.Email == updatedTrainer.Email, ct))
                return (false, "This email is already used by another trainer");

            if (await _trainerRepository.AnyAsync(t => t.Id != id && t.Phone == updatedTrainer.Phone, ct))
                return (false, "This phone number is already used by another trainer");

            _mapper.Map(updatedTrainer, trainer);

            var oldPhoto = trainer.Photo;
            string? newPhoto = null;

            if (updatedTrainer.PhotoFile is not null)
            {
                newPhoto = await _attachmentService.UploadAsync(updatedTrainer.PhotoFile, AttachmentFolders.Trainers, ct);
                if (newPhoto is null) return (false, "The photo could not be uploaded");

                trainer.Photo = newPhoto;
            }

            var result = await _trainerRepository.UpdateAsync(trainer, ct);
            if (result > 0)
            {
                if (newPhoto is not null) _attachmentService.Delete(oldPhoto, AttachmentFolders.Trainers);
                return (true, $"{trainer.Name} updated successfully");
            }

            if (newPhoto is not null) _attachmentService.Delete(newPhoto, AttachmentFolders.Trainers);
            return (false, "No changes were made to the trainer");
        }

        public async Task<(bool Success, string Message)> DeleteTrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null) return (false, "Trainer not found");

            if (await _sessionRepository.AnyAsync(s => s.TrainerId == id && s.EndDate > DateTime.Now, ct))
                return (false, "This trainer has upcoming or ongoing sessions and can not be deleted");

            var result = await _trainerRepository.DeleteAsync(trainer, ct);
            if (result <= 0) return (false, "Failed to delete the trainer");

            _attachmentService.Delete(trainer.Photo, AttachmentFolders.Trainers);
            return (true, $"{trainer.Name} deleted successfully");
        }
    }
}
