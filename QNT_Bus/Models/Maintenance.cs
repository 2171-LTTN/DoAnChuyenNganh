using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("BảoTrìXe")]
    public class Maintenance
    {
        [Key]
        [Column("MãBảoTrì")]
        public int MaintenanceId { get; set; }

        [Required]
        [Column("MãXe")]
        public int BusId { get; set; }

        [MaxLength(50)]
        [Column("LoạiBảoTrì")]
        public string? MaintenanceType { get; set; }

        [Required]
        [Column("NgàyBắtĐầu")]
        public DateTime StartDate { get; set; }

        [Column("NgàyKếtThúc")]
        public DateTime? EndDate { get; set; }

        [MaxLength(500)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [Column("ChiPhí", TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; }

        [MaxLength(20)]
        [Column("TrạngThái")]
        public string Status { get; set; } = "ĐãLênLịch";

        [Column("NgườiTạo")]
        public int? CreatedBy { get; set; }
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}