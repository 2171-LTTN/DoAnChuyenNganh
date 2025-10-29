using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("HạngThànhViên")]
    public class MemberTier
    {
        [Key]
        [Column("MãHạng")]
        public int TierId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("TênHạng")]
        public string TierName { get; set; } = string.Empty;

        [Column("ĐiểmTốiThiểu")]
        public int MinPoints { get; set; } = 0;

        [Column("PhầnTrămGiảmGiá", TypeName = "decimal(5,2)")]
        public decimal DiscountPercent { get; set; } = 0;

        [MaxLength(500)]
        [Column("QuyềnLợi")]
        public string? Benefits { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}