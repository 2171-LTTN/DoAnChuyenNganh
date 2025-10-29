using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("RefreshToken")]
    public class RefreshToken
    {
        [Key]
        [Column("MãToken")]
        public int TokenId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Column("MãNhânViên")]
        public int? EmployeeId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("Token")]
        public string Token { get; set; } = string.Empty;

        [Required]
        [Column("HếtHạn")]
        public DateTime ExpiresAt { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}