using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Degree")]
    public class Degree
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string? EnglishName { get; set; }
        [Required]
        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string? KhmerName { get; set; }
    }
}
