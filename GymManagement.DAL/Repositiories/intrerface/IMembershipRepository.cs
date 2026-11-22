using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.Classes;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagement.DAL.Repositiories.intrerface
{
    public interface IMembershipRepository : IGenaricRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
    }
}
