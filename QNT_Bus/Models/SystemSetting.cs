using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("CấuHìnhHệThống")]
    public class SystemSetting
    {
        [Key]
        [Column("MãCấuHình")]
        public int SettingId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("KhóaCấuHình")]
        public string SettingKey { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("GiáTrịCấuHình")]
        public string? SettingValue { get; set; }

        [MaxLength(500)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [Column("NgườiCậpNhật")]
        public int? UpdatedBy { get; set; }

        [Column("NgàyCậpNhật")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}