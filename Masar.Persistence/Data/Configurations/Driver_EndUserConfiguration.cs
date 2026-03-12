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
    internal class Driver_EndUserConfiguration : IEntityTypeConfiguration<Driver_EndUser>
    {
        public void Configure(EntityTypeBuilder<Driver_EndUser> builder)
        {
            builder.HasKey(X => new { X.Driver_Id, X.EndUser_Id });
        }
    }
}
