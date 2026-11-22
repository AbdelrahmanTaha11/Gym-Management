using GymManagement.DAL.Models;
using Project_MVC__GYM_.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Linq.Expressions;

namespace GymManagement.DAL.Repositiories.intrerface
{
    public interface IGenaricRepository<TEntity> where TEntity : BaseEntity , new()
    {

        //Get all 
        public Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default);

        //Get by id
        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        //Add new 
        public Task AddAsync(TEntity entity);

        //Update
        public Task UpdateAsync(TEntity entity);

        //Delete 
        public Task DeleteAsync(TEntity entity);

        Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

    }
}
