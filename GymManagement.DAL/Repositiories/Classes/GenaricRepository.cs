using GymManagement.DAL.DBContext;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.EntityFrameworkCore;
using Project_MVC__GYM_.DPContext;
using Project_MVC__GYM_.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;


namespace GymManagement.DAL.Repositiories.Classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity, new()
    {
        protected readonly AppDBContext _dbcontext;
        public readonly DbSet<TEntity> _dbSet;

        // DataBase Connection
        public GenaricRepository(AppDBContext dbcontext)
        {
            _dbcontext = dbcontext;
            _dbSet = _dbcontext.Set<TEntity>();
        }

        //Add

        public async Task AddAsync(TEntity entity)
        {
            _dbSet.Add(entity);
           
        }

        //Delete
        public async Task DeleteAsync(TEntity entity)
        {
          _dbSet.Remove(entity);
            
        }


        //Get All
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.ToListAsync(ct); 
        }

        //Get By Id
        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync(id, ct);
        }
        
        //Update
        public async Task UpdateAsync(TEntity entity)
        {
            _dbSet.Update(entity);
          
        }


        public async Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

      
    }
}
