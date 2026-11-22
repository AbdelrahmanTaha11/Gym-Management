using GymManagement.DAL.DBContext;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Project_MVC__GYM_.DPContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Repositiories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDBContext _dbcontext;
        public UnitOfWork(AppDBContext dBContext, ISessionRepository sessionRepository)
        {
            _dbcontext = dBContext;
            SessionRepository = sessionRepository;
        }


        private readonly Dictionary<string, object> Repos = [];

        public ISessionRepository SessionRepository { get; }

        public IGenaricRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
           var type = typeof(TEntity).Name;
            if (!string.IsNullOrEmpty(type) &&  Repos.TryGetValue(type, out var repository))
            {
                return (IGenaricRepository<TEntity>)Repos[type];
            }

            var repo = new GenaricRepository<TEntity>(_dbcontext);

            Repos[type] = repo;

            return repo;

        }

        public async Task<int> SaveChangeAsync()
        {
            return await _dbcontext.SaveChangesAsync();
        }
    }
}
