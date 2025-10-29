using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ThôngBáo")]
    public class Notification
    {
        [Key]
        [Column("MãThôngBáo")]
        public int NotificationId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Column("MãNhânViên")]
        public int? EmployeeId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("TiêuĐề")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        [Column("NộiDung")]
        public string Message { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("LoạiThôngBáo")]
        public string? NotificationType { get; set; } // ĐặtVé, ThanhToán, KhuyếnMãi, HệThống

        [Column("ĐãĐọc")]
        public bool IsRead { get; set; } = false;

        [Column("MãLiênQuan")]
        public int? RelatedId { get; set; } // ID của booking, transaction, etc.

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}