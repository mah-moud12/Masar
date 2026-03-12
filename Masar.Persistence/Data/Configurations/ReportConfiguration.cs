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
    internal class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(X => X.Id)
                   .HasColumnName("Report_Id");

            builder.Property(X => X.Description)
                   .HasMaxLength(1000);

            builder.Property(X => X.Latitude)
                   .IsRequired();
            builder.Property(X => X.Longitude)
                   .IsRequired();
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("CheckReportValid", "Len(Description) >= 10");
            });

            builder.HasOne(X => X.Admin)
                   .WithMany(X => X.Review)
                   .HasForeignKey(X => X.Admin_Id);

            builder.HasOne(X => X.EndUser)
                   .WithMany(X => X.Submit)
                   .HasForeignKey(X => X.EndUser_Id);
        }
    }
}
