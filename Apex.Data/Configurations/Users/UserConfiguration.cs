using Apex.Core.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Apex.Data.Configurations.Users
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // One-to-one: User → B2BUser
            builder
                .HasOne(u => u.B2BUser)
                .WithOne(b => b.User)
                .HasForeignKey<B2BUser>(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // other properties if needed
            // builder.Property(u => u.IsActive).HasDefaultValue(true);
        }
    }

}
