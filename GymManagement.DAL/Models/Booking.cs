using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.Models
{
    public class Booking : BaseEntity
    {
        public Member Member { get; set; } = default!;

        public Session Session { get; set; } = default!;

        public int MemberID { get; set; }

        public int SessionID { get; set; }

        //BookingDate = CreatedAt ==>Flunt API

        public bool IsAttended { get; set; }

    }
}
