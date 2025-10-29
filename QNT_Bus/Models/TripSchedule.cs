using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("LịchChạy")]
    public class TripSchedule
    {
        [Key]
        [Column("MãLịchChạy")]
        public int ScheduleId { get; set; }

        [Required]
        [Column("MãChuyến")]
        public int TripId { get; set; }

        [Required]
        [Column("NgàyChạy")]
        public DateTime ScheduleDate { get; set; }

        [Required]
        [Column("SốGhếTrống")]
        public int AvailableSeats { get; set; }

        [Column("SốGhếĐãBán")]
        public int SoldSeats { get; set; } = 0;

        [MaxLength(20)]
        [Column("TrạngThái")]
        public string Status { get; set; } = "CònTrống";

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual Trip Trip { get; set; } = null!;
    }
}