using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Score")]
    public class Score
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("SemesterId")]
        public int SemesterId { get; set; }

        [ForeignKey("SemesterId")]
        public virtual Semester? Semester { get; set; }

        [Required]
        [StringLength(30)]
        [Column(TypeName = "varchar")]
        public string? Month { get; set; }

        [Required]
        [Column("StudentGroupId")]
        public int StudentGroupId { get; set; }

        [ForeignKey("StudentGroupId")]
        public virtual StudentGroup? StudentGroup { get; set; }

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal Total { get; set; }

        [Required]
        [Column("SubjectId")]
        public int SubjectId { get; set; }

        [ForeignKey("SubjectId")]
        public virtual Subject? Subject { get; set; }
    }
}
