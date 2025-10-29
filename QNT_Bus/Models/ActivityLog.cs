using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("LịchSửHoạtĐộng")]
    public class ActivityLog
    {
        [Key]
        [Column("MãLịchSử")]
        public int LogId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Column("MãNhânViên")]
        public int? EmployeeId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("HànhĐộng")]
        public string Action { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("LoạiThựcThể")]
        public string? EntityType { get; set; }

        [Column("MãThựcThể")]
        public int? EntityId { get; set; }

        [MaxLength(500)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [MaxLength(50)]
        [Column("ĐịaChỉIP")]
        public string? IpAddress { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}