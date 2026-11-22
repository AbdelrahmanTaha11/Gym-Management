using GymManagement.BLL.Common;
using GymManagement.BLL.ViewModels.Memberships;
using GymManagement.BLL.ViewModels.MemberShipViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMembershipService
    {

        Task<IEnumerable<MembershipViewModel>> GetActiveMembershipsAsync();

        Task<IEnumerable<SelectItemViewModel>> GetMembersForDropDownAsync();

        Task<IEnumerable<SelectItemViewModel>> GetPlansForDropDownAsync();

        Task<Result> CreateMembershipAsync(CreateMemberShipViewModel model);

        Task<Result> CancelMembershipAsync(int id);
    }
}
