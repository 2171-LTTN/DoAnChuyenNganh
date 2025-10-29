using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("LịchSửKhuyếnMãi")]
    public class PromotionUsage
    {
        [Key]
        [Column("MãSửDụng")]
        public int UsageId { get; set; }

        [Required]
        [Column("MãKhuyếnMãi")]
        public int PromotionId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Required]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Required]
        [Column("SốTiềnGiảm", TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column("NgàySửDụng")]
        public DateTime UsedAt { get; set; } = DateTime.Now;
    }
}