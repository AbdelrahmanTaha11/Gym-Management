using GymManagement.DAL.Models;
using GymManagement.DAL.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Project_MVC__GYM_
{
    public abstract class GymUser: BaseEntity
    {
       

        public string Name { get; set; }=default!;

        public string Phone { get; set; } = default!;

        public string Email { get; set; } = default!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public Address Address { get; set; } = default!;
    }

    [Owned]
    public class Address
    {
        public string City { get; set; } = default!;

        public string Street { get; set; }= default!;

        public int BuildingNumber { get; set; } = default!;



    }
}
