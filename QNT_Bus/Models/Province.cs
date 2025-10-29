using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("TỉnhThànhPhố")]
    public class Province
    {
        [Key]
        [Column("MãTỉnh")]
        public int ProvinceId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("TênTỉnh")]
        public string ProvinceName { get; set; } = string.Empty;

        [MaxLength(10)]
        [Column("MãCodeTỉnh")]
        public string? ProvinceCode { get; set; }
    }
}