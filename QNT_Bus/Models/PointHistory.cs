using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("LịchSửĐiểm")]
    public class PointHistory
    {
        [Key]
        [Column("MãLịchSử")]
        public int HistoryId { get; set; }

        [Required]
        [Column("MãKháchHàng")]
        public int UserId { get; set; }

        [Required]
        [Column("SốĐiểm")]
        public int Points { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("LoạiGiaoDịch")]
        public string TransactionType { get; set; } = string.Empty; // TíchLũy, SửDụng, HếtHạn

        [MaxLength(255)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [Column("MãĐặtVé")]
        public int? BookingId { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}