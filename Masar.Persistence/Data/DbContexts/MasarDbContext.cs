using Masar.Domain.Entities;
using Masar.Domain.Entities.Idenity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Data.DbContexts
{
    public class MasarDbContext : DbContext
    {
        public MasarDbContext(DbContextOptions<MasarDbContext> option) : base(option)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<Trip>()
            .HasOne(t => t.EndUser)
            .WithMany(u => u.DriverRequests)
            .HasForeignKey(t => t.EndUserId)
            .OnDelete(DeleteBehavior.Restrict);
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Caregiver_Alert> Caregiver_Alerts { get; set; }
        public DbSet<Admin_Alert> Admin_Alerts { get; set; }
        public DbSet<Caregiver> Caregivers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<DriverRequest> DriverRequests { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<EndUser> EndUsers { get; set; }
        public DbSet<LiveShared> LiveShareds { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<SOS_Alert> SOS_Alerts { get; set; }
        public DbSet<User_Emergancy> User_Emergancies { get; set; }
        public DbSet<CaregiverInvite> CaregiverInvites { get; set; }
    }
}
