using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Models
{
    public class Session : BaseEntity 
    {
        public string Description { get; set; } = null!;

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        #region ReletionShips

        public Trainer Trainer { get; set; } = default!;

        public int TrainerID { get; set; } //FK


        public Category Category { get; set; } = default!;

        public int CategoryID { get; set; } //FK

        public ICollection<Booking> SesstionMembers { get; set; } = default!;



        #endregion


    }
}
