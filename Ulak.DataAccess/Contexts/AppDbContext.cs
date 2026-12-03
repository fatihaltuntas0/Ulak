using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Ulak.Entity.Common;
using Ulak.Entity.Entities;

namespace Ulak.DataAccess.Contexts
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            ApplySoftDeleteFilter(builder);
        }

        private static void ApplySoftDeleteFilter(ModelBuilder builder)
        {
            foreach(var entityType in builder.Model.GetEntityTypes())
            {
                if (!typeof(IAuditable).IsAssignableFrom(entityType.ClrType)) continue;

                // e => !e.IsDeleted
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var isDeleted = Expression.Property(parameter, nameof(IAuditable.IsDeleted));
                var body = Expression.Not(isDeleted);
                var lambda = Expression.Lambda(body, parameter);

                entityType.SetQueryFilter(lambda);
            }
        }
    }
}
