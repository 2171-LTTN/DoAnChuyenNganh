using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("VaiTrò")]
    public class Role
    {
        [Key]
        [Column("MãVaiTrò")]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("TênVaiTrò")]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(200)]
        [Column("MôTả")]
        public string? Description { get; set; }

        [Column("NgàyTạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
    }
}

