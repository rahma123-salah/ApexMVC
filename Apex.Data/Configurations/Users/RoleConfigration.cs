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

    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // Configure the UserRole relationship explicitly to avoid multiple cascade paths
            builder.HasMany(r => r.UserRoles)           // Use a proper navigation property in Role
                   .WithOne(ur => ur.Role)             // Reference to Role in UserRole
                   .HasForeignKey(ur => ur.RoleId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent multiple cascade paths

            // Optional: Max length for additional properties
            builder.Property(r => r.NameAr).HasMaxLength(200);
        }
    }


}
