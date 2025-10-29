using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("TuyếnXe")]
    public class Route
    {
        [Key]
        [Column("MãTuyến")]
        public int RouteId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("MãCodeTuyến")]
        public string RouteCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Column("TênTuyến")]
        public string RouteName { get; set; } = string.Empty;

        [Required]
        [Column("MãĐiểmĐi")]
        public int OriginStationId { get; set; }

        [Required]
        [Column("MãĐiểmĐến")]
        public int DestinationStationId { get; set; }

        [Column("KhoảngCách", TypeName = "decimal(10,2)")]
        public decimal? Distance { get; set; }

        [Column("ThờiGianDựKiến")]
        public int? EstimatedDuration { get; set; } // phút

        [Required]
        [Column("GiáCơBản", TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual Station OriginStation { get; set; } = null!;
        public virtual Station DestinationStation { get; set; } = null!;
    }
}