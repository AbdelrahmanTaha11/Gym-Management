using GymManagement.DAL.Models;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Repositiories.intrerface
{
    public interface IUnitOfWork
    {
        ISessionRepository SessionRepository { get; }


        IGenaricRepository<TEntity> GetRepository<TEntity> () where TEntity : BaseEntity , new();

        Task<int> SaveChangeAsync();

    }
}
