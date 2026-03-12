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
    internal class SOS_AlertConfigrution : IEntityTypeConfiguration<SOS_Alert>
    {
        public void Configure(EntityTypeBuilder<SOS_Alert> builder)
        {
            builder.Property(X => X.Id).HasColumnName("SOS_Id");
            builder.Property(X => X.Latitude).HasPrecision(15, 7);
            builder.Property(X => X.Longitude).HasPrecision(15, 7);

            builder.HasOne(X => X.Admin_Alert)
                   .WithOne(X => X.SOS_Alert)
                   .HasForeignKey<Admin_Alert>(X => X.SOS_Alert_Id);

            builder.HasOne(X => X.Cav_Alert)
                   .WithOne(X => X.SOS_Alert)
                   .HasForeignKey<Caregiver_Alert>(X => X.SOS_Alert_Id);
        }   
    }
}
