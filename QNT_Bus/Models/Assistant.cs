using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("PhụXe")]
    public class Assistant
    {
        [Key]
        [Column("MãPhụXe")]
        public int AssistantId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("MãSốPhụXe")]
        public string AssistantCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("HọTên")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("SốĐiệnThoại")]
        public string? PhoneNumber { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}