using Masar.Domain.Entities;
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
            modelBuilder.Entity<CaregiverInvite>().Ignore(i => i.Id);

            #region Notification
            modelBuilder.Entity<Notification>()
                            .HasOne(n => n.Receiver)
                            .WithMany(u => u.Notifications)
                            .HasForeignKey(n => n.ReceiverId)
                            .OnDelete(DeleteBehavior.Cascade); 
            #endregion 
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Caregiver_Alert> Caregiver_Alerts { get; set; }
        public DbSet<Admin_Alert> Admin_Alerts { get; set; }
        public DbSet<Caregiver> Caregivers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Driver_EndUser> Driver_EndUsers { get; set; }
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
