using Humanizer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Apex.Data.Configurations.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;

namespace Apex.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, int,
        UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        private readonly DbParams _dbParams;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, DbParams dbParams)
            : base(options)
        {
            _dbParams = dbParams;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<List<int>>().HasNoKey();
            // Singularize table name
            // Blogs => Blog
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (entityType.BaseType?.ClrType == typeof(User)
                    || entityType.BaseType != null)
                    continue;
                string name = entityType.GetTableName();
                if (name.StartsWith("AspNet"))
                    name = name.Substring(6);
                // Add NuGet package "Humanizer" to use Singularize()
                entityType.SetTableName(name == "AssetStatus" ?
                    name : name.Singularize());
            }

            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new UserConfiguration());

            // Explicitly configure IdentityUserRole
            builder.Entity<UserRole>(ur =>
            {
                ur.HasKey(x => new { x.UserId, x.RoleId });

                ur.HasOne(x => x.User)
                  .WithMany(u => u.UserRoles)
                  .HasForeignKey(x => x.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

                ur.HasOne(x => x.Role)
                  .WithMany(r => r.UserRoles)
                  .HasForeignKey(x => x.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
            });
            //var configurationTypes = typeof(UserConfiguration).Assembly.GetTypes()
            //        .Where(type => !string.IsNullOrEmpty(type.Namespace)
            //        && type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)));

            //File.AppendAllText(@"D:\workspace\UnifiAccess\test.txt", configurationTypes.Count() + Environment.NewLine);
            //foreach (var config in configurationTypes.Select(Activator.CreateInstance))
            //{
            //    builder.ApplyConfiguration((dynamic)config);
            //    File.AppendAllText(@"D:\workspace\UnifiAccess\test.txt", config.ToString() + Environment.NewLine);
            //}

            //var cascadeFKs = builder.Model.GetEntityTypes()
            //    .SelectMany(t => t.GetForeignKeys())
            //    .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            //foreach (var fk in cascadeFKs)
            //    fk.DeleteBehavior = DeleteBehavior.Restrict;

            var configurationTypes = typeof(UserConfiguration).Assembly.GetTypes()
                 .Where(type => !string.IsNullOrEmpty(type.Namespace)
                 && type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)));

            foreach (var config in configurationTypes.Select(Activator.CreateInstance))
            {

                builder.ApplyConfiguration((dynamic)config);
            }

        }

        public override int SaveChanges()
        {
            UpdateAuditables();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            UpdateAuditables();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            UpdateAuditables();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            UpdateAuditables();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override void Dispose()
        {
            base.Dispose();
        }

        public override ValueTask DisposeAsync()
        {
            return base.DisposeAsync();
        }

        private void UpdateAuditables()
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(x => x.Entity is IAuditableEntity
                    && (x.State == EntityState.Added || x.State == EntityState.Modified));

            foreach (var entry in modifiedEntries)
            {
                var entity = entry.Entity as IAuditableEntity;

                if (entity == null) continue;

                string identityName = _dbParams.GetCurrentUserCallback()?.UserName ?? "n.a.";
                var now = DateTime.UtcNow;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedBy = identityName;
                    entity.CreatedOn = now;
                }
                else
                {
                    Entry(entity).Property(x => x.CreatedBy).IsModified = false;
                    Entry(entity).Property(x => x.CreatedOn).IsModified = false;
                }

                entity.UpdatedBy = identityName;
                entity.UpdatedOn = now;
            }
        }
    }

}
