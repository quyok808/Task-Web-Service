using Domain.RefreshToken;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguartion : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(refreshToken => refreshToken.RefreshTokenId);

            builder.Property(refreshToken => refreshToken.UserId)
                .IsRequired();

            builder.Property(refreshToken => refreshToken.TokenHash)
                .IsRequired()
                .HasMaxLength(65);

            builder.Property(refreshToken => refreshToken.IpAddress)
                .IsRequired()
                .HasMaxLength(46);

            builder.Property(refreshToken => refreshToken.IsRevoked)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(refreshToken => refreshToken.ExpiresAt)
                .IsRequired();

            builder.Property(refreshToken => refreshToken.DeviceInformation)
                .IsRequired(false)
                .HasMaxLength(256);

            builder.Property(refreshToken => refreshToken.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(refreshToken => refreshToken.CreatedBy)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(refreshToken => refreshToken.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(refreshToken => refreshToken.UpdatedBy)
               .IsRequired()
                .HasMaxLength(256);

            // Cấu hình Khóa Ngoại trỏ đến bảng Users và cơ chế xóa tự động (Cascade)
            builder.HasOne(refreshToken => refreshToken.User)
                  .WithMany() // Một User có thể có nhiều RefreshToken (Nhiều thiết bị)
                  .HasForeignKey(refreshToken => refreshToken.UserId)
                  .OnDelete(DeleteBehavior.Cascade); // Xóa user thì tự động xóa token

            // Tạo Index cho TokenHash để khi tìm kiếm Token lúc Refresh sẽ chạy cực nhanh
            builder.HasIndex(refreshToken => refreshToken.TokenHash)
                  .IsUnique(); // Đảm bảo chuỗi hash không bị trùng lặp

            // Tạo Index cho UserId để khi cần tìm tất cả thiết bị của 1 user sẽ nhanh hơn
            builder.HasIndex(refreshToken => refreshToken.UserId);

            builder.ToTable("RefreshTokens");
        }
    }
}
