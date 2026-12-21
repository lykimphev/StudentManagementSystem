using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Models
{
    [Table("Tbl_Group")]
    public class Group
    {
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? Name { get; set; }

        [Required]
        [Column("SemesterId")]
        public int SemesterId { get; set; }

        [ForeignKey("SemesterId")]
        public virtual Semester? Semester { get; set; }

        [Required]
        [Column("TeacherId")]
        public int TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual Teacher? Teacher { get; set; }

        [Required]
        [Column("StudyTimeId")]
        public int StudyTimeId { get; set; }

        [ForeignKey("StudyTimeId")]
        public virtual StudyTime? StudyTime { get; set; }

        [Required]
        [Column("RoomId")]
        public int RoomId { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room? Room { get; set; }
    }
}
