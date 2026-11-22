using Project_MVC__GYM_.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Models
{
    public class MemberShip : BaseEntity
    {

        public Member Member { get; set; }= default!;

        public Plan Plan { get; set; } = default!;

        public int MemnerID { get; set; }
        public int PlanID { get; set; }

        //StartDate = CreatedAt ==>Flunt API

        public DateTime EndDate { get; set; }


        // This property is not mapped to the database, it is calculated based on the EndDate property
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";

        public bool IsActive => EndDate > DateTime.Now;


    }
}
