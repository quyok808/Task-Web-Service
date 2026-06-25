using Domain.Base;
using Domain.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.RefreshToken
{
    public class RefreshToken : BaseEntity
    {
        [Key]
        public Guid RefreshTokenId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(64)]
        public required string TokenHash { get; set; }

        [StringLength(255)]
        public string? DeviceInformation { get; set; }

        [Required]
        [StringLength(45)]
        public required string IpAddress { get; set; }

        [Required]
        public required string IsRevoked { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual required User User { get; set; }

    }
}
