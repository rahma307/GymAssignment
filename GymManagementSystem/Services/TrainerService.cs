using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdWithSessionsAsync(id, ct);
            if (trainer is null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);
            if (!isOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepository.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, ct: ct);
            if (trainer is null)
                return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true, ct);
            if (trainer is null)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
                return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;

            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true, ct);
            if (trainer is null)
                return false;

            // Cannot delete a trainer who still has sessions (DeleteBehavior.Restrict)
            var trainerWithSessions = await _trainerRepository.GetByIdWithSessionsAsync(id, ct);
            if (trainerWithSessions is not null && trainerWithSessions.Sessions.Any())
                return false;

            var result = await _trainerRepository.DeleteAsync(trainer, ct);
            return result > 0;
        }
    }
}
