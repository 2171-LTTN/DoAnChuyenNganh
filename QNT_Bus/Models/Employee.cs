using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("NhânViên")]
    public class Employee
    {
        [Key]
        [Column("MãNhânViên")]
        public int EmployeeId { get; set; }

        [Column("MãKháchHàng")]
        public int? UserId { get; set; }

        [Column("MãTàiKhoản")]
        public int? AccountId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("MãSốNhânViên")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("HọTên")]
        public string FullName { get; set; } = string.Empty;

        // Giữ lại để tương thích ngược, sẽ được thay thế bằng Account
        [MaxLength(100)]
        [EmailAddress]
        [Column("Email")]
        public string? Email { get; set; }

        [MaxLength(255)]
        [Column("MậtKhẩu")]
        public string? PasswordHash { get; set; }

        [MaxLength(20)]
        [Column("SốĐiệnThoại")]
        public string? PhoneNumber { get; set; }

        [MaxLength(50)]
        [Column("ChứcVụ")]
        public string? Position { get; set; }

        [MaxLength(50)]
        [Column("PhòngBan")]
        public string? Department { get; set; }

        [Column("ĐangHoạtĐộng")]
        public bool IsActive { get; set; } = true;
        
        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("NgàyCậpNhật")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("AccountId")]
        public virtual Account? Account { get; set; }
        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
    }
}

