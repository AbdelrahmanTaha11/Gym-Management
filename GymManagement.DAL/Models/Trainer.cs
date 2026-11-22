using GymManagement.DAL.Models.Enums;
using Project_MVC__GYM_;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Models
{
    public class Trainer : GymUser
    {
        // HireDate = CreatedAt ==>Flunt API
        public Specialty Specialty{ get; set; }

        #region RelationShips


        public ICollection<Session> Sessions { get; set; } = default!;

        #endregion

    }
}
