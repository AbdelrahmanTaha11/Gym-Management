using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.ViewModels.MemberShipViewModel
{
    public class MemberShipForMemberViewModel
    {

        public int Id { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RemainingDays => Math.Max(0, (EndDate.Date - DateTime.Now.Date).Days);
    }
}
