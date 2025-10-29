using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("HóaĐơn")]
    public class Invoice
    {
        [Key]
        [Column("MãHóaĐơn")]
        public int InvoiceId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeHóaĐơn")]
        public string InvoiceCode { get; set; } = string.Empty;

        [Required]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Column("MãGiaoDịch")]
        public int? TransactionId { get; set; }

        [Required]
        [Column("MãKháchHàng")]
        public int UserId { get; set; }

        [Required]
        [Column("SốTiền", TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column("ThuếVAT", TypeName = "decimal(18,2)")]
        public decimal VAT { get; set; } = 0;

        [Required]
        [Column("TổngTiền", TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column("NgàyPhátHành")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Column("NgườiPhátHành")]
        public int? IssuedBy { get; set; }
    }
}