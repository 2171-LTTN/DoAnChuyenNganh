using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("ChiTiếtVé")]
    public class TicketDetail
    {
        [Key]
        [Column("MãChiTiếtVé")]
        public int TicketDetailId { get; set; }

        [Required]
        [Column("MãĐặtVé")]
        public int BookingId { get; set; }

        [Required]
        [Column("MãGhế")]
        public int SeatId { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("SốGhế")]
        public string SeatNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("TênHànhKhách")]
        public string PassengerName { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("SốĐiệnThoạiHànhKhách")]
        public string? PassengerPhone { get; set; }

        [MaxLength(20)]
        [Column("CMND_CCCDHànhKhách")]
        public string? PassengerIdentityCard { get; set; }

        [Required]
        [Column("GiáVé", TypeName = "decimal(18,2)")]
        public decimal TicketPrice { get; set; }

        [MaxLength(255)]
        [Column("MãQR")]
        public string? QRCode { get; set; }

        [MaxLength(500)]
        [Column("ĐườngDẫnHìnhQR")]
        public string? QRCodeImagePath { get; set; }

        [Column("TrạngTháiCheckIn")]
        public bool CheckInStatus { get; set; } = false;

        [Column("ThờiGianCheckIn")]
        public DateTime? CheckInTime { get; set; }

        [Column("NgườiCheckIn")]
        public int? CheckedInBy { get; set; }

        // Navigation properties
        public virtual Booking Booking { get; set; } = null!;
        public virtual SeatLayout SeatLayout { get; set; } = null!;
    }
}