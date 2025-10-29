using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("KhuyếnMãi")]
    public class Promotion
    {
        [Key]
        [Column("MãKhuyếnMãi")]
        public int PromotionId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeKhuyếnMãi")]
        public string PromotionCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Column("TiêuĐề")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("LoạiKhuyếnMãi")]
        public string PromotionType { get; set; } = string.Empty; // PhầnTrăm, SốTiềnCốĐịnh

        [Required]
        [Column("GiáTrịGiảm", TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column("SốTiềnMuaTốiThiểu", TypeName = "decimal(18,2)")]
        public decimal MinPurchaseAmount { get; set; } = 0;

        [Column("SốTiềnGiảmTốiĐa", TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        [Required]
        [Column("NgàyBắtĐầu")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column("NgàyKếtThúc")]
        public DateTime EndDate { get; set; }

        [Column("GiớiHạnSửDụng")]
        public int? UsageLimit { get; set; }

        [Column("SốLầnĐãSửDụng")]
        public int UsedCount { get; set; } = 0;

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;

        [Column("NgườiTạo")]
        public int? CreatedBy { get; set; }
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}