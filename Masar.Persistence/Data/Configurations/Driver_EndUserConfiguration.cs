using Masar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Data.Configurations
{
    internal class Driver_EndUserConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.HasKey(t => t.Id);

            builder.HasOne(t => t.EndUser)
                   .WithMany(u => u.DriverRequests) 
                   .HasForeignKey(t => t.EndUserId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(t => t.Driver)
                   .WithMany(d => d.EndUserRequests) 
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
