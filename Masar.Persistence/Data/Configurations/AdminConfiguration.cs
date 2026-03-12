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
    internal class AdminConfiguration :UserConfiguration<Admin>, IEntityTypeConfiguration<Admin>
    {
        new public void Configure(EntityTypeBuilder<Admin> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.Id);
            builder.Property(X => X.Id)
                   .HasColumnName("Admin_Id");

            builder.HasMany(X => X.Resolve_Alerts)
                   .WithOne(X => X.Resolve)
                   .HasForeignKey(X => X.Resolver_Id);
        }
    }
}
