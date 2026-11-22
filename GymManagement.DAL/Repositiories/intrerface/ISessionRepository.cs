

using GymManagement.DAL.Models;

namespace GymManagement.DAL.Repositiories.intrerface;

public interface ISessionRepository : IGenaricRepository<Session>
{
    Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory();

    Task<int> GetCountOfBookedSlotsAsync(int sessionId);

    Task<Session?> GetSessionByIdWithTrainerAndCategory(int sessionId);

}
