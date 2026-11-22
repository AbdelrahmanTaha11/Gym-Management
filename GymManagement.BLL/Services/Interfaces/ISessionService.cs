
using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.Session;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync();
        Task<Result> CreateSessionAsync(CreateSessionViewModel model);

        Task<Result <SessionViewModel>> GetSessionByIdAsync(int sessionId);

        Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int Sessionid);
        Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model );

        Task<Result> DeleteSessionAsync(int sessionId);

        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropList();
        Task<IEnumerable<CategorySelectViewModel>> GetCategorysForDropList();
        


    }
}
