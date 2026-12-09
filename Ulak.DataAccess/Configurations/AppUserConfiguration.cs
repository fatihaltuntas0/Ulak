using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ulak.Entity.Entities;

namespace Ulak.DataAccess.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(50);
            builder.Property(u => u.ProfilePhotoUrl).HasMaxLength(500);
            builder.Property(u => u.IsActive).HasDefaultValue(true);
            builder.Property(u => u.IsGuest).HasDefaultValue(false);
            builder.HasIndex(u => u.NormalizedEmail).IsUnique();
        }
    }
}
