using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ĐặtVé")]
    public class Booking
    {
        [Key]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeĐặtVé")]
        public string BookingCode { get; set; } = string.Empty;

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Required]
        [Column("MãLịchChạy")]
        public int ScheduleId { get; set; }

        [Required]
        [Column("MãChuyến")]
        public int TripId { get; set; }

        [Column("MãKhuyếnMãi")]
        public int? PromotionId { get; set; }

        [Required]
        [Column("TổngTiền", TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column("SốTiềnGiảm", TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Required]
        [Column("SốTiềnCuốiCùng", TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        [MaxLength(20)]
        [Column("TrạngTháiĐặtVé")]
        public string BookingStatus { get; set; } = "ChờXửLý"; // ChờXửLý, ĐãXácNhận, ĐãThanhToán, ĐãHủy, HoànThành

        [MaxLength(20)]
        [Column("TrạngTháiThanhToán")]
        public string PaymentStatus { get; set; } = "ChưaThanhToán"; // ChưaThanhToán, ĐãThanhToán, ĐãHoànTiền

        [MaxLength(20)]
        [Column("PhươngThứcThanhToán")]
        public string? PaymentMethod { get; set; } // TiềnMặt, ChuyểnKhoản, MoMo, VNPay

        [Column("GiữGhếĐến")]
        public DateTime? SeatHoldUntil { get; set; }

        [Column("NgàyĐặtVé")]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Column("NgàyXácNhận")]
        public DateTime? ConfirmedAt { get; set; }

        [Column("NgàyHủy")]
        public DateTime? CancelledAt { get; set; }

        [Column("NgườiHủy")]
        public int? CancelledBy { get; set; }

        [MaxLength(500)]
        [Column("LýDoHủy")]
        public string? CancellationReason { get; set; }

        [MaxLength(500)]
        [Column("GhiChú")]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual User? User { get; set; }
        public virtual TripSchedule TripSchedule { get; set; } = null!;
        public virtual Trip Trip { get; set; } = null!;
        public virtual Promotion? Promotion { get; set; }
        public virtual Employee? CancelledByEmployee { get; set; }
        public virtual ICollection<TicketDetail> TicketDetails { get; set; } = new List<TicketDetail>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}