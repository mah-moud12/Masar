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
    internal class NotificationConfigrution : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            //builder.HasKey(x => x.Id);
            //builder.Property(X => X.Id)
            //       .HasColumnName("Notification_Id");

            //builder.Property(X => X.Sent_At)
            //       .HasDefaultValueSql("GetDate()");

            //builder.Property(X => X.Message)
            //       .HasMaxLength(700);

            //builder.HasOne(X => X.EndUser)
            //       .WithMany(X => X.Notifications)
            //       .HasForeignKey(X => X.EndUser_Id);
        }
    }
}
