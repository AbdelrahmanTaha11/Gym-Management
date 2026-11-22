using GymManagement.BLL.ViewModels.Member;
using GymManagement.BLL.ViewModels.Member.HealthRecord;
using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IMemberServices
    {
        //Get All Member
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync();

        //Create Member
        Task<bool> AddMemberAsync(CreateMemberViewModel model);

        //Get Member Details By Id
        Task<MemberViewModel?> GetMemberDetailsByIdAsync(int id);

        //Get Member Health Record 

        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id);

        //Get Member To Update

        Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int id);

        //Update Member

        Task<bool> UpdateMemberAsync(int id , MemberToUpdateViewModel model );

        //Delete Member

        Task<bool> DeleteMemberAsync(int memberid);
      


    }
}
