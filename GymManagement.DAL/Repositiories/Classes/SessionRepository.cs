using GymManagement.DAL.DBContext;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.EntityFrameworkCore;
using Project_MVC__GYM_.DPContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Repositiories.Classes
{
    public class SessionRepository : GenaricRepository<Session>, ISessionRepository
    {
        public SessionRepository(AppDBContext dbcontext): base(dbcontext)
        {

        }


        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory()
        {
            return await _dbcontext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).ToListAsync();
        }

        public async Task<int> GetCountOfBookedSlotsAsync(int sessionId)
        {
           return await _dbcontext.Bookings.AsNoTracking().Where(x=>x.SessionID == sessionId).CountAsync();
        }

        public async Task<Session?> GetSessionByIdWithTrainerAndCategory(int sessionId)
        {
           return await _dbcontext.Sessions.AsNoTracking().Include(X=>X.Trainer).Include(X=>X.Category).FirstOrDefaultAsync(X=>X.Id == sessionId);
        }
    }
}
