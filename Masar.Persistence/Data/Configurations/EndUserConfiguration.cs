using Masar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence.Data.Configurations
{
    internal class EndUserConfiguration : UserConfiguration<EndUser>, IEntityTypeConfiguration<EndUser>
    {
        new public void Configure(EntityTypeBuilder<EndUser> builder)
        {
            base.Configure(builder);
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id)
                   .HasColumnName("EndUser_Id");

            builder.HasMany(X => X.SOS_Alerts)
                   .WithOne(X => X.EndUser)
                   .HasForeignKey(X => X.EndUser_Id);

            builder.HasMany(X => X.Caregivers)
                   .WithOne(X => X.EndUser)
                   .HasForeignKey(X => X.EndUser_Id);

            builder.HasMany(X => X.User_Emergancies)
                   .WithOne(X => X.EndUser)
                   .HasForeignKey(X => X.EndUser_Id);

            builder.HasOne(X => X.Driver_EndUser)
                   .WithOne(X => X.EndUser)
                   .HasForeignKey<Driver_EndUser>(X => X.EndUser_Id);
        }
    }
}
