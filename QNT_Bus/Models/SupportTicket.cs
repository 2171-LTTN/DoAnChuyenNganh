using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("YêuCầuHỗTrợ")]
    public class SupportTicket
    {
        [Key]
        [Column("MãYêuCầu")]
        public int TicketId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("MãCodeYêuCầu")]
        public string TicketCode { get; set; } = string.Empty;

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Column("MãĐặtVé")]
        public int? BookingId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("TiêuĐề")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        [Column("MôTả")]
        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        [Column("LoạiYêuCầu")]
        public string? Category { get; set; } // KhiếuNại, CâuHỏi, HoànTiền, Khác

        [MaxLength(20)]
        [Column("TrạngThái")]
        public string Status { get; set; } = "Mở"; // Mở, ĐangXửLý, ĐãGiảiQuyết, Đóng

        [MaxLength(20)]
        [Column("MứcĐộƯuTiên")]
        public string Priority { get; set; } = "TrungBình"; // Thấp, TrungBình, Cao, KhẩnCấp

        [Column("NgườiĐượcGiao")]
        public int? AssignedTo { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("NgàyGiảiQuyết")]
        public DateTime? ResolvedAt { get; set; }

        [MaxLength(1000)]
        [Column("GiảiPháp")]
        public string? Resolution { get; set; }
    }
}