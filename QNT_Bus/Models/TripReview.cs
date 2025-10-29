using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ĐánhGiáChuyếnXe")]
    public class TripReview
    {
        [Key]
        [Column("MãĐánhGiá")]
        public int ReviewId { get; set; }

        [Required]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Required]
        [Column("MãKháchHàng")]
        public int UserId { get; set; }

        [Required]
        [Column("MãChuyến")]
        public int TripId { get; set; }

        [Required]
        [Range(1, 5)]
        [Column("ĐiểmSố")]
        public int Rating { get; set; }

        [MaxLength(200)]
        [Column("TiêuĐề")]
        public string? Title { get; set; }

        [MaxLength(1000)]
        [Column("BìnhLuận")]
        public string? Comment { get; set; }

        [Column("NgàyĐánhGiá")]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        [Column("ĐãDuyệt")]
        public bool IsApproved { get; set; } = false;
    }
}