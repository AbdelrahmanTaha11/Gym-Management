using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.DataSeading
{
    public class IdentityDataSeading
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            bool HasUser = await userManager.Users.AnyAsync();
            bool HasRole = await roleManager.Roles.AnyAsync();

            if (HasUser && HasRole) return;

            var roles = new List<IdentityRole>
            {
                new IdentityRole ("SuperAdmin"),
                new IdentityRole ("Admin"),
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name))
                {
                    var roleResult = await roleManager.CreateAsync(role);
                    if (!roleResult.Succeeded)
                    {
                        Console.WriteLine("Failed to create Role !");
                    }
                }
            }

            if (!HasUser)
            {
                var mainAdmin = new ApplicationUser
                {
                    FirstName = "Abdo",
                    LastName = "Taha",
                    Email = "Abdo@gmail.com",
                    UserName = "Abdo",
                    PhoneNumber = "01124532847",

                };

              await userManager.CreateAsync(mainAdmin, "P@ssw0rd!");
                await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");


                var Admin = new ApplicationUser
                {
                    FirstName = "Abdoo",
                    LastName = "Taha",
                    Email = "Abdoo@gmail.com",
                    UserName = "Abdoo",
                    PhoneNumber = "01124532848",

                };

                await userManager.CreateAsync(Admin, "P@ssw0rd!");
                await userManager.AddToRoleAsync(Admin, "Admin");


            }
        }
    }
}
