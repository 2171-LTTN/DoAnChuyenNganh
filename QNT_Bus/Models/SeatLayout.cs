using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("SơĐồGhế")]
    public class SeatLayout
    {
        [Key]
        [Column("MãSơĐồGhế")]
        public int SeatLayoutId { get; set; }

        [Required]
        [Column("MãXe")]
        public int BusId { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("SốGhế")]
        public string SeatNumber { get; set; } = string.Empty;

        [Required]
        [Column("HàngGhế")]
        public int SeatRow { get; set; }

        [Required]
        [Column("CộtGhế")]
        public int SeatColumn { get; set; }

        [MaxLength(20)]
        [Column("LoạiGhế")]
        public string SeatType { get; set; } = "Thường"; // Thường, VIP, CửaSổ, LốiĐi

        [Column("CònTrống")]
        public bool IsAvailable { get; set; } = true;

        // Navigation property
        public virtual Bus Bus { get; set; } = null!;
    }
}