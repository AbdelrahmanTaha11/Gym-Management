using Project_MVC__GYM_;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        //JoinDate = CreatedAt ==>Flunt API

        #region RelationShips

        public HealthRecord HealthRecord { get; set; }= default!;

        public ICollection<MemberShip> MemberShips { get; set; } = default!;

        public ICollection<Booking> MemberSessions { get; set; } =default!;

        #endregion


    }
}
