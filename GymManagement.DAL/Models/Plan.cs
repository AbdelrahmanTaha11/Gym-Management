using GymManagement.DAL.Models;

namespace Project_MVC__GYM_.Models
{
    public class Plan : BaseEntity
    {
   

        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public decimal Price { get; set; }

        public int Duration { get; set; }

        public bool IsActive { get; set; }


        #region ReletionShips

        public ICollection<MemberShip> PlanMembers { get; set; } = default!;




        #endregion


    }


}
