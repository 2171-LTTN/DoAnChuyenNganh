using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QNT_Bus.Models
{
    [Table("PhânQuyềnNhânViên")]
    public class EmployeeRole
    {
        [Key]
        [Column("MãPhânQuyền")]
        public int EmployeeRoleId { get; set; }

        [Required]
        [Column("MãNhânViên")]
        public int EmployeeId { get; set; }

        [Required]
        [Column("MãVaiTrò")]
        public int RoleId { get; set; }

        [Column("NgàyGán")]
        public DateTime AssignedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Employee Employee { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
    }
}