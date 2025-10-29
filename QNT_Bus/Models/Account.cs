using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("TàiKhoản")]
    public class Account
    {
        [Key]
        [Column("MãTàiKhoản")]
        public int AccountId { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Column("Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("MậtKhẩu")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("LoạiTàiKhoản")]
        public string AccountType { get; set; } = string.Empty; // Customer, Employee

        [Required]
        [Column("MãChủSởHữu")]
        public int OwnerId { get; set; } // MãKháchHàng hoặc MãNhânViên

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;

        [Column("XácNhậnEmail")]
        public bool EmailConfirmed { get; set; } = false;

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }
    }
}

