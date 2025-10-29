using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ĐiểmThưởngKháchHàng")]
    public class CustomerPoint
    {
        [Key]
        [Column("MãĐiểm")]
        public int PointId { get; set; }

        [Required]
        [Column("MãKháchHàng")]
        public int UserId { get; set; }

        [Column("SốĐiểm")]
        public int Points { get; set; } = 0;

        [Required]
        [Column("MãHạng")]
        public int TierId { get; set; } = 1;

        [Column("TổngChiTiêu", TypeName = "decimal(18,2)")]
        public decimal TotalSpent { get; set; } = 0;

        [Column("CậpNhậtLầnCuối")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}