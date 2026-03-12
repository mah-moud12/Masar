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
    internal class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(X => X.Id)
                   .HasColumnName("Driver_Id");

            builder.Property(X => X.ModelCar)
                   .HasMaxLength(50);

            builder.Property(X => X.LicensePlate)
                   .HasMaxLength(50);


            builder.HasOne(X => X.Driver_EndUser)
                   .WithOne(X => X.Driver)
                   .HasForeignKey<Driver_EndUser>(X => X.Driver_Id);
        }
    }
}
