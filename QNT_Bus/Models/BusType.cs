using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("LoạiXe")]
    public class BusType
    {
        [Key]
        [Column("MãLoạiXe")]
        public int BusTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("TênLoạiXe")]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [Column("SốGhế")]
        public int TotalSeats { get; set; }

        [MaxLength(50)]
        [Column("BốTríGhế")]
        public string? SeatLayout { get; set; }

        [MaxLength(500)]
        [Column("TiệnÍch")]
        public string? Amenities { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}