using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace StudentManagement_System.Models
{
    [Table("Tbl_Grade")]
    public class Grade
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? EnglishName { get; set; }

        [Required]
        [StringLength (50)]
        [Column(TypeName ="varchar")]
        public string? KhmerName { get; set; }

        [Required]
        [Column("DegreeId")]
        public int DegreeId {  get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Degree? Degree { get; set; }
    }
}
