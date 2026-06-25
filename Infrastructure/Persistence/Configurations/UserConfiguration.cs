using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserConfiguration
        : IEntityTypeConfiguration<User>
    {
        public void Configure(
            EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.UserId);

            builder.Property(user => user.Email)
                .HasMaxLength(256);

            builder.Property(user => user.Username)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(user => user.Status)
                .HasMaxLength(10)
                .HasDefaultValue("1");

            builder.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(user => user.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(user => user.CreatedBy)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(user => user.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(user => user.UpdatedBy)
               .IsRequired()
                .HasMaxLength(256);

            builder.ToTable("Users");
        }
    }
}
