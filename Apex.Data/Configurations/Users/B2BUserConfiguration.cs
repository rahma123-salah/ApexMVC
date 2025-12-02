using Apex.Core.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Data.Configurations.Users
{
    public class B2BUserConfiguration : IEntityTypeConfiguration<B2BUser>
    {
        public void Configure(EntityTypeBuilder<B2BUser> builder)
        {
            builder.Property(b => b.BusinessName).HasMaxLength(200);

            // ensure FK exists & matches
            builder.HasKey(b => b.Id);   // inherited from Entity<int>
            builder.Property(b => b.UserId).IsRequired();
        }
    }

}
