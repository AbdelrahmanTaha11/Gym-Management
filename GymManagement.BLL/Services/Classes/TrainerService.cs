using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainer;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.Extensions.Logging;
using Project_MVC__GYM_;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TrainerService> _logger;

        public TrainerService(IUnitOfWork unitOfWork, ILogger<TrainerService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync()
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                DateOfBirth = t.DateOfBirth.ToString("dd/MM/yyyy"),
                Gender = t.Gender.ToString(),
                Address = $"{t.Address.BuildingNumber}, {t.Address.Street}, {t.Address.City}",
                Specialty = t.Specialty.ToString()
            });
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Trainer>();

                bool exists = await repo.AnyAsync(t => t.Email == model.Email || t.Phone == model.Phone);
                if (exists)
                {
                    _logger.LogWarning("Trainer creation rejected, email or phone already used: {Email}", model.Email);
                    return false;
                }

                var trainer = new Trainer
                {
                    Name = model.Name,
                    Email = model.Email,
                    Phone = model.Phone,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    Specialty = model.Specialty,
                    Address = new Address
                    {
                        BuildingNumber = model.BuildingNumber,
                        Street = model.Street,
                        City = model.City
                    }
                };

                await repo.AddAsync(trainer);
                var saved = await _unitOfWork.SaveChangeAsync() > 0;

                if (saved)
                    _logger.LogInformation("Trainer created: {Name} ({Email})", model.Name, model.Email);
                else
                    _logger.LogWarning("Trainer was not saved: {Email}", model.Email);

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create trainer {Email}", model.Email);
                return false;
            }
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().FirstOrDefaultAsync(t => t.Id == id);
            if (trainer is null)
            {
                _logger.LogWarning("Trainer details requested for missing id {Id}", id);
                return null;
            }

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString("dd/MM/yyyy"),
                Gender = trainer.Gender.ToString(),
                Address = $"{trainer.Address.BuildingNumber}, {trainer.Address.Street}, {trainer.Address.City}",
                Specialty = trainer.Specialty.ToString()
            };
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().FirstOrDefaultAsync(t => t.Id == id);
            if (trainer is null)
            {
                _logger.LogWarning("Trainer edit requested for missing id {Id}", id);
                return null;
            }

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Specialty = trainer.Specialty
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Trainer>();

                var trainer = await repo.FirstOrDefaultAsync(t => t.Id == id, true);
                if (trainer is null)
                {
                    _logger.LogWarning("Trainer update failed, id {Id} not found", id);
                    return false;
                }

                bool duplicate = await repo.AnyAsync(t => t.Id != id && (t.Email == model.Email || t.Phone == model.Phone));
                if (duplicate)
                {
                    _logger.LogWarning("Trainer update rejected, email or phone already used: {Email}", model.Email);
                    return false;
                }

                trainer.Email = model.Email;
                trainer.Phone = model.Phone;
                trainer.Specialty = model.Specialty;
                trainer.Address.BuildingNumber = model.BuildingNumber;
                trainer.Address.Street = model.Street;
                trainer.Address.City = model.City;
                trainer.UpdatedAt = DateTime.Now;

                await repo.UpdateAsync(trainer);
                var saved = await _unitOfWork.SaveChangeAsync() > 0;

                if (saved)
                    _logger.LogInformation("Trainer updated: id {Id}", id);
                else
                    _logger.LogWarning("Trainer update was not saved: id {Id}", id);

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update trainer id {Id}", id);
                return false;
            }
        }

        public async Task<bool> DeleteTrainerAsync(int id)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Trainer>();

                var trainer = await repo.FirstOrDefaultAsync(t => t.Id == id, true);
                if (trainer is null)
                {
                    _logger.LogWarning("Trainer delete failed, id {Id} not found", id);
                    return false;
                }

                bool hasUpcomingSessions = await _unitOfWork.GetRepository<Session>()
                    .AnyAsync(s => s.TrainerID == id && s.StartDate > DateTime.Now);
                if (hasUpcomingSessions)
                {
                    _logger.LogWarning("Trainer delete rejected, id {Id} has upcoming sessions", id);
                    return false;
                }

                await repo.DeleteAsync(trainer);
                var saved = await _unitOfWork.SaveChangeAsync() > 0;

                if (saved)
                    _logger.LogInformation("Trainer deleted: id {Id}, name {Name}", id, trainer.Name);
                else
                    _logger.LogWarning("Trainer delete was not saved: id {Id}", id);

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete trainer id {Id}", id);
                return false;
            }
        }
    }
}