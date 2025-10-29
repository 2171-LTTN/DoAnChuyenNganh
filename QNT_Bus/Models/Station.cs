using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ĐiểmDừng")]
    public class Station
    {
        [Key]
        [Column("MãĐiểmDừng")]
        public int StationId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("TênĐiểmDừng")]
        public string StationName { get; set; } = string.Empty;

        [Required]
        [Column("MãTỉnh")]
        public int ProvinceId { get; set; }

        [MaxLength(255)]
        [Column("ĐịaChỉ")]
        public string? Address { get; set; }

        [MaxLength(20)]
        [Column("SốĐiệnThoại")]
        public string? PhoneNumber { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual Province Province { get; set; } = null!;
    }
}