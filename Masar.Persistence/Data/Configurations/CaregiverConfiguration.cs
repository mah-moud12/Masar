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
    internal class CaregiverConfiguration : UserConfiguration<Caregiver>,IEntityTypeConfiguration<Caregiver>
    {
        public new void Configure(EntityTypeBuilder<Caregiver> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.Id);
            builder.Property(X=> X.Id)
                   .HasColumnName("Cav_Id");

            builder.HasMany(X => X.Resolve_Alerts)
                   .WithOne(X => X.Resolve)
                   .HasForeignKey(X => X.Resolver_Id);

            builder.HasMany(X => X.EndUsers)
                   .WithOne(X => X.Caregiver)
                   .HasForeignKey(X => X.Cav_Id);
        }
    }
}
