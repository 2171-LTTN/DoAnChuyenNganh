using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ChuyếnXe")]
    public class Trip
    {
        [Key]
        [Column("MãChuyến")]
        public int TripId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeChuyến")]
        public string TripCode { get; set; } = string.Empty;

        [Required]
        [Column("MãTuyến")]
        public int RouteId { get; set; }

        [Required]
        [Column("MãXe")]
        public int BusId { get; set; }

        [Required]
        [Column("MãTàiXế")]
        public int DriverId { get; set; }

        [Column("MãPhụXe")]
        public int? AssistantId { get; set; }

        [Required]
        [Column("GiờKhởiHành")]
        public TimeSpan DepartureTime { get; set; }

        [Column("GiờĐến")]
        public TimeSpan? ArrivalTime { get; set; }

        [Required]
        [Column("GiáCơBản", TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [MaxLength(20)]
        [Column("TrạngThái")]
        public string Status { get; set; } = "ĐãLênLịch";

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual Route Route { get; set; } = null!;
        public virtual Bus Bus { get; set; } = null!;
        public virtual Driver Driver { get; set; } = null!;
        public virtual Assistant? Assistant { get; set; }
        public virtual ICollection<TripSchedule> TripSchedules { get; set; } = new List<TripSchedule>();
    }
}