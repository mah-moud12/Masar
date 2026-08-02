using Masar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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

            builder.HasMany(X => X.DriverRequests)
                   .WithOne(X => X.EndUser)
                   .HasForeignKey(X => X.EndUserId);
        }
    }
}