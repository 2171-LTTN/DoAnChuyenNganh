using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("Xe")]
    public class Bus
    {
        [Key]
        [Column("MãXe")]
        public int BusId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("BiểnSốXe")]
        public string BusNumber { get; set; } = string.Empty;

        [Required]
        [Column("MãLoạiXe")]
        public int BusTypeId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("BiểnSố")]
        public string LicensePlate { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("HãngSảnXuất")]
        public string? Manufacturer { get; set; }

        [MaxLength(100)]
        [Column("MẫuXe")]
        public string? Model { get; set; }

        [Column("NămSảnXuất")]
        public int? Year { get; set; }

        [Required]
        [Column("TổngSốGhế")]
        public int TotalSeats { get; set; }

        [MaxLength(20)]
        [Column("TrạngThái")]
        public string Status { get; set; } = "SẵnSàng"; // SẵnSàng, ĐangSửDụng, BảoTrì, NghỉHưu

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public virtual BusType BusType { get; set; } = null!;
    }
}