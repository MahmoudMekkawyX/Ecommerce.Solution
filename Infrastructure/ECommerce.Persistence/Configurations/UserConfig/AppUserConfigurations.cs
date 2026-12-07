using ECommerce.Domain.Models.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Persistence.Configurations.UserConfig
{
    public class AppUserConfigurations : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(user => user.Id);

            builder.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
            builder.Property(user => user.Email).HasMaxLength(200).IsRequired();
            builder.Property(user => user.PasswordHash).HasMaxLength(200).IsRequired();
            builder.Property(user => user.PasswordSalt).HasMaxLength(100).IsRequired();
            builder.Property(user => user.Role).HasMaxLength(50).IsRequired();

            builder.HasIndex(user => user.Email).IsUnique();
        }
    }
}
