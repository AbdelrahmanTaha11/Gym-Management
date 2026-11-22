using GymManagement.BLL.ViewModels.Trainer;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.Services.Interfaces;

    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync();

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model);

        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id);

        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id);

        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model);

        Task<bool> DeleteTrainerAsync(int id);
    }
