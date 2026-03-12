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
    internal class LiveSharedConfiguration : IEntityTypeConfiguration<LiveShared>
    {
        public void Configure(EntityTypeBuilder<LiveShared> builder)
        {
            builder.HasKey(X => new { X.Cav_Id, X.EndUser_Id });
        }
    }
}
