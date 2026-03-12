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
    internal class EmergencyContactConfiguration : IEntityTypeConfiguration<EmergencyContact>
    {
        public void Configure(EntityTypeBuilder<EmergencyContact> builder)
        {
            builder.HasKey(X=>X.Id);
            builder.Property(x => x.Id)
                   .HasColumnName("Contact_Id");


            builder.Property(X => X.Phone)
                   .HasColumnType("VarChar")
                   .HasMaxLength(11);

            builder.Property(X => X.Relation)
                   .HasColumnType("VarChar")
                   .HasMaxLength(50);

            builder.HasOne(X => X.User_Emergancy)
                   .WithOne(X => X.EmergencyContact)
                   .HasForeignKey<User_Emergancy>(X => X.Emerg_Id);
        }
    }
}
