using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("TàiXế")]
    public class Driver
    {
        [Key]
        [Column("MãTàiXế")]
        public int DriverId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("MãSốTàiXế")]
        public string DriverCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("HọTên")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("SốĐiệnThoại")]
        public string? PhoneNumber { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("SốBằngLái")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Column("NgàyHếtHạnBằng")]
        public DateTime? LicenseExpiry { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}