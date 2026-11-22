using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.Plans;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync();

        Task<PlanViewModel?> GetPlanDetailsAsync(int id);

        Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int id);

        Task<Result> CreatePlanAsync(CreatePlanViewModel model);

        Task<Result> UpdatePlanAsync(int id, PlanToUpdateViewModel model);

        Task<Result> ToggleStatusAsync(int id);
    }
}