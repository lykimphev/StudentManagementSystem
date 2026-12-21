using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Semester")]
    public class Semester
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? SemesterNo { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateOnly StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateOnly EndDate { get; set; }

        [Required]
        [Column("YearId")]
        public int YearId { get; set; }
        public Year? Year { get; set; }
    }
}
