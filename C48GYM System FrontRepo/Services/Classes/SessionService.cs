using AutoMapper;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct)
        {
            var session = await _sessionRepository.GetWithTrainerAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<CreateSessionViewModel> GetCreateFormAsync(CancellationToken ct)
        {
            var model = new CreateSessionViewModel();
            await PopulateTrainersAsync(model, ct);
            return model;
        }

        public async Task PopulateTrainersAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllOrderedAsync(ct);

            model.Trainers = trainers
                .Select(t => new SelectListItem($"{t.Name} · {t.Specialization}", t.Id.ToString()))
                .ToList();
        }

        public async Task<(bool Success, string Message)> CreateSessionAsync(CreateSessionViewModel newSession, CancellationToken ct)
        {
            var error = await ValidateAsync(newSession, ct);
            if (error is not null) return (false, error);

            var session = _mapper.Map<Session>(newSession);
            var result = await _sessionRepository.AddAsync(session, ct);

            return result > 0
                ? (true, "Session created successfully")
                : (false, "Failed to create the session");
        }

        public async Task<(UpdateSessionViewModel? Session, string? Error)> GetSessionToUpdateAsync(int id, CancellationToken ct)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return (null, "Session not found");
            if (session.Status != "Upcoming") return (null, "Only upcoming sessions can be edited");

            var model = _mapper.Map<UpdateSessionViewModel>(session);
            await PopulateTrainersAsync(model, ct);
            return (model, null);
        }

        public async Task<(bool Success, string Message)> UpdateSessionAsync(int id, UpdateSessionViewModel updatedSession, CancellationToken ct)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return (false, "Session not found");
            if (session.Status != "Upcoming") return (false, "Only upcoming sessions can be edited");

            var error = await ValidateAsync(updatedSession, ct);
            if (error is not null) return (false, error);

            _mapper.Map(updatedSession, session);
            var result = await _sessionRepository.UpdateAsync(session, ct);

            return result > 0
                ? (true, "Session updated successfully")
                : (false, "No changes were made to the session");
        }

        public async Task<(bool Success, string Message)> DeleteSessionAsync(int id, CancellationToken ct)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return (false, "Session not found");
            if (session.Status == "Ongoing") return (false, "An ongoing session can not be deleted");

            var result = await _sessionRepository.DeleteAsync(session, ct);

            return result > 0
                ? (true, "Session deleted successfully")
                : (false, "Failed to delete the session");
        }

        private async Task<string?> ValidateAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            if (model.StartDate!.Value <= DateTime.Now) return "Start date must be in the future";
            if (model.EndDate!.Value <= model.StartDate.Value) return "End date must be after the start date";
            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId!.Value, ct)) return "Trainer must exist";

            return null;
        }
    }
}
