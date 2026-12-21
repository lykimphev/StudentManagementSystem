using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Subject")]
    public class Subject
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("SubjectGroupId")]
        public int SubjectGroupId { get; set; }

        [ForeignKey("SubjectGroupId")]
        public virtual SubjectGroup? SubjectGroup { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? Name { get; set; }
    }
}
