using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Masar.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.IdentityData.DataSeeding
{
    public class DataIntializer : IDataIntializer
    {
        private readonly UserManager<ApplicationUser> user;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<DataIntializer> logger;
        private readonly MasarDbContext db;

        public DataIntializer(UserManager<ApplicationUser> user, RoleManager<IdentityRole> roleManager, ILogger<DataIntializer> logger,MasarDbContext masarDbContext)
        {
            this.user = user;
            this.roleManager = roleManager;
            this.logger = logger;
            this.db = masarDbContext;
        }

        public async Task IntializeAsync()
        {
            try
            {
                var HasRole = roleManager.Roles.Any();
                var HasUser = user.Users.Any();

                var HasDriver = db.Drivers.Any();
                var HasCaregiver = db.Caregivers.Any();
                var HasEndUser = db.EndUsers.Any();
                var HasAdmin = db.Admins.Any();
                
          

                if (!HasRole) 
                {
                    await roleManager.CreateAsync(new IdentityRole("EndUser"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("Driver"));
                    await roleManager.CreateAsync(new IdentityRole("Caregiver"));
                }


                if (!HasUser)
                {
                    var EndUser01 = new ApplicationUser()
                    {
                        FullName = "Mostafa Mohamed",
                        UserName = "maboyousef",
                        Email = "maboyousef@gmail.com",
                        PhoneNumber = "01000000000",
                    };
                    var endUser01 = new EndUser()
                    {
                        FullName = EndUser01.FullName,
                        Addresses = new Address()
                        {
                            Street = "123 Main St",
                            City = "Cairo",
                            Country = "Egypt",
                        },
                        ApplicationUserId = EndUser01.Id,
                    };


                    var EndUser02 = new ApplicationUser()
                    {
                        FullName = "Yousef Elhosna",
                        UserName = "yousefelhosna",
                        Email = "yousefelhosna@gmail.com",
                        PhoneNumber = "01000000000",
                    };
                    var endUser02 = new EndUser()
                    {
                        FullName = EndUser02.FullName,
                        Addresses = new Address()
                        {
                            Street = "123 Main St",
                            City = "Cairo",
                            Country = "Egypt",
                        },
                        ApplicationUserId = EndUser02.Id,
                    };

                    var Admin01 = new ApplicationUser()
                    {
                        FullName = "Moamen Reda",
                        UserName = "moamenreda",
                        Email = "moamenreda@gmail.com",
                        PhoneNumber = "01000000000",
                    };


                    var Driver = new ApplicationUser()
                    {
                        FullName = "Mostafa Mohamed",
                        UserName = "mostafamohamed",
                        Email = "mostafamohamed@gmail.com",
                        PhoneNumber = "01000000000",
                    };
                    var driver = new Driver()
                    {
                        FullName = Driver.FullName,
                        Addresses = new Address()
                        {
                            Street = "123 Main St",
                            City = "Cairo",
                            Country = "Egypt",
                        },
                        ApplicationUserId = Driver.Id,
                    };

                    var Caregiver01 = new ApplicationUser()
                    {
                        FullName = "El Ashmawy",
                        UserName = "elashmawy",
                        Email = "elashmawy@gmail.com",
                        PhoneNumber = "01000000000",
                    };
                    var Caregiver02 = new ApplicationUser()
                    {
                        FullName = "Rashad",
                        UserName = "rashad",
                        Email = "rashad@gmail.com",
                        PhoneNumber = "01000000000",
                    };

                    #region Create Users
                    await user.CreateAsync(EndUser01, "P@ssw0rd");
                    await user.CreateAsync(EndUser02, "P@ssw0rd");
                    await user.CreateAsync(Admin01, "P@ssw0rd");
                    await user.CreateAsync(Driver, "P@ssw0rd");
                    await user.CreateAsync(Caregiver01, "P@ssw0rd");
                    await user.CreateAsync(Caregiver02, "P@ssw0rd"); 
                    #endregion

                    #region Roles
                    await user.AddToRoleAsync(EndUser01, "EndUser");
                    await user.AddToRoleAsync(EndUser02, "EndUser");
                    await user.AddToRoleAsync(Admin01, "Admin");
                    await user.AddToRoleAsync(Driver, "Driver");
                    await user.AddToRoleAsync(Caregiver01, "Caregiver");
                    await user.AddToRoleAsync(Caregiver02, "Caregiver"); 
                    #endregion
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}
