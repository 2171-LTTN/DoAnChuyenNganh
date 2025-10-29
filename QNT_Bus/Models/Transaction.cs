using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("GiaoDịchThanhToán")]
    public class Transaction
    {
        [Key]
        [Column("MãGiaoDịch")]
        public int TransactionId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeGiaoDịch")]
        public string TransactionCode { get; set; } = string.Empty;

        [Required]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Required]
        [Column("SốTiền", TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("PhươngThứcThanhToán")]
        public string PaymentMethod { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("TrạngTháiThanhToán")]
        public string PaymentStatus { get; set; } = "ChờXửLý"; // ChờXửLý, ThànhCông, ThấtBại, ĐãHoànTiền

        [MaxLength(50)]
        [Column("NhàCungCấpThanhToán")]
        public string? PaymentProvider { get; set; } // MoMo, VNPay

        [MaxLength(100)]
        [Column("MãGiaoDịchNhàCungCấp")]
        public string? ProviderTransactionId { get; set; }

        [MaxLength(50)]
        [Column("MãPhảnHồiNhàCungCấp")]
        public string? ProviderResponseCode { get; set; }

        [Column("NgàyThanhToán")]
        public DateTime? PaymentDate { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("NgườiXửLý")]
        public int? ProcessedBy { get; set; }

        [MaxLength(500)]
        [Column("GhiChú")]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Booking Booking { get; set; } = null!;
        public virtual User? User { get; set; }
    }
}