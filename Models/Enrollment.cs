using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Enrollment")]
    public class Enrollment
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateOnly Date { get; set; }

        [Required]
        [Column("StudentId")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required]
        [Column("GradeId")]
        public int GradeId { get; set; }
        public Grade? Grade { get; set; }

        [Required]
        [Column("PromotionId")]
        public int PromotionId { get; set; }
        public Promotion? Promotion { get; set; }
    }
}
