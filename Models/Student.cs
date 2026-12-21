using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Student")]
    public class Student
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        // 1. Official School Student Code
        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? StudentCode { get; set; }
        // 2. Original Teacher's Fields
        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? EnglishName { get; set; }
        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? KhmerName { get; set; }
        [Required]
        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? Gender { get; set; }
        [Required]
        [Column(TypeName = "date")]
        public DateOnly DOB { get; set; }
        // 3. Contact & Location
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? Phone { get; set; }
        [StringLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string? POB { get; set; } 
        // 4. Academic Info
        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Major { get; set; }
        // 5. Photo for Student ID Card / Profile
        [StringLength(255)]
        [Column(TypeName = "varchar(255)")]
        public string? Photo { get; set; }
    }
}
