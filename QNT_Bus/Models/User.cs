using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("KháchHàng")]
    public class User
    {
        [Key]
        [Column("MãKháchHàng")]
        public int UserId { get; set; }

        [Column("MãTàiKhoản")]
        public int? AccountId { get; set; }

        // Giữ lại để tương thích ngược, sẽ được thay thế bằng Account
        [MaxLength(100)]
        [EmailAddress]
        [Column("Email")]
        public string? Email { get; set; }

        [MaxLength(255)]
        [Column("MậtKhẩu")]
        public string? PasswordHash { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("HọTên")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("SốĐiệnThoại")]
        public string? PhoneNumber { get; set; }

        [Column("NgàySinh")]
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(10)]
        [Column("GiớiTính")]
        public string? Gender { get; set; }

        [MaxLength(255)]
        [Column("ĐịaChỉ")]
        public string? Address { get; set; }

        [MaxLength(20)]
        [Column("CMND_CCCD")]
        public string? IdentityCard { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;
        
        [Column("XácNhậnEmail")]
        public bool EmailConfirmed { get; set; } = false;
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [ForeignKey("AccountId")]
        public virtual Account? Account { get; set; }
    }
}

